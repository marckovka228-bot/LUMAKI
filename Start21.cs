// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Markup;
using Microsoft.Web.WebView2.Wpf;
using Microsoft.Web.WebView2.Core;

using System.Threading.Tasks;
partial class Browser {

 bool fresh21;
 static bool Fresh21(string dir){
  try{return !Directory.Exists(dir)||(!Directory.EnumerateFileSystemEntries(dir).Any());}catch{return false;}
 }
 static string[] Read21(string path,int limit){
  try{
   if(!PlainFile16(path)||!File.Exists(path))return new string[0];
   using(var fs=File.OpenRead(path)){
    if(fs.Length>limit)return new string[0];
    using(var r=new StreamReader(fs,new System.Text.UTF8Encoding(false,true),false)){
     string raw=r.ReadToEnd().TrimStart('\uFEFF');
     if(raw.Contains("\0"))return new string[0];
     raw=raw.Replace("\r\n","\n");return (raw.EndsWith("\n")?raw.Substring(0,raw.Length-1):raw).Split('\n');
    }
   }
  }catch{return new string[0];}
 }
 static bool Valid21(string[] values){
  if(values.Length<7||values.Length>16)return false;
  for(int i=0;i<values.Length;i++){
   var v=values[i];
   if(i==6){if(v.Length>2048||v.Any(char.IsControl))return false;continue;}
   if(i==0||i==1||i==10){int n;if(!int.TryParse(v,out n)||n<0||n>(i==1?2:3))return false;}
   else if(v!="True"&&v!="False")return false;
  }
  return true;
 }
 static string[] Load21(string path){
  var a=Read21(path,8192);if(Valid21(a))return a;
  a=Read21(path+".previous",8192);return Valid21(a)?a:new string[0];
 }
 void Save21(string path,string[] fields){
  if(priv||!Valid21(fields))return;
  try{
   if(!PlainFile16(path)||!PlainFile16(path+".previous"))return;
   if(File.Exists(path)){
    var old=Read21(path,8192);
    if(old.SequenceEqual(fields))return;
    if(Valid21(old))Write16(path+".previous",Join16(old));
    else {
     if(new FileInfo(path).Length>8192)return;
     if(!File.Exists(path+".damaged"))File.Copy(path,path+".damaged",false);
    }
   }
   Write16(path,Join16(fields));
  }catch(Exception){B("Settings").ToolTip="Не удалось записать настройки. Проверьте папку профиля.";}
 }
 bool ActivePage21(Tab t,CoreWebView2 c){
  try{return t==current&&!t.Home&&!prefs&&t.View!=null&&t.View.IsVisible&&w.WindowState!=WindowState.Minimized&&NavigationReady14(t,c)&&Web(c.Source);}
  catch{return false;}
 }
 void Access21(){
  foreach(var id in "RailToggle Back Next Refresh Home Go Add Menu Star Library Downloads Hub Favorites Journal Transfers Sessions Magnify Passwords Undo Shield Game Settings Dismiss".Split(' ')){
   var b=B(id);if(b.ToolTip is string)System.Windows.Automation.AutomationProperties.SetName(b,(string)b.ToolTip);
  }
  System.Windows.Automation.AutomationProperties.SetName(address,"Адрес сайта или поиск");
  System.Windows.Automation.AutomationProperties.SetName(query,"Поиск на новой вкладке");
  System.Windows.Automation.AutomationProperties.SetName(B("Dismiss"),"Закрыть боковую панель");
  System.Windows.Automation.AutomationProperties.SetName(B("Menu"),"Главное меню");
  var scroll=Get<ScrollViewer>("RailScroll21");
  scroll.ScrollChanged+=delegate{Get<DockPanel>("Rail").Width=40+(scroll.ComputedVerticalScrollBarVisibility==Visibility.Visible?Math.Ceiling(SystemParameters.VerticalScrollBarWidth)+2:0);};
  if(fresh21)w.ContentRendered+=Welcome21;
 }
 void Welcome21(object sender,EventArgs args){
  w.ContentRendered-=Welcome21;
  if(current!=null&&current.Home&&panel<0&&!prefs&&!priv){if(test&&!check36)ShowPanel(26);else Intro36();}
 }
 void Quick21(){
  if(priv){ShowPanel(-1);return;}
  Get<TextBlock>("PanelTitle").Text="Знакомство";
  Note("Добро пожаловать в LUMAKI").Foreground=Ink("#67F5A4");
  Note("Можно пропустить и вернуться через меню → Знакомство. Изменения сохраняются сразу.");
  var done=Pick10("Готово  ·  Esc",true,()=>{ShowPanel(-1);address.Focus();});Items.Children.Add(done);
  Note("Поисковая система");
  var g=new System.Windows.Controls.Primitives.UniformGrid{Columns=2};
  for(int j=0;j<providers.Length;j++){
   int i=j;
   var pick=Pick10((engine==i?"✓  ":"")+providers[i],engine==i,()=>{ChooseEngine(i);ShowPanel(26);((Button)Items.Children.OfType<System.Windows.Controls.Primitives.UniformGrid>().Single().Children[i]).Focus();});
   pick.FontSize=12;g.Children.Add(pick);
  }
  Items.Children.Add(g);
  Note("Стартовая страница");
  var clean=Pick10(scene12.mode==2?"✓  Без персонажей":"Убрать персонажей",scene12.mode==2,()=>{
   if(scene12.mode!=2){scene12.mode=2;Apply();Flush10();ShowPanel(26);Items.Children.OfType<Button>().Skip(1).First().Focus();}
   else {section10=5;ShowLook10(true);}
  });
  if(scene12.mode==2){clean.ToolTip="Настроить стикеры";clean.Content="✓  Без персонажей · изменить";}
  System.Windows.Automation.AutomationProperties.SetName(clean,scene12.mode==2?"Режим без персонажей включён. Настроить стикеры":"Убрать персонажей");
  Items.Children.Add(clean);
  Row("Выбрать тему…",()=>{section10=0;ShowLook10(true);});
  Note("Закладки и настройки хранятся на этом ПК. Запросы получает выбранный поисковик. Проверка репутации может обращаться к Microsoft.");
  Row("Приватность и защита",()=>Preferences(3));
  Row("Импорт закладок из HTML…",()=>BookmarksFile(false));
  Note("Ctrl+L    Адресная строка\nCtrl+T    Новая вкладка\nCtrl+Shift+T    Вернуть закрытую");
 }
}