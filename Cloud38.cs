// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Web.Script.Serialization;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;
using Windows.Security.Cryptography;
using Windows.Security.Cryptography.Core;
using Windows.Storage.Streams;

internal sealed partial class Cloud38:IDisposable {
 const string Auth="https://identitytoolkit.googleapis.com/v1/accounts:";
 const string Root="https://firestore.googleapis.com/v1/projects/demo-lumaki-public/databases/(default)/documents/users/";
 readonly HttpClient http;
 readonly string api;
 readonly Guid profile;
 string uid;
 byte[] ticket,secret;
 bool verified;
 int generation;
 DateTime until,retry;
 static readonly UTF8Encoding utf=new UTF8Encoding(false,true);
 static JavaScriptSerializer Json(){return new JavaScriptSerializer{MaxJsonLength=300000,RecursionLimit=12};}
 static void Require(bool ok){if(!ok)throw new InvalidOperationException("Denied");}
 static void Wipe(byte[] b){if(b!=null)Array.Clear(b,0,b.Length);}
 static byte[] R(int n){var b=new byte[n];using(var rng=RandomNumberGenerator.Create())rng.GetBytes(b);return b;}
 static IBuffer Buf(byte[] b){return CryptographicBuffer.CreateFromByteArray(b);}
 static byte[] Raw(IBuffer b){byte[] r;CryptographicBuffer.CopyToByteArray(b,out r);return r;}
 static CryptographicKey K(byte[] k){Require(k.Length==32);return SymmetricKeyAlgorithmProvider.OpenAlgorithm(SymmetricAlgorithmNames.AesGcm).CreateSymmetricKey(Buf(k));}
 byte[] Entropy(){return utf.GetBytes("demo-lumaki-public/"+profile.ToString("N")+"/"+uid);}
 byte[] Protect(byte[] data){return ProtectedData.Protect(data,Entropy(),DataProtectionScope.CurrentUser);}
 byte[] Reveal(byte[] data){return ProtectedData.Unprotect(data,Entropy(),DataProtectionScope.CurrentUser);}
 internal Cloud38(Guid id,string publicApiKey):this(id,publicApiKey,new HttpClientHandler{AllowAutoRedirect=false,UseCookies=false,UseDefaultCredentials=false,SslProtocols=System.Security.Authentication.SslProtocols.Tls12}){}
#if PROOF || QA38
 internal
#else
 private
#endif
 Cloud38(Guid id,string key,HttpMessageHandler handler){
  #if !PROOF && !QA38
  Require(OnlineConfiguredOpen);
#endif
  Require(id!=Guid.Empty && Regex.IsMatch(key??"",@"\AAIza[A-Za-z0-9_-]{35}\z"));
  profile=id;api=key;http=new HttpClient(handler){Timeout=TimeSpan.FromSeconds(15),MaxResponseContentBufferSize=300000};
 }
 internal static readonly bool OnlineConfiguredOpen=false;internal static readonly bool StoreEnabled386=false;internal bool HasFactor386{get;private set;}internal bool Active386{get{return verified&&ticket!=null&&DateTime.UtcNow<until;}} public void Logout(){limit=DateTime.MinValue;Restored390=false;Wipe(renewal390);renewal390=null;HasFactor386=false;generation++;Reset385();GoogleEmail384=googleSub384=null;MailState383=null;pending=enrollment=mail=expected=session=null;Wipe(secret);Wipe(ticket);secret=ticket=null;uid=null;verified=false;}
 public void Dispose(){Logout();http.Dispose();}
 string Token(bool needsVerified){
  Require(ticket!=null && (!needsVerified||verified) && DateTime.UtcNow<until);
  var b=Reveal(ticket);try{return utf.GetString(b);}finally{Wipe(b);}
 }
 async Task<T> Call<T>(string path,object body,string method="POST",bool db=false) {
#if !PROOF && !QA38
  // Shipping sync must remain closed until staging and rules are approved.
  Require(!db || StoreEnabled386);
#endif
  Require(DateTime.UtcNow>=retry);
  int g=generation;
  string url=db?Root+uid+"/items/"+path:(path.StartsWith("v2/")?"https://identitytoolkit.googleapis.com/":Auth)+path+"?key="+api;
  using(var req=new HttpRequestMessage(new HttpMethod(method),url)){
   if(db)req.Headers.Authorization=new AuthenticationHeaderValue("Bearer",Token(true));
   if(body!=null)req.Content=new StringContent(Json().Serialize(body),utf,"application/json");
   HttpResponseMessage response;
   try{response=await http.SendAsync(req);}catch{throw new InvalidOperationException("Offline");}
   using(response){
    Require(g==generation);
    int status=(int)response.StatusCode;
    if(!db&&status!=200&&path=="signInWithIdp"){
     string message="";
     try{message=Json().Deserialize<Failure383>(await response.Content.ReadAsStringAsync()).error.message.Split(' ',':')[0];}catch{}
     if(message=="EMAIL_EXISTS"||message=="ACCOUNT_EXISTS_WITH_DIFFERENT_CREDENTIAL"||message=="FEDERATED_USER_ID_ALREADY_LINKED"||message=="USER_NOT_FOUND")throw new InvalidOperationException("Collision384");
     throw new InvalidOperationException("Denied384");
    }
    if(!db&&status!=200&&(path=="signInWithPassword"||path=="lookup"||path=="v2/accounts/mfaSignIn:finalize"))throw new InvalidOperationException(Reason388(status,await response.Content.ReadAsStringAsync(),path=="lookup",path.StartsWith("v2/")));
    if(!db&&status!=200&&(path=="signUp"||path=="signInWithPassword"||path=="sendOobCode"))throw new InvalidOperationException(ErrorCode383(await response.Content.ReadAsStringAsync(),status));
    if(status==429 || status>=500){retry=DateTime.UtcNow.AddMinutes(2);throw new InvalidOperationException("Retry later");}
    if(status==401||status==403){Logout();throw new InvalidOperationException("Access denied or stale revision");}
    if(db&&status==404&&method=="GET")return default(T);
    if(status==409||status==412)throw new InvalidOperationException("Conflict");
    Require(status==200);
    var s=await response.Content.ReadAsStringAsync();Require(g==generation);
    try{return Json().Deserialize<T>(s);}catch{throw new InvalidOperationException("Invalid response");}
   }
  }
 }

