// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Net.Http;
using System.Threading.Tasks;
using System.Globalization;

partial class Browser{
 // Offline package verifier. There is no production activation path in this build.
 internal static class Package382{
  internal static readonly string[] Names={"LUMAKI.exe","Microsoft.Web.WebView2.Core.dll","Microsoft.Web.WebView2.Wpf.dll","WebView2Loader.dll","LICENSE.txt","NOTICE.txt","README.txt","rules09.txt","uAssets-ads.txt","uAssets-privacy.txt","uAssets-notice.txt","EasyList.txt","FILTERS.txt"};
  internal static string Digest(byte[] b){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(b)).Replace("-","");}
  [System.Runtime.InteropServices.DllImport("kernel32.dll",EntryPoint="CreateFileW",CharSet=System.Runtime.InteropServices.CharSet.Unicode,SetLastError=true)]
  static extern Microsoft.Win32.SafeHandles.SafeFileHandle CreateZone(string name,uint access,int share,IntPtr sa,int mode,int attributes,IntPtr template);
  static void Check(bool x){if(!x)throw new InvalidDataException();}
  internal static string Stage(string dir,string publicKey,Version floor,byte[] archive,byte[] manifest,byte[] signature){
   Check(archive.Length>0&&archive.Length<=67108864&&manifest.Length<=4096&&signature.Length<=1024);
   using(var key=new RSACng()){
    key.FromXmlString(publicKey);Check(key.KeySize>=3072&&key.VerifyData(manifest,signature,HashAlgorithmName.SHA256,RSASignaturePadding.Pss));
   }
   Check(manifest.All(b=>b==10||(b>=32&&b<=126)));
   var lines=Encoding.ASCII.GetString(manifest).Split('\n');
   Check(lines.Length==1+Names.Length);
   var head=lines[0].Split('|');
   Check(head.Length==8&&head[0]=="LUMAKI-PACK1"&&head[1]=="stable"&&head[2]=="win-x64");
   var v=new Version(head[3]);Check(v.ToString()==head[3]&&v.Revision>=0&&v>floor&&v>typeof(Browser).Assembly.GetName().Version);
   long now=DateTimeOffset.UtcNow.ToUnixTimeSeconds(),start=long.Parse(head[4],NumberStyles.None,CultureInfo.InvariantCulture),end=long.Parse(head[5],NumberStyles.None,CultureInfo.InvariantCulture);
   Check(start<=now+300&&end>now&&end>start&&end-start<=604800&&head[6]==archive.Length.ToString(CultureInfo.InvariantCulture)&&head[7]==Digest(archive));
   Real38(dir);
   using(var zip=new ZipArchive(new MemoryStream(archive,false),ZipArchiveMode.Read)){
    Check(zip.Entries.Count==Names.Length);
    long total=0;
    for(int i=0;i<Names.Length;i++){
     var e=zip.Entries[i];var row=lines[i+1].Split('|');
     Check(row.Length==3&&row[0]==Names[i]&&e.FullName==Names[i]&&e.Name==Names[i]&&e.Length>0&&e.Length<=48*1024*1024&&e.Length<=Math.Max(4096L,e.CompressedLength*200)&&row[1]==e.Length.ToString(CultureInfo.InvariantCulture)&&row[2].Length==64);
     int mode=(e.ExternalAttributes>>16)&0xf000;Check((mode==0||mode==0x8000)&&(e.ExternalAttributes&0x410)==0);
     total+=e.Length;Check(total<=128*1024*1024);
    }
    string temp=Path.Combine(dir,"pending-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);Real38(temp);
    for(int i=0;i<Names.Length;i++){
     var e=zip.Entries[i];byte[] buf=new byte[(int)e.Length];int p=0;
     using(var input=e.Open()){
      while(p<buf.Length){int n=input.Read(buf,p,buf.Length-p);Check(n>0);p+=n;}
      Check(input.ReadByte()==-1);
     }
     string digest=lines[i+1].Split('|')[2];Check(Digest(buf)==digest);
     string path=Path.Combine(temp,Names[i]);Real38(temp);
     using(var o=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None)){o.Write(buf,0,p);o.Flush(true);}
     using(var handle=CreateZone(path+":Zone.Identifier",0x40000000,0,IntPtr.Zero,1,0,IntPtr.Zero))using(var z=new FileStream(handle,FileAccess.Write)){
      byte[] mark=Encoding.ASCII.GetBytes("[ZoneTransfer]\r\nZoneId=3\r\n");z.Write(mark,0,mark.Length);z.Flush(true);
     }
     Real38(path);Check(Digest(File.ReadAllBytes(path))==digest);
    }
    var ready=Path.Combine(dir,"verified-"+Guid.NewGuid().ToString("N"));Directory.Move(temp,ready);return ready;
   }
  }
 }
