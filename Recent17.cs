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
 void SetRestore17(bool enabled){
  if(priv)return;
  foreach(var b in windows.ToArray())if(!b.priv&&b.folder==folder)b.restore=enabled;
  Apply();RefreshRecent17();
 }
 string recentFile17{get{return Path.Combine(folder,"closed-windows17.tsv");}}
 bool windowPage17(string s){
  if(!Web(s)||s.Contains("\\")||s.Length>4096)return false;
  var u=new Uri(s);return u.Query==""&&u.Fragment==""&&!System.Text.RegularExpressions.Regex.IsMatch(u.AbsolutePath,@"(?i)(?:token|password|sessionid|authorize|reset[-_]?key|[a-z0-9_-]{36,})");
 }
 List<Set15> Read17(){
  var sets=new List<Set15>();if(priv||!File.Exists(recentFile17))return sets;
  if(new FileInfo(recentFile17).Length>4194304)throw new InvalidDataException();
  foreach(var line in File.ReadLines(recentFile17)){
   var p=line.Split('\t');long ticks;
   if(p.Length!=4||!long.TryParse(p[0],out ticks)||ticks<1||ticks>DateTime.MaxValue.Ticks||!windowPage17(p[3])||p[1].Length>80||p[2].Length>3)throw new InvalidDataException();
   if(sets.Count==0||sets.Last().Name!=p[0])sets.Add(new Set15{Name=p[0]});
   var set=sets.Last();if(sets.Count>6||set.Pages.Count>=60)throw new InvalidDataException();
   set.Pages.Add(new Entry(new Uri(p[3]).IdnHost,p[3]){Group=Clean(p[1]),Flags=p[2]});
  }
  return sets;
 }
 void Write17(List<Set15> sets){
  if(priv)return;
  if(sets.Count==0){File.Delete(recentFile17);return;}
  var lines=sets.Take(6).SelectMany(set=>set.Pages.Select(e=>set.Name+"\t"+e.Group+"\t"+e.Flags+"\t"+e.Url));
  string data=String.Join("\n",lines);if(System.Text.Encoding.UTF8.GetByteCount(data)>4194296)throw new InvalidDataException();Write16(recentFile17,data);
 }
 void Remember17(){
  if(verify||priv||restorePending13||!restore)return;
  try{
   var set=new Set15{Name=DateTime.UtcNow.Ticks.ToString()};
   foreach(var t in tabs.Where(t=>ValidTab15(t)&&windowPage17(t.Url)).Take(60)){
    set.Pages.Add(new Entry(new Uri(t.Url).IdnHost,t.Url){Group=Clean(SingleLine12(t.Group,60)),Flags=(t.Pinned?"p":"")+(current==t?"a":"")+(folded.Contains(t.Group)?"c":"")});
   }
   if(set.Pages.Count==0)return;
   var sets=Read17();sets.RemoveAll(x=>x.Pages.Select(e=>e.Url+"\t"+e.Group).SequenceEqual(set.Pages.Select(e=>e.Url+"\t"+e.Group)));
   sets.Insert(0,set);Write17(sets);RefreshRecent17();
  }catch(Exception){recentError17=true;}
 }
 Browser Return17(Set15 set){
  if(priv||set.Pages.Count==0)return null;
  var other=NewWindow(false);var empty=other.current;
  other.Reopen15(set);other.Close(empty);return other;
 }
 static bool recentError17;
 void Windows17(){
  Get<TextBlock>("PanelTitle").Text="Закрытые окна";
  if(priv)return;
  try{
   var sets=Read17();
   if(recentError17)Note("Последнее окно могло не сохраниться. Проверьте доступ к локальной папке.");
   if(sets.Count==0){Note("Здесь появятся недавно закрытые обычные окна.");}
   if(!restore){Note("Чтобы запоминать окна, включите восстановление сеанса.");Row("Настройки запуска",()=>Preferences(0));}
   foreach(var set in sets){
    var first=set.Pages.FirstOrDefault(e=>e.Flags.Contains("a"))??set.Pages.First();
    var time=new DateTime(long.Parse(set.Name),DateTimeKind.Utc).ToLocalTime();
    Note(time.ToString("dd MMM · HH:mm")+"   /   Вкладок "+set.Pages.Count+"\n"+first.Name);
    Row("Открыть в новом окне",()=>{if(ReadSafe17(set.Name))Return17(set);else ShowPanel(18);});
   }
   if(sets.Count>0)Row("Очистить список…",()=>{
    if(MessageBox.Show(w,"Удалить список закрытых окон? Закладки и рабочие пространства останутся.","LUMAKI",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
    try{Write17(new List<Set15>());RefreshRecent17();}catch{Note("Не удалось очистить список.");}
   });
   Note("До шести окон, по 60 страниц. Без приватных окон, запросов, фрагментов и содержимого форм.");
  }catch{Note("Не удалось прочитать список.");}
 }
 bool ReadSafe17(string id){try{return Read17().Any(s=>s.Name==id);}catch{return false;}}
 void RefreshRecent17(){foreach(var b in windows.ToArray())if(!b.priv&&!b.closing12&&b.folder==folder&&b.panel==18)b.ShowPanel(18);}
}