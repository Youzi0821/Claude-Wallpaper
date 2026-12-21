using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace ClaudeWall {
internal sealed class GestureLayer : FrameworkElement {
 enum Gesture { Wave, Blossom, Sway, Cheer, Wink }
 readonly Gesture[] order=(Gesture[])Enum.GetValues(typeof(Gesture));
 readonly Random rng=new Random();
 readonly DispatcherTimer timer=new DispatcherTimer();
 readonly BitmapSource art;
 readonly BlinkLayer lids;
 int index;
 Gesture? current;
 static readonly Rect canvas=new Rect(0,0,1238,1257);
 static readonly DependencyProperty Amount=DependencyProperty.Register("Amount",typeof(double),typeof(GestureLayer),
  new FrameworkPropertyMetadata(0.0,FrameworkPropertyMetadataOptions.AffectsRender,(s,e)=>{
   var pose=(GestureLayer)s;
   pose.lids.Lean.Angle=pose.current==Gesture.Wink?5.2*(double)e.NewValue:0;
  }));

 internal GestureLayer(BitmapSource source,BlinkLayer eyes){
  art=source;lids=eyes;
  timer.Tick+=(s,e)=>{
   // Choose from the remaining gestures and avoid a repeat between rounds.
   if(index==order.Length)index=0;
   int pick=rng.Next(index,order.Length);
   if(index==0&&order[pick]==current)pick=(pick+1)%order.Length;
   var next=order[pick];
   order[pick]=order[index];order[index++]=next;
   Play(next);
   timer.Interval=TimeSpan.FromMilliseconds(rng.Next(5100,8200));
  };
 }
 internal void Run(bool enable){
  if(timer.IsEnabled==enable)return;
  lids.Run(enable);
  if(enable){
   timer.Interval=TimeSpan.FromMilliseconds(rng.Next(1600,3000));
   timer.Start();
  }else{
   timer.Stop();
   BeginAnimation(Amount,null);
  }
 }
 static DoubleAnimationUsingKeyFrames Keys(params double[] data){
  var anim=new DoubleAnimationUsingKeyFrames{FillBehavior=FillBehavior.Stop};
  anim.KeyFrames.Add(new LinearDoubleKeyFrame(0,TimeSpan.Zero));
  for(int i=0;i<data.Length;i+=2)
   anim.KeyFrames.Add(new SplineDoubleKeyFrame(data[i+1],TimeSpan.FromMilliseconds(data[i]),new KeySpline(.36,0,.42,1)));
  Timeline.SetDesiredFrameRate(anim,30);
  anim.Freeze();
  return anim;
 }
 static readonly DoubleAnimationUsingKeyFrames wave=Keys(220,-1,440,.8,660,-.85,870,.65,1080,-.4,1300,0);
 static readonly DoubleAnimationUsingKeyFrames blossom=Keys(180,.25,480,1,700,.82,950,.96,1390,0);
 static readonly DoubleAnimationUsingKeyFrames sway=Keys(280,-.55,660,1,1050,-.8,1420,.44,1800,0);
 static readonly DoubleAnimationUsingKeyFrames cheer=Keys(180,1,460,.05,665,.85,1000,0);
 static readonly DoubleAnimationUsingKeyFrames lean=Keys(360,1,740,1,1110,-.1,1320,0);
 static readonly DoubleAnimationUsingKeyFrames wink=Keys(200,0,315,1,630,1,790,0);
 void Play(Gesture next){
  current=next;
  switch(next){
   case Gesture.Wave:BeginAnimation(Amount,wave);break;
   case Gesture.Blossom:BeginAnimation(Amount,blossom);break;
   case Gesture.Sway:BeginAnimation(Amount,sway);break;
   case Gesture.Cheer:BeginAnimation(Amount,cheer);break;
   case Gesture.Wink:lids.Wink(wink);BeginAnimation(Amount,lean);break;
  }
 }

 // Masks follow the original drawing. The hand pivots at the wrist and
 // the locks swing behind the sleeves, leaving the face and ears intact.
 static Geometry Mask(string path){
  var g=Geometry.Parse(path);g.Freeze();return g;
 }
 static Geometry Outside(Geometry g){
  var rest=new CombinedGeometry(GeometryCombineMode.Exclude,new RectangleGeometry(canvas),g);
  rest.Freeze();return rest;
 }
 static readonly Geometry hand=Mask("M318,798 C300,778 247,705 264,687 Q279,671 301,705 L355,781 L372,782 C379,749 386,676 410,684 Q429,686 410,798 L422,827 Q450,868 417,897 Q403,914 346,915 Q305,919 279,877 Q263,854 282,827 L291,804 Q299,793 318,798 Z");
 static readonly Geometry behindHand=Mask("M246,649 Q284,728 310,702 Q359,695 411,678 L431,711 Q403,760 423,805 Q390,832 312,812 Q253,756 246,649 Z");
 static readonly Geometry fringe=Mask("M245,625 Q272,719 362,795 Q248,754 245,625 Z");
 static readonly Geometry palm=Mask("M284,832 Q299,788 339,797 L399,802 Q428,821 431,855 L417,894 Q339,939 283,885 Z");
 static readonly Geometry fist=Mask("M876,877 Q895,832 928,868 C953,889 946,949 950,977 Q920,1004 886,973 L878,953 Q839,961 855,901 Q857,885 876,877 Z");
 static readonly Geometry cuff=Mask("M881,938 L946,921 Q947,986 966,1013 L961,1041 Q938,1034 919,1060 Q891,1005 881,938 Z");
 static readonly Geometry flower=Mask("M784,179 L818,179 L790,137 L831,153 L818,111 L853,140 L854,102 L867,121 L879,105 L892,140 L914,125 L922,157 L951,148 L946,179 L978,182 L964,205 L996,222 L982,233 L1003,258 L968,264 L995,297 L965,295 L979,322 L951,306 L953,345 L921,315 L909,358 L891,316 L865,346 L863,309 L829,314 L844,277 L809,282 L829,248 L785,229 L811,211 Z");
 static readonly Geometry lockL=Mask("M0,735 L132,735 Q177,693 214,671 L263,802 L255,865 Q239,882 251,918 Q223,945 252,991 L287,999 Q233,1060 318,1149 L425,1216 H0 Z");
 static readonly Geometry lockR=Mask("M1042,728 L1091,716 H1238 V1210 H986 L1028,1145 Q1100,1060 1046,992 Z");
 static readonly Geometry center=Outside(Mask("M0,761 L147,761 L206,735 L246,859 L229,973 Q215,1049 309,1158 L335,1213 H0 Z M1067,771 L1110,762 H1238 V1210 H1010 L1047,1153 Q1100,1080 1068,1008 Z"));
 static readonly Geometry star=Mask("M0,-1 Q.13,-.14 .78,0 Q.13,.14 0,1 Q-.13,.14 -.78,0 Q-.13,-.14 0,-1 Z");
 static readonly Brush copper=new LinearGradientBrush(Color.FromRgb(242,127,64),Color.FromRgb(154,57,35),10);
 static readonly Brush amber=new LinearGradientBrush(Color.FromRgb(255,166,97),Color.FromRgb(220,106,53),55);
 static readonly Brush skin=new LinearGradientBrush(Color.FromRgb(255,219,209),Color.FromRgb(238,173,162),90);
 static readonly Pen outline=new Pen(new SolidColorBrush(Color.FromRgb(121,55,40)),4);
 static readonly Pen seam=new Pen(copper,7);
 void Part(DrawingContext dc,Geometry clip,Transform motion=null){
  if(motion!=null)dc.PushTransform(motion);
  dc.PushClip(clip);
  dc.DrawImage(art,canvas);
  dc.Pop();
  if(motion!=null)dc.Pop();
 }
 static void Spark(DrawingContext dc,double x,double y,double radius){
  dc.PushTransform(new MatrixTransform(radius,0,0,radius,x,y));
  dc.DrawGeometry(Brushes.LemonChiffon,new Pen(Brushes.Orange,.09),star);
  dc.Pop();
 }
 protected override void OnRender(DrawingContext dc){
  double a=(double)GetValue(Amount);
  if(Math.Abs(a)<.001){dc.DrawImage(art,canvas);return;}
  if(current==Gesture.Sway){
   Part(dc,lockL,new RotateTransform(5*a,184,754));
   Part(dc,lockR,new RotateTransform(4.8*a,1085,763));
   Part(dc,center);
   return;
  }
  dc.DrawImage(art,canvas);
  switch(current){
   case Gesture.Wave:
    dc.DrawGeometry(copper,seam,hand);
    dc.DrawGeometry(copper,null,behindHand);
    dc.DrawGeometry(amber,outline,fringe);
    dc.DrawGeometry(skin,null,palm);
    dc.PushTransform(new RotateTransform(13*a,372,889));
    dc.DrawGeometry(null,outline,hand);
    dc.Pop();
    Part(dc,hand,new RotateTransform(13*a,372,889));
    break;
   case Gesture.Cheer:
    dc.DrawGeometry(copper,seam,fist);
    dc.DrawGeometry(skin,outline,cuff);
    var raise=new TransformGroup();
    raise.Children.Add(new RotateTransform(-3*a,943,1036));
    raise.Children.Add(new TranslateTransform(0,-50*a));
    dc.PushTransform(raise);
    dc.DrawGeometry(null,outline,fist);
    dc.Pop();
    Part(dc,fist,raise);
    break;
   case Gesture.Blossom:
    dc.PushTransform(new ScaleTransform(1+.14*a,1+.14*a,895,221));
    Part(dc,flower,new RotateTransform(17*a,895,221));
    dc.Pop();
    Spark(dc,863+78*a,245-57*a,55*a);
    Spark(dc,1014+50*a,129-18*a,38*a);
    break;
   case Gesture.Wink:
    if(a>0){
     Spark(dc,1072+14*a,370-65*a,88*a);
     Spark(dc,1160,398-16*a,43*a);
    }
    break;
  }
 }
}
}
