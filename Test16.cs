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

 async Task Verify16(string site){
  if(File.Exists("JustNative16.flag")){await NativeTest16(site);return;}
  if(restart7){
   TransferRestart16();LoadBuddy16();OK7(vertical16&&!mini16&&tasks16.Single().Done&&note16=="Проба"&&ReadSets15().Count==2,"16 restart layout notebook tasks and sets");
   return;
  }
  var a=current;await Visit(site);Pin(a);NewTab();var b=current;await Visit(site+"?two");MoveGroup(b,"Работа");NewTab();var c=current;await Visit(site+"?three");MoveGroup(c,"Работа");
  Click("Layout16");await Task.Delay(350);
  OK7(vertical16&&column16.IsVisible&&!Get<ScrollViewer>("TabScroll").IsVisible&&rows16.Children.OfType<DockPanel>().Count()==3,"16 vertical list");
  search16.Text="three";OK7(rows16.Children.Count==1,"16 filter tabs");search16.Clear();
  Fold("Работа");await Task.Delay(200);OK7(rows16.Children.OfType<DockPanel>().Count()==1,"16 folded");Fold("Работа");
  var set=Collect15("Работа",tabs.ToList(),false);Collect15("Досуг",new List<Tab>{b},false);
  OK7(Swap16(set),"16 workspace switch");
  for(int i=0;i<400&&(Core(current)==null||current.Busy||Core(current).Source!=site+"?three");i++)await Task.Delay(60);
  OK7(tabs.Count==3&&tabs[0].Pinned&&tabs[1].Group=="Работа"&&tabs.Count(t=>t.View!=null)==1&&Core(current).Source==site+"?three","16 one live page and preserved pin order group");
  NewTab();await Shot("LUMAKI-16-Vertical");ShowPanel(13);await Shot("LUMAKI-16-Workspaces");ConfirmDesk16(set);await Shot("LUMAKI-16-Swap");Items.Children.OfType<Button>().First().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));OK7(tabs.Count==4&&panel==13,"16 switch cancellation preserves tabs");ShowPanel(-1);
  Click("Shrink16");OK7(column16.Width<80,"16 compact");
  Keys(Key.F11,0);OK7(!column16.IsVisible,"16 F11 hides");Keys(Key.F11,0);Click("Shrink16");
  Click("Buddy16");memo16.Text="Проба";tasks16.Add(new Job16{Name="Собрать палитру",Done=true});SaveBuddy16();
  ShowPanel(-1);ShowPanel(14);await Shot("LUMAKI-16-Lumo");
  Alarm16(TimeSpan.FromMilliseconds(200),"Перерыв");await Task.Delay(1450);OK7(Get<Border>("Alert16").IsVisible&&!clock16.IsEnabled,"16 timer fires once silently");Click("HideAlarm16");
  double width=w.Width;w.Width=715;await Shot("LUMAKI-16-Narrow");OK7(column16.Width<80,"16 narrow adjacent panels");w.Width=width;ShowPanel(-1);
  var secret=NewWindow(true);secret.ShowPanel(14);OK7(secret.memo16.Text==""&&secret.tasks16.Count==0,"16 private notebook isolated");secret.note16="private marker";secret.SaveBuddy16();secret.w.Close();LoadBuddy16();OK7(note16=="Проба","16 private no write");w.Activate();
  Click("Layout16");OK7(!vertical16&&Get<ScrollViewer>("TabScroll").IsVisible,"16 horizontal restored");Click("Layout16");await TransferTest16();await NativeTest16(site);await ExtraTest16(site);
 }
}
