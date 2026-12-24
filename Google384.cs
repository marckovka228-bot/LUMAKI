// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Diagnostics;
using System.Runtime.InteropServices;

internal sealed partial class Cloud38 {
 internal static readonly string Desktop384="";

 const string Project384="demo-lumaki-public";
 internal string GoogleEmail384{get;private set;}
 string googleSub384;
 sealed class Provider384{public string providerId,rawId;}
 internal sealed class Claims384{public string iss,aud,azp,sub,nonce,email; public bool email_verified;public long exp,iat,auth_time;public ProviderClaims384 firebase;}
 internal sealed class ProviderClaims384{public string sign_in_provider,sign_in_second_factor;}
 sealed class Header384{public string kid,alg;}
 internal sealed class Jwk384{public string kid,alg,kty,use,n,e;}
 sealed class Keys384{public Jwk384[] keys;}
 sealed class Exchange384{public string id_token;}
 internal static string Encode384(byte[] b){return Convert.ToBase64String(b).TrimEnd('=').Replace('+','-').Replace('/','_');}
 static byte[] Decode384(string s){
  Require(s!=null&&s.Length<=16384&&Regex.IsMatch(s,@"\A[A-Za-z0-9_-]+\z"));
  var b=Convert.FromBase64String(s.Replace('-','+').Replace('_','/')+new string('=',(4-s.Length%4)%4));
  Require(Encode384(b)==s);return b;
 }
 internal static string Random384(){return Encode384(R(32));}
 internal static string Challenge384(string verifier){using(var hash=SHA256.Create())return Encode384(hash.ComputeHash(Encoding.ASCII.GetBytes(verifier)));}
 internal static Claims384 GoogleClaims384(string jwt,Jwk384[] keys,string audience,string nonce){
  Require(jwt!=null&&jwt.Length<16384&&keys!=null&&keys.Length<=32);
  var p=jwt.Split('.');Require(p.Length==3);
  var header=Json().Deserialize<Header384>(utf.GetString(Decode384(p[0])));
  Require(header.alg=="RS256"&&!String.IsNullOrEmpty(header.kid));
  var k=keys.Single(x=>x.kid==header.kid&&x.alg=="RS256"&&x.use=="sig"&&x.kty=="RSA");
  using(var rsa=new RSACng()){
   rsa.ImportParameters(new RSAParameters{Modulus=Decode384(k.n),Exponent=Decode384(k.e)});
   Require(rsa.KeySize>=2048&&rsa.VerifyData(Encoding.ASCII.GetBytes(p[0]+"."+p[1]),Decode384(p[2]),HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1));
  }
  var c=Json().Deserialize<Claims384>(utf.GetString(Decode384(p[1])));
  var now=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
  Require((c.iss=="https://accounts.google.com"||c.iss=="accounts.google.com")&&c.aud==audience&&(c.azp==null||c.azp==audience)&&
   c.nonce==nonce&&!String.IsNullOrEmpty(nonce)&&c.iat<=now+60&&c.iat>=now-300&&c.exp>now&&c.exp>c.iat&&
   c.email_verified&&!String.IsNullOrEmpty(c.email)&&c.email.Length<=254&&!c.email.Any(Char.IsControl)&&!String.IsNullOrEmpty(c.sub)&&c.sub.Length<=255);
  return c;
 }
 // Only called after Firebase accounts:lookup verified this very ID token.
 internal static void FirebaseClaims384(string token,string id,string address,bool second){
  var p=token.Split('.');Require(p.Length==3);
  var c=Json().Deserialize<Claims384>(utf.GetString(Decode384(p[1])));
  Require(c.aud==Project384&&c.iss=="https://securetoken.google.com/"+Project384&&c.email_verified&&c.sub==id&&
   String.Equals(c.email,address,StringComparison.OrdinalIgnoreCase)&&c.exp>DateTimeOffset.UtcNow.ToUnixTimeSeconds()&&
   c.firebase!=null&&c.firebase.sign_in_provider=="google.com"&&(!second||c.firebase.sign_in_second_factor=="totp"));
 }
 internal static string Parse384(string request,int port,string state){
  Require(request!=null&&request.Length<=8192&&request.EndsWith("\r\n\r\n")&&request.IndexOf("\r\n\r\n")==request.Length-4);
  var lines=request.Split(new[]{"\r\n"},StringSplitOptions.None);var first=lines[0].Split(' ');
  Require(first.Length==3&&first[0]=="GET"&&first[1].StartsWith("/?",StringComparison.Ordinal)&&!first[1].Contains("#")&&first[2]=="HTTP/1.1");
  var host=lines.Skip(1).Where(x=>x.StartsWith("Host:",StringComparison.OrdinalIgnoreCase)).Single();
  Require(host.Substring(5).Trim()=="127.0.0.1:"+port);
  var args=new Dictionary<string,string>(StringComparer.Ordinal);
  foreach(var x in first[1].Substring(2).Split('&')){
   var pair=x.Split(new[]{'='},2);Require(pair.Length==2);
   args.Add(Uri.UnescapeDataString(pair[0]),Uri.UnescapeDataString(pair[1]));
  }
  Require(args.ContainsKey("state")&&args["state"]==state&&!String.IsNullOrEmpty(state));
  if(args.ContainsKey("error"))throw new OperationCanceledException();
  Require(args.ContainsKey("code")&&args["code"].Length>0&&args["code"].Length<=2048&&!args["code"].Any(Char.IsControl));
  return args["code"];
 }
 internal static TcpListener Listener384(){
  var server=new TcpListener(IPAddress.Loopback,0);
  server.Server.ExclusiveAddressUse=true;server.Start(3);return server;
 }
 internal static async Task<string> Receive384(TcpListener server,int port,string state,CancellationToken ct){
  using(ct.Register(()=>server.Stop()))
  using(var peer=await server.AcceptTcpClientAsync())
  using(ct.Register(()=>peer.Close()))
  using(var stream=peer.GetStream()){
   Require(((IPEndPoint)peer.Client.RemoteEndPoint).Address.Equals(IPAddress.Loopback));
   var bytes=new byte[8192];int used=0;string head="";
   while(!head.EndsWith("\r\n\r\n",StringComparison.Ordinal)){
    int n=await stream.ReadAsync(bytes,used,bytes.Length-used,ct);Require(n>0);used+=n;
    head=Encoding.ASCII.GetString(bytes,0,used);
   }
   var code=Parse384(head,port,state);
   var body=utf.GetBytes("Вернитесь в LUMAKI для завершения входа. Эту вкладку можно закрыть.");
   var reply=Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nContent-Type: text/plain; charset=utf-8\r\nCache-Control: no-store\r\nReferrer-Policy: no-referrer\r\nContent-Security-Policy: default-src 'none'\r\nConnection: close\r\nContent-Length: "+body.Length+"\r\n\r\n");
   await stream.WriteAsync(reply,0,reply.Length,ct);await stream.WriteAsync(body,0,body.Length,ct);
   return code;
  }
 }
 [DllImport("shlwapi.dll",CharSet=CharSet.Unicode)]
 static extern uint AssocQueryStringW(uint flags,uint str,string assoc,string extra,StringBuilder value,ref uint length);
 static void Launch384(string url){
  var name=new StringBuilder(4096);uint len=4096;
  if(AssocQueryStringW(0x1000,2,"https","open",name,ref len)!=0||!File.Exists(name.ToString())||
   Path.GetFileName(name.ToString()).Equals("LUMAKI.exe",StringComparison.OrdinalIgnoreCase)||
   String.Equals(name.ToString(),typeof(Cloud38).Assembly.Location,StringComparison.OrdinalIgnoreCase))
   throw new InvalidOperationException("External384");
  using(var process=Process.Start(new ProcessStartInfo(url){UseShellExecute=true})){}
 }
 internal static string Authorize384(string client,string redirect,string state,string nonce,string verifier){
  return "https://accounts.google.com/o/oauth2/v2/auth?response_type=code&scope=openid%20email&prompt=select_account&access_type=online&client_id="+Uri.EscapeDataString(client)+"&redirect_uri="+Uri.EscapeDataString(redirect)+"&state="+state+"&nonce="+nonce+"&code_challenge_method=S256&code_challenge="+Challenge384(verifier);
 }
 internal async Task<bool> Google384(string bound,CancellationToken ct){
  Logout();if(!Configured384){Note385(Diagnostic385.DesktopParameterMissing);throw new InvalidOperationException("Config385");}int g=generation;
  string verifier=Random384(),state=Random384(),nonce=Random384(),redirect,code;
  using(var timer=CancellationTokenSource.CreateLinkedTokenSource(ct)){
   timer.CancelAfter(TimeSpan.FromSeconds(120));
   var stop=timer.Token;
   var server=Listener384();
   try{
    int port=((IPEndPoint)server.LocalEndpoint).Port;
    redirect="http://127.0.0.1:"+port+"/";
    stop.ThrowIfCancellationRequested();
    Launch384(Authorize384(Desktop384,redirect,state,nonce,verifier));
    code=await Receive384(server,port,state,stop);
   }finally{server.Stop();}
   stop.ThrowIfCancellationRequested();
   using(var form=new FormUrlEncodedContent(new Dictionary<string,string>{{"code",code},{"client_id",Desktop384},{"redirect_uri",redirect},{"code_verifier",verifier},{"grant_type","authorization_code"}}))
   using(var res=await http.PostAsync("https://oauth2.googleapis.com/token",form,stop)){
    if(res.StatusCode!=HttpStatusCode.OK){Note385(Classify385(await res.Content.ReadAsStringAsync()));throw new InvalidOperationException("Token385");}
    var x=Json().Deserialize<Exchange384>(await res.Content.ReadAsStringAsync());
    using(var certs=await http.GetAsync("https://www.googleapis.com/oauth2/v3/certs",stop)){
     Require(certs.StatusCode==HttpStatusCode.OK);
     var keys=Json().Deserialize<Keys384>(await certs.Content.ReadAsStringAsync());
     var claims=GoogleClaims384(x.id_token,keys.keys,Desktop384,nonce);
     stop.ThrowIfCancellationRequested();Require(g==generation);
     using(stop.Register(()=>http.CancelPendingRequests())){
      bool result=await ExchangeGoogle384(x.id_token,claims,bound,g);
      stop.ThrowIfCancellationRequested();return result;
     }
    }
   }
  }
 }
 async Task<bool> ExchangeGoogle384(string idToken,Claims384 c,string bound,int g){
  var response=await Call<Account>("signInWithIdp",new{requestUri="https://demo-lumaki-public.firebaseapp.com/__/auth/handler",postBody="id_token="+Uri.EscapeDataString(idToken)+"&providerId=google.com",returnSecureToken=true,returnIdpCredential=false,autoCreate=bound==null});
  Require(g==generation);
  if(response.needConfirmation||!String.IsNullOrEmpty(response.pendingToken))throw new InvalidOperationException("Collision384");
  GoogleEmail384=c.email;googleSub384=c.sub;limit=DateTime.UtcNow.AddMinutes(4);
  if(!String.IsNullOrEmpty(response.mfaPendingCredential)){
   var factor=response.mfaInfo.First(x=>x.totpInfo!=null&&!String.IsNullOrEmpty(x.mfaEnrollmentId));
   pending=response.mfaPendingCredential;enrollment=factor.mfaEnrollmentId;mail=c.email;expected=bound;return false;
  }
  Require(response.providerId=="google.com"&&response.emailVerified);
  return await Accept(response,c.email,bound,false,g,false);
 }
}



