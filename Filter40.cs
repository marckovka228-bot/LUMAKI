// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using Microsoft.Web.WebView2.Core;

partial class Browser {
 static readonly CoreWebView2WebResourceRequestSourceKinds WorkerKinds40 =
  CoreWebView2WebResourceRequestSourceKinds.SharedWorker;
 static readonly string[] Patterns40={"http://*/*","https://*/*"};
 sealed class Member40 {
  internal Browser Window; internal Tab Tab; internal CoreWebView2 Core;
  internal Scope40 Scope; internal EventHandler<CoreWebView2WebResourceRequestedEventArgs> Handler;
  internal bool Live(){return !Window.closing12&&!Tab.Closed&&Window.Core(Tab)==Core;}
 }
 sealed class Scope40 {
  internal string Key; internal List<Member40> Members=new List<Member40>(); internal Member40 Owner;
  internal long Blocked,BlockedHttp; internal bool Ready; internal string Status="Worker filter pending";
 }
 static readonly Dictionary<string,Scope40> Scopes40=new Dictionary<string,Scope40>(StringComparer.OrdinalIgnoreCase);
 static readonly Dictionary<CoreWebView2,Member40> Members40=new Dictionary<CoreWebView2,Member40>();
 static string ScopeKey40(Browser b,Tab t,CoreWebView2 c){
  return Path.GetFullPath(b.folder)+"|"+(b.priv?"private":"normal")+"|"+t.Box+"|"+c.Profile.ProfileName;
 }
 static void RemoveWorker40(Member40 m) {
  foreach(string pattern in Patterns40) try{m.Core.RemoveWebResourceRequestedFilter(pattern,CoreWebView2WebResourceContext.All,WorkerKinds40);}catch{}
 }
 static void Owner40(Scope40 sc) {
  if(sc.Owner!=null&&sc.Owner.Live()&&sc.Ready)return;
  if(sc.Owner!=null)RemoveWorker40(sc.Owner);
  sc.Owner=null;sc.Ready=false;
  foreach(var m in sc.Members.Where(x=>x.Live()).ToArray()){
   int registered=0;
   try{
    foreach(string pattern in Patterns40){m.Core.AddWebResourceRequestedFilter(pattern,CoreWebView2WebResourceContext.All,WorkerKinds40);registered++;}
    sc.Owner=m;sc.Ready=true;sc.Status="Worker filter registered";return;
   }catch{if(registered!=0)RemoveWorker40(m);}
  }
  sc.Status="Worker filter unavailable (runtime/lifecycle); not protected";
 }
 void FilterStop40(Tab tab){
  foreach(var m in Members40.Values.Where(x=>ReferenceEquals(x.Window,this)&&ReferenceEquals(x.Tab,tab)).ToArray()){
   var sc=m.Scope;
   if(sc.Owner==m){RemoveWorker40(m);sc.Owner=null;sc.Ready=false;}
   try{m.Core.WebResourceRequested-=m.Handler;}catch{}
   Members40.Remove(m.Core);sc.Members.Remove(m);
   if(sc.Members.Count==0)Scopes40.Remove(sc.Key);else Owner40(sc);
  }
 }
 void FilterSource40(Tab tab,CoreWebView2 c){
  string key=ScopeKey40(this,tab,c);Scope40 sc;
  if(!Scopes40.TryGetValue(key,out sc)){sc=new Scope40{Key=key};Scopes40.Add(key,sc);}
  var m=new Member40{Window=this,Tab=tab,Core=c,Scope=sc};
  m.Handler=(s,e)=>Request40(m,e);
  Members40.Add(c,m);sc.Members.Add(m);
  foreach(string pattern in Patterns40)c.AddWebResourceRequestedFilter(pattern,CoreWebView2WebResourceContext.All,CoreWebView2WebResourceRequestSourceKinds.Document|CoreWebView2WebResourceRequestSourceKinds.ServiceWorker);
  c.WebResourceRequested+=m.Handler;
  Owner40(sc);
  if(!sc.Ready)throw new InvalidOperationException("Worker transport guard unavailable");
 }
 static bool Http40(string value,out Uri u){
  return Uri.TryCreate(value,UriKind.Absolute,out u)&&(u.Scheme=="http"||u.Scheme=="https");
 }
 string FilterOrigin40(Tab tab,CoreWebView2 c){
  // During a navigation do not consult the previous document's exception. If the
  // new origin is not known, only origin-independent network rules can decide.
  return tab.Busy?Site08(tab.Pending):Site08(c.Source);
 }
 static void Response40(CoreWebView2 c,CoreWebView2WebResourceRequestedEventArgs e){
  e.Response=c.Environment.CreateWebResourceResponse(null,403,"Blocked by LUMAKI","Cache-Control: no-store\r\nContent-Length: 0");
 }
 void Request40(Member40 m,CoreWebView2WebResourceRequestedEventArgs e){
  Uri u;if(e.Response!=null||!m.Live()||!Http40(e.Request.Uri,out u))return;
  var source=e.RequestedSourceKind;
  string kind=Kind11(e.ResourceContext); // Document/iframe intentionally unsupported: current SDK exposes no reliable frame attribution.

  if((source&(WorkerKinds40|CoreWebView2WebResourceRequestSourceKinds.ServiceWorker))!=0){
   var sc=m.Scope;if(!sc.Ready||((source&WorkerKinds40)!=0&&sc.Owner!=m))return;
   if(u.Scheme=="http"&&sc.Members.Any(x=>x.Live()&&x.Window.httpsOnly40)){TransportResponse41(m.Core,e);sc.BlockedHttp++;return;}
   if(kind==null)return;
   // Worker initiator is not attributed to a tab. An exact-origin pause must
   // never be inferred from the foreground page or request headers.
   // Shared private views can disagree; any enabled member keeps protection on.
   var enabled=sc.Members.Where(x=>x.Live()&&x.Window.blockAds).ToArray();
   if(enabled.Length==0)return;
   if(enabled.Any(x=>x.Window.network.BlockRequest40(u,kind,"",false))){
    Response40(m.Core,e);sc.Blocked++; // no URL retained or attributed to a tab
   }
   return;
  }
  if(kind==null||source!=CoreWebView2WebResourceRequestSourceKinds.Document||!blockAds)return;
  string top=FilterOrigin40(m.Tab,m.Core);
  if(top!=""&&(Paused23(m.Tab,top)||exceptions08.Contains(top)))return;
  if(network.BlockRequest40(u,kind,top,false)||(stage7&&synthetic08!=""&&u.GetLeftPart(UriPartial.Authority)==synthetic08)){
   Response40(m.Core,e);m.Tab.Blocked++;Count23(m.Tab);
  }
 }
 string WorkerStatus40(){
  var core=Core(current);Member40 m;
  if(core==null||!Members40.TryGetValue(core,out m))return "Worker coverage: no active view";
  var s=m.Scope;return s.Status+"; profile ad blocked callbacks: "+s.Blocked+"; HTTP blocked callbacks: "+s.BlockedHttp+
   "\nWorker policy is profile-wide; per-site and per-tab exceptions do not suspend workers. HTTP blocked if any live profile member has HTTPS-only enabled.";
 }
 // A constrained literal path/type/party subset. No upstream engine code.
 partial class Network09 {
  sealed class Extended40 {
   internal string Host,Path;internal bool Allow;internal int Party;
   internal HashSet<string> Include,Exclude;
   internal string Key;
  }
  readonly Dictionary<string,List<Extended40>> extras40=new Dictionary<string,List<Extended40>>(StringComparer.OrdinalIgnoreCase);
  readonly HashSet<string> extraKeys40=new HashSet<string>(StringComparer.Ordinal);
  internal int ExtraCount40{get{return extraKeys40.Count;}}
  bool ExtendedRule40(string value,bool white,out bool accepted){
   accepted=false;int start=white?4:2;
   string body=value.Substring(start);int dollar=body.IndexOf('$');
   string target=dollar<0?body:body.Substring(0,dollar);
   string[] opts=dollar<0?new string[0]:body.Substring(dollar+1).Split(',');
   bool party=opts.Any(x=>String.Equals(x,"third-party",StringComparison.OrdinalIgnoreCase)||String.Equals(x,"~third-party",StringComparison.OrdinalIgnoreCase)||String.Equals(x,"first-party",StringComparison.OrdinalIgnoreCase)||String.Equals(x,"3p",StringComparison.OrdinalIgnoreCase)||String.Equals(x,"1p",StringComparison.OrdinalIgnoreCase));
   int slash=target.IndexOf('/');
   if(slash<0&&!party)return false; // original grammar handles remaining forms
   if(value.Length>512||opts.Length>14||extraKeys40.Count>=20000){options24++;return true;}
   string host,path="";
   if(slash>=0){host=Host23(target.Substring(0,slash));path=target.Substring(slash);
    // Only literal ASCII URL paths; no wildcard, regex, encoded separators,
    // fragments, query, caret, dot traversal or userinfo; exact case.
    if(path.Length>256||path.Length<2||path.Contains("..")||path.Any(ch=>!(Char.IsLetterOrDigit(ch)&&ch<128||"/-_.~".Contains(ch)))){options24++;return true;}
   }else{if(!target.EndsWith("^",StringComparison.Ordinal)){options24++;return true;}host=Host23(target.Substring(0,target.Length-1));}
   if(host==""){malformed24++;return true;}
   var a=new Extended40{Host=host,Path=path,Allow=white,Include=new HashSet<string>(),Exclude=new HashSet<string>()};
   foreach(string raw in opts){
    string op=raw.ToLowerInvariant();int p=0;
    if(op=="third-party"||op=="3p")p=2;
    else if(op=="~third-party"||op=="first-party"||op=="1p")p=1;
    if(p!=0){if(a.Party!=0&&a.Party!=p){ambiguous24++;return true;}a.Party=p;continue;}
    bool negative=op.StartsWith("~",StringComparison.Ordinal);string mapped;
    if(!types23.TryGetValue(negative?op.Substring(1):op,out mapped)){options24++;return true;}
    (negative?a.Exclude:a.Include).Add(mapped);
   }
   if(a.Include.Overlaps(a.Exclude)){ambiguous24++;return true;}
   a.Key=(white?"a":"d")+"|"+a.Host+"|"+a.Path+"|"+a.Party+"|"+String.Join(",",a.Include.OrderBy(x=>x))+"|"+String.Join(",",a.Exclude.OrderBy(x=>x));
   List<Extended40> list;if(!extras40.TryGetValue(host,out list)){list=new List<Extended40>();extras40.Add(host,list);}
   if(list.Count>=64||!extraKeys40.Add(a.Key)){duplicate24++;return true;}
   list.Add(a);accepted=true;return true;
  }
  // 0 unknown, 1 demonstrably exact same host, 2 demonstrably
  // different top-level suffixes. No registrable-domain guess without a PSL.
  // Same-TLD siblings/shared hosting are unknown: never block on a guessed party.
  static int Party40(string request,string top){
   if(request==""||top=="")return 0;
   Uri u;if(!Uri.TryCreate(top,UriKind.Absolute,out u))return 0;
   string host=Host23(u.IdnHost);if(host=="")return 0;
   if(request==host)return 1;

   if(Char.IsDigit(request[request.Length-1])||Char.IsDigit(host[host.Length-1]))return 0;
   return request.Substring(request.LastIndexOf('.')+1)!=host.Substring(host.LastIndexOf('.')+1)?2:0;
  }

