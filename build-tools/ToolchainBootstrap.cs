// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
// Build-only bootstrap: pinned official Microsoft tools. Not distributed as a product binary.
using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Runtime.InteropServices;
using System.Text;
static class ToolchainBootstrap {
 const string NugetSha="DC57EC6280CA531F9265A87446F4D2DDC657E0AA834B5AE0DC8100AC4C55D4D1";
 const string PackageSha="972D6829F790377DE74906976FCCB1B4BC360C14EA450C0EFF8C72D4E0398A6C";
 const string CscSha="31708C0795E585ECAE0A979CD4A5D7D5181829980A6EA24C5944FFF9934B1DAB";
 const string NugetUrl="https://dist.nuget.org/win-x86-commandline/v7.0.0/nuget.exe";
 const string PackageUrl="https://api.nuget.org/v3-flatcontainer/microsoft.net.compilers.toolset/5.13.0/microsoft.net.compilers.toolset.5.13.0.nupkg";
 static readonly string Root=AppDomain.CurrentDomain.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar);
 static readonly string Tools=Path.Combine(Root,".tools");
 static readonly string Nuget=Path.Combine(Tools,"nuget.7.0.0.exe");
 static readonly string Package=Path.Combine(Tools,"microsoft.net.compilers.toolset.5.13.0.nupkg");
 static readonly string Compiler=Path.Combine(Tools,"roslyn-5.13.0");
 static void Need(bool b,string why){if(!b)throw new IOException(why);}
 static string Hash(Stream stream){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(stream)).Replace("-","");}
 static string Hash(string path){using(var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read))return Hash(f);}
 static void Plain(string raw){
  string path=Path.GetFullPath(raw);Need(!path.StartsWith(@"\\")&&new DriveInfo(Path.GetPathRoot(path)).DriveType==DriveType.Fixed,"Local fixed-drive path required.");
  for(string p=path;!String.IsNullOrEmpty(p);p=Path.GetDirectoryName(p)){if(File.Exists(p)||Directory.Exists(p))Need((File.GetAttributes(p)&FileAttributes.ReparsePoint)==0,"Reparse path refused.");}
 }
 static bool Under(string path,string parent){return Path.GetFullPath(path).StartsWith(Path.GetFullPath(parent).TrimEnd('\\')+"\\",StringComparison.OrdinalIgnoreCase);}
 static void Pinned(string path,string expected){Plain(path);Need(File.Exists(path)&&Hash(path)==expected,"Digest mismatch, refusing "+Path.GetFileName(path));}
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] struct Info{public int size;public string name;public IntPtr handle,subject;}
 [StructLayout(LayoutKind.Sequential)] struct Trust{public int size;public IntPtr callback,sip;public int ui,revocation,choice;public IntPtr info;public int state;public IntPtr stateData,url;public int flags,context;public IntPtr policy;}
 [DllImport("wintrust.dll",ExactSpelling=true)] static extern int WinVerifyTrust(IntPtr window,ref Guid action,ref Trust t);
 static void VerifyMicrosoft(string path){
  Plain(path);using(var hold=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
   var a=new Guid("00AAC56B-CD44-11d0-8CC2-00C04FC295EE");
   var f=new Info{size=Marshal.SizeOf(typeof(Info)),name=path};
   var t=new Trust{size=Marshal.SizeOf(typeof(Trust)),ui=2,revocation=1,choice=1,flags=0x80,info=Marshal.AllocHGlobal(f.size)};
   Marshal.StructureToPtr(f,t.info,false);
   try{Need(WinVerifyTrust(new IntPtr(-1),ref a,ref t)==0,"Microsoft executable Authenticode validation failed.");using(var cert=X509Certificate.CreateFromSignedFile(path))Need(cert.Subject.IndexOf("Microsoft Corporation",StringComparison.OrdinalIgnoreCase)>=0,"Unexpected publisher.");}
   finally{Marshal.DestroyStructure(t.info,typeof(Info));Marshal.FreeHGlobal(t.info);}
  }
 }
 static void Download(string uri,string target){
  ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
  var req=(HttpWebRequest)WebRequest.Create(uri);req.AllowAutoRedirect=true;req.UseDefaultCredentials=false;req.Timeout=300000;req.ReadWriteTimeout=300000;req.UserAgent="LUMAKI-pinned-build-tool";
  using(var response=(HttpWebResponse)req.GetResponse()){
   Need(response.ResponseUri.Scheme=="https"&&response.StatusCode==HttpStatusCode.OK,"Unexpected tool download response.");
   Need(response.ContentLength<=64*1024*1024,"Tool download too large.");
   using(var input=response.GetResponseStream())using(var output=new FileStream(target,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
    byte[] b=new byte[65536];int n;long total=0;while((n=input.Read(b,0,b.Length))>0){total+=n;Need(total<=64*1024*1024,"Tool download exceeds cap.");output.Write(b,0,n);}output.Flush(true);
   }
  }
 }
 static void StagePinned(string destination,string local,string uri,string sha){
  Plain(destination);
  if(!File.Exists(destination)){
   string tmp=destination+".part-"+Guid.NewGuid().ToString("N");Plain(tmp);
   if(!String.IsNullOrEmpty(local)){Plain(local);File.Copy(local,tmp,false);}else Download(uri,tmp);
   Pinned(tmp,sha);File.Move(tmp,destination);
  }
  Pinned(destination,sha);
 }
 static string Quote(string s){Need(s.IndexOf('"')<0,"Invalid path quote.");return "\""+s+"\"";}
 static void RunNugetVerify(){
  string config=Path.Combine(Tools,"NuGet.Config");Plain(config);
  const string xml="<?xml version=\"1.0\" encoding=\"utf-8\"?><configuration><packageSources><clear/><add key=\"nuget.org\" value=\"https://api.nuget.org/v3/index.json\"/></packageSources></configuration>";
  if(File.Exists(config))Need(File.ReadAllText(config)==xml,"Unexpected tool config.");else using(var f=new StreamWriter(new FileStream(config,FileMode.CreateNew),new UTF8Encoding(false)))f.Write(xml);
  var start=new ProcessStartInfo(Nuget,"verify -All "+Quote(Package)+" -NonInteractive -ConfigFile "+Quote(config)){UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=Tools};
  start.EnvironmentVariables["NUGET_PACKAGES"]=Path.Combine(Tools,"packages");
  start.EnvironmentVariables["NUGET_HTTP_CACHE_PATH"]=Path.Combine(Tools,"http-cache");
  start.EnvironmentVariables["NUGET_PLUGINS_CACHE_PATH"]=Path.Combine(Tools,"plugins-cache");
  start.EnvironmentVariables["NUGET_SCRATCH"]=Path.Combine(Tools,"scratch");
  using(var proc=Process.Start(start)){Need(proc!=null,"NuGet verify could not start.");Need(proc.WaitForExit(300000)&&proc.ExitCode==0,"NuGet package author/repository signature validation failed.");}
 }
 const string Prefix="tasks/net472/";
 static string EntryPath(string baseDir,ZipArchiveEntry entry){
  string rel=entry.FullName.Substring(Prefix.Length);
  Need(System.Text.RegularExpressions.Regex.IsMatch(rel,@"\A[A-Za-z0-9._/-]+\z")&&Array.IndexOf(rel.Split('/'),"..")<0,"Unexpected compiler archive path.");
  string target=Path.GetFullPath(Path.Combine(baseDir,rel.Replace('/','\\')));
  Need(Under(target,baseDir),"Compiler archive traversal.");return target;
 }
 static void Extract(){
  Plain(Compiler);if(Directory.Exists(Compiler))return;
  string stage=Compiler+".stage-"+Guid.NewGuid().ToString("N");Plain(stage);Directory.CreateDirectory(stage);
  using(var zip=ZipFile.OpenRead(Package))foreach(var entry in zip.Entries){
   if(!entry.FullName.StartsWith(Prefix,StringComparison.Ordinal)||String.IsNullOrEmpty(entry.Name))continue;
   string target=EntryPath(stage,entry);Plain(target);Directory.CreateDirectory(Path.GetDirectoryName(target));Plain(target);
   using(var f=entry.Open())using(var dest=new FileStream(target,FileMode.CreateNew,FileAccess.Write,FileShare.None))f.CopyTo(dest);
  }
  Need(File.Exists(Path.Combine(stage,"csc.exe")),"Compiler missing.");Plain(stage);Directory.Move(stage,Compiler);
 }
 static string Verify(){
  Pinned(Package,PackageSha);string csc=Path.Combine(Compiler,"csc.exe");Pinned(csc,CscSha);VerifyMicrosoft(csc);
  var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  using(var zip=ZipFile.OpenRead(Package))foreach(var entry in zip.Entries){
   if(!entry.FullName.StartsWith(Prefix,StringComparison.Ordinal)||String.IsNullOrEmpty(entry.Name))continue;
   string target=EntryPath(Compiler,entry);Plain(target);Need(seen.Add(target)&&File.Exists(target),"Compiler companion missing or duplicate.");
   using(var f=entry.Open())Need(Hash(f)==Hash(target),"Compiler companion digest mismatch: "+entry.Name);
  }
  var queue=new Queue<string>();queue.Enqueue(Compiler);
  while(queue.Count>0){string d=queue.Dequeue();foreach(string item in Directory.GetFileSystemEntries(d)){Plain(item);if(Directory.Exists(item))queue.Enqueue(item);else Need(seen.Contains(item),"Unknown compiler file refused.");}}
  return csc;
 }
 static int Main(string[] args){
  try{
   Plain(Root);Plain(Tools);
   if(args.Length==1&&args[0]=="verify"){Console.WriteLine(Verify());return 0;}
   Need(args.Length>=1&&args.Length<=3&&args[0]=="restore","Usage: restore [verified package path] [verified NuGet path] or verify");
   Directory.CreateDirectory(Tools);Plain(Tools);
   StagePinned(Nuget,args.Length==3?args[2]:"",NugetUrl,NugetSha);VerifyMicrosoft(Nuget);
   StagePinned(Package,args.Length>=2?args[1]:"",PackageUrl,PackageSha);
   RunNugetVerify();Extract();Console.WriteLine("Verified compiler: "+Verify());return 0;
  }catch(Exception e){Console.Error.WriteLine(e.Message);return 1;}
 }
}