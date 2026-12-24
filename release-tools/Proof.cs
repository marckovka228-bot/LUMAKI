// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Net.Http;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Web.Script.Serialization;
class Stub:HttpMessageHandler{
 public int sends,creates,mailStatus=200;
 public string mailError="";
 public bool disconnected;
 public string address="fixture@example.invalid";
 public string uid="A";
 public bool mfa; public bool offline,verified=true;
 public Dictionary<string,string> store=new Dictionary<string,string>();
 public string invalid40="";public bool disabled40;
 string Token40(bool factor,bool v){
  long now=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
  var claims=new{aud=invalid40=="aud"?"foreign":"demo-lumaki-public",iss=invalid40=="issuer"?"https://securetoken.google.com/foreign":"https://securetoken.google.com/demo-lumaki-public",sub=invalid40=="uid"?"Other":uid,email=invalid40=="mail"?"Other@example.invalid":uid+"@example.invalid",email_verified=invalid40=="verified"?!v:v,iat=now,exp=invalid40=="expired"?now-1:now+3600,auth_time=now-60,firebase=new{sign_in_provider=invalid40=="provider"?"anonymous":"password",sign_in_second_factor=factor&&invalid40!="factor"?"totp":null}};
  return "fixture."+Cloud38.Encode384(System.Text.Encoding.UTF8.GetBytes(new JavaScriptSerializer().Serialize(claims)))+".fixture";
 }
 bool TokenOwner40(string token){
  try{var p=token.Split('.')[1].Replace('-','+').Replace('_','/');p=p.PadRight((p.Length+3)/4*4,'=');var c=new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(p)));return (string)c["sub"]==uid;}
  catch{return false;}
 }
 protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage r,CancellationToken t){
 if(offline)throw new HttpRequestException();
 var path=r.RequestUri.AbsolutePath;var j=new JavaScriptSerializer();
 string request=r.Content==null?"":await r.Content.ReadAsStringAsync();
 if(path.EndsWith("signUp")){
  creates++;if(creates>1)return Reply(400,j.Serialize(new{error=new{message="EMAIL_EXISTS"}}));
  return Reply(200,j.Serialize(new{localId=uid,idToken=Token40(false,false),email=address}));
 }
 if(path.EndsWith("sendOobCode")){if(request.Contains("PASSWORD_RESET"))return Reply(200,j.Serialize(new{email=uid+"@example.invalid"}));
  sends++;if(disconnected)throw new HttpRequestException();
  if(!request.Contains("VERIFY_EMAIL")||!request.Contains("idToken"))return Reply(400,"{}");
  if(mailError=="bad-json")return Reply(200,"not-json");
  return mailStatus==200?Reply(200,j.Serialize(new{email=address})):Reply(mailStatus,j.Serialize(new{error=new{message=mailError}}));
 }
 if(path.EndsWith("mfaSignIn:finalize"))return request.Contains("123456")?Reply(200,j.Serialize(new{idToken=Token40(true,verified)})):Reply(400,"{}");
 if(path.EndsWith("mfaEnrollment:start"))return Reply(200,j.Serialize(new{totpSessionInfo=new{sharedSecretKey=new string('A',32),verificationCodeLength=6,periodSec=30,hashingAlgorithm="SHA1",sessionInfo="mock"}}));
 if(path.EndsWith("mfaEnrollment:finalize"))return request.Contains("123456")?Reply(200,j.Serialize(new{idToken=uid})):Reply(400,"{}");
 if(path.EndsWith("signInWithPassword")){
 if(mfa)return Reply(200,j.Serialize(new{mfaPendingCredential="mock",mfaInfo=new[]{new{mfaEnrollmentId="factor",totpInfo=new{}}}}));
 if(!request.Contains("synthetic-success"))return Reply(400,"{}");
 return Reply(200,j.Serialize(new{localId=uid,idToken=Token40(false,verified)}));}
 if(path.EndsWith("lookup"))return Reply(200,j.Serialize(new{users=new[]{new{localId=uid,email=uid+"@example.invalid",emailVerified=verified,disabled=disabled40,validSince=invalid40=="revoked"?"3000000000":"1",mfaInfo=mfa?new[]{new{mfaEnrollmentId="factor",totpInfo=new{}}}:null}}}));
 if(!verified||!path.Contains("/users/"+uid+"/")||!TokenOwner40(r.Headers.Authorization.Parameter))return Reply(403,"{}");
 if(r.Method==HttpMethod.Get)return store.ContainsKey(path)?Reply(200,store[path]):Reply(404,"{}");
 var d=j.Deserialize<Cloud38.Document>(request);
 int prev=store.ContainsKey(path)?Convert.ToInt32(j.Deserialize<Cloud38.Document>(store[path]).fields["revision"]["integerValue"]):0;
 if(Convert.ToInt32(d.fields["base"]["integerValue"])!=prev)return Reply(409,"{}");
 store[path]=request;return Reply(200,request);
 }
 static HttpResponseMessage Reply(int n,string s){return new HttpResponseMessage((HttpStatusCode)n){Content=new StringContent(s)};}
}
class Proof{
 static void OK(bool result,string msg){if(!result)throw new Exception(msg);Console.WriteLine("PASS "+msg);}
 static async Task Reject(Func<Task> action,string test){try{await action();}catch{OK(true,test);return;}throw new Exception(test);}
 static int Main(){Run().GetAwaiter().GetResult();return 0;}
 static async Task Run(){await Cloud38.Proof384();
 var sm=new Stub{uid="Mail",address="Mail@example.invalid",verified=false};
 using(var m=new Cloud38(Guid.NewGuid(),"AIza"+new string('X',35),sm)){
  const string secret="synthetic-success";
  OK(!await m.Login(sm.address,secret,true,null)&&sm.sends==1&&sm.creates==1&&m.MailState383.Contains("принял запрос"),"one VERIFY_EMAIL on registration");
  await Reject(()=>Task.FromResult(m.Binding),"no cloud access on signup");
  await m.SendVerificationOnClick();OK(sm.sends==1&&m.Wait383>0&&m.Wait383<=60,"resend cooldown");
  await m.Login(sm.address,secret,false,null);OK(sm.sends==1&&m.MailState383==null&&m.Wait383>0,"login never sends and cooldown survives login");
  m.Expire383();await m.SendVerificationOnClick();OK(sm.sends==2,"manual after expiry");
  await Reject(()=>m.Login(sm.address,secret,true,null),"duplicate refused");OK(sm.sends==2,"no send on duplicate");
  sm.verified=true;await m.Login(sm.address,secret,false,null);await Reject(()=>m.SendVerificationOnClick(),"verified cannot resend");
 }
 foreach(string scenario in new[]{"QUOTA_EXCEEDED","TOO_MANY_ATTEMPTS_TRY_LATER","offline","server","bad-json","INVALID_ID_TOKEN"}){
  var st=new Stub{uid=Guid.NewGuid().ToString("N"),mailStatus=scenario=="server"?503:400,mailError=scenario,disconnected=scenario=="offline",verified=false};
  st.address=st.uid+"@example.invalid";
  using(var m=new Cloud38(Guid.NewGuid(),"AIza"+new string('X',35),st)){
   await m.Login(st.address,"synthetic-success",true,null);
   OK(st.sends==1&&st.creates==1&&m.MailState383.Contains("не подтверждена")&&!m.MailState383.Contains("принял запрос")&&m.Wait383>0,"unconfirmed "+scenario);
   st.mailStatus=200;st.disconnected=false;st.mailError="";m.Expire383();
   await m.SendVerificationOnClick();OK(st.creates==1&&st.sends==2&&m.MailState383.Contains("принял запрос"),"retry without signup "+scenario);
  }
 }
 var s=new Stub();string fake="AIza"+new string('A',35),pw="synthetic-success",email="A@example.invalid";
 var foo=new Cloud38.Bookmark{name="А",url="https://example.invalid/one",folder="Работа / Статьи"};
 var bar=new Cloud38.Bookmark{name="Б",url=foo.url,folder="Дом"};
 var alt=new Cloud38.Bookmark{name="В",url=foo.url,folder=foo.folder};int conflicts;
 OK(Sync382.Combine(new[]{foo,bar},new[]{foo,alt},out conflicts).Count==2&&conflicts==1,"nested folders and title conflict");
 OK(!Sync382.Eligible(new Cloud38.Bookmark{name="X",url=foo.url+"?token=fixture"})&&!Sync382.Eligible(new Cloud38.Bookmark{name="Y",url="file:///C:/test"}),"sensitive URLs rejected");
 var dir=System.IO.Directory.CreateDirectory("Floors-"+Guid.NewGuid().ToString("N")).FullName;
 Sync382.Floor(dir,"A","bookmarks",3);OK(Sync382.Floor(dir,"A","bookmarks")==3,"revision persisted");
 await Reject(()=>Task.FromResult(Sync382.Floor(dir,"B","bookmarks")),"cross UID floor");
 await Reject(()=>Task.FromResult(Sync382.Floor(dir,"A","bookmarks",2)),"revision replay");
 var a=new Cloud38(Guid.NewGuid(),fake,s);var b=new Cloud38(Guid.NewGuid(),fake,s);
 var k=Cloud38.NewRecovery();
 await Reject(()=>a.Login(email,"incorrect-fixture",false,null),"wrong login");
  foreach(string invalid in new[]{"aud","issuer","uid","mail","verified","expired","provider","revoked"}){
   s.invalid40=invalid;await Reject(()=>a.Login(email,pw,false,null),"initial claims reject "+invalid);
   await Reject(()=>Task.FromResult(a.Binding),"no session after rejected login "+invalid);
  }s.invalid40="";
  s.disabled40=true;await Reject(()=>a.Login(email,pw,false,null),"disabled account rejected");s.disabled40=false;
 await Reject(()=>a.Login("C@example.invalid",pw,false,null),"different email");
 await Reject(()=>a.Login(email,"tooShort",true,null),"registration length");
 s.verified=false;OK(!await a.Login(email,pw,false,null),"unverified");
 await Reject(()=>a.Unlock(k,true),"unverified vault denied");
 s.verified=true;await a.Login(email,pw,false,"A");await a.Unlock(k,true);
 var p=new Cloud38.Payload{bookmarks=new List<Cloud38.Bookmark>{new Cloud38.Bookmark{name="synthetic-title",url="https://example.invalid/one",folder="F"}}};
 await a.Save("bookmarks",p,0,false);await a.Save("settings",new Cloud38.Payload{compact=true,clock=false,focusAddress=true,bar=2,rail=true},0,false);
 await Reject(()=>a.Save("settings",new Cloud38.Payload{compact=true,clock=true,focusAddress=true,rail=false,bar=9},1,false),"invalid toolbar setting");
 await Reject(()=>a.Save("history",p,0,false),"history disabled");
 await Reject(()=>a.Save("passwords",p,0,false),"passwords disabled");
 foreach(var doc in s.store.Values)if(doc.Contains("synthetic-title")||doc.Contains("example.invalid"))throw new Exception();
 OK(s.store.Count==3,"encrypted store");
 await b.Login(email,pw,false,"A");await Reject(()=>b.Unlock(Cloud38.NewRecovery(),false),"wrong recovery");
 await b.Unlock(k,false);
 OK((await b.Load("bookmarks",0)).Item2.bookmarks[0].name=="synthetic-title"&&(await b.Load("settings",1)).Item2.compact==true,"second profile decrypts");
 var settings=(await b.Load("settings",1)).Item2;OK(settings.rail==true&&settings.clock==false&&settings.focusAddress==true&&settings.bar==2,"full settings roundtrip");
 s.offline=true;await Reject(()=>b.Load("settings",1),"offline");s.offline=false;
 await a.Save("bookmarks",null,1,true);await Reject(()=>b.Save("bookmarks",p,1,false),"stale write");
 OK((await b.Load("bookmarks",1)).Item2==null,"tombstone");
 await Reject(()=>b.Load("settings",2),"stale read");
 string path="/v1/projects/demo-lumaki-public/databases/(default)/documents/users/A/items/settings";
 var d=new JavaScriptSerializer();var obj=d.Deserialize<Cloud38.Document>(s.store[path]);
 var orig=s.store[path];obj.fields["deleted"]["booleanValue"]=true;s.store[path]=d.Serialize(obj);
 await Reject(()=>b.Load("settings",0),"changed metadata");
 s.store[path]=orig;
 s.uid="B";await Reject(()=>a.Load("settings",1),"cross uid access refused");
 await Reject(()=>b.Login("B@example.invalid",pw,false,"A"),"bound profile mismatch");
 await b.Login("B@example.invalid",pw,false,null);
 s.store[path.Replace("/A/","/B/")]=orig;
 await b.Unlock(k,true);
 await Reject(()=>b.Load("settings",1),"copied document rejected");
 b.Logout();await Reject(()=>b.Load("settings",1),"logout");
 s.uid="A";await b.Login(email,pw,false,"A");OK((await b.BeginFactor()).Length==32,"enroll start");
 await Reject(()=>b.Enroll("000000"),"incorrect enrollment");await b.BeginFactor();await b.Enroll("123456");
 await Reject(()=>b.Load("bookmarks",1),"reauth after enrollment");
 s.mfa=true;OK(!await b.Login(email,pw,false,"A")&&b.Challenge,"challenge");await Reject(()=>b.Unlock(k,false),"no access before MFA");await Reject(()=>b.FinishLogin("000000"),"invalid MFA");
 s.invalid40="factor";await b.Login(email,pw,false,"A");await Reject(()=>b.FinishLogin("123456"),"MFA token without factor rejected");
  s.invalid40="uid";await b.Login(email,pw,false,"A");await Reject(()=>b.FinishLogin("123456"),"MFA foreign subject rejected");
  s.invalid40="";await b.Login(email,pw,false,"A");OK(await b.FinishLogin("123456"),"MFA accepted mock");
 await Reject(()=>b.FinishLogin("123456"),"challenge consumed");
  OK(b.HasFactor386,"TOTP active after challenge");
 await Reject(()=>b.BeginFactor(),"no duplicate enrollment");
 b.Logout();s.mfa=false;s.verified=true;
 OK(await b.Login(email,pw,false,"A")&&!b.HasFactor386,"password alone for unenrolled user");
 await Reject(()=>b.ResetPassword386("other@example.invalid"),"reset bound to address");
 await b.ResetPassword386(email);OK(true,"reset mock current address");
 await b.BeginFactor();b.Logout();await Reject(()=>b.Enroll("123456"),"enrollment cancelled on logout");
 await b.Login(email,pw,false,"A");OK(!b.HasFactor386&&(await b.BeginFactor()).Length==32,"reopen optional enrollment");
 Console.WriteLine("DONE");
 }
}




