// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
partial class Browser{
 async Task Check14(string site){
  var first=current;Open(site+"?discard");Open(site+"?latest");
  for(int n=0;n<600&&(Core(current)==null||current.Busy||Core(current).Source!=site+"?latest");n++)await Task.Delay(60);
  var c=Core(current);
  OK7(c!=null&&!current.Busy&&c.Source==site+"?latest"&&current.Error==""&&!c.Settings.AreHostObjectsAllowed&&!c.Settings.IsWebMessageEnabled,"14 quick replace last URL and no bridge");
  for(int k=0;k<7;k++)Open(site+"?jump="+k);
  for(int n=0;n<300&&(current.Busy||c.Source!=site+"?jump=6");n++)await Task.Delay(60);
  OK7(c.Source==site+"?jump=6"&&current.Url==c.Source&&!current.Busy&&current.Error==""&&await c.ExecuteScriptAsync("!!document.querySelector('article')")=="true","14 rapid navigation content");
  Log7("IPv6 formatted "+Origin("https://[2001:db8::1]:444/")+" vs "+Origin("https://[2001:db8::1:444]/"));
  OK7(Origin("https://[2001:db8::1]:444/").EndsWith("]:444")&&Origin("https://[2001:db8::1:444]/")!=Origin("https://[2001:db8::1]:444/"),"14 IPv6 ports differ");
  ShowPanel(7);OK7(permissionOrigin14=="https://article.test","14 actual site");
  NewTab();OK7(permissionOrigin14==""&&panel==7,"14 permissions refresh on tab switch");Close(current);
  ShowPanel(-1);
  var record=new Entry("Synthetic14",site){Group="Archive"};
  lists[1].Add(record);closedFolders.Add("Archive");ShowPanel(1);
  var filter=Items.Children.OfType<Border>().Select(q=>q.Child).OfType<TextBox>().First();
  filter.Text="Synthetic14";OK7(Items.Children.OfType<StackPanel>().First().Children.OfType<DockPanel>().Count()==1,"14 search folded bookmarks");
  ConfirmEntry14(1,record);Items.Children.OfType<Button>().First().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  OK7(lists[1].Contains(record),"14 cancel deletion");
  ConfirmEntry14(1,record);Items.Children.OfType<Button>().Last().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  OK7(!lists[1].Contains(record),"14 confirm deletion");ShowPanel(-1);
  for(int n=0;n<3;n++){NewTab();Open(site+"?closing="+n);Close(current);}
  await Task.Delay(1200);OK7(current==first&&tabs.Count==1&&current.Error=="","14 close while initialising");
  Click("Home");ShowPanel(11);
  var summary=String.Join(" ",Items.Children.OfType<TextBlock>().Select(t=>t.Text));
  OK7(summary.Contains("0.39.0")&&summary.Contains("WebView2")&&!summary.Contains("article.test")&&!summary.Contains(folder),"14 local diagnostics without URL");
  await Shot("LUMAKI-14-About");ShowPanel(-1);
  double before=w.Width;w.Width=715;Click("Palette10");Press10("Стикеры");
  await Task.Delay(350);w.UpdateLayout();
  var q14=Get<TextBox>("Query");var bounds=q14.TransformToAncestor(w).TransformBounds(new Rect(0,0,q14.ActualWidth,q14.ActualHeight));
  Log7("14 narrow input "+bounds.Width+" x "+bounds.Height+" dpi "+VisualTreeHelper.GetDpi(w).PixelsPerInchX);
  OK7(bounds.Width>110&&bounds.Height>14,"14 readable compact query");
  await Shot("LUMAKI-14-Narrow");var rootView=(FrameworkElement)w.Content;
  var scaled=new System.Windows.Media.Imaging.RenderTargetBitmap((int)Math.Ceiling(rootView.ActualWidth*1.25),(int)Math.Ceiling(rootView.ActualHeight*1.25),120,120,PixelFormats.Pbgra32);
  scaled.Render(rootView);var png=new System.Windows.Media.Imaging.PngBitmapEncoder();png.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(scaled));
  using(var output=File.Create("LUMAKI-14-Narrow125.png"))png.Save(output);
  Click("LookClose10");w.Width=before;
  Click("Back");await Task.Delay(200);OK7(!current.Home&&Core(current)==c,"14 back to website");
  await Media14(site);
  if(File.Exists("Public14.flag")){
   foreach(string url in new[]{"https://example.com/","https://www.nuget.org/","https://developer.mozilla.org/en-US/docs/Web/HTML"}){
    try{var core=await Visit(url);var match=url.Contains("example")?"example domain":url.Contains("nuget")?"nuget":"html";
     string state=await core.ExecuteScriptAsync("document.body.innerText.length>50&&document.body.innerText.toLowerCase().includes('"+match+"')&&!!document.querySelector('h1,main,article')");
     Log7("PUBLIC "+new Uri(url).Host+" visible="+state+" exact="+(core.Source==url));
    }catch(Exception ex){Log7("PUBLIC "+new Uri(url).Host+" incomplete "+ex.GetType().Name);}
   }
  }
 }
 async Task Media14(string site){
  var player=current;var core=Core(player);
  player.ManualMute=true;ApplyAudio(player,core);
  OK7(core.IsMuted,"14 muted test WebView only");
  await core.ExecuteScriptAsync(@"(()=>{
   const el=document.createElement('canvas');el.width=160;el.height=90;
   const context=el.getContext('2d');const video=document.createElement('video');
   video.muted=true;video.width=160;video.height=90;video.srcObject=el.captureStream(12);
   document.body.appendChild(video);window.v14=video;
   let n=0;window.anim14=setInterval(()=>{context.fillStyle=(n++%2)?'#134':'#487';context.fillRect(0,0,160,90)},80);
   video.play().catch(()=>{});
  })()");
  await Task.Delay(2000);
  string playback=await core.ExecuteScriptAsync("!!window.v14&&!v14.paused&&v14.currentTime>0.2&&v14.videoWidth===160");
  Log7("MEDIA synthetic canvas advancing="+playback);
  await core.ExecuteScriptAsync("clearInterval(window.anim14);if(window.v14){v14.pause();v14.srcObject.getTracks().forEach(t=>t.stop());v14.remove()}");
  if(core.IsMuted){
   await core.ExecuteScriptAsync(@"(()=>{let ctx=new AudioContext();window.ctx14=ctx;
    const o=ctx.createOscillator();const g=ctx.createGain();g.gain.value=.003;
    o.connect(g);g.connect(ctx.destination);o.start();o.stop(ctx.currentTime+20);ctx.resume().catch(()=>{});})()");
   await Task.Delay(1400);
   bool signal=core.IsDocumentPlayingAudio;
   Log7("MEDIA muted audio context="+await core.ExecuteScriptAsync("ctx14.state")+" engineSignal="+signal);
   if(signal){NewTab();Sleep(player);await Task.Delay(350);OK7(!core.IsSuspended,"14 active audio exempt");Close(current);}
   await core.ExecuteScriptAsync("if(window.ctx14)ctx14.close()");
  }
  using(var fixture=new LocalFile()){
   Fixture14(fixture.url,true);core.Navigate(fixture.url);
   for(int i=0;i<220&&(jobs.Count==0||jobs[0].BytesReceived<32768);i++)await Task.Delay(60);
   OK7(jobs.Count>0&&Active(jobs[0]),"14 download active");
   var transfer=jobs[0];long startBytes=transfer.BytesReceived;NewTab();Sleep(player);await Task.Delay(600);
   OK7(!core.IsSuspended&&transfer.BytesReceived>startBytes,"14 background download progresses without sleep");
   for(int i=0;i<350&&Active(transfer);i++)await Task.Delay(80);
   OK7(transfer.State==CoreWebView2DownloadState.Completed&&new FileInfo(transfer.ResultFilePath).Length==LocalFile.size,"14 download complete");
   Close(current);
  }
 }
}









