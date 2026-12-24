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

 async Task Verify21(string site){
  if(restart7){
   OK7(!fresh21&&panel!=26&&engine==3&&scene12.mode==2,"21 prior profile retained and welcome skipped");return;
  }
  await Task.Delay(320);
  OK7(fresh21&&panel==26&&Core(current)==null&&lists[1].Count==0,"21 new user local welcome");
  await Shot("LUMAKI-21-Welcome");
  var grid=Items.Children.OfType<System.Windows.Controls.Primitives.UniformGrid>().Single();
  ((Button)grid.Children[3]).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  Items.Children.OfType<Button>().First(x=>Equals(x.Tag,"Убрать персонажей")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  OK7(engine==3&&scene12.mode==2&&panel==26,"21 engine and clean action");
  OK7(Items.Children.OfType<Button>().All(b=>System.Windows.Automation.AutomationProperties.GetName(b)!=""),"21 named actions");
  Keys(Key.Escape,0);OK7(panel==-1,"21 dismiss");
  MainMenu();await Task.Delay(120);
  var quick=commands.Children.OfType<Button>().First(b=>Equals(b.Tag,"Знакомство"));
  quick.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));OK7(panel==26,"21 reopen from menu");
  w.Width=710;w.Height=500;await Task.Delay(360);
  OK7(Items.ActualWidth>145&&Get<ScrollViewer>("SideScroll").ScrollableWidth==0,"21 narrow fit");
  var railScroll=Get<ScrollViewer>("RailScroll21");
  Log7("21 rail viewport "+railScroll.ViewportWidth+" scale "+VisualTreeHelper.GetDpi(w).DpiScaleX);
  OK7(railScroll.ViewportWidth>=38,"21 scroll rail fits icons");
  var first=Items.Children.OfType<Button>().First();first.Focus();
  bool moved=first.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
  OK7(moved&&Keyboard.FocusedElement is Button&&Keyboard.FocusedElement!=first,"21 focus next control");
  await Shot("LUMAKI-21-Narrow");ShowPanel(-1);w.Width=1080;w.Height=710;
  var path=Path.Combine(folder,"synthetic21");string[] prior=File.ReadAllLines(Path.Combine(folder,"settings03"));
  Save21(path,prior);var changed=prior.ToArray();changed[0]="1";Save21(path,changed);
  File.WriteAllText(path,"bad\nx");
  OK7(Load21(path).SequenceEqual(prior),"21 backup fallback");
  Save21(path,prior);OK7(File.ReadAllText(path+".damaged")=="bad\nx"&&Load21(path).SequenceEqual(prior),"21 damaged retained");
  OK7(!Valid21(new[]{"9","0","True","False","False","True",""})&&Valid21(prior.Take(7).ToArray()),"21 invalid and legacy");
  File.WriteAllBytes(path,new byte[8200]);OK7(Read21(path,8192).Length==0,"21 bounded read");
  var tab=current;var c=await Visit(site);
  int messages=0;c.WebMessageReceived+=(s,e)=>messages++;
  await c.ExecuteScriptAsync("if(window.chrome&&window.chrome.webview)window.chrome.webview.postMessage('fixture21')");
  await Task.Delay(160);OK7(messages==0,"21 no web messages delivered");
  await c.ExecuteScriptAsync("window.open('/story.html?popup','_blank')");
  await Task.Delay(240);OK7(tabs.Count==1&&current==tab&&c.Source==site,"21 no automatic popup");
  OK7(c.Settings.IsReputationCheckingRequired&&!c.Settings.IsWebMessageEnabled&&!c.Settings.AreHostObjectsAllowed&&ActivePage21(tab,c),"21 host protections");
  OK7(!Web("file:///x")&&!Web("javascript:void(0)")&&!Web("data:,x")&&!Web("custom:site")&&!Web("https://user@example.test/")&&!Web("https://example.test\\path"),"21 URI restrictions");
  var kind=CoreWebView2PermissionKind.Notifications;
  OK7(!Allowed(site,site,kind),"21 default deny");
  grants.Add(Origin(site)+" "+kind);
  OK7(Allowed(site,site,kind)&&!Allowed(site,"https://article.test:8443",kind)&&!Allowed(site,"https://next.article.test",kind),"21 exact grant");
  NewTab();await Task.Delay(100);OK7(!ActivePage21(tab,c),"21 inactive cannot use grant or popup");
  grants.Clear();Close(current);Select(tab);await Task.Delay(180);
  await c.ExecuteScriptAsync("window.addEventListener('beforeunload',()=>sessionStorage.setItem('event21','yes'))");
  await Visit(site+"?21");OK7(c.Settings.AreDefaultScriptDialogsEnabled&&await c.ExecuteScriptAsync("sessionStorage.getItem('event21')==='yes'")=="true","21 beforeunload event");
  Fail12(tab);OK7(tab.View==null&&tab.Failed12&&Web(tab.Url),"21 simulated failure");
  Refresh12();for(int i=0;i<200&&(Core(tab)==null||tab.Busy||tab.View.Tag==null||Core(tab).Source!=site+"?21");i++)await Task.Delay(80);
  OK7(!tab.Failed12&&Core(tab)!=null&&Core(tab)!=c&&Core(tab).Source==site+"?21"&&!Core(tab).Settings.AreHostObjectsAllowed,"21 retry protected");
  var inc=NewWindow(true);await Task.Delay(220);
  OK7(!inc.fresh21&&inc.lists.All(x=>x.Count==0)&&!inc.Allowed(site,site,kind),"21 private no local lists");
  inc.w.Close();Apply();Flush10();
 }
}