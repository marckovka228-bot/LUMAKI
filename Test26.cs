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

 bool peer26;
 sealed class Http26:IDisposable{
  TcpListener server=new TcpListener(IPAddress.Loopback,0);
  public string address;public int count;
  public Http26(){server.Start();address="http://127.0.0.1:"+((IPEndPoint)server.LocalEndpoint).Port;Accept();}
  async void Accept(){try{while(true)Reply(await server.AcceptTcpClientAsync());}catch(SocketException){}catch(ObjectDisposedException){}}
  async void Reply(TcpClient socket){
   try{using(socket)using(var stream=socket.GetStream())using(var read=new StreamReader(stream,Encoding.ASCII)){
    string line=await read.ReadLineAsync();if(line==null)return;
    while(!String.IsNullOrEmpty(await read.ReadLineAsync())){}
    bool cache=line.StartsWith("GET /asset26 ");
    string body=cache?"response"+(++count):"<title>Cache fixture</title><p>Browser cache</p>";
    string headers="HTTP/1.1 200 OK\r\nCache-Control: "+(cache?"public, max-age=3600":"no-store")+"\r\nContent-Type: "+(cache?"text/plain":"text/html")+"\r\nContent-Length: "+body.Length+"\r\nConnection: close\r\n\r\n";
    var data=Encoding.ASCII.GetBytes(headers+body);await stream.WriteAsync(data,0,data.Length);
   }}catch(IOException){}catch(ObjectDisposedException){}
  }
  public void Dispose(){server.Stop();}
 }
 async Task<string> Fetch26(CoreWebView2 core){
  await core.ExecuteScriptAsync("window.reply26='';fetch('/asset26').then(r=>r.text()).then(t=>window.reply26=t).catch(()=>window.reply26='error');void 0");
  for(int i=0;i<100;i++){await Task.Delay(45);string value=await core.ExecuteScriptAsync("window.reply26");if(value!="\"\"")return value;}
  throw new Exception("cache fixture timeout");
 }
 async Task WaitSignal26(string file){
  for(int i=0;i<380;i++){
   if(File.Exists(file))return;
   if(File.Exists("failed26.test"))throw new Exception("peer: "+File.ReadAllText("failed26.test"));
   await Task.Delay(90);
  }throw new TimeoutException(file);
 }
 async Task Peer26(){
  var core=await Visit("https://article.test/story.html?peer");
  if(!Web(core.Source))throw new InvalidDataException();
  File.WriteAllText("ready26.test","ready");await WaitSignal26("go26.test");
  await Visit("https://article.test/story.html?second");
  File.WriteAllText("nav26.test","ready");await WaitSignal26("stop26.test");
 }
 async Task Verify26(string site){
  if(restart7){
   OK7(!lists[2].Any(e=>e.Url.EndsWith("?peer")||e.Url.EndsWith("?second")),"26 journal not resurrected");
   var set=ReadSets15().Single();DateTime stamp;
   OK7(set.Name=="Север"&&Date26(set.Saved26,out stamp)&&set.Pages.Count==2,"26 metadata after restart");
   Reopen15(set);await Wait24(current,set.Pages.Last().Url);
   OK7(tabs.Any(t=>t.Deferred&&t.Url==set.Pages[0].Url)&&Core(current).DocumentTitle=="Лесное радио","26 open named set preserves deferred order");
   StoreSet15(set,true);OK7(!ReadSets15().Any()&&!File.Exists(Archive15+".safe22"),"26 deletion and backup removed");
   return;
  }
  using(var server=new Http26()){
   var core=await Visit(server.address+"/index");string a=await Fetch26(core),b=await Fetch26(core);
   Log7("26 HTTP before "+a+" "+b+" requests "+server.count);
   OK7(a=="\"response1\""&&b==a&&server.count==1,"26 HTTP hit");
   OK7(!await Erase25(2,0,false)&&await Fetch26(core)==a&&server.count==1,"26 cancelled cache clear");
   OK7(await Erase25(2,0,true),"26 DiskCache accepted");
   string c=await Fetch26(core),d=await Fetch26(core);
   Log7("26 HTTP after "+c+" "+d+" requests "+server.count);
   OK7(c=="\"response2\""&&d==c&&server.count==2,"26 refetch then hit");
  }
  var main=await Visit(site);
  await main.ExecuteScriptAsync("document.cookie='fixture26=1; Secure; Path=/; SameSite=Strict'");
  var other=SwitchProfile("Другой26",true);await other.Visit(site);
  var inc=NewWindow(true);await inc.Visit(site);inc.ShowPanel(30);
  OK7(!inc.ReadSets15().Any()&&inc.Items.Children.OfType<Button>().Count()==0&&!await inc.Erase25(7,0,true),"26 private denied");
  PolicySet25(7,true);
  var path=Process.GetCurrentProcess().MainModule.FileName;
  using(var child=Process.Start(new ProcessStartInfo(path,"--peer26"){WorkingDirectory=AppDomain.CurrentDomain.BaseDirectory,UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden})){
   try{
    await WaitSignal26("ready26.test");bool busy=false;
    try{await Erase25(7,0,true);}catch(IOException e){busy=e.Message==Busy26;}
    OK7(busy&&!child.HasExited&&await main.ExecuteScriptAsync("document.cookie.includes('fixture26=1')")=="true","26 other process safe refusal before clearing");
    OK7(await other.Erase25(1,0,true)&&other.lists[2].Count==0,"26 other profile independent");
    File.WriteAllText("go26.test","go");await Visit(site+"?owner");await WaitSignal26("nav26.test");
    OK7(File.ReadAllText(FileName(2)).Contains("?peer"),"26 peer visit retained during navigation");
   }finally{File.WriteAllText("stop26.test","stop");}
   for(int i=0;i<250&&!child.HasExited;i++)await Task.Delay(80);
   OK7(child.HasExited&&!File.Exists("failed26.test"),"26 second instance closed itself");
  }
  var visits=File.ReadAllText(FileName(2));
  OK7(visits.Contains("?second")&&visits.Contains("?owner"),"26 both process navigations on disk");
  OK7(await main.ExecuteScriptAsync("document.cookie.includes('fixture26=1')")=="true"&&ReadPolicy25()==7,"26 peer exit defers automatic cleanup");
  PolicySet25(0,true);other.w.Close();inc.w.Close();
  OK7(await Erase25(7,0,true)&&!lists[2].Any()&&File.ReadAllText(FileName(2))==""&&await main.ExecuteScriptAsync("!document.cookie.includes('fixture26=1')")=="true","26 retry clears after peer exit");
  await Visit(site);var first=current;NewTab();await Visit(site+"?read");
  var set1=Collect15("Сосны",new List<Tab>{first,current},false);
  OK7(!SafePage26(site+"?access_token=demo")&&!SafePage26(site+"#demo")&&!SafePage26("https://article.test/oauth/example")&&!SafePage26("file:///demo"),"26 sensitive address declined");
  Rename26(set1,"Север",false);OK7(ReadSets15().Single().Name=="Сосны","26 rename cancelled");
  Rename26(set1,"Север",true);var saved=ReadSets15().Single();
  OK7(saved.Name=="Север"&&saved.Pages[1].Url==site+"?read"&&saved.Pages[1].Name=="article.test","26 renamed and host only");
  OK7(await Erase25(1,0,true)&&ReadSets15().Count==1&&!lists[2].Any(),"26 cleanup preserves deliberate set");
  var bad=SwitchProfile("Повреждение26",true);
  bad.WriteState22(bad.Archive15,"Старый\t\tp\t"+site+"\tFixture\r\n");
  OK7(bad.ReadSets15().Single().Saved26=="","26 legacy undated");
  File.WriteAllText(bad.Archive15,"broken");bool rejected=false;
  try{bad.ReadSets15();}catch(InvalidDataException){rejected=true;}
  bad.Load22(bad.Archive15);bad.Restore22(bad.Archive15);
  OK7(rejected&&bad.ReadSets15().Count==1&&File.Exists(bad.Archive15+".damaged22"),"26 corrupt held and recovered");
  bad.w.Close();
  w.Width=980;w.Height=640;ShowPanel(30);await Shot17("Sets");var box=Items.Children.OfType<Border>().Select(o=>o.Child).OfType<TextBox>().First();box.Text="Юг";OK7(Items.Children.OfType<StackPanel>().Last().Children.OfType<DockPanel>().Count()==0,"26 search excludes nonmatches");box.Text="СЕВ";OK7(Items.Children.OfType<StackPanel>().Last().Children.OfType<DockPanel>().Count()==1,"26 search matches");Edit26(saved);await Shot17("Rename");ShowPanel(28);await Shot17("Privacy");ShowPanel(-1);
 }
}