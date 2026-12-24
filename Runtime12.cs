// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Web.WebView2.Core;

partial class Browser {
 readonly Dictionary<string,Brush> palette12=new Dictionary<string,Brush>(StringComparer.Ordinal);
 Brush CachedBrush12(string value){
  Brush b;if(palette12.TryGetValue(value,out b))return b;
  b=(Brush)new BrushConverter().ConvertFromString(value);b.Freeze();
  if(palette12.Count<192)palette12.Add(value,b);return b;
 }
 void RestoreLazy12(){
  var entries=lists[3].ToArray();Tab first=null,active=null;var collapse=new HashSet<string>();
  foreach(var row in entries){
   if(!Web(row.Url))continue;
   Tab t;
   if(first==null&&!current.Deferred&&current.Home&&current.View==null&&String.IsNullOrEmpty(current.Draft))t=current;
   else t=CreateTab12();
   if(first==null)first=t;
   t.Group=row.Group;t.Url=row.Url;t.Deferred=true;t.Home=true;
   t.Pinned=row.Flags.Contains("p");
   if(t.Pinned){t.Group="";if(t.Label!=null){t.Label.Width=84;t.X.Visibility=Visibility.Collapsed;}}
   if(row.Flags.Contains("a"))active=t;
   if(row.Flags.Contains("c")&&t.Group!="")collapse.Add(t.Group);
   Update(t);
  }
  if(first==null)return;
  active=active??first;collapse.Remove(active.Group);folded.UnionWith(collapse);
  tabs=tabs.OrderByDescending(x=>x.Pinned).ToList();BuildStrip();Select(active);
 }
 DateTime nextSleep12=DateTime.UtcNow.AddSeconds(30);
 DateTime lastDay12=DateTime.Today;
 bool closing12;
 void SetupTick12(){
  timer.Tick+=delegate{
   if(closing12||current==null)return;Tick34();
   bool visible=start.IsVisible&&w.WindowState!=WindowState.Minimized;
   if(visible){
    CalendarTick20();if(clock)Clock10();
    if(lastDay12!=DateTime.Today){lastDay12=DateTime.Today;Cards11();}
   }
   if(running11||visible&&v11.world)Tick11();
   if(DateTime.UtcNow>=nextSleep12&&(economy||game)){
    nextSleep12=DateTime.UtcNow.AddSeconds(economy?60:30);
    if(!jobs.Any(Active))foreach(var t in tabs.ToArray())if(t!=current&&!t.Busy&&DateTime.Now-t.Last>TimeSpan.FromMinutes(5))Sleep(t);
   }
   Tune12();
  };
  w.StateChanged+=delegate{Tune12();if(current!=null)Animate();};
  start.IsVisibleChanged+=delegate{Tune12();};
  w.Closed+=delegate{closing12=true;timer.Stop();};
 }
 void Tune12(){
  if(closing12)return;bool visible=start.IsVisible&&w.WindowState!=WindowState.Minimized;
  bool minute=visible&&(calendar20||clock||v11.world||v11.week);
  bool second=running11||visible&&clock&&style10[2]==2;
  if(!minute&&!second&&!game&&!economy){timer.Stop();return;}
  var now=DateTime.Now;var span=second?TimeSpan.FromSeconds(1):TimeSpan.FromSeconds(minute?Math.Min(game&&!economy?30:60,60-now.Second):economy?60:30);
  if(timer.Interval!=span)timer.Interval=span;
  if(!timer.IsEnabled)timer.Start();
 }
 void Security12(Tab t){
  if(t==null||t!=current)return;
  var icon=Get<TextBlock>("Scheme");
  bool edited=address.Text!=t.Url;string url="";
  try{var c=Core(t);if(c!=null)url=c.Source;}catch(Exception){}
   bool tls=CommittedTls40(t,url,edited);
   bool valid=tls||CommittedHttp40(t,url,edited);
  icon.Text=valid?(tls?"\uE72E":"\uE7BA"):"\uE721";
  icon.FontFamily=new FontFamily(valid&&!tls?"Segoe UI":"Segoe MDL2 Assets");
  if(valid&&!tls)icon.Text="HTTP";
  icon.Foreground=Ink(valid?(tls?"#67F5A4":"#FFBA83"):"#C6C2D8");
  icon.ToolTip=valid?(tls?"HTTPS · зашифрованное соединение\n":"HTTP · соединение не зашифровано\n")+new Uri(url).IdnHost+"\nHTTPS не гарантирует надёжность сайта. Нажмите для управления разрешениями.":(t.Busy?"Идёт загрузка":"Поиск или адрес");
 }
 void Fail12(Tab t){
  if(t.Closed||t.Failed12||closing12)return;
  if(paired17(t))End17();t.Starting14=false;t.Failed12=true;t.Busy=false;t.Icon=null;t.Error="Процесс страницы завершился. Нажмите «Обновить», чтобы открыть адрес заново.";
   ForgetMedia40(t);t.Committed40="";var old=t.View;FilterStop40(t);t.View=null;
  if(old!=null){views.Children.Remove(old);try{old.Dispose();}catch(Exception){}}
  if(current==t){Offer(null);CloseReader();EndFind();}
  Update(t);
 }
 void OnFailure12(Tab t,CoreWebView2 c){
  ObserveRuntime40(c.Environment);
  var expected=t.View;
  c.ProcessFailed+=(s,e)=>{
   if(e.ProcessFailedKind!=CoreWebView2ProcessFailedKind.BrowserProcessExited&&e.ProcessFailedKind!=CoreWebView2ProcessFailedKind.RenderProcessExited)return;
   w.Dispatcher.BeginInvoke(new Action(()=>{if(t.View==expected)Fail12(t);}));
  };
 }
 void Refresh12(){
  var t=current;if(t==null||t.Home)return;
  if(t.Failed12){if(Web(t.Url))Open(t.Url);return;}
  var c=Core(t);if(c==null)return;
  try{if(t.Busy)c.Stop();else c.Reload();}catch(InvalidOperationException){Fail12(t);}
 }
 static string SingleLine12(string input,int length){
  if(input==null)return "";
  return new string(input.Take(length).Where(c=>!char.IsControl(c)&&!(c>=0x202a&&c<=0x202e)&&!(c>=0x2066&&c<=0x2069)).ToArray());
 }
 void InitRuntime12(){
  address.TextChanged+=delegate{Security12(current);};
  address.PreviewKeyDown+=(s,e)=>{if(e.Key==Key.Escape&&current!=null){address.Text=current.Home?"":current.Url;address.SelectAll();e.Handled=true;}};
  address.PreviewMouseLeftButtonDown+=(s,e)=>{if(!address.IsKeyboardFocusWithin){address.Focus();address.SelectAll();e.Handled=true;}};
  var info=Get<TextBlock>("Scheme");info.Cursor=Cursors.Hand;info.MouseLeftButtonUp+=delegate{TogglePanel(7);};
  var status=Get<TextBlock>("Status");status.Cursor=Cursors.Hand;status.ToolTip="Повторить попытку";status.MouseLeftButtonUp+=delegate{Refresh12();};
  SetupTick12();
 }
}
