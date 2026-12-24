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
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using Microsoft.Web.WebView2.Core;
partial class Browser {
 void Log06(string x){File.AppendAllText("check06.log",x+"\n");}
 void Verify06(bool ok,string name){Log06(name+" "+(ok?"PASS":"FAIL"));if(!ok)throw new Exception(name);}
 sealed class LocalFile : IDisposable {
  TcpListener server=new TcpListener(IPAddress.Loopback,0);
  public string url;public const int size=4194304;public int partial;
  public LocalFile(){
   server.Start();url="http://127.0.0.1:"+((IPEndPoint)server.LocalEndpoint).Port+"/sample.bin";
   Accept();
  }
  async void Accept(){
   try{while(true){var client=await server.AcceptTcpClientAsync();Send(client);}}catch(ObjectDisposedException){}catch(SocketException){}
  }
  async void Send(TcpClient client){
   try{using(client)using(var stream=client.GetStream())using(var reader=new StreamReader(stream,Encoding.ASCII)){
    var line=await reader.ReadLineAsync();if(line==null||!line.StartsWith("GET /sample.bin "))return;
    int offset=0;
    while(!String.IsNullOrEmpty(line=await reader.ReadLineAsync())){
     if(line.StartsWith("Range: bytes=",StringComparison.OrdinalIgnoreCase))int.TryParse(line.Substring(13).Split('-')[0],out offset);
    }
    if(offset<0||offset>=size)return;
    if(offset>0)partial++;
    string header=(offset>0?"HTTP/1.1 206 Partial Content\r\nContent-Range: bytes "+offset+"-"+(size-1)+"/"+size+"\r\n":"HTTP/1.1 200 OK\r\n")+"Content-Type: application/octet-stream\r\nContent-Disposition: attachment; filename=\"sample.bin\"\r\nAccept-Ranges: bytes\r\nETag: \"lumakitest\"\r\nConnection: close\r\nContent-Length: "+(size-offset)+"\r\n\r\n";
    var bytes=Encoding.ASCII.GetBytes(header);await stream.WriteAsync(bytes,0,bytes.Length);
    byte[] data=new byte[16384];
    while(offset<size){int count=Math.Min(data.Length,size-offset);for(int n=0;n<count;n++)data[n]=(byte)((offset+n)%251);await stream.WriteAsync(data,0,count);offset+=count;await Task.Delay(19);}
   }}catch(IOException){}catch(ObjectDisposedException){}catch(SocketException){}
  }
  public void Dispose(){server.Stop();}
 }
 async Task Range06(){
  using(var server=new LocalFile()){
   // The same consent and path checks apply to the loopback test download.
   var req=(HttpWebRequest)WebRequest.Create(server.url);req.AddRange(LocalFile.size-32);
   using(var response=(HttpWebResponse)await req.GetResponseAsync())Verify06(response.StatusCode==HttpStatusCode.PartialContent&&response.ContentLength==32,"HTTP 206");
   Fixture14(server.url,true);Core(current).Navigate(server.url);
   for(int i=0;i<200&&(jobs.Count==0||jobs[0].BytesReceived<32768);i++)await Task.Delay(70);
   Verify06(jobs.Count>0&&jobs[0].BytesReceived>0&&jobs[0].BytesReceived<LocalFile.size,"progress");
   var job=jobs[0];ShowPanel(4);job.Pause();
   await Task.Delay(420);long value=job.BytesReceived;await Task.Delay(350);
   Log06("pause state "+job.State+" "+value+" "+job.BytesReceived+" resume "+job.CanResume);
   Verify06(job.CanResume&&value==job.BytesReceived,"pause");Verify06(Pending25()>0,"unfinished warning includes paused");ShowPanel(4);await Task.Delay(330);Verify06(current.Error=="","download handoff");
   var c=Core(current);

  using(var stream=new MemoryStream()){
   await c.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,stream);
   stream.Position=0;var im=new BitmapImage();im.BeginInit();im.StreamSource=stream;im.CacheOption=BitmapCacheOption.OnLoad;im.EndInit();
   var screen=new Image{Source=im,Stretch=Stretch.Fill};views.Children.Add(screen);w.UpdateLayout();
   Snapshot("LUMAKI-06-Download.png");views.Children.Remove(screen);
  }

   job.Resume();for(int i=0;i<250&&job.State!=CoreWebView2DownloadState.Completed;i++)await Task.Delay(90);
   Verify06(job.State==CoreWebView2DownloadState.Completed,"resume");
   var bytes=File.ReadAllBytes(job.ResultFilePath);bool good=bytes.Length==LocalFile.size;
   for(int n=0;n<bytes.Length;n++)if(bytes[n]!=n%251){good=false;break;}
   Verify06(good,"file length and bytes");Verify06(Pending25()==0,"completed not pending");Log06("206 requests incl probe "+server.partial);ShowPanel(-1);
  }
 }
 void Reg06(){
  var testKey=@"Software\LumakiVerification_"+Guid.NewGuid().ToString("N");
  try{
   using(var root=Registry.CurrentUser.CreateSubKey(testKey)){
    Registration.Add(root,AssemblyPath());
    using(var k=root.OpenSubKey(@"Software\Clients\StartMenuInternet\LUMAKI\Capabilities\URLAssociations"))
     Verify06((string)k.GetValue("http")=="LUMAKI.WebURL"&&(string)k.GetValue("https")=="LUMAKI.WebURL","capabilities sandbox");
    Registration.Remove(root,AssemblyPath());Verify06(!Registration.Own(root,AssemblyPath()),"remove sandbox");
   }
  }finally{Registry.CurrentUser.DeleteSubKeyTree(testKey,false);}
 }
 async void Test06(object sender,EventArgs args){
  w.ContentRendered-=Test06;
  try{
   Log06(mode06+(offline14?" LOCAL QA ONLY":""));
   if(mode06=="--stage6"){
    Reg06();
    var kind=CoreWebView2PermissionKind.Geolocation;
    Verify06(!Allowed("https://example.org/","https://example.org/",kind),"deny initial");
    grants.Add("https://example.org "+kind);
    Verify06(Allowed("https://example.org/x","https://example.org/y",kind)&&!Allowed("https://example.org/","https://example.org:444/",kind)&&!Allowed("https://example.org/","https://else.invalid/",kind)&&!Allowed("http://example.org","http://example.org",kind),"origin rules");
    grants.Clear();Verify06(!Allowed("https://example.org","https://example.org",kind),"revoke");
    lists[1].Clear();lists[1].Add(new Entry("NuGet","https://www.nuget.org/"){Group="Разработка"});lists[1].Add(new Entry("WikiFur","https://ru.wikifur.com/"){Group="Фурри & арт"});
    var file=Path.Combine(folder,"folders.html");Export(file);lists[1].Clear();Verify06(Import(file)==2&&Import(file)==0&&lists[1][1].Group=="Фурри & арт","HTML folders");
    await Visit(First14);var first=current;MoveGroup(first,"Работа");RenameGroup("Работа","Проекты");
    NewTab();await Visit(Second14);MoveGroup(current,"Справка");MoveGroup(current,"Проекты");
    Verify06(current.Group==first.Group,"move group");MoveGroup(current,"Справка");Fold("Справка");Verify06(current.Capsule.Visibility==Visibility.Collapsed,"fold");
    Select(first);restore=true;Apply();Click("Home");ShowPanel(1);await Shot("LUMAKI-06-Groups");ShowPanel(-1);
   }else{
    Verify06(restore&&tabs.Count==2&&tabs[0].Group=="Проекты"&&tabs[1].Group=="Справка"&&folded.Contains("Справка"),"groups after automatic restore");
    for(int n=0;n<600&&tabs.Any(t=>Core(t)==null||t.Busy||!Web(Core(t).Source));n++)await Task.Delay(100);
    foreach(var t in tabs){
     var c=Core(t);Verify06(c!=null&&c.Source==lists[3][tabs.IndexOf(t)].Url&&t.Error==""&&await c.ExecuteScriptAsync("document.body.innerText.toLowerCase().includes('"+Keyword14.ToLowerInvariant()+"')")=="true","restored "+t.Group);
    }
    Verify06(current==tabs[0]&&lists[1].Count==2&&lists[1][1].Group=="Фурри & арт","active tab, folder persistence");
    ShowPanel(7);Verify06(Items.Children.Count>=7,"HTTPS permissions controls");ShowPanel(-1);await Range06();
   }
   Log06("END OK");
  }catch(Exception ex){Log06(ex.ToString());}
  finally{w.Close();}
 }
}