// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
#if QA38
using System;
using System.IO;
using System.Windows;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;
partial class Browser {
 void Assert38(bool ok,string msg){File.AppendAllText("check38.log",(ok?"PASS ":"FAIL ")+msg+"\n");if(!ok)throw new Exception(msg);}
 async Task Screen38(string name){
  await Task.Delay(400);w.UpdateLayout();var bmp=new RenderTargetBitmap((int)w.ActualWidth,(int)w.ActualHeight,96,96,PixelFormats.Pbgra32);
  bmp.Render(w);var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(bmp));
  using(var f=File.Create(name+".png"))enc.Save(f);
 }
 static string TokenFake40(string uid,string email,bool verified,bool factor){
  long now=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
  var claims=new{iss="https://securetoken.google.com/demo-lumaki-public",aud="demo-lumaki-public",sub=uid,email,email_verified=verified,exp=now+3600,iat=now,auth_time=now-60,firebase=new{sign_in_provider="password",sign_in_second_factor=factor?"totp":null}};
  return "fixture."+Cloud38.Encode384(System.Text.Encoding.UTF8.GetBytes(new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(claims)))+".test";
 }
 class ResetStub387:System.Net.Http.HttpMessageHandler{
  internal static string mode390;internal static bool factor390;
  internal static int rotations390;internal static bool contract390=true;
  async Task<System.Net.Http.HttpResponseMessage> Send390(System.Net.Http.HttpRequestMessage req,string body,System.Threading.CancellationToken cancel){
   var j=new System.Web.Script.Serialization.JavaScriptSerializer();
   var path=req.RequestUri.GetLeftPart(UriPartial.Path);
   string root="https://identitytoolkit.googleapis.com/v1/accounts:";
   string email="demo@example.invalid",id="fixture386";
   var factor=new[]{new{totpInfo=new{},mfaEnrollmentId="fixture"}};
   if(path==root+"signInWithPassword"&&factor390)return Response388(200,j.Serialize(new{mfaPendingCredential="pending",mfaInfo=factor}));
   if(path==root+"signInWithPassword"||path=="https://identitytoolkit.googleapis.com/v2/accounts/mfaSignIn:finalize")
    return Response388(200,j.Serialize(new{localId=id,email,idToken=TokenFake40(id,email,true,factor390),refreshToken="fixture-refresh-1"}));
   if(path==root+"lookup")return Response388(200,j.Serialize(new{users=new[]{new{localId=id,email,emailVerified=true,disabled=mode390=="disabled",validSince=mode390=="stale"?"3000000000":"1",mfaInfo=factor390?factor:null}}}));
   contract390&=path=="https://securetoken.googleapis.com/v1/token"&&req.Method.Method=="POST"&&req.Headers.Authorization==null&&body.StartsWith("grant_type=refresh_token&refresh_token=fixture-refresh-")&&req.Content.Headers.ContentType.MediaType=="application/x-www-form-urlencoded";
   rotations390++;
   if(mode390=="slow")await Task.Delay(350);
   if(mode390=="timeout")throw new TaskCanceledException();
   if(mode390=="service")return Response388(503,"{}");
   if(mode390=="revoked")return Response388(400,j.Serialize(new{error=new{message="INVALID_REFRESH_TOKEN"}}));
   long now=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
   var claims=new{iss=mode390=="issuer"?"wrong":"https://securetoken.google.com/demo-lumaki-public",aud=mode390=="aud"?"different":"demo-lumaki-public",sub=id,email,email_verified=true,exp=now+3600,iat=now,auth_time=now-600,firebase=new{sign_in_provider="password",sign_in_second_factor=factor390&&mode390!="missing"?"totp":null}};
   var jwt="fixture."+Cloud38.Encode384(System.Text.Encoding.UTF8.GetBytes(j.Serialize(claims)))+".test";
   return Response388(200,j.Serialize(new{user_id=mode390=="uid"?"B":id,project_id=mode390=="project"?"wrong":"000000000000",id_token=jwt,refresh_token="fixture-refresh-"+(rotations390+1)}));
  }
  internal static string scenario;
  internal static int requests;
  internal static bool wire=true;
  System.Net.Http.HttpResponseMessage Response388(int code,string data){return new System.Net.Http.HttpResponseMessage((System.Net.HttpStatusCode)code){Content=new System.Net.Http.StringContent(data)};}
  System.Net.Http.HttpResponseMessage Auth388(System.Net.Http.HttpRequestMessage req,string body){
   requests++;var j=new System.Web.Script.Serialization.JavaScriptSerializer();
   string url=req.RequestUri.GetLeftPart(UriPartial.Path);
   var obj=j.Deserialize<System.Collections.Generic.Dictionary<string,object>>(body);
   var root="https://identitytoolkit.googleapis.com/v1/accounts:";
   wire&=req.Method.Method=="POST"&&req.Headers.Authorization==null;
   if(url==root+"lookup"){
    wire&=obj.Count==1&&((string)obj["idToken"]).StartsWith("fixture.");
    if(scenario=="lookup")return Response388(403,"{}");
    return Response388(200,j.Serialize(new{users=new[]{new{localId=scenario=="mismatch"?"B":"A",email="demo@example.invalid",emailVerified=scenario!="unverified",passwordUpdatedAt=123456789.0,validSince="123456789",providerUserInfo=new[]{new{providerId="password",email="demo@example.invalid"}}}}}));
   }
   wire&=url==root+"signInWithPassword"&&obj.Count==3&&(string)obj["email"]=="demo@example.invalid"&&(string)obj["password"]==" кР 9! "&&(bool)obj["returnSecureToken"];
   if(scenario=="offline")throw new System.Net.Http.HttpRequestException();
   if(scenario=="mfa")return Response388(200,j.Serialize(new{mfaPendingCredential="pending",mfaInfo=new[]{new{totpInfo=new{},mfaEnrollmentId="test"}}}));
   if(new[]{"ok","unverified","mismatch","lookup"}.Contains(scenario))return Response388(200,j.Serialize(new{localId="A",email="demo@example.invalid",idToken=TokenFake40("A","demo@example.invalid",scenario!="unverified",false),registered=true,expiresIn="3600"}));
   if(scenario=="malformed")return Response388(200,"not-json");
   return Response388(scenario=="server"?503:400,j.Serialize(new{error=new{message=scenario+" : hidden-test-detail"}}));
  }
  internal static int count,status=200;
  internal static bool valid=true;
  protected override async Task<System.Net.Http.HttpResponseMessage> SendAsync(System.Net.Http.HttpRequestMessage r,System.Threading.CancellationToken token){
   count++;
   string body=await r.Content.ReadAsStringAsync();
   if(mode390!=null)return await Send390(r,body,token);if(scenario!=null)return Auth388(r,body);valid&=r.Method.Method=="POST"&&r.RequestUri.GetLeftPart(UriPartial.Path)=="https://identitytoolkit.googleapis.com/v1/accounts:sendOobCode"&&r.Headers.Authorization==null&&body=="{\"requestType\":\"PASSWORD_RESET\",\"email\":\"qa+reset@example.invalid\"}";
   if(status==0)throw new TaskCanceledException();
   if(status==-1)throw new System.Net.Http.HttpRequestException();
   if(status==-2){await Task.Delay(350,token);token.ThrowIfCancellationRequested();}
   return new System.Net.Http.HttpResponseMessage((System.Net.HttpStatusCode)status){Content=new System.Net.Http.StringContent(status==400?"{\"error\":{\"message\":\"EMAIL_NOT_FOUND\"}}":"{}")};
  }
 }
 async Task LoginTests388(Surface386 p){
  Func<string,System.Windows.Controls.Button> find=name=>p.body.Children.OfType<System.Windows.Controls.Button>().FirstOrDefault(b=>System.Windows.Automation.AutomationProperties.GetName(b)==name);
  Action<string> click=name=>find(name).RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
  var scenarios=new[]{"INVALID_LOGIN_CREDENTIALS","EMAIL_NOT_FOUND","INVALID_PASSWORD","USER_DISABLED","TOO_MANY_ATTEMPTS_TRY_LATER","server","offline","lookup","mismatch","malformed","unverified","mfa","ok"};
  var ids=new[]{"A3881","A3881","A3881","A3881","A3882","A3883","A3880","A3884","A3885","A3890","","",""};
  for(int i=0;i<scenarios.Length;i++){
   ResetStub387.scenario=scenarios[i];ResetStub387.requests=0;
   p.body.Children.OfType<System.Windows.Controls.TextBox>().Single().Text="  DeMo@EXAMPLE.Invalid  ";
   p.body.Children.OfType<System.Windows.Controls.PasswordBox>().Single().Password=" кР 9! ";
   click("Войти");await Task.Delay(30);for(int wait=0;wait<250&&p.busy;wait++)await Task.Delay(20);if(p.busy)throw new TimeoutException("Synthetic login did not settle");
   Assert38(ResetStub387.wire&&ResetStub387.requests==(new[]{"ok","mismatch","lookup","unverified"}.Contains(scenarios[i])?2:1),"password unchanged and endpoint "+i);
   if(ids[i]!=""){
    Assert38(p.body.Children.OfType<System.Windows.Controls.TextBlock>().Any(x=>x.Text.StartsWith(ids[i])&&!x.Text.Contains("hidden-test-detail")&&!x.Text.Contains("@")),"safe category "+ids[i]);
    if(i==0)await Screen38("Denied388");
   }else if(scenarios[i]=="unverified"){Assert38(find("Войти заново")!=null,"unverified opens verification");click("Войти заново");}
   else if(scenarios[i]=="mfa"){Assert38(find("Проверить код")!=null,"explicit MFA challenge");click("Повторить вход");}
   else {Assert38(find("Привязать профиль")!=null,"verified sign-in no Firestore");await Screen38("Accepted388");}
  }
  ResetStub387.scenario=null;p.Close();
 }

 async Task ResetTests387(Surface386 p){
  Func<string,System.Windows.Controls.Button> find=name=>p.body.Children.OfType<System.Windows.Controls.Button>().First(b=>System.Windows.Automation.AutomationProperties.GetName(b)==name);
  Action<string> click=name=>find(name).RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
  Func<string> note=()=>p.body.Children.OfType<System.Windows.Controls.TextBlock>().First(l=>l.Text.Contains("Введите корректный")||l.Text.Contains("Если для")||l.Text.Contains("Нет ответа")||l.Text.Contains("ограничил частоту")||l.Text.Contains("Сервис восстановления")).Text;
  var pwd=p.body.Children.OfType<System.Windows.Controls.PasswordBox>().First();pwd.Password="synthetic";
  click("Забыли пароль?");Assert38(pwd.Password.Length==0,"reset clears password");
  var field=p.body.Children.OfType<System.Windows.Controls.TextBox>().Single();
  foreach(var invalid in new[]{"","bad","a@b","a..b@example.invalid","x\r\n@y.invalid","q@-x.invalid","a@b@x.invalid"})Assert38(!Cloud38.Valid387(invalid),"reject malformed address");
  field.Text="bad";click("Отправить ссылку");Assert38(ResetStub387.count==0&&note().StartsWith("Введите"),"invalid no request");
  field.Text="qa+reset@example.invalid";string ok="";
  foreach(int status in new[]{200,400,429,0,-1,503,302}){
   Cloud38.Expire387();find("Отправить ссылку").IsEnabled=true;
   ResetStub387.status=status;int before=ResetStub387.count;click("Отправить ссылку");await Task.Delay(70);
   if(status==200){ok=note();await Screen38("Recovery387");}
   Assert38(ResetStub387.valid&&note().StartsWith(status==200||status==400?ok:status==429?"Сервис ограничил":status<=0?"Нет ответа":"Сервис восстановления"),"mock reset "+status);
   click("Отправить ссылку");Assert38(ResetStub387.count==before+1&&Cloud38.Seconds387()>(status==429?100:45),"throttle "+status);
  }
  click("Вернуться ко входу");Assert38(p.body.Children.OfType<System.Windows.Controls.PasswordBox>().Single().Password.Length==0,"return login");
  click("Забыли пароль?");Assert38(!find("Отправить ссылку").IsEnabled,"cooldown survives navigation");
  click("Вернуться ко входу");
 }

 static byte[] Sample389(BitmapSource b,int x,int y){
  var pix=new byte[4];new FormatConvertedBitmap(b,PixelFormats.Bgra32,null,0).CopyPixels(new Int32Rect(x,y,1,1),pix,4,0);return pix;
 }
 static bool Mark389(BitmapSource b){
  var l=Sample389(b,15,15);var r=Sample389(b,112,112);
  return b.PixelWidth==128&&b.PixelHeight==128&&l[2]>220&&l[1]<90&&r[1]>200&&r[2]<110;
 }
 async Task Tests389(Surface386 p,string uid){
  var bytes=new byte[512*256*4];
  for(int y=0;y<256;y++)for(int x=0;x<512;x++){
   int i=(y*512+x)*4;bool edge=x>=384&&y>=128;bool red=edge&&x+y<640;
   bytes[i]=(byte)(edge?132:220);bytes[i+1]=(byte)(edge?(red?60:248):92);bytes[i+2]=(byte)(edge?(red?250:72):80);bytes[i+3]=255;
  }
  var src=BitmapSource.Create(512,256,96,96,PixelFormats.Bgra32,null,bytes,2048);
  var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(src));
  file389=Path.GetFullPath("fixture389.png");using(var s=File.Create(file389))enc.Save(s);
  var portrait=Orient389(src,6);var model=new Crop389(portrait);
  Assert38(portrait.PixelWidth==256&&portrait.PixelHeight==512&&model.Area.Y==128&&Sample389(portrait,14,498)[1]>210,"portrait orientation 6 and cover");
  for(int i=0;i<250;i++){model.Zoom(1+i%6);model.Move(i%2==0?-1000:1000,i*11,228);var a=model.Area;if(a.X<0||a.Y<0||a.X+a.Width>256||a.Y+a.Height>512)throw new IOException();}
  Assert38(true,"250 portrait zoom and drag clamps");
  Cabinet386(p,null,p.account,uid,false,()=>{},()=>{},()=>{});
  Action<string> hit=name=>{w.UpdateLayout();System.Windows.Controls.Button found=null;Action<DependencyObject> scan=null;scan=o=>{var b=o as System.Windows.Controls.Button;if(b!=null&&System.Windows.Automation.AutomationProperties.GetName(b)==name)found=b;for(int i=0;i<VisualTreeHelper.GetChildrenCount(o);i++)scan(VisualTreeHelper.GetChild(o,i));};scan(p.body);if(found==null)throw new Exception(name);found.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));};
  var prior=Load386(uid).Photo;
  hit("Выбрать изображение");var slider=p.body.Children.OfType<System.Windows.Controls.Slider>().Single();
  Assert38(model389.Area.X==128&&model389.side==256,"landscape cover");
  slider.Value=4;model389.Move(-200,-200,228);hit("По центру");Assert38(model389.Area.X==224&&model389.Area.Y==96,"center retains zoom");
  hit("Сбросить");Assert38(slider.Value==1&&model389.Area.X==128,"reset");
  hit("Отмена");Assert38(prior.SequenceEqual(Load386(uid).Photo),"cancel preserves original");
  hit("Выбрать изображение");slider=p.body.Children.OfType<System.Windows.Controls.Slider>().Single();
  slider.Value=3;model389.Move(-9999,-9999,228);slider.Value=2;
  Assert38(model389.Area.X==384&&model389.Area.Y==128,"bottom right crop");
  await Screen38("Editor389");hit("Сохранить");
  Assert38(Mark389(Picture386(Load386(uid).Photo))&&B("Account386").Content is System.Windows.Shapes.Ellipse&&Load386("other386").Photo==null,"chosen pixels, toolbar and UID");
  await Screen38("Saved389");file389=null;model389=null;
 }


 void BindTest390(string uid){
  File.WriteAllBytes(Path.Combine(folder,"identity381.bin"),System.Security.Cryptography.ProtectedData.Protect(System.Text.Encoding.UTF8.GetBytes(uid),System.Text.Encoding.UTF8.GetBytes("demo-lumaki-public/"+Path.GetFullPath(folder).ToUpperInvariant()),System.Security.Cryptography.DataProtectionScope.CurrentUser));
 }
 async Task Ready390(){
  for(int i=0;i<120&&(checking390!=null||account386!=null&&account386.busy);i++)await Task.Delay(20);
  Assert38(checking390==null&&(account386==null||!account386.busy),"request settled");
 }
 async Task Login390(bool remember){
  OpenCloud381();var p=account386;
  var check=p.body.Children.OfType<System.Windows.Controls.CheckBox>().Single();
  Assert38(check.IsChecked==true,"remember enabled by default");check.IsChecked=remember;
  p.body.Children.OfType<System.Windows.Controls.TextBox>().Single().Text="demo@example.invalid";
  p.body.Children.OfType<System.Windows.Controls.PasswordBox>().Single().Password="synthetic";
  Action<string> click=n=>p.body.Children.OfType<System.Windows.Controls.Button>().First(b=>System.Windows.Automation.AutomationProperties.GetName(b)==n).RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
  click("Войти");await Ready390();
  if(ResetStub387.factor390){
   Assert38(!Stored390(),"no persistence before TOTP");
   p.body.Children.OfType<System.Windows.Controls.PasswordBox>().Single().Password="123456";click("Проверить код");await Ready390();
  }
  Assert38(p.account=="demo@example.invalid"&&Stored390()==remember,"remember selection applied");
  p.Close();
 }
 async Task SessionTests390(Browser other,Browser inc){
  BindTest390("fixture386");ResetStub387.mode390="ok";await Login390(false);
  Assert38(!Stored390(),"opt out");
  await Login390(true);
  var cipher=File.ReadAllBytes(SessionPath390);var exported=Build16(15).Texts;Assert38(!exported.Any(k=>k.Key.Contains("session390")||k.Value.Contains("fixture-refresh-")||k.Value.Contains(Convert.ToBase64String(cipher))),"portable backup excludes credentials");
  Assert38(!System.Text.Encoding.UTF8.GetString(cipher).Contains("fixture-refresh")&&!inc.Stored390(),"encrypted and private isolated");
  other.BindTest390("fixture386");File.WriteAllBytes(other.SessionPath390,cipher);
  using(var c=other.Client390()){Assert38(await other.Read390(c,()=>true)==null&&!other.Stored390(),"copied session denied across profiles");}
  BindTest390("different");using(var c=Client390()){Assert38(await Read390(c,()=>true)==null&&!Stored390(),"wrong bound UID denied");}
  BindTest390("fixture386");
  foreach(string mode in new[]{"uid","aud","issuer","project","revoked","disabled","stale","timeout","service","ok"}){
   File.WriteAllBytes(SessionPath390,cipher);ResetStub387.mode390=mode;
   using(var c=Client390()){
    bool temp=false;string account=null;try{account=await Read390(c,()=>true);}catch{temp=true;}
    if(mode=="service"||mode=="timeout")Assert38(temp&&cipher.SequenceEqual(File.ReadAllBytes(SessionPath390))&&!c.Active386,"retain on "+mode);
    else if(mode=="ok"){
     Assert38(account!=null&&c.Active386&&!c.Fresh390&&Stored390(),"rotation not fresh");
     var plain=System.Security.Cryptography.ProtectedData.Unprotect(File.ReadAllBytes(SessionPath390),Scope390("fixture386"),System.Security.Cryptography.DataProtectionScope.CurrentUser);
     Assert38(System.Text.Encoding.UTF8.GetString(plain,2,plain.Length-2)=="fixture-refresh-"+(ResetStub387.rotations390+1),"only rotated credential persisted");
     bool denied=false;try{await c.BeginFactor();}catch{denied=true;}Assert38(denied,"refresh cannot enroll");
    }else Assert38(!temp&&account==null&&!Stored390()&&!c.Active386,"reject "+mode);
   }
  }
  ResetStub387.mode390="timeout";OpenCloud381();await Ready390();Assert38(account386.account==""&&!Active390()&&Stored390(),"offline UI not signed in");account386.Close();ResetStub387.mode390="slow";OpenCloud381();var pending=account386;
  bool locked=false;try{using(var gate=Gate390()){} }catch(IOException){locked=true;}
  Assert38(locked&&pending.busy,"exclusive profile gate");pending.signout();await Task.Delay(480);
  Assert38(!Stored390()&&account386==null,"logout rejects late write");
  ResetStub387.factor390=true;ResetStub387.mode390="ok";await Login390(true);
  ResetStub387.mode390="missing";using(var c=Client390()){Assert38(await Read390(c,()=>true)==null&&!Stored390(),"missing second factor rejected");}
  ResetStub387.mode390="ok";await Login390(true);
  Assert38(ResetStub387.contract390&&Stored390(),"secure token form, process exit");
 }
 async Task Restart390(){
  ResetStub387.mode390="ok";ResetStub387.factor390=true;
  Start390();await Ready390();Assert38(Active390()&&B("Account386").Content is System.Windows.Shapes.Ellipse,"startup restores avatar");
  OpenCloud381();await Ready390();Assert38(account386.account=="demo@example.invalid"&&Stored390(),"restored cabinet after restart");
  await Screen38("Session390");account386.Close();Assert38(Stored390(),"tab close preserves");
  OpenCloud381();await Ready390();account386.signout();
  Assert38(!Stored390()&&Load386("fixture386").Photo!=null&&!Active390(),"logout keeps avatar");
 }

