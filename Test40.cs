// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only

using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Web.WebView2.Core;
partial class Browser {
 sealed class Server40:IDisposable {
  readonly TcpListener l=new TcpListener(IPAddress.Loopback,0);
  public string top,cdn,redirectOther;public int blocked,allowed,frames,redirected;
  bool done;
  public Server40(){l.Start();int port=((IPEndPoint)l.LocalEndpoint).Port;top="http://127.0.0.1:"+port;cdn=top;Listen();}
  async void Listen(){try{while(!done)Serve(await l.AcceptTcpClientAsync());}catch(SocketException){}catch(ObjectDisposedException){}}
  async void Serve(TcpClient client){
   try{using(client)using(var stream=client.GetStream())using(var r=new StreamReader(stream,Encoding.ASCII)){
    string line=await r.ReadLineAsync();if(line==null)return;while(!String.IsNullOrEmpty(await r.ReadLineAsync())){}
    string target=line.Split(' ')[1],path=target.Split('?')[0];string type="text/html",body="<title>QA40</title>";
    if(path=="/redirect"||path=="/redirect-other"){redirected++;var destination=path=="/redirect"?"/blocked?redirect":redirectOther;var h301=Encoding.ASCII.GetBytes("HTTP/1.1 302 Found\r\nLocation: "+destination+"\r\nCache-Control: no-store\r\nContent-Length: 0\r\nConnection: close\r\n\r\n");await stream.WriteAsync(h301,0,h301.Length);return;}else if(path=="/page"){
     body+="<main>local QA</main><iframe src='"+cdn+"/frame'></iframe>";
    }else if(path=="/seed")body+="<main>seed</main>";
    else if(path=="/shared.js"){
     type="application/javascript";body="onconnect=e=>{let p=e.ports[0];p.onmessage=async e=>{try{let x=await fetch('"+cdn+"/blocked?shared');let y=await fetch('"+cdn+"/allowed?shared');p.postMessage(x.status+'|'+y.status);}catch(x){p.postMessage('ERR '+String(x));}};p.start();};";
    }else if(path=="/worker.js") {
     type="application/javascript";body="self.addEventListener('install',e=>self.skipWaiting());self.addEventListener('activate',e=>e.waitUntil(self.clients.claim()));self.addEventListener('message',e=>e.waitUntil((async()=>{try{let x=await fetch('"+cdn+"/blocked?service');let y=await fetch('"+cdn+"/allowed?service');e.source.postMessage(x.status+'|'+y.status);}catch(x){e.source.postMessage('ERR '+String(x));}})()));";
    }else if(path=="/blocked"){blocked++;type="text/plain";body="bad";}
    else if(path=="/allowed"){allowed++;type="text/plain";body="ok";}
    else if(path=="/frame"){frames++;body="<title>frame loaded</title>";}
    var b=Encoding.UTF8.GetBytes(body);
    var h=Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nContent-Type: "+type+"\r\nCache-Control: no-store\r\nConnection: close\r\nAccess-Control-Allow-Origin: *\r\nContent-Length: "+b.Length+"\r\n\r\n");
    await stream.WriteAsync(h,0,h.Length);await stream.WriteAsync(b,0,b.Length);
   }}catch(IOException){}catch(ObjectDisposedException){}
  }
  public void Dispose(){done=true;l.Stop();}
 }
 async Task<string> Wait40(CoreWebView2 c,string marker){
  for(int n=0;n<100;n++){await Task.Delay(150);var x=await c.ExecuteScriptAsync("window."+marker+"||''");if(x!="\"\""&&x!="null")return x;}
  return "TIMEOUT";
 }
 async Task Verify40(){
  await filtersReady12;
  OK7(network.problem==""&&network.revision23==202612222010&&network.easy>50000&&network.ExtraCount40>0,"40 pinned shipped data parsed");
  var book=new Network09();
  book.Parse(new[]{"||deny.test/path$script","@@||deny.test/path/safe$script","||abc.test^$third-party","||ifrm.test^$subdocument","||deny.test/*$script","||deny.test/path$redirect=unsafe","||allow.test^$~third-party","@@||abc.test^$first-party"});
  OK7(book.BlockRequest40(new Uri("https://deny.test/path"),"$script","https://good.test",false)&&!book.BlockRequest40(new Uri("https://deny.test/pathology"),"$script","https://good.test",false)&&!book.BlockRequest40(new Uri("https://deny.test/path/safe"),"$script","https://good.test",false)&&!book.BlockRequest40(new Uri("https://deny.test/path"),"$image","https://good.test",false),"40 literal path/type/exception; no similar path false positive");
  OK7(book.BlockRequest40(new Uri("https://abc.test"),"$script","https://good.invalid",false)&&!book.BlockRequest40(new Uri("https://abc.test"),"$script","https://good.test",false)&&!book.BlockRequest40(new Uri("https://abc.test"),"$script","",false),"40 party known only");
  OK7(!book.BlockRequest40(new Uri("https://ifrm.test/frame"),"$subdocument","https://good.test",true),"40 subdocument unsupported safely skipped");
  OK7(book.skipped23==3,"40 unsupported path wildcard and redirect skipped");
  using(var s=new Server40()){
   var local=new Network09();local.Parse(new[]{"||127.0.0.1/blocked$xmlhttprequest","||127.0.0.1/frame$subdocument"});network=local;
   httpsOnly40=false;var c=await Visit(s.top+"/page");
   var a=current;Member40 m=Members40[c];
   OK7(m.Scope.Ready&&m.Scope.Owner==m,"40 worker source registered for normal scope");
   await Task.Delay(750);Log7("40 iframe server "+s.frames+" blocked "+current.Blocked+" source "+c.Source+" top "+FilterOrigin40(current,c));OK7(s.frames==1&&current.Blocked==0,"40 documented iframe limit; no false blocked count");
   await c.ExecuteScriptAsync("window.r40='';(async()=>{try{let x=await fetch('"+s.cdn+"/blocked?document');let y=await fetch('"+s.cdn+"/allowed?document');window.r40=x.status+'|'+y.status;}catch(e){window.r40='ERR '+String(e);}})()");
   string got=await Wait40(c,"r40");Log7("40 document "+got+" counts "+s.blocked+"/"+s.allowed);
   OK7(got=="\"403|200\""&&s.blocked==0&&s.allowed==1,"40 actual document fetch; real server counters");
   await c.ExecuteScriptAsync("window.r40='';try{let worker=new SharedWorker('/shared.js');window.keep40=worker;worker.port.onmessage=e=>window.r40=e.data;worker.port.start();worker.port.postMessage(1);}catch(e){window.r40='ERR '+String(e);}");
   got=await Wait40(c,"r40");Log7("40 shared "+got+" counts "+s.blocked+"/"+s.allowed+" profile blocked "+m.Scope.Blocked);
   OK7(got=="\"403|200\""&&s.blocked==0&&s.allowed==2&&m.Scope.Blocked==1,"40 actual shared worker protected; server counters");
   await c.ExecuteScriptAsync("window.r40='';(async()=>{try{navigator.serviceWorker.addEventListener('message',e=>window.r40=e.data);await navigator.serviceWorker.register('/worker.js');let r=await navigator.serviceWorker.ready;r.active.postMessage(1);}catch(e){window.r40='ERR '+String(e);}})()");
   got=await Wait40(c,"r40");Log7("40 service "+got+" counts "+s.blocked+"/"+s.allowed+" profile blocked "+m.Scope.Blocked);
   OK7(got=="\"403|200\""&&s.blocked==0&&s.allowed==3&&m.Scope.Blocked==2,"40 actual service worker protected; server counters");
   NewTab();var d=await Visit(s.top+"/seed");var b=current;var mb=Members40[d];
   OK7(m.Scope==mb.Scope&&mb.Scope.Owner==m&&m.Scope.Members.Count==2,"40 one worker owner across two views");
   var privateWindow=NewWindow(true);privateWindow.httpsOnly40=false;var pc=await privateWindow.Visit(s.top+"/seed");var pm=Members40[pc];
   OK7(pm.Scope!=m.Scope&&pm.Scope.Owner==pm,"40 private separate worker scope");
   privateWindow.w.Close();Close(a);
   OK7(mb.Scope.Ready&&mb.Scope.Owner==mb&&mb.Scope.Members.Count==1,"40 worker owner transferred after close");
   await d.ExecuteScriptAsync("window.r40='';try{let worker=new SharedWorker('/shared.js');window.keep40=worker;worker.port.onmessage=e=>window.r40=e.data;worker.port.start();worker.port.postMessage(1);}catch(e){window.r40='ERR '+String(e);}");
   got=await Wait40(d,"r40");Log7("40 reassign "+got+" counts "+s.blocked+"/"+s.allowed);
   OK7(got=="\"403|200\""&&s.blocked==0&&s.allowed==4&&mb.Scope.Blocked==3,"40 worker still protected after owner migration");
   await d.ExecuteScriptAsync("window.r41='';(async()=>{try{let x=await fetch('/redirect');window.r41=String(x.status);}catch(e){window.r41='ERR '+String(e);}})()");
   got=await Wait40(d,"r41");Log7("41 redirected fetch "+got+" counters "+s.blocked+"/"+s.allowed);OK7(got=="\"403\""&&s.blocked==0,"41 redirect target filtered before server request");
   httpsOnly40=true;b.ApprovedHttp40=HttpOrigin40(s.top);
   await d.ExecuteScriptAsync("window.r41='';(async()=>{try{let x=await fetch('/allowed?approvedDocument');window.r41=String(x.status);}catch(e){window.r41='ERR '+String(e);}})()");
   got=await Wait40(d,"r41");Log7("41 approved document "+got+" counters "+s.blocked+"/"+s.allowed);OK7(got=="\"200\""&&s.allowed==5,"41 HTTP exception permits only approved document scope");
   blockAds=false;
   await d.ExecuteScriptAsync("window.r40='';window.keep40.port.postMessage(2)");
   got=await Wait40(d,"r40");Log7("41 HTTPS-only shared worker "+got+" counters "+s.blocked+"/"+s.allowed);OK7(got=="\"403|403\""&&s.blocked==0&&s.allowed==5,"41 approved tab cannot exempt shared worker from HTTPS-only when ad filter off");
   await d.ExecuteScriptAsync("window.r40='';(async()=>{try{navigator.serviceWorker.addEventListener('message',e=>window.r40=e.data);let r=await navigator.serviceWorker.ready;r.active.postMessage(2);}catch(e){window.r40='ERR '+String(e);}})()");
   got=await Wait40(d,"r40");Log7("41 HTTPS-only service worker "+got+" counters "+s.blocked+"/"+s.allowed);OK7(got=="\"403|403\""&&s.blocked==0&&s.allowed==5,"41 approved tab cannot exempt service worker from HTTPS-only when ad filter off");
   using(var other=new Server40()){
    s.redirectOther=other.top+"/allowed";
    int before=s.redirected;
    await d.ExecuteScriptAsync("window.r41='';(async()=>{try{let x=await fetch('/redirect-other');window.r41=String(x.status);}catch(e){window.r41='ERR '+String(e);}})()");
    got=await Wait40(d,"r41");Log7("41 cross-origin HTTP redirect "+got+" target server "+other.allowed+" redirect count "+s.redirected);
    OK7(s.redirected==before+1&&other.allowed==0&&(got=="\"403\""||got.StartsWith("\"ERR ",StringComparison.Ordinal)),"41 HTTP exception does not transfer to redirect target origin");
    await d.ExecuteScriptAsync("let f=document.createElement('iframe');f.src='"+other.top+"/frame';document.body.appendChild(f);");await Task.Delay(1000);
    Log7("41 other HTTP origin iframe received "+other.frames);OK7(other.frames==0,"41 HTTP exception does not transfer to iframe origin");
   }
   OK7(DownloadTransport41(b,s.top+"/file")&&!DownloadTransport41(b,"http://127.0.0.1:1/file")&&DownloadTransport41(b,"blob:"+s.top+"/fixture-id")&&!DownloadTransport41(b,"blob:http://127.0.0.1:1/fixture-id"),"41 download destination URL policy exact permitted origin and same-origin blob");
   httpsOnly40=false;blockAds=true;
   await d.ExecuteScriptAsync("localStorage.setItem('test40','yes');document.cookie='test40=1; Max-Age=7200; Path=/';");
   OK7(await d.ExecuteScriptAsync("localStorage.getItem('test40')")=="\"yes\"","40 synthetic site data seed");
   OK7(!await FullSiteClear40(false)&&!await FullSiteClear40(true),"40 full clear refuses without consent or while page open");
   Close(b);
   OK7(await FullSiteClear40(true),"40 opt-in clear isolated profile");
   var after=await Visit(s.top+"/seed");
   OK7(await after.ExecuteScriptAsync("localStorage.getItem('test40')")=="null"&&await after.ExecuteScriptAsync("document.cookie.includes('test40=1')")=="false","40 site storage/cookie cleared");
  }
 }
}