 byte[] renewal390;
 internal bool Restored390;
 internal bool Fresh390{get{return Active386&&!Restored390&&DateTime.UtcNow<limit;}}
 internal byte[] Take390(){var b=renewal390;renewal390=null;return b;}
 sealed class Rotation390{public string access_token,id_token,user_id,refresh_token,project_id;}
 sealed class Invalid390:Exception{}
 static void Check390(bool ok){if(!ok)throw new Invalid390();}
 internal async Task<string> Restore390(byte[] refresh,string expectedUid,bool second){
  Logout();int g=generation;
  try{
   Rotation390 reply;
   using(var request=new HttpRequestMessage(HttpMethod.Post,"https://securetoken.googleapis.com/v1/token?key="+api)){
    request.Content=new FormUrlEncodedContent(new Dictionary<string,string>{{"grant_type","refresh_token"},{"refresh_token",utf.GetString(refresh)}});
    using(var response=await http.SendAsync(request)){
     Require(generation==g);
     string json=await response.Content.ReadAsStringAsync();
     if((int)response.StatusCode!=200){
      string tag="";
      try{tag=Json().Deserialize<Failure383>(json).error.message.Split(' ',':')[0];}catch{}
      if((int)response.StatusCode==400|| (int)response.StatusCode==401){
       switch(tag){case "USER_DISABLED":case "INVALID_REFRESH_TOKEN":case "TOKEN_EXPIRED":case "USER_NOT_FOUND":case "INVALID_GRANT":case "invalid_grant":case "PROJECT_NUMBER_MISMATCH":case "INVALID_ID_TOKEN":throw new Invalid390();}
      }
      throw new InvalidOperationException();
     }
     reply=Json().Deserialize<Rotation390>(json);
    }
   }
   Require(generation==g);
   Check390(reply!=null&&reply.user_id==expectedUid&&(reply.project_id=="000000000000"||reply.project_id==Project384)&&!String.IsNullOrWhiteSpace(reply.refresh_token)&&reply.refresh_token.Length<=16384);
   string token=reply.id_token??reply.access_token;
   Check390(!String.IsNullOrEmpty(token)&&token.Split('.').Length==3);
   var claims=Json().Deserialize<Claims384>(utf.GetString(Decode384(token.Split('.')[1])));
   var now=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
   Check390(claims!=null&&claims.aud==Project384&&claims.iss=="https://securetoken.google.com/"+Project384&&claims.sub==expectedUid&&claims.email_verified&&!String.IsNullOrEmpty(claims.email)&&claims.exp>now+60&&claims.iat<=now+120&&claims.iat>now-3600&&claims.firebase!=null&&claims.firebase.sign_in_provider=="password");
   bool factor=claims.firebase.sign_in_second_factor=="totp";
   Check390(factor==second&&(second||String.IsNullOrEmpty(claims.firebase.sign_in_second_factor)));
   // The token comes only from Secure Token over TLS. Firebase validates it via lookup before use.
   Result result;
   try{result=await Call<Result>("lookup",new{idToken=token});}
   catch(InvalidOperationException e){if(e.Message=="Revoked390")throw new Invalid390();throw;}
   Require(generation==g);
   Check390(result!=null&&result.users!=null&&result.users.Length==1);
   var a=result.users[0];
   Check390(a!=null&&!a.disabled&&a.emailVerified&&a.localId==expectedUid&&String.Equals(a.email,claims.email,StringComparison.OrdinalIgnoreCase));
   Check390(second?(a.mfaInfo!=null&&a.mfaInfo.Any(f=>f!=null&&f.totpInfo!=null&&!String.IsNullOrEmpty(f.mfaEnrollmentId))):(a.mfaInfo==null||a.mfaInfo.Length==0));
   long valid;if(!String.IsNullOrEmpty(a.validSince))Check390(long.TryParse(a.validSince,out valid)&&claims.auth_time>=valid);
   try{CurrentAccount40(a,Claims40(token,expectedUid,claims.email,"password",second,true),second);}catch(Exception){throw new Invalid390();}
   uid=expectedUid;HasFactor386=second;Restored390=true;limit=DateTime.MinValue;
   until=DateTime.UtcNow.AddSeconds(Math.Min(2700,claims.exp-now-30));
   var b=utf.GetBytes(token);try{ticket=Protect(b);}finally{Wipe(b);}
   renewal390=utf.GetBytes(reply.refresh_token);verified=true;return a.email;
  }catch(Invalid390){return null;}
 }

