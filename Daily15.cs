// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Automation;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Threading.Tasks;
partial class Browser {

 // A keyboard-usable vertical list. Rebuild only while it is on screen.
 Action refreshList15;bool stay15,refreshPending15,layoutPending15;
 void RefreshList15(){
  if(panel!=10||refreshList15==null||refreshPending15)return;
  refreshPending15=true;w.Dispatcher.BeginInvoke(DispatcherPriority.Background,new Action(()=>{
   refreshPending15=false;if(!closing12&&panel==10&&refreshList15!=null)refreshList15();
  }));
 }
 void Arrange15(){
  RefreshList15();if(layoutPending15)return;
  layoutPending15=true;w.Dispatcher.BeginInvoke(DispatcherPriority.Loaded,new Action(()=>{
   layoutPending15=false;if(closing12)return;Rows32();
   var scroll=Get<ScrollViewer>("TabScroll");
   bool small=w.ActualWidth<840;
   PrivateBadge15(small);
   double space=Math.Max(150,w.ActualWidth-(small?(priv?394:345):432));
   scroll.MaxWidth=space;
   B("OpenTabs12").ToolTip="Все вкладки · "+tabs.Count+" (Ctrl+Shift+A)";
   if(tabs.Count>24){if(dirty29)BuildStrip();else Window29(true,false);return;}
   var visible=tabs.Where(t=>t.Capsule.Visibility==Visibility.Visible).ToList();
   int pins=visible.Count(t=>t.Pinned),regular=visible.Count-pins;
   var headers=bar32.Children.OfType<Button>().ToList();
   foreach(var b in headers){b.MaxWidth=bar32.two?bar32.slot-4:small?71:132;b.Padding=new Thickness(small?5:8,5,small?5:8,5);((TextBlock)b.Content).MaxWidth=b.MaxWidth-2*b.Padding.Left;}
   double width=Math.Min(154,Math.Max(46,Math.Floor((space-headers.Sum(b=>b.MaxWidth+4)-pins*(small?48:82))/Math.Max(1,regular))-33));
   foreach(var t in visible){
    t.Label.Width=bar32.two?bar32.slot-(t.Pinned?9:33):t.Pinned?(small?40:74):width;
    t.Label.Padding=new Thickness(t.Label.Width<90?4:8,2,t.Label.Width<90?4:8,2);
    Fit15(t);
   }
   if(current!=null&&!current.Closed)current.Head.BringIntoView();
  }));
 }
 void Fit15(Tab t){
  double width=t.Label.Width-2*t.Label.Padding.Left;
  var text=t.Label.Content as TextBlock;var line=t.Label.Content as StackPanel;
  if(line!=null){text=line.Children.OfType<TextBlock>().FirstOrDefault();width-=22;}
  if(text!=null){
   text.MaxWidth=Math.Max(1,width);text.Visibility=width<16?Visibility.Collapsed:Visibility.Visible;
   if(t.Pinned&&width<40&&line==null)text.Text="◆";
   else if(t.Pinned&&text.Text=="◆")text.Text="◆  "+Convert.ToString(t.Label.ToolTip);
  }
  t.X.Opacity=t==current||t.Head.IsMouseOver||t.X.IsKeyboardFocused?1:.55;
 }
 void SideActions15(Button b,Tab t){
  b.ContextMenu=Menu293();
    var sidePair=Choice("Открыть справа",()=>Start17(t));b.ContextMenu.Items.Add(sidePair);
  b.ContextMenu.Opened+=delegate{sidePair.IsEnabled=t!=current&&ready17(t)&&ready17(current);};
  b.ContextMenu.Items.Add(Choice(t.Pinned?"Открепить":"Закрепить",()=>{if(!t.Closed)Pin(t);}));
  if(!priv&&t.Group!="")b.ContextMenu.Items.Add(Choice("Сохранить группу…",()=>CollectionEditor15(t.Group)));
  b.ContextMenu.Items.Add(Choice("Закрыть вкладку",()=>Close(t)));
  b.PreviewMouseDown+=(s,e)=>{if(e.ChangedButton==MouseButton.Middle){e.Handled=true;Close(t);}};
 }
 DispatcherTimer find15=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(165)};
 bool exact15,word15;
 int findVersion15;
 void InitFind15(){
  var box=Get<TextBox>("Term");box.MaxLength=512;AutomationProperties.SetName(box,"Найти на странице");
  box.TextChanged+=delegate{if(Get<UIElement>("SearchBar").IsVisible)DelayFind15();};
  find15.Tick+=delegate{find15.Stop();if(Get<UIElement>("SearchBar").IsVisible)Search(0);};
  B("Exact15").Click+=delegate{exact15=!exact15;DelayFind15();};
  B("Word15").Click+=delegate{word15=!word15;DelayFind15();};
  w.Closed+=delegate{find15.Stop();};
 }
 void DelayFind15(){
  findVersion15++;find15.Stop();last="";
  B("Exact15").Background=Ink(exact15?"#693952":"#252532");B("Word15").Background=Ink(word15?"#235040":"#252532");
  Get<TextBlock>("Count").Text="";
  var c=Core(current);if(c==null)return;
  if(Get<TextBox>("Term").Text==""){try{c.Find.Stop();}catch(InvalidOperationException){}return;}
  find15.Start();
 }
 void Match15(Tab t){
  if(t!=current||t.Closed||last==""||!Get<UIElement>("SearchBar").IsVisible)return;
  var c=Core(t);if(c==null)return;
  var count=c.Find.MatchCount;int i=c.Find.ActiveMatchIndex;
  Get<TextBlock>("Count").Text=count==0?"Нет совпадений":i>0?i+" из "+count:"Найдено  "+count;
 }
 async Task SearchAsync(int step){
  find15.Stop();var c=Core(current);var tab=current;var text=Get<TextBox>("Term").Text;if(c==null||text==""||!Get<UIElement>("SearchBar").IsVisible)return;
  int token=findVersion15;
  if(last!=text){
   var opts=c.Environment.CreateFindOptions();opts.FindTerm=text;opts.ShouldHighlightAllMatches=true;opts.SuppressDefaultFindDialog=true;opts.IsCaseSensitive=exact15;opts.ShouldMatchWord=word15;
   last=text;await c.Find.StartAsync(opts);
   if(token!=findVersion15||Core(tab)!=c||current!=tab)return;
  }else if(step<0)c.Find.FindPrevious();else if(step>0)c.Find.FindNext();
  Match15(tab);
 }

 void AutomationProperties15(Tab t,string title){
  AutomationProperties.SetName(t.Label,title);
  AutomationProperties.SetName(t.X,"Закрыть вкладку "+title);
 }
 void Placeholder15(TextBox box,string title){
  var text=Text(title,13,"#ADA6C1");text.Measure(new Size(300,40));text.Arrange(new Rect(text.DesiredSize));
  var hint=new VisualBrush(text){Stretch=Stretch.None,AlignmentX=AlignmentX.Left,AlignmentY=AlignmentY.Center,Transform=new TranslateTransform(10,0)};
  Action style=()=>box.Background=box.Text.Length==0?(Brush)hint:Brushes.Transparent;
  style();box.TextChanged+=delegate{style();};
 }
 async Task FindTest15(){
  Keys(Key.F,ModifierKeys.Control);
  var box=Get<TextBox>("Term");box.Text="мимо";box.Text="радио";
  var c=Core(current);
  for(int n=0;n<60&&c.Find.MatchCount<3;n++)await Task.Delay(50);
  Log7("find "+c.Find.MatchCount+" "+c.Find.ActiveMatchIndex);
  OK7(c.Find.MatchCount>=2,"15 incremental find latest query");
  int before=c.Find.ActiveMatchIndex;Keys(Key.F3,0);await Task.Delay(330);
  Log7("next "+c.Find.ActiveMatchIndex+" of "+c.Find.MatchCount);OK7(c.Find.ActiveMatchIndex!=before,"15 next match");
  Keys(Key.F3,ModifierKeys.Shift);await Task.Delay(330);
  OK7(c.Find.ActiveMatchIndex==before,"15 previous match");
  box.Text="РАДИО";Click("Exact15");await Task.Delay(600);
  OK7(c.Find.MatchCount==0&&exact15,"15 case sensitive");
  Click("Exact15");box.Text="ради";Click("Word15");await Task.Delay(550);
  OK7(c.Find.MatchCount==0&&word15,"15 whole words");
  Click("Word15");await Task.Delay(550);
  OK7(c.Find.MatchCount>=2,"15 match partial word");
  await Capture(c,-1,"LUMAKI-15-Find.png");
  box.Clear();await Task.Delay(180);OK7(last==""&&Get<TextBlock>("Count").Text=="","15 clear highlighting");EndFind();
 }
}