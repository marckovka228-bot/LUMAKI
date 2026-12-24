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

 bool Reject20(byte[] data){try{Decode20(data);return false;}catch{return true;}}
 async Task Verify20(string site){
  if(restart7){
   OK7(calendar20&&scene12.mode==2&&!AutoArt20,"20 auto clean after restart");
   OK7(awake20.SetEquals(new[]{"https://article.test"})&&File.Exists(hubFlag20)&&lists[0].Any(e=>e.Url==urls20[1]),"20 awake and hub persisted");
   OK7(ReadTheme20(Path.GetFullPath("demo.lumtheme")).image!=null,"20 reopen external theme");
   return;
  }
  await Task.Delay(330);Click("Palette10");Press10("Темы");
  OK7(!calendar20&&!File.Exists(hubFlag20)&&!awake20.Any(),"20 defaults off");
  await Shot("LUMAKI-20-Gallery");
  OK7(String.Join("",Enumerable.Range(1,12).Select(Season20))=="330001112223","20 all months");
  Press10("Палитры");Press10("Лагуна");
  OK7(filter20==2&&v11.color==accents20[8]&&wallpaper=="","20 live palette");
  Press10("Все");Press10("Сакура");OK7(wallpaper==art11[0],"20 art");
  Press10("Вернуть прежнее оформление");OK7(v11.color==accents20[8]&&wallpaper=="","20 undo");
  Press10("Сезон по календарю");
  OK7(calendar20&&Paper20==art11[Now20]&&Get<Image>("Wallpaper").Source!=null,"20 automatic art");
  scene12.mode=2;Apply();Draw10();
  OK7(!AutoArt20&&Get<Image>("Wallpaper").Source==null,"20 hide layers no automatic art");
  Press10("Ирис");OK7(!calendar20&&scene12.mode==2,"20 manual override keeps clean");
  v11.memo="NOT_IN_THEME";Flush10();
  var path=Path.GetFullPath("demo.lumtheme");WriteTheme20(path,Picture11(0,true));var item=ReadTheme20(path);
  var data=File.ReadAllBytes(path);string inspect=System.Text.Encoding.UTF8.GetString(data);
  OK7(!inspect.Contains("NOT_IN_THEME")&&!inspect.Contains("http")&&!inspect.Contains(folder)&&item.image!=null,"20 no memo links local paths");
  var empty=Encode20(Build16(4),null);OK7(Decode20(empty).image==null,"20 optional image omitted");
  data[38]^=1;OK7(Reject20(data)&&Reject20(empty.Take(84).ToArray())&&Reject20(new byte[]{80,75,3,4}),"20 checksum short ZIP");
  BitConverter.GetBytes(int.MaxValue).CopyTo(data,8);OK7(Reject20(data),"20 dimensions blocked");
  var bad=Build16(4);bad.Texts[kinds16[2]]="..\\fake.png";OK7(Reject20(Encode20(bad,null)),"20 path rejected with valid checksum");
  Choose20(9,true);Calendar20(true);Apply();pending20=item;Draw10();await Shot("LUMAKI-20-Preview");Press10("Отмена");
  OK7(calendar20&&v11.color==accents20[9]&&pending20==null,"20 cancel preview");
  bool aborted=false;try{Use20(item,true);}catch{aborted=true;}
  OK7(aborted&&calendar20&&wallpaper==""&&v11.color==accents20[9],"20 simulated import rollback");
  Use20(item,false);Log7("20 flags "+calendar20+" color "+v11.color+" file "+File.Exists(wallpaper)+" mode "+scene12.mode+" memo "+(v11.memo=="NOT_IN_THEME"));OK7(!calendar20&&v11.color==accents20[6]&&File.Exists(wallpaper)&&scene12.mode==2&&v11.memo=="NOT_IN_THEME","20 successful import local image retains clean");
  UndoTheme20();OK7(calendar20&&v11.color==accents20[9]&&wallpaper=="","20 imported undo");ShowLook10(false);
  ShowPanel(0);Items.Children.OfType<Button>().First().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  AddIdea20(1);AddIdea20(1);OK7(lists[0].Count(e=>e.Url==urls20[1])==1&&Core(current)==null,"20 hub dedup no WebView");
  await Shot("LUMAKI-20-Hub");ShowPanel(-1);
  var a=current;var c=await Visit(site);
  Log7("20 WebView2 "+c.Environment.BrowserVersionString+" SDK API "+CoreWebView2Environment.GetAvailableBrowserVersionString());
  await c.ExecuteScriptAsync("window.addEventListener('beforeunload',()=>sessionStorage.setItem('flag20','1'))");
  await Visit(site+"?b");OK7(c.Settings.AreDefaultScriptDialogsEnabled&&await c.ExecuteScriptAsync("sessionStorage.getItem('flag20')==='1'")=="true","20 native dialogs enabled beforeunload fired");
  var origin=Site20(site);SetAwake20(origin,true);
  Log7("20 active "+Stay20(a)+" awake "+awake20.Count+" match "+(current==a)+" windows "+windows.Count+" ipv6 "+Site20("http://[::1]:8042/a"));OK7(Stay20(a)&&!awake20.Contains(Site20("https://next.article.test"))&&!awake20.Contains(Site20("http://article.test"))&&Site20("http://[::1]:8042/a")=="http://[::1]:8042","20 origin isolation");
  NewTab();var b=current;await Visit("https://article.test:8443/story.html");NewTab();await Task.Delay(250);
  OK7(!CanSleep14(a,c)&&Eligible19(b)&&!Stay20(b),"20 neighbor port eligible");
  SetAwake20(origin,false);OK7(Eligible19(a),"20 revoke");SetAwake20(origin,true);
  var sw=System.Diagnostics.Stopwatch.StartNew();var added=new List<Tab>();
  for(int i=0;i<9;i++)added.Add(CreateTab12());
  for(int i=0;i<30;i++){Select(i%2==0?a:b);await Task.Delay(20);}
  Log7("20 "+tabs.Count+" tabs /30 switches incl waits ms "+sw.ElapsedMilliseconds);
  OK7(added.All(t=>Core(t)==null)&&!CanSleep14(a,c)&&!c.IsSuspended,"20 lazy stress");
  foreach(var t in added)Close(t);ShowPanel(25);await Shot17("Awake");ShowPanel(-1);
  var inc=NewWindow(true);await Task.Delay(330);inc.SetAwake20(origin,true);OK7(!inc.calendar20&&!inc.awake20.Any(),"20 private isolation");inc.w.Close();
  Apply();Flush10();
 }
}