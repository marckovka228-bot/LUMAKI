// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Text;
using System.Security.Cryptography;

internal sealed partial class Cloud38 {
 sealed class Mock384:HttpMessageHandler {
  public bool collide,challenge,wrong,other,unverified;
  public string audience="demo-lumaki-public";
  public override string ToString(){return "test";}
  protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage req,CancellationToken ct){
   string user=wrong?"OtherUser":"UserA",email="only@example.invalid";
   string path=req.RequestUri.AbsolutePath;
   long now=DateTimeOffset.UtcNow.ToUnixTimeSeconds();var claims=new{iat=now,auth_time=now-60,aud=audience,iss="https://securetoken.google.com/demo-lumaki-public",sub=user,email,email_verified=true,exp=DateTimeOffset.UtcNow.ToUnixTimeSeconds()+600,firebase=new{sign_in_provider="google.com",sign_in_second_factor=challenge?"totp":null}};
   var token="test."+Encode384(utf.GetBytes(Json().Serialize(claims)))+".fixture";
   object result;
   if(path.EndsWith(":signInWithIdp")&&collide)result=new{needConfirmation=true};
   else if(path.EndsWith(":signInWithIdp")&&challenge)result=new{mfaPendingCredential="mock",mfaInfo=new[]{new{mfaEnrollmentId="local",totpInfo=new{}}}};
   else if(path.EndsWith(":lookup"))result=new{users=new[]{new{email,localId=user,emailVerified=!unverified,mfaInfo=challenge?new[]{new{mfaEnrollmentId="local",totpInfo=new{}}}:null,providerUserInfo=new[]{new{providerId="google.com",rawId=other?"X":"G"}}}}};
   else if(path.EndsWith(":signInWithIdp")||path.EndsWith(":finalize"))result=new{email,emailVerified=true,providerId="google.com",idToken=token,localId=user};
   else throw new InvalidOperationException();
   return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK){Content=new StringContent(Json().Serialize(result))});
  }
 }
 static void Check384(bool b,string name){Require(b);Console.WriteLine("PASS "+name);}
 static async Task Deny384(Func<Task> test,string name){try{await test();}catch{Check384(true,name);return;}throw new Exception(name);}
 internal static async Task Proof384(){
  var mock=new Mock384();
  using(var client=new Cloud38(Guid.NewGuid(),"AIza"+new string('X',35),mock)){
   Check384(IdReady385&&!Configured384,"desktop ID present but missing required parameter");
   Check384(Classify385("{\"error\":\"invalid_request\",\"error_description\":\"client_secret is missing\"}")==Diagnostic385.DesktopParameterMissing,"missing desktop parameter classified");
   Check384(Classify385("{\"error\":\"invalid_client\"}")==Diagnostic385.InvalidClient&&Classify385("{\"error\":\"invalid_grant\"}")==Diagnostic385.ExpiredGrant,"failed grants classified");
   Check384(Classify385("{\"error\":\"redirect_uri_mismatch\"}")==Diagnostic385.RedirectMismatch&&Classify385("broken")==Diagnostic385.Unknown,"redirect and malformed error classified");
   client.Note385(Classify385("{\"error\":\"untrusted-user@example.invalid\",\"error_description\":\"DO_NOT_LOG\"}"));
   Check384(client.DiagnosticLog385()=="Unknown"&&client.LastCode385=="G3857","diagnostics reject arbitrary response text");
   client.Logout();Check384(client.DiagnosticLog385()==""&&client.LastCode385==null,"logout clears diagnostic buffer");
   if(!Configured384)await Deny384(()=>client.Google384(null,CancellationToken.None),"unconfigured Google disabled");
   var v=Random384();string st=Random384(),n=Random384();
   Check384(v.Length==43&&v!=st&&n!=st&&Challenge384("dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk")=="E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM","PKCE RFC 7636 S256");
   var listener=Listener384();
   try{
    var ep=(IPEndPoint)listener.LocalEndpoint;int port=ep.Port;
    Check384(ep.Address.Equals(IPAddress.Loopback)&&port!=0,"IPv4 loopback only");
    var url=Authorize384("offline","http://127.0.0.1:"+port+"/",st,n,v);
    Check384(url.Contains("scope=openid%20email&")&&url.Contains("code_challenge_method=S256")&&!url.Contains(v),"minimal scopes and no verifier in URL");
    string request="GET /?state="+st+"&code=test%2Fonly HTTP/1.1\r\nHost: 127.0.0.1:"+port+"\r\n\r\n";
    foreach(var bad in new[]{request.Replace(st,"incorrect"),request.Replace(":"+port,":1"),request.Replace("127.0.0.1","localhost"),request.Replace("code=","state=x&code="),request.Replace("GET /?","GET /other?"),request.Replace("code=","error=")}){
     await Deny384(()=>Task.FromResult(Parse384(bad,port,st)),"invalid callback refused");
    }
    using(var timeout=new CancellationTokenSource(5000))using(var tcp=new TcpClient()){
     var wait=Receive384(listener,port,st,timeout.Token);await tcp.ConnectAsync(IPAddress.Loopback,port);
     var bytes=Encoding.ASCII.GetBytes(request);await tcp.GetStream().WriteAsync(bytes,0,bytes.Length);
     Check384(await wait=="test/only","real local TCP callback");
    }
   }finally{listener.Stop();}
   var l=Listener384();
   using(var cancel=new CancellationTokenSource()){
    var pending=Receive384(l,((IPEndPoint)l.LocalEndpoint).Port,st,cancel.Token);cancel.Cancel();await Deny384(()=>pending,"cancel listener");
   }
   using(var rsa=new RSACng(2048)){
    var pub=rsa.ExportParameters(false);var keys=new[]{new Jwk384{alg="RS256",use="sig",kty="RSA",kid="fixture",n=Encode384(pub.Modulus),e=Encode384(pub.Exponent)}};
    var now=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    Func<long,string> mint=exp=>{
     string msg=Encode384(utf.GetBytes(Json().Serialize(new{kid="fixture",alg="RS256"})))+"."+Encode384(utf.GetBytes(Json().Serialize(new{iss="https://accounts.google.com",aud="test",sub="G",nonce=n,iat=now,exp,email="only@example.invalid",email_verified=true})));
     return msg+"."+Encode384(rsa.SignData(Encoding.ASCII.GetBytes(msg),HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1));
    };
    string jwt=mint(now+3600);
    var identity=GoogleClaims384(jwt,keys,"test",n);Check384(identity.sub=="G","signed synthetic identity");
    await Deny384(()=>Task.FromResult(GoogleClaims384(jwt,keys,"wrong",n)),"audience mismatch");
    await Deny384(()=>Task.FromResult(GoogleClaims384(jwt,keys,"test","wrong")),"nonce mismatch");
    await Deny384(()=>Task.FromResult(GoogleClaims384(jwt+"A",keys,"test",n)),"tampered token");
    await Deny384(()=>Task.FromResult(GoogleClaims384(mint(now-1),keys,"test",n)),"expired identity");
    Func<Task<bool>> sign=()=>{client.Logout();return client.ExchangeGoogle384(jwt,identity,"UserA",client.generation);};
    mock.collide=true;await Deny384(()=>sign(),"provider collision");mock.collide=false;
    mock.wrong=true;await Deny384(()=>sign(),"bound Firebase UID mismatch");mock.wrong=false;
    mock.other=true;await Deny384(()=>sign(),"Google subject mismatch");mock.other=false;
    mock.unverified=true;await Deny384(()=>sign(),"Firebase unverified email");mock.unverified=false;
    mock.audience="other";await Deny384(()=>sign(),"Firebase project mismatch");mock.audience="demo-lumaki-public";
    Check384(await sign()&&client.Binding=="UserA","verified Firebase lookup mock");
    mock.challenge=true;Check384(!await sign()&&client.Challenge,"Google TOTP challenge mock");
    await Deny384(()=>Task.FromResult(client.Binding),"no binding before MFA");
    Check384(await client.FinishLogin("123456")&&client.Binding=="UserA","Firebase TOTP finalize mock");
   }
  }
 }
}

