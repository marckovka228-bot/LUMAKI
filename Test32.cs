// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Diagnostics;
partial class Browser{
 async Task Verify32(string site){
  w.Width=1160;w.Height=704;await Idle29();
  if(restart7){
   NewTab();await Idle29();
   OK7(gesture32&&threshold32==72&&actions32[0]==1&&bar32.two&&Read32().ContainsKey("Чтение"),"32 restart");
   ShowPanel(31);Use30("sets");await Shot("Layouts32");OK7(Modify32("Чтение",null)&&!Read32().Any(),"32 delete layout");
   ShowPanel(-1);return;
  }
  OK7(!gesture32&&!Active30.two&&!Gesture32(current,2),"32 defaults");
  ShowPanel(34);SetGesture32(true,48,new[]{0,1,2,3});
  await Shot("Gestures32");ShowPanel(-1);
  var p=new Point(210,104);
  OK7(Direction32(p,p)==-1&&Direction32(p,new Point(257,104))==-1&&Direction32(p,new Point(266,170))==-1,"32 ordinary click jitter diagonal");
  OK7(Direction32(p,new Point(130,105))==0&&Direction32(p,new Point(290,104))==1&&Direction32(p,new Point(210,54))==2&&Direction32(p,new Point(210,154))==3,"32 four directions");
  held32=current;OK7(Keys(Key.Escape,0)&&held32==null,"32 escape");
  var normal=current;OK7(!Gesture32(current,3)&&Gesture32(current,2)&&tabs.Count==2,"32 new and last protected");
  Pin(current);OK7(!Gesture32(current,3),"32 pinned protected");Pin(current);OK7(Gesture32(current,3)&&current==normal,"32 close");
  var c=await Visit(site);await Visit(site+"?next");
  OK7(Gesture32(current,0),"32 back command");
  for(int i=0;i<90&&(current.Busy||c.Source!=site);i++)await Task.Delay(50);
  OK7(c.Source==site&&Gesture32(current,1),"32 back works and forward command");
  for(int i=0;i<90&&(current.Busy||c.Source!=site+"?next");i++)await Task.Delay(50);
  OK7(c.Source==site+"?next","32 forward");
  var second=New31(1);await Visit(site+"?other");NewTab();NewTab();await Idle29();
  ShowPanel(31);Use30("double");await Idle29();
  OK7(bar32.two&&second.Label.TranslatePoint(new Point(),w).Y>normal.Label.TranslatePoint(new Point(),w).Y+21,"32 two rows");
  OK7(Modify32(null,"Первый")&&!Modify32(null,"Первый")&&!Modify32(null,"../x")&&Modify32("Первый","Чтение"),"32 add rename validation");
  OK7(!System.IO.File.ReadAllText(LayoutFile32).Contains("https"),"32 layout no urls");
  await Shot("Editor32");Keys(Key.Escape,0);await Idle29();OK7(!bar32.two,"32 preview cancelled");
  ShowPanel(31);Use30("sets");Items.Children.OfType<DockPanel>().Last().Children.OfType<Button>().Last().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  OK7(Commit30()&&saved30.two,"32 apply named");
  w.Width=730;await Idle29();OK7(!bar32.two&&B("Add").IsVisible,"32 narrow fallback");w.Width=1160;await Idle29();
  OK7(bar32.two&&Hit(second.Label.TranslatePoint(new Point(8,9),w).X,second.Label.TranslatePoint(new Point(8,9),w).Y)!=2,"32 second row interactive");
  Layout16(true);await Idle29();OK7(!bar32.two&&column16.IsVisible,"32 vertical collapse");Layout16(false);await Idle29();OK7(bar32.two,"32 horizontal returns");await GapCheck291();await CheckGap292(false);await Idle29();
  OK7(bar32.two&&!vertical16,"32 standard menu preserved");
  SetGesture32(true,72,new[]{1,0,2,3});ShowPanel(-1);
  OK7(Keys32(Key.K,ModifierKeys.Control|ModifierKeys.Shift)&&prefs,"32 keyboard search");
  var input=Get<TextBox>("Filter");input.Text="свайп";await Idle29();
  var cards=Get<StackPanel>("Cards");
  OK7(cards.Children.OfType<Button>().Count()==1&&cards.Children.OfType<Button>().First().IsEnabled,"32 synonym");
  OK7(Keys32(Key.Down,0)&&cards.Children.OfType<Button>().First().IsKeyboardFocused,"32 keyboard select");
  input.Focus();input.Text="панел";await Idle29();
  OK7(cards.Children.OfType<Button>().Any()&&cards.Children.OfType<Border>().Any(),"32 unified results");await Shot("Commands32");
  input.Text="скриншот";await Idle29();OK7(cards.Children.OfType<Button>().Any(btn=>!btn.IsEnabled),"32 disabled");
  HidePrefs();Select(normal);await Idle29();OK7(Start17(second),"32 split start");
  var sw=Stopwatch.StartNew();
  for(int i=tabs.Count;i<300;i++){var t=CreateTab12();t.Deferred=true;t.Url=site+"?lazy"+i;t.SavedTitle15="Лист "+i;Update(t);}
  BuildStrip();await Idle29();long build=sw.ElapsedMilliseconds;var scroll=Get<ScrollViewer>("TabScroll");
  int peak=0;sw.Restart();
  for(int i=0;i<10;i++){scroll.ScrollToHorizontalOffset(scroll.ScrollableWidth*i/9);await Idle29();peak=Math.Max(peak,tabs.Count(t=>t.Head!=null));}
  Log7("32 300 tabs build ms "+build+" 10 scroll ms "+sw.ElapsedMilliseconds+" max mounted "+peak+" managed MiB "+GC.GetTotalMemory(false)/1048576+" app working set MiB "+Process.GetCurrentProcess().WorkingSet64/1048576);
  OK7(peak<=34&&tabs.Last().Label!=null&&paired17(normal)&&tabs.Count(t=>Core(t)!=null)==2,"32 bounded and split");
  End17();var tail=tabs.Last();tail.Deferred=false;tail.Home=true;Select(tail);await Idle29();
  var pos=tail.Label.TranslatePoint(new Point(),scroll);
  OK7(pos.X>=-2&&pos.X+tail.Label.ActualWidth<scroll.ViewportWidth+3,"32 far visible");
  MoveGroup(tabs[107],"Рисунки");Fold("Рисунки");await Idle29();OK7(strip29.Contains("Рисунки"),"32 groups");Fold("Рисунки");
  Select(second);await Idle29();OK7(second.Box==1&&B("Identity31").IsVisible,"32 container indicator");
  await Shot("Rows32");
  var hidden=NewWindow(true);try{
   hidden.w.Width=990;hidden.NewTab();hidden.ShowPanel(31);hidden.Use30("double");hidden.Commit30();await hidden.Idle29();
   OK7(hidden.bar32.two&&!hidden.Read32().Any()&&!hidden.gesture32,"32 private layout isolated");
  }finally{hidden.w.Close();}
 }
}