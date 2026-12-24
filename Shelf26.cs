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

 static bool SafePage26(string url){
  if(!Web(url)||url.Length>4096||url.Contains("#")||url.Contains("%25"))return false;
  int q=url.IndexOf('?');
  if(q>=0){
   var word=url.Substring(q+1);
   if(word.Length==0||word.Length>16||word.Any(c=>c<'a'||c>'z')||new[]{"auth","token","password","code","session","secret","key","sig"}.Any(word.Contains))return false;
   url=url.Substring(0,q);
  }
  return PortableUrl16(url);
 }
 static string Clock26(){return DateTime.UtcNow.ToString("yyyyMMddHHmmss",System.Globalization.CultureInfo.InvariantCulture);}
 static bool Date26(string value,out DateTime date){
  return DateTime.TryParseExact(value,"yyyyMMddHHmmss",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.AssumeUniversal|System.Globalization.DateTimeStyles.AdjustToUniversal,out date);
 }
 static string Record26(Set15 s,Entry e){
  return s.Name+"\t"+e.Group+"\t"+e.Flags+"\t"+e.Url+"\t"+e.Name+(String.IsNullOrEmpty(s.Saved26)?"":"\t"+s.Saved26);
 }
 static string KeySet26(Set15 item){
  return Stamp22(Join16(item.Pages.Select(e=>Record26(item,e))));
 }
 void Commit26(List<Set15> sets){
  Require16(!priv&&sets.Count<=40&&sets.All(s=>s.Pages.Count>=1&&s.Pages.Count<=60));
  var rows=sets.SelectMany(s=>s.Pages.Select(e=>Record26(s,e))).ToArray();
  if(rows.Sum(s=>System.Text.Encoding.UTF8.GetByteCount(s)+2)>4194304)throw new InvalidOperationException("Слишком много адресов. Удалите ненужную подборку.");
  using(Begin26(false)){
   using(Lock22()){
    string stamp;
    if(File.Exists(Archive15)){
     Require16(known22.TryGetValue(Archive15,out stamp)&&Stamp22(ReadText22(Archive15))==stamp);
    }else Require16(!known22.ContainsKey(Archive15));
    Persist22(Archive15,Join16(rows));
   }
  }
 }
 void Rename26(Set15 snapshot,string proposed,bool accept){
  if(priv||!accept)return;
  string name=Clean(SingleLine12(proposed,46)).Trim();
  var sets=ReadSets15();var item=sets.Single(s=>s.Name==snapshot.Name);
  if(name==""||sets.Any(s=>s!=item&&s.Name.Equals(name,StringComparison.OrdinalIgnoreCase)))throw new InvalidOperationException("Выберите уникальное название.");
  Require16(KeySet26(snapshot)==KeySet26(item));
  string old=item.Name;item.Name=name;item.Saved26=Clock26();Commit26(sets);Changed26(old,name);
 }
 void Changed26(string old,string next){
  foreach(var b in Peers25()){
   if(b.desk16==old){b.desk16=next;b.Adjust16();}
   if(b!=this&&(b.panel==13||b.panel==30||b.panel==10))b.ShowPanel(b.panel);
  }
 }
 void Edit26(Set15 set){
  Items.Children.Clear();Get<TextBlock>("PanelTitle").Text="Изменить подборку";
  var field=Field09("Название подборки",set.Name);field.MaxLength=46;
  var status=Note("Только название. Вкладки и группы останутся прежними.");
  Row("Переименовать…",()=>{
   if(MessageBox.Show(w,"Переименовать «"+set.Name+"» в «"+Clean(field.Text)+"»?","Подборки",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
   try{Rename26(set,field.Text,true);ShowPanel(30);}catch{status.Text="Проверьте имя и повторно откройте список. Закройте другие копии LUMAKI.";}
  });
  Row("Назад",()=>ShowPanel(30));field.Focus();field.SelectAll();
 }
 void Manage26(){
  Get<TextBlock>("PanelTitle").Text="Подборки";
  if(priv){Note("В приватном окне подборки недоступны.");return;}
  Note("Сохранены вручную. Очистка журнала и восстановление окон их не меняют. Открытие добавит вкладки к текущим.");
  Row("Сохранить вкладки…",()=>CollectionEditor15(null));
  List<Set15> sets;try{sets=ReadSets15();}catch{Note("Файл не удалось прочитать. Проверьте резервную копию в разделе поддержки.");Row("Поддержка",()=>ShowPanel(27));return;}
  if(sets.Count==0){Note("Здесь появятся сохранённые подборки.");return;}
  var search=Field09("Поиск по названию","");Placeholder15(search,"Поиск по названию");
  var host=new StackPanel();Items.Children.Add(host);
  Action draw=()=>{
   host.Children.Clear();
   foreach(var item in sets.Where(s=>s.Name.IndexOf(search.Text.Trim(),StringComparison.CurrentCultureIgnoreCase)>=0)){
    var row=new DockPanel{Margin=new Thickness(0,10,0,0)};
    var del=Tool16("\uE74D","Удалить · "+item.Name,()=>{
     if(MessageBox.Show(w,"Удалить «"+item.Name+"» из подборок и рабочих пространств? Открытые вкладки останутся.","Подборки",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
     try{StoreSet15(item,true);ShowPanel(30);}catch{MessageBox.Show(w,"Подборка изменилась или файл занят. Откройте список заново.");}
    });
    DockPanel.SetDock(del,Dock.Right);row.Children.Add(del);
    var rename=Tool16("\uE70F","Переименовать · "+item.Name,()=>Edit26(item));DockPanel.SetDock(rename,Dock.Right);row.Children.Add(rename);
    var btn=ActionButton(item.Name,()=>{
     try{var now=ReadSets15().Single(x=>x.Name==item.Name);Require16(KeySet26(now)==KeySet26(item));Reopen15(now);}
     catch{MessageBox.Show(w,"Обновите список подборок.");}
    });
    btn.ToolTip=item.Name+"\n"+String.Join("\n",item.Pages.Take(4).Select(e=>new Uri(e.Url).IdnHost));btn.Foreground=Ink("#84F1BA");
    row.Children.Add(btn);host.Children.Add(row);
    DateTime date;
    host.Children.Add(Text("Вкладок · "+item.Pages.Count+"    "+(Date26(item.Saved26,out date)?date.ToLocalTime().ToString("dd.MM.yyyy  HH:mm"):"Дата неизвестна"),12,"#BCBACA"));
   }
   if(host.Children.Count==0)host.Children.Add(Text("Совпадений нет",13));
  };
  search.TextChanged+=delegate{draw();};draw();
 }
}