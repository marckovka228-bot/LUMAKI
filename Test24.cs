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

 async Task Wait24(Tab t,string url){
  for(int i=0;i<210;i++){
   var c=Core(t);if(c!=null&&!t.Busy&&c.Source==url&&await c.ExecuteScriptAsync("document.readyState")=="\"complete\""){await Task.Delay(160);return;}
   await Task.Delay(60);
  }throw new Exception("Wait24 timeout");
 }
 void Command24(Tab t,string name){
  var btn=t.Label.ContextMenu.Items.OfType<MenuItem>().First(m=>m.Header.ToString().Contains(name));
  btn.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
 }
 async Task Verify24(string site){
  if(restart7){
   OK7(savePasswords&&zoom24.Count==0,"24 opt in remembered zoom transient");
   retest=true;try{await FormCheck(false);}finally{retest=false;}await SetPassword(false,true);await SetPassword(false,false);
   OK7(!savePasswords,"24 credential test off");return;
  }
  await filtersReady12;var n=network;
  Log7(n.Stats23()+" "+n.Reasons24());
  OK7(n.easy>50000&&n.skipped23==n.malformed24+n.options24+n.ambiguous24+n.conditional24+n.cosmetic24+n.other24+n.duplicate24,"24 accounting");
  var r=new Network09();
  r.Parse(new[]{"||a.test^$script,media,~image","||b.test^$~xhr,~css","||c.test^$script,~script","||d.test^$~image,~unknown","||e.test^$~image,~script,~css,~font,~media,~xhr,~ping","||f.test^","@@||f.test^$~image,~font","@@||f.test^$script,~document"});
  OK7(r.Block("a.test","$script")&&r.Block("a.test","$media")&&!r.Block("a.test","$image")&&!r.Block("a.test","$font"),"24 positive mixed");
  OK7(r.Block("b.test","$script")&&!r.Block("b.test","$stylesheet")&&!r.Block("b.test","$xmlhttprequest"),"24 negative aliases");
  OK7(r.ambiguous24==2&&r.options24==2&&!r.Block("c.test","$script")&&!r.Block("d.test","$media"),"24 impossible and unknown");
  OK7(r.Block("x.f.test","$image")&&r.Block("f.test","$font")&&!r.Block("f.test","$script"),"24 negative exception");
  using(var s=new Server23()){
   var f=new Network09();f.Parse(new[]{"||127.0.0.1^$~image"});network=f;
   await Visit(s.top+"/page?negative");await Task.Delay(350);
   OK7(s.script==0&&s.picture==1&&s.xhr==0&&s.frame==1&&current.Blocked==2,"24 live negative");
   f.Parse(new[]{"@@||127.0.0.1^$~script"});await Visit(s.top+"/page?again");await Task.Delay(350);
   OK7(s.xhr==1&&s.script==0&&current.Blocked==1,"24 live negative exception");network=n;
  }
  w.Width=1160;w.Height=690;var a=current;var ca=await Visit(site);var z=defaultZoom/100d;
  OK7(MenuLink24(ca,"Fixture").Kind==CoreWebView2ContextMenuItemKind.Command,"24 native command API");
  OK7(Link24(a,ca,site,"file:///fixture",true)==null&&Link24(a,ca,site+"?old",site,true)==null,"24 blocked stale or unsafe link");
  Zoom(1);string later=site+"?later",other="https://article.test:8443/story.html";
  var b=Link24(a,ca,site,later,true);
  OK7(b!=null&&b.Deferred&&Core(b)==null&&current==a,"24 no eager request");
  Select(b);await Wait24(b,later);
  OK7(Math.Abs(b.View.ZoomFactor-z-.1)<.005,"24 same origin new tab zoom");
  await Visit(other);await Task.Delay(180);
  OK7(Math.Abs(b.View.ZoomFactor-z)<.005&&B("Back").IsEnabled,"24 different port isolated");
  Click("Back");await Wait24(b,later);
  OK7(B("Next").IsEnabled&&Math.Abs(b.View.ZoomFactor-z-.1)<.005,"24 back zoom restored");
  Click("Next");await Wait24(b,other);OK7(!B("Next").IsEnabled&&ca.Source==site,"24 forward independent");
  Command24(a,"звук вкладки");OK7(ca.IsMuted&&current==b,"24 background mute");Command24(a,"звук вкладки");
  Command24(a,"Переместить позже");OK7(tabs.IndexOf(a)>tabs.IndexOf(b)&&!ca.IsMuted,"24 move right");
  Command24(a,"Переместить раньше");OK7(tabs.IndexOf(a)<tabs.IndexOf(b),"24 move left");
  Select(a);OK7(Start17(b),"24 pair");await Task.Delay(450);await Shot17("Split");
  Select(b);OK7(current==b&&Math.Abs(a.View.ZoomFactor-b.View.ZoomFactor-.1)<.005,"24 split active zoom");End17();
  var front=Link24(b,Core(b),other,site+"?front",false);OK7(front!=null&&front==current&&front!=b,"24 front link");await Wait24(front,site+"?front");
  var inc=NewWindow(true);await inc.Visit(site);OK7(inc.zoom24.Count==0&&!inc.savePasswords&&!Core(inc.current).Profile.IsPasswordAutosaveEnabled,"24 private default");inc.w.Close();
  Zoom(0);OK7(zoom24.Count==0&&Math.Abs(a.View.ZoomFactor-z)<.005,"24 reset site zoom");
  w.Width=735;w.Height=530;ShowPanel(10);await Task.Delay(350);await Shot17("Compact");ShowPanel(-1);
  w.Width=1130;w.Height=710;Preferences(3);Get<TextBox>("Filter").Text="Разбор списков";await Task.Delay(350);await Shot("LUMAKI-24-Stats");Click("DonePrefs");
  OK7(!savePasswords,"24 default off");await SetPassword(true,false);await FormCheck(false);await FormCheck(true);
 }
}