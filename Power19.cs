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
 [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
 struct PowerInfo19{public byte line,flag,percent,saver;public uint remaining,total;}
 [System.Runtime.InteropServices.DllImport("kernel32.dll")]
 static extern bool GetSystemPowerStatus(out PowerInfo19 info);
 string PowerText19(){
  PowerInfo19 s;
  if(!GetSystemPowerStatus(out s))return "Питание неизвестно";
  string supply=s.line==0?"От батареи":s.line==1?"От сети":"Источник неизвестен";
  return supply+(s.percent<=100&&s.flag!=255&&(s.flag&128)==0?"  ·  "+s.percent+"%":"")+(s.saver==1?"  ·  Экономия Windows":"");
 }
 System.Windows.Threading.DispatcherTimer stats19;
 int samples19;
 string Metrics19(){
  long working=0;
  using(var app=System.Diagnostics.Process.GetCurrentProcess())working=app.WorkingSet64;
  var ids=new HashSet<int>();long chromium=0;int available=0;
  var first=tabs.FirstOrDefault(t=>Core(t)!=null&&!t.Failed12);
  if(first!=null)try{
   foreach(var info in Core(first).Environment.GetProcessInfos()){
    int id=info.ProcessId;if(!ids.Add(id))continue;
    try{using(var process=System.Diagnostics.Process.GetProcessById(id)){chromium+=process.WorkingSet64;available++;}}catch{}
   }
  }catch{}
  samples19++;
  return "Оболочка   "+working/1048576+" МиБ\nWebView2   "+(available==0?"нет замера":chromium/1048576+" МиБ   ·   "+available+" проц.")+"\n"+PowerText19();
 }
 void Economy19(bool enabled){
  economy=enabled;Apply();Tune12();if(current!=null)State(current);
 }
 string Mode19(Tab t){
  if(t.Deferred)return "ожидает выбора";
  var c=Core(t);if(c==null)return t.Home?"старт":"открывается";
  if(c.IsSuspended)return "сон";
  if(t==pipOwner17)return "видео поверх окна";
  if(c.IsDocumentPlayingAudio)return "звук";
  if(t.Busy)return "загрузка";
  if(t==current)return "активна";
  if(paired17(t))return "на экране";
  if(t.Pinned)return "закреплена";if(Stay20(t))return "сон исключён";
  return "фон";
 }
 bool Eligible19(Tab t){
  var c=Core(t);
  return c!=null&&tabs.Contains(t)&&!t.Home&&!t.Failed12&&!t.View.IsVisible&&CanSleep14(t,c)&&!c.IsSuspended&&!c.IsMuted;
 }
 async Task<bool> Pause19(Tab t){
  if(!Eligible19(t))return false;var c=Core(t);
  try{
   bool paused=await c.TrySuspendAsync();
   if(!paused||t.Closed||Core(t)!=c)return false;
   if(!CanSleep14(t,c)||t.View.IsVisible||c.IsMuted){c.Resume();return false;}
   return c.IsSuspended;
  }catch{return false;}
 }
 void Resource19(){
  Get<TextBlock>("PanelTitle").Text="Ресурсы";
  var text=Note("");text.Foreground=Ink("#88F4BC");text.FontSize=15;
  Note("Рабочая память процессов. WebView2 обслуживает и другие окна профиля. Общие страницы памяти могут учитываться несколько раз.");
  Row("Экономия · "+(economy?"включена":"выключена"),()=>{Economy19(!economy);ShowPanel(23);});
  if(!priv)Row("Исключения из сна",()=>ShowPanel(25));
  Note("Ручной режим отключает эффекты, реже обновляет показатели и переводит подходящие фоновые страницы в сон через 5 минут. План питания Windows не меняется.");
  var rows=new StackPanel();Items.Children.Add(rows);
  string previous="";
  Action render=()=>{
   if(closing12||panel!=23||!w.IsVisible||w.WindowState==WindowState.Minimized)return;
   try{
    text.Text=Metrics19();
    var targets=tabs.ToArray();
    string state=String.Join("|",targets.Select(t=>t.GetHashCode()+"-"+Mode19(t)+name17(t)+Eligible19(t)+(long)(DateTime.Now-t.Last).TotalMinutes));
    if(state==previous)return;previous=state;rows.Children.Clear();
    foreach(var t in targets){
     var line=new DockPanel{Margin=new Thickness(2,4,2,0)};
     if(Eligible19(t)){
      var sleep=ActionButton("Сон",()=>{
       if(!Eligible19(t))return;
       if(MessageBox.Show(w,"Приостановить вкладку «"+name17(t)+"»? Таймеры и воспроизведение могут остановиться. Сохраните важный ввод заранее.","LUMAKI",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes)SleepClick19(t);
      });DockPanel.SetDock(sleep,Dock.Right);line.Children.Add(sleep);
     }
     var choose=ActionButton(name17(t),()=>{if(!t.Closed){ShowPanel(-1);Select(t);}});
     choose.HorizontalContentAlignment=HorizontalAlignment.Left;choose.ToolTip=name17(t);
     line.Children.Add(choose);rows.Children.Add(line);
     double mins=Math.Max(0,(DateTime.Now-t.Last).TotalMinutes);
     rows.Children.Add(new TextBlock{Text=Mode19(t)+(t==current||t.Deferred?"":"  ·  "+(mins<1?"недавно":(int)mins+" мин с выбора")),Foreground=Ink("#C5BDCF"),Margin=new Thickness(10,1,4,6),FontSize=12});
    }
   }catch{text.Text="Показатели временно недоступны";}
  };
  render();stats19=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromSeconds(economy||game?10:3)};
  stats19.Tick+=delegate{render();};stats19.Start();
 }
 async void SleepClick19(Tab t){bool ok=await Pause19(t);if(panel==23&&!closing12){ShowPanel(23);Note(ok?"Вкладка приостановлена. Выбор вкладки возобновит её.":"Сон недоступен для этой вкладки.");}}
 void Stop19(){
  if(stats19!=null){stats19.Stop();stats19=null;}Forget19();System.Threading.Interlocked.Increment(ref findBooks19);
 }
}