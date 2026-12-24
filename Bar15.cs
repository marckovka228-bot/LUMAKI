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

 int Mode15{get{return !book?2:homeBar15?1:0;}}
 string[] modes15={"Всегда","На старте","Скрыта"};
 void ModeBar15(int i){book=i!=2;homeBar15=i==1;ApplyShared15();}
 void MarkMenu15(Entry entry,Button b){
  var menu=Menu293();b.ContextMenu=menu;
  Action fresh=()=>{if(Web(entry.Url)){NewTab();Open(entry.Url);}};
  menu.Items.Add(Choice("Открыть в новой вкладке",fresh));
  menu.Items.Add(Choice("Открыть в новом окне",()=>{if(Web(entry.Url))NewWindow(priv).Open(entry.Url);}));
  if(!priv)menu.Items.Add(Choice("Открыть приватно",()=>{if(Web(entry.Url))NewWindow(true).Open(entry.Url);}));
  b.PreviewMouseDown+=(s,e)=>{if(e.ChangedButton==MouseButton.Middle){e.Handled=true;fresh();}};
  if(!priv){
   menu.Items.Add(Choice("Изменить…",()=>EditMark15(entry)));
   menu.Items.Add(Choice("Переместить в папку…",()=>{ShowPanel(1);Folder09(entry,false);}));
   menu.Items.Add(Choice("Удалить…",()=>{ShowPanel(1);ConfirmEntry14(1,entry);}));
  }
  menu.Items.Add(Choice("Все закладки    Ctrl+B",()=>ShowPanel(1)));
 }
 void Visibility15(){
  Get<StackPanel>("BookmarksBar").Visibility=!quiet17&&!full&&book&&(!homeBar15||current!=null&&current.Home&&!prefs)&&lists[1].Count>0?Visibility.Visible:Visibility.Collapsed;
 }
 void Bar(){
  var bar=Get<StackPanel>("BookmarksBar");bar.Children.Clear();Visibility15();
  if(!book||lists[1].Count==0)return;
  int slots=Math.Max(1,Math.Min(12,(int)((bar.ActualWidth>200?bar.ActualWidth:w.Width-35)-54)/139));
  var seen=new HashSet<string>();
  foreach(var e in lists[1]){
   string group=e.Group;bool isFolder=group!="";
   if(isFolder&&!seen.Add(group))continue;
   if(bar.Children.Count>=slots)break;
   string title=SingleLine12(isFolder?group:e.Name,120);
   Button b=null;b=ActionButton("",()=>{if(isFolder)OpenFolder15(b,group);else Open(e.Url);});
   b.Padding=new Thickness(7,3,7,3);b.Background=Brushes.Transparent;b.ToolTip=isFolder?title:e.Url;
   var row=new StackPanel{Orientation=Orientation.Horizontal};
   var icon=Symbol(isFolder?"\uE8B7":"\uE735");icon.FontSize=13;icon.Width=20;icon.Foreground=Ink(isFolder?"#7EEFB3":"#FFA6CE");
   row.Children.Add(icon);
   row.Children.Add(new TextBlock{Text=title,MaxWidth=94,FontSize=12,TextTrimming=TextTrimming.CharacterEllipsis,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(3,0,0,0)});
   b.Content=row;AutomationProperties.SetName(b,(isFolder?"Папка ":"Закладка ")+title);
   if(!isFolder)MarkMenu15(e,b);
   else if(!priv){b.ContextMenu=Menu293();b.ContextMenu.Items.Add(Choice("Переименовать папку…",()=>{ShowPanel(1);Folder09(e,true);}));}
   bar.Children.Add(b);
  }
  var all=ActionButton("···",()=>TogglePanel(1));all.Padding=new Thickness(7,1,7,1);all.ToolTip="Все закладки  ·  Ctrl+B";AutomationProperties.SetName(all,"Все закладки");bar.Children.Add(all);
 }
}
