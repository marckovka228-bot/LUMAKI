// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
using System.Speech.Synthesis;
partial class Browser{
 bool restart7;
 static void Log7(string msg){File.AppendAllText("check07.log",msg+Environment.NewLine);}
 static void OK7(bool pass,string label){if(!pass)throw new Exception(label);Log7("PASS "+label);}
 async void Test07(object sender,EventArgs a){
  w.ContentRendered-=Test07;
  if(peer26){try{await Peer26();}catch(Exception ex){File.WriteAllText("failed26.test",ex.GetType().Name);}finally{w.Close();}return;}
  if(!restart7)File.WriteAllText("check07.log","");
  try{
   if(restart7&&File.Exists("Check35.flag")){await Verify35();Log7("35 RESTART");return;}if(restart7&&File.Exists("Check34.flag")){await Verify34();Log7("34 RESTART");return;}if(restart7&&File.Exists("Check33.flag")){await Verify33();Log7("33 RESTART");return;}if(restart7&&File.Exists("Check32.flag")){await Verify32("");Log7("32 RESTART");return;}if(restart7&&File.Exists("Check31.flag")){await Verify31("https://article.test/story.html");Log7("31 RESTART");return;}if(restart7&&File.Exists("Check28.flag")){await CheckLarge28("");Log7("28 DONE");return;}if(restart7&&File.Exists("Check27.flag")){await Verify27("");Log7("27 DONE");return;}if(restart7&&File.Exists("Check26.flag")){await Verify26("");Log7("26 DONE");return;}if(restart7&&File.Exists("Check25.flag")){await Verify25("");Log7("25 DONE");return;}if(restart7&&File.Exists("Check24.flag")){await Verify24("");Log7("24 DONE");return;}if(restart7&&File.Exists("Check23.flag")){await Verify23("");Log7("23 DONE");return;}if(restart7&&File.Exists("Check22.flag")){await Verify22("");Log7("22 DONE");return;}if(restart7&&File.Exists("Check21.flag")){await Verify21("");Log7("21 DONE");return;}if(restart7&&File.Exists("Check20.flag")){await Verify20("");Log7("20 DONE");return;}if(restart7&&File.Exists("Check19.flag")){await Verify19("");Log7("19 DONE");return;}if(restart7&&File.Exists("Check18.flag")){await Verify18("");Log7("18 DONE");return;}if(restart7&&File.Exists("Check17.flag")){await Verify17("");Log7("17 DONE");return;}if(restart7&&File.Exists("Check16.flag")){await Verify16("");Log7("16 DONE");return;}
   if(restart7&&File.Exists("Check15.flag")){await Test15("https://article.test/story.html");Log7("15 DONE");return;}
   if(restart7){
    SwitchProfile("Стикеры",false).Verify12();SwitchProfile("Сезоны",false).Verify11();Verify10();var restored=SwitchProfile("Мастерская",false);
    OK7(restored!=null&&restored.engine==3&&restored.B("ProviderHome").ToolTip.ToString().Contains("Яндекс")&&restored.B("ProviderBar").ToolTip.ToString().Contains("Яндекс"),"process restart search");
    return;
   }
   var dir=Path.Combine(root07,"Fixture");Directory.CreateDirectory(dir);
   string site="https://article.test/story.html";
   File.WriteAllText(Path.Combine(dir,"story.html"),@"<!doctype html><meta charset=utf-8><title>Лесное радио</title>
   <article><h1>Лесное радио</h1><p>Перед рассветом в мастерской Аки загорается маленький зелёный огонёк. Люмо поправляет уши и начинает утреннюю передачу.</p>
   <p>Сегодня в эфире — шелест сосен, первый поезд за рекой и новости из студии художников. На подоконнике остывает чай.</p>
   <h2>Голоса сообщества</h2><p>По субботам здесь читают рассказы, обсуждают рисунки и обмениваются идеями. У каждого есть пять минут у микрофона.</p>
   <p>Тест текста &lt;b&gt;пример&lt;/b&gt;</p><form><p>omit-me</p></form></article>",Encoding.UTF8);
   
   if(File.Exists("Check35.flag")){await Verify35();Log7("35 DONE");return;}if(File.Exists("Check34.flag")){await Verify34();Log7("34 DONE");return;}if(File.Exists("Check33.flag")){await Verify33();Log7("33 DONE");return;}if(File.Exists("Check32.flag")){await Verify32(site);Log7("32 DONE");return;}if(File.Exists("Check31.flag")){await Verify31(site);Log7("31 DONE");return;}if(File.Exists("Check30.flag")){await Test30(site);Log7("30 DONE");return;}if(File.Exists("Check294.flag")){await Inspect293();await Middle291();await CheckStrip292();await Access294();Log7("294 DONE");return;}if(File.Exists("Check293.flag")){await Inspect293();await Middle291();await CheckStrip292();Log7("293 DONE");return;}if(File.Exists("Check292.flag")){await Middle291();await CheckStrip292();Log7("292 DONE");return;}if(File.Exists("Check291.flag")){await Middle291();Log7("291 DONE");return;}if(File.Exists("Check29.flag")){await RunStrip29(site);Log7("29 DONE");return;}if(File.Exists("Check28.flag")){await CheckLarge28(site);Log7("28 DONE");return;}if(File.Exists("Check27.flag")){await Verify27(site);Log7("27 DONE");return;}if(File.Exists("Check26.flag")){await Verify26(site);Log7("26 DONE");return;}if(File.Exists("Check25.flag")){await Verify25(site);Log7("25 DONE");return;}if(File.Exists("Check24.flag")){await Verify24(site);Log7("24 DONE");return;}if(File.Exists("Check23.flag")){await Verify23(site);Log7("23 DONE");return;}if(File.Exists("Check22.flag")){await Verify22(site);Log7("22 DONE");return;}if(File.Exists("Check21.flag")){await Verify21(site);Log7("21 DONE");return;}if(File.Exists("Check20.flag")){await Verify20(site);Log7("20 DONE");return;}if(File.Exists("Check19.flag")){await Verify19(site);Log7("19 DONE");return;}if(File.Exists("Check18.flag")){await Verify18(site);Log7("18 DONE");return;}if(File.Exists("Check17.flag")){await Verify17(site);Log7("17 DONE");return;}if(File.Exists("Check16.flag")){await Verify16(site);Log7("16 DONE");return;}
   if(File.Exists("Check15.flag")){await Test15(site);Log7("15 DONE");return;}
   if(File.Exists("Security14.flag")){await GuardTests14(site);Log7("GUARD OK");return;}
   if(File.Exists("Focus14.flag")){await Check14(site);Log7("14 DONE");return;}
   if(File.Exists("Daily12.flag")){await Daily12(site);Log7("DONE");return;}
   if(File.Exists("Only12.flag")){await Ui12(site);Log7("DONE");return;}
   if(File.Exists("Bench09.flag")){game=economy=true;Apply();await Bench09(site);return;}
   var fast13=SwitchProfile("Checkpoint13",true);
   fast13.lists[3].Add(new Entry("Local",site){Flags="a",Group="Test13"});fast13.Save(3);
   if(!fast13.restorePending13)fast13.ArmRestore13();
   string session13=fast13.FileName(3);fast13.w.Close();
   OK7(File.ReadAllText(session13).Contains(site)&&File.ReadAllText(session13+".groups").Contains("Test13"),"13 immediate close retains session and groups");
   var daily=SwitchProfile("День",true);await daily.Daily12(site);daily.w.Close();var s12=SwitchProfile("Стикеры",true);await s12.Ui12(site);s12.w.Close();var seasons=SwitchProfile("Сезоны",true);await seasons.Ui11(site);seasons.w.Close();if(File.Exists("Only11.flag")){Log7("DONE");return;}
   await Ui10(site);if(File.Exists("Only10.flag")){Log7("DONE");return;}
   var x=SwitchProfile("Мастерская",true);var y=SwitchProfile("Работа",true);
   OK7(x.folder!=y.folder&&x.folder!=folder&&x==SwitchProfile("Мастерская",false),"profile paths + switch");
   await x.Ui09();x.ShowPanel(8);x.w.UpdateLayout();double narrow=x.start.ActualWidth;
   x.Click("RailToggle");x.w.UpdateLayout();OK7(!x.rail&&x.panel<0&&x.start.ActualWidth>narrow,"collapse rail frees space");x.Click("RailToggle");x.ShowPanel(8);await x.Shot("LUMAKI-07-Profiles");x.ShowPanel(-1);
   await x.Shot("LUMAKI-07-Home");x.Click("Passwords");OK7(x.prefs&&x.category==4&&!x.savePasswords,"password shortcut default off");await x.Shot("LUMAKI-07-Passwords");x.HidePrefs();
   var cx=await x.Visit(site);
   x.savePasswords=true;x.ConfigurePassword(cx);OK7(cx.Profile.IsPasswordAutosaveEnabled,"native save flag on");
   x.savePasswords=false;x.ConfigurePassword(cx);OK7(!cx.Profile.IsPasswordAutosaveEnabled,"native save flag off");
   await cx.ExecuteScriptAsync("localStorage.setItem('sample','one');document.cookie='sample=one; Secure; Path=/; Max-Age=600'");
   var cy=await y.Visit(site+"?two");
   string read="document.cookie+'|'+localStorage.getItem('sample')";
   OK7((await cx.ExecuteScriptAsync(read))=="\"sample=one|one\""&&(await cy.ExecuteScriptAsync(read))=="\"|null\"","cookies and localStorage isolated");
   await cy.ExecuteScriptAsync("localStorage.setItem('sample','two');document.cookie='sample=two; Secure; Path=/; Max-Age=600'");
   OK7((await cx.ExecuteScriptAsync(read))=="\"sample=one|one\""&&(await cy.ExecuteScriptAsync(read))=="\"sample=two|two\"","independent same origin writes");
   x.ToggleStar();x.grants.Add("https://article.test Notifications");
   OK7(y.grants.Count==0&&x.lists[1].Count==1&&y.lists[1].Count==0&&x.lists[2].Any(record=>record.Url==site)&&!y.lists[2].Any(record=>record.Url==site),"history bookmarks and window grant isolation");
   x.strict=true;x.Track(cx);y.Track(cy);
   OK7(cx.Profile.PreferredTrackingPreventionLevel==CoreWebView2TrackingPreventionLevel.Strict&&cy.Profile.PreferredTrackingPreventionLevel==CoreWebView2TrackingPreventionLevel.Balanced,"Strict + Balanced profile readback");
   x.ToggleAudio();OK7(cx.IsMuted&&!cy.IsMuted,"tab mute");x.ToggleAudio();OK7(!cx.IsMuted,"tab unmute");x.ToggleSite();OK7(cx.IsMuted&&!cy.IsMuted,"site audio isolation");
   x.ToggleAudio();OK7(!cx.IsMuted&&x.silentSites.Contains("https://article.test"),"temporary unmute keeps site preference");x.ToggleAudio();
   x.w.Activate();OK7(await x.Read07()&&x.article.Text.Contains("<b>пример</b>")&&!x.article.Text.Contains("omit-me"),"plain article and form exclusion");
   var buttons=((WrapPanel)x.reader.Children[0]).Children.Cast<Button>().ToArray();
   foreach(var b in buttons.Take(4).Skip(1))b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
   OK7(x.article.FontSize==23&&x.width07==940&&x.face07==1,"reader controls");
   await x.Shot("LUMAKI-07-Reader");
   buttons[4].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));OK7(x.theme07==1,"reader theme");
   try{using(var wave=new MemoryStream()){
    x.voice=new SpeechSynthesizer();x.voice.SetOutputToWaveStream(wave);
    x.voice.Speak(x.article.Text.Substring(0,16));OK7(wave.Length>512,"Windows speech to memory");
    x.Speak07(true);await Task.Delay(80);x.Speak07(false);await Task.Delay(240);OK7(x.voice.State==SynthesizerState.Ready,"stop speech");
   }}catch(Exception ex){Log7("VOICE "+ex.GetType().Name);}
   x.CloseReader();
   for(int i=0;i<4;i++){
    var control=x.B(i%2==0?"ProviderBar":"ProviderHome");x.Click(control.Name);
    var m=control.ContextMenu;((MenuItem)m.Items[i]).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));m.IsOpen=false;
    OK7(x.Resolve("lumaki sample")==engines[i]+"lumaki%20sample"&&x.B("ProviderBar").ToolTip.ToString().Contains(providers[i])&&x.B("ProviderHome").ToolTip.ToString().Contains(providers[i]),"provider "+i+" two controls and query URL");
   }
   var secret=x.NewWindow(true);secret.ChooseEngine(1);OK7(secret.engine==1&&x.engine==3&&y.engine==0,"private search independent");secret.w.Close();
   x.w.Close();await Task.Delay(850);x=SwitchProfile("Мастерская",false);
   OK7(x.engine==3&&x.lists[1].Count==1&&x.lists[3].Any(record=>record.Url==site)&&y.lists[3].Count==0&&x.grants.Count==0,"reopened profile engine bookmarks session");
   cx=await x.Visit(site);OK7(cx.IsMuted&&await cx.ExecuteScriptAsync(read)=="\"sample=one|one\"","persistent mute and storage");x.ToggleSite();OK7(!cx.IsMuted,"remove mute");
   if(File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Search07.flag"))){
    for(int i=0;i<4;i++){
     x.ChooseEngine(i);var uri=x.Resolve("lumaki sample");int status=-1;
     EventHandler<CoreWebView2NavigationCompletedEventArgs> handler=(s,e)=>{status=e.HttpStatusCode;};cx.NavigationCompleted+=handler;
     x.Open("lumaki sample");for(int j=0;j<120&&status<0;j++)await Task.Delay(100);
     cx.NavigationCompleted-=handler;Log7("SEARCH "+i+" HTTP "+status+" body "+(status==200?await cx.ExecuteScriptAsync("document.body.innerText.length>50"):"unknown"));if(status<0){cx.Stop();await Task.Delay(750);}
    }
   }
   await AdsTest08();
   await Extra08(site,x);
  }catch(Exception ex){Log7("FAIL "+ex.ToString());}
  finally{foreach(var b in windows.ToArray())if(b!=this)b.w.Close();w.Close();}
 }
 async Task Extra08(string site,Browser x){
   var z=SwitchProfile("Лаборатория",true);OK7(!extensions08&&!z.extensions08,"extensions disabled by default");
   File.WriteAllText(z.Flag08,"enabled");z.w.Close();z=SwitchProfile("Лаборатория",false);
   var cz=await z.Visit(site);
   OK7(z.extensions08&&z.Props(true).AreBrowserExtensionsEnabled==false,"named profile opt-in only");
   string fixture=Path.Combine(root07,"Demo08");Directory.CreateDirectory(fixture);
   File.WriteAllText(Path.Combine(fixture,"manifest.json"),"{\"manifest_version\":3,\"name\":\"LUMAKI Fixture\",\"version\":\"1.0\"}",new UTF8Encoding(false));
   var ext=await z.Install08(cz.Profile,fixture);string testId=ext.Id;Log7("enabled "+ext.IsEnabled+" count "+(await cz.Profile.GetBrowserExtensionsAsync()).Count);
   OK7((await cz.Profile.GetBrowserExtensionsAsync()).Any(addon=>addon.Id==testId&&addon.IsEnabled)&&z.Managed08(testId),"harmless manifest added");
   await ext.EnableAsync(false);OK7(!(await cz.Profile.GetBrowserExtensionsAsync()).Single(addon=>addon.Id==testId).IsEnabled,"extension disabled");
   await ext.EnableAsync(true);await z.Remove08(ext);OK7(!(await cz.Profile.GetBrowserExtensionsAsync()).Any(addon=>addon.Id==testId)&&!z.Managed08(testId),"extension removed");
   z.Preferences(7);await z.Shot("LUMAKI-08-Extensions");z.HidePrefs();
   z.w.Close();w.Activate();Click("Home");await Task.Delay(280);
   foreach(string id in new[]{"Passwords","RailToggle","ProviderBar","ProviderHome","Shield"})OK7(System.Windows.Automation.AutomationProperties.GetName(B(id))!="","name "+id);
   B("Back").Focus();B("ProviderBar").Focus();OK7(B("ProviderBar").MoveFocus(new System.Windows.Input.TraversalRequest(System.Windows.Input.FocusNavigationDirection.Next)),"keyboard focus next");
   await x.Visit(site);OK7(x.Dev08(),"DevTools API accepted");await Task.Delay(800);
   Log7("DONE");
 }
}