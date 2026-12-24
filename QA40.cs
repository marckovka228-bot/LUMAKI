// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
#if QA40
using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Web.WebView2.Core;
partial class Browser{
 void Check40(bool ok,string name){File.AppendAllText("security40.log",(ok?"PASS ":"FAIL ")+name+"\n");if(!ok)throw new Exception(name);}
 async void RunSecurity40(object sender,EventArgs args){
  w.ContentRendered-=RunSecurity40;
  try{
   Check40(test&&stage7&&root07.StartsWith(AppDomain.CurrentDomain.BaseDirectory,StringComparison.OrdinalIgnoreCase),"isolated fixture root");
   Check40(StandardUser40(),"standard process token");
   Check40(!Cloud38.OnlineConfiguredOpen&&!Cloud38.StoreEnabled386&&!Cloud38.Configured384,"public source has no production cloud configuration");
   var fake=new Browser();Check40(fake.folder==BetaIdentity41.Profile&&BetaIdentity41.Under(fake.folder,BetaIdentity41.Data(BetaIdentity41.Local))&&!BetaIdentity41.Under(fake.folder,Path.Combine(BetaIdentity41.Local,"Lumaki"))&&!BetaIdentity41.Under(fake.folder,Path.Combine(BetaIdentity41.Local,"LumakiSecurityBeta")),"normal browser constructor uses isolated Beta data root");
   BetaIdentity41.RequireDistinct(BetaIdentity41.Local,BetaIdentity41.Programs);Check40(!BetaIdentity41.Under(BetaIdentity41.Install(BetaIdentity41.Local),Path.Combine(BetaIdentity41.Local,"Programs","LUMAKI"))&&BetaIdentity41.Link(BetaIdentity41.Programs)!=Path.Combine(BetaIdentity41.Programs,"LUMAKI.lnk"),"distinct install and shortcut");
   Check40(!Registration.Own(null,null),"default browser registration disabled");bool rejected=false;try{Registration.Add(null,null);}catch(InvalidOperationException){rejected=true;}Check40(rejected,"registration add fails closed before touching registry");
   Check40(ReleaseArgs40(new string[0])&&ReleaseArgs40(new[]{"--private"})&&!ReleaseArgs40(new[]{"--qa40"})&&!ReleaseArgs40(new[]{"--stage7"})&&!ReleaseArgs40(new[]{"--url","file:///c:/private.txt"}),"release CLI rejects diagnostic and local file");
   Check40(HttpOrigin40("http://127.0.0.1:8080/a")!=HttpOrigin40("http://127.0.0.1:8081/a")&&HttpOrigin40("http://127.0.0.1:8080/a")==HttpOrigin40("http://127.0.0.1:8080/b"),"exception exact origin including port");
   Check40(!FrameTransport40(current,"file:///c:/private.txt")&&!FrameTransport40(current,"javascript:alert(1)")&&!FrameTransport40(current,"blob:http://127.0.0.1:8080/id"),"frame policy classifier rejects unsafe URLs");
   var fixture=Path.Combine(root07,"Fixture");Directory.CreateDirectory(fixture);
   File.WriteAllText(Path.Combine(fixture,"security40.html"),"<html><head><title>Security 40 fixture</title></head><body>inert local fixture</body></html>");
   string url="https://article.test/security40.html";
   var c=await Visit(url);var t=current;
   for(int i=0;i<100&&t.Committed40!=url;i++)await Task.Delay(50);
   Check40(BetaIdentity41.Under(c.Environment.UserDataFolder,root07)&&!BetaIdentity41.Under(c.Environment.UserDataFolder,Path.Combine(BetaIdentity41.Local,"Lumaki")),"actual runtime user data is inside synthetic folder");Check40(c.Settings.IsReputationCheckingRequired&&!c.Settings.AreHostObjectsAllowed&&!c.Settings.IsWebMessageEnabled,"live WebView2 host bridge off, reputation on");
   Check40(CommittedTls40(t,c.Source,false)&&!CommittedTls40(t,c.Source,true),"actual mapped HTTPS navigation commits; edited address is unknown");
   Check40(!t.View.CreationProperties.AreBrowserExtensionsEnabled.Value,"extensions disabled in actual creation properties");
   var raw=new Tab{Home=false,Url=url,Committed40=url,Busy=true};
   Check40(!CommittedTls40(raw,url,false),"pending context cannot show committed HTTPS");
   using(var server=new Sample14Server()){
    string blocked=server.origin+"/sample/never";
    int before=deniedHttp40;
    Open(blocked);await Task.Delay(300);
    Check40(t.BlockedHttp40==blocked&&deniedHttp40>before&&server.count==0,"HTTP address-bar rejects navigation and server receives zero requests");
    ShowPanel(-1);
    before=deniedHttp40;c.Navigate(blocked);
    for(int i=0;i<100&&deniedHttp40==before;i++)await Task.Delay(50);
    await Task.Delay(500);
    Check40(deniedHttp40>before&&server.count==0&&t.BlockedHttp40==blocked&&!CommittedTls40(t,c.Source,false),"HTTP direct WebView2 request denied before network and stale TLS removed");
    t.ApprovedHttp40=HttpOrigin40(blocked);
    Check40(Transport40(t,blocked)&&!Transport40(new Tab(),blocked)&&!Transport40(t,"http://127.0.0.2/"),"approved origin exact tab only");
    c=await Visit(url+"?reset");
    Check40(t.ApprovedHttp40==""&&CommittedTls40(t,c.Source,false),"successful HTTPS navigation clears HTTP exception");
   }
   string key=Origin(c.Source)+" Camera";
   grants.Add(key);media40[t]=new HashSet<string>{key};
   Check40(RevokeGrant40(key)&&!grants.Contains(key)&&t.View==null&&t.Failed12&&!media40.ContainsKey(t),"recorded synthetic camera grant revocation disposes actual context");
   File.AppendAllText("security40.log","NOT VERIFIED physical camera/microphone and screen capture; no devices accessed\n");
   string sample=Path.Combine(root07,"harmless-motw.txt");File.WriteAllText(sample,"inert local test");
   Check40(!ZoneStill40(sample)&&InternetZone40(sample)&&ZoneStill40(sample),"NTFS MOTW written and read back for harmless file");
   File.AppendAllText("security40.log","DONE\n");
  }catch(Exception e){File.AppendAllText("security40.log","ERROR "+e.ToString()+"\n");Environment.ExitCode=1;}
  finally{w.Close();}
 }
}
#endif