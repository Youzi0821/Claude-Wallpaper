using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Effects;
using System.Reflection;

namespace ClaudeWall {
internal sealed class Mascot : Grid {
 GestureLayer poses;
 bool enabled=true;
 internal bool IdleEnabled{
  set{enabled=value;UpdateMotion();}
 }
 internal void UpdateMotion(){
  poses.Run(enabled&&IsVisible&&IsLoaded&&!IsMouseOver&&!IsMouseCaptured
    &&(ContextMenu==null||!ContextMenu.IsOpen));
 }
 // Clip only the connected white backdrop and the gaps between hair strands.
 // The source artwork stays intact, including the white clothing and highlights.
 static BitmapSource Cutout(BitmapSource source){
  int w=source.PixelWidth,h=source.PixelHeight;
  byte[] rgb=new byte[w*h*4];
  new FormatConvertedBitmap(source,PixelFormats.Bgra32,null,0).CopyPixels(rgb,w*4,0);
  int[] queue=new int[w*h];int head=0,tail=0;
  Action<int> visit=i=>{
   int k=4*i;
   if(rgb[k+3]==0||Math.Min(rgb[k],Math.Min(rgb[k+1],rgb[k+2]))<229)return;
   rgb[k+3]=0;queue[tail++]=i;
  };
  visit(0);
  foreach(var p in new[]{new Point(168,544),new Point(154,805),new Point(86,1049),
    new Point(185,935),new Point(1148,916),new Point(1138,1116),new Point(173,1173),
    new Point(1196,1123),new Point(153,1092),new Point(425,1190)}){
   visit((int)(p.Y*h/1257)*w+(int)(p.X*w/1238));
  }
  while(head<tail){
   int i=queue[head++];
   if(i%w!=0)visit(i-1);
   if(i%w!=w-1)visit(i+1);
   if(i>=w)visit(i-w);
   if(i<w*(h-1))visit(i+w);
  }
  // Feather just the outside edge, keeping white sleeves and eye highlights opaque.
  for(int i=w+1;i<w*(h-1)-1;i++){
   int k=4*i;
   if(rgb[k+3]!=0&&(rgb[k-1]==0||rgb[k+7]==0||rgb[k-4*w+3]==0||rgb[k+4*w+3]==0)){
    int light=Math.Min(rgb[k],Math.Min(rgb[k+1],rgb[k+2]));
    if(light>112)rgb[k+3]=(byte)Math.Max(1,(229-light)*2);
   }
  }
  var result=BitmapSource.Create(w,h,96,96,PixelFormats.Bgra32,null,rgb,w*4);
  result.Freeze();return result;
 }
 internal static Mascot Create(){
  var source=new BitmapImage();
  using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Mascot.png")){
   source.BeginInit();source.CacheOption=BitmapCacheOption.OnLoad;
   source.StreamSource=stream;source.DecodePixelWidth=800;source.EndInit();source.Freeze();
  }
  var art=Cutout(source);
  var card=new Mascot{Cursor=Cursors.Hand,ToolTip="移到头顶摸摸头 · 单击壁纸设置 · 拖动移动 · 滚轮缩放 · 右键更多",
   Effect=new DropShadowEffect{Color=Colors.Black,BlurRadius=5,ShadowDepth=2,Direction=270,Opacity=0.38}};
  var body=new Grid{Width=1238,Height=1257,UseLayoutRounding=false};
  var lids=new BlinkLayer(art,body);
  var poses=card.poses=new GestureLayer(art,lids);
  RenderOptions.SetBitmapScalingMode(body,BitmapScalingMode.HighQuality);
  body.Children.Add(poses);
  body.Children.Add(lids);
  var view=new Viewbox{Child=body,Margin=new Thickness(6),Stretch=Stretch.Uniform};
  card.Children.Add(view);
  System.Windows.Automation.AutomationProperties.SetName(card,"更换壁纸");
  view.RenderTransformOrigin=new Point(.5,.5);
  card.Loaded+=(s,e)=>card.UpdateMotion();
  card.Unloaded+=(s,e)=>poses.Run(false);
  card.IsVisibleChanged+=(s,e)=>card.UpdateMotion();
  card.IsMouseCapturedChanged+=(s,e)=>card.UpdateMotion();
  card.ContextMenuOpening+=(s,e)=>poses.Run(false);

  card.MouseEnter+=(s,e)=>{card.UpdateMotion();view.RenderTransform=new ScaleTransform(1.05,1.05);};
  card.MouseLeave+=(s,e)=>{view.RenderTransform=Transform.Identity;card.UpdateMotion();};
  new HeadPat(card,view,body,lids,BlinkLayer.Closure);
  return card;
 }
}
}
