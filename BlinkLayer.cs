using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace ClaudeWall {
// Draw the lids in the original illustration's coordinate system. The iris
// stays stationary behind the moving upper lashes and rising lower lid.
internal sealed class BlinkLayer : FrameworkElement {
 readonly BitmapSource art;
 readonly Geometry skin;
 readonly Brush face,lash;
 readonly DispatcherTimer timer=new DispatcherTimer();
 readonly Random rng=new Random();
 readonly ScaleTransform breath=new ScaleTransform();
 readonly RotateTransform tilt=new RotateTransform();
 // The parent origin is near the waist. Pivot a wink at the collar.
 internal readonly RotateTransform Lean=new RotateTransform(0,0,-458);
 readonly DoubleAnimationUsingKeyFrames blink=new DoubleAnimationUsingKeyFrames();
 bool active;
 internal static readonly DependencyProperty Closure=DependencyProperty.Register("Closure",typeof(double),typeof(BlinkLayer),
  new FrameworkPropertyMetadata(0.0,FrameworkPropertyMetadataOptions.AffectsRender));
 public BlinkLayer(BitmapSource source,FrameworkElement body){
  art=source;IsHitTestVisible=false;
  skin=Geometry.Parse("M653,535 Q704,453 774,454 L784,450 789,454 822,475 Q833,537 813,597 Q764,616 708,607 Q667,589 653,535 Z");
  face=new LinearGradientBrush(Color.FromRgb(255,240,234),Color.FromRgb(255,223,212),new Point(.26,.48),new Point(.72,1));
  lash=new LinearGradientBrush(Color.FromRgb(132,57,44),Color.FromRgb(52,27,26),0);
  skin.Freeze();face.Freeze();lash.Freeze();
  var transforms=new TransformGroup();
  transforms.Children.Add(Lean);transforms.Children.Add(breath);transforms.Children.Add(tilt);
  body.RenderTransformOrigin=new Point(.5,.98);
  body.RenderTransform=transforms;
  blink.KeyFrames.Add(new LinearDoubleKeyFrame(0,TimeSpan.Zero));
  blink.KeyFrames.Add(new SplineDoubleKeyFrame(1,TimeSpan.FromMilliseconds(90),new KeySpline(.3,0,.55,1)));
  blink.KeyFrames.Add(new LinearDoubleKeyFrame(1,TimeSpan.FromMilliseconds(145)));
  blink.KeyFrames.Add(new SplineDoubleKeyFrame(0,TimeSpan.FromMilliseconds(285),new KeySpline(.25,0,.4,1)));
  blink.FillBehavior=FillBehavior.Stop;
  blink.Freeze();
  timer.Tick+=(s,e)=>{
   BeginAnimation(Closure,blink);
   timer.Interval=TimeSpan.FromMilliseconds(rng.Next(3300,6900));
  };
 }
 internal void Wink(DoubleAnimationUsingKeyFrames wink){
  timer.Stop();
  BeginAnimation(Closure,wink);
  timer.Interval=TimeSpan.FromMilliseconds(rng.Next(2300,4100));
  timer.Start();
 }
 static DoubleAnimation Cycle(double from,double to){
  var cycle=new DoubleAnimation(from,to,TimeSpan.FromSeconds(2.1)){
   AutoReverse=true,RepeatBehavior=RepeatBehavior.Forever,
   EasingFunction=new SineEase{EasingMode=EasingMode.EaseInOut}};
  Timeline.SetDesiredFrameRate(cycle,24);
  return cycle;
 }
 public void Run(bool enable){
  if(active==enable)return;
  active=enable;
  if(enable){
   breath.BeginAnimation(ScaleTransform.ScaleYProperty,Cycle(1,1.019));
   breath.BeginAnimation(ScaleTransform.ScaleXProperty,Cycle(1,1.006));
   tilt.BeginAnimation(RotateTransform.AngleProperty,Cycle(0,-.45));
   timer.Interval=TimeSpan.FromMilliseconds(rng.Next(2200,4800));
   timer.Start();
  }else{
   timer.Stop();
   BeginAnimation(Closure,null);
   breath.BeginAnimation(ScaleTransform.ScaleYProperty,null);
   breath.BeginAnimation(ScaleTransform.ScaleXProperty,null);
   tilt.BeginAnimation(RotateTransform.AngleProperty,null);
  }
 }
 protected override void OnRender(DrawingContext dc){
  double t=(double)GetValue(Closure);
  if(t<=.001)return;
  dc.PushTransform(new ScaleTransform(ActualWidth/1238,ActualHeight/1257));
  dc.PushOpacity(Math.Min(1,t*5));
  dc.DrawGeometry(face,null,skin);
  var a=new Point(671+10*t,557+25*t);
  var b=new Point(705,498+35*t);
  var c=new Point(779,477+37*t);
  var d=new Point(827-9*t,510+52*t);
  var corner=new StreamGeometry();
  using(var p=corner.Open()){
   p.BeginFigure(new Point(818,473),true,true);
   p.LineTo(new Point(838,469),true,false);
   p.LineTo(new Point(825,480),true,false);
   p.QuadraticBezierTo(new Point(845,494),new Point(869,491),true,false);
   p.QuadraticBezierTo(new Point(838,499),new Point(828,537),true,false);
  }
  dc.DrawGeometry(new SolidColorBrush(Color.FromRgb(247,151,95)),null,corner);
  if(t<.995){
   var opening=new StreamGeometry();
   using(var p=opening.Open()){
    p.BeginFigure(a,true,true);
    p.BezierTo(b,c,d,true,false);
    p.BezierTo(new Point(c.X,c.Y+144*(1-t)),new Point(b.X,b.Y+148*(1-t)),a,true,false);
   }
   dc.PushClip(opening);
   dc.DrawImage(art,new Rect(0,0,1238,1257));
   dc.Pop();
  }
  var lashes=new StreamGeometry();
  using(var p=lashes.Open()){
   p.BeginFigure(a,true,true);
   p.BezierTo(b,c,d,true,false);
   p.QuadraticBezierTo(new Point(d.X+9,d.Y-13),new Point(d.X+30,d.Y-19),true,false);
   p.QuadraticBezierTo(new Point(d.X+4,d.Y-21),new Point(d.X-10,d.Y-31),true,false);
   p.LineTo(new Point(d.X+1,d.Y-40),true,false);
   p.QuadraticBezierTo(new Point(d.X-19,d.Y-33),new Point(d.X-44,d.Y-38),true,false);
   p.LineTo(new Point(d.X-42,d.Y-51),true,false);
   p.LineTo(new Point(d.X-61,d.Y-37),true,false);
   p.QuadraticBezierTo(new Point(702,481+26*t),a,true,false);
  }
  dc.DrawGeometry(lash,null,lashes);
  dc.Pop();dc.Pop();
 }
}
}
