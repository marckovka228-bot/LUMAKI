// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Automation;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Threading.Tasks;
partial class Browser {

 void Tap16(Button button){button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
 async Task ExtraTest16(string site){
  var b=SwitchProfile("Инструменты16",true);
  b.Layout16(true);b.Click("New16");
  OK7(b.tabs.Count==2,"16 vertical new button");
  var chosen=b.current;await b.Visit(site);
  b.Click("New16");await Task.Delay(220);
  var row=b.rows16.Children.OfType<DockPanel>().Single(line=>line.Children.OfType<Button>().Last().Tag==chosen);
  Tap16(row.Children.OfType<Button>().Last());OK7(b.current==chosen,"16 vertical row select");
  await Task.Delay(180);
  row=b.rows16.Children.OfType<DockPanel>().Single(line=>line.Children.OfType<Button>().Last().Tag==chosen);
  Tap16(row.Children.OfType<Button>().First());OK7(chosen.Closed&&b.tabs.Count==2,"16 vertical close button");
  b.Keys(Key.T,ModifierKeys.Control|ModifierKeys.Shift);
  for(int i=0;i<350&&(b.Core(b.current)==null||b.current.Busy||b.Core(b.current).Source!=site);i++)await Task.Delay(60);
  OK7(b.Core(b.current)!=null&&b.Core(b.current).Source==site,"16 undo closed tab in vertical mode");
  b.Click("Buddy16");var modes=b.Items.Children.OfType<UniformGrid>().Single();
  var body=b.Items.Children.OfType<StackPanel>().Single();
  var task=body.Children.OfType<Border>().Select(x=>x.Child).OfType<TextBox>().Last();task.Text="Готово";
  Tap16(body.Children.OfType<Button>().First());
  OK7(b.tasks16.Count==1&&b.tasks16[0].Name=="Готово","16 new task via UI");
  Tap16(body.Children.OfType<DockPanel>().Single().Children.OfType<Button>().Last());
  OK7(b.tasks16.Single().Done,"16 completed via UI");
  Tap16((Button)modes.Children[1]);Tap16(body.Children.OfType<Button>().First());
  OK7(b.clock16.IsEnabled,"16 timer starts via button");Tap16(body.Children.OfType<Button>().Last());
  OK7(!b.clock16.IsEnabled,"16 timer can cancel");
  Tap16((Button)modes.Children[2]);var search=(TextBox)body.Children.OfType<Border>().First().Child;search.Text="article.test";
  var matches=body.Children.OfType<StackPanel>().Single();
  OK7(matches.Children.Count==1,"16 Lumo filters open tabs");Tap16((Button)matches.Children[0]);OK7(b.panel==-1&&b.current.Url==site,"16 Lumo switches to site");
  b.Preferences(0);b.ToggleBuddy16();OK7(!b.assistant16&&!b.B("Buddy16").IsVisible,"16 hide assistant");b.ToggleBuddy16();b.HidePrefs();
  b.Click("Spaces16");
  var space=(TextBox)b.Items.Children.OfType<Border>().First().Child;space.Text="Проект";Tap16(b.Items.Children.OfType<Button>().First());OK7(b.ReadSets15().Single().Name=="Проект","16 workspace via controls");
  b.ShowPanel(-1);
  var sw=System.Diagnostics.Stopwatch.StartNew();
  for(int i=0;i<21;i++){var t=b.CreateTab12();t.Url=site+"?defer="+i;t.Deferred=true;b.Update(t);}
  await Task.Delay(350);b.w.UpdateLayout();
  OK7(b.rows16.Children.OfType<DockPanel>().Count()==24&&b.tabs.Count(t=>t.View!=null)==1,"16 24 vertical tabs one active view");
  OK7(!Get<Grid>("Lumo").RenderTransform.HasAnimatedProperties,"16 background home animation stopped");var old=b.rows16.Children[0];var host=System.Diagnostics.Process.GetCurrentProcess();
  var a=host.TotalProcessorTime.TotalMilliseconds;sw.Restart();await Task.Delay(5000);host.Refresh();
  Log7("16 vertical idle sample "+sw.ElapsedMilliseconds+"ms host CPU ms "+(int)(host.TotalProcessorTime.TotalMilliseconds-a)+" host working set MiB "+(host.WorkingSet64>>20));
  OK7(old==b.rows16.Children[0],"16 no idle list rebuild");
  b.w.Close();w.Activate();
 }
}
