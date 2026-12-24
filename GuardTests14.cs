// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Linq;
using Microsoft.Web.WebView2.Core;
partial class Browser {
 sealed class Sample14Server:IDisposable{
  TcpListener socket=new TcpListener(IPAddress.Loopback,0);
  public readonly string origin;
  public int count;
  public string filename="test.exe",mime="application/octet-stream";
  public byte[] sample=Encoding.ASCII.GetBytes("LUMAKI inert plain text fixture. No program code.\r\n");
  public Sample14Server(){socket.Start();origin="http://127.0.0.1:"+((IPEndPoint)socket.LocalEndpoint).Port;Serve();}
  public void Dispose(){socket.Stop();}
  async void Serve(){
   try{while(true){var client=await socket.AcceptTcpClientAsync();Send(client);}}catch(ObjectDisposedException){}catch(SocketException){}
  }
  async void Send(TcpClient client){
   try{using(client)using(var data=client.GetStream())using(var reader=new StreamReader(data,Encoding.ASCII)){
    var line=await reader.ReadLineAsync();if(line==null||!line.StartsWith("GET /sample/"))return;
    while(!string.IsNullOrEmpty(await reader.ReadLineAsync())){}
    count++;
    string disposition=filename.Any(ch=>ch>127)?"filename*=UTF-8''"+Uri.EscapeDataString(filename):"filename=\""+filename+"\"";
    var header=Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nConnection: close\r\nContent-Disposition: attachment; "+disposition+"\r\nContent-Type: "+mime+"\r\nX-Content-Type-Options: nosniff\r\nContent-Length: "+sample.Length+"\r\n\r\n");
    var bytes=sample;
    await data.WriteAsync(header,0,header.Length);await data.WriteAsync(bytes,0,bytes.Length);
   }}catch(IOException){}catch(SocketException){}catch(ObjectDisposedException){}
  }
 }
 async Task TrySample14(Sample14Server source,bool save,bool risky){
  var c=Core(current);string url=source.origin+"/sample/"+(source.count+1);
  int before=jobs.Count,deniedCount=refused14,asked=prompts14;
  Fixture14(url,save);if(before==0&&asked==0)Open(url);else c.Navigate(url);
  for(int i=0;i<250&&jobs.Count==before&&refused14==deniedCount;i++)await Task.Delay(80);
  await Task.Delay(400);
  Log7("TEST request "+source.count+" prompts="+prompts14+" rejects="+refused14+" jobs="+jobs.Count);
  if(!save){
   OK7(current.Url!=url||current.SkipSave12,"14 refused download not replayed");
   OK7(jobs.Count==before&&refused14>deniedCount,"14 canceled or denied");
   if(risky)OK7(prompts14>asked&&warning14&&cancelDefault14,"14 warning and default cancel");
   return;
  }
  OK7(jobs.Count==before+1&&prompts14>asked&&cancelDefault14&&(!risky||warning14),"14 explicit save only");
  var job=jobs[0];
  for(int i=0;i<1050&&Active(job);i++)await Task.Delay(80);
  await Task.Delay(250);
  Log7("TRANSFER "+job.State+" "+job.InterruptReason+" "+labels14[job]);
  if(Active(job)){Log7("INCOMPLETE still pending engine review, no override");job.Cancel();return;}
  if(job.State==CoreWebView2DownloadState.Interrupted&&Forbidden14(job.InterruptReason)){
   OK7(!CanContinue14(job),"14 protected interruption");return;
  }
  var path=job.ResultFilePath;
  OK7(job.State==CoreWebView2DownloadState.Completed&&File.Exists(path)&&Path.GetDirectoryName(path)==Path.Combine(folder,"Receipts14")&&File.ReadAllBytes(path).SequenceEqual(source.sample),"14 exact inert bytes in sandbox");
  Log7("SAVED "+Path.GetFileName(path));
  ShowPanel(4);OK7(cards12.ContainsKey(job),"14 download card");await Shot("LUMAKI-14-Downloads");ShowPanel(-1);
 }
 async Task GuardTests14(string site){
  OK7(new[]{"a.exe","photo.pdf.ExE","file.bat","a.vhdx","a.scr","a.url","a.js","a.zip","a.xlsm","a.msi","a.ps1","a.cmd","a.vbs","a.lnk","a.docm","a.iso","a.jse","a.jar","a.msix","a.pdf","a.png.exe","a.exe.png"}.All(n=>Risk14(n,"https://example.org/"+n,"image/png","")),"14 risky extensions");
  OK7(new[]{"CON.txt","NUL","COM1.exe","a\u202Egnp.exe","a\u200B.exe","..\\file.bin","a:alt","a.exe.","a.exe ","a\u200F.txt","a\u0000.txt","a\u2066.txt"}.All(n=>!ValidName14(n))&&ValidName14("Люмо.png")&&!Header14("attachment; filename*=UTF-8''a%E2%80%AE.exe"),"14 deceptive and device names");
  OK7(!Risk14("art.png","https://example.org/art.png","image/png","")&&Risk14("art.png","https://example.org/art.exe","image/png","")&&Risk14("art.png","https://example.org/art.png","application/octet-stream","")&&Source14("file:///test")==""&&Source14("https://user:pw@host.invalid/")==""&&Source14("https://example.org/%E2%80%AE")==""&&!CheckFolder14(@"\\example.invalid\share"),"14 origin MIME path mismatch");
  OK7(new[]{CoreWebView2DownloadInterruptReason.FileMalicious,CoreWebView2DownloadInterruptReason.FileSecurityCheckFailed,CoreWebView2DownloadInterruptReason.FileBlockedByPolicy,CoreWebView2DownloadInterruptReason.FileHashMismatch,CoreWebView2DownloadInterruptReason.ServerCertificateProblem}.All(Forbidden14),"14 interruption deny list");
  var c=await Visit(site);OK7(c.Settings.IsReputationCheckingRequired&&!c.Settings.AreHostObjectsAllowed&&!c.Settings.IsWebMessageEnabled,"14 standard reputation and host");
  var other=NewWindow(true);var privateCore=await other.Visit(site);
  OK7(privateCore.Profile.IsInPrivateModeEnabled&&privateCore.Settings.IsReputationCheckingRequired&&!privateCore.Settings.AreHostObjectsAllowed&&!privateCore.Settings.IsWebMessageEnabled&&!other.Allowed(site,site,CoreWebView2PermissionKind.ClipboardRead),"14 private reputation and denial");
  other.w.Close();w.Activate();
  var alternate=SwitchProfile("Security14",true);var second=await alternate.Visit(site);
  OK7(second.Settings.IsReputationCheckingRequired&&!second.Settings.AreHostObjectsAllowed&&!second.Settings.IsWebMessageEnabled,"14 alternate profile reputation");
  alternate.w.Close();w.Activate();
  ShowPanel(12);var btn=Items.Children.OfType<Button>().First();
  btn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));for(int i=0;i<90&&!btn.IsEnabled;i++)await Task.Delay(100);
  Log7("DEFENDER "+Items.Children.OfType<TextBlock>().Skip(5).First().Text);
  await Shot("LUMAKI-14-Security");ShowPanel(-1);
  var root=Path.Combine(folder,"Receipts14");Directory.CreateDirectory(root);
  using(var service=new Sample14Server()){
   int files=Directory.GetFiles(root).Length;
   await TrySample14(service,false,true);OK7(Directory.GetFiles(root).Length==files,"14 cancel wrote no destination");
   service.filename="test.pdf.ExE";await TrySample14(service,false,true);
   service.filename="art\u202Egnp.exe";await TrySample14(service,false,false);
   service.filename="Люмо.png";service.mime="image/png";
   service.sample=Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jRZkAAAAASUVORK5CYII=");
   await TrySample14(service,true,false);
   var first=jobs[0].ResultFilePath;
   await TrySample14(service,true,false);
   OK7(jobs[0].ResultFilePath!=first&&File.Exists(first)&&File.ReadAllBytes(first).SequenceEqual(service.sample),"14 conflict leaves first intact");
   service.filename="sample.zip";service.mime="application/zip";
   using(var buffer=new MemoryStream()){
    using(var zip=new System.IO.Compression.ZipArchive(buffer,System.IO.Compression.ZipArchiveMode.Create,true))
     using(var writer=new StreamWriter(zip.CreateEntry("Readme.txt").Open()))writer.Write("inert sample");
    service.sample=buffer.ToArray();
   }
   await TrySample14(service,true,true);
   service.filename="test.exe";service.mime="application/octet-stream";
   service.sample=Encoding.ASCII.GetBytes("LUMAKI inert plain text fixture. No program code.\r\n");
   await TrySample14(service,true,true);
   int count=jobs.Count,old=refused14,asked=prompts14;
   NewTab();c.Navigate(service.origin+"/sample/background");
   for(int i=0;i<120&&refused14==old;i++)await Task.Delay(80);
   OK7(refused14>old&&prompts14==asked&&jobs.Count==count,"14 background denied");Close(current);
   await Visit(site+"?return");OK7(Core(current)==c&&current.Error=="","14 navigation after cancel");
  }
 }
}
