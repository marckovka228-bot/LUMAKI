// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Linq;
using System.Threading.Tasks;
partial class Browser{
 async System.Threading.Tasks.Task Bench09(string site){
 var proc=System.Diagnostics.Process.GetCurrentProcess();var elapsed=(DateTime.Now-proc.StartTime).TotalMilliseconds;
 Log7("first render+fixture ms "+(int)elapsed);
 for(int i=0;i<5;i++)lists[3].Add(new Entry("Local",site+"?bench="+i){Flags=i==0?"a":""});
 Reopen();for(int i=0;i<300&&(Core(current)==null||tabs.Any(t=>t.View!=null&&(Core(t)==null||t.Busy)));i++)await System.Threading.Tasks.Task.Delay(100);
 await System.Threading.Tasks.Task.Delay(1000);
 long mem=0;int count=0;foreach(var info in Core(current).Environment.GetProcessInfos())try{mem+=System.Diagnostics.Process.GetProcessById(info.ProcessId).WorkingSet64;count++;}catch(Exception){}
 proc.Refresh();Log7("local tabs "+tabs.Count+" live "+tabs.Count(t=>t.View!=null)+" wv processes "+count+" sum working set MiB "+(mem+proc.WorkingSet64)/1048576+" app MiB "+proc.WorkingSet64/1048576+" host CPU ms "+(int)proc.TotalProcessorTime.TotalMilliseconds);
 Select(tabs[4]);await System.Threading.Tasks.Task.Delay(1600);OK7(Core(current)!=null&&Core(current).Source==site+"?bench=4","select background tab");
}
 async Task Ui09(){
   Log7("rules "+network.ubo+" uAssets "+network.easy+" EasyList "+network.hosts.Count+" AdAway");
   OK7(network.ubo>20&&network.easy>10000&&network.hosts.Count>3000&&AdHost("analytics.163.com"),"bundled lists");
   var temp=new Network09();temp.Parse(new[]{"||sample.test^","||limited.test^$third-party","@@||keep.sample.test^","!#if x","||ignore.test^","!#endif"});
   OK7(temp.Block("a.sample.test")&&!temp.Block("keep.sample.test")&&!temp.Block("limited.test")&&!temp.Block("ignore.test"),"exception and restricted syntax");
   var raw=File.ReadAllBytes(D09("EasyList.txt"));Replace09(raw);
   try{Replace09(new byte[]{49,50});throw new Exception("bad list accepted");}catch(InvalidDataException){}
   OK7(File.ReadAllBytes(Custom09).SequenceEqual(raw),"invalid update retained previous file");
   Replace09(raw);OK7(File.Exists(Custom09+".bak"),"atomic backup");
   OK7(B("Profiles07").Visibility==Visibility.Collapsed,"no account rail");
   var first=lists[0][0];Move09(first,2);OK7(lists[0][2]==first,"tile order");Move09(first,0);
   Editor09(null);var fields=Items.Children.OfType<Border>().Select(b=>b.Child).OfType<TextBox>().ToArray();
   fields[0].Text="example.org";fields[1].Text="Моя студия";await Shot("LUMAKI-09-Editor");
   Items.Children.OfType<Button>().First().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
   OK7(lists[0].Last().Url=="https://example.org/","editor save");Delete09(0,lists[0].Last());
   var d=DateTime.Now;string[] titles={"Галерея сообщества","Календарь встреч и мастер-классов","Лесное радио · архив выпусков и материалы прошлой недели","Заметки художника","Цветовые палитры","Справочник по рисованию"};
   for(int i=0;i<75;i++)lists[2].Add(new Entry(d.AddDays(-i/3).ToString("yyyy-MM-dd HH:mm",System.Globalization.CultureInfo.InvariantCulture)+"   "+titles[i%6],"https://"+new[]{"ru.wikifur.com","www.deviantart.com","www.youtube.com","art.example.org","color.example.org","docs.example.org"}[i%6]+"/"+new string('a',120)+i));
   ShowPanel(2);await Shot("LUMAKI-09-History");
   var search=(TextBox)Items.Children.OfType<Border>().First().Child;var body=Items.Children.OfType<StackPanel>().First();
   OK7(body.Children.OfType<DockPanel>().Count()==14,"initial 14 history rows");
   body.Children.OfType<Button>().Last().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
   OK7(body.Children.OfType<DockPanel>().Count()==28,"expand to 28 history rows");
   search.Text="радио";OK7(body.Children.OfType<DockPanel>().Count()==13,"search filter");
   double before=w.Width;w.Width=740;w.UpdateLayout();await Shot("LUMAKI-09-Narrow");
   OK7(Get<ScrollViewer>("SideScroll").ScrollableWidth==0,"no horizontal scroll");
   w.Width=before;Log7("DPI "+System.Windows.Media.VisualTreeHelper.GetDpi(w).PixelsPerInchX);
   lists[2].Clear();Save(2);ShowPanel(-1);
   var home=current;NewTab();string target="https://article.test/story.html?history";
   lists[2].Add(new Entry("Проверка журнала",target));ShowPanel(2);
   var row=Items.Children.OfType<StackPanel>().First().Children.OfType<DockPanel>().First();
   row.Children.OfType<Button>().Last().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
   for(int n=0;n<280&&(Core(current)==null||current.Busy||Core(current).Source!=target);n++)await Task.Delay(100);
   OK7(Core(current)!=null&&Core(current).Source==target&&current.Error=="","history opens website");
   Close(current);Select(home);var removed=lists[2][0];Delete09(2,removed);OK7(!lists[2].Contains(removed),"history delete");
   lists[2].Clear();Save(2);ShowPanel(-1);
   var sample=Path.Combine(folder,"firefox-export.html");File.WriteAllText(sample,"<DL><H3>Art</H3><DL><A HREF='https://example.org/'>Art</A><A HREF='https://example.org/'>Art</A><A HREF='javascript:void(0)'>bad</A></DL></DL>");
   OK7(Import(sample)==1&&Import(sample)==0&&lists[1][0].Group=="Art","Firefox HTML dedupe");lists[1].Clear();Save(1);Bar();
 }
}