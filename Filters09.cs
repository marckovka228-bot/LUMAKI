// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
partial class Browser {
 const string Source09="https://easylist.to/easylist/easylist.txt";
 static string D09(string name){return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,name);}
 string Custom09{get{return Path.Combine(folder,"EasyList.local");}}
 static IEnumerable<string> Read09(string path){
  if(new FileInfo(path).Length>6000000)throw new InvalidDataException();
  return File.ReadLines(path,new UTF8Encoding(false,true));
 }
 static bool Domain09(string s){
  if(s.Length<4||s.Length>253||s.IndexOf('.')<1)return false;
  int label=0;
  for(int i=0;i<s.Length;i++){
   char c=s[i];
   if(c=='.'){if(label==0||s[i-1]=='-')return false;label=0;continue;}
   if(!(c>='a'&&c<='z'||c>='0'&&c<='9'||c=='-'&&label>0)||++label>63)return false;
  }
  return label>0&&s[s.Length-1]!='-'&&!char.IsDigit(s[s.Length-1]);
 }
 partial class Network09 {
  public HashSet<string> hosts=new HashSet<string>(StringComparer.OrdinalIgnoreCase),deny=new HashSet<string>(StringComparer.OrdinalIgnoreCase),allow=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  public int ubo,easy;
  public string problem="";
  public int Parse(IEnumerable<string> lines){
   int before=deny.Count,depth=0,lines23=0;
   foreach(var raw in lines){
    if(++lines23>200000)throw new InvalidDataException();
    var s=raw.Trim();
    if(s.StartsWith("!#if ",StringComparison.Ordinal)){depth++;continue;}
    if(s=="!#endif"){if(depth==0)throw new InvalidDataException();depth--;continue;}
    if(s==""||s[0]=='!'||s[0]=='[')continue;
    if(depth>0){conditional24++;skipped23++;continue;}
    if(s.Length<5||s.Length>2048){other24++;skipped23++;continue;}
    bool white=s.StartsWith("@@||",StringComparison.Ordinal);
    if(white||s.StartsWith("||",StringComparison.Ordinal)){
     if(Rule23(s,white))accepted23++;else skipped23++;
    }else if(Cosmetic11(s))accepted23++;else{skipped23++;if(s.Contains("##")||s.Contains("#@#"))cosmetic24++;else other24++;}
   }
   if(depth!=0)throw new InvalidDataException();
   return deny.Count-before;
  }
  public void ReadBase(){
   foreach(var line in PinnedRead40("rules09.txt")){
    if(!line.StartsWith("127.0.0.1 ",StringComparison.Ordinal))continue;
    var h=line.Substring(10).Trim().ToLowerInvariant();if(Domain09(h))hosts.Add(h);
   }
   foreach(string file in new[]{"uAssets-ads.txt","uAssets-privacy.txt"})ubo+=Parse(PinnedRead40(file));
  }
  IEnumerable<string> Valid13(IEnumerable<string> lines){
   int count=0;bool title=false,version=false;string last="";
   foreach(var s in lines){
    ++count;
    if(count>200000||s.Length>32768||s.IndexOf('\0')>=0||count==1&&s!="[Adblock Plus 2.0]")throw new InvalidDataException();
    if(count<=15){Version23(s);title|=s=="! Title: EasyList";version|=s.StartsWith("! Version: ",StringComparison.Ordinal);}
    if(!String.IsNullOrWhiteSpace(s))last=s;
    yield return s;
   }
   if(count<10000||!title||!version||!last.StartsWith("! *** easylist:",StringComparison.Ordinal))throw new InvalidDataException();
  }
  public void Easy(IEnumerable<string> lines){
   // A candidate becomes active only after exhausting and validating the stream.
   easy=Parse(Valid13(lines));if(easy<10000||easy>140000)throw new InvalidDataException();
  }
  public bool Block(string host,string kind=null){
   return Matches23(Host23(host),kind);
  }
 }
 static readonly Lazy<Network09> built09=new Lazy<Network09>(()=>Load09(null));
 static Network09 Load09(string file){
  var f=new Network09();try{f.ReadBase();f.Easy(file==null?PinnedRead40("EasyList.txt"):Read09(file));}
  catch(Exception){if(file!=null)return built09.Value;f=new Network09();f.problem="Файлы недоступны. Используется короткий встроенный список.";}return f;
 }
 Task<Network09> filtersReady12;
 Network09 currentRules12;
 Network09 network{get{return currentRules12??filtersReady12.GetAwaiter().GetResult();}set{currentRules12=value;}}
 bool AdHost(string host){return network.Block(host);}
 void InitFilters09(){
  filtersReady12=Task.Run(()=>FilterFixture40()&&!priv&&File.Exists(Custom09)?Load09(Custom09):built09.Value);
 }
 static bool updating09;
 static byte[] Fetch09(){
  var req=(HttpWebRequest)WebRequest.Create(Source09);
  req.Timeout=30000;req.ReadWriteTimeout=12000;req.AllowAutoRedirect=false;
  req.AutomaticDecompression=DecompressionMethods.GZip|DecompressionMethods.Deflate;
  var started=DateTime.UtcNow;
  using(var res=(HttpWebResponse)req.GetResponse())using(var input=res.GetResponseStream())using(var data=new MemoryStream()){
   if(res.StatusCode!=HttpStatusCode.OK||res.ContentLength>6000000)throw new InvalidDataException();
   byte[] buf=new byte[16384];int n;
   while((n=input.Read(buf,0,buf.Length))>0){
    if(data.Length+n>6000000||DateTime.UtcNow-started>TimeSpan.FromSeconds(65))throw new InvalidDataException();
    data.Write(buf,0,n);
   }
   return data.ToArray();
  }
 }
 Network09 Replace09(byte[] bytes,bool rollback=false){
   if(!FilterFixture40())throw new InvalidOperationException("Signed filter updates not configured");
  if(bytes.Length>6000000)throw new InvalidDataException();
  var path=Custom09;var temp=path+Guid.NewGuid().ToString("N")+".tmp";
  try{
   File.WriteAllBytes(temp,bytes);
   var next=new Network09();next.ReadBase();next.Easy(Read09(temp));if(!rollback&&next.revision23<network.revision23)throw new InvalidDataException();
   if(File.Exists(path))File.Replace(temp,path,path+".bak");else File.Move(temp,path);return next;
  }finally{if(File.Exists(temp))File.Delete(temp);}
 }
 async void Update09(bool rollback){
   if(!FilterFixture40()){MessageBox.Show(w,FilterState40());return;}
  if(priv||updating09)return;
  if(MessageBox.Show(w,rollback?"Вернуть предыдущий список EasyList?":"Загрузить EasyList с easylist.to по HTTPS для этого пространства? История не передаётся.","Фильтры",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
  updating09=true;
  try{
   var next=await Task.Run(()=>Replace09(rollback?Local23(File.Exists(Custom09+".bak")?Custom09+".bak":D09("EasyList.txt")):Fetch09(),rollback));
   foreach(var b in windows.Where(b=>!b.priv&&b.folder==folder))b.network=next;
   if(w.IsVisible){if(prefs)DrawPreferences();MessageBox.Show(w,"Фильтры обновлены. Перезагрузите страницы.");}
  }catch(Exception){if(w.IsVisible)MessageBox.Show(w,"Не удалось загрузить или проверить список. Действующие правила сохранены.");}
  finally{updating09=false;}
 }
 void FilterSettings09(){
   if(!FilterFixture40()){Setting(3,"Сетевые правила: проверенный комплект",network.Stats23()+"\n"+network.Reasons24()+"\n"+FilterState40(),"",null);return;}
  Setting(3,"Сетевые правила",network.problem+"uAssets · "+network.ubo+"   EasyList · "+network.easy+"   AdAway · "+network.hosts.Count+". Простые домены, отдельные типы запросов и скрытие блоков по классу или ID. Полный движок uBlock Origin не используется.",priv?"":"Обновить EasyList",priv?null:(Action)(()=>Update09(false)));
  Setting(3,"Разбор списков",network.Stats23()+"\n"+network.Reasons24()+"\nСтатистика относится к файлам правил. Адреса посещённых страниц не учитываются.","",null);
  if(!priv)Setting(3,"Импорт EasyList","Только полный локальный TXT. Предпросмотр до замены. Версия "+network.revision23+".","Выбрать файл…",Import23);
  if(!priv&&File.Exists(Custom09))Setting(3,"Откат списка","Вернуть предыдущий или базовый EasyList.","Вернуть",()=>Update09(true));
 }
}