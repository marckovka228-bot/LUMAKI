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

 sealed class Server23:IDisposable{
  TcpListener listener=new TcpListener(IPAddress.Loopback,0);
  public int script,picture,xhr,frame,redirect;public string top,cdn;
  public Server23(){
   listener.Start();string port=":"+((IPEndPoint)listener.LocalEndpoint).Port;
   top="http://localhost"+port;cdn="http://127.0.0.1"+port;Listen();
  }
  async void Listen(){try{while(true)Serve(await listener.AcceptTcpClientAsync());}catch(SocketException){}catch(ObjectDisposedException){}}
  async void Serve(TcpClient socket){
   try{using(socket)using(var stream=socket.GetStream())using(var r=new StreamReader(stream,Encoding.ASCII)){
    string line=await r.ReadLineAsync();if(line==null)return;
    while(!String.IsNullOrEmpty(await r.ReadLineAsync())){}
    string status="200 OK",type="text/html",body="<title>Local fixtures</title><main><h1>Local resource checks</h1><p>Normal page content</p></main>",more="";
    byte[] png=null;
    if(line.StartsWith("GET /page")){
     body+="<script src='"+cdn+"/fixture.js?v=1'></script><img src='"+cdn+"/image.png?v=2'><iframe src='"+cdn+"/frame'></iframe><script>let x=new XMLHttpRequest(); x.open('GET','"+cdn+"/xhr?x');x.onload=()=>document.title='XHR '+x.status;x.send();</script>";
    }else if(line.StartsWith("GET /route"))body+="<script src='/redirect'></script>";
    else if(line.StartsWith("GET /redirect")){redirect++;status="302 Found";more="Location: "+cdn+"/fixture.js?follow\r\n";}
    else if(line.StartsWith("GET /fixture.js")){script++;type="application/javascript";body="window.demo23=true;";}
    else if(line.StartsWith("GET /image.png")){picture++;type="image/png";png=Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNk+A8AAQUBAScY42YAAAAASUVORK5CYII=");}
    else if(line.StartsWith("GET /xhr")){xhr++;type="text/plain";body="ok";more="Access-Control-Allow-Origin: "+top+"\r\n";}
    else if(line.StartsWith("GET /frame"))frame++;
    byte[] data=png??Encoding.ASCII.GetBytes(body);
    var headers=Encoding.ASCII.GetBytes("HTTP/1.1 "+status+"\r\n"+more+"Content-Type: "+type+"\r\nCache-Control: no-store\r\nConnection: close\r\nContent-Length: "+data.Length+"\r\n\r\n");
    await stream.WriteAsync(headers,0,headers.Length);await stream.WriteAsync(data,0,data.Length);
   }}catch(IOException){}catch(ObjectDisposedException){}
  }
  public void Dispose(){listener.Stop();}
 }
 bool Refuse23(Action action){try{action();return false;}catch{return true;}}
 async Task Verify23(string site){
   if(File.Exists("Check40.flag")){await Verify40();return;}
  if(restart7){OK7(exceptions08.SetEquals(new[]{"https://article.test"})&&tabs.All(t=>t.Pause23=="")&&network.easy>50000,"23 persistent exact exception only");return;}
  await filtersReady12;var shipped=network;
  OK7(shipped.easy>50000&&shipped.problem==""&&shipped.revision23>0,"23 original lists");
  Log7("23 "+shipped.Stats23()+" version "+shipped.revision23);
  var rules=new Network09();
  rules.Parse(new[]{"||ads.test^","@@||ads.test^$image","@@||cdn.ads.test^$xhr,stylesheet","@@||ads.test^$third-party","@@||ads.test^$script,domain=a.test","@@||ads.test^$~document","||bad.test^$script,unknown","||a..test^","||port.test:80^","||bad.test^$third-party","||пример.рф^$font","||xn--.test^","||abc.test^/foo","||abc.test^$domain=test.org","||script.test^$script,media","@@||ok.ads.test^","ads.test##.foo","ads.test##.bar","ads.test#@#.foo"});
  OK7(rules.Block("ads.test","$script")&&!rules.Block("ads.test","$image")&&rules.Block("ads.test","$font")&&rules.Block("ads.test","$xmlhttprequest"),"23 narrow image exception");
  OK7(!rules.Block("cdn.ads.test","$xmlhttprequest")&&!rules.Block("sub.cdn.ads.test","$stylesheet")&&rules.Block("cdn.ads.test","$script")&&!rules.Block("ok.ads.test","$script"),"23 multi-type + descendant");
  OK7(rules.skipped23==8&&!rules.Block("bad.test","$script")&&!rules.Block("abc.test")&&!rules.Block("badads.test")&&!rules.Block("a..ads.test")&&rules.Block("CDN.ADS.TEST.","$script"),"23 unsupported skipped and label boundary");
  OK7(rules.Block("xn--e1afmkfd.xn--p1ai","$font")&&rules.Block("пример.рф","$font")&&Origin23("https://пример.рф:8443/a")=="https://xn--e1afmkfd.xn--p1ai:8443","23 IDNA and port");
  OK7(rules.Masks("ads.test").SequenceEqual(new[]{".bar"})&&rules.Block("script.test","$media")&&!rules.Block("script.test","$font"),"23 selector exception isolated");
  OK7(Kind11(CoreWebView2WebResourceContext.Fetch)=="$xmlhttprequest"&&Kind11(CoreWebView2WebResourceContext.Document)==null&&Kind11(CoreWebView2WebResourceContext.Other)==null,"23 unknown and documents pass");
  var bytes=Local23(D09("EasyList.txt"));string list=utf16safe.GetString(bytes);
  var stale=utf16safe.GetBytes(list.Replace(shipped.revision23.ToString(),"202001010000"));
  OK7(Refuse23(()=>Preview23(stale,shipped.revision23))&&Refuse23(()=>Preview23(new byte[]{255,0},0))&&Refuse23(()=>Preview23(new byte[6000001],0)),"23 old invalid oversize rejected");
  var preview=await Task.Run(()=>Preview23(bytes,shipped.revision23));
  OK7(preview.easy==shipped.easy&&!File.Exists(Custom09),"23 preview no writes");
  var installed=await Task.Run(()=>Replace09(bytes));string check=Digest16(File.ReadAllBytes(Custom09));
  OK7(Refuse23(()=>Replace09(new byte[]{1,0}))&&Digest16(File.ReadAllBytes(Custom09))==check,"23 corrupt replacement left active copy untouched");
  var modified=utf16safe.GetBytes(list.Replace("! Title: EasyList","! Title: EasyList\n||marker23.test^$script"));
  var second=await Task.Run(()=>Replace09(modified));OK7(second.Block("marker23.test","$script")&&!installed.Block("marker23.test","$script"),"23 atomic swap");
  var restored=await Task.Run(()=>Replace09(Local23(Custom09+".bak"),true));OK7(!restored.Block("marker23.test","$script")&&Digest16(File.ReadAllBytes(Custom09))==check,"23 rollback");
  using(var s=new Server23()){
   var f=new Network09();f.Parse(new[]{"||127.0.0.1^","@@||127.0.0.1^$image","@@||127.0.0.1^$third-party"});network=f;
   var c=await Visit(s.top+"/page?one");await Task.Delay(260);
   Log7("23 script "+s.script+" image "+s.picture+" xhr "+s.xhr+" frame "+s.frame+" blocked "+current.Blocked);
   OK7(s.script==0&&s.picture==1&&s.xhr==0&&s.frame==1&&current.Blocked==2&&await c.ExecuteScriptAsync("document.querySelector('main').textContent.includes('Normal')")=="true","23 actual image allowed script xhr stopped frame and content ok");
   await Visit(s.top+"/route");await Task.Delay(220);Log7("23 redirect "+s.redirect+" script "+s.script+" blocked "+current.Blocked);
   OK7(s.redirect==1&&s.script==0&&current.Blocked==1,"23 redirect to filtered host");
   f.Parse(new[]{"@@||127.0.0.1^$xmlhttprequest"});await Visit(s.top+"/page?two");await Task.Delay(260);
   OK7(s.script==0&&s.picture==2&&s.xhr==1&&current.Blocked==1,"23 XHR exception actual");
   var a=current;Toggle23(a,s.top);ShowPanel(6);await Shot17("Pause");ShowPanel(-1);
   await Visit(s.top+"/page?three");await Task.Delay(260);OK7(s.script==1&&s.xhr==2&&a.Blocked==0,"23 temporary pause lasts on reload");
   NewTab();await Visit(s.top+"/page?four");await Task.Delay(230);OK7(s.script==1&&current.Blocked==1,"23 different tab stays protected");
   Close(current);Select(a);await Visit(s.cdn+"/frame?direct");OK7(a.Pause23==""&&a.Blocked==0,"23 top-level unaffected and pause clears");
   network=shipped;ShowPanel(6);await Shot17("Shield");
   NewTab();await Task.Delay(170);OK7(displayed23==""&&viewed23==current&&counter23.Text.EndsWith("0"),"23 panel follows tab");
   ShowPanel(-1);Close(current);
  }
  await Visit(site);ToggleException08(Active08());var inc=NewWindow(true);await inc.filtersReady12;
  OK7(!inc.exceptions08.Any()&&inc.blockAds&&inc.network.easy==shipped.easy,"23 private isolation");inc.w.Close();
  var hosts=new[]{"cdn.safe.test","analytics.163.com","a.doubleclick.net","www.example.org"};
  var watch=Stopwatch.StartNew();int hits=0;for(int i=0;i<60000;i++)if(shipped.Block(hosts[i%4],"$script"))hits++;
  Log7("23 60k checks "+watch.ElapsedMilliseconds+" ms hits "+hits+" managed MiB "+GC.GetTotalMemory(false)/1048576+" host MiB "+Process.GetCurrentProcess().WorkingSet64/1048576);
  OK7(hits>=15000,"23 speed fixture");
 }
}