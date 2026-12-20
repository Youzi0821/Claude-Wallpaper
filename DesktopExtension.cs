using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Input;
using System.Globalization;
using System.Windows.Interop;
using System.Windows.Threading;
using System.Web.Script.Serialization;
using System.Runtime.InteropServices;

namespace ClaudeWall {
internal sealed class DesktopExtension : IDisposable {
 readonly DispatcherTimer tick=new DispatcherTimer();
 Window dock;
 IntPtr dockHwnd=IntPtr.Zero;
 IntPtr host=IntPtr.Zero;
 Win.Rect lastPos;
 bool hasLastPos;
 readonly Panel panel;
 [DllImport("user32.dll")] static extern uint GetDpiForWindow(IntPtr h);
 [DllImport("user32.dll")] static extern bool IsWindow(IntPtr h);
 public static readonly string Data=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),".claude-wallpaper");
 public static void Note(string line){
  try{
   Directory.CreateDirectory(Data);
   File.WriteAllText(System.IO.Path.Combine(Data,"status.txt"),DateTime.Now.ToString("s")+" "+line);
  }catch{}
 }
 public DesktopExtension(Panel p){
  panel=p;
  LoadPosition();
  tick.Interval=TimeSpan.FromMilliseconds(180);
  tick.Tick+=(s,e)=>Update();
  tick.Start();
 }
 void Drop(){
  pressed=false;
  if(dock!=null){
   try{dock.Close();}catch{}
   dock=null;dockHwnd=IntPtr.Zero;
  }
  host=IntPtr.Zero;hasLastPos=false;
 }
 Window BuildDock(IntPtr owner){
  var win=new Window{
   Title="Claude Wallpaper Button",
   WindowStyle=WindowStyle.None,
   AllowsTransparency=true,
   Background=Brushes.Transparent,
   ResizeMode=ResizeMode.NoResize,
   ShowInTaskbar=false,
   ShowActivated=false,
   Topmost=false,
   Width=avatarSize+12,Height=avatarSize+12,UseLayoutRounding=true
  };
  var avatar=Mascot.Create();
  avatar.IdleEnabled=animate;
  int remainder=0;
  avatar.PreviewMouseWheel+=(s,e)=>{
   e.Handled=true;
   if(pressed)return;
   remainder+=e.Delta;
   int steps=remainder/120;
   remainder%=120;
   if(steps!=0)ResizeAvatar(avatarSize+steps*8);
  };
  var sizes=new ContextMenu();
  foreach(int preset in new[]{48,64,80,DefaultSize,128,160,192}){
   int value=preset;
   var item=new MenuItem{Header=value+" px"+(value==DefaultSize?"（默认）":value==80?"（原大小）":""),Tag=value};
   item.Click+=(s,e)=>{remainder=0;ResizeAvatar(value);};
   sizes.Items.Add(item);
  }
  var idle=new MenuItem{Header="待机动画",IsCheckable=true,IsChecked=animate};
  idle.Click+=(s,e)=>{animate=idle.IsChecked;avatar.IdleEnabled=animate;SavePosition();};
  sizes.Items.Add(new Separator());
  sizes.Items.Add(idle);
  sizes.Opened+=(s,e)=>{
   foreach(var entry in sizes.Items){
    var item=entry as MenuItem;
    if(item!=null&&item.Tag is int)item.IsChecked=(int)item.Tag==avatarSize;
   }
  };
  sizes.Closed+=(s,e)=>avatar.UpdateMotion();
  avatar.ContextMenu=sizes;
  avatar.MouseLeftButtonDown+=(s,e)=>{
   if(pressed||!Win.GetWindowRect(dockHwnd,out origin))return;
   anchor=System.Windows.Forms.Cursor.Position;
   dragging=false;
   pressed=avatar.CaptureMouse();
   e.Handled=true;
  };
  avatar.MouseMove+=(s,e)=>{
   if(pressed&&e.LeftButton==MouseButtonState.Pressed)MoveAvatar();
  };
  avatar.MouseLeftButtonUp+=(s,e)=>{
   if(!pressed)return;
   MoveAvatar();
   bool moved=dragging;
   pressed=false;
   avatar.ReleaseMouseCapture();
   e.Handled=true;
   if(moved)SavePosition();
   else Open();
  };
  avatar.LostMouseCapture+=(s,e)=>{pressed=false;};
  win.Content=avatar;
  var helper=new WindowInteropHelper(win);
  helper.Owner=owner;
  win.SourceInitialized+=(s,e)=>{
   var h=helper.Handle;
   int ex=Win.GetWindowLong(h,-20);
   Win.SetWindowLong(h,-20,ex|0x08000080); // WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE
  };
  win.Show();
  dockHwnd=helper.Handle;
  return win;
 }
 const int DefaultSize=104;
 int avatarSize=DefaultSize;
 bool animate=true;
 void ResizeAvatar(int value){
  int next=Math.Max(48,Math.Min(192,value));
  if(pressed||next==avatarSize)return;
  avatarSize=next;
  Place(false,0,0);
  SavePosition();
 }
 static readonly string PositionFile=System.IO.Path.Combine(Data,"button-position.txt");
 double fx=1,fy=1;
 bool pressed,dragging;
 System.Drawing.Point anchor;
 Win.Rect origin;
 void LoadPosition(){
  try{
   if(!File.Exists(PositionFile))return;
   var pair=File.ReadAllLines(PositionFile);
   animate=pair.Length<4||pair[3]!="0";
   double x,y;
   int size;
   if(pair.Length>=3&&Int32.TryParse(pair[2],out size)&&size>=48&&size<=192)avatarSize=size;
   if(pair.Length>=2&&Double.TryParse(pair[0],NumberStyles.Float,CultureInfo.InvariantCulture,out x)
      &&Double.TryParse(pair[1],NumberStyles.Float,CultureInfo.InvariantCulture,out y)
      &&x>=0&&x<=1&&y>=0&&y<=1){fx=x;fy=y;}
  }catch(Exception e){Note("read position: "+e.Message);}
 }
 void SavePosition(){
  try{
   Directory.CreateDirectory(Data);
   File.WriteAllLines(PositionFile,new[]{fx.ToString("R",CultureInfo.InvariantCulture),fy.ToString("R",CultureInfo.InvariantCulture),avatarSize.ToString(CultureInfo.InvariantCulture),animate?"1":"0"});
  }catch(Exception e){Note("save position: "+e.Message);}
 }
 double Scale(){
  try{uint dpi=GetDpiForWindow(host);if(dpi>0)return dpi/96.0;}catch{}
  return 1;
 }
 void MoveAvatar(){
  var point=System.Windows.Forms.Cursor.Position;
  int dx=point.X-anchor.X,dy=point.Y-anchor.Y;
  if(!dragging&&Math.Max(Math.Abs(dx),Math.Abs(dy))<5*Scale())return;
  dragging=true;
  Place(true,origin.L+dx,origin.T+dy);
 }
 void Place(bool moving,int left,int top){
  var b=Win.Bounds(host);
  double scale=Scale();
  int gap=(int)Math.Round(10*scale);
  int x0=b.L+gap,y0=b.T+(int)Math.Round(42*scale);
  int available=Math.Min(b.R-gap-x0,b.B-gap-y0);
  int size=Math.Max(1,Math.Min(available,(int)Math.Round((avatarSize+12)*scale)));
  int spanX=Math.Max(0,b.R-gap-size-x0),spanY=Math.Max(0,b.B-gap-size-y0);
  if(moving){
   if(spanX>0)fx=Math.Max(0,Math.Min(1,(left-x0)/(double)spanX));
   if(spanY>0)fy=Math.Max(0,Math.Min(1,(top-y0)/(double)spanY));
  }
  int x=x0+(int)Math.Round(fx*spanX),y=y0+(int)Math.Round(fy*spanY);
  var next=new Win.Rect{L=x,T=y,R=x+size,B=y+size};
  if((!hasLastPos||!lastPos.Equals(next))&&Win.SetWindowPos(dockHwnd,IntPtr.Zero,x,y,size,size,0x54)){
   lastPos=next;hasLastPos=true;
  }
 }
 void Update(){
  try{
   var h=Win.Claude();
   if(h==IntPtr.Zero){
    if(host!=IntPtr.Zero){
     if(!IsWindow(host))Drop();
     else if(dock!=null&&dock.IsVisible)dock.Hide();
    }
    return;
   }
   if(host!=h||dock==null||dockHwnd==IntPtr.Zero||!IsWindow(dockHwnd)){
    Drop();
    host=h;
    dock=BuildDock(h);
    Note("attached "+host+" "+dockHwnd);
   }
   if(!dock.IsVisible)dock.Show();
   if(!pressed)Place(false,0,0);
   panel.ResumeWhenReady();
  }catch(Exception e){Note("attach: "+e.GetType().Name+" "+e.Message);Drop();}
 }
 public void Open(){
  if(host!=IntPtr.Zero&&Win.Visible(host)){
   var handle=new WindowInteropHelper(panel.Window);
   handle.Owner=host;
   panel.Window.WindowStartupLocation=WindowStartupLocation.CenterOwner;
  }
  panel.Show();
 }
 public void Dispose(){tick.Stop();Drop();}

 // Standard input/output lifecycle. No model-callable actions and no network listener.
 public static void Serve(Action started,Action ended){
  var thread=new Thread(delegate(){
   try{
    var codec=new JavaScriptSerializer();
    using(var input=new StreamReader(Console.OpenStandardInput(),new UTF8Encoding(false)))
    using(var output=new StreamWriter(Console.OpenStandardOutput(),new UTF8Encoding(false)){AutoFlush=true,NewLine="\n"}){
     bool ready=false;
     string line;
     while((line=input.ReadLine())!=null){
      Dictionary<string,object> msg;
      try{msg=codec.Deserialize<Dictionary<string,object>>(line);}catch{continue;}
      if(msg==null||!msg.ContainsKey("method"))continue;
      var method=Convert.ToString(msg["method"]);
      if(method=="notifications/initialized"&&!ready){ready=true;started();}
      object id;if(!msg.TryGetValue("id",out id))continue;
      object result=null;
      switch(method){
       case "initialize":
        string version="2025-06-18";
        var args=msg.ContainsKey("params")?msg["params"] as Dictionary<string,object>:null;
        if(args!=null&&args.ContainsKey("protocolVersion")){
         var requested=Convert.ToString(args["protocolVersion"]);
         if(Array.IndexOf(new[]{"2024-11-05","2025-03-26","2025-06-18","2025-11-25","2026-07-28"},requested)>=0)version=requested;
        }
        result=new{protocolVersion=version,capabilities=new{tools=new{}},serverInfo=new{name="claude-wallpaper",version="2.0.0"}};break;
       case "ping":result=new{};break;
       case "tools/list":result=new{tools=new object[0]};break;
       case "resources/list":result=new{resources=new object[0]};break;
       case "prompts/list":result=new{prompts=new object[0]};break;
      }
      if(result==null)output.WriteLine(codec.Serialize(new{jsonrpc="2.0",id,error=new{code=-32601,message="Method not found"}}));
      else output.WriteLine(codec.Serialize(new{jsonrpc="2.0",id,result}));
     }
    }
   }catch(Exception e){Note("stdio "+e.GetType().Name);}
   finally{ended();}
  });thread.IsBackground=true;thread.Start();
 }
}
}
