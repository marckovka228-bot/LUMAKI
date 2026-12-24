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


 async Task Idle29(){for(int j=0;j<3;j++)await w.Dispatcher.InvokeAsync(()=>w.UpdateLayout(),System.Windows.Threading.DispatcherPriority.ApplicationIdle);}
 [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
 WeakReference Cycle29(){
  var t=CreateTab12();Update(t);MoveGroup(t,"Transient");Select(t);var weak=new WeakReference(t.Capsule);Close(t);return weak;
 }
 [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
 WeakReference PrivateCycle29(){
  var b=NewWindow(true);
  for(int i=1;i<55;i++){var t=b.CreateTab12();b.Update(t);}
  b.BuildStrip();b.Select(b.tabs.Last());b.w.UpdateLayout();
  Log7("29 priv "+b.priv+" heads "+b.tabs.Count(t=>t.Head!=null)+" watch "+(b.watch27!=null)+" web "+b.tabs.Count(t=>b.Core(t)!=null)+" width "+b.w.ActualWidth+" offset "+b.start29+".."+b.finish29);
  OK7(b.priv&&b.tabs.Count(t=>t.Head!=null)<28&&b.watch27==null&&b.tabs.All(t=>b.Core(t)==null),"29 private bounded");
  var weak=new WeakReference(b.w);b.w.Close();return weak;
 }
 async Task RunStrip29(string site){
  w.Width=905;w.Height=655;
  var browser=await Visit(site);var first=current;
  var encoder=new System.Windows.Media.Imaging.PngBitmapEncoder();
  encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(System.Windows.Media.Imaging.BitmapSource.Create(16,16,96,96,PixelFormats.Bgra32,null,Enumerable.Repeat((byte)255,1024).ToArray(),64)));
  var mem=new MemoryStream();encoder.Save(mem);mem.Position=0;
  OK7(Icon29(mem)!=null&&Icon29(new MemoryStream(new byte[1048577]))==null,"29 bounded PNG");
  await browser.ExecuteScriptAsync("document.title='Local 29';let l=document.createElement('link');l.rel='icon';l.href='data:image/png;base64,"+Convert.ToBase64String(mem.ToArray())+"';document.head.appendChild(l)");
  for(int i=0;i<40&&(first.Caption29!="Local 29"||first.Icon==null||first.Fetching29);i++)await Task.Delay(85);
  OK7(first.Caption29=="Local 29"&&first.Label.ToolTip.ToString()=="Local 29","29 changed title");
  Log7("29 engine favicon "+(first.Icon!=null));
  await Visit(site+"?clean");
  OK7(first.Caption29!="Local 29","29 navigation title reset");
  NewTab();var second=current;await Visit(site+"?two");Start17(first);await Idle29();OK7(paired17(first)&&paired17(second),"29 pair");
  for(int i=3;i<=300;i++){var t=CreateTab12();t.Url=site+"/page/"+i;t.SavedTitle15="Лист "+i;t.Deferred=true;Update(t);}
  BuildStrip();await Idle29();var sc=Get<ScrollViewer>("TabScroll");var bar=bar32;
  OK7(tabs.Count(t=>t.Label!=null)<28&&tabs.Count(t=>Core(t)!=null)==2,"29 bounded horizontal");
  for(int i=0;i<8;i++){
   sc.ScrollToHorizontalOffset(sc.ScrollableWidth*i/7);await Idle29();
   OK7(bar.Children.Count<22&&tabs.Count(t=>t.Head!=null)<=26,"29 bounded scroll");
  }
  OK7(tabs.Last().Capsule!=null&&tabs.Last().Capsule.IsVisible&&paired17(first)&&paired17(second),"29 end with split retained");
  var a=tabs[100];var b=tabs[101];Pin(a);OK7(tabs[0]==a&&a.Pinned,"29 pin offscreen");Pin(a);
  MoveGroup(a,"Sketch");MoveGroup(b,"Sketch");Fold("Sketch");OK7(!strip29.Contains(a)&&strip29.Contains("Sketch"),"29 group collapsed");
  Fold("Sketch");DropTab12(b,"Sketch",a,false);OK7(tabs.IndexOf(b)+1==tabs.IndexOf(a),"29 reorder command");
  End17();Select(tabs.First());await Idle29();
  b.Url=site+"?other";Select(b);for(int i=0;i<120&&(b.Busy||Core(b)==null||b.Home);i++)await Task.Delay(80);await Idle29();
  OK7(current==b&&b.Label!=null&&b.Label.IsVisible&&b.Label.ContextMenu!=null&&AutomationProperties.GetName(b.Label)!="","29 activate far tab");
  w.Width=715;await Idle29();
  var pos=b.Capsule.TranslatePoint(new Point(),sc);
  OK7(pos.X>=-2&&pos.X+b.Capsule.ActualWidth<=sc.ViewportWidth+3,"29 narrow active in viewport");
  w.Width=905;await Idle29();await Shot("Range29");
  Layout16(true);await Idle29();OK7(rows16.Children.Count<25&&rows16.Children.OfType<DockPanel>().Any(row=>row.Children.OfType<Button>().Any(z=>z.Tag==b)),"29 vertical current visible");
  var vs=Get<ScrollViewer>("Scroll29");vs.ScrollToTop();await Idle29();
  OK7(rows16.Children.OfType<DockPanel>().First().Children.OfType<Button>().Last().Tag==tabs.First(),"29 vertical first");
  search16.Text="Лист 297";await Idle29();OK7(rows16.Children.OfType<DockPanel>().Count()==1,"29 vertical match");
  search16.Clear();vs.ScrollToBottom();await Idle29();await Shot("Column29");
  Layout16(false);Select(first);await Idle29();
  var refs=new List<WeakReference>();for(int i=0;i<12;i++){refs.Add(Cycle29());await Idle29();}
  Select(first);await Idle29();var windows29=new List<WeakReference>();for(int i=0;i<3;i++){windows29.Add(PrivateCycle29());await Idle29();}
  await Task.Delay(650);await Idle29();GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();
  Log7("29 retained capsules "+refs.Count(x=>x.IsAlive)+" /12 windows "+windows29.Count(x=>x.IsAlive)+" /3");
  for(int i=0;i<4&&windows29.Any(x=>x.IsAlive);i++){
   await Task.Delay(800);await Idle29();GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();
   Log7("29 delayed windows "+windows29.Count(x=>x.IsAlive)+" /3 registry "+windows.Count);
  }
  OK7(tabs.Count==300&&!strip29.Contains("Transient"),"29 repeat cycle");
  foreach(var t in tabs.Skip(20).ToArray())Close(t);
  await Idle29();OK7(tabs.Count==20&&tabs.All(t=>t.Capsule!=null&&!double.IsNaN(t.Label.Width))&&strip29.Count==0,"29 legacy layout restored");
  NewTab();await Visit(site+"?restore");Close(current);Undo();await Idle29();OK7(tabs.Count==21,"29 reopen");
 }
}