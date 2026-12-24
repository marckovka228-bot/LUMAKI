// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;
using System.Windows.Media;
using Microsoft.Web.WebView2.Core;
partial class Browser {

 const int History25=1,Cache25=2,Cookies25=4;
 int exit25,choice25,period25;
 bool clearing25,doneExit25,leaving25;
 string Policy25{get{return Path.Combine(folder,"cleanup25.cfg");}}
 static readonly string[] ages25={"всё время","последний час","последние 24 часа","последние 7 дней"};
 static readonly int[] hours25={0,1,24,168};
 static string Categories25(int mask){
  var a=new List<string>();
  if((mask&1)!=0)a.Add("журнал LUMAKI");
  if((mask&2)!=0)a.Add("дисковый кэш");
  if((mask&4)!=0)a.Add("cookies");
  return a.Count>0?string.Join(", ",a):"выключено";
 }
 IEnumerable<Browser> Peers25(){return windows.Where(q=>q.priv==priv&&q.folder==folder).ToArray();}
 void Strict25(bool value){
  foreach(var b in Peers25()){
   b.strict=value;b.tracking="Применится при открытии сайта";
   foreach(var t in b.tabs.Where(t=>!t.Closed&&!t.Starting14))b.Track(b.Core(t));
   if(b!=this&&b.panel==6)b.ShowPanel(6);
  }
 }
 int ReadPolicy25(){
  if(priv||!File.Exists(Policy25))return 0;
  try{
   if(PlainFile16(Policy25)&&new FileInfo(Policy25).Length<=16){
    string s=File.ReadAllText(Policy25);
    for(int i=0;i<=7;i++)if(s=="L25:"+i)return i;
   }
  }catch{}
  Warn22(Policy25);return 0;
 }
 void PolicySet25(int mask,bool confirmed){
  if(priv||!confirmed||mask<0||mask>7)return;
  using(Lock22()){
   Require16(PlainFile16(Policy25));Write16(Policy25,"L25:"+mask);
  }
  foreach(var b in Peers25())b.exit25=mask;
 }
 void AskExit25(int bit){
  int next=exit25^bit;
  if(MessageBox.Show(w,"Без именованных контейнеров. При закрытии последнего обычного окна этого профиля в LUMAKI 0.26 и новее\n"+Categories25(next)+"\n\nЗа всё время. Удаление cookies может завершить вход. Закладки, пароли, сессии и вкладки останутся. При сбое или принудительном выходе очистка не гарантирована.","Изменить очистку при выходе?",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
  try{PolicySet25(next,true);ShowPanel(28);}catch{MessageBox.Show(w,"Не удалось записать выбор.");}
 }
 static bool Recent25(string title,int period,DateTime now){
  if(period==0)return true;
  DateTime at;
  if(title.Length<16||!DateTime.TryParseExact(title.Substring(0,16),"yyyy-MM-dd HH:mm",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out at))return false;
  return at<=now&&at>=now.AddHours(-hours25[period]);
 }
 void Trim25(int period){
  var now=DateTime.Now;List<Entry> keep;
  using(JournalLock26()){
   ReadJournal26();var old=lists[2];
  keep=old.Where(e=>!Recent25(e.Name,period,now)).ToList();
  string path=FileName(2);
   Require16(!hold22.Contains(path));
   if(File.Exists(path)){
    string stamp;Require16(known22.TryGetValue(path,out stamp)&&Stamp22(ReadText22(path))==stamp);
   }else Require16(old.Count==0);
   Persist22(path,Join16(keep.Select(a=>a.Name+"\t"+a.Url)));
  }
  foreach(var b in Peers25()){
   b.lists[2]=keep;b.Hide15();b.index15=null;
   if(b.panel==2)b.DrawHistory27();
  }
 }
 async Task<bool> Erase25(int mask,int period,bool confirmed){
  if(priv||!confirmed||mask<1||mask>7||period<0||period>=hours25.Length||Peers25().Any(b=>b.clearing25))return false;
  using(closing26!=null?null:Begin26(false)){
  clearing25=true;
  try{
   if((mask&6)!=0){
    var v=new Microsoft.Web.WebView2.Wpf.WebView2{CreationProperties=Props(false),Visibility=Visibility.Hidden};
    views.Children.Add(v);
    try{
     await v.EnsureCoreWebView2Async();BaseSafety14(v.CoreWebView2);
     var p=v.CoreWebView2.Profile;Require16(!p.IsInPrivateModeEnabled);
     CoreWebView2BrowsingDataKinds kinds=0;
     if((mask&2)!=0)kinds|=CoreWebView2BrowsingDataKinds.DiskCache;
     if((mask&4)!=0)kinds|=CoreWebView2BrowsingDataKinds.Cookies;
     await p.ClearBrowsingDataAsync(kinds);
    }finally{views.Children.Remove(v);v.Dispose();}
   }
   if((mask&1)!=0)Trim25(period);
   return true;
  }finally{clearing25=false;}}
 }
 async void AskErase25(){
  int mask=choice25,period=period25;if(mask==0||clearing25||priv)return;
  string what=((mask&1)!=0?"Журнал LUMAKI · "+ages25[period]+"\n":"")+((mask&6)!=0?Categories25(mask&6)+" · всё время\n":"");
  if(MessageBox.Show(w,what+"\nТолько обычные окна этого локального профиля, без контейнеров. Именованные подборки, пароли, закладки, сеансы, вкладки и хранилища сайтов останутся."+((mask&4)!=0?" Удаление cookies может завершить вход.":""),"Удалить выбранные данные?",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
  try{
   if(!await Erase25(mask,period,true))throw new IOException();
   choice25=0;if(panel==28)ShowPanel(28);MessageBox.Show(w,"Выбранные данные очищены. Открытые сайты могут создавать их снова.");
  }catch(Exception err){if(err.Message==Busy26){MessageBox.Show(w,Busy26);return;}MessageBox.Show(w,"Очистка не завершена. Часть данных могла быть удалена. Проверьте раздел поддержки.");}
 }
 string Summary25(){
  string mode=priv?"InPrivate · журнал на диск не записывается":"Журнал · "+lists[2].Count+"   Закладки · "+lists[1].Count;
  return mode+"\n"+tracking+"\nСетевые правила · "+(blockAds?"вкл.":"выкл.")+"   Блокировок на вкладке · "+(current==null?0:current.Blocked)+"\nРазрешений · "+grants.Count+"   Предлагать сохранение паролей · "+(!priv&&savePasswords?"да":"нет");
 }
 void Privacy25Panel(){
  Get<TextBlock>("PanelTitle").Text="Данные и защита";
  Note(Summary25());
  Note("Защита WebView2 зависит от политик Windows. Проверка репутации может обращаться к Microsoft. Сайты видят IP и признаки устройства.");
  if(priv){Note("Закройте все приватные окна для завершения сеанса. Файлы загрузок останутся.");return;}
  Row("Очистить все данные сайтов (основной профиль)",AskFullSiteClear40);
  Row("Сохранённые подборки…",()=>ShowPanel(30));Note("Подборки хранятся отдельно от журнала и восстановления окон.");
  Note("Удалить сейчас");
  foreach(int k in new[]{1,2,4}){int bit=k;Row(((choice25&bit)!=0?"✓  ":"○  ")+Categories25(bit),()=>{choice25^=bit;ShowPanel(28);});}
  if((choice25&1)!=0)Row("Журнал · "+ages25[period25],()=>{period25=(period25+1)%4;ShowPanel(28);});
  if(choice25!=0)Row("Удалить выбранное…",AskErase25);
  Note("Именованные контейнеры очищаются отдельно. Период применим только к журналу LUMAKI, с точностью до минуты. Кэш и cookies удаляются за всё время. Открытые сайты могут создать их снова.");
  Note("При выходе · "+Categories25(exit25));
  foreach(int k in new[]{1,2,4}){int bit=k;Row(((exit25&bit)!=0?"✓  ":"○  ")+Categories25(bit)+"…",()=>AskExit25(bit));}
  Note("Последнее обычное окно профиля в LUMAKI 0.26 и новее. Для ручной очистки закройте другие процессы этого профиля. Сохранённые сеансы, адреса открытых вкладок и пароли остаются.");
 }
 Func<int,bool> confirmClose25;
 int Pending25(){return jobs.Count(j=>{try{return Active(j)||CanContinue14(j);}catch{return false;}});}
 void Init25(){
  exit25=ReadPolicy25();
  confirmClose25=count=>MessageBox.Show(w,"Незавершённых загрузок · "+count+". При закрытии окна загрузки могут прерваться. Возобновление после выхода не гарантировано. Закрыть окно?","Загрузки LUMAKI",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)==MessageBoxResult.Yes;
  var sibling=Peers25().FirstOrDefault(b=>b!=this);
  if(sibling!=null)strict=sibling.strict;
  w.Closing+=(s,e)=>{
   if(doneExit25||e.Cancel)return;
   if(leaving25||clearing25){e.Cancel=true;return;}
   int count=Pending25();
   if(count>0&&!confirmClose25(count)){e.Cancel=true;return;}
   if(priv||Peers25().Any(b=>b!=this))return;
   exit25=ReadPolicy25();if(exit25==0)return;
   try{closing26=Begin26(true);if(closing26==null)return;}
   catch{e.Cancel=true;MessageBox.Show(w,Busy26);return;}
   e.Cancel=true;leaving25=true;w.IsEnabled=false;
   Finish25();
  };
 }
 async void Finish25(){
  await Task.Yield();
  try{
   if(!await Erase25(exit25,0,true))throw new IOException();
   doneExit25=true;
  }catch{
   w.IsEnabled=true;
   doneExit25=MessageBox.Show(w,"Не удалось завершить очистку. Часть данных могла быть удалена. Выйти без повторной попытки?","Данные LUMAKI",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)==MessageBoxResult.Yes;
  }
  leaving25=false;w.IsEnabled=true;if(doneExit25)w.Close();else if(closing26!=null){closing26.Dispose();closing26=null;}
 }

 static string CleanLink25(string url){
  if(string.IsNullOrEmpty(url)||url.Length>4096||!Web(url)||url.Any(c=>Char.IsWhiteSpace(c)||Char.GetUnicodeCategory(c)==System.Globalization.UnicodeCategory.Format))return null;
  int hash=url.IndexOf('#');string main=hash<0?url:url.Substring(0,hash),fragment=hash<0?"":url.Substring(hash);
  if(fragment.IndexOfAny(new[]{'=','&','?','%'})>=0)return null;
  int q=main.IndexOf('?');if(q<0||main.IndexOf(';',q)>=0)return null;
  var left=new List<string>();bool trimmed=false;
  foreach(string part in main.Substring(q+1).Split('&')){
   if(part.Length==0)return null;
   string key=part.Split('=')[0].ToLowerInvariant();
   if(key.Length==0||key.Length>80||key.Any(c=>!(c>='a'&&c<='z'||c>='0'&&c<='9'||c=='_'||c=='-'||c=='.')))return null;
   if(key.Contains("sign")||key.Contains("token")||key.Contains("auth")||key.Contains("secret")||key.Contains("session")||key.Contains("password")||key.Contains("key")||key=="code"||key=="sig"||key=="state"||key=="sid"||key.StartsWith("x-amz-")||key.StartsWith("x-goog-"))return null;
   if(key=="fbclid"||key=="gclid"||key=="msclkid"||key=="utm_source"||key=="utm_medium"||key=="utm_campaign"||key=="utm_term"||key=="utm_content"||key=="utm_id")trimmed=true;
   else left.Add(part);
  }
  string result=main.Substring(0,q)+(left.Count==0?"":"?"+string.Join("&",left))+fragment;
  return trimmed&&Web(result)?result:null;
 }
 string Url25(Tab t){return !tabs.Contains(t)||t.Closed?"":t.Deferred?t.Url:ready17(t)?Core(t).Source:"";}
 void Preview25(Tab t){
  string source=Url25(t),link=CleanLink25(source);
  if(link==null)return;
  ShowPanel(29);Get<TextBlock>("PanelTitle").Text="Чистая ссылка";
  Note("Удалены известные метки перехода. Проверьте весь адрес, включая фрагмент. В нём могут остаться личные данные.");
  var body=Note(link);body.TextWrapping=TextWrapping.Wrap;body.Foreground=Ink("#80F0B3");
  Row("Копировать результат",()=>{
   if(Url25(t)!=source){ShowPanel(-1);return;}
   try{Clipboard.SetText(link);ShowPanel(-1);}catch{Note("Буфер обмена недоступен.");}
  });Row("Отмена",()=>ShowPanel(-1));
 }
}