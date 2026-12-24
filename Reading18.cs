// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Markup;
using Microsoft.Web.WebView2.Wpf;
using Microsoft.Web.WebView2.Core;

using System.Threading.Tasks;
partial class Browser {
 class Book18 {
  public string Name,Site,Id;public DateTime Date;public int Length;
 }
 string shelf18{get{return Path.Combine(folder,"Reading18");}}
 string Hash18(string s){
  using(var h=System.Security.Cryptography.SHA256.Create())return BitConverter.ToString(h.ComputeHash(System.Text.Encoding.UTF8.GetBytes(s))).Replace("-","");
 }
 bool SafeFolder18(string dir){
  if(String.IsNullOrEmpty(dir)||dir.StartsWith(@"\\")||!Path.IsPathRooted(dir)||dir.IndexOf(':',2)>=0)return false;
  if(new DriveInfo(Path.GetPathRoot(dir)).DriveType!=DriveType.Fixed)return false;
  for(var d=new DirectoryInfo(dir);d!=null;d=d.Parent)
   if(!d.Exists||(d.Attributes&(FileAttributes.ReparsePoint|FileAttributes.Offline))!=0)return false;
  return true;
 }
 string BookFile18(string id){
  if(priv||!System.Text.RegularExpressions.Regex.IsMatch(id,@"\A[0-9A-F]{64}\z")||!SafeFolder18(shelf18))throw new InvalidDataException();
  string path=Path.Combine(shelf18,id+".txt");
  if(File.Exists(path)&&((File.GetAttributes(path)&(FileAttributes.ReparsePoint|FileAttributes.Offline))!=0||new FileInfo(path).Length>500000))throw new InvalidDataException();
  return path;
 }
 Book18 GetBook18(string id,out string body,bool details){
  body=null;
  using(var r=new StreamReader(BookFile18(id),new System.Text.UTF8Encoding(false,true),false)){
   var header=r.ReadLine();if(header==null||header.Length>640)throw new InvalidDataException();
   string[] a=header.Split('\t');int len;long ticks;
   if(a.Length!=5||a[0]!="LUMAKI18"||!int.TryParse(a[1],out len)||len<1||len>120000||!long.TryParse(a[2],out ticks)||a[3].Length>255||a[4].Length>160)throw new InvalidDataException();
   if(details){body=r.ReadToEnd();if(body.Length!=len||Hash18(a[3]+"\n"+body)!=id)throw new InvalidDataException();}
   return new Book18{Id=id,Name=a[4],Site=a[3],Length=len,Date=new DateTime(ticks,DateTimeKind.Utc)};
  }
 }
 List<Book18> Books18(){
  var rows=new List<Book18>();if(priv||!Directory.Exists(shelf18)||!SafeFolder18(shelf18))return rows;
  foreach(var f in Directory.EnumerateFiles(shelf18,"*.txt").Take(200)){
   try{string unused;rows.Add(GetBook18(Path.GetFileNameWithoutExtension(f),out unused,false));}catch{}
  }
  return rows.OrderByDescending(b=>b.Date).ToList();
 }
 string CleanReading18(string s){
  s=System.Text.RegularExpressions.Regex.Replace(s,@"(?i)(?:[a-z]{2,10}://|www\.)\S+|\S*[?#]\S+=\S*","[ссылка]");
  return new string(s.Where(c=>c=='\n'||(!Char.IsControl(c)&&!(c>=0x202a&&c<=0x202e||c>=0x2066&&c<=0x2069))).ToArray()).Trim();
 }
 bool CanRead18(Tab t,CoreWebView2 c,ulong nav,string src){
  return !priv&&!closing12&&current==t&&ready17(t)&&!t.Busy&&t.Error==""&&reader==null&&Page()&&t.Navigation14==nav&&Core(t)==c&&c.Source==src;
 }
 async Task<string> SaveReading18(){
  var t=current;var c=Core(t);if(c==null||!CanRead18(t,c,t.Navigation14,c.Source))return "Откройте обычную веб-страницу.";
  var nav=t.Navigation14;string src=c.Source,domain=new Uri(src).IdnHost;
  var raw=await Limit18(c.ExecuteScriptAsync(@"(()=>{
  const root=document.querySelector('article')||document.querySelector('main')||document.body;
  if(!root)return null;
  const bad='nav,footer,aside,form,script,style,noscript,iframe,object,embed,button,input,textarea,select,template,svg,[contenteditable],[hidden],[inert],[aria-hidden=true],[role=textbox]';
  let body='',title='',count=0,walked=0;
  for(const el of root.querySelectorAll('h1,h2,h3,h4,p,li,blockquote,pre')){
   if(++count>4000||walked>12000||body.length>=120000)break;
   if(el.closest(bad)||el.querySelector('li,p,h1,h2,h3,blockquote,pre')||!el.getClientRects().length)continue;
   const walker=document.createTreeWalker(el,NodeFilter.SHOW_TEXT);
   let node,line='';
   while(++walked<=12000&&(node=walker.nextNode())&&line.length<120000-body.length){
    let p=node.parentElement;if(!p||p.closest(bad)||!p.getClientRects().length)continue;
    if(p.checkVisibility&&!p.checkVisibility({opacityProperty:true,visibilityProperty:true,checkOpacity:true,checkVisibilityCSS:true}))continue;
    if(getComputedStyle(p).visibility!=='visible')continue;
    line+=node.data.slice(0,120000-body.length-line.length);
   }
   line=line.trim();if(!line)continue;
   if(!title&&el.tagName==='H1')title=line.slice(0,160);
   body+=line+'\n\n';
  }
  return [title||document.title.slice(0,160),body.slice(0,120000)];})()"),7000);
  if(!CanRead18(t,c,nav,src))return "Вкладка изменилась. Повторите сохранение.";
  var data=new System.Web.Script.Serialization.JavaScriptSerializer{MaxJsonLength=900000}.Deserialize<string[]>(raw);
  if(data==null||data.Length!=2||data[1].Length>120000)return "Текст статьи недоступен.";
  var title=SingleLine12(CleanReading18(data[0]),160).Replace('\t',' ');if(title=="")title=domain;
  var body=CleanReading18(data[1]);if(body.Length<10||body.Length>120000)return "Не удалось выделить текст статьи.";
  string id=Hash18(domain+"\n"+body);
  Directory.CreateDirectory(shelf18);string file=BookFile18(id);
  if(File.Exists(file))return "Уже в библиотеке.";
  if(Directory.EnumerateFiles(shelf18,"*.txt").Take(100).Count()>=100)return "Уже 100 статей. Удалите ненужную.";
  Write16(file,"LUMAKI18\t"+body.Length+"\t"+DateTime.UtcNow.Ticks+"\t"+domain+"\t"+title+"\n"+body);
  return "Сохранено для чтения.";
 }
 void OpenBook18(Book18 book){
  if(priv)return;
  try{
   string body;var data=GetBook18(book.Id,out body,true);
   ShowPanel(-1);CloseReader();HidePrefs();End17();Hide15();if(!current.Home||current.View!=null||current.Deferred||current.Draft!="")NewTab();
   start.Visibility=Visibility.Collapsed;
   Display18("ОФЛАЙН    ·    "+data.Site+"    ·    "+data.Date.ToLocalTime().ToString("dd.MM.yyyy")+"\n\n"+(body.StartsWith(data.Name)?"":data.Name+"\n\n")+body);ReadPosition19(data.Id);
  }catch{Note("Не удалось прочитать сохранённую статью.");}
 }
 void Delete18(Book18 b){
  if(priv)return;
  string body;GetBook18(b.Id,out body,true);var path=BookFile18(b.Id);File.Delete(path);if(File.Exists(path+".position"))File.Delete(path+".position");
 }
 void Shelf18(){
  Get<TextBlock>("PanelTitle").Text="Для чтения";if(priv){Note("Библиотека доступна только в обычном окне.");return;}
  if(Page()&&reader==null){
   var save=ActionButton("Сохранить для чтения",async ()=>{
    string result;try{result=await SaveReading18();}catch{result="Не удалось сохранить статью.";}
    if(!closing12&&panel==19){ShowPanel(19);Note(result).Foreground=Ink("#87F2C0");}
   });((TextBlock)save.Content).MaxWidth=240;save.Foreground=Ink("#88F5BC");save.Background=Ink("#233D36");Items.Children.Add(save);
  }
  Note("Только текст · локально без шифрования. Не сохраняйте личные сведения.");
  Note("Поиск по названию или домену");var box=new TextBox{Margin=new Thickness(4,6,4,8),Padding=new Thickness(9,7,9,7),Background=Ink("#12121B"),Foreground=Brushes.White,BorderThickness=new Thickness(0),ToolTip="Название или домен",MaxLength=100};
  System.Windows.Automation.AutomationProperties.SetName(box,"Поиск статей");Items.Children.Add(box);
  var deep=new CheckBox{Content="Искать и в тексте",Foreground=Ink("#A6EFCB"),Margin=new Thickness(6,4,6,10)};Items.Children.Add(deep);
  var resultList=new StackPanel();Items.Children.Add(resultList);
  List<Book18> books;try{books=Books18();}catch{Note("Папка статей недоступна.");return;}
  Action render=async ()=>{
   var version=System.Threading.Interlocked.Increment(ref findBooks19);
   resultList.Children.Clear();
   string term=box.Text.Trim();var hits=books.Where(q=>(q.Name+" "+q.Site).IndexOf(term,StringComparison.OrdinalIgnoreCase)>=0).ToList();
   if(term!=""&&deep.IsChecked==true){
    await Task.Delay(280);if(version!=findBooks19)return;
    hits=await FindBooks19(books,term,version);if(version!=findBooks19)return;
   }
   foreach(var b in hits){
    var block=new StackPanel{Margin=new Thickness(0,4,0,6)};
    var open=ActionButton(b.Name,()=>OpenBook18(b));open.ToolTip=b.Name;((TextBlock)open.Content).MaxWidth=205;open.HorizontalContentAlignment=HorizontalAlignment.Left;
    var row=new DockPanel();var remove=ActionButton("×",()=>{if(MessageBox.Show(w,"Удалить локальную копию «"+b.Name+"»?","LUMAKI",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes)try{Delete18(b);ShowPanel(19);}catch{Note("Статья недоступна.");}});
    remove.ToolTip="Удалить статью";DockPanel.SetDock(remove,Dock.Right);row.Children.Add(remove);row.Children.Add(open);block.Children.Add(row);
    block.Children.Add(new TextBlock{Text=b.Site+"   ·   "+b.Date.ToLocalTime().ToString("dd.MM.yy")+"   ·   "+b.Length+" зн.",Foreground=Ink("#C3BECD"),TextTrimming=TextTrimming.CharacterEllipsis,FontSize=12,Margin=new Thickness(9,3,3,3)});
    resultList.Children.Add(block);
   }
   if(resultList.Children.Count==0)resultList.Children.Add(new TextBlock{Text=books.Count==0?"Сохранённых статей пока нет":"Ничего не найдено",Margin=new Thickness(8),Foreground=Brushes.LightGray});
  };
  box.TextChanged+=delegate{render();};deep.Click+=delegate{render();};render();
 }
}