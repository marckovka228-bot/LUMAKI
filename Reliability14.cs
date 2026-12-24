// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Linq;
using System.Diagnostics;
using Microsoft.Web.WebView2.Core;
partial class Browser {
 void Layout14(Viewbox box){
  var content=(StackPanel)box.Child;
  double space=Math.Min(box.MaxWidth,start.ActualWidth-30);
  double width=Math.Max(315,Math.Min(630,Math.Floor(space)));
  content.Width=width;
  Get<TextBlock>("Word11").MaxWidth=Math.Min(624,width-8);
  Get<TextBlock>("Hint").TextTrimming=TextTrimming.CharacterEllipsis;
  Get<TextBlock>("Hint").Text=width<435?"Поиск или адрес":"Поиск "+Preferred31+" или адрес сайта";
  var grid=Get<WrapPanel>("Pins");
  double card=Math.Min(v11.tiles,Math.Max(68,Math.Floor((width-4)/4)-10));
  grid.MaxWidth=Math.Min(width,(card+10)*4+2);
  foreach(var b in grid.Children.OfType<Button>()){
   b.Width=card;
   var stack=b.Content as StackPanel;
   if(stack!=null&&stack.Children.Count>1){
    var label=stack.Children[1] as TextBlock;
    if(label!=null){label.FontSize=card<80?11:13;label.MaxWidth=card-12;}
   }
  }
 }
 void ConfirmEntry14(int i,Entry item){
  if(priv||!lists[i].Contains(item))return;
  if(i==2){Delete09(i,item);return;}
  Items.Children.Clear();
  Note(i==1?"Удалить закладку?":i==0?"Убрать быструю ссылку?":"Удалить из списка прошлой сессии?");
  var name=Note(SingleLine12(item.Name,160));name.Foreground=Ink("#FFFFFF");
  Note(new Uri(item.Url).IdnHost);
  var cancel=ActionButton("Отмена",()=>ShowPanel(i));
  var remove=ActionButton("Удалить",()=>{if(lists[i].Contains(item))Delete09(i,item);else ShowPanel(i);});
  cancel.Background=Ink("#394D48");cancel.Foreground=Ink("#ACFAD3");remove.Foreground=Ink("#FFACCF");
  Items.Children.Add(cancel);Items.Children.Add(remove);
  Get<ScrollViewer>("SideScroll").ScrollToTop();cancel.Focus();
 }
 void About14(){
  Get<TextBlock>("PanelTitle").Text="О LUMAKI";
  var version=typeof(Browser).Assembly.GetName().Version.ToString(3);
  Note("LUMAKI   "+version+"   ·   x64").Foreground=Ink("#FF9DCF");
  try{Note("WebView2   "+CoreWebView2Environment.GetAvailableBrowserVersionString());}
  catch(Exception){Note("Версия WebView2 недоступна");}
  Runtime20();Note(priv?"Приватное окно":"Обычное окно").Foreground=Ink("#67F5A4");
  int live=0,sleeping=0;
  foreach(var t in tabs){
   try{var c=Core(t);if(c!=null){live++;if(c.IsSuspended)sleeping++;}}catch(InvalidOperationException){}
  }
  Note("Вкладок в окне    "+tabs.Count+"\nЗагружено    "+live+"\nИз них спят    "+sleeping+"\nОжидают открытия    "+tabs.Count(t=>t.Deferred));
  using(var process=Process.GetCurrentProcess()){
   Note("Память приложения    "+(process.WorkingSet64>>20)+" МиБ\nВсе окна, без процессов WebView2");
  }
  Note("Данные на момент открытия. Только на этом устройстве, без списка посещённых страниц.");
  Row("Обновить показатели",()=>ShowPanel(11));
  Row("Безопасность",()=>ShowPanel(12));
  Row("Разрешения сайта",()=>ShowPanel(7));
  Row("Настройки",()=>Preferences(0));
 }
 string PermissionOrigin14(){
  var c=Core(current);
  if(current.Box!=0||priv||current.Home||current.Busy||current.Failed12||current.Error!=""||c==null)return "";
  try{return Origin(c.Source);}catch(InvalidOperationException){return "";}
 }
 void PermissionStatus14(){
  if(panel==24&&(shownBox31!=current.Box||shownOrigin19!=DataOrigin19()))ShowPanel(24);
  if(panel==7&&permissionOrigin14!=PermissionOrigin14())ShowPanel(7);
 }
 string permissionOrigin14="";
 bool NavigationReady14(Tab t,CoreWebView2 c){
  return !t.Closed&&t.View!=null&&Core(t)==c&&!closing12;
 }
 void Resume14(Tab t){
  try{var c=Core(t);if(c!=null&&c.IsSuspended)c.Resume();}
  catch(InvalidOperationException){Fail12(t);}
 }
 bool CanSleep14(Tab t,CoreWebView2 core){
  return !Stay20(t)&&!paired17(t)&&!closing12&&!t.Closed&&t!=current&&t!=pipOwner17&&!t.Pinned&&!t.Busy&&!t.Starting14&&Core(t)==core&&core!=null&&!core.IsMuted&&!core.IsDocumentPlayingAudio&&!jobs.Any(Active);
 }
}
