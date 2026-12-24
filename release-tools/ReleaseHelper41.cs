// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Net.Http;
using System.Text;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Runtime.InteropServices;
using System.Linq;
using System.Threading;
using System.Diagnostics;
using System.Globalization;
internal static class ReleaseHelper41 {
 static readonly bool ProductionReady=false;
 static readonly string RootPublicXml="", PublisherCertificateSha256="", ReleaseOrigin="";
 static readonly string[] Names={"LUMAKI.exe","Microsoft.Web.WebView2.Core.dll","Microsoft.Web.WebView2.Wpf.dll","WebView2Loader.dll","LICENSE.txt","NOTICE.txt","README.txt","rules09.txt","uAssets-ads.txt","uAssets-privacy.txt","uAssets-notice.txt","EasyList.txt","FILTERS.txt"};
 static long Now(){return (long)(DateTime.UtcNow-new DateTime(1970,1,1)).TotalSeconds;}
 static void Need(bool b,string why){if(!b)throw new InvalidDataException(why);}
 // Authenticode validation is separate from signed manifest: valid OS trust + immutable leaf pin.
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] struct Info{public int size;public string name;public IntPtr handle,subject;}
 [StructLayout(LayoutKind.Sequential)] struct Trust{public int size;public IntPtr callback,sip;public int ui,revocation,choice;public IntPtr info;public int state;public IntPtr stateData,url;public int flags,context;public IntPtr policy;}
 [DllImport("wintrust.dll",ExactSpelling=true)] static extern int WinVerifyTrust(IntPtr window,ref Guid action,ref Trust t);
 internal static bool Authenticode(string path,string pin) {
  if(!ReleaseManifest40.ValidHash(pin))return false;
  try {
   ReleasePath40.Check(path);
   using(var hold=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
    var a=new Guid("00AAC56B-CD44-11d0-8CC2-00C04FC295EE");
    var f=new Info{size=Marshal.SizeOf(typeof(Info)),name=path};
    var t=new Trust{size=Marshal.SizeOf(typeof(Trust)),ui=2,revocation=1,choice=1,flags=0x80,info=Marshal.AllocHGlobal(f.size)};
    Marshal.StructureToPtr(f,t.info,false);
    try{if(WinVerifyTrust(new IntPtr(-1),ref a,ref t)!=0)return false;using(var c=X509Certificate.CreateFromSignedFile(path))return ReleaseManifest40.Hash(c.GetRawCertData())==pin;}
    finally{Marshal.DestroyStructure(t.info,typeof(Info));Marshal.FreeHGlobal(t.info);}
   }
  }catch{return false;}
 }
 static readonly System.Collections.Generic.Dictionary<string,Assembly> inspected=new System.Collections.Generic.Dictionary<string,Assembly>(); static Assembly Inspect(byte[] b){string h=ReleaseManifest40.Hash(b); Assembly a; if(!inspected.TryGetValue(h,out a)){a=Assembly.ReflectionOnlyLoad(b);inspected.Add(h,a);}return a;} static byte[] Resource(Assembly a,string name) {
  using(var s=a.GetManifestResourceStream(name)){
   Need(s!=null&&s.Length>=1&&s.Length<=64*1024*1024,"Unexpected installer resource");
   using(var m=new MemoryStream()){s.CopyTo(m);Need(m.Length==s.Length,"Resource truncated");return m.ToArray();}
  }
 }
 // Never execute the downloaded installer. Inspect verified managed PE resources in
 // reflection-only context, with strict fixed resource names. No ZIP paths or script hooks.
 static void Materialize(string folder,byte[] installer,Version version) {
  var a=Inspect(installer);
  Need(a.GetName().Version==version,"Installer assembly version does not match signed version");
  var actual=a.GetManifestResourceNames();Need(actual.Length==Names.Length&&Names.All(n=>actual.Contains(n,StringComparer.Ordinal)),"Installer resource set differs");
  string stage=ReleasePath40.MakeDir(Path.Combine(folder,"payload-"+Guid.NewGuid().ToString("N")));
  foreach(string n in Names)ReleasePath40.WriteNew(Path.Combine(stage,n),Resource(a,n));
  Need(AssemblyName.GetAssemblyName(Path.Combine(stage,"LUMAKI.exe")).Version==version,"Browser assembly version does not match signed version");
  CheckTree(stage,installer,version);
  string target=Path.Combine(folder,"app");ReleasePath40.Check(target,true);Directory.Move(stage,target);ReleasePath40.Check(target);
 }
 static void CheckTree(string dir,byte[] installer,Version version) {
  ReleasePath40.Check(dir);var a=Inspect(installer);
  Need(a.GetName().Version==version,"Installer version mismatch");
  var entries=Directory.GetFileSystemEntries(dir);
  Need(entries.Length==Names.Length&&Names.All(n=>entries.Any(x=>String.Equals(Path.GetFileName(x),n,StringComparison.Ordinal))),"Installed file set mismatch");
  foreach(string n in Names){var expected=Resource(a,n);var got=ReleasePath40.Read(Path.Combine(dir,n),64*1024*1024);Need(expected.Length==got.Length&&ReleaseManifest40.Hash(expected)==ReleaseManifest40.Hash(got),"Installed payload modified: "+n);}
 }
 static void Apply(string root,Version floor,byte[] manifest,byte[] signature,byte[] payload,string publicXml,bool prod){
  var store=new ReleaseStore40(root,floor);
  var m=ReleaseManifest40.Verify(manifest,signature,publicXml,store.Floor(),Now());m.VerifyBytes(payload);
  string version=store.Stage(manifest,signature,payload,publicXml,Now());
  string directory=Path.Combine(root,"v"+version),file=Path.Combine(directory,"release.bin");
  if(prod)Need(Authenticode(file,PublisherCertificateSha256),"Installer lacks required valid Authenticode publisher");
  Materialize(directory,ReleasePath40.Read(file,64*1024*1024),m.Version);
  if(prod)Need(Authenticode(file,PublisherCertificateSha256),"Installer signer changed");
  CheckTree(Path.Combine(directory,"app"),ReleasePath40.Read(file,64*1024*1024),m.Version);
  store.Commit(version,publicXml,Now());
 }
 static void CheckActive(string root,Version floor,string publicXml) {
  var store=new ReleaseStore40(root,floor);var active=store.Current();Need(active!="-","No installed release");
  string folder=Path.Combine(root,"v"+active);
  var manifest=ReleasePath40.Read(Path.Combine(folder,"manifest.txt"),2048);
  var signature=ReleasePath40.Read(Path.Combine(folder,"manifest.sig"),1024);
  // Expiry gates new activation, not boot of an already accepted release.
  var fields=Encoding.ASCII.GetString(manifest).Split('|');Need(fields.Length==9,"Stored manifest shape");
  long issued=long.Parse(fields[5],CultureInfo.InvariantCulture);
  var m=ReleaseManifest40.Verify(manifest,signature,publicXml,new Version(0,0,0,0),issued);
  Need(m.Version.ToString()==active,"Active path version differs");
  var bytes=ReleasePath40.Read(Path.Combine(folder,"release.bin"),64*1024*1024);m.VerifyBytes(bytes);CheckTree(Path.Combine(folder,"app"),bytes,m.Version);
 }
 static int Main(string[] args) {
  try {
#if FIXTURE
   if(args.Length==1&&args[0]=="--fixture-run")return Fixture();
#endif
   // Exact constants and full release authorization must be provisioned by owner;
   // there is deliberately no command-line or environment override for trust.
   if(!ProductionReady||RootPublicXml.Length==0||!ReleaseManifest40.ValidHash(PublisherCertificateSha256)||ReleaseOrigin.Length==0){Console.Error.WriteLine("Production updates disabled: signed trust configuration not provisioned.");return 3;}
   // Bootstrap/launcher deployment, root rotation and recovery require reviewed installation.
   // Do not turn on the gate until separately signed launcher owns the complete state.
   return 4;
  }catch(Exception e){Console.Error.WriteLine(e.GetType().Name+": "+e.Message);return 1;}
 }