 sealed class Account {public string refreshToken,validSince;public string providerId,pendingToken;public bool needConfirmation;public Provider384[] providerUserInfo;public string localId,email,idToken,mfaPendingCredential;public Factor[] mfaInfo;public bool emailVerified,disabled;}
 sealed class Result {public Account[] users;}
 internal string Stage388 {get;private set;}
 internal static string Normalize388(string text){return (text??"").Trim().ToLowerInvariant();}
 internal static string Reason388(int status,string raw,bool lookup,bool mfa){
  string tag="";
  try{tag=Json().Deserialize<Failure383>(raw).error.message.Split(' ',':')[0];}catch{}
  if(status==429||tag=="TOO_MANY_ATTEMPTS_TRY_LATER"||tag=="QUOTA_EXCEEDED")return "A3882";
  if(status>=500)return "A3883";
  if(status==403||tag=="API_KEY_INVALID"||tag=="OPERATION_NOT_ALLOWED"||tag=="CONFIGURATION_NOT_FOUND"||tag=="PROJECT_NOT_FOUND")return "A3884";
  if(lookup&&(tag=="USER_DISABLED"||tag=="USER_NOT_FOUND"||tag=="INVALID_ID_TOKEN"||tag=="TOKEN_EXPIRED"))return "Revoked390";if(lookup)return "A3885";
  if(mfa||tag=="MFA_REQUIRED"||tag=="SECOND_FACTOR_REQUIRED")return "A3886";
  switch(tag){
   case "INVALID_LOGIN_CREDENTIALS":case "INVALID_PASSWORD":case "EMAIL_NOT_FOUND":case "INVALID_EMAIL":
   case "USER_NOT_FOUND":case "USER_DISABLED":case "MISSING_PASSWORD":case "MISSING_EMAIL":return "A3881";
   default:return "A3889";
  }
 }
 internal string Explain388(Exception e){
  switch(e.Message){
   case "Offline":return "A3880 • Нет ответа от Firebase. Проверьте подключение и повторите вход.";
   case "A3881":return "A3881 • Проверьте почту и пароль. После сброса используйте новый пароль.";
   case "A3882":return "A3882 • Слишком много запросов. Попробуйте позже.";
   case "A3883":return "A3883 • Сервис входа временно недоступен. Повторите позже.";
   case "A3884":return "A3884 • Проверьте настройки доступа приложения к Firebase.";
   case "A3885":return "A3885 • Не удалось подтвердить данные сеанса. Войдите заново.";
   case "A3886":return "A3886 • Второй фактор не подтверждён. Повторите вход и введите свежий код.";
   case "A3887":return "A3887 • Профиль связан с другим аккаунтом. Выберите отдельный профиль.";
   case "A3888":return "A3888 • Не удалось открыть локальные данные аккаунта. Проверьте доступ к профилю.";
   case "A3889":return "A3889 • Firebase отклонил запрос входа. Повторите позже.";
   default:return (Stage388??"A3890")+" • Не удалось завершить вход. Повторите попытку.";
  }
 }

