// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Security.Principal;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Web.WebView2.Core;

partial class Browser {
 // Local security policy is per window/session, default-on. Exceptions are exact-origin and per tab.
 bool httpsOnly40=true;
#if QA40
 bool securityTest40;
#endif
 int deniedHttp40,deniedScreen40;
 const string ExtensionDisabled40="Расширения отключены в Security Edition. Непроверенные локальные файлы не выполняются.";
 static bool ReleaseArgs40(string[] a){
  return a.Length==0||(a.Length==1&&a[0]=="--private")||
   (a.Length==2&&a[0]=="--url"&&External33(a))||(a.Length==2&&a[0]=="--app"&&Arg34(a)!=null);
 }
 static bool StandardUser40(){
  try{using(var id=WindowsIdentity.GetCurrent())return !new WindowsPrincipal(id).IsInRole(WindowsBuiltInRole.Administrator);}
  catch{return false;}
 }
 static string HttpOrigin40(string raw){
  Uri u;if(!Web(raw)||!Uri.TryCreate(raw,UriKind.Absolute,out u)||u.Scheme!="http")return "";
  return u.GetComponents(UriComponents.SchemeAndServer,UriFormat.UriEscaped);
 }
 bool Transport40(Tab t,string raw){
  if(!Web(raw))return false;
  Uri u=new Uri(raw);if(u.Scheme=="https")return true;
  return !httpsOnly40||(t!=null&&t.ApprovedHttp40!=""&&t.ApprovedHttp40==HttpOrigin40(raw));
 }
 bool FrameTransport40(Tab t,string raw){
  if(raw=="about:blank"||raw=="about:srcdoc")return true;
  if(raw!=null&&raw.StartsWith("blob:",StringComparison.OrdinalIgnoreCase))return Transport40(t,raw.Substring(5));
  return Transport40(t,raw);
 }
 void BlockHttp40(Tab t,string uri){
  if(t==null||t.Closed)return;
  deniedHttp40++;t.BlockedHttp40=HttpOrigin40(uri)!=""?uri:"";t.Committed40="";
  t.Error="HTTP заблокирован. Разрешение только в разделе безопасности.";t.Busy=false;
  Update(t);
 }
 bool BeginTransport40(Tab t,CoreWebView2NavigationStartingEventArgs e){
  t.Committed40="";t.Navigation14=e.NavigationId;
  if(!Transport40(t,e.Uri)){e.Cancel=true;if(HttpOrigin40(e.Uri)!="")BlockHttp40(t,e.Uri);else{t.Busy=false;t.Error="Переход заблокирован.";Update(t);}return false;}
  if(HttpOrigin40(e.Uri)=="")t.ApprovedHttp40="";
  t.BlockedHttp40="";
  return true;
 }
 static bool CommittedTls40(Tab t,string actual,bool edited){
  return t!=null&&!t.Home&&!t.Busy&&!t.Failed12&&!edited&&t.Error==""&&
   Web(actual)&&actual==t.Url&&actual==t.Committed40&&new Uri(actual).Scheme=="https";
 }
 static bool CommittedHttp40(Tab t,string actual,bool edited){
  return t!=null&&!t.Home&&!t.Busy&&!t.Failed12&&!edited&&t.Error==""&&
   Web(actual)&&actual==t.Url&&actual==t.Committed40&&new Uri(actual).Scheme=="http";
 }
 static void TransportResponse41(CoreWebView2 c,CoreWebView2WebResourceRequestedEventArgs e){
  e.Response=c.Environment.CreateWebResourceResponse(new MemoryStream(),403,"HTTPS-only policy","Content-Type: text/plain; charset=utf-8\r\nCache-Control: no-store\r\nContent-Length: 0\r\n");
 }
 bool DownloadTransport41(Tab t,string raw){
  if(String.IsNullOrEmpty(raw))return false;
  if(!raw.StartsWith("blob:",StringComparison.OrdinalIgnoreCase))return Transport40(t,raw);
  string inner=raw.Substring(5);var c=Core(t);
  return c!=null&&Transport40(t,inner)&&Origin23(inner)!=""&&Origin23(inner)==Origin23(c.Source);
 }
 void TransportGuard40(Tab t,CoreWebView2 c){
  // FilterSource40 registers documents, per-view ServiceWorker, and one SharedWorker owner.
  // A tab's HTTP exception is never worker authority.
  c.WebResourceRequested+=(s,e)=>{
   if(e.Response!=null||e.RequestedSourceKind!=CoreWebView2WebResourceRequestSourceKinds.Document||HttpOrigin40(e.Request.Uri)==""||Transport40(t,e.Request.Uri))return;
   deniedHttp40++;
   TransportResponse41(c,e);
  };
  c.ScreenCaptureStarting+=(s,e)=>{e.Cancel=true;e.Handled=true;deniedScreen40++;};
 }
 void AllowBlocked40(Tab t,string blocked){
  string origin=HttpOrigin40(blocked);
  if(t!=current||t.Closed||t.BlockedHttp40!=blocked||origin=="")return;
  if(MessageBox.Show(w,"HTTP передаёт данные без защищённого соединения. Разрешить только "+origin+" в этой вкладке до перехода на HTTPS? Не вводите пароли.","Предупреждение HTTP",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
  if(t!=current||t.Closed||blocked!=t.BlockedHttp40)return;
  t.ApprovedHttp40=origin;t.BlockedHttp40="";t.Error="";ShowPanel(-1);Open(blocked);
 }
 void TransportCard40(){
  Note("HTTPS-only: "+(httpsOnly40?"включён":"выключен до закрытия окна")+". HTTP-исключения привязаны к вкладке; HTTPS-переход отзывает исключение.");
  Row(httpsOnly40?"Отключить HTTPS-only до закрытия окна":"Включить HTTPS-only",()=>{
   if(httpsOnly40&&MessageBox.Show(w,"Разрешить HTTP в этом окне до его закрытия? Соединения HTTP не шифруются.","HTTPS-only",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
   httpsOnly40=!httpsOnly40;
   foreach(var t in tabs)t.ApprovedHttp40="";
   if(httpsOnly40)foreach(var t in tabs.ToArray()){
    var c=Core(t);if(c!=null&&HttpOrigin40(c.Source)!=""){
     var priorUrl=c.Source;StopContext40(t,"HTTP остановлен после включения HTTPS-only.");t.BlockedHttp40=priorUrl;
    }
   }
   ShowPanel(12);
  });
  var page=current;string blocked=page==null?"":page.BlockedHttp40;
  if(HttpOrigin40(blocked)!="")Row("Разрешить HTTP только для "+HttpOrigin40(blocked),()=>AllowBlocked40(page,blocked));
  Note("Захват экрана сайтами отключён. Заблокировано запросов захвата: "+deniedScreen40+".");
  Note("Отказов HTTP: "+deniedHttp40+".");
 }
 // Only record actual grant decisions, not device access. Dispose the context on sensitive revocation.
 readonly Dictionary<Tab,HashSet<string>> media40=new Dictionary<Tab,HashSet<string>>();
 static bool MediaKind40(CoreWebView2PermissionKind kind){
  return kind==CoreWebView2PermissionKind.Camera||kind==CoreWebView2PermissionKind.Microphone;
 }
 void PermissionRequest40(Tab t,CoreWebView2 c,CoreWebView2PermissionRequestedEventArgs e){
  bool allow=false;
  try{
   string source=c.Source;
   allow=w.IsActive&&BoxPerm31(t)&&ActivePage21(t,c)&&CommittedTls40(t,source,address.Text!=t.Url)&&
    (e.PermissionKind!=CoreWebView2PermissionKind.ClipboardRead||e.IsUserInitiated)&&Allowed(source,e.Uri,e.PermissionKind);
   if(allow&&MediaKind40(e.PermissionKind)){
    HashSet<string> set;if(!media40.TryGetValue(t,out set))media40[t]=set=new HashSet<string>(StringComparer.Ordinal);
    set.Add(Origin(e.Uri)+" "+e.PermissionKind);
   }
  }catch{allow=false;}
  e.State=allow?CoreWebView2PermissionState.Allow:CoreWebView2PermissionState.Deny;
  e.SavesInProfile=false;e.Handled=true;if(!allow)denied++;
 }
 void ForgetMedia40(Tab t){media40.Remove(t);}
 bool StopContext40(Tab t,string reason){
  if(t==null||t.Closed||!tabs.Contains(t))return true;
  var old=t.View;
  if(old==null){ForgetMedia40(t);return true;}
  if(paired17(t))End17();if(t==pipOwner17)PipWatch18(null);
  FilterStop40(t);t.View=null;t.Starting14=false;t.Failed12=true;t.Busy=false;t.Icon=null;t.Committed40="";t.Error=reason;
  bool stopped=true;
  try{views.Children.Remove(old);old.Dispose();}catch{stopped=false;t.Error="Отключение страницы не подтверждено. Закройте окно LUMAKI.";}
  ForgetMedia40(t);
  if(t==current){Offer(null);CloseReader();EndFind();}
  Update(t);return stopped;
 }
 bool RevokeGrant40(string key){
  bool existed=grants.Remove(key);
  if(!existed)return false;
  bool ok=true;
  foreach(var t in media40.Where(x=>x.Value.Contains(key)).Select(x=>x.Key).ToArray())
   ok=StopContext40(t,"Страница остановлена после отзыва доступа. Обновите, чтобы продолжить.")&&ok;
  return ok;
 }
 void RevokeAll40(){
  grants.Clear();bool all=true;
  foreach(var t in media40.Keys.ToArray())all=StopContext40(t,"Страница остановлена после отзыва доступа. Обновите, чтобы продолжить.")&&all;
  if(!all)MessageBox.Show(w,"Остановка одной из страниц не подтверждена. Закройте окно LUMAKI.","Разрешения");
 }
 bool RevokeGrantUi40(string key){
  if(!grants.Contains(key))return false;
  if(media40.Any(x=>x.Value.Contains(key))&&MessageBox.Show(w,"Для отзыва активное содержимое страницы будет остановлено. Несохранённые данные формы могут потеряться. Продолжить?","Отозвать доступ",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return true;
  if(!RevokeGrant40(key))MessageBox.Show(w,"Остановка страницы не подтверждена. Закройте окно LUMAKI.","Разрешения");
  return true;
 }
 void RevokeAllUi40(){
  if(media40.Count!=0&&MessageBox.Show(w,"Отзыв всех разрешений остановит страницы с ранее выданным доступом к камере или микрофону. Продолжить?","Отозвать всё",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
  RevokeAll40();
 }
 // Do not load modules from the mutable extension folder. The old local markers are metadata only.
 async void ExtensionInventory40(){
  var core=tabs.Where(t=>t.Box==0).Select(Core).FirstOrDefault(c=>c!=null);
  if(core==null){MessageBox.Show(w,"Откройте веб-страницу. Расширения не активируются.","Расширения");return;}
  try{
   var all=await core.Profile.GetBrowserExtensionsAsync();
   string rows=string.Join("\n",all.Select(e=>SingleLine12(e.Name,160)+" | "+e.Id+" | "+(Managed08(e.Id)?"старая запись":"неизвестный модуль")+" | "+(e.IsEnabled?"API: enabled; не запускать":"API: disabled")));
   MessageBox.Show(w,ExtensionDisabled40+"\n"+(rows==""?"API не вернул расширений.":rows),"Расширения: инвентаризация");
  }catch{MessageBox.Show(w,ExtensionDisabled40+"\nИнвентаризация WebView2 недоступна при отключённой поддержке; это не подтверждает отсутствие установленных файлов.","Расширения");}
 }
 // Preserve and verify MOTW, or explicitly leave the download in unverified state.
 readonly HashSet<CoreWebView2DownloadOperation> verifiedZone40=new HashSet<CoreWebView2DownloadOperation>();
 static bool InternetZone40(string path){
  try{
   if(!SafeTarget12(path)||!CheckFolder14(Path.GetDirectoryName(path))||!File.Exists(path)||
     (File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0||!String.Equals(new DriveInfo(Path.GetPathRoot(path)).DriveFormat,"NTFS",StringComparison.OrdinalIgnoreCase))return false;
   string stream=path+":Zone.Identifier";
   using(var hold=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite)){
    if(!CheckFolder14(Path.GetDirectoryName(path))||(File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)return false;
    if(ReadZone40(stream))return true;
    // Overwrite a missing, invalid or non-Internet zone. No deletion or launch of the downloaded file.
    using(var h=OpenZone14(stream,0x40000000,1,IntPtr.Zero,2,0,IntPtr.Zero)){
     if(h.IsInvalid)return false;
     using(var f=new FileStream(h,FileAccess.Write)){
      var mark=System.Text.Encoding.ASCII.GetBytes("[ZoneTransfer]\r\nZoneId=3\r\n");f.Write(mark,0,mark.Length);f.Flush(true);
     }
    }
    return ReadZone40(stream)&&CheckFolder14(Path.GetDirectoryName(path))&&(File.GetAttributes(path)&FileAttributes.ReparsePoint)==0;
   }
  }catch{return false;}
 }
 static bool ZoneStill40(string path){
  try{return SafeTarget12(path)&&CheckFolder14(Path.GetDirectoryName(path))&&File.Exists(path)&&(File.GetAttributes(path)&FileAttributes.ReparsePoint)==0&&ReadZone40(path+":Zone.Identifier");}catch{return false;}
 }
 static bool ReadZone40(string stream){
  try{
   using(var h=OpenZone14(stream,0x80000000,7,IntPtr.Zero,3,0,IntPtr.Zero)){
    if(h.IsInvalid)return false;
    using(var f=new FileStream(h,FileAccess.Read))using(var reader=new StreamReader(f)){
     if(f.Length>16384)return false;
     var lines=reader.ReadToEnd().Split('\n').Select(x=>x.Trim()).Where(x=>x!="").ToArray();
     var z=lines.Where(x=>x.StartsWith("ZoneId=",StringComparison.OrdinalIgnoreCase)).ToArray();
     return lines.Length>=2&&String.Equals(lines[0],"[ZoneTransfer]",StringComparison.OrdinalIgnoreCase)&&z.Length==1&&(String.Equals(z[0],"ZoneId=3",StringComparison.OrdinalIgnoreCase)||String.Equals(z[0],"ZoneId=4",StringComparison.OrdinalIgnoreCase));
    }
   }
  }catch{return false;}
 }
}