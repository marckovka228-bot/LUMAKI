// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Web.WebView2.Core;
partial class Browser{
 async Task Stamp31(CoreWebView2 c,string id){
  await c.ExecuteScriptAsync("document.cookie='fixture31="+id+"; Path=/; Secure; SameSite=Strict; Max-Age=1800';localStorage.setItem('fixture31','"+id+"');");
 }
 async Task<bool> Has31(CoreWebView2 c,string id){
  return await c.ExecuteScriptAsync("localStorage.getItem('fixture31')==='"+id+"' && document.cookie.split('; ').includes('fixture31="+id+"')")=="true";
 }
 async Task<bool> Empty31(CoreWebView2 c){return await c.ExecuteScriptAsync("!localStorage.getItem('fixture31')&&!document.cookie.includes('fixture31=')")=="true";}
 async Task Verify31(string site){
  await Idle29();w.Width=1190;w.Height=720;
  var normal=current;var main=await Visit(site);
  if(!restart7)await Stamp31(main,"common");
  OK7(await Has31(main,"common"),"31 default profile");
  var a=New31(1);var first=await Visit(site+"?work");
  if(!restart7){OK7(await Empty31(first),"31 first starts empty");await Stamp31(first,"work");}
  OK7(await Has31(first,"work")&&first.Profile.ProfileName==Name31(1),"31 work profile");
  var b=New31(2);var second=await Visit(site+"?personal");
  if(!restart7){OK7(await Empty31(second),"31 second starts empty");await Stamp31(second,"personal");}
  OK7(await Has31(second,"personal")&&await Has31(first,"work")&&await Has31(main,"common"),"31 three simultaneous cookie localStorage sessions");
  OK7(!first.Profile.IsPasswordAutosaveEnabled&&!BoxPerm31(a)&&!ValidTab15(a)&&!ValidTab15(b)&&!lists[2].Any(x=>x.Url.Contains("?work")||x.Url.Contains("?personal")),"31 no shared history credentials or grants");
  if(restart7){
   OK7(chosen31!=null&&chosen31.key=="demo"&&Resolve("blue sky")==site+"?q=blue%20sky","31 search restart");
   ShowPanel(33);var t31=chosen31;Delete31(t31);Items.Children.OfType<Button>().Last().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));OK7(custom31.Count==0&&chosen31==null,"31 remove chosen");CommitSearch31(new System.Collections.Generic.List<Engine31>{t31},t31.key);Delete31(null);Items.Children.OfType<Button>().Last().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));ShowPanel(-1);
   OK7(custom31.Count==0&&engine==0&&chosen31==null,"31 confirmed reset");
   OK7(!await ClearBox31(1),"31 active clear denied");
   Close(a);await Task.Delay(450);OK7(await ClearBox31(1),"31 closed container cleared");
   New31(1);var empty=await Visit(site);OK7(await Empty31(empty)&&await Has31(second,"personal")&&await Has31(main,"common"),"31 scoped clear");
   return;
  }
  grants.Add(Origin(site)+" Notifications");
  OK7(Allowed(site,site,CoreWebView2PermissionKind.Notifications)&&!BoxPerm31(b),"31 permission scope");
  await second.ExecuteScriptAsync("window.reply31='waiting'; Notification.requestPermission().then(x=>window.reply31=x)");
  await Task.Delay(520);OK7(await second.ExecuteScriptAsync("window.reply31==='denied'")=="true","31 runtime denies inherited grant");grants.Clear();
  OK7(Start17(a),"31 split");await Task.Delay(360);
  OK7(first.Profile.ProfileName!=second.Profile.ProfileName&&await Has31(first,"work")&&await Has31(second,"personal"),"31 split isolated");
  End17();Select(a);await Idle29();
  var lazy=Link24(a,first,first.Source,site+"?lazy",true);
  OK7(lazy!=null&&lazy.Box==1&&lazy.Deferred&&lazy.View==null,"31 background inherits");
  Select(lazy);var link=await Visit(site+"?lazy");OK7(await Has31(link,"work"),"31 deferred identity");Close(lazy);
  Select(a);await Idle29();Duplicate31(a);var copy=current;var duplicate=await Visit(site+"?work");
  OK7(copy.Box==1&&await Has31(duplicate,"work"),"31 duplicate identity");Close(copy);
  Select(a);Offer(site+"?popup");Click("Accept");var popup=current;var po=await Visit(site+"?popup");
  OK7(popup.Box==1&&await Has31(po,"work"),"31 accepted link identity");Close(popup);
  Select(a);w.Width=740;await Idle29();ShowPanel(32);await Shot("Boxes31");
  OK7(B("Identity31").IsVisible&&address.ActualWidth>60&&B("Menu").IsVisible,"31 narrow badge");ShowPanel(-1);w.Width=1090;
  var secret=NewWindow(true);try{var pc=await secret.Visit(site);OK7(secret.New31(1)==null&&await Empty31(pc)&&pc.Profile.IsInPrivateModeEnabled&&secret.custom31.Count==0,"31 private isolation");}finally{secret.w.Close();}
  Select(normal);NewTab();ShowPanel(33);Editor31(null);
  var fields=Items.Children.OfType<TextBox>().ToArray();
  fields[0].Text="Лесной поиск";fields[1].Text="demo";fields[2].Text=site+"?q={q}";
  await Shot("Editor31");Items.Children.OfType<Button>().First().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  OK7(custom31.Count==1&&chosen31==null,"31 add explicit only");
  foreach(var url in new[]{"file:///a?q={q}","javascript:x?q={q}","http://article.test/?q={q}","https://user:pw@article.test/?q={q}","https://{q}.test/?a=b",site+"?x={q}&y={q}",site+"?q=0",site+"?q={q}#a",site+"?token=abc&q={q}",site+"?q={q}%ZZ"})
   OK7(!ValidEngine31(new Engine31{name="Forbidden",key="demo",url=url}),"31 invalid template rejected");
  OK7(!ValidList31(custom31.Concat(custom31).ToList(),"")&&!ValidEngine31(new Engine31{name="Duplicate",key="g",url=site+"?q={q}"}),"31 duplicate or builtin denied");
  OK7(Resolve("!demo A & Я")==site+"?q=A%20%26%20%D0%AF"&&Resolve("!g hello")==engines[1]+"hello"&&Resolve("!unknown query")==null&&Resolve("example.org")=="https://example.org","31 encoded alias direct URL");
  ShowPanel(-1);Click("ProviderHome");await Idle29();var menu=B("ProviderHome").ContextMenu;
  var match=menu.Items.OfType<MenuItem>().First(x=>x.Header.ToString().Contains("!demo"));menu.IsOpen=false;match.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
  OK7(chosen31!=null&&B("ProviderBar").ToolTip.ToString().Contains("Лесной")&&Resolve("blue sky")==site+"?q=blue%20sky","31 selected both");
  var another=SwitchProfile("SpaceCheck",true);try{OK7(another.custom31.Count==0&&another.chosen31==null,"31 search profile isolated");}finally{another.w.Close();}
  var inc=NewWindow(true);try{OK7(inc.chosen31==null&&inc.Resolve("!demo private")==null&&inc.Resolve("hello")==inc.engines[inc.engine]+"hello","31 private commands off");}finally{inc.w.Close();}
  var sample=await Visit(Resolve("blue sky"));OK7(await sample.ExecuteScriptAsync("new URL(location.href).searchParams.get('q')==='blue sky'")=="true","31 local HTTPS search");
  ShowPanel(33);await Shot("Search31");
  var old=custom31[0];Editor31(old);Items.Children.OfType<TextBox>().First().Text="Другой поиск";Items.Children.OfType<Button>().Skip(1).First().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));OK7(chosen31==old,"31 edit canceled");
  Editor31(old);Items.Children.OfType<TextBox>().First().Text="Новый поиск";Items.Children.OfType<Button>().First().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));OK7(Preferred31=="Новый поиск","31 edit retained choice");
  ShowPanel(-1);for(int i=0;i<55;i++)CreateTab12();BuildStrip();Select(b);await Idle29();OK7(b.Label!=null&&b.Caption29.StartsWith("Личное")&&B("Identity31").IsVisible,"31 virtual strip");
  Layout16(true);await Idle29();OK7(current==b&&second.Profile.ProfileName==Name31(2),"31 vertical");Layout16(false);
 }
}