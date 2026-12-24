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

 readonly Dictionary<string,double> zoom24=new Dictionary<string,double>(StringComparer.Ordinal);
 void ApplyZoom24(Tab t,CoreWebView2 c){
  if(!NavigationReady14(t,c))return;
  try{
   string origin=Origin23(c.Source);if(origin=="")return;
   double z;if(!zoom24.TryGetValue(origin,out z))z=defaultZoom/100.0;
   if(Math.Abs(t.View.ZoomFactor-z)>.005)t.View.ZoomFactor=z;
  }catch(InvalidOperationException){}
 }
 void Zoom(int step){
  var t=current;if(!ready17(t)||t.Busy)return;
  var key=Origin23(Core(t).Source);
  double value=step==0?defaultZoom/100.0:Math.Round(Math.Max(.3,Math.Min(4,t.View.ZoomFactor+.1*step)),2);
  if(key==""){t.View.ZoomFactor=value;return;}
  if(step==0)zoom24.Remove(key);
  else{
   if(!zoom24.ContainsKey(key)&&zoom24.Count>=128)zoom24.Remove(zoom24.Keys.First());
   zoom24[key]=value;
  }
  foreach(var item in tabs.Where(ready17).ToArray()){
   var c=Core(item);if(Origin23(c.Source)==key)ApplyZoom24(item,c);
  }
  State(t);
 }
 Tab Link24(Tab owner,CoreWebView2 c,string from,string url,bool background){
  if(!ActivePage21(owner,c)||!Web(url)||url.Length>16000||owner.Busy||c.Source!=from||!Web(from))return null;
  if(!background){if(New31(owner.Box)==null)return null;Open(url);return current;}
  var tab=CreateTab12(owner.Box);tab.Deferred=true;tab.Url=url;tab.SavedTitle15=new Uri(url).IdnHost;
  BuildStrip();Update(tab);return tab;
 }
 CoreWebView2ContextMenuItem MenuLink24(CoreWebView2 c,string title){
  return c.Environment.CreateContextMenuItem(title,null,CoreWebView2ContextMenuItemKind.Command);
 }
 void WireLinks24(Tab owner,CoreWebView2 c){
  CoreWebView2ContextMenuItem fg=null,bg=null;string from="",url="";
  c.ContextMenuRequested+=(sender,args)=>{
   try{
    url="";from="";var target=args.ContextMenuTarget;
    if(!ActivePage21(owner,c)||owner.Busy||!target.HasLinkUri||!Web(target.LinkUri)||target.LinkUri.Length>16000)return;
    if(fg==null){
     var open=MenuLink24(c,"Открыть в новой вкладке LUMAKI");
     var later=MenuLink24(c,"Открыть в фоне при выборе");
     open.CustomItemSelected+=delegate{Link24(owner,c,from,url,false);};
     later.CustomItemSelected+=delegate{Link24(owner,c,from,url,true);};
     fg=open;bg=later;
    }
    url=target.LinkUri;from=c.Source;
    args.MenuItems.Insert(0,bg);args.MenuItems.Insert(0,fg);
   }catch(Exception){url="";from="";}
  };
 }
 void Sound24(Tab t){
  if(!ready17(t))return;
  var c=Core(t);string origin=Origin(c.Source);
  if(silentSites.Contains(origin)){t.ManualMute=false;t.SoundOverride=c.IsMuted?origin:"";}
  else t.ManualMute=!c.IsMuted;
  ApplyAudio(t,c);
 }
 void MenuTab24(Tab t,ContextMenu menu){
  var link=Choice("Скопировать адрес",()=>{
   if(!tabs.Contains(t)||t.Closed)return;
   string url=t.Deferred?t.Url:ready17(t)?Core(t).Source:"";
   if(Web(url))try{Clipboard.SetText(url);}catch{MessageBox.Show(w,"Буфер обмена занят. Попробуйте ещё раз.");}
  });
  var clean=Choice("Копировать чистую ссылку…",()=>Preview25(t));
  var audio=Choice("Отключить звук вкладки",()=>Sound24(t));
  Func<int,Tab> near=delta=>{
   int i=tabs.IndexOf(t),j=i+delta;if(i<0||j<0||j>=tabs.Count)return null;
   var other=tabs[j];return other.Group==t.Group&&other.Pinned==t.Pinned?other:null;
  };
  Action<int> move=delta=>{var d=near(delta);if(d!=null)DropTab12(t,t.Group,d,delta>0);};
  var prev=Choice("Переместить раньше",()=>move(-1));var next=Choice("Переместить позже",()=>move(1));
  menu.Items.Add(link);menu.Items.Add(clean);menu.Items.Add(audio);menu.Items.Add(prev);menu.Items.Add(next);
  menu.Opened+=delegate{
   clean.IsEnabled=CleanLink25(Url25(t))!=null;clean.ToolTip="Только для ссылок с известными метками и без признаков подписи";link.IsEnabled=ready17(t)||t.Deferred&&Web(t.Url);audio.IsEnabled=ready17(t);
   audio.Header=audio.IsEnabled&&Core(t).IsMuted?"Включить звук вкладки":"Отключить звук вкладки";
   prev.IsEnabled=near(-1)!=null;next.IsEnabled=near(1)!=null;
  };
 }
}