#if QA38
 sealed class Redirect382:HttpMessageHandler{
  internal int count;
  internal const string Base="https://github.com/example/fixture/releases/latest/download/";
  internal const string Target="https://release-assets.githubusercontent.com/github-production-release-asset/123/00000000-1111-2222-3333-444444444444?x=fixture";
  protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage req,System.Threading.CancellationToken token){
   if(req.Headers.Authorization!=null||req.Headers.Contains("Cookie"))throw new InvalidDataException();
   count++;
   var r=new HttpResponseMessage((System.Net.HttpStatusCode)(count==3?200:302));
   if(count<3)r.Headers.Location=new Uri(count==1?Base.Replace("latest/download","download/v0.39.0")+"manifest.txt":Target);
   else r.Content=new ByteArrayContent(new byte[]{65,66});
   return Task.FromResult(r);
  }
 }
 async Task Verify382(){
  var h=new Redirect382();
  var result=await SignedFeed381.Download(h,Redirect382.Base,"manifest.txt",2);
  Assert38(h.count==3&&result.SequenceEqual(new byte[]{65,66}),"GitHub two redirects anonymous mock");
  int rejects=0;string root=Redirect382.Base;
  foreach(string next in new[]{Redirect382.Target.Replace("https:","http:"),Redirect382.Target.Replace(".com/",".com.invalid/"),Redirect382.Target.Replace(".com/",".com:8443/"),Redirect382.Target.Replace("https://","https://owner@"),root.Replace("example","foreign").Replace("latest/download","download/v1.2.3")+"manifest.txt",root+"manifest.txt","https://localhost/","file:///C:/fixture"}){
   try{SignedFeed381.Next(root,"manifest.txt",new Uri(root+"manifest.txt"),new Uri(next),0);}catch(InvalidDataException){rejects++;}
  }
  Assert38(rejects==8,"8 invalid redirects denied");
  try{await SignedFeed381.Download(new Redirect382(),root,"manifest.txt",1);}catch(InvalidDataException){rejects++;}
  Assert38(rejects==9,"oversize redirect body denied");
  using(var f=new Fixture38()){
   string work=Path.Combine(folder,"Package382");Directory.CreateDirectory(work);
   var rows=new System.Collections.Generic.List<string>();byte[] bytes;
   using(var stream=new MemoryStream()){
    using(var z=new ZipArchive(stream,ZipArchiveMode.Create,true)){
     foreach(var name in Package382.Names){
      var text=Encoding.ASCII.GetBytes("inert text "+name);
      rows.Add(name+"|"+text.Length+"|"+Package382.Digest(text));
      using(var s=z.CreateEntry(name).Open())s.Write(text,0,text.Length);
     }
    }
    bytes=stream.ToArray();
   }
   var now=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
   string manifest="LUMAKI-PACK1|stable|win-x64|0.41.2.0|"+(now-90)+"|"+(now+300)+"|"+bytes.Length+"|"+Package382.Digest(bytes)+"\n"+String.Join("\n",rows);
   Func<string,byte[],string> stage=(v,b)=>{var data=Encoding.ASCII.GetBytes(v);return Package382.Stage(work,f.PublicXml,f.Floor,b,data,f.Sign(data));};
   var tampered=(byte[])bytes.Clone();tampered[0]^=1;
   int errors=0;
   foreach(var bad in new[]{manifest.Replace("0.41.2.0","0.38.0.0"),manifest.Replace("LUMAKI.exe","../LUMAKI.exe"),manifest.Replace("|"+(now+300)+"|","|"+(now-1)+"|"),manifest.Replace(rows.Last().Split('|')[2],new string('0',64)),manifest.Replace("stable","dev")}){
    try{stage(bad,bytes);}catch(InvalidDataException){errors++;}
   }
   try{stage(manifest,tampered);}catch(InvalidDataException){errors++;}
   Assert38(errors==6&&Directory.GetDirectories(work,"verified-*").Length==0,"package refuses rollback path expiry hash channel and archive tamper");
   string ready=stage(manifest,bytes);
   Assert38(Directory.GetFiles(ready).Length==13,"13 verified inert files staged without execution");
   string marker=Path.Combine(work,"current.txt"),next=marker+".new",backup=marker+".bak";
   File.WriteAllText(marker,"old");File.WriteAllText(next,Path.GetFileName(ready));File.Replace(next,marker,backup);
   File.Replace(backup,marker,null);Assert38(File.ReadAllText(marker)=="old","test marker rollback after failed health check");
  }
 }
#endif
}

