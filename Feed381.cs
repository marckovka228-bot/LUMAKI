// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Runtime.InteropServices;
partial class Browser{
 sealed class SignedFeed381:ITrustedChannel38,IVersionBound40{
  // Fail closed until reviewed externally signed helper, public root and actual verified release exist.
  static readonly bool ProductionReleaseReady40=false;
  // Pins and URL are release-time constants. No override by profile, environment or website.
  internal static readonly string Origin="", RsaXml="", CertificateSha256="";
  public string PublicXml{get{return RsaXml;}}
  public Version Floor{get{return typeof(Browser).Assembly.GetName().Version;}}
  internal static SignedFeed381 Open(){
   Uri u;
   if(!ProductionReleaseReady40||!ValidOrigin(Origin)||!Uri.TryCreate(Origin,UriKind.Absolute,out u)||u.Scheme!="https"||u.UserInfo!=""||u.Query!=""||u.Fragment!=""||!Origin.EndsWith("/")||RsaXml==""||CertificateSha256.Length!=64)return null;
   return new SignedFeed381();
  }
  internal static bool ValidOrigin(string origin){
   return origin!=null&&System.Text.RegularExpressions.Regex.IsMatch(origin,@"\Ahttps://github\.com/[A-Za-z0-9-]{1,39}/[A-Za-z0-9_-]{1,100}/releases/latest/download/\z");
  }
  internal static Uri Next(string origin,string name,Uri previous,Uri next,int hop){
   if(!ValidOrigin(origin)||next==null||hop<0||hop>1||previous.Host!="github.com")throw new InvalidDataException();
   var u=next.IsAbsoluteUri?next:new Uri(previous,next);
   if(!u.IsDefaultPort||u.Scheme!="https"||u.UserInfo!=""||u.Fragment!=""||u.OriginalString.Length>8192||u.OriginalString.Contains("\\")||u.AbsolutePath.Contains("%"))throw new InvalidDataException();
   if(u.Host=="github.com"&&hop==0&&u.Query==""){
    string root=new Uri(origin).AbsolutePath.Replace("/latest/download/","/download/");
    if(u.AbsolutePath.StartsWith(root,StringComparison.Ordinal)&&u.AbsolutePath.EndsWith("/"+name,StringComparison.Ordinal)){
     var tag=u.AbsolutePath.Substring(root.Length).Split('/');
     if(tag.Length==2&&System.Text.RegularExpressions.Regex.IsMatch(tag[0],@"\Av[0-9]{1,6}(\.[0-9]{1,6}){2,3}\z"))return u;
    }
   }
   if(u.Host=="release-assets.githubusercontent.com"&&System.Text.RegularExpressions.Regex.IsMatch(u.AbsolutePath,@"\A/github-production-release-asset/[0-9]+/[0-9a-fA-F-]{32,40}\z"))return u;
   throw new InvalidDataException();
  }
  internal static Task<byte[]> Download(HttpMessageHandler handler,string origin,string name,int max){return DownloadFrom40(handler,origin,name,max,null);}
   internal static async Task<byte[]> DownloadFrom40(HttpMessageHandler handler,string origin,string name,int max,string version){
   if(!ValidOrigin(origin)||(name!="manifest.txt"&&name!="manifest.sig"&&name!="LUMAKI-Setup-x64.exe")||max<=0||max>67108864)throw new InvalidDataException();
   using(var http=new HttpClient(handler))using(var timer=new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(60))){
    http.MaxResponseContentBufferSize=max; if(version!=null)ReleaseManifest40.ParseVersion(version);
     Uri uri=new Uri((version==null?origin:origin.Replace("/latest/download/","/download/v"+version+"/"))+name);
    for(int i=0;i<3;i++){
     using(var r=await http.GetAsync(uri,HttpCompletionOption.ResponseHeadersRead,timer.Token)){
      int status=(int)r.StatusCode;
      if(status==301||status==302||status==303||status==307||status==308){
        var next=Next(origin,name,uri,r.Headers.Location,i);
        if(version!=null&&next.Host!="release-assets.githubusercontent.com")throw new InvalidDataException("Version-bound redirect changed tag");
        uri=next;continue;
       }
      if(status==204&&name=="manifest.txt")return null;
      if(status!=200)throw new IOException();if(r.Content.Headers.ContentLength>max||r.Content.Headers.ContentEncoding.Count!=0)throw new InvalidDataException();
      using(var s=await r.Content.ReadAsStreamAsync())using(var m=new MemoryStream()){
       var b=new byte[16384];int n;using(timer.Token.Register(()=>s.Dispose())){
        while((n=await s.ReadAsync(b,0,b.Length,timer.Token))!=0){if(m.Length+n>max)throw new InvalidDataException();m.Write(b,0,n);}
       }
       if(m.Length==0||(r.Content.Headers.ContentLength.HasValue&&r.Content.Headers.ContentLength.Value!=m.Length))throw new IOException();
       return m.ToArray();
      }
     }
    }throw new InvalidDataException();
   }
  }
  public Task<byte[]> FetchVersion40(string version,string name,int max){
    return DownloadFrom40(new HttpClientHandler{AllowAutoRedirect=false,UseCookies=false,UseDefaultCredentials=false,SslProtocols=System.Security.Authentication.SslProtocols.Tls12},Origin,name,max,version);
   }
   public Task<byte[]> Fetch(string name,int max){
   return Download(new HttpClientHandler{AllowAutoRedirect=false,UseCookies=false,UseDefaultCredentials=false,SslProtocols=System.Security.Authentication.SslProtocols.Tls12},Origin,name,max);
  }
  [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
  struct Info{public int size;public string name;public IntPtr handle,subject;}
  [StructLayout(LayoutKind.Sequential)]
  struct Trust{public int size;public IntPtr callback,sip;public int ui,revocation,choice;public IntPtr info;public int state;public IntPtr stateData,url;public int flags,context;public IntPtr policy;}
  [DllImport("wintrust.dll",ExactSpelling=true)]static extern int WinVerifyTrust(IntPtr window,ref Guid action,ref Trust t);
  public bool VerifyAuthenticodeAndPublisher(string path){
   if(CertificateSha256.Length!=64)return false;
   var a=new Guid("00AAC56B-CD44-11d0-8CC2-00C04FC295EE");
   var f=new Info{size=Marshal.SizeOf(typeof(Info)),name=path};
   var t=new Trust{size=Marshal.SizeOf(typeof(Trust)),ui=2,revocation=1,choice=1,flags=0x80,info=Marshal.AllocHGlobal(f.size)};
   Marshal.StructureToPtr(f,t.info,false);
   try{
    if(WinVerifyTrust(new IntPtr(-1),ref a,ref t)!=0)return false;
    using(var c=X509Certificate.CreateFromSignedFile(path))using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(c.GetRawCertData())).Replace("-","")==CertificateSha256;
   }finally{Marshal.DestroyStructure(t.info,typeof(Info));Marshal.FreeHGlobal(t.info);}
  }
  public void QueueAfterExit(string path,byte[] m,byte[] sig){
   // Installation requires an independently signed updater. Never execute a downloaded file here.
   throw new NotSupportedException();
  }
 }
}
