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

 TextBox Search27(){return Items.Children.OfType<Border>().Select(b=>b.Child).OfType<TextBox>().First();}
 void Perform27(string action){
  var buttons=Items.Children.OfType<Button>().Concat(Items.Children.OfType<WrapPanel>().SelectMany(p=>p.Children.OfType<Button>()));
  var btn=buttons.First(x=>AutomationProperties.GetName(x)==action);
  Require16(btn.IsEnabled);btn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
 }
 async Task FilterWait28(){
  for(int i=0;i<80&&delay28!=null;i++)await Task.Delay(50);
  OK7(delay28==null,"28 deferred search completed");
 }
 async Task CheckLarge28(string site){
  if(restart7){var saved=ReadSets15().Single();OK7(saved.Pages.Count==1&&saved.Pages[0].Url.EndsWith("/297"),"28 exact selection on restart");return;}
  await Visit(site);
  ShowPanel(2);var active=watch27;
  for(int i=0;i<100;i++){File.SetLastWriteTimeUtc(FileName(2),DateTime.UtcNow);await Task.Yield();}
  await Task.Delay(650);OK7(active==watch27&&tick27!=null&&!tick27.IsEnabled&&lists[2].Count==1,"28 watch burst settles");
  for(int i=0;i<20;i++){ShowPanel(-1);ShowPanel(2);}
  ShowPanel(-1);OK7(watch27==null&&tick27==null&&render27==null,"28 watch disposal");
  w.Width=745;w.Height=614;
  for(int i=2;i<=300;i++){var t=CreateTab12();t.Url=site+"/page/"+i;t.SavedTitle15="Topic "+i;t.Deferred=true;}
  OK7(tabs.Count==300&&tabs.Count(t=>Core(t)!=null)==1,"28 300 tabs one live view");
  ShowPanel(10);var body=Items.Children.OfType<StackPanel>().First();
  OK7(body.Children.Count<=16&&body.Children.Count>=14,"28 bounded tab search");
  var f=Search27();for(int i=0;i<25;i++)f.Text="Topic "+i;f.Text="Topic 297";await FilterWait28();
  Log7("28 last count "+body.Children.Count);OK7(body.Children.Count==1&&((Button)body.Children[0]).ToolTip.ToString().EndsWith("/297"),"28 last query wins");
  f.Text="not-in-fixture";await FilterWait28();OK7(body.Children[0] is TextBlock,"28 empty result");
  f.Text="Topic";ShowPanel(-1);OK7(delay28==null,"28 no pending search");
  CollectionEditor15(null);
  Func<List<CheckBox>> boxes=()=>((StackPanel)Items.Children.OfType<ScrollViewer>().Single().Content).Children.OfType<Border>().Select(r=>(CheckBox)r.Child).ToList();
  OK7(boxes().Count==12,"28 bounded picker");
  Perform27("Снять все");Perform27("Далее");OK7(boxes()[0].Tag==tabs[12],"28 next");Perform27("Назад");
  Search27().Text="Наброски";
  var search=Items.Children.OfType<Border>().Select(b=>b.Child).OfType<TextBox>().Last();
  search.Text="Topic 297";await FilterWait28();
  OK7(boxes().Count==1&&boxes()[0].Tag==tabs[296],"28 exact filter");
  var box=boxes()[0];box.IsChecked=true;box.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));
  search.Text="";await FilterWait28();OK7(boxes().All(b=>b.IsChecked==false),"28 selected hidden only");
  search.Text="Topic 297";await FilterWait28();OK7(boxes()[0].IsChecked==true,"28 selection survives filtering");
  await Shot("Large28");Perform27("Сохранить");var group=ReadSets15().Single();OK7(group.Pages.Count==1&&group.Pages[0].Url.EndsWith("/297"),"28 save exact subset");
  ShowPanel(-1);
 }
 async Task Verify27(string site){
  if(restart7){
   var saved=ReadSets15().Single();OK7(saved.Pages.Count==2&&saved.Pages.First().Url.EndsWith("?read")&&saved.Pages.Last().Url.EndsWith("?art"),"27 restored subset only");
   OK7(!lists[2].Any(),"27 no history resurrection after restart");return;
  }
  var main=await Visit(site);ShowPanel(2);var search=Search27();search.Text="peer";
  var body=Items.Children.OfType<StackPanel>().First();
  OK7(watch27!=null&&!body.Children.OfType<DockPanel>().Any(),"27 observer on open empty query");
  string path=Process.GetCurrentProcess().MainModule.FileName;
  using(var child=Process.Start(new ProcessStartInfo(path,"--peer26"){WorkingDirectory=AppDomain.CurrentDomain.BaseDirectory,UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden})){
   try{
    await WaitSignal26("ready26.test");
    for(int i=0;i<60&&!body.Children.OfType<DockPanel>().Any();i++)await Task.Delay(60);
    OK7(body.Children.OfType<DockPanel>().Count()==1&&Search27()==search&&search.Text=="peer","27 cross process updates keep search input");
    search.Text="second";File.WriteAllText("go26.test","go");await WaitSignal26("nav26.test");
    for(int i=0;i<60&&!body.Children.OfType<DockPanel>().Any();i++)await Task.Delay(60);
    OK7(body.Children.OfType<DockPanel>().Count()==1&&lists[2].Any(e=>e.Url.EndsWith("?second")),"27 live second visit");
    await Shot17("Watch");
   }finally{File.WriteAllText("stop26.test","stop");}
   for(int i=0;i<300&&!child.HasExited;i++)await Task.Delay(80);
   OK7(child.HasExited&&!File.Exists("failed26.test"),"27 peer closed");
  }
  ShowPanel(-1);OK7(watch27==null&&tick27==null&&render27==null,"27 observer disposed");
  var other=SwitchProfile("Сосед27",true);await other.Visit(site+"?neighbor");other.ShowPanel(2);
  var inc=NewWindow(true);await inc.Visit(site+"?private");inc.ShowPanel(2);inc.CollectionEditor15(null);
  OK7(inc.panel==2&&inc.watch27==null&&!inc.ReadSets15().Any(),"27 no observer or picker in private");
  inc.w.Close();ShowPanel(2);await Erase25(1,0,true);await Task.Delay(430);
  OK7(lists[2].Count==0&&other.lists[2].Count==1&&other.lists[2].First().Url.EndsWith("?neighbor"),"27 cleared only current profile");
  other.w.Close();ShowPanel(-1);
  NewTab();var read=current;await Visit(site+"?read");NewTab();await Visit(site+"?token=fixture");NewTab();var art=current;await Visit(site+"?art");
  w.Width=895;w.Height=656;CollectionEditor15(null);
  Func<List<CheckBox>> list=()=>((StackPanel)Items.Children.OfType<ScrollViewer>().Single().Content).Children.OfType<Border>().Select(r=>(CheckBox)r.Child).ToList();
  OK7(list().Count==3&&list().All(b=>b.IsChecked==true),"27 sensitive URL excluded");
  Perform27("Снять все");OK7(list().All(b=>b.IsChecked==false),"27 clear selection");Perform27("Текущая");
  OK7(list().Single(b=>b.IsChecked==true).Tag==art,"27 current only");Perform27("Отмена");OK7(ReadSets15().Count==0&&tabs.Count==4,"27 cancel untouched");
  CollectionEditor15(null);Search27().Text="Для чтения";Perform27("Снять все");Perform27("Все");OK7(list().All(x=>x.IsChecked==true),"27 all eligible");
  var first=list()[0];first.IsChecked=false;first.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));
  await Shot17("Picker");Perform27("Сохранить");
  var result=ReadSets15().Single();OK7(result.Pages.Select(p=>p.Url).SequenceEqual(new[]{read.Url,art.Url})&&tabs.Count==4&&!File.ReadAllText(Archive15).Contains("token="),"27 specific subset retained");
  ShowPanel(-1);MainMenu();var prev=menu05;menu05.IsOpen=false;MainMenu();OK7(prev==menu05,"27 popup reused");menu05.IsOpen=false;
  NewTab();MainMenu();OK7(prev!=menu05,"27 context invalidation");menu05.IsOpen=false;
  ShowPanel(2);for(int i=0;i<8;i++){ShowPanel(-1);ShowPanel(2);}ShowPanel(-1);
  OK7(watch27==null&&tick27==null,"27 repeat observer disposal");
  OK7(await Erase25(1,0,true)&&ReadSets15().Count==1,"27 final history cleanup");
 }
}