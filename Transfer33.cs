// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Net;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

partial class Browser {
 static bool External33(string[] args){
  if(args.Length!=2||args[0]!="--url")return false;
  string s=args[1];
  return Web(s)&&s.Length<=8192&&s.IndexOf('"')<0&&!s.Any(char.IsWhiteSpace)&&Uri.IsWellFormedUriString(s,UriKind.Absolute)&&
   !Regex.IsMatch(s,@"%(00|0a|0d)",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
 }
 static bool Accept33(string s){
  if(s.Length>4096||!External33(new[]{"--url",s})||s.Contains("%25"))return false;
  var plain=Uri.UnescapeDataString(s);
  if(plain.Any(c=>char.IsControl(c)||char.GetUnicodeCategory(c)==System.Globalization.UnicodeCategory.Format))return false;
  if(Regex.IsMatch(plain,@"(?i)token|session|password|passwd|secret|oauth|authoriz|signature|signed|(?:^|[^\p{L}])(?:code|sig|state|auth|jwt|key|sid|pwd|api[-_]?key|credential|reset|invite|login|ticket)(?:[^\p{L}]|$)|[a-z0-9_-]{32,}|[\\;@]",RegexOptions.CultureInvariant,TimeSpan.FromMilliseconds(100)))return false;
  return true;
 }
 class Plan33{
  public List<Entry> add=new List<Entry>();
  public int duplicate,blocked;
  public string stamp;
  public string Summary(){
   return "Добавить · "+add.Count+"     Папок · "+add.Select(x=>x.Group).Where(x=>x!="").Distinct().Count()+
    "\nПовторов в папке · "+duplicate+"\nПропущено по фильтру · "+blocked;
  }
 }
 static string Main33(IEnumerable<Entry> marks){return Join16(marks.Select(a=>a.Name+"\t"+a.Url+"\t"+Clean(a.Group)+"\t"+Clean(a.Flags)));}
 string Mark33(){return Stamp22(Main33(lists[1]));}
 static string Label33(string s,int n){
  string v=new string(s.Where(c=>!char.IsControl(c)&&char.GetUnicodeCategory(c)!=System.Globalization.UnicodeCategory.Format).Take(n).ToArray()).Trim();
  if(v.Length>0&&char.IsHighSurrogate(v[v.Length-1]))v=v.Substring(0,v.Length-1);
  return v;
 }
 Plan33 Read33(string path){
  Require16(!priv);Require16(path!=null&&Path.IsPathRooted(path)&&path.Length<240&&SafeTarget12(path)&&CheckFolder14(Path.GetDirectoryName(path))&&File.Exists(path)&&(File.GetAttributes(path)&(FileAttributes.ReparsePoint|FileAttributes.Offline))==0);
  string ext=Path.GetExtension(path).ToLowerInvariant();bool lines=ext==".txt"||ext==".uris";
  Require16(lines||ext==".htm"||ext==".html");
  string raw;
  using(var f=File.OpenRead(path)){
   Require16(f.Length>0&&f.Length<=4194304);
   using(var r=new StreamReader(f,new UTF8Encoding(false,true),false))raw=r.ReadToEnd().TrimStart('\uFEFF');
  }
  Require16(!raw.Contains('\0'));
  var plan=new Plan33{stamp=Mark33()};
  var known=new HashSet<string>(lists[1].Select(a=>a.Group+"\t"+a.Url),StringComparer.Ordinal);
  int count=0;
  Action<string,string,string> add=(u,n,g)=>{
   if(++count>20000)throw new IOException("Не более 20 000 ссылок за один импорт.");
   if(!Accept33(u)){plan.blocked++;return;}
   if(!known.Add(g+"\t"+u)){plan.duplicate++;return;}
   n=Label33(n,150);
   plan.add.Add(new Entry(n==""?new Uri(u).IdnHost:n,u){Group=g});
   Require16(plan.add.Count+lists[1].Count<=20000);
  };
  if(lines){
   using(var r=new StringReader(raw)){
    string line;
    while((line=r.ReadLine())!=null){
     string u=line.Trim();if(u==""||u.StartsWith("#"))continue;
     if(u.Contains(",")||u.Contains("\t")||!Web(u))throw new IOException("Нужен список HTTP(S) по одному адресу в строке, без CSV и полей учётных записей.");
     add(u,"","");
    }
   }
  }else{
   if(raw.IndexOf("NETSCAPE-Bookmark-file-1",StringComparison.OrdinalIgnoreCase)<0)throw new IOException("Выберите экспорт закладок HTML из браузера.");
   var rx=new Regex(@"<h3\b[^>]*>(?<folder>[^<]*)</h3\s*>|(?<open><dl\b[^>]*>)|(?<close></dl\s*>)|<a\s+(?:[\w:-]+\s*=\s*(?:""[^""]*""|'[^']*')\s+)*href\s*=\s*(?<q>[""'])(?<url>[^""'<>]*)\k<q>[^>]*>(?<name>[^<]*)</a\s*>",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant,TimeSpan.FromMilliseconds(550));
   var levels=new List<string>();string pending="";int tokens=0;
   var timer=System.Diagnostics.Stopwatch.StartNew();
   foreach(Match m in rx.Matches(raw)){
    Require16(++tokens<=80000&&timer.ElapsedMilliseconds<4000);
    if(m.Groups["folder"].Success){pending=Label33(WebUtility.HtmlDecode(m.Groups["folder"].Value),64);continue;}
    if(m.Groups["open"].Success){Require16(levels.Count<64);levels.Add(pending);pending="";continue;}
    if(m.Groups["close"].Success){if(levels.Count>0)levels.RemoveAt(levels.Count-1);continue;}
    var group=String.Join(" / ",levels.Where(x=>x!=""));
    if(group.Length>64){plan.blocked++;continue;}
    add(WebUtility.HtmlDecode(m.Groups["url"].Value),WebUtility.HtmlDecode(m.Groups["name"].Value),group);
   }
  }
  Require16(count+plan.blocked>0);
  return plan;
 }
 bool Commit33(string stamp,List<Entry> next){
  if(priv||next.Count>20000||stamp!=Mark33())return false;
  string file=FileName(1),meta=file+".groups";
  try{
   using(Lock22()){
    foreach(string k in new[]{file,meta}){
     string prev;
     if(hold22.Contains(k)||!PlainFile16(k)|| (known22.TryGetValue(k,out prev)?!File.Exists(k)||Stamp22(ReadText22(k))!=prev:File.Exists(k)))return false;
    }
    // The primary TSV contains names, URLs and folders in one atomic replacement.
    string value=Main33(next);
    try{Persist22(file,value);}catch{if(!File.Exists(file)||ReadText22(file)!=value)throw;Warn22(file);}
    try{Persist22(meta,Join16(next.Select(a=>a.Url+"\t"+Clean(a.Group)+"\t"+Clean(a.Flags))));}catch{Warn22(meta);}
   }
  }catch{return false;}
  foreach(var b in windows.Concat(new[]{this}).Distinct().Where(b=>!b.priv&&b.folder==folder)){
   b.lists[1]=next;b.index15=null;
   if(b.folderPopup15!=null)b.folderPopup15.IsOpen=false;
   b.Bar();b.RefreshStar();if(b.panel==1)b.ShowPanel(1);
  }
  return true;
 }
 void Sheet33(string title){
  ShowPanel(29);Get<TextBlock>("PanelTitle").Text=title;
 }
 const string Conflict33="Список изменён или файл недоступен. Изменения не внесены. Откройте список заново.";
 bool Add33(Plan33 plan){return plan.add.Count>0&&Commit33(plan.stamp,lists[1].Concat(plan.add).ToList());}
 bool Undo33(Plan33 plan,string after){
  if(priv||Mark33()!=after||plan.add.Count==0)return false;
  var added=new HashSet<Entry>(plan.add);
  var keep=lists[1].Where(x=>!added.Contains(x)).ToList();
  return keep.Count+added.Count==lists[1].Count&&Commit33(after,keep);
 }
 void Preview33(Plan33 plan){
  if(priv)return;
  Sheet33("Перенос закладок");Note(plan.Summary()).Foreground=Ink("#67F5A4");
  Note("Один адрес в разных папках сохраняется. Сайты не открываются. Проверьте источник файла. Фильтр распознаёт только известные признаки токенов. Путь папки хранится как одно название до 64 знаков.");
  Row("Отмена",()=>Preferences(5));
  if(plan.add.Count>0)Row("Добавить · "+plan.add.Count,()=>{
   if(Add33(plan)){
    var after=Mark33();
    Sheet33("Импорт завершён");Note("Добавлено · "+plan.add.Count+"\nОтменить добавление можно до выхода из этой панели.");
    Row("К закладкам",()=>ShowPanel(1));
    Row("Отменить импорт…",()=>{
     if(MessageBox.Show(w,"Убрать только добавленные записи ("+plan.add.Count+")?","Перенос закладок",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
     if(Undo33(plan,after))ShowPanel(1);else{Sheet33("Отмена импорта");Note(Conflict33);}
    });
   }else{Sheet33("Перенос закладок");Note(Conflict33);}
  });
  foreach(var group in plan.add.GroupBy(x=>x.Group).Take(10)){
   Note((group.Key==""?"Без папки":group.Key)+"  ·  "+group.Count()).Foreground=Ink("#FF83BF");
   foreach(var x in group.Take(3))Note(x.Name+"\n"+new Uri(x.Url).IdnHost);
  }
  if(plan.add.Count>3)Note("Выдержка · до 10 папок и 3 закладок в каждой.");
 }
 int Import(string file,bool preview=false){
  var plan=Read33(file);
  if(preview){Preview33(plan);return 0;}
  Require16(test);return Add33(plan)?plan.add.Count:0;
 }
 class Duplicates33{
  public string stamp;
  public List<Entry[]> groups;
  public HashSet<Entry> selected=new HashSet<Entry>();
  public bool Toggle(Entry[] group,Entry x){
   if(!group.Contains(x))return false;
   if(selected.Remove(x))return true;
   if(group.Count(a=>!selected.Contains(a))<=1)return false;
   return selected.Add(x);
  }
 }
 Duplicates33 Find33(){
  Require16(!priv);
  return new Duplicates33{stamp=Mark33(),groups=lists[1].GroupBy(x=>x.Url,StringComparer.Ordinal).Where(g=>g.Count()>1).Select(g=>g.ToArray()).ToList()};
 }
 bool Drop33(Duplicates33 d,bool confirmed){
  if(!confirmed||priv||d.selected.Count==0||d.groups.Any(g=>g.All(d.selected.Contains)))return false;
  var next=lists[1].Where(e=>!d.selected.Contains(e)).ToList();
  return lists[1].Count-next.Count==d.selected.Count&&Commit33(d.stamp,next);
 }
 void Dups33(Duplicates33 d,int n=0,int start=0){
  if(priv)return;
  Sheet33("Дубликаты закладок");
  Row("Отмена",()=>Preferences(5));
  if(d.groups.Count==0){Note("Точных повторов не найдено.");return;}
  var g=d.groups[n];
  Note("Адрес "+(n+1)+" из "+d.groups.Count+"   ·   Копий "+g.Length).Foreground=Ink("#67F5A4");
  Note("Совпадает полный адрес, включая регистр, параметры и фрагмент. Отметьте лишние копии. Одна обязательно останется.");
  Note(g[0].Url);
  if(n>0)Row("← Предыдущий адрес",()=>Dups33(d,n-1));
  if(n+1<d.groups.Count)Row("Следующий адрес →",()=>Dups33(d,n+1));
  if(start>0)Row("↑ Выше",()=>Dups33(d,n,start-12));
  var msg=Note("На удаление · "+d.selected.Count);
  foreach(var e in g.Skip(start).Take(12)){
   var entry=e;
   var pick=new CheckBox{Content=Text((entry.Group==""?"Без папки":entry.Group)+"\n"+entry.Name),IsChecked=d.selected.Contains(entry),Margin=new Thickness(6),ToolTip=entry.Name};
   pick.Click+=delegate{
    bool changed=d.Toggle(g,entry);pick.IsChecked=d.selected.Contains(entry);
    msg.Text=changed?"На удаление · "+d.selected.Count:"Сохраните хотя бы одну копию.";
   };Items.Children.Add(pick);
  }
  if(start+12<g.Length)Row("↓ Ещё копии",()=>Dups33(d,n,start+12));
  Row("Проверить выбор…",()=>{
   if(d.selected.Count==0){msg.Text="Сначала отметьте лишние копии.";return;}
   var review=String.Join("\n",d.selected.Take(5).Select(x=>Label33(x.Group+" / "+x.Name,55)));
   if(MessageBox.Show(w,review+(d.selected.Count>5?"\n…":"")+"\n\nУдалить выбранные копии во всех просмотренных группах ("+d.selected.Count+")?","Дубликаты закладок",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
   if(Drop33(d,true))ShowPanel(1);else{Sheet33("Дубликаты закладок");Note(Conflict33);}
  });
 }
}