  bool ExtraMatch40(Extended40 a,Uri u,string kind,int party,bool typedOnly){
   if(typedOnly&&!a.Include.Contains("$subdocument"))return false;
   if(a.Path!=""&&!u.AbsolutePath.StartsWith(a.Path,StringComparison.Ordinal))return false;
   // An exact prefix also includes subpaths, but not a similarly named resource.
   if(a.Path!=""&&!a.Path.EndsWith("/",StringComparison.Ordinal)&&u.AbsolutePath.Length>a.Path.Length&&u.AbsolutePath[a.Path.Length]!='/')return false;
   if(a.Include.Count>0&&!a.Include.Contains(kind)||a.Exclude.Contains(kind))return false;
   if(a.Party!=0&&a.Party!=party){return false;}
   return true;
  }
  public bool BlockRequest40(Uri u,string kind,string top,bool typedOnly){
   string original=Host23(u.IdnHost);if(original=="")return false;
   int party=Party40(original,top);
   bool hit=!typedOnly&&hosts.Contains(original);string host=original;bool ip=Char.IsDigit(host[host.Length-1]);
   while(true){
    if(allow.Contains(host)||typedAllow23.Contains(kind+host))return false;
    if(typed.Contains(kind+host)||!typedOnly&&(deny.Contains(host)||adHosts.Contains(host)))hit=true;
    List<Extended40> list;
    if(extras40.TryGetValue(host,out list))foreach(var a in list){
     if(!ExtraMatch40(a,u,kind,party,typedOnly))continue;
     if(a.Allow)return false;hit=true;
    }
    if(ip)break;int dot=host.IndexOf('.');if(dot<0)break;host=host.Substring(dot+1);
   }
   return hit;
  }
 }
 static readonly Dictionary<string,string> Pinned40=new Dictionary<string,string>(StringComparer.Ordinal){
  {"EasyList.txt","29DF18484769C8255BA9C7B3B3BC977D71AF543ADE1F1E2A3E03911EE66578E4"},
  {"uAssets-ads.txt","56B1D9BCA4B32AB6201CC2347E2992FAEB6A172F5C0D86B0676B8E33378B1D56"},
  {"uAssets-privacy.txt","00A7D4331B3EF7320699538604DE4CF8357534B3581FFC2106876EA3D5B66F25"},
  {"rules09.txt","AB12DF220D2C20E659B66E65F8A015CB4C6EAFA863D7312C605D7EFEFBE93D55"}
 };
 static string Hash40(byte[] bytes){using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","");}
 static IEnumerable<string> PinnedRead40(string file){
  string expected;if(!Pinned40.TryGetValue(file,out expected))throw new InvalidDataException("Unknown list");
  string path=D09(file);byte[] bytes;
  using(var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
   if(f.Length<1||f.Length>6000000)throw new InvalidDataException("List size");
   using(var reader=new BinaryReader(f))bytes=reader.ReadBytes((int)f.Length);
  }
  if(Hash40(bytes)!=expected)throw new InvalidDataException("List hash mismatch");
  string raw=new UTF8Encoding(false,true).GetString(bytes).TrimStart('\uFEFF');
  return raw.Replace("\r\n","\n").TrimEnd('\n').Split('\n');
 }
 string FilterState40(){
  DateTime revision;
  bool known=DateTime.TryParseExact(network.revision23.ToString(),"yyyyMMddHHmm",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.AssumeUniversal|System.Globalization.DateTimeStyles.AdjustToUniversal,out revision);
  bool stale=!known||DateTime.UtcNow-revision>TimeSpan.FromDays(4);
  return "Immutable bundled list: "+(known?revision.ToString("yyyy-MM-dd HH:mm")+" UTC":"unavailable")+(stale?" (stale / degraded)":"")+
   "\nExtended literal/party rules: "+network.ExtraCount40+
   "\nLive list import/update disabled until signed distribution is configured. Untrusted old imports ignored.";
 }
 bool FilterFixture40(){return test&&stage7;}

 bool ReadyFullClear40(){
  return !priv&&!clearing25&&!windows.Any(b=>b.folder==folder&&!b.priv&&(b.clearing25||b.jobs.Any(j=>{try{return b.Active(j)||CanContinue14(j);}catch{return false;}})||b.tabs.Any(t=>!t.Closed&&t.Box==0&&t.View!=null)));
 }
 async System.Threading.Tasks.Task<bool> FullSiteClear40(bool confirmed){
  if(!confirmed||!ReadyFullClear40())return false;
  using(Begin26(false)){
   if(!ReadyFullClear40())return false;
   var peers=windows.Where(b=>b.folder==folder&&!b.priv).ToArray();
   var enabled=peers.Select(b=>b.w.IsEnabled).ToArray();
   var v=new Microsoft.Web.WebView2.Wpf.WebView2{CreationProperties=Props(false),Visibility=Visibility.Hidden};
   clearing25=true;
   try{
    foreach(var peer in peers)peer.w.IsEnabled=false;
    views.Children.Add(v);await v.EnsureCoreWebView2Async();
    var c=v.CoreWebView2;Check31(c,0);BaseSafety14(c);
    // No password/autofill, history, downloaded files, or other profile mutation.
    await c.Profile.ClearBrowsingDataAsync(CoreWebView2BrowsingDataKinds.AllSite|CoreWebView2BrowsingDataKinds.DiskCache|CoreWebView2BrowsingDataKinds.ServiceWorkers);
    return true;
   }finally{
    views.Children.Remove(v);v.Dispose();clearing25=false;
    for(int i=0;i<peers.Length;i++)if(!peers[i].closing12)peers[i].w.IsEnabled=enabled[i];
   }
  }
 }
 async void AskFullSiteClear40(){
  if(!ReadyFullClear40()){MessageBox.Show(w,"Закройте все вкладки сайтов основного профиля и дождитесь завершения загрузок. Другие данные не затрагиваются.");return;}
  if(MessageBox.Show(w,"Удалить cookies, localStorage, IndexedDB, CacheStorage, Service Worker и дисковый кеш всех сайтов основного профиля? Выход с сайтов возможен. Пароли, закладки, файлы загрузок, историю и другие контейнеры не удаляем.","Очистка всех данных сайтов",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
  try{if(await FullSiteClear40(true))MessageBox.Show(w,"WebView2 подтвердил очистку данных сайтов.");else MessageBox.Show(w,"Очистка не началась: профиль занят.");}
  catch{MessageBox.Show(w,"Очистка не подтверждена; часть данных могла быть удалена. Проверьте состояние профиля.");}
 }

}