async Task NativeTests386(){
   Preferences(8);OpenCloud381();await Screen38("Login386");
   var p=account386;
   Assert38(p!=null&&p.tab==current&&current.View==null&&p.IsVisible&&!start.IsVisible&&!prefs,"WPF account tab no webview");
   int count=tabs.Count;OpenCloud381();Assert38(count==tabs.Count&&account386==p,"one account tab");
   await ResetTests387(p);await LoginTests388(p);OpenCloud381();p=account386;var pass=p.body.Children.OfType<System.Windows.Controls.PasswordBox>().First();
   pass.Password="dummy-ephemeral";NewTab();Assert38(!p.IsVisible&&start.IsVisible,"switch away to home");Close(current);Select(p.tab);
   var testKey="fixture386";var v=new Local386{Name="Тестовый профиль",Bookmarks=true};
   var png=Path.Combine(Environment.CurrentDirectory,"Login386.png");v.Photo=Photo386(png);
   bool prior=File.Exists(CabinetPath386(testKey));
   if(File.Exists("repeat.flag"))Assert38(prior&&Load386(testKey).Name==v.Name,"restart persisted name");
   Save386(testKey,v);
   var restored=Load386(testKey);Assert38(restored.Name==v.Name&&restored.Bookmarks&&Picture386(restored.Photo).PixelWidth==128&&Load386("other386").Name=="","avatar resized and UID isolated");
   bool reject=false;try{Picture386(new byte[48]);}catch{reject=true;}Assert38(reject,"invalid avatar refused");
   Menu386();await Task.Delay(150);if(lastMenu293!=null){Snap293(lastMenu293,"Profile386");lastMenu293.IsOpen=false;}
   p.account="fixture@example.invalid";await Tests389(p,testKey);
   for(int section=0;section<4;section++){
    Cabinet386(p,null,p.account,testKey,false,()=>{},()=>{},()=>{},section);await Screen38("Cabinet386-"+section);
   }
   double width=w.Width;w.Width=720;await Screen38("Narrow386");w.Width=width;await Task.Delay(80);
   p.Close();Assert38(p.dead&&account386==null&&p.body.Children.Count==0&&pass.Password.Length==0,"account tab disposed");
   NewProfile386();await Screen38("Create386");setup386.Close();
   OpenCloud381();Assert38(account386!=null,"lock released, reopen account");Cloud38.Expire387();ResetStub387.status=-2;var surface=account386;Action<string> hit=n=>surface.body.Children.OfType<System.Windows.Controls.Button>().First(x=>System.Windows.Automation.AutomationProperties.GetName(x)==n).RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));hit("Забыли пароль?");surface.body.Children.OfType<System.Windows.Controls.TextBox>().Single().Text="qa+reset@example.invalid";hit("Отправить ссылку");Assert38(surface.busy,"pending reset");surface.Close();await Task.Delay(450);Assert38(surface.dead&&account386==null,"close cancels pending reset");
  }
 async void Run38(object s,EventArgs e){
  w.ContentRendered-=Run38;Browser a=null,b=null,inc=null;
  try{
   if(File.Exists("repeat.flag")){await Restart390();var v=Load386("fixture386");Assert38(Mark389(Picture386(v.Photo)),"restart exact crop");Assert38(v.Name=="Тестовый профиль"&&v.Bookmarks&&Picture386(v.Photo).PixelWidth==128&&Load386("other386").Name=="","restart UID avatar preferences");File.AppendAllText("check38.log","RESTART DONE\n");return;}await Delivery38();await Verify382();var qr=LocalQR381.Render("otpauth://totp/LUMAKI:test%40example.invalid?secret=AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA&issuer=LUMAKI&algorithm=SHA1&digits=6&period=30");Assert38(qr.PixelWidth==260,"local synthetic QR rendering");await NativeTests386();Preferences(8);await Screen38("Profiles38");Preferences(9);await Screen38("Updates38");HidePrefs();
   a=SwitchProfile("Работа",true);b=SwitchProfile("Учёба",true);
   a.InitStyle386(2,1);Assert38(a.Mode386()==2&&b.Mode386()==0&&a.Load386("fixture386").Name=="","separate profile style and local metadata");Assert38(Accounts().Count==3&&a.folder!=b.folder&&a.identity!=b.identity,"primary plus two distinct profiles");
   bool refused=false;try{SwitchProfile("работа",true);}catch(IOException){refused=true;}
   Assert38(refused&&Accounts().Count==3,"duplicate creation refused");
   a.lists[1].Add(new Entry("synthetic","https://example.invalid/test"));a.Save(1);
   Assert38(!b.lists[1].Any()&&!lists[1].Any()&&File.ReadAllText(a.FileName(1)).Contains("synthetic"),"isolated bookmark files");
   string ad=a.folder,bd=b.folder,k=Guid.NewGuid().ToString("N"),n=Guid.NewGuid().ToString("N");
   await Task.Run(delegate{
    SetGuard38(ad,"",k);
    Assert38(Verify38(ad,k)&&!Verify38(ad,n),"password accepted, wrong denied");
    File.Copy(Path38(ad),Path38(bd));
    Assert38(!Verify38(bd,k),"DPAPI record copied to wrong GUID denied");
    File.WriteAllBytes(Path38(bd),new byte[]{1,2,3});Assert38(!Verify38(bd,k),"corrupt record denied");
    bool rejected=false;try{SetGuard38(ad,n,null);}catch(IOException){rejected=true;}
    Assert38(rejected&&Guarded38(ad),"wrong password cannot disable");
    SetGuard38(ad,k,n);Assert38(!Verify38(ad,k)&&Verify38(ad,n),"reauth and rotation");
   });
   a.Preferences(8);await a.Screen38("Protected38");
   await Task.Run(()=>SetGuard38(ad,n,null));
   Assert38(!Guarded38(ad),"authenticated removal");
   a.w.Close();a=null;await Task.Delay(350);
   a=SwitchProfile("Работа",false);Assert38(a.folder==ad&&a.lists[1].Any(q=>q.Name=="synthetic"),"reopen same profile and bookmark");
   inc=NewWindow(true);inc.OpenCloud381();Assert38(inc.account386==null,"no account in private");Assert38(inc.SwitchProfile("Работа",false)==null,"private cannot switch");
   for(int i=0;i<100;i++){string temp=Path.Combine(ProfilesDir,Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);File.WriteAllText(Path.Combine(temp,"name.txt"),"Sample"+i);}
   Assert38(Accounts().Count==103,"103 labels enumerated (not active sessions)");
   Assert38(!GetType().Assembly.GetManifestResourceNames().Any(name=>name.StartsWith("Lab")||name.Contains("RCAnchor")),"no lab keys in resources");
   await SessionTests390(a,inc);File.AppendAllText("check38.log","DONE\n");
  }catch(Exception ex){File.AppendAllText("check38.log","ERROR "+ex.GetType()+" "+ex.StackTrace);}
  finally{if(inc!=null)inc.w.Close();if(a!=null)a.w.Close();if(b!=null)b.w.Close();w.Close();}
 }
}
#endif










