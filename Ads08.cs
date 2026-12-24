// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;
using System.Windows.Media;
using Microsoft.Web.WebView2.Core;
partial class Browser {
 // LUMAKI local domain rules, authored here. Domain names only, no imported filter lists.
 static readonly HashSet<string> adHosts=new HashSet<string>(("doubleclick.net googlesyndication.com googleadservices.com google-analytics.com adservice.google.com "+
  "adnxs.com adsrvr.org criteo.com criteo.net taboola.com outbrain.com pubmatic.com rubiconproject.com "+
  "openx.net ads.yahoo.com amazon-adsystem.com media.net adform.net casalemedia.com scorecardresearch.com "+
  "mc.yandex.ru mc.yandex.com an.yandex.ru adfox.ru ads.vk.com top-fwz1.mail.ru").Split(' '),StringComparer.OrdinalIgnoreCase);
 bool blockAds=true;
 HashSet<string> exceptions08=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
 string adsPath{get{return Path.Combine(folder,"ad-preferences.txt");}}
 string synthetic08="";
 static string Site08(string url){
  return Origin23(url);
 }
 string Active08(){return current==null||current.Home||Core(current)==null?"":Site08(Core(current).Source);}
 void LoadAds08(){InitFilters09();
  if(priv)return;
  try{if(File.Exists(adsPath)){var a=File.ReadAllLines(adsPath);blockAds=a.FirstOrDefault()!="off";exceptions08.UnionWith(a.Skip(1).Where(q=>Site08(q)==q));}}catch(IOException){}
 }
 void SetAds08(bool enabled){
  blockAds=enabled;Shield08();
  if(!priv){
   foreach(var q in windows.Where(q=>q!=this&&!q.priv&&q.folder==folder)){
    q.blockAds=enabled;q.exceptions08=new HashSet<string>(exceptions08,StringComparer.OrdinalIgnoreCase);q.Shield08();
   }
   try{Write16(adsPath,Join16(new[]{enabled?"on":"off"}.Concat(exceptions08)));}
   catch(Exception){MessageBox.Show(w,"Правила действуют до закрытия окна.");}
  }
 }
 void ToggleException08(string site){
  if(site==""||Active08()!=site)return;
  current.Pause23="";if(!exceptions08.Remove(site))exceptions08.Add(site);
  SetAds08(blockAds);
 }
 void Shield08(){
  if(current==null)return;
  var b=B("Shield");bool active=blockAds&&!Paused23(current,Active08())&&!exceptions08.Contains(Active08());
  b.Width=54;b.FontFamily=new FontFamily("Segoe UI");b.FontSize=12;
  var row=new StackPanel{Orientation=Orientation.Horizontal};
  row.Children.Add(new TextBlock{FontFamily=new FontFamily("Segoe MDL2 Assets"),Text="\uEA18",FontSize=16,Margin=new Thickness(0,0,4,0)});
  row.Children.Add(new TextBlock{Text=current.Blocked.ToString()});b.Content=row;
  b.Foreground=Ink(active?"#67F5A4":"#BDB6C7");
  b.ToolTip=(active?"Защита включена":"Фильтр отключён")+" · заблокировано запросов: "+current.Blocked;
  AutomationProperties.SetName(b,b.ToolTip.ToString());Refresh23();
 }
 void AdsPanel08(){
  var site=Active08();viewed23=current;displayed23=site;
  counter23=Note("Заблокировано запросов · "+current.Blocked);counter23.Foreground=Ink("#67F5A4");
  var tab=current;
  if(site!=""&&blockAds&&!exceptions08.Contains(site)){
   bool paused=Paused23(tab,site);
   Row(paused?"Возобновить в этой вкладке":"Пауза в этой вкладке",()=>{Toggle23(tab,site);ShowPanel(6);});
   Note(paused?"Пауза до смены сайта или закрытия вкладки.":"Пауза действует только на этот адрес сайта в текущей вкладке.");
  }
  Row(blockAds?"✓   Общий фильтр включён":"○   Общий фильтр отключён",()=>{SetAds08(!blockAds);ShowPanel(6);});
  if(site!=""){
   Note(site);
   Row(exceptions08.Contains(site)?"Отменить исключение":"Добавить исключение",()=>{ToggleException08(site);ShowPanel(6);});
  }
  Note(network.Stats23());Note(FilterState40());Note(WorkerStatus40());Note("Подмножество uAssets и EasyList. Документы и неизвестные типы пропускаются. Счётчик не включает скрытые элементы.");
  Note("Действует на новые запросы. Обновите страницу для повторной загрузки. "+(priv?"Изменения только в приватном окне.":"Исключения сохраняются в профиле."));
 }
 void Filter08(Tab tab,CoreWebView2 c){FilterSource40(tab,c);}
sealed class Server08:IDisposable {
  TcpListener listener=new TcpListener(IPAddress.Loopback,0);
  public string top,ad;public int hits,good;
  public Server08(){
   listener.Start();int port=((IPEndPoint)listener.LocalEndpoint).Port;
   top="http://localhost:"+port;ad="http://127.0.0.1:"+port;Accept();
  }
  bool stopped;async void Accept(){try{while(!stopped)Reply(await listener.AcceptTcpClientAsync());}catch(SocketException){}catch(ObjectDisposedException){}}
  async void Reply(TcpClient socket){
   try{using(socket)using(var stream=socket.GetStream())using(var reader=new StreamReader(stream,Encoding.ASCII)){
    var line=await reader.ReadLineAsync();if(line==null)return;
    while(!String.IsNullOrEmpty(await reader.ReadLineAsync())){}
    string body="ok";
    if(line.StartsWith("GET /ads.js")){hits++;body="window.mockAd=1;";}
    else if(line.StartsWith("GET /good.js")){good++;body="window.good=1;";}
    else if(line.StartsWith("GET /story"))body="<title>Local test</title><style>body{background:#191921;color:#eee;font:20px Segoe UI;padding:10%}strong{color:#67f5a4}</style><h1>Local filter test</h1><p id=status>Loading</p><script src='/good.js'></script><script src='"+ad+"/ads.js'></script><script>document.getElementById('status').textContent=window.good&&!window.mockAd?'Normal resource loaded. Test ad blocked.':'Check network log';</script>";
    var bytes=Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nContent-Type: "+(line.Contains(".js")?"application/javascript":"text/html")+"\r\nCache-Control: no-store\r\nConnection: close\r\nContent-Length: "+body.Length+"\r\n\r\n"+body);
    await stream.WriteAsync(bytes,0,bytes.Length);
   }}catch(IOException){}catch(ObjectDisposedException){}
  }
  public void Dispose(){stopped=true;listener.Stop();}
 }
 async Task AdsTest08(){
  OK7(AdHost("a.doubleclick.net.")&&AdHost("DOUBLECLICK.NET")&&!AdHost("notdoubleclick.net")&&!AdHost("doubleclick.net.invalid"),"domain boundary");
  var watch=Stopwatch.StartNew();int n=0;for(int i=0;i<20000;i++)if(AdHost(i%2==0?"cdn.safe.test":"img.doubleclick.net"))n++;
  watch.Stop();Log7("suffix checks 20000 in ms "+watch.ElapsedMilliseconds+" hits "+n);
  using(var server=new Server08()){
   synthetic08=server.ad;
   var c=await Visit(server.top+"/story?one");
   Log7("initial hits "+server.hits+" good "+server.good+" blocked "+current.Blocked);
   OK7(server.hits==0&&server.good==1&&current.Blocked==1&&await c.ExecuteScriptAsync("window.good")=="1","real subresource prevented");
   await Capture(c,6,"LUMAKI-08-Shield.png");
   ToggleException08(server.top);await Visit(server.top+"/story?two");
   OK7(server.hits==1&&server.good==2&&current.Blocked==0,"exact site exception");
   ToggleException08(server.top);SetAds08(false);await Visit(server.top+"/story?three");OK7(server.hits==2,"global off");
   SetAds08(true);var topPage=await Visit(server.ad+"/top");OK7(await topPage.ExecuteScriptAsync("document.body.innerText")== "\"ok\"","top-level allowed");
   var secret=NewWindow(true);secret.synthetic08=server.ad;
   var before=File.ReadAllText(adsPath);int history=lists[2].Count;
   await secret.Visit(server.top+"/story?private");secret.ToggleException08(server.top);
   OK7(secret.current.Blocked==1&&secret.lists[2].Count==0&&lists[2].Count==history&&File.ReadAllText(adsPath)==before&&!exceptions08.Contains(server.top),"private no write");
   secret.w.Close();synthetic08="";
  }
 }
}