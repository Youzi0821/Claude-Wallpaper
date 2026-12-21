using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace ClaudeWall {
// Hit test in the unanimated view so a nod cannot trigger another stroke.
internal sealed class HeadPat : FrameworkElement {
 readonly Viewbox view;
 readonly FrameworkElement eyes;
 readonly DependencyProperty closure;
 readonly Geometry crown=Geometry.Parse("M182,457 Q259,238 365,135 Q581,-81 855,103 Q1016,167 1006,350 L923,455 Q732,381 588,510 Q378,446 225,559 Z");
 readonly ScaleTransform nod=new ScaleTransform();
 readonly RotateTransform lean=new RotateTransform();
 readonly Stopwatch elapsed=new Stopwatch();
 readonly FrameworkElement owner;
 readonly FrameworkElement hint;
 readonly double w,h;
 const double cheekSize=104;
 readonly Point left=new Point(474,686),right=new Point(768,634);
 const double heartX=151,heartY=318,heartSize=74;
 static readonly Geometry heart=Geometry.Parse("M0,1 C-.35,.72 -1,.28 -1,-.31 C-1,-.91 -.36,-1.15 0,-.59 C.36,-1.15 1,-.91 1,-.31 C1,.28 .35,.72 0,1 Z");
 static readonly Brush blush=new RadialGradientBrush(Color.FromArgb(183,255,99,126),Color.FromArgb(0,255,131,136));
 static readonly Brush pink=new LinearGradientBrush(Color.FromRgb(255,147,167),Color.FromRgb(245,66,105),90);
 static readonly Pen rim=new Pen(Brushes.FloralWhite,.14);
 static readonly DependencyProperty Progress=DependencyProperty.Register("Progress",typeof(double),typeof(HeadPat),
  new FrameworkPropertyMetadata(0.0,FrameworkPropertyMetadataOptions.AffectsRender));
 static readonly DoubleAnimationUsingKeyFrames shut=Keys(120,1,620,1,910,0);
 static readonly DoubleAnimationUsingKeyFrames dip=Keys(175,.958,345,1.005,550,.988,860,1);
 static readonly DoubleAnimationUsingKeyFrames leftLean=Keys(225,-3.3,530,-3.3,940,0);
 static readonly DoubleAnimationUsingKeyFrames rightLean=Keys(225,3.3,530,3.3,940,0);
 static readonly DoubleAnimation floatUp=new DoubleAnimation(0,1,TimeSpan.FromMilliseconds(1120)){FillBehavior=FillBehavior.Stop};
 Point last;
 bool touching;
 int side;

 internal HeadPat(FrameworkElement target,Viewbox viewport,Grid body,FrameworkElement lids,DependencyProperty blink){
  owner=target;view=viewport;eyes=lids;closure=blink;
  w=body.Width;h=body.Height;hint=target.ToolTip!=null?target:viewport;
  IsHitTestVisible=false;
  var motion=(TransformGroup)body.RenderTransform;
  motion.Children.Add(nod);
  motion.Children.Add(lean);
  body.Children.Add(this);
  owner.MouseEnter+=Track;
  owner.PreviewMouseMove+=Track;
  owner.MouseLeave+=(s,e)=>End();
  owner.PreviewMouseDown+=(s,e)=>End();
  owner.AddHandler(Mouse.PreviewMouseWheelEvent,new MouseWheelEventHandler((s,e)=>End()),true);
  owner.ContextMenuOpening+=(s,e)=>End();
  owner.IsMouseCaptureWithinChanged+=(s,e)=>End();
  owner.IsVisibleChanged+=(s,e)=>{if(!owner.IsVisible)End();};
  owner.Unloaded+=(s,e)=>End();
 }
 static DoubleAnimationUsingKeyFrames Keys(params double[] frames){
  var a=new DoubleAnimationUsingKeyFrames{FillBehavior=FillBehavior.Stop};
  for(int i=0;i<frames.Length;i+=2)
   a.KeyFrames.Add(new SplineDoubleKeyFrame(frames[i+1],TimeSpan.FromMilliseconds(frames[i]),new KeySpline(.25,0,.35,1)));
  a.Freeze();
  return a;
 }
 void Track(object sender,MouseEventArgs e){
  if(!owner.IsVisible||!owner.IsLoaded||owner.IsMouseCaptureWithin||e.LeftButton!=MouseButtonState.Released||
     e.RightButton!=MouseButtonState.Released||e.MiddleButton!=MouseButtonState.Released||
     (owner.ContextMenu!=null&&owner.ContextMenu.IsOpen)){End();return;}
  if(view.ActualWidth<=0||view.ActualHeight<=0)return;
  var point=e.GetPosition(view);
  Stroke(new Point(point.X*w/view.ActualWidth,point.Y*h/view.ActualHeight));
 }
 void Stroke(Point p){
  if(!crown.FillContains(p)){End();return;}
  double dx=p.X-last.X;
  if(touching&&(elapsed.ElapsedMilliseconds<370||(p-last).Length<w*.13))return;
  side=(touching?dx:p.X-w*.5)<0?-1:1;
  last=p;touching=true;elapsed.Restart();
  ToolTipService.SetIsEnabled(hint,false);
  eyes.BeginAnimation(closure,shut);
  nod.BeginAnimation(ScaleTransform.ScaleYProperty,dip);
  lean.BeginAnimation(RotateTransform.AngleProperty,side<0?leftLean:rightLean);
  BeginAnimation(Progress,floatUp);
 }
 void End(){
  if(!touching)return;
  touching=false;elapsed.Reset();
  ToolTipService.SetIsEnabled(hint,true);
  eyes.BeginAnimation(closure,null);
  nod.BeginAnimation(ScaleTransform.ScaleYProperty,null);
  lean.BeginAnimation(RotateTransform.AngleProperty,null);
  BeginAnimation(Progress,null);
 }
 static void Heart(DrawingContext dc,double x,double y,double size,double t){
  if(t<=0||t>=1)return;
  double scale=size*Math.Min(1,t*6)*(1+.09*Math.Sin(10*t));
  dc.PushOpacity(Math.Min(1,4*(1-t)));
  dc.PushTransform(new MatrixTransform(scale,0,0,scale,x,y-size*2.55*t));
  dc.DrawGeometry(pink,rim,heart);
  dc.DrawEllipse(Brushes.MistyRose,null,new Point(-.5,-.48),.17,.12);
  dc.Pop();dc.Pop();
 }
 protected override void OnRender(DrawingContext dc){
  double t=(double)GetValue(Progress);
  if(t<=0)return;
  dc.PushOpacity(Math.Min(1,Math.Min(t*7,(1-t)*3)));
  dc.DrawEllipse(blush,null,left,cheekSize,cheekSize*.54);
  dc.DrawEllipse(blush,null,right,cheekSize,cheekSize*.54);
  dc.Pop();
  // Float the hearts on the side opposite the pointer.
  double x=side<0?w-heartX:heartX;
  Heart(dc,x-side*heartSize*.36*Math.Sin(t*Math.PI),heartY,heartSize,t);
  Heart(dc,x+side*heartSize*1.35,heartY+heartSize*.5,heartSize*.61,(t-.18)/.82);
 }
}
}
