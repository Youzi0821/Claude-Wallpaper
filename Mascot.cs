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
 BlinkLayer lids;
 bool enabled=true;
 internal bool IdleEnabled{
  set{enabled=value;UpdateMotion();}
 }
 internal void UpdateMotion(){
  lids.Run(enabled&&IsVisible&&IsLoaded&&!IsMouseOver&&!IsMouseCaptured
    &&(ContextMenu==null||!ContextMenu.IsOpen));
 }
 // Clip only the connected white backdrop and the gaps between hair strands.
 // The source artwork stays intact, including the white clothing and highlights.
 static ImageBrush Mask(BitmapSource source){
  int w=source.PixelWidth,h=source.PixelHeight;
  byte[] rgb=new byte[w*h*4],alpha=new byte[w*h*4];
  new FormatConvertedBitmap(source,PixelFormats.Bgra32,null,0).CopyPixels(rgb,w*4,0);
  int[] queue=new int[w*h];int head=0,tail=0;
  for(int k=3;k<alpha.Length;k+=4)alpha[k]=255;
  Action<int> visit=i=>{
   int k=4*i;
   if(alpha[k+3]==0||Math.Min(rgb[k],Math.Min(rgb[k+1],rgb[k+2]))<229)return;
   alpha[k+3]=0;queue[tail++]=i;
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
  var mask=new ImageBrush(BitmapSource.Create(w,h,96,96,PixelFormats.Pbgra32,null,alpha,w*4));
  mask.Freeze();return mask;
 }
 internal static Mascot Create(){
  var source=new BitmapImage();
  using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Mascot.png")){
   source.BeginInit();source.CacheOption=BitmapCacheOption.OnLoad;
   source.StreamSource=stream;source.DecodePixelWidth=480;source.EndInit();source.Freeze();
  }
  var image=new Image{Source=source,Stretch=Stretch.Fill,OpacityMask=Mask(source),
   HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,
   Width=80*source.PixelWidth/(double)source.PixelHeight,Height=80};
  RenderOptions.SetBitmapScalingMode(image,BitmapScalingMode.HighQuality);
  var card=new Mascot{Cursor=Cursors.Hand,ToolTip="单击更换壁纸 · 拖动调整位置 · 滚轮缩放 · 右键选择大小",
   Effect=new DropShadowEffect{Color=Colors.Black,BlurRadius=5,ShadowDepth=2,Direction=270,Opacity=0.38}};
  var body=new Grid{Width=image.Width,Height=image.Height};
  var lids=card.lids=new BlinkLayer(source,body);
  body.Children.Add(image);
  body.Children.Add(lids);
  var view=new Viewbox{Child=body,Margin=new Thickness(6),Stretch=Stretch.Uniform};
  card.Children.Add(view);
  System.Windows.Automation.AutomationProperties.SetName(card,"更换壁纸");
  view.RenderTransformOrigin=new Point(.5,.5);
  card.Loaded+=(s,e)=>card.UpdateMotion();
  card.Unloaded+=(s,e)=>lids.Run(false);
  card.IsVisibleChanged+=(s,e)=>card.UpdateMotion();
  card.IsMouseCapturedChanged+=(s,e)=>card.UpdateMotion();
  card.ContextMenuOpening+=(s,e)=>lids.Run(false);

  card.MouseEnter+=(s,e)=>{card.UpdateMotion();view.RenderTransform=new ScaleTransform(1.05,1.05);};
  card.MouseLeave+=(s,e)=>{view.RenderTransform=Transform.Identity;card.UpdateMotion();};
  return card;
 }
}
}