#if FIXTURE
 static int count;
 static void Pass(string name){count++;Console.WriteLine("PASS "+name);}
 static void Reject(Action f,string name){try{f();}catch(Exception){Pass(name);return;}throw new Exception("Unexpected accept: "+name);}
 static byte[] Fetch(byte[] data,bool truncate=false) {
  // Real loopback HTTP request, one listener and fixed path; never a production HTTP exception.
  var l=new TcpListener(IPAddress.Loopback,0);l.Start();int port=((IPEndPoint)l.LocalEndpoint).Port;
  Exception serverError=null;
  var thread=new Thread(()=>{try{using(var c=l.AcceptTcpClient())using(var stream=c.GetStream()){
   var sr=new StreamReader(stream,Encoding.ASCII,false,1024,true);Need(sr.ReadLine()=="GET /asset HTTP/1.1","fixture request");
   string line;do{line=sr.ReadLine();}while(!String.IsNullOrEmpty(line));
   byte[] header=Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nContent-Length: "+data.Length+"\r\nConnection: close\r\n\r\n");
   stream.Write(header,0,header.Length);stream.Write(data,0,truncate?data.Length/2:data.Length);
  }}catch(Exception ex){serverError=ex;}});thread.IsBackground=true;thread.Start();
  try{using(var h=new HttpClientHandler{UseProxy=false,UseCookies=false,AllowAutoRedirect=false})using(var client=new HttpClient(h)){
   client.Timeout=TimeSpan.FromSeconds(20);using(var r=client.GetAsync("http://127.0.0.1:"+port+"/asset",HttpCompletionOption.ResponseHeadersRead).Result){
    Need(r.StatusCode==HttpStatusCode.OK,"fixture HTTP status");
    using(var s=r.Content.ReadAsStreamAsync().Result)using(var m=new MemoryStream()){
     byte[] b=new byte[16384];int n;while((n=s.Read(b,0,b.Length))>0){Need(m.Length+n<=67108864,"fixture response limit");m.Write(b,0,n);}Need(m.Length==r.Content.Headers.ContentLength,"HTTP body truncated");return m.ToArray();}
   }
  }}finally{l.Stop();thread.Join(3000);if(serverError!=null)throw serverError;}
 }
 static byte[] Manifest(string v,byte[] b){long now=Now();return Encoding.ASCII.GetBytes("LUMAKI1|stable|win-x64|LUMAKI-Setup-x64.exe|"+v+"|"+(now-60)+"|"+(now+3600)+"|"+b.Length+"|"+ReleaseManifest40.Hash(b));}
 static int Fixture(){
  string baseDir=ReleasePath40.Check(AppDomain.CurrentDomain.BaseDirectory),root=Path.Combine(baseDir,"fixture-run-"+Guid.NewGuid().ToString("N"));var bootstrap=new Version(0,39,9,0);
  var store=new ReleaseStore40(root,bootstrap);store.InitializeNew();
  byte[] first=Fetch(ReleasePath40.Read(Path.Combine(baseDir,"fixture-0400.exe"),67108864)),second=Fetch(ReleasePath40.Read(Path.Combine(baseDir,"fixture-0401.exe"),67108864));
  using(var rsa=new RSACng(3072)){
   string pub=rsa.ToXmlString(false);var m1=Fetch(Manifest("0.40.0.0",first));var s1=Fetch(rsa.SignData(m1,HashAlgorithmName.SHA256,RSASignaturePadding.Pss));
   var m2=Fetch(Manifest("0.40.1.0",second));var s2=Fetch(rsa.SignData(m2,HashAlgorithmName.SHA256,RSASignaturePadding.Pss));
   // Unsigned real installers must fail Authenticode. No test trust roots installed.
   string pin=new string('A',64);Need(!Authenticode(Path.Combine(baseDir,"fixture-0400.exe"),pin)&&!Authenticode(Path.Combine(baseDir,"fixture-0401.exe"),pin),"Unsigned installer accepted");Pass("Authenticode refuses unsigned real installers");
   var altered=(byte[])s1.Clone();altered[0]^=1;Reject(()=>Apply(root,bootstrap,m1,altered,first,pub,false),"altered signature");
   var bad=(byte[])first.Clone();bad[bad.Length-1]^=1;Reject(()=>Apply(root,bootstrap,m1,s1,bad,pub,false),"altered real installer");
   Reject(()=>Fetch(first,true),"truncated loopback HTTP response");
   Apply(root,bootstrap,m1,s1,first,pub,false);CheckActive(root,bootstrap,pub);Pass("real 0.40.0 setup extracted and authenticated resource hashes checked, no installer execution");
   Apply(root,bootstrap,m2,s2,second,pub,false);CheckActive(root,bootstrap,pub);Need(store.Current()=="0.40.1.0","active pointer");Pass("real 0.40.1 setup staged, extracted and committed atomically");
   Reject(()=>Apply(root,bootstrap,m1,s1,first,pub,false),"replayed older release");
   var corrupted=Path.Combine(root,"v0.40.1.0","app","README.txt");File.AppendAllText(corrupted,"CORRUPTED");
   Reject(()=>CheckActive(root,bootstrap,pub),"installed file corruption");
   // Actual store rollback does not invoke untrusted binary. Prior verified files are separately checked before and after pointer switch.
   CheckTree(Path.Combine(root,"v0.40.0.0","app"),first,new Version(0,40,0,0));
   store.RollbackFailedHealth();CheckActive(root,bootstrap,pub);Need(store.Current()=="0.40.0.0"&&store.Floor()==new Version(0,40,1,0),"rollback state");Pass("verified prior extracted payload restored, anti-rollback floor preserved");
   Reject(()=>Apply(root,bootstrap,m2,s2,second,pub,false),"rolled-back version replay");
   // Version metadata signed but wrong actual assembly version: must fail before pointer commit.
   var wrong=Manifest("0.40.2.0",second);var sw=rsa.SignData(wrong,HashAlgorithmName.SHA256,RSASignaturePadding.Pss);
   Reject(()=>Apply(root,bootstrap,wrong,sw,second,pub,false),"signed version differs from installer assembly");
   Need(store.Current()=="0.40.0.0"&&store.Floor()==new Version(0,40,1,0),"failed stage changed pointer");Pass("failed activation preserves prior pointer and floor");
  }
  Console.WriteLine("Fixture path: "+root);Console.WriteLine(count+" PASS");return 0;
 }
#endif
}
