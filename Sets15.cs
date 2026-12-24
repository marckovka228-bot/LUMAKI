// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Automation;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Threading.Tasks;
partial class Browser {

 const int Limit15=60;
 string Archive15{get{return Path.Combine(folder,"collections15.tsv");}}
 class Set15 {
  public string Name,Saved26=""; public List<Entry> Pages=new List<Entry>();
 }
 List<Set15> ReadSets15(){
  var result=new List<Set15>();
  if(priv||!File.Exists(Archive15))return result;
  if(!PlainFile16(Archive15)||hold22.Contains(Archive15)||new FileInfo(Archive15).Length>4194304)throw new InvalidDataException();
  foreach(var line in Rows22(ReadText22(Archive15))){
   var a=line.Split('\t');
   if((a.Length<4||a.Length>6)||a[0].Trim()==""||a[0].Length>46||a[1].Length>64||a[2].Length>3||a[2].Any(c=>!"pac".Contains(c))||!Web(a[3])||a[3].Contains("\\")||a[3].Length>8192)throw new InvalidDataException();
   var item=result.FirstOrDefault(s=>s.Name==a[0]);
   string stamp=a.Length==6?a[5]:"";DateTime at;if(a.Length==6&&!Date26(stamp,out at))throw new InvalidDataException();
   if(item==null){item=new Set15{Name=a[0],Saved26=stamp};result.Add(item);}else if(item.Saved26!=stamp)throw new InvalidDataException();
   item.Pages.Add(new Entry(a.Length>=5?SingleLine12(a[4],96):"",a[3]){Group=a[1],Flags=a[2]});
   if(item.Pages.Count>Limit15||result.Count>40)throw new InvalidDataException();
  }
  return result;
 }
 void StoreSet15(Set15 item,bool delete,bool update=false){
  if(priv)throw new InvalidOperationException();
  var sets=ReadSets15();
  if(update)sets.RemoveAll(s=>s.Name==item.Name);
  if(delete){var target=sets.Single(s=>s.Name==item.Name);Require16(KeySet26(item)==KeySet26(target));sets.Remove(target);}
  else{
   if(item.Name==""||sets.Any(s=>String.Equals(s.Name,item.Name,StringComparison.OrdinalIgnoreCase)))throw new InvalidOperationException("Введите новое, неповторяющееся название.");
   if(sets.Count>=40)throw new InvalidOperationException("Уже сохранено 40 подборок. Удалите ненужные.");
   if(item.Pages.Any(e=>!SafePage26(e.Url)))throw new InvalidOperationException("Есть ссылки с параметрами или признаками секретов. Уберите их из подборки.");
   item.Saved26=Clock26();sets.Insert(0,item);
  }
  Commit26(sets);if(delete)Changed26(item.Name,"");
 }
 bool ValidTab15(Tab t){
  return t.Box==0&&!t.Closed&&(!t.Home||t.Deferred)&&!t.SkipSave12&&Web(t.Url)&&!t.Url.Contains("\\")&&t.Url.Length<=8192;
 }
 bool CanClose15(Tab t){
  try{return ValidTab15(t)&&!t.Busy&&!t.Starting14&&!jobs.Any(Active)&&(Core(t)==null||!Core(t).IsDocumentPlayingAudio);}
  catch{return false;}
 }
 Set15 Collect15(string title,List<Tab> take,bool shut,bool update=false){
  if(priv||take.Count<1||take.Count>Limit15||take.Any(t=>!ValidTab15(t)||!tabs.Contains(t)))throw new InvalidOperationException("Выберите от 1 до 60 открытых веб-страниц.");
  if(shut&&take.Any(t=>!CanClose15(t)))throw new InvalidOperationException("Идёт загрузка или воспроизведение. Можно сохранить без закрытия.");
  var set=new Set15{Name=Clean(SingleLine12(title,46))};
  foreach(var t in take)set.Pages.Add(new Entry(new Uri(t.Url).IdnHost,t.Url){Group=Clean(SingleLine12(t.Group,60)),Flags=(t.Pinned?"p":"")+(current==t?"a":"")+(folded.Contains(t.Group)?"c":"")});
  StoreSet15(set,false,update);
  if(shut){
   if(take.Contains(current)){
    var other=tabs.FirstOrDefault(t=>!take.Contains(t)&&!t.Deferred);
    if(other==null)NewTab();else Select(other);
   }
   foreach(var t in take)Close(t);
  }
  return set;
 }
 void Reopen15(Set15 set){
  if(priv||set.Pages.Count==0||set.Pages.Any(e=>!Web(e.Url)||e.Url.Contains("\\")))return;
  var active=(Tab)null;Tab first=null;
  var taken=new HashSet<string>(tabs.Select(t=>t.Group));
  var remap=new Dictionary<string,string>();
  foreach(var page in set.Pages){
   var t=CreateTab12();if(first==null)first=t;
   t.SavedTitle15=page.Name;t.Url=page.Url;t.Deferred=true;
   if(page.Flags.Contains("p")){t.Pinned=true;if(t.Label!=null){t.Label.Width=84;t.X.Visibility=Visibility.Collapsed;}}
   else if(page.Group!=""){
    string g=page.Group;
    if(!remap.ContainsKey(g)){
     string label=g;int n=2;
     while(taken.Contains(label))label=SingleLine12(g,54)+" ("+(n++)+")";
     remap[g]=label;taken.Add(label);
    }
    t.Group=remap[g];if(page.Flags.Contains("c"))folded.Add(t.Group);
   }
   if(page.Flags.Contains("a"))active=t;
   Update(t);
  }
  tabs=tabs.OrderByDescending(t=>t.Pinned).ToList();
  ShowPanel(-1);BuildStrip();Select(active??first);
 }
 void Saved15(){
  if(priv)return;
  var save=ActionButton("Сохранить открытые вкладки",()=>CollectionEditor15(null));
  ((TextBlock)save.Content).MaxWidth=234;save.FontSize=13;save.Foreground=Ink("#83F0B4");save.Background=Ink("#203731");Items.Children.Add(save);
  Row("Управление подборками",()=>ShowPanel(30));
 }
}