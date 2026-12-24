// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

partial class Browser {
 // Keep the same children and event routes. In two-row mode each pair shares a column.
 sealed class StripPanel32:StackPanel{
  internal bool two; internal double slot=108,band=38;
  Size Flow(bool place){
   double x=0;int row=0;
   foreach(UIElement child in Children){
    if(child.Visibility==Visibility.Collapsed)continue;
    var element=child as FrameworkElement;
    bool spacer=element!=null&&Equals(element.Tag,"gap32");
    if(spacer&&row==1){row=0;x+=slot;}
    double width=spacer?element.Width:slot;
    if(place)child.Arrange(new Rect(x,row*band,width,band));
    else child.Measure(new Size(width,band));
    if(spacer)x+=width;else if(++row==2){row=0;x+=slot;}
   }
   return new Size(x+(row==1?slot:0),band*2);
  }
  protected override Size MeasureOverride(Size size){return two?Flow(false):base.MeasureOverride(size);}
  protected override Size ArrangeOverride(Size size){if(!two)return base.ArrangeOverride(size);Flow(true);return size;}
 }
 StripPanel32 bar32;
 void InitStrip32(){
  bar32=new StripPanel32{Orientation=Orientation.Horizontal};
  Get<ScrollViewer>("TabScroll").Content=bar32;
 }
 bool Two32{get{return Active30.two&&!vertical16&&!quiet17&&!full&&tabs.Count>=2&&w.ActualWidth>=840;}}
 void Rows32(){
  if(bar32==null||chrome==null)return;
  bool two=Two32;
  int height=TabHeight30;
  bool change=two!=bar32.two;bar32.two=two;
  double space=Math.Max(150,w.ActualWidth-432);
  double slot=tabs.Count>24?slot29:Math.Max(102,Math.Min(184,Math.Floor(space/Math.Max(1,Math.Ceiling(bar32.Children.Cast<UIElement>().Count(x=>x.Visibility!=Visibility.Collapsed)/2.0)))));
  if(change||bar32.band!=height+5||bar32.slot!=slot){bar32.slot=slot;bar32.band=height+5;bar32.InvalidateMeasure();}
  int extra=two?height+5:0;
  Get<Grid>("Strip").Height=height+15+extra;chrome.CaptionHeight=height+9+extra;
  if(change)start29=finish29=-1;
 }
 bool gesture32;int threshold32=48;
 int[] actions32={0,1,2,3};
 string[] actionNames32={"Назад","Вперёд","Новая вкладка","Закрыть вкладку"};
 string[] arrows32={"←","→","↑","↓"};
 Tab held32;Point origin32;Button source32;
 string GesturePath32{get{return System.IO.Path.Combine(folder,"gestures32.txt");}}
 void CancelGesture32(){
  var b=source32;held32=null;source32=null;
  if(b!=null&&b.IsMouseCaptured)b.ReleaseMouseCapture();
 }
 int Direction32(Point start,Point end){
  double dx=end.X-start.X,dy=end.Y-start.Y;
  if(Math.Max(Math.Abs(dx),Math.Abs(dy))<threshold32)return -1;
  if(Math.Abs(dx)>Math.Abs(dy)*1.5)return dx<0?0:1;
  if(Math.Abs(dy)>Math.Abs(dx)*1.5)return dy<0?2:3;
  return -1;
 }
 bool Gesture32(Tab target,int dir){
  if(!gesture32||target==null||current!=target||target.Closed||dir<0||dir>3||closing12||Keyboard.Modifiers!=ModifierKeys.None)return false;
  switch(actions32[dir]){
   case 0:case 1:string id=actions32[dir]==0?"Back":"Next";if(!B(id).IsEnabled)return false;Click(id);break;
   case 2:NewTab();break;
   case 3:if(target.Pinned||tabs.Count<=1||target.Starting14)return false;Close(target);break;
  }
  return true;
 }
 void Init32(){
  if(!priv)try{
   if(PlainFile16(GesturePath32)&&System.IO.File.Exists(GesturePath32)&&new System.IO.FileInfo(GesturePath32).Length<=48){
    int[] a=System.IO.File.ReadAllText(GesturePath32).Split(',').Select(int.Parse).ToArray();
    if(a.Length==6&&(a[0]==1||a[0]==0)&&new[]{32,48,72}.Contains(a[1])&&a.Skip(2).OrderBy(n=>n).SequenceEqual(new[]{0,1,2,3})){
     threshold32=a[1];actions32=a.Skip(2).ToArray();gesture32=a[0]==1;
    }
   }
  }catch(Exception){}
  foreach(var id in new[]{"Back","Next","Refresh","Home","RailToggle"}){
   var b=B(id);
   b.PreviewMouseRightButtonDown+=(sender,e)=>{
    if(!gesture32||Mouse.Captured!=null||Keyboard.Modifiers!=ModifierKeys.None||e.LeftButton!=MouseButtonState.Released||e.MiddleButton!=MouseButtonState.Released||!b.IsEnabled||b.ContextMenu!=null)return;
    var point=e.GetPosition(w);
    if(!b.CaptureMouse())return;
    held32=current;source32=b;origin32=point;
   };
   b.PreviewMouseRightButtonUp+=(sender,e)=>{
    if(source32!=b)return;
    var t=held32;int direction=Direction32(origin32,e.GetPosition(w));
    CancelGesture32();if(direction<0)return;
    e.Handled=true;Gesture32(t,direction);
   };
   b.LostMouseCapture+=delegate{if(source32==b)CancelGesture32();};
  }
  w.Deactivated+=delegate{CancelGesture32();};
  w.PreviewMouseDown+=(s,e)=>{if(source32!=null&&e.ChangedButton!=MouseButton.Right)CancelGesture32();};
  w.PreviewMouseWheel+=delegate{CancelGesture32();};
 }
 void SetGesture32(bool on,int distance,int[] bindings){
  CancelGesture32();
  if(!priv)try{
   if(!PlainFile16(GesturePath32))throw new System.IO.IOException();
   Write16(GesturePath32,String.Join(",",new[]{on?1:0,distance}.Concat(bindings)));
  }catch(Exception){Note("Запись не удалась. Настройки не изменены.");return;}
  gesture32=on;threshold32=distance;actions32=bindings;ShowPanel(34);
 }
 void Gestures32(){
  Get<TextBlock>("PanelTitle").Text="Жесты мышью";
  Row(gesture32?"✓  Жесты включены":"○  Включить жесты",()=>SetGesture32(!gesture32,threshold32,actions32));
  Note("Начните на кнопке боковой панели, «Назад», «Вперёд», «Обновить» или «Домой». Зажмите правую кнопку, проведите в одну сторону и отпустите. Esc отменяет жест.");
  Note("На сайтах и вкладках жестов нет. Закреплённую и последнюю вкладки жест не закроет.");
  if(priv)Note("Изменения только для этого окна.");
  Row("Порог движения · "+threshold32+" DIP",()=>SetGesture32(gesture32,threshold32==32?48:threshold32==48?72:32,actions32));
  Note("Выберите направление, чтобы поменять команды местами.");
  foreach(int i in Enumerable.Range(0,4)){
   Row(arrows32[i]+"    "+actionNames32[actions32[i]],()=>{
    Items.Children.Clear();Note("Команда для "+arrows32[i]);
    foreach(int n in Enumerable.Range(0,4)){
     Row((actions32[i]==n?"✓  ":"")+actionNames32[n],()=>{
      var next=(int[])actions32.Clone();next[Array.IndexOf(actions32,n)]=actions32[i];next[i]=n;SetGesture32(gesture32,threshold32,next);
     });
    }
    Row("Отмена",()=>ShowPanel(34));
   });
  }
 }
}