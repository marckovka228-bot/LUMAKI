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
 HashSet<string> awake20=new HashSet<string>(StringComparer.Ordinal);
 string exclusions20{get{return Path.Combine(folder,"awake20.txt");}}
 string hubFlag20{get{return Path.Combine(folder,"ideas20.flag");}}
 string Site20(string url){
  if(!Web(url))return "";
  var u=new Uri(url);
  if(u.Scheme=="https")return Origin(url);
  string host=u.IdnHost;if(u.HostNameType==UriHostNameType.IPv6){if(host.Contains("%"))return "";host="["+System.Net.IPAddress.Parse(host.Trim('[',']')).ToString().ToLowerInvariant()+"]";}
  return "http://"+host+(u.IsDefaultPort?"":":"+u.Port);
 }
 void LoadSleep20(){
  if(priv)return;
  try{if(PlainFile16(exclusions20)&&File.Exists(exclusions20)&&new FileInfo(exclusions20).Length<65536)
   foreach(string origin in File.ReadLines(exclusions20).Take(120))if(origin!=""&&origin==Site20(origin))awake20.Add(origin);
  }catch{}
 }
 bool Stay20(Tab tab){return !priv&&!tab.Closed&&awake20.Contains(Site20(tab.Url));}
 void SetAwake20(string origin,bool on){
  if(priv||origin==""||Site20(origin)!=origin)return;
  var items=new HashSet<string>(awake20,StringComparer.Ordinal);
  if(on)items.Add(origin);else items.Remove(origin);
  try{
   Require16(items.Count<=120);Write16(exclusions20,String.Join("\n",items));
   foreach(var b in windows.Concat(new[]{this}).Distinct().ToArray())if(!b.priv&&b.folder==folder){
    b.awake20=new HashSet<string>(items,StringComparer.Ordinal);
    if(on)foreach(var t in b.tabs.Where(x=>b.Stay20(x)&&b.Core(x)!=null&&b.Core(x).IsSuspended).ToArray()){t.Last=DateTime.Now;b.Resume14(t);}
   }
   if(panel==25)ShowPanel(25);
  }catch{Note("Не удалось сохранить исключение. Максимум 120 адресов.");}
 }
 void Awake20(){
  Get<TextBlock>("PanelTitle").Text="Исключения из сна";if(priv)return;
  Note("Правило применяется только к указанной схеме, домену и порту. Поддомены и приватные окна не входят.");
  string origin=ready17(current)?Site20(Core(current).Source):"";
  if(origin!=""&&!current.Busy){
   Note(origin).Foreground=Ink("#8DF5BA");
   if(!awake20.Contains(origin))Row("Не усыплять этот сайт",()=>{if(ready17(current)&&Site20(Core(current).Source)==origin&&!current.Busy)SetAwake20(origin,true);else ShowPanel(25);});
  }else Note("Откройте веб-страницу для добавления.");
  foreach(string item in awake20.OrderBy(s=>s)){
   Note(item);Row("Разрешить сон",()=>SetAwake20(item,false));
  }
  Row("К ресурсам",()=>ShowPanel(23));
 }
 static readonly string[] ideas20={"WikiFur","Krita · рисование","Blender · 3D","Inkscape · графика"};
 static readonly string[] urls20={"https://ru.wikifur.com/","https://krita.org/","https://www.blender.org/","https://inkscape.org/"};
 void AddIdea20(int i){
  if(priv||!File.Exists(hubFlag20)||lists[0].Count>=8||lists[0].Any(e=>e.Url==urls20[i]))return;
  SavePin(-1,ideas20[i],urls20[i]);
 }
 void Ideas20(){
  bool on=File.Exists(hubFlag20);
  Row(on?"Скрыть подборку":"Показать подборку для творчества",()=>{
   try{if(on)File.Delete(hubFlag20);else Write16(hubFlag20,"1");ShowPanel(0);}catch{Note("Не удалось сохранить выбор.");}
  });
  if(!on)return;
  Note("Локальная подборка. Нажмите название для перехода или + для добавления в свои ссылки.");
  for(int n=0;n<ideas20.Length;n++){
   int i=n;var line=new DockPanel();
   bool exists=lists[0].Any(e=>e.Url==urls20[i]);var add=ActionButton(exists?"✓":"＋",()=>AddIdea20(i));
   add.IsEnabled=!exists&&lists[0].Count<8;add.ToolTip=exists?"Уже добавлено":lists[0].Count>=8?"Все восемь мест заняты":"Добавить без перехода";
   DockPanel.SetDock(add,Dock.Right);line.Children.Add(add);
   var open=ActionButton(ideas20[i],()=>{ShowPanel(-1);NewTab();Open(urls20[i]);});open.ToolTip=urls20[i];open.HorizontalContentAlignment=HorizontalAlignment.Left;
   var content=new StackPanel{Orientation=Orientation.Horizontal};
   var symbol=Symbol(new[]{"\uE82D","\uE790","\uE809","\uE70F"}[i]);symbol.Foreground=Ink("#8DEABA");symbol.Margin=new Thickness(0,0,8,0);
   content.Children.Add(symbol);content.Children.Add(new TextBlock{Text=ideas20[i],TextTrimming=TextTrimming.CharacterEllipsis,MaxWidth=153});open.Content=content;
   line.Children.Add(open);Items.Children.Add(line);
  }
  Note("Мои ссылки");
 }
 void Runtime20(){
  RuntimeUpdateCard40();
  var live=tabs.Select(t=>Core(t)).FirstOrDefault(c=>c!=null);
  if(live!=null)try{Note("В работе   "+live.Environment.BrowserVersionString);}catch{}
  Note("Актуальность не проверялась. По кнопке откроется официальный сайт Microsoft. Загрузка обновлений не запускается.");
  Row("WebView2 на сайте Microsoft",()=>{ShowPanel(-1);NewTab();Open("https://developer.microsoft.com/microsoft-edge/webview2/");});
 }
}