// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Automation;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Threading.Tasks;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
partial class Browser {

 static readonly string[] kinds16={"bookmarks.tsv","options.tsv","appearance.tsv","spaces.tsv"};
 static readonly string[] labels16={"Закладки","Настройки","Оформление","Рабочие пространства"};
 const int max16=4194304;
 static Encoding utf16safe=new UTF8Encoding(false,true);
 class Pack16{
  public Dictionary<string,string> Texts=new Dictionary<string,string>();
  public List<Entry> Marks=new List<Entry>();public List<Set15> Desks=new List<Set15>();
  public int[] Options,Look;public int[][] Styles;
  public string[] Colors;public int Skipped;
 }
 static void Require16(bool ok){if(!ok)throw new InvalidDataException("Неверный формат, размер или контрольная сумма.");}
 static string Digest16(byte[] value){using(var hash=SHA256.Create())return BitConverter.ToString(hash.ComputeHash(value)).Replace("-","");}
 static bool PortableUrl16(string value){
  if(!Web(value)||value.Length>4096||value.IndexOfAny(new[]{'?','#','\\','@',';'})>=0)return false;
  try{
   var parsed=new Uri(value);if(String.IsNullOrWhiteSpace(parsed.IdnHost))return false;var path=Uri.UnescapeDataString(parsed.AbsolutePath);
   return !path.Any(char.IsControl)&&!Regex.IsMatch(path,@"(?i)(token|session|password|passwd|reset|secret|oauth|authorize|auth/|magic[-_]?link|sign[-_]?in|api[-_]?key|invite/|[a-z0-9_-]{32,}|[:?@#;\\])",RegexOptions.CultureInvariant,TimeSpan.FromMilliseconds(150));
  }catch{return false;}
 }
 static string Safe16(string s,int length){
  Require16(s.Length<=length&&s==SingleLine12(s,length)&&!s.Contains(@":\")&&!s.Contains(@"\\")&&!s.Contains("file:///"));return s;
 }
 static string Pretty16(string s,int length){
  var v=SingleLine12(s,length);
  if(v.Contains(@":\")||v.Contains(@"\\")||v.IndexOf("file://",StringComparison.OrdinalIgnoreCase)>=0||v.Contains("://")||v.IndexOf("token=",StringComparison.OrdinalIgnoreCase)>=0)return "";
  return v;
 }
 static int[] Numbers16(string s,int[] max){
  var a=s.Split(',');Require16(a.Length==max.Length);var result=new int[a.Length];
  for(int i=0;i<a.Length;i++){int x;Require16(int.TryParse(a[i],System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out x)&&x>=0&&x<=max[i]);result[i]=x;}return result;
 }
 static int[] limits16={3,1,1,1,1,1,1,1,1,1,1};
 static int[] shapes16={4,2,3,72,130,3,3,3,2,1,1,3,4};
 static int Bit16(bool v){return v?1:0;}
 Pack16 Build16(int mask){
  Require16(!priv&&mask>0&&mask<=15);
  var data=new Dictionary<string,string>();int skipped=0;
  if((mask&1)!=0){
   var rows=new List<string>();
   foreach(var m in lists[1]){
    if(!PortableUrl16(m.Url)){skipped++;continue;}
    rows.Add(Pretty16(m.Group,64)+"\t"+Pretty16(m.Name,160)+"\t"+m.Url);
   }
   data[kinds16[0]]=String.Join("\n",rows);
  }
  if((mask&2)!=0)data[kinds16[1]]=String.Join(",",new[]{engine,Bit16(economy),Bit16(clock),Bit16(rail),Bit16(book),Bit16(homeBar15),Bit16(tabs15),Bit16(marks15),Bit16(past15),Bit16(vertical16),Bit16(mini16)});
  if((mask&4)!=0){
   var v=v11;
   data[kinds16[2]]=String.Join(",",styles10[0])+"\n"+String.Join(",",styles10[1])+"\n"+String.Join(",",new[]{v.season+1,v.pos,v.font,v.size,v.tiles,v.buttons,v.tabs,v.cards,v.dial,Bit16(v.logo),Bit16(v.links),shade,Array.IndexOf(art11,wallpaper)+1})+"\n"+(Hex11(v.color)?v.color:"")+"|"+(Hex11(v.second)?v.second:"");
  }
  if((mask&8)!=0){
   var rows=new List<string>();
   foreach(var set in ReadSets15())foreach(var page in set.Pages){
    if(!PortableUrl16(page.Url)||Pretty16(set.Name,46)==""){skipped++;continue;}
    rows.Add(Pretty16(set.Name,46)+"\t"+Pretty16(page.Group,64)+"\t"+page.Flags+"\t"+page.Url);
   }
   data[kinds16[3]]=String.Join("\n",rows);
  }
  var pack=Parse16(data);pack.Skipped=skipped;return pack;
 }
 static Pack16 Parse16(Dictionary<string,string> data){
  Require16(data.Count>0&&data.Keys.All(k=>kinds16.Contains(k))&&data.Values.Sum(v=>(long)utf16safe.GetByteCount(v))<max16-2048);
  Require16(!data.ContainsKey(kinds16[1])||data[kinds16[1]].Length<100);var pack=new Pack16{Texts=data};string value;
  if(data.TryGetValue(kinds16[0],out value)&&value!=""){
   var seen=new HashSet<string>();
   using(var reader=new StringReader(value)){
    string row;int n=0;while((row=reader.ReadLine())!=null){
     Require16(++n<=10000&&row.Length<=4500);var a=row.Split('\t');Require16(a.Length==3&&PortableUrl16(a[2]));
     if(seen.Add(new Uri(a[2]).AbsoluteUri))pack.Marks.Add(new Entry(Safe16(a[1],160)==""?new Uri(a[2]).IdnHost:a[1],a[2]){Group=Safe16(a[0],64)});
    }
   }
  }
  if(data.TryGetValue(kinds16[1],out value))pack.Options=Numbers16(value,limits16);
  if(data.TryGetValue(kinds16[2],out value)){
   Require16(value.Length<600);var a=value.Split('\n');Require16(a.Length==4);
   var limits=new[]{2,5,2,2,32,100,1,2,1}.Concat(Enumerable.Repeat(new[]{4,100,26,2,360},4).SelectMany(x=>x)).ToArray();
   pack.Styles=new[]{Numbers16(a[0],limits),Numbers16(a[1],limits)};Require16(pack.Styles.All(s=>s[4]>=12));
   var l=pack.Look=Numbers16(a[2],shapes16);Require16(l[3]>=26&&l[4]>=86);
   pack.Colors=a[3].Split('|');Require16(pack.Colors.Length==2&&pack.Colors.All(c=>c==""||Hex11(c)));
  }
  if(data.TryGetValue(kinds16[3],out value)&&value!=""){
   using(var reader=new StringReader(value)){
    string row;while((row=reader.ReadLine())!=null){
     Require16(row.Length<=4500);var a=row.Split('\t');Require16(a.Length==4&&Safe16(a[0],46).Trim()!=""&&a[2].Length<=3&&a[2].All(c=>"pac".Contains(c))&&PortableUrl16(a[3]));
     var set=pack.Desks.FirstOrDefault(s=>s.Name.Equals(a[0],StringComparison.OrdinalIgnoreCase));
     if(set==null){Require16(pack.Desks.Count<40);set=new Set15{Name=a[0]};pack.Desks.Add(set);}
     Require16(set.Pages.Count<60);set.Pages.Add(new Entry("",a[3]){Group=Safe16(a[1],64),Flags=a[2]});
    }
   }
  }
  return pack;
 }
 static void PackStream16(Stream output,Pack16 data){
  using(var zip=new ZipArchive(output,ZipArchiveMode.Create,true)){
   var manifest="LUMAKI-LOCAL-1";
   foreach(var row in data.Texts){
    var bytes=utf16safe.GetBytes(row.Value);manifest+="\n"+row.Key+"\t"+Digest16(bytes);
    using(var file=zip.CreateEntry(row.Key,CompressionLevel.NoCompression).Open())file.Write(bytes,0,bytes.Length);
   }
   var m=utf16safe.GetBytes(manifest);using(var file=zip.CreateEntry("manifest.txt",CompressionLevel.NoCompression).Open())file.Write(m,0,m.Length);
  }
 }
 static Pack16 Unpack16(Stream input){
  Require16(input.CanSeek&&input.Length<=max16+2048&&input.Length>32);
  var files=new Dictionary<string,string>();
  using(var archive=new ZipArchive(input,ZipArchiveMode.Read,true)){
   Require16(archive.Entries.Count>=2&&archive.Entries.Count<=5);
   long total=0;
   foreach(var entry in archive.Entries){
    var name=entry.FullName;Require16((name=="manifest.txt"||kinds16.Contains(name))&&!files.ContainsKey(name));
    int attr=entry.ExternalAttributes,unix=(attr>>16)&0xF000;
    Require16((unix==0||unix==0x8000)&&(attr&0x410)==0);
    Require16(entry.Length>=0&&entry.Length<max16&&entry.CompressedLength<=max16&&entry.Length<=Math.Max(1024,100*entry.CompressedLength)&&(total+=entry.Length)<=max16);
    if(name=="manifest.txt"||name=="options.tsv"||name=="appearance.tsv")Require16(entry.Length<=1024);
    byte[] bytes=new byte[(int)entry.Length];
    using(var file=entry.Open()){
     int pos=0;while(pos<bytes.Length){int got=file.Read(bytes,pos,bytes.Length-pos);Require16(got>0);pos+=got;}Require16(file.ReadByte()==-1);
    }
    files.Add(name,utf16safe.GetString(bytes));
   }
  }
  Require16(files.ContainsKey("manifest.txt"));var manifest=files["manifest.txt"].Split('\n');files.Remove("manifest.txt");
  Require16(manifest.Length==files.Count+1&&manifest[0]=="LUMAKI-LOCAL-1");
  var seen=new HashSet<string>();
  foreach(var line in manifest.Skip(1)){var a=line.Split('\t');Require16(a.Length==2&&files.ContainsKey(a[0])&&seen.Add(a[0])&&Digest16(utf16safe.GetBytes(files[a[0]]))==a[1]);}
  return Parse16(files);
 }

 static void LocalFile16(string path,bool existing){
  Require16(path!=null&&Path.IsPathRooted(path)&&path.Length<240&&SafeTarget12(path)&&CheckFolder14(Path.GetDirectoryName(path))&&path.EndsWith(".lumaki",StringComparison.OrdinalIgnoreCase));
  if(existing){var f=new FileInfo(path);Require16(f.Exists&&f.Length<=max16+2048&&(f.Attributes&(FileAttributes.ReparsePoint|FileAttributes.Offline))==0);}
 }
 static void Export16(string path,Pack16 pack){
  LocalFile16(path,false);Require16(!File.Exists(path));
  string tmp=path+"."+Guid.NewGuid().ToString("N");
  try{
   using(var s=new FileStream(tmp,FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None)){
    PackStream16(s,pack);s.Flush(true);s.Position=0;Unpack16(s);
   }
   File.Move(tmp,path);
  }finally{if(File.Exists(tmp))File.Delete(tmp);}
 }
 static Pack16 Open16(string path){LocalFile16(path,true);using(var s=File.OpenRead(path))return Unpack16(s);}
 static string Join16(IEnumerable<string> data){return String.Join(Environment.NewLine,data.Select(x=>x))+(data.Any()?Environment.NewLine:"");}
 static bool PlainFile16(string f){return !File.Exists(f)||((File.GetAttributes(f)&(FileAttributes.ReparsePoint|FileAttributes.Offline))==0&&new FileInfo(f).Length<=16*1024*1024);}
 string ApplyTransfer16(Pack16 pack,bool replace,bool simulate=false,string localPaper20=null,bool? seasonal=null){
  Require16(!priv&&!windows.Any(b=>b!=this&&!b.priv&&b.folder==folder)&&CheckFolder14(folder));
  Flush10();Require16(!dirty10);
  var marks=lists[1].ToList();var files16=new Dictionary<string,string>();
  if(pack.Texts.ContainsKey(kinds16[0])){
   if(replace)marks.Clear();
   var seen=new HashSet<string>(marks.Select(m=>new Uri(m.Url).AbsoluteUri));
   marks.AddRange(pack.Marks.Where(m=>seen.Add(new Uri(m.Url).AbsoluteUri)));
   Require16(marks.Count<=10000);
   files16[FileName(1)]=Join16(marks.Select(e=>e.Name+"\t"+e.Url));
   files16[FileName(1)+".groups"]=Join16(marks.Select(e=>e.Url+"\t"+Clean(e.Group)+"\t"+Clean(e.Flags)));
  }
  if(pack.Texts.ContainsKey(kinds16[3])){
   var desks=replace?new List<Set15>():ReadSets15();
   var known=new HashSet<string>(desks.Select(d=>d.Name),StringComparer.OrdinalIgnoreCase);
   desks.AddRange(pack.Desks.Where(d=>known.Add(d.Name)));Require16(desks.Count<=40);
   files16[Archive15]=Join16(desks.SelectMany(d=>d.Pages.Select(e=>Record26(d,e))));
   Require16(utf16safe.GetByteCount(files16[Archive15])<=max16);
  }
  int[] o=pack.Options??new[]{engine,Bit16(economy),Bit16(clock),Bit16(rail),Bit16(book),Bit16(homeBar15),Bit16(tabs15),Bit16(marks15),Bit16(past15),Bit16(vertical16),Bit16(mini16)};
  var next=v11;var palette=styles10;int shadeNext=shade;var paper=wallpaper;
  if(pack.Look!=null){
   var json=new System.Web.Script.Serialization.JavaScriptSerializer();next=json.Deserialize<View11>(json.Serialize(v11));
   int[] l=pack.Look;
   next.season=l[0]-1;next.pos=l[1];next.font=l[2];next.size=l[3];next.tiles=l[4];next.buttons=l[5];next.tabs=l[6];next.cards=l[7];next.dial=l[8];next.logo=l[9]!=0;next.links=l[10]!=0;
   next.color=pack.Colors[0];next.second=pack.Colors[1];shadeNext=l[11];paper=localPaper20??(l[12]==0?"":art11[l[12]-1]);
   palette=pack.Styles;
   files16[LookFile10]=Join16(palette.Select(s=>String.Join(",",s)));
   files16[file11]=json.Serialize(next);
  }
  var style=palette[game?1:0];
  if(pack.Options!=null)files16[UiFile16]=""+o[9]+o[10]+Bit16(assistant16);
  if(pack.Options!=null||pack.Look!=null)files16[Path.Combine(folder,"settings03")]=Join16(new[]{o[0].ToString(),style[0].ToString(),(style[8]!=0).ToString(),restore.ToString(),(o[1]!=0).ToString(),(o[2]!=0).ToString(),paper,game.ToString(),strict.ToString(),(o[3]!=0).ToString(),shadeNext.ToString(),(o[4]!=0).ToString(),(o[5]!=0).ToString(),(o[6]!=0).ToString(),(o[7]!=0).ToString(),(o[8]!=0).ToString()});
  if(seasonal.HasValue)files16[SeasonSetting20]=seasonal.Value?"1":"0";Require16(files16.Count>0);
  string dir=Path.Combine(folder,"BeforeImport-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,6));
  Directory.CreateDirectory(dir);Require16(CheckFolder14(dir));
  foreach(var f in files16.Keys){
   Require16(Path.GetDirectoryName(f)==folder&&PlainFile16(f));
   if(File.Exists(f))File.Copy(f,Path.Combine(dir,Path.GetFileName(f)));
  }
  File.WriteAllLines(Path.Combine(dir,"contents.txt"),files16.Keys.Select(f=>Path.GetFileName(f)));
  using(Lock22()){
  Journal16(dir,files16.Keys);
  try{
   foreach(var pair in files16){
    Write16(pair.Key,pair.Value);Require16(File.ReadAllText(pair.Key)==pair.Value);
    if(simulate&&test)throw new IOException("Test rollback");
   }
   File.Delete(PendingImport16);
  }catch{Recover16();throw;}
  ImportDone22(files16);}
  if(pack.Texts.ContainsKey(kinds16[0])){lists[1]=marks;index15=null;Hide15();Bar();RefreshStar();}
  if(pack.Texts.ContainsKey(kinds16[3]))desk16="";
  engine=o[0];economy=o[1]!=0;clock=o[2]!=0;rail=o[3]!=0;book=o[4]!=0;homeBar15=o[5]!=0;tabs15=o[6]!=0;marks15=o[7]!=0;past15=o[8]!=0;vertical16=o[9]!=0;mini16=o[10]!=0;
  if(seasonal.HasValue)calendar20=seasonal.Value;if(pack.Look!=null){v11=next;styles10=palette;theme=style[0];compact=style[8]!=0;wallpaper=paper;shade=shadeNext;LoadWall();}
  index15=null;Adjust16();if(pack.Look!=null||pack.Options!=null)Apply();return dir;
 }
 string Summary16(Pack16 pack){
  var items=new List<string>();
  if(pack.Texts.ContainsKey(kinds16[0]))items.Add("Закладки  ·  "+pack.Marks.Count);
  if(pack.Options!=null)items.Add("Поиск, экономия и панели");
  if(pack.Look!=null)items.Add("Оформление двух режимов");
  if(pack.Texts.ContainsKey(kinds16[3]))items.Add("Пространства  ·  "+pack.Desks.Count+"  /  страниц "+pack.Desks.Sum(d=>d.Pages.Count));
  if(pack.Skipped>0)items.Add("Пропущены адреса  ·  "+pack.Skipped);
  return String.Join("\n",items);
 }
 void Backup16(Pack16 incoming=null){
  if(priv)return;
  Items.Children.Clear();Get<TextBlock>("PanelTitle").Text=incoming==null?"Перенос данных":"Предпросмотр";
  Note(incoming==null?"Выберите, что перенести на другой ПК. Файл .lumaki без шифрования.":"Отметьте только нужные категории. Адреса откроются по вашему выбору.");
  
  var summary=Note("");summary.Foreground=Ink("#8DFFC1");
  int mask=0;
  Func<Pack16> selected=()=>incoming==null?Build16(mask):Parse16(incoming.Texts.Where(k=>(mask&(1<<Array.IndexOf(kinds16,k.Key)))!=0).ToDictionary(k=>k.Key,k=>k.Value));
  Action refresh=()=>{try{summary.Text=mask==0?"Категории не выбраны":Summary16(selected());}catch{summary.Text="Проверьте размеры или состав данных.";}}; 
  for(int i=0;i<4;i++){
   int bit=1<<i;if(incoming!=null&&!incoming.Texts.ContainsKey(kinds16[i]))continue;
   if(i==0||incoming!=null)mask|=bit;
   var label=labels16[i];var check=ActionButton("",()=>{});check.FontSize=13;check.Margin=new Thickness(3,2,3,2);check.Padding=new Thickness(6,6,6,6);Items.Children.Add(check);Action update=()=>{bool on=(mask&bit)!=0;check.Content=(on?"✓    ":"○    ")+label;check.Foreground=Ink(on?"#9FF7C5":"#CCC5DE");check.Background=Ink(on?"#203832":"#2A2938");AutomationProperties.SetName(check,label+(on?" выбрано":" не выбрано"));};update();
   check.Click+=delegate{mask^=bit;update();refresh();};
  }
  refresh();
  var warning=Note("Без шифрования. Названия и ссылки могут быть личными. Пропускаются параметры, фрагменты и похожие на ключи адреса. Пароли, журнал, заметки и локальные картинки не переносятся.");warning.Foreground=Ink("#FFB6D5");
  var status=Note("");status.Margin=new Thickness(2);
  if(incoming==null){
   Row("Создать файл…",()=>{
    if(mask==0)return;
    try{
     var pack=selected();
     var dialog=new Microsoft.Win32.SaveFileDialog{FileName="LUMAKI-"+DateTime.Now.ToString("yyyy-MM-dd-HHmmss"),DefaultExt=".lumaki",DereferenceLinks=false,Filter="LUMAKI|*.lumaki",AddExtension=true,OverwritePrompt=true};
     if(dialog.ShowDialog(w)!=true)return;
     LocalFile16(dialog.FileName,false);if(File.Exists(dialog.FileName)){status.Text="Нужно новое имя файла.";return;}
     if(MessageBox.Show(w,Summary16(pack)+"\n\nСохранить без шифрования? Не передавайте файл посторонним.","Перенос данных",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
     Export16(dialog.FileName,pack);status.Text="Готово. Контрольные суммы сверены.";
    }catch{status.Text="Не удалось сохранить копию. Выберите новую запись на локальном диске (до 4 МиБ).";}
   });
   Row("Открыть копию…",()=>{
    var d=new Microsoft.Win32.OpenFileDialog{Filter="LUMAKI|*.lumaki",Multiselect=false,DereferenceLinks=false};
    try{if(d.ShowDialog(w)==true)Backup16(Open16(d.FileName));}catch{status.Text="Копия не прошла проверку. Нужен локальный файл LUMAKI до 4 МиБ.";}
   });
  }else{
   Note("Объединение сохраняет ваши закладки и одноимённые наборы. Выбранные настройки и оформление заменяются в обоих режимах. Исходные файлы останутся в локальной папке профиля.");
   Action<bool> commit=replace=>{
    if(mask==0)return;
    try{
     var pack=selected();
     if(replace&&((pack.Texts.ContainsKey(kinds16[0])&&pack.Marks.Count==0)||(pack.Texts.ContainsKey(kinds16[3])&&pack.Desks.Count==0))){status.Text="Снимите выделение с пустых списков перед заменой.";return;}
     if(MessageBox.Show(w,Summary16(pack)+(replace?"\nЗаменить выбранные категории? Отсутствующие записи будут удалены.":"\nОбъединить списки и применить выбранные настройки?"),"Подтвердите импорт",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
     var saved=ApplyTransfer16(pack,replace);Backup16();Note("Импорт завершён. Предыдущие файлы — "+Path.GetFileName(saved));
    }catch{status.Text="Не удалось применить копию. Закройте другие окна этого профиля и проверьте файл.";}
   };
   Row("Объединить…",()=>commit(false));Row("Заменить…",()=>commit(true));Row("Отмена",()=>Backup16());
  }
  Get<ScrollViewer>("SideScroll").ScrollToTop();
 }
}