 public async Task<bool> Login(string email,string password,bool register,string boundUid){
  Logout();int g=generation;Stage388="A3890";email=Normalize388(email);
  Require(!String.IsNullOrEmpty(email)&&email.Length<=254&&email.Trim()==email&&password!=null&&password.Length>=(register?15:1)&&password.Length<=4096);
  Require(!register||boundUid==null);var auth=await Call<Account>(register?"signUp":"signInWithPassword",new{email,password,returnSecureToken=true});
  Require(generation==g);limit=DateTime.UtcNow.AddMinutes(4);
  if(register)return await Created383(auth,email,boundUid,g);if(!register&&!String.IsNullOrEmpty(auth.mfaPendingCredential)){
   Stage388="A3886";var factor=(auth.mfaInfo??new Factor[0]).First(x=>x.totpInfo!=null&&!String.IsNullOrEmpty(x.mfaEnrollmentId));
   enrollment=factor.mfaEnrollmentId;mail=email;expected=boundUid;pending=auth.mfaPendingCredential;return false;
  }
  return await Accept(auth,email,boundUid,register,g,false);
 }

 sealed class Factor {public string mfaEnrollmentId;public object totpInfo;}
 sealed class Start {public Info totpSessionInfo;}
 sealed class Info {public string sharedSecretKey,sessionInfo,hashingAlgorithm;public int verificationCodeLength,periodSec;}
 string pending,enrollment,mail,expected,session;
 DateTime limit;
 public bool Challenge {get{return pending!=null;}}
 static bool ValidCode(string s){return Regex.IsMatch(s??"",@"\A[0-9]{6}\z");}
 public async Task<bool> FinishLogin(string code){
  Stage388="A3886";Require(Challenge&&ValidCode(code)&&DateTime.UtcNow<limit);
  int g=generation;string address=mail,bound=expected;
  var request=new{mfaPendingCredential=pending,mfaEnrollmentId=enrollment,totpVerificationInfo=new{verificationCode=code}};
  pending=null;
  var result=await Call<Account>("v2/accounts/mfaSignIn:finalize",request);
  return await Accept(result,address,bound,false,g,true);
 }

 // Anonymous, no ID token, no user-controlled redirect or action URL.
 internal enum Reset387 { Invalid, Neutral, Wait, Network, Limit, Failed }
 static readonly object resetGate387=new object();
 static long next387;
 internal static int Seconds387(){
  lock(resetGate387)return (int)Math.Max(0,Math.Ceiling((next387-System.Diagnostics.Stopwatch.GetTimestamp())/(double)System.Diagnostics.Stopwatch.Frequency));
 }
 internal static bool Valid387(string addr){
  if(String.IsNullOrEmpty(addr)||addr.Length>254||addr.Any(c=>Char.IsWhiteSpace(c)||Char.IsControl(c)))return false;
  var parts=addr.Split('@');
  if(parts.Length!=2||parts[0].Length>64||parts[0].StartsWith(".")||parts[0].EndsWith(".")||parts[0].Contains("..")||!Regex.IsMatch(parts[0],@"\A[A-Za-z0-9.!#$%&'*+/=?^_`{|}~-]+\z"))return false;
  var labels=parts[1].Split('.');
  return labels.Length>=2&&labels.All(x=>Regex.IsMatch(x,@"\A[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?\z"));
 }
#if QA38
 internal static void Expire387(){lock(resetGate387)next387=0;}
#endif
 internal async Task<Reset387> Recover387(string addr){
  if(!Valid387(addr))return Reset387.Invalid;
  lock(resetGate387){
   if(Seconds387()>0)return Reset387.Wait;
   next387=System.Diagnostics.Stopwatch.GetTimestamp()+60L*System.Diagnostics.Stopwatch.Frequency;
  }
  try{
   using(var req=new HttpRequestMessage(HttpMethod.Post,Auth+"sendOobCode?key="+api)){
    req.Content=new StringContent(Json().Serialize(new{requestType="PASSWORD_RESET",email=addr}),utf,"application/json");
    using(var res=await http.SendAsync(req)){
     int status=(int)res.StatusCode;
     if(status==200)return Reset387.Neutral;
     string code="";
     if(status==400)try{code=Json().Deserialize<Failure383>(await res.Content.ReadAsStringAsync()).error.message.Split(' ',':')[0];}catch{}
     if(status==429||code=="TOO_MANY_ATTEMPTS_TRY_LATER"||code=="QUOTA_EXCEEDED"){
      lock(resetGate387)next387=System.Diagnostics.Stopwatch.GetTimestamp()+120L*System.Diagnostics.Stopwatch.Frequency;
      return Reset387.Limit;
     }
     if(status==400&&code!="OPERATION_NOT_ALLOWED"&&code!="API_KEY_INVALID"&&code!="CONFIGURATION_NOT_FOUND")return Reset387.Neutral;
     return Reset387.Failed;
    }
   }
  }catch(OperationCanceledException){return Reset387.Network;}catch(HttpRequestException){return Reset387.Network;}catch{return Reset387.Failed;}
 }

