// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.IO;
using System.Globalization;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
partial class Browser {
 class Card34 {
  public string id=Guid.NewGuid().ToString("N"),kind,key,name,text="";
  public long time;
  public Card34 Copy(){return (Card34)MemberwiseClone();}
  public string Encode(){return String.Join("\t",id,kind,key,name,text,time.ToString(CultureInfo.InvariantCulture));}
 }
 string Data34{get{return Path.Combine(folder,"organizer34.tsv");}}
 static bool Id34(string s){return s!=null&&Regex.IsMatch(s,@"\A[a-f0-9]{32}\z");}
 static bool Hash34(string s){return s!=null&&Regex.IsMatch(s,@"\A[A-F0-9]{64}\z");}
 static bool Valid34(Card34 a){
  if(!Id34(a.id)||String.IsNullOrWhiteSpace(a.name)||a.name!=Label33(a.name,80)||a.text!=Label33(a.text,1200))return false;
  if(a.kind=="app")return a.key==Root34(a.key)&&a.key!=""&&a.text==""&&a.time==0;
  if(!Hash34(a.key))return false;
  if(a.kind=="pdf")return a.time>=1&&a.time<=99999&&a.text!="";
  return (a.kind=="mark"||a.kind=="book")&&a.text==""&&a.time>=0&&a.time<DateTime.MaxValue.AddDays(-2).Ticks;
 }
 List<Card34> Cards34(){
  Require16(!priv&&PlainFile16(Data34));
  var list=new List<Card34>();
  if(!File.Exists(Data34))return list;
  Require16(new FileInfo(Data34).Length<=1048576);
  var seen=new HashSet<string>();
  foreach(var line in Rows22(ReadText22(Data34))){
   var p=line.Split('\t');Require16(p.Length==6&&list.Count<300&&seen.Add(p[0]));
   var a=new Card34{id=p[0],kind=p[1],key=p[2],name=p[3],text=p[4],time=long.Parse(p[5],CultureInfo.InvariantCulture)};
   Require16(Valid34(a));list.Add(a);
  }
  return list;
 }
 bool Store34(Card34 before,Card34 after){
  if(priv||closing12)return false;
  try{
   using(Lock22()){
    var list=Cards34();
    if(before!=null){
     var item=list.Single(a=>a.id==before.id);Require16(item.Encode()==before.Encode());list.Remove(item);
    }
    if(after!=null){
     Require16(Valid34(after)&&list.Count<300&&!list.Any(a=>a.id==after.id||after.kind=="app"&&a.kind=="app"&&a.key==after.key));
     list.Add(after);
    }
    string body=Join16(list.Select(a=>a.Encode()));Require16(utf16safe.GetByteCount(body)<=1048576);
    Write16(Data34,body);
   }
   foreach(var b in windows.Where(z=>!z.priv&&z.folder==folder))b.next34=DateTime.MinValue;
   Tick34();return true;
  }catch{return false;}
 }
 const string Error34="Не удалось сохранить. Проверьте поля, лимит в 300 записей и доступность файла. При одновременном изменении откройте список заново.";
 DateTime next34;
 int due34;
 void Tick34(){
  if(priv||closing12||DateTime.UtcNow<next34)return;
  next34=DateTime.UtcNow.AddSeconds(30);
  try{
   var now=DateTime.UtcNow.Ticks;
   due34=Cards34().Count(a=>(a.kind=="mark"||a.kind=="book")&&a.time>0&&a.time<=now);
   var dot=Get<TextBlock>("Due34");
   dot.Visibility=due34==0?Visibility.Collapsed:Visibility.Visible;
   dot.Text="● "+due34;dot.ToolTip="Пора прочитать · откройте меню → Напоминания";
  }catch{due34=0;}
 }
 TextBox Input34(string label,string val,int limit){
  Note(label);
  var b=new TextBox{Text=val,MaxLength=limit,Foreground=Brushes.White,Background=Ink("#101015"),Padding=new Thickness(9),Margin=new Thickness(4),BorderBrush=Ink("#71677B"),TextWrapping=TextWrapping.Wrap,MaxHeight=140,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
  System.Windows.Automation.AutomationProperties.SetName(b,label);Items.Children.Add(b);return b;
 }
 void Change34(Card34 old,Card34 next,Action back){
  if(Store34(old,next))back();else Note(Error34);
 }
 void Delete34(Card34 a,Action back){
  if(MessageBox.Show(w,"Удалить только запись «"+a.name+"»? Документ, закладка и данные сайта останутся.","LUMAKI",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes)Change34(a,null,back);
 }
 List<Card34> List34(string title){
  if(priv)return null;Sheet33(title);
  try{return Cards34();}catch{Note("Локальный список недоступен или повреждён. Файл оставлен без изменений.");return null;}
 }
 string Document34(){
  if(priv||current==null||current.Box!=0||current.Home||current.Busy||Core(current)==null)return "";
  string s=Core(current).Source;
  if(!Web(s)||s!=current.Url)return "";
  s=s.Split('#')[0];
  if(!new Uri(s).AbsolutePath.EndsWith(".pdf",StringComparison.OrdinalIgnoreCase)||s.Contains("?")||!Accept33(s))return "";
  return Hash18(s);
 }
 void Notes34(){
  var all=List34("Заметки к PDF");if(all==null)return;
  var key=Document34();var tab=current;
  Note("Отдельные текстовые заметки. PDF не меняется. Номер страницы введите вручную. Хранятся локально без шифрования.");
  if(key!="")Row("＋ Заметка к документу",()=>EditPdf34(null,tab,key));
  else Note("Откройте прямую ссылку .pdf без параметров в обычной вкладке основного контейнера.");
  var q=Input34("Поиск во всех заметках","",75);
  var results=new StackPanel();Items.Children.Add(results);
  Action draw=()=>{
   results.Children.Clear();var matches=all.Where(a=>a.kind=="pdf"&&(a.name+" "+a.text+" "+a.time).IndexOf(q.Text,StringComparison.OrdinalIgnoreCase)>=0).OrderByDescending(a=>a.key==key).ThenBy(a=>a.time).ToList();
   results.Children.Add(Text("Найдено · "+matches.Count+(matches.Count>40?"   Первые 40":"")));
   foreach(var a in matches.Take(40)){
    var item=a;
    var btn=ActionButton((item.key==key?"●  ":"")+"С. "+item.time+"   "+item.name,()=>EditPdf34(item,null,item.key));
    ((TextBlock)btn.Content).MaxWidth=218;btn.ToolTip=item.name;results.Children.Add(btn);
    results.Children.Add(new TextBlock{Text=Label33(item.text,105),TextWrapping=TextWrapping.Wrap,Margin=new Thickness(8),Foreground=Ink("#D6D4E4")});
   }
  };q.TextChanged+=delegate{draw();};draw();
 }
 bool Attached34(Tab t,string key){return t!=null&&current==t&&key!=""&&Document34()==key;}
 void EditPdf34(Card34 old,Tab tab,string key){
  if(priv)return;Sheet33("Заметка к PDF");
  var name=Input34("Ваше название документа",old==null?"":old.name,80);
  var page=Input34("Страница",old==null?"1":old.time.ToString(),5);
  var memo=Input34("Заметка · до 1200 символов",old==null?"":old.text,1200);
  memo.MinHeight=95;
  Row("Сохранить",()=>{
   int num;
   if(old==null&&!Attached34(tab,key)){Note("Документ изменился. Откройте заметки заново.");return;}
   if(!int.TryParse(page.Text,out num)||num<1||num>99999||name.Text.Trim()==""||memo.Text.Trim()==""){Note("Укажите название, номер страницы и текст.");return;}
   var a=old==null?new Card34{kind="pdf",key=key}:old.Copy();
   a.name=Label33(name.Text,80);a.time=num;a.text=Label33(memo.Text.Replace('\n',' '),1200);Change34(old,a,Notes34);
  });
  Row("Отмена",Notes34);if(old!=null)Row("Удалить…",()=>Delete34(old,Notes34));
 }
 static bool Time34(string v,out long ticks){
  ticks=0;DateTime local;
  if(!DateTime.TryParseExact(v,"dd.MM.yyyy HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out local)||TimeZoneInfo.Local.IsInvalidTime(local)||TimeZoneInfo.Local.IsAmbiguousTime(local))return false;
  var utc=TimeZoneInfo.ConvertTimeToUtc(local);if(utc<=DateTime.UtcNow||utc>DateTime.UtcNow.AddYears(10))return false;
  ticks=utc.Ticks;return true;
 }
 static string When34(long ticks){return ticks==0?"Прочитано":new DateTime(ticks,DateTimeKind.Utc).ToLocalTime().ToString("dd.MM.yyyy HH:mm",CultureInfo.InvariantCulture);}
 void Reminders34(){
  var all=List34("Напоминания");if(all==null)return;
  Note("Только в работающем браузере · без звука. Метка рядом с меню появится в течение 30 секунд. Ссылки автоматически не открываются.");
  Row("＋ Выбрать закладку",()=>PickReminder34(false));
  Row("＋ Выбрать статью",()=>PickReminder34(true));
  var tasks=all.Where(a=>a.kind=="mark"||a.kind=="book").OrderBy(a=>a.time==0).ThenBy(a=>a.time).ToList();
  if(tasks.Count==0)Note("Здесь появятся ваши напоминания.");
  foreach(var a in tasks){
   var item=a;
   Note((a.time>0&&a.time<=DateTime.UtcNow.Ticks?"Пора · ":"")+When34(a.time)).Foreground=Ink(a.time==0?"#BCB8CA":"#67F5A4");
   Row(item.name,()=>EditTime34(item,null));
  }
 }
 void PickReminder34(bool article){
  if(priv)return;Sheet33(article?"Статьи":"Закладки");Row("Назад",Reminders34);
  var q=Input34("Поиск · до 30 совпадений","",64);var box=new StackPanel();Items.Children.Add(box);
  List<Card34> choices;
  try{choices=article?Books18().Select(b=>new Card34{kind="book",name=Label33(b.Name,80),key=b.Id}).ToList():
    lists[1].Where(e=>Web(e.Url)).Select(e=>new Card34{kind="mark",name=new Uri(e.Url).IdnHost,key=Hash18(e.Url),text=e.Name}).ToList();}
  catch{Note("Список недоступен.");return;}
  Action find=()=>{
   box.Children.Clear();foreach(var a in choices.Where(z=>(z.text+" "+z.name).IndexOf(q.Text,StringComparison.OrdinalIgnoreCase)>=0).Take(30)){
    var item=a;var b=ActionButton(Label33(item.text==""?item.name:item.text,68),()=>EditTime34(null,item));((TextBlock)b.Content).MaxWidth=222;b.ToolTip=item.name;box.Children.Add(b);
   }
   if(box.Children.Count==0)box.Children.Add(Text("Нет совпадений"));
  };q.TextChanged+=delegate{find();};find();
 }
 void EditTime34(Card34 old,Card34 pick){
  if(priv)return;Sheet33("Когда прочитать");
  var a=(old??pick).Copy();a.text="";
  var name=Input34("Название · локально без шифрования",Label33(a.name,80),80);
  var when=Input34("Местное время · ДД.ММ.ГГГГ ЧЧ:ММ",When34(a.time>DateTime.UtcNow.Ticks?a.time:DateTime.UtcNow.AddHours(1).Ticks),16);
  Row("Сохранить",()=>{
   var copy=a.Copy();copy.name=Label33(name.Text,80);
   if(!Time34(when.Text,out copy.time)){Note("Укажите однозначное будущее время в пределах 10 лет.");return;}Change34(old,copy,Reminders34);
  });
  if(old!=null){
   Row("Открыть",()=>{
    if(a.kind=="mark"){var e=lists[1].FirstOrDefault(x=>Hash18(x.Url)==a.key);if(e!=null&&Web(e.Url)){ShowPanel(-1);NewTab();Open(e.Url);return;}}
    else try{var b=Books18().FirstOrDefault(x=>x.Id==a.key);if(b!=null){OpenBook18(b);return;}}catch{}
    Note("Источник больше не найден.");
   });
   Row("Отложить на час",()=>{var copy=a.Copy();copy.time=DateTime.UtcNow.AddHours(1).Ticks;Change34(old,copy,Reminders34);});
   if(a.time!=0)Row("Прочитано",()=>{var copy=a.Copy();copy.time=0;Change34(old,copy,Reminders34);});
   Row("Удалить…",()=>Delete34(a,Reminders34));
  }
  Row("Отмена",Reminders34);
 }
}
