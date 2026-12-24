// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.IO;
using System.Net;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using Microsoft.Web.WebView2.Core;
partial class Browser{
 string audit;
 void Check(bool ok,string name){
  File.AppendAllText("auditC.log",name+" "+(ok?"PASS":"FAIL")+"\n");if(!ok)throw new Exception(name);
 }
 void Press(string label){
  var b=Items.Children.OfType<Button>().First(x=>((TextBlock)x.Content).Text.Contains(label));
  b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
 }
 [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr win,int msg,IntPtr wp,IntPtr lp);
 int Hit(double x,double y){
  var p=w.PointToScreen(new Point(x,y));return (int)SendMessage(new WindowInteropHelper(w).Handle,0x84,IntPtr.Zero,new IntPtr(((int)p.Y<<16)|((int)p.X&65535)));
 }
 async Task Shot(string name){
  await Task.Delay(260);w.UpdateLayout();Snapshot(name+".png");
 }
 async Task Look(){
  await Task.Delay(240);
  var dpi=VisualTreeHelper.GetDpi(w).PixelsPerInchX;
  File.AppendAllText("auditC.log","DPI "+dpi+" caption "+Hit(w.ActualWidth*.59,20)+" resize "+Hit(1,100)+" close "+Hit(w.ActualWidth-25,20)+"\n");
  Check(Hit(w.ActualWidth*.59,20)==2&&Hit(1,100)==10&&Hit(w.ActualWidth-25,20)==1,"window hit tests");
  Click("MaxWin");await Task.Delay(350);Check(w.WindowState==WindowState.Maximized,"maximize");var close=B("CloseWin");var pt=close.PointToScreen(new Point(close.ActualWidth-1,5));File.AppendAllText("auditC.log","max btn xy "+pt.X+" "+pt.Y+" work width "+SystemParameters.WorkArea.Width*dpi/96+"\n");await Shot("LUMAKI-Maximized");
  Click("MaxWin");await Task.Delay(320);Check(w.WindowState==WindowState.Normal,"restore");
  Click("MinWin");await Task.Delay(330);Check(w.WindowState==WindowState.Minimized,"minimize");
  w.WindowState=WindowState.Normal;await Task.Delay(350);Keys(Key.F11,0);await Task.Delay(220);Check(!Get<Grid>("Strip").IsVisible,"F11");Keys(Key.F11,0);await Task.Delay(240);Check(Get<Grid>("Strip").IsVisible,"return");
  Click("Settings");Press("Сбросить оформление");Check(theme==0&&!compact&&rail&&clock&&wallpaper=="","reset");
  for(int i=1;i<=3;i++){Press("Тема ·");Check(theme==i%3,"theme "+theme);await Shot("Theme"+theme);}
  Press("Боковая панель");Check(!Get<UIElement>("Rail").IsVisible,"rail");Press("Боковая панель");
  Press("Компактный режим");Check(Get<Grid>("Strip").Height==41,"compact");
  Press("Дата и время");Check(Get<TextBlock>("Clock").Text=="","clock");
  Press("Игровой режим");Check(game&&Get<Image>("Art").Effect==null,"game");Press("Игровой режим");
  Press("Анимации");Check(!Get<Grid>("Lumo").RenderTransform.HasAnimatedProperties||Get<CheckBox>("Motion").IsChecked==true,"motion");
  wallpaper=Path.Combine(folder,"test-wall.png");using(var src=Resource("Aki_shrug_v2.png"))using(var dst=File.Create(wallpaper))src.CopyTo(dst);LoadWall();Press("Видимость обоев");
  Check(Get<Image>("Wallpaper").Source!=null&&Get<Image>("Wallpaper").Opacity==.5,"wallpaper and opacity");Press("Убрать обои");Check(Get<Image>("Wallpaper").Source==null,"remove wallpaper");
  Press("Тема ·");Click("Dismiss");
  var sw=Stopwatch.StartNew();for(int j=0;j<8;j++){Click("Settings");w.UpdateLayout();Click("Dismiss");w.UpdateLayout();}
  File.AppendAllText("auditC.log","mean settings open+close layout ms "+sw.ElapsedMilliseconds/8.0+"\n");
 }
 async Task<CoreWebView2> Visit(string url){
  Open(url);
  for(int i=0;i<420;i++){
   var c=Core(current);
   if(current.Error!="")throw new Exception("navigation "+current.Error);
   if(c!=null&&!current.Busy&&c.Source==url&&await c.ExecuteScriptAsync("document.readyState")=="\"complete\"")return c;
   await Task.Delay(100);
  }throw new Exception("visit timeout");
 }
 async Task Diagnostics(CoreWebView2 c){
  try{
   await c.ExecuteScriptAsync(@"(()=>{window.lumCheck='none';const pc=new RTCPeerConnection({iceServers:[]});pc.createDataChannel('test');pc.onicecandidate=e=>{if(e.candidate&&e.candidate.type==='host'){if(e.candidate.address?.endsWith('.local')){if(window.lumCheck==='none')window.lumCheck='mDNS'}else window.lumCheck='numeric or unknown'}};pc.createOffer().then(o=>pc.setLocalDescription(o));setTimeout(()=>pc.close(),2200)})()");
   await Task.Delay(2500);
   string rtc=await c.ExecuteScriptAsync("window.lumCheck");File.AppendAllText("auditC.log","RTC "+(rtc=="\"mDNS\""?"mDNS":rtc=="\"none\""?"none":"numeric or unknown")+"\n");
  }catch{File.AppendAllText("auditC.log","RTC unavailable\n");}
  try{
   const string endpoint="https://checkip.amazonaws.com/";
   using(var cl=new WebClient()){
    var a=cl.DownloadStringTaskAsync(endpoint);if(await Task.WhenAny(a,Task.Delay(9000))!=a)throw new TimeoutException();
    IPAddress source,target;if(!IPAddress.TryParse((await a).Trim(),out source))throw new Exception();
    var v=await Visit(endpoint);
    if(!IPAddress.TryParse((await v.ExecuteScriptAsync("document.body.innerText.trim()")).Trim('"'),out target))throw new Exception();
    File.AppendAllText("auditC.log",source.Equals(target)?"egress same\n":"egress differs\n");
   }
  }catch{File.AppendAllText("auditC.log","egress unavailable\n");}
 }
 async void Audit(object s,EventArgs e){
  w.ContentRendered-=Audit;
  try{
   File.AppendAllText("auditC.log",audit+"\n");
   if(audit=="--audit")await Look();
   if(audit=="--audit-private")Check(theme==1&&compact&&!clock&&shade==2,"settings survived restart");
   if(audit=="--audit-clear"){
    Click("Settings");Press("Сбросить оформление");Click("Dismiss");await Shot("LUMAKI-04-Home");
    Click("Settings");await Shot("LUMAKI-04-Look");Click("Dismiss");
   }
   const string site="https://www.nuget.org/";
   var c=await Visit(site);
   Check(c.Profile.IsInPrivateModeEnabled==priv,"private flag");
   Check(!c.Settings.IsWebMessageEnabled&&!c.Settings.AreHostObjectsAllowed&&!Web("file:///C:/")&&!Web("mailto:")&&!Web("javascript:void(0)"),"host and scheme policy");
   string value=await c.ExecuteScriptAsync("localStorage.getItem('lumakiAudit')");
   var cm=c.CookieManager;var cookies=await cm.GetCookiesAsync(site);
   string tag=audit=="--audit-clear"?"normal":"";
   File.AppendAllText("auditC.log","storage normal="+(value=="\"normal\"")+" cookie normal="+cookies.Any(q=>q.Name=="lumakiAudit"&&q.Value=="normal")+"\n");
   Check(tag==""?value=="null"&&!cookies.Any(q=>q.Name=="lumakiAudit"):value=="\"normal\""&&!cookies.Any(q=>q.Name=="lumakiAudit"&&q.Value!="normal"),"cookie and storage boundary");
   if(priv)Check(lists[2].Count==0&&lists[3].Count==0,"no saved private lists");
   if(audit=="--audit"||audit=="--audit-private"){
    var mark=priv?"private":"normal";cm.AddOrUpdateCookie(cm.CreateCookie("lumakiAudit",mark,"www.nuget.org","/"));
    await c.ExecuteScriptAsync("localStorage.setItem('lumakiAudit','"+mark+"')");
    Check((await c.ExecuteScriptAsync("localStorage.getItem('lumakiAudit')"))=="\""+mark+"\""&&(await cm.GetCookiesAsync(site)).Any(q=>q.Name=="lumakiAudit"&&q.Value==mark),"write test marker");
   }
   if(audit=="--audit"){
    Click("Shield");Press("сменить");Check(c.Profile.PreferredTrackingPreventionLevel==CoreWebView2TrackingPreventionLevel.Strict,"strict");
    Press("сменить");Check(c.Profile.PreferredTrackingPreventionLevel==CoreWebView2TrackingPreventionLevel.Balanced,"balanced");
    var prior=tabs.Count;await c.ExecuteScriptAsync("window.open('https://www.nuget.org/','_blank'); navigator.geolocation.getCurrentPosition(()=>{},()=>{});");
    await Task.Delay(900);Check(tabs.Count==prior,"no automatic popup");
    File.AppendAllText("auditC.log","denied permission requests "+denied+"\n");
    int received=0;
    EventHandler<CoreWebView2WebMessageReceivedEventArgs> watcher=(a,b)=>{received++;};
    c.WebMessageReceived+=watcher;
    await c.ExecuteScriptAsync("(()=>{try{window.chrome.webview.postMessage('test')}catch{}})()");
    await Task.Delay(700);c.WebMessageReceived-=watcher;
    Check(received==0&&!c.Settings.IsWebMessageEnabled,"no message delivered");
    Click("Discard");Click("Dismiss");ToggleStar();Click("Home");Click("Shield");await Shot("LUMAKI-04-Privacy");Click("Dismiss");
   }
   if(audit=="--audit-clear"){
    cm.AddOrUpdateCookie(cm.CreateCookie("lumakiAudit","normal","www.nuget.org","/"));Check((await cm.GetCookiesAsync(site)).Any(q=>q.Name=="lumakiAudit"&&q.Value=="normal"),"marker before purge");await Purge();Check(!(await cm.GetCookiesAsync(site)).Any(q=>q.Name=="lumakiAudit")&&await c.ExecuteScriptAsync("localStorage.getItem('lumakiAudit')")=="null"&&lists[2].Count==0&&lists[3].Count==0,"clear profile");
    await Diagnostics(c);
   }
   File.AppendAllText("auditC.log","END OK\n");
  }catch(Exception ex){File.AppendAllText("auditC.log",ex.ToString()+"\n");}
  await w.Dispatcher.InvokeAsync(new Action(()=>Click("CloseWin")));
 }
}