 internal async Task ResetPassword386(string address){
  Require(Fresh390&&GoogleEmail384==null);
  var info=await FreshAccount40();
  Require(String.Equals(info.email,address,StringComparison.OrdinalIgnoreCase));
  await Call<Account>("sendOobCode",new{requestType="PASSWORD_RESET",email=info.email});
 }
 public async Task<string> BeginFactor(){
  Require(!HasFactor386);
  Require(Fresh390&&verified);await FreshAccount40();
  var r=await Call<Start>("v2/accounts/mfaEnrollment:start",new{idToken=Token(true),totpEnrollmentInfo=new Dictionary<string,string>()});
  var t=r.totpSessionInfo;
  Require(t!=null&&t.verificationCodeLength==6&&t.periodSec==30&&t.hashingAlgorithm=="SHA1"&&Regex.IsMatch(t.sharedSecretKey??"",@"\A[A-Z2-7]{16,128}\z")&&!String.IsNullOrEmpty(t.sessionInfo));
  session=t.sessionInfo;
  return t.sharedSecretKey;
 }
 public async Task Enroll(string code){
  Require(ValidCode(code)&&session!=null&&Fresh390);await FreshAccount40();
  var req=new{idToken=Token(true),displayName="LUMAKI",totpVerificationInfo=new{sessionInfo=session,verificationCode=code}};
  session=null;
  var result=await Call<Account>("v2/accounts/mfaEnrollment:finalize",req);
  Logout();Require(!String.IsNullOrEmpty(result.idToken));
 }

