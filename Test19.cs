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
 async Task<bool> Wait19(CoreWebView2 c,string expr){
  for(int i=0;i<50;i++){if(await c.ExecuteScriptAsync(expr)=="true")return true;await Task.Delay(80);}return false;
 }
 async Task Seed19(CoreWebView2 c){
  await c.ExecuteScriptAsync(@"(()=>{localStorage.setItem('item19','1');sessionStorage.setItem('temp19','1');
   document.cookie='fixture19=1; Secure; Path=/; SameSite=Strict';
   const req=indexedDB.open('fixture19',1);
   req.onsuccess=async()=>{req.result.close();await caches.open('fixture19');window.seed19=true;};})()");
  if(!await Wait19(c,"window.seed19===true"))throw new Exception("fixture storage unavailable");
 }
 async Task<bool> VerifyStore19(CoreWebView2 c,bool present){
  await c.ExecuteScriptAsync(@"(()=>{window.done19=false;(async()=>{const db=await indexedDB.databases();const has=await caches.has('fixture19');
   window.ok19=(document.cookie.includes('fixture19=1')&&(sessionStorage.getItem('temp19')==='1')===EXPECTED&&
   (localStorage.getItem('item19')==='1')===EXPECTED&&has===EXPECTED&&db.some(x=>x.name==='fixture19')===EXPECTED);window.done19=true;})();})()".Replace("EXPECTED",present?"true":"false"));
  return await Wait19(c,"window.done19===true&&window.ok19===true");
 }
 async Task Verify19(string site){
  if(restart7){
   OK7(economy,"19 power setting restored");
   var book=Books18().Single();Log7("19 stored "+File.ReadAllText(BookFile18(book.Id)+".position"));OpenBook18(book);await Task.Delay(1200);
   double value=article.VerticalOffset/Math.Max(1,article.ExtentHeight-article.ViewportHeight);
   Log7("19 ratio "+value+" extent "+article.ExtentHeight+" offset "+article.VerticalOffset+" views "+tabs.Count(t=>t.View!=null));OK7(value>.45&&value<.7&&tabs.All(t=>t.View==null),"19 offline position after restart without view");
   CloseReader();Delete18(book);OK7(!File.Exists(BookFile18(book.Id)+".position"),"19 position removed");return;
  }
  for(int mask=1;mask<=15;mask++)foreach(int len in new[]{16,24,64})for(int k=0;k<12;k++){
   char[] buf=Make19(len,mask);
   if(buf.Length!=len||Enumerable.Range(0,4).Any(i=>buf.Any(letter=>symbols19[i].Contains(letter))!=((mask&(1<<i))!=0)))throw new InvalidOperationException("class check");
   Array.Clear(buf,0,buf.Length);
  }
  OK7(true,"19 generator length and selected classes 540 cases");
  int rejected=0;foreach(int n in new[]{-1,0,15,65})try{Make19(n,15);}catch(ArgumentOutOfRangeException){rejected++;}
  OK7(rejected==4,"19 generator length restrictions");
  ShowPanel(22);await Shot("LUMAKI-19-Generator");
  var buttons=Items.Children.OfType<Button>().ToArray();buttons[0].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  var buffer=generated19;OK7(buffer!=null&&buffer.Length==24&&output19.Text.All(letter=>letter=='•'),"19 initial mask");
  buttons[1].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));bool visible=output19.Text.SequenceEqual(buffer);
  buttons[1].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));ShowPanel(-1);
  OK7(visible&&generated19==null&&buffer.All(letter=>letter==0),"19 show hide and forget on dismissal");
  File.AppendAllText(Path.Combine(root07,"Fixture","story.html"),"<style>body{background:#131B1C;color:#DEE5E0;padding:7%;font:18px/1.6 Segoe UI}h1{color:#89F3BC}h2{font-size:22px}form{display:none}</style>");var a=current;var ca=await Visit(site);OK7(!ca.Settings.AreHostObjectsAllowed&&!ca.Settings.IsWebMessageEnabled,"19 no web bridge");
  await Seed19(ca);NewTab();var b=current;var cb=await Visit("https://next.article.test/story.html");await Seed19(cb);
  NewTab();var third=current;var cc=await Visit("https://article.test:8443/story.html");await Seed19(cc);
  OK7(DataOrigin19()=="https://article.test:8443","19 exact custom port");
  var hidden=NewWindow(true);var privateCore=await hidden.Visit(site);await hidden.Seed19(privateCore);
  OK7(hidden.DataOrigin19()=="https://article.test"&&privateCore.Profile.IsInPrivateModeEnabled,"19 private target");
  w.Activate();Select(a);ShowPanel(24);await Shot17("Site");
  string origin=DataOrigin19();OK7(WithPort19(origin)=="https://article.test:443"&&permissions.Keys.All(k=>!Allowed(site,site,k)),"19 deny and port 443");
  var kind=CoreWebView2PermissionKind.Geolocation;grants.Add(origin+" "+kind);
  ShowPanel(24);OK7(Allowed(site,site,kind)&&!Allowed(site,cb.Source,kind)&&!hidden.Allowed(site,site,kind),"19 origin scoped decisions");
  Items.Children.OfType<Button>().First().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));OK7(!Allowed(site,site,kind),"19 revoke");
  ConfirmSite19(origin);Items.Children.OfType<Button>().First().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  OK7(await VerifyStore19(ca,true),"19 cancel leaves storage untouched");
  var old=a.Navigation14;Select(b);OK7(!await ClearSite19(a,ca,old,origin)&&shownOrigin19==Origin(cb.Source),"19 stale target rejected");
  Select(a);grants.Add(origin+" "+kind);ConfirmSite19(origin);var yes=Items.Children.OfType<Button>().Last();
  yes.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));for(int i=0;i<150&&Items.Children.Contains(yes);i++)await Task.Delay(80);
  Log7("19 status "+String.Join(" ",Items.Children.OfType<TextBlock>().Select(u=>u.Text)));await Task.Delay(500);
  await ca.ExecuteScriptAsync("(()=>{(async()=>{window.probe19=[!!localStorage.getItem('item19'),!!sessionStorage.getItem('temp19'),document.cookie.includes('fixture19=1'),await caches.has('fixture19'),(await indexedDB.databases()).some(x=>x.name==='fixture19')]})()})()");
  await Task.Delay(500);Log7("19 local session cookie cache idb flags "+await ca.ExecuteScriptAsync("window.probe19"));
  OK7(await VerifyStore19(ca,false),"19 target local session IDB cache cleared, cookie retained");
  OK7(Allowed(site,site,kind)&&await VerifyStore19(cb,true)&&await VerifyStore19(cc,true)&&await VerifyStore19(privateCore,true),"19 adjacent subdomain port private and grant unchanged");
  OK7(await hidden.ClearSite19(hidden.current,privateCore,hidden.current.Navigation14,origin)&&await hidden.VerifyStore19(privateCore,false)&&await VerifyStore19(cb,true),"19 isolated private storage clear");
  grants.Clear();hidden.w.Close();ShowPanel(-1);
  await cb.ExecuteScriptAsync("(()=>{const box=document.createElement('input');box.id='draft19';box.value='Данные формы сохранены';box.style.cssText='background:#282239;border:1px solid #984f80;color:#ffbedd;padding:12px;width:260px;border-radius:8px';document.body.appendChild(box)})()");
  OK7(!Eligible19(current)&&Eligible19(b),"19 active protected and background candidate");
  OK7(await Pause19(b)&&cb.IsSuspended,"19 confirmed real suspend");Select(b);await Task.Delay(320);
  OK7(!cb.IsSuspended&&await cb.ExecuteScriptAsync("document.getElementById('draft19').value==='Данные формы сохранены'")=="true","19 sample field survived resume");
  OK7(Start17(a)&&!Eligible19(a)&&!Eligible19(b),"19 split protected");End17();Pin(a);OK7(!Eligible19(a),"19 pinned protected");Pin(a);
  ShowPanel(23);await Task.Delay(250);var metrics=Items.Children.OfType<TextBlock>().First().Text;
  OK7(metrics.Contains("МиБ")&&metrics.Contains("проц.")&&stats19.IsEnabled,"19 process counters");await Shot17("Resources");
  int seen=samples19;await Task.Delay(3350);OK7(samples19>seen,"19 refresh");
  Items.Children.OfType<Button>().First().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  OK7(economy&&stats19.Interval.TotalSeconds==10&&Get<Image>("Art").Effect==null&&timer.Interval.TotalSeconds==60,"19 economy intervals and effects");
  ShowPanel(-1);seen=samples19;await Task.Delay(3210);OK7(samples19==seen&&stats19==null,"19 panel timer stopped");
  Close(third);Close(a);Economy19(false);OK7(!economy,"19 economy toggle off");Economy19(true);
  var dir=Path.Combine(root07,"Fixture");
  File.WriteAllText(Path.Combine(dir,"book19.html"),"<!doctype html><meta charset=utf-8><article><h1>Осень</h1>"+String.Concat(Enumerable.Repeat("<p>Солнечная поляна у лесной реки, листья кружатся над водой.</p>",200))+"</article>");
  await Visit("https://article.test/book19.html");await SaveReading18();ShowPanel(19);
  var deep=Items.Children.OfType<CheckBox>().First();deep.IsChecked=true;var input=Items.Children.OfType<TextBox>().Single();
  input.Text="нет совпадения";input.Text="ПоЛяНа";await Task.Delay(820);
  OK7(Items.Children.OfType<StackPanel>().First().Children[0] is StackPanel,"19 full text latest query");
  OpenBook18(Books18().Single());await Task.Delay(450);article.ScrollToVerticalOffset((article.ExtentHeight-article.ViewportHeight)*.56);await Task.Delay(550);Log7("19 measured "+article.VerticalOffset+" extent "+article.ExtentHeight);CloseReader();
  OK7(File.Exists(BookFile18(Books18().Single().Id)+".position"),"19 reading position saved");
 }
}