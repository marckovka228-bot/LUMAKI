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

 async Task Verify25(string site){
  const string url="https://article.test/story.html";
  if(restart7){
   OK7(exit25==7&&lists[2].Count==0&&!File.Exists(FileName(2)+".safe22")&&lists[1].Any(e=>e.Name=="Fixture25"),"25 last window cleared journal kept bookmark");
   var reopened=await Visit(url);
   OK7(await reopened.ExecuteScriptAsync("!document.cookie.includes('check25=')&&localStorage.keep25==='yes'")=="true","25 exit removed persistent cookie retained DOM store");
   PolicySet25(0,true);OK7(ReadPolicy25()==0,"25 disabled exit");
   return;
  }
  OK7(exit25==0&&choice25==0,"25 default off");
  var c=await Visit(site);
  var b=NewWindow(false);var cb=await b.Visit(site+"?two");
  var secret=NewWindow(true);var cp=await secret.Visit(site+"?private");
  Strict25(true);Apply();
  OK7(c.Profile.PreferredTrackingPreventionLevel==CoreWebView2TrackingPreventionLevel.Strict&&cb.Profile.PreferredTrackingPreventionLevel==CoreWebView2TrackingPreventionLevel.Strict&&b.strict,"25 strict shared");
  b.Strict25(false);b.Apply();
  OK7(!strict&&c.Profile.PreferredTrackingPreventionLevel==CoreWebView2TrackingPreventionLevel.Balanced&&cp.Profile.IsInPrivateModeEnabled&&!cp.Settings.IsGeneralAutofillEnabled&&!cp.Settings.IsWebMessageEnabled&&!cp.Settings.AreHostObjectsAllowed,"25 balanced and private isolated");
  OK7(!c.Settings.IsGeneralAutofillEnabled&&!c.Settings.IsWebMessageEnabled&&!c.Settings.AreHostObjectsAllowed&&c.Settings.IsReputationCheckingRequired,"25 engine protections");
  string raw=site+"?UTM_source=sample&tag=%2F+%20&gclid=abc&tag=b#page";
  OK7(CleanLink25(raw)==site+"?tag=%2F+%20&tag=b#page"&&CleanLink25(site+"?fbclid=1#part")==site+"#part","25 preserves order encoding duplicate keys fragment");
  OK7(new[]{site+"?utm_content=s&sig=z",site+"?access_token=sample&fbclid=x",site+"?%73ig=y&gclid=z",site+"?fbclid=x#access_token=example",site+"?other=x","file:///sample?utm_term=x","https://user@site.test/?fbclid=1"}.All(x=>CleanLink25(x)==null),"25 decline ambiguous signed schemes credentials");
  await Visit(raw);Preview25(current);await Task.Delay(220);
  OK7(panel==29&&c.Source==raw&&Items.Children.OfType<TextBlock>().Any(t=>t.Text==CleanLink25(raw)),"25 local preview no navigation");
  await Shot17("Preview");ShowPanel(-1);
  using(var service=new LocalFile()){
   var child=NewWindow(false);var cv=await child.Visit(site+"?download");int called=0;
   child.confirmClose25=n=>{called+=n;return false;};
   child.Fixture14(service.url,true);cv.Navigate(service.url);
   for(int i=0;i<220&&(child.jobs.Count==0||child.jobs[0].BytesReceived<32768);i++)await Task.Delay(65);
   OK7(child.jobs.Count==1&&child.Pending25()==1,"25 active download");
   var operation=child.jobs[0];operation.Pause();await Task.Delay(520);
   child.w.Close();OK7(called==1&&windows.Contains(child)&&operation.CanResume,"25 decline close paused download");
   child.confirmClose25=n=>{called+=n;return true;};child.w.Close();await Task.Delay(500);
   OK7(called==2&&!windows.Contains(child),"25 confirmed close paused window");
   try{Log7("25 after close "+operation.State+" "+operation.InterruptReason);if(operation.CanResume||child.Active(operation))operation.Cancel();}catch{Log7("25 operation no longer available");}
  }
  var alt=SwitchProfile("Privacy25",true);var ac=await alt.Visit(site);
  const string seed="document.cookie='check25=1; Max-Age=7200; Secure; Path=/; SameSite=Strict';localStorage.keep25='yes'";
  const string has="document.cookie.includes('check25=1')";
  foreach(var core in new[]{c,cp,ac}){await core.ExecuteScriptAsync(seed);OK7(await core.ExecuteScriptAsync(has)=="true","25 synthetic cookie set");}
  secret.PolicySet25(7,true);OK7(secret.exit25==0&&!await secret.Erase25(7,0,true),"25 private refuses ordinary cleanup");
  PolicySet25(7,false);OK7(exit25==0&&!await Erase25(7,0,false)&&await c.ExecuteScriptAsync(has)=="true","25 cancellation no effect");
  lists[2].Clear();
  foreach(int h in new[]{0,2,50,220})lists[2].Add(new Entry(DateTime.Now.AddHours(-h).ToString("yyyy-MM-dd HH:mm",System.Globalization.CultureInfo.InvariantCulture)+" fixture",site+"?h="+h));
  Save(2);lists[1].Add(new Entry("Fixture25",site));Save(1);
  OK7(await Erase25(1,1,true)&&lists[2].Count==3&&b.lists[2].Count==3,"25 last hour multiple windows");
  OK7(await Erase25(1,2,true)&&lists[2].Count==2&&await Erase25(1,3,true)&&lists[2].Count==1&&File.ReadAllLines(FileName(2)).Length==1,"25 day week persisted");
  OK7(await Erase25(2,0,true)&&await c.ExecuteScriptAsync(has)=="true","25 disk cache call preserves cookie");
  OK7(await Erase25(4,0,true)&&await c.ExecuteScriptAsync(has)=="false"&&await c.ExecuteScriptAsync("localStorage.keep25==='yes'")=="true","25 cookie only");
  OK7(await cp.ExecuteScriptAsync(has)=="true"&&await ac.ExecuteScriptAsync(has)=="true"&&alt.lists[2].Count>0&&lists[2].Count==1,"25 other space and private untouched");
  alt.w.Close();secret.w.Close();await c.ExecuteScriptAsync(seed);
  PolicySet25(7,true);OK7(b.exit25==7&&ReadPolicy25()==7,"25 opt in saved");
  b.w.Close();await Task.Delay(240);OK7(lists[2].Count==1&&await c.ExecuteScriptAsync(has)=="true","25 not last window");
  OK7(!Summary25().Contains("article.test")&&!Summary25().Contains("check25")&&!Summary25().Contains("Fixture25"),"25 summary no site data");
  w.Width=1050;w.Height=745;choice25=1;period25=2;ShowPanel(28);await Task.Delay(260);await Shot17("Privacy");ShowPanel(-1);
  Preferences(3);Get<TextBox>("Filter").Text="Данные и защита";await Task.Delay(260);await Shot("LUMAKI-25-Summary");Click("DonePrefs");
 }
}