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
 static string[] titles20={"Сакура","Закат","Янтарь","Снег","Графит","Тайга","Ирис","Ежевика","Лагуна","Какао"};
 static string[] accents20={"#FF9BC3","#FFAA8C","#FFBE62","#97D9FF","#FF82C1","#67F5A4","#B399FF","#FF83B5","#6EEED9","#FFCB94"};
 static string[] tones20={"#412B40","#572F38","#4B3026","#26354E","#282130","#173B33","#32253E","#5A2440","#164257","#553833"};
 static int[] schemes20={1,0,0,2,0,1,2,0,1,0};
 bool calendar20;int filter20,month20;
 Pack16 undo20;string previousWall20;bool previousCalendar20;
 static int Season20(int month){return ((month+9)%12)/3;}
 int Now20{get{return Season20(DateTime.Today.Month);}}
 bool AutoArt20{get{return calendar20&&(wallpaper==""||art11.Contains(wallpaper))&&scene12.mode==0&&scene12.layers.All(l=>l.enabled&&!l.custom);}}
 string Paper20{get{return AutoArt20?art11[Now20]:wallpaper;}}
 string SeasonSetting20{get{return Path.Combine(folder,"season20.flag");}}
 void Init20(){
  try{calendar20=!priv&&PlainFile16(SeasonSetting20)&&File.Exists(SeasonSetting20)&&new FileInfo(SeasonSetting20).Length<=8&&File.ReadAllText(SeasonSetting20)=="1";}catch{calendar20=false;}month20=DateTime.Today.Month;
  w.Activated+=delegate{CalendarTick20();};LoadSleep20();
 }
 void CalendarTick20(){
  int now=DateTime.Today.Month;if(!calendar20||now==month20||!lookReady10||closing12)return;
  month20=now;LoadWall();Apply();if(Showing10)Draw10();
 }
 void Calendar20(bool on){
  if(!priv){if(on)Write16(SeasonSetting20,"1");else if(File.Exists(SeasonSetting20))File.Delete(SeasonSetting20);}
  calendar20=on;month20=DateTime.Today.Month;LoadWall();
 }
 void Remember20(){
  if(priv)return;Flush10();undo20=Build16(4);previousWall20=wallpaper;previousCalendar20=calendar20;
 }
 void UndoTheme20(){
  if(undo20==null||priv)return;
  try{ApplyTransfer16(undo20,false,false,previousWall20,previousCalendar20);undo20=null;Apply();Draw10();}
  catch{Caption10("Для возврата оставьте одно окно профиля и проверьте доступ к файлам.");}
 }
 void Palette20(int i){
  theme=schemes20[i];style10[1]=new[]{0,4,4,3,0,1,2,0,1,4}[i];
  v11.color=accents20[i];v11.second=i<4?"":tones20[i];v11.season=i<4?i:-1;
 }
 void Choose20(int n,bool paired){
  try{
   Remember20();Calendar20(false);
   if(n<4){wallpaper=art11[n];if(paired&&scene12.mode==0)v11.pos=0;}
   else wallpaper="";
   if(paired)Palette20(n);
   LoadWall();Apply();Draw10();
  }catch{Caption10("Не удалось изменить тему. Проверьте доступ к папке.");}
 }
 Brush Card20(int n){
  if(n<4)return new ImageBrush(Picture11(n,true)){Stretch=Stretch.UniformToFill};
  return new LinearGradientBrush((Color)ColorConverter.ConvertFromString(tones20[n]),Color.FromRgb(16,16,21),48);
 }
 void Catalog20(){
  if(pending20!=null){PreviewTheme20();return;}
  var top=new System.Windows.Controls.Primitives.UniformGrid{Columns=2};
  if(!priv){
   top.Children.Add(Pick10("Импорт темы…",false,ImportTheme20));top.Children.Add(Pick10("Экспорт…",false,ExportTheme20));
   options10.Children.Add(top);if(undo20!=null)options10.Children.Add(Pick10("Вернуть прежнее оформление",true,UndoTheme20));
   Switch10("Сезон по календарю",calendar20,()=>{try{Calendar20(!calendar20);}catch{Caption10("Папка недоступна.");}});
   if(calendar20)Caption10("Сейчас · "+names11[Now20]+". Выбор карточки отключит автоматическую смену. Личные обои и слои остаются.",true);
  }
  var filters=new System.Windows.Controls.Primitives.UniformGrid{Columns=3};
  for(int j=0;j<3;j++){int f=j;filters.Children.Add(Pick10(new[]{"Все","Сезоны","Палитры"}[j],filter20==j,()=>{filter20=f;Draw10();}));}
  options10.Children.Add(filters);
  var grid=new System.Windows.Controls.Primitives.UniformGrid{Columns=2};
  for(int j=0;j<titles20.Length;j++){
   int n=j;if(filter20==1&&n>=4||filter20==2&&n<4)continue;
   bool active=calendar20?n==Now20:n<4?wallpaper==art11[n]&&v11.season==n:wallpaper==""&&v11.second==tones20[n];
   var b=Pick10(titles20[n],active,()=>Choose20(n,true));b.Padding=new Thickness(3,5,3,6);
   var box=new StackPanel{Width=look10.Width<310?96:109};
   var swatch=new Border{Height=57,CornerRadius=new CornerRadius(8),Background=Card20(n)};
   if(n>=4){
    var demo=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
    demo.Children.Add(new Border{CornerRadius=new CornerRadius(5),Height=6,Width=40,Background=Ink(accents20[n]),Margin=new Thickness(0,0,0,6)});
    demo.Children.Add(new Border{CornerRadius=new CornerRadius(6),Height=10,Width=75,Background=Ink("#4AFFFFFF")});
    swatch.Child=demo;
   }
   box.Children.Add(swatch);
   var line=new DockPanel{Margin=new Thickness(2,5,2,0)};
   foreach(var hex in new[]{accents20[n],tones20[n]}){var dot=new Border{Width=9,Height=9,Background=Ink(hex),CornerRadius=new CornerRadius(5),Margin=new Thickness(1,0,1,0)};DockPanel.SetDock(dot,Dock.Right);line.Children.Add(dot);}
   line.Children.Add(new TextBlock{Text=titles20[n],FontSize=12,TextTrimming=TextTrimming.CharacterEllipsis});
   box.Children.Add(line);b.Content=box;grid.Children.Add(b);
  }
  options10.Children.Add(grid);
  Caption10("Сезонные иллюстрации содержат героев. В чистом режиме и со своими слоями меняется палитра. Фон и акцент общие, контуры зависят от режима.",true);
 }
 void Tone20(){
  var grad=start.Background as RadialGradientBrush;if(grad==null)return;
  int index=calendar20?Now20:Array.IndexOf(tones20,v11.second);
  if(index<0)return;
  var copy=grad.Clone();copy.GradientStops[0].Color=(Color)ColorConverter.ConvertFromString(tones20[index]);start.Background=copy;
  Get<Grid>("Strip").Background=Ink(tones20[index]);
 }
}