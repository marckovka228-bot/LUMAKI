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
 async Task Shot17(string name){
  await Task.Delay(340);w.UpdateLayout();var root=(FrameworkElement)w.Content;
  var bitmap=new RenderTargetBitmap((int)root.ActualWidth,(int)root.ActualHeight,96,96,PixelFormats.Pbgra32);bitmap.Render(root);
  var overlay=new DrawingVisual();using(var ctx=overlay.RenderOpen()){
   foreach(var t in tabs.Where(t=>t.View!=null&&t.View.IsVisible)){
    var v=t.View;var p=v.TranslatePoint(new Point(),root);
    using(var stream=new MemoryStream()){
     await Core(t).CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,stream);stream.Position=0;
     var frame=BitmapFrame.Create(stream,BitmapCreateOptions.None,BitmapCacheOption.OnLoad);ctx.DrawImage(frame,new Rect(p,v.RenderSize));
    }
   }
  }
  bitmap.Render(overlay);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bitmap));using(var output=File.Create((File.Exists("Check27.flag")?"LUMAKI-27-":File.Exists("Check26.flag")?"LUMAKI-26-":File.Exists("Check25.flag")?"LUMAKI-25-":File.Exists("Check24.flag")?"LUMAKI-24-":File.Exists("Check23.flag")?"LUMAKI-23-":File.Exists("Check20.flag")?"LUMAKI-20-":File.Exists("Check19.flag")?"LUMAKI-19-":File.Exists("Check18.flag")?"LUMAKI-18-":"LUMAKI-17-")+name+".png"))png.Save(output);
 }
 async Task Verify17(string site){
  if(restart7){
   var saved=Read17();OK7(saved.Any(s=>s.Pages.Count==2&&s.Pages[0].Flags.Contains("p")&&s.Pages[1].Group=="Клуб"),"17 closed windows persist across process restart");
   Write17(new List<Set15>());OK7(Read17().Count==0,"17 clear window list");return;
  }
  w.Width=1200;await Task.Delay(220);
  string url="https://article.test/radio.html";
  File.WriteAllText(Path.Combine(root07,"Fixture","radio.html"),@"<!doctype html><meta charset=utf-8><title>Вечерний эфир</title><style>body{background:#16131e;color:#ffd3e8;padding:9%;font:18px Segoe UI} h1{font-size:34px}small{color:#84f7b7}canvas,video{width:100%;border-radius:16px}</style><small>ЛЮМО　 /　 РАДИО</small><h1>Вечерний эфир</h1><p>Студия на опушке леса</p><video muted controls playsinline></video>");
  File.AppendAllText(Path.Combine(root07,"Fixture","story.html"),"<style>body{background:#13211d;color:#ddeee8;font:17px/1.6 Segoe UI;padding:7%}h1{color:#8df6c3}h2{font-size:22px}form{display:none}</style>");
  var a=current;var ca=await Visit(site);
  await ca.ExecuteScriptAsync("window.kept=47");NewTab();var b=current;var cb=await Visit(url);
  Select(a);await Task.Delay(280);
  OK7(Start17(b),"17 start pair");await Task.Delay(470);
  OK7(current==a&&a.View.IsVisible&&b.View.IsVisible&&a.View.ActualWidth>280&&b.View.ActualWidth>280&&tabs.Count==2,"17 two visible views");
  using(var host=System.Diagnostics.Process.GetCurrentProcess()){
   var cpu=host.TotalProcessorTime;var elapsed=System.Diagnostics.Stopwatch.StartNew();await Task.Delay(5000);host.Refresh();
   Log7("17 pair idle elapsed ms "+elapsed.ElapsedMilliseconds+" host CPU ms "+(int)(host.TotalProcessorTime-cpu).TotalMilliseconds+" host MiB "+host.WorkingSet64/1048576+" WebViews "+tabs.Count(t=>t.View!=null));
  }
  OK7(!CanSleep14(b,cb)&&!cb.IsSuspended,"17 second page stays awake");
  OK7(!ca.Settings.AreHostObjectsAllowed&&!cb.Settings.IsWebMessageEnabled&&ca.Settings.IsReputationCheckingRequired&&cb.Settings.IsReputationCheckingRequired,"17 both views guarded");
  b.View.Focus();await Task.Delay(360);Log7("17 native focus right "+(current==b));
  OK7(current==b,"17 WebView native focus right");
  OK7(current==b&&address.Text==url,"17 right address");Keys(Key.F6,0);OK7(current==a&&address.Text==site,"17 F6 switches");
  await Visit(site+"?two");OK7(ca.CanGoBack&&cb.Source==url&&!cb.CanGoBack,"17 independent history");
  Click("Back");for(int i=0;i<100&&(ca.Source!=site||a.Busy);i++)await Task.Delay(65);
  OK7(ca.Source==site&&cb.Source==url,"17 back targets selected page");
  await ca.ExecuteScriptAsync("window.kept=47");Select(b);cb.IsMuted=true;
  await cb.ExecuteScriptAsync(@"(()=>{
   const el=document.createElement('canvas');el.width=480;el.height=270;const c=el.getContext('2d');
   const v=document.querySelector('video');v.muted=true;v.srcObject=el.captureStream(10);
   let k=0;window.draw=setInterval(()=>{c.fillStyle='#292037';c.fillRect(0,0,480,270);k++;for(let i=0;i<48;i++){let h=12+85*Math.pow(Math.sin(i/6+k/8),2);c.fillStyle=i<24?'#ff87bd':'#8aefc1';c.fillRect(i*10,135-h/2,6,h)}},100);
   v.play().catch(()=>{});})()");
  await Task.Delay(1400);string actual=await Control17(b,b.Navigation14,0);
  OK7(actual=="pause","17 one playing video detected");await Shot17("Split");
  OK7(await Control17(b,b.Navigation14,1)=="ok"&&await Control17(b,b.Navigation14,0)=="play","17 actual pause");
  OK7(await Control17(b,b.Navigation14,2)=="ok","17 actual play");
  ShowPanel(17);await Task.Delay(350);
  Items.Children.OfType<Button>().Last().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await Task.Delay(700);
  var playback=Items.Children.OfType<StackPanel>().Last();OK7(playback.Children.Count==2,"17 player and PiP controls");
  await Shot17("Media");
  var pop=(Button)playback.Children[1];
  pop.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await Task.Delay(1300);
  OK7(await Pip17(b,b.Navigation14,0)=="active"&&pipOwner17==b,"17 PiP activated by panel");
  pop.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await Task.Delay(1250);
  OK7(await Pip17(b,b.Navigation14,0)=="ready"&&pipOwner17==null,"17 PiP exited by panel");
  OK7(panel==17&&Items.Children.Count>=4,"17 media panel");ShowPanel(-1);
  await cb.ExecuteScriptAsync("clearInterval(draw);const v=document.querySelector('video');v.pause();v.srcObject.getTracks().forEach(t=>t.stop());v.remove()");
  Mute17(b);OK7(!cb.IsMuted&&!ca.IsMuted,"17 unmute one");Mute17(b);OK7(cb.IsMuted&&!ca.IsMuted,"17 mute one");
  End17();OK7(tabs.Count==2&&Core(a)==ca&&await ca.ExecuteScriptAsync("kept")=="47","17 exit retained documents");
  OK7(Start17(a),"17 split again");w.Width=715;await Task.Delay(330);if(left17!=null)ShowPanel(1);await Task.Delay(240);
  OK7(left17==null&&current==b&&b.View.IsVisible&&!a.View.IsVisible,"17 narrow fallback");ShowPanel(-1);w.Width=1200;await Task.Delay(270);
  Keys(Key.F8,0);await Task.Delay(300);OK7(quiet17&&!Get<UIElement>("Rail").IsVisible&&leave17.IsVisible&&Get<UIElement>("Toolbar").IsVisible,"17 focus mode return path");
  await Shot17("Focus");Keys(Key.Escape,0);OK7(!quiet17&&!leave17.IsVisible,"17 exit focus");
  w.Width=715;await Task.Delay(250);Keys(Key.F8,0);await Task.Delay(300);OK7(leave17.IsVisible&&B("CloseWin").TranslatePoint(new Point(),w).X<w.ActualWidth,"17 focus narrow close");await Shot17("Narrow");Click("RailToggle");w.Width=1200;await Task.Delay(260);
  var hidden=NewWindow(true);await hidden.Visit(site);OK7(!Start17(hidden.current)&&hidden.Read17().Count==0,"17 private cannot cross");hidden.w.Close();
  var child=NewWindow(false);child.SetRestore17(true);OK7(restore&&child.restore&&!Read17().Any(),"17 restore opt-in shared");await child.Visit(site);child.Pin(child.current);child.NewTab();await child.Visit(url);child.MoveGroup(child.current,"Клуб");
  child.NewTab();await child.Visit(site+"?token=placeholder");child.Select(child.tabs[1]);child.w.Close();
  var row=Read17().First();OK7(row.Pages.Count==2&&row.Pages[1].Group=="Клуб"&&!File.ReadAllText(recentFile17).Contains("token"),"17 only regular pages omit query");
  var revived=Return17(row);await Task.Delay(1500);
  OK7(revived.tabs.Count==2&&revived.current.Url==url&&revived.tabs[0].Pinned&&revived.tabs[0].Deferred&&revived.current.Group=="Клуб","17 restored new window lazy");
  revived.restore=true;revived.w.Close();OK7(Read17().Count==1,"17 deduplicated");ShowPanel(18);await Shot17("Windows");ShowPanel(-1);
  Keys(Key.D2,ModifierKeys.Control|ModifierKeys.Shift);OK7(panel==16,"17 choose partner");
  Items.Children.OfType<Button>().First().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  OK7(paired17(a)&&paired17(b),"17 pair before download");
  await Task.Delay(240);double priorWidth=a.View.ActualWidth;
  views.ColumnDefinitions[2].Width=new GridLength(.65,GridUnitType.Star);await Task.Delay(310);
  OK7(Math.Abs(priorWidth-a.View.ActualWidth)>15&&a.View.ActualWidth>=285,"17 independent resize");
  using(var fixture=new LocalFile()){
   Fixture14(fixture.url,true);cb.Navigate(fixture.url);
   for(int i=0;i<230&&(jobs.Count==0||jobs[0].BytesReceived<32768);i++)await Task.Delay(60);
   OK7(jobs.Count>0&&Active(jobs[0]),"17 download in pair");var job=jobs[0];long prev=job.BytesReceived;
   Select(a);Sleep(b);await Task.Delay(700);OK7(!cb.IsSuspended&&job.BytesReceived>prev&&paired17(b),"17 visible download progresses");
   for(int i=0;i<360&&Active(job);i++)await Task.Delay(80);
   OK7(job.State==CoreWebView2DownloadState.Completed&&new FileInfo(job.ResultFilePath).Length==LocalFile.size,"17 download size");
  }
  Close(b);OK7(left17==null&&current==a&&a.View.IsVisible,"17 close second keeps first");
  SetRestore17(false);
 }
}