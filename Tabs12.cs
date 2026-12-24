// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Automation;
partial class Browser{
 System.Windows.Threading.DispatcherTimer delay28;
 void Stop28(){if(delay28!=null){delay28.Stop();delay28=null;}}
 void Later28(Action cb){
  Stop28();var timer=new System.Windows.Threading.DispatcherTimer(System.Windows.Threading.DispatcherPriority.Input){Interval=TimeSpan.FromMilliseconds(120)};
  delay28=timer;timer.Tick+=delegate{timer.Stop();if(timer==delay28){delay28=null;cb();}};timer.Start();
 }
 void OpenList12(){
  Get<TextBlock>("PanelTitle").Text="Вкладки  ·  "+tabs.Count;
  var filter=Field09("Поиск по вкладкам","");
  Placeholder15(filter,"Поиск по вкладкам");
  var keep=ActionButton("",()=>{stay15=!stay15;ShowPanel(10);});
  keep.Content=stay15?"✓  Оставлять список открытым":"Оставлять список открытым";keep.FontSize=12;keep.Background=Ink(stay15?"#244439":"#292736");keep.Foreground=Ink(stay15?"#9DF7C4":"#D4CBDC");Items.Children.Add(keep);
  var body=new StackPanel();Items.Children.Add(body);
  int offset=0;Tab first=null;Action render=null;render=()=>{
   Stop28();body.IsEnabled=true;int found=0;
   Get<TextBlock>("PanelTitle").Text="Вкладки  ·  "+tabs.Count;first=null;body.Children.Clear();
   string term=filter.Text.Trim();
   foreach(var candidate in tabs.ToArray()){
    Tab t=candidate;
    string caption=t.Deferred?(t.SavedTitle15!=""?t.SavedTitle15:new Uri(t.Url).IdnHost):t.Home?"Новая вкладка":t.Caption29;
    if((caption+" "+t.Url+" "+t.Group).IndexOf(term,StringComparison.CurrentCultureIgnoreCase)<0)continue;
    if(found++<offset||found>offset+14)continue;
    if(first==null)first=t;
    string detail=t.Pinned?"Закреплено":t.Group;
    if(t.Deferred)detail+=(detail==""?"":"  ·  ")+"Спит";
    if(!t.Home&&Web(t.Url))detail+=(detail==""?"":"  ·  ")+new Uri(t.Url).IdnHost;
    var b=ActionButton(caption,()=>Select(t));
    var row=new DockPanel{Width=225};
    var glyph=Symbol(t==current?"\uE73E":t.Pinned?"\uE718":t.Deferred?"\uE823":"\uE8A5");glyph.Width=27;
    if(t.Icon!=null&&t!=current&&!t.Home)row.Children.Add(new Image{Source=t.Icon,Width=18,Height=18,Margin=new Thickness(0,0,9,0)});else row.Children.Add(glyph);
    var stack=new StackPanel();var title=Text(caption,13);title.TextWrapping=TextWrapping.NoWrap;title.TextTrimming=TextTrimming.CharacterEllipsis;
    stack.Children.Add(title);
    if(detail!=""){var small=Text(detail,11,"#C5BCCF");small.TextWrapping=TextWrapping.NoWrap;small.TextTrimming=TextTrimming.CharacterEllipsis;stack.Children.Add(small);}
    row.Children.Add(stack);b.Content=row;b.Background=Ink(t==current?"#473046":"#262532");b.ToolTip=t.Deferred||!t.Home?t.Url:caption;AutomationProperties.SetName(b,caption);
    SideActions15(b,t);body.Children.Add(b);
   }
   if(first==null&&offset>0){offset=0;render();return;}
   if(found>14){
    Action<int> move=d=>{offset+=d;render();Get<ScrollViewer>("SideScroll").ScrollToTop();filter.Focus();};
    if(offset>0)body.Children.Add(ActionButton("← Предыдущие",()=>move(-14)));
    body.Children.Add(Text((offset+1)+"–"+Math.Min(found,offset+14)+" из "+found,12));
    if(found>offset+14)body.Children.Add(ActionButton("Следующие →",()=>move(14)));
   }
   if(first==null)body.Children.Add(Text("Совпадений нет",13,"#BBB7CA"));
  };
  filter.TextChanged+=delegate{offset=0;if(tabs.Count>24){body.IsEnabled=false;Later28(render);}else render();};filter.KeyDown+=(s,e)=>{if(e.Key==Key.Enter&&delay28!=null)render();if(e.Key==Key.Enter&&first!=null&&!first.Closed){Select(first);e.Handled=true;}};
  refreshList15=render;render();Saved15();Note("Ctrl + 1…8   ·   По номеру\nCtrl + 9   ·   Последняя\nCtrl + Shift + PgUp / PgDn   ·   Переставить");filter.Focus();
 }
 void DropTab12(Tab t,string group,Tab destination,bool after){
  if(t==null||!tabs.Contains(t)||t==destination||destination!=null&&!tabs.Contains(destination))return;
  if(destination!=null&&destination.Pinned!=t.Pinned)return;
  if(destination==null){if(!t.Pinned)MoveGroup(t,group);return;}
  t.Group=destination.Group;folded.Remove(t.Group);tabs.Remove(t);
  tabs.Insert(tabs.IndexOf(destination)+(after?1:0),t);BuildStrip();if(current.Head!=null)current.Head.BringIntoView();
 }
 bool KeyTab12(Key k,ModifierKeys m){
  if(m==(ModifierKeys.Control|ModifierKeys.Shift)&&k==Key.A){TogglePanel(10);return true;}
  bool move=m==(ModifierKeys.Control|ModifierKeys.Shift);
  if(m!=ModifierKeys.Control&&!move)return false;
  if(k==Key.PageUp||k==Key.PageDown){
   var delta=k==Key.PageUp?-1:1;int dest=tabs.IndexOf(current)+delta;
   if(move){
    if(dest>=0&&dest<tabs.Count&&tabs[dest].Group==current.Group)DropTab12(current,current.Group,tabs[dest],delta>0);
   }else Select(tabs[(dest+tabs.Count)%tabs.Count]);return true;
  }
  if(!move&&k>=Key.D1&&k<=Key.D9){int index=k==Key.D9?tabs.Count-1:(int)k-(int)Key.D1;if(index<tabs.Count)Select(tabs[index]);return true;}
  return false;
 }
 void Preview12(int section){
  if(current==null)return;
  if(!current.Home)NewTab();
  section10=section;ShowLook10(true);Get<ScrollViewer>("LookScroll10").ScrollToTop();
 }
}