 // Tokens come from Firebase TLS responses; accounts:lookup is authoritative.
 // This parser is a consistency check, not an independent JWT signature verifier.
 static Claims384 Claims40(string token,string id,string address,string provider,bool second,bool emailVerified){
  Require(!String.IsNullOrEmpty(token)&&token.Length<=16384);
  var p=token.Split('.');Require(p.Length==3&&p.All(x=>x.Length>0));
  var c=Json().Deserialize<Claims384>(utf.GetString(Decode384(p[1])));
  long now=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
  Require(c!=null&&c.aud==Project384&&c.iss=="https://securetoken.google.com/"+Project384&&
   c.sub==id&&Regex.IsMatch(id??"", @"\A[A-Za-z0-9_-]{1,128}\z")&&String.Equals(c.email,address,StringComparison.OrdinalIgnoreCase)&&c.email_verified==emailVerified&&
   c.exp>now+60&&c.iat>now-3600&&c.iat<=now+120&&c.exp>c.iat&&c.exp-c.iat<=7200&&
   c.auth_time>0&&c.auth_time<=c.iat+120&&c.firebase!=null&&c.firebase.sign_in_provider==provider);
  Require(second?c.firebase.sign_in_second_factor=="totp":String.IsNullOrEmpty(c.firebase.sign_in_second_factor));
  return c;
 }
 static void CurrentAccount40(Account a,Claims384 c,bool second){
  Require(a!=null&&!a.disabled&&a.localId==c.sub&&a.emailVerified==c.email_verified&&String.Equals(a.email,c.email,StringComparison.OrdinalIgnoreCase));
  Require(second?(a.mfaInfo!=null&&a.mfaInfo.Any(f=>f!=null&&f.totpInfo!=null&&!String.IsNullOrEmpty(f.mfaEnrollmentId))):(a.mfaInfo==null||a.mfaInfo.Length==0));
  long valid;
  if(!String.IsNullOrEmpty(a.validSince))Require(long.TryParse(a.validSince,out valid)&&valid>=0&&c.auth_time>=valid);
 }
 async Task<Account> FreshAccount40(){
  Require(Fresh390);
  var token=Token(true);int g=generation;
  var result=await Call<Result>("lookup",new{idToken=token});
  Require(g==generation&&result!=null&&result.users!=null&&result.users.Length==1);
  var a=result.users[0];Require(a!=null&&!String.IsNullOrEmpty(a.email));
  var claims=Claims40(token,uid,a.email,GoogleEmail384==null?"password":"google.com",HasFactor386,true);
  CurrentAccount40(a,claims,HasFactor386);return a;
 }
 async Task<bool> Accept(Account auth,string email,string boundUid,bool register,int g,bool second){
  Require(auth!=null&&!String.IsNullOrEmpty(auth.idToken));
  Stage388="A3885";var data=await Call<Result>("lookup",new{idToken=auth.idToken});
  Require(g==generation&&data!=null&&data.users!=null&&data.users.Length==1);var a=data.users[0];Require(a!=null);
  if(boundUid!=null&&boundUid!=a.localId)throw new InvalidOperationException("A3887");
  // MFA finalize REST may omit localId; its token subject must still match lookup.
  Require((second&&String.IsNullOrEmpty(auth.localId))||auth.localId==a.localId);
  var claims=Claims40(auth.idToken,a.localId,email,googleSub384==null?"password":"google.com",second,a.emailVerified);
  CurrentAccount40(a,claims,second);
  if(googleSub384!=null){
   Require(a.emailVerified&&a.providerUserInfo!=null&&a.providerUserInfo.Any(p=>p.providerId=="google.com"&&p.rawId==googleSub384));
   FirebaseClaims384(auth.idToken,a.localId,email,second);
  }
  Stage388="A3888";HasFactor386=second;uid=a.localId;until=DateTime.UtcNow.AddSeconds(Math.Min(2700,claims.exp-DateTimeOffset.UtcNow.ToUnixTimeSeconds()-30));
  byte[] b=utf.GetBytes(auth.idToken);try{ticket=Protect(b);}finally{Wipe(b);}
  if(a.emailVerified&&!register&&googleSub384==null&&!String.IsNullOrWhiteSpace(auth.refreshToken))renewal390=utf.GetBytes(auth.refreshToken);return verified=a.emailVerified&&!register;
 }
 sealed class Failure383 {public Error383 error;}
 sealed class Error383 {public string message;}
 static string ErrorCode383(string raw,int status){
  string tag="";
  try{tag=Json().Deserialize<Failure383>(raw).error.message.Split(' ',':')[0];}catch{}
  if(status==429||tag=="TOO_MANY_ATTEMPTS_TRY_LATER"||tag=="QUOTA_EXCEEDED"||tag=="RESET_PASSWORD_EXCEED_LIMIT")return "Quota383";
  if(status>=500)return "Service383";
  switch(tag){
   case "EMAIL_EXISTS":return "Exists383";
   case "INVALID_EMAIL":case "MISSING_EMAIL":return "Address383";
   case "WEAK_PASSWORD":case "PASSWORD_DOES_NOT_MEET_REQUIREMENTS":return "Weak383";
   case "USER_NOT_FOUND":case "INVALID_ID_TOKEN":case "TOKEN_EXPIRED":case "USER_DISABLED":return "Session383";
   case "OPERATION_NOT_ALLOWED":case "CONFIGURATION_NOT_FOUND":return "Config383";
   default:return "Denied383";
  }
 }
 public static string Explain383(string reason){
  switch(reason){
   case "Offline":return "Нет ответа от Firebase. Проверьте подключение. Если регистрация уже прошла, войдите с тем же паролем.";
   case "Quota383":return "Firebase ограничил число запросов. Повторите позже.";
   case "Service383":return "Сервис временно недоступен. Повторите позже.";
   case "Exists383":return "Не удалось создать аккаунт. Попробуйте войти или восстановить доступ.";
   case "Weak383":return "Пароль не соответствует требованиям Firebase. Используйте от 15 символов.";
   case "Address383":return "Проверьте адрес электронной почты.";
   case "Session383":return "Сеанс недействителен. Войдите заново.";
   case "Config383":return "Эта операция недоступна в настройках Firebase.";
   default:return null;
  }
 }
 static readonly Dictionary<string,DateTime> pause383=new Dictionary<string,DateTime>();
 public string MailState383{get;private set;}
#if QA38
 internal void Preview383(){uid="local-ui-preview";lock(pause383)pause383[uid]=DateTime.UtcNow.AddSeconds(60);MailState383="Firebase принял запрос. Доставка письма пока не подтверждена.";}
#endif
 public int Wait383{get{lock(pause383){DateTime t;return uid!=null&&pause383.TryGetValue(uid,out t)?Math.Max(0,(int)Math.Ceiling((t-DateTime.UtcNow).TotalSeconds)):0;}}}
#if PROOF
 internal void Expire383(){lock(pause383)pause383.Remove(uid);}
#endif
 async Task<bool> Created383(Account auth,string email,string boundUid,int g){
  Require(g==generation&&boundUid==null&&!String.IsNullOrEmpty(auth.idToken)&&Regex.IsMatch(auth.localId??"",@"\A[A-Za-z0-9_-]{1,128}\z")&&String.Equals(auth.email,email,StringComparison.OrdinalIgnoreCase));
  var claims=Claims40(auth.idToken,auth.localId,email,"password",false,false); uid=auth.localId;verified=false;until=DateTime.UtcNow.AddSeconds(Math.Min(2700,claims.exp-DateTimeOffset.UtcNow.ToUnixTimeSeconds()-30));
  var bytes=utf.GetBytes(auth.idToken);try{ticket=Protect(bytes);}finally{Wipe(bytes);}
  await SendVerificationOnClick();Require(g==generation);
  return false;
 }
 public async Task SendVerificationOnClick(){
  Require(!verified&&uid!=null&&ticket!=null);
  if(DateTime.UtcNow>=until){MailState383=Explain383("Session383");return;}
  var g=generation;
  lock(pause383){
   if(Wait383>0){MailState383="Повторная отправка пока недоступна.";return;}
   foreach(var k in pause383.Where(x=>x.Value<=DateTime.UtcNow).Select(x=>x.Key).ToArray())pause383.Remove(k);
   pause383[uid]=DateTime.UtcNow.AddSeconds(60);
  }
  try{
   var answer=await Call<Account>("sendOobCode",new{requestType="VERIFY_EMAIL",idToken=Token(false)});
   Require(generation==g&&answer!=null&&!String.IsNullOrEmpty(answer.email));
   MailState383="Firebase принял запрос. Доставка письма пока не подтверждена.";
  }catch(Exception ex){
   Require(generation==g);
   MailState383="Аккаунт уже создан. Отправка не подтверждена. "+(Explain383(ex.Message)??"Повторите запрос или войдите заново.");
  }
 }
 public string Binding {get{Token(true);return uid;}}

 public class Document {public Dictionary<string,Dictionary<string,object>> fields;}
 static Dictionary<string,object> F(string type,object obj){return new Dictionary<string,object>{{type,obj}};}
 static string S(Document d,string n){return (string)d.fields[n]["stringValue"];}
 static int I(Document d,string n){return Int32.Parse((string)d.fields[n]["integerValue"],System.Globalization.CultureInfo.InvariantCulture);}
 IBuffer AAD(string id,int rev,bool deleted){return Buf(utf.GetBytes("demo-lumaki-public|1|"+uid+"|"+id+"|"+rev.ToString(System.Globalization.CultureInfo.InvariantCulture)+"|"+(deleted?"1":"0")));}
 async Task Write(string id,int previous,byte[] data,byte[] key,bool deleted){
  Require(previous>=0&&previous<Int32.MaxValue&&data.Length<=191984);
  int rev=previous+1;
  var nonce=R(12);
  var e=CryptographicEngine.EncryptAndAuthenticate(K(key),Buf(data),Buf(nonce),AAD(id,rev,deleted));
  var cipher=Raw(e.EncryptedData).Concat(Raw(e.AuthenticationTag)).ToArray();
  var doc=new Document{fields=new Dictionary<string,Dictionary<string,object>>{
   {"v",F("integerValue","1")},{"base",F("integerValue",previous.ToString())},{"revision",F("integerValue",rev.ToString())},
   {"nonce",F("stringValue",Convert.ToBase64String(nonce))},{"ciphertext",F("stringValue",Convert.ToBase64String(cipher))},{"deleted",F("booleanValue",deleted)}}};
  var echo=await Call<Document>(id+"?currentDocument.exists="+(previous==0?"false":"true"),doc,"PATCH",true);
  Require(I(echo,"revision")==rev&&S(echo,"ciphertext")==S(doc,"ciphertext"));
 }
 byte[] Read(Document doc,string id,byte[] key,int floor,out int rev,out bool deleted){
  rev=I(doc,"revision");deleted=(bool)doc.fields["deleted"]["booleanValue"];
  Require(doc.fields.Count==6&&rev>=floor&&rev>=1&&I(doc,"v")==1&&I(doc,"base")==rev-1);
  var c=Convert.FromBase64String(S(doc,"ciphertext"));var n=Convert.FromBase64String(S(doc,"nonce"));
  Require(c.Length>=17&&c.Length<=192000&&n.Length==12);
  return Raw(CryptographicEngine.DecryptAndAuthenticate(K(key),Buf(c.Take(c.Length-16).ToArray()),Buf(n),Buf(c.Skip(c.Length-16).ToArray()),AAD(id,rev,deleted)));
 }
 public static byte[] NewRecovery(){return R(32);}
 public async Task Unlock(byte[] recovery,bool create){
  Token(true);int g=generation;Wipe(secret);secret=null;
  var doc=await Call<Document>("vault",null,"GET",true);
  Require((doc==null)==create);
  int rev=0;bool deleted=false;
  var data=create?R(32):Read(doc,"vault",recovery,1,out rev,out deleted);
  try{Require(data.Length==32&&!deleted&&(create||rev==1));if(create)await Write("vault",0,data,recovery,false);
   Require(g==generation);secret=Protect(data);}finally{Wipe(data);}
 }
 public class Bookmark {public string name,url,folder;}
 public class Payload {public List<Bookmark> bookmarks;public bool? compact,rail,clock,focusAddress;public int? bar;}
 static void Validate(string id,Payload p){
  Require(p!=null);
  bool legacy=p.rail==null&&p.clock==null&&p.focusAddress==null&&p.bar==null;if(id=="settings"){Require(p.bookmarks==null&&p.compact.HasValue&&(legacy||(p.rail!=null&&p.clock!=null&&p.focusAddress!=null&&p.bar>=0&&p.bar<=2)));return;}Require(legacy);
  Require(id=="bookmarks"&&!p.compact.HasValue&&p.bookmarks!=null&&p.bookmarks.Count<=1000);
  foreach(var b in p.bookmarks){Uri u;
   Require(Sync382.Eligible(b)&&b.name!=null&&b.name.Length<=256&&(b.folder??"").Length<=128&&b.url!=null&&b.url.Length<=2048&&Uri.TryCreate(b.url,UriKind.Absolute,out u)&&u.Scheme=="https"&&u.UserInfo==""&&u.Fragment==""&&u.Query=="");}
 }
 public async Task Save(string id,Payload p,int previous,bool deleted){
  Require(secret!=null&&(id=="bookmarks"||id=="settings"));
  if(!deleted)Validate(id,p);else Require(p==null);
  var data=utf.GetBytes(Json().Serialize(p));var key=Reveal(secret);
  try{await Write(id,previous,data,key,deleted);}finally{Wipe(data);Wipe(key);}
 }
 public async Task<Tuple<int,Payload>> Load(string id,int floor){
  Require(secret!=null&&(id=="bookmarks"||id=="settings")&&floor>=0);
  var doc=await Call<Document>(id,null,"GET",true);
  if(doc==null){Require(floor==0);return Tuple.Create(0,(Payload)null);}
  int rev;bool deleted;var k=Reveal(secret);byte[] data=null;
  try{data=Read(doc,id,k,floor,out rev,out deleted);var p=Json().Deserialize<Payload>(utf.GetString(data));
   if(!deleted)Validate(id,p);else Require(p==null);
   return Tuple.Create(rev,p);
  }finally{Wipe(k);Wipe(data);}
 }
}








