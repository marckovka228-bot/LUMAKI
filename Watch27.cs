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

 FileSystemWatcher watch27;
 System.Windows.Threading.DispatcherTimer tick27;
 Action render27;ScrollChangedEventHandler more27;
 int tries27;
 void StopWatch27(){
  render27=null;if(more27!=null){Get<ScrollViewer>("SideScroll").ScrollChanged-=more27;more27=null;}
  var old=watch27;watch27=null;if(old!=null)old.Dispose();
  if(tick27!=null){tick27.Stop();tick27=null;}
 }
 void Signal27(object sender,int[] pending){
  var state=pending;
  if(System.Threading.Interlocked.Exchange(ref state[0],1)!=0)return;
  try{w.Dispatcher.BeginInvoke(new Action(()=>{
   System.Threading.Interlocked.Exchange(ref state[0],0);
   if(sender!=watch27||tick27==null||panel!=2||priv)return;
   tries27=0;tick27.Stop();tick27.Start();
  }));}catch{System.Threading.Interlocked.Exchange(ref state[0],0);}
 }
 void ReadWatch27(bool opening){
  if(panel!=2||priv)return;
  var prior=lists[2];
  try{
   using(Lock22())ReadJournal26();
   if(prior==lists[2])return;
   foreach(var b in Peers25())if(b.panel==2&&(!opening||b!=this))b.DrawHistory27();
  }catch(IOException ex){
   if(Contended26(ex)&&tick27!=null&&tries27++<4){tick27.Start();return;}
   HideJournal27();
  }catch{HideJournal27();}
 }
 void HideJournal27(){
  lists[2]=new List<Entry>();index15=null;Hide15();Warn22(FileName(2));
  if(render27!=null)render27();
 }
 void WatchHistory27(){
  if(priv)return;
  try{
   var timer=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromMilliseconds(190)};
   tick27=timer;
   timer.Tick+=delegate{timer.Stop();if(tick27==timer)ReadWatch27(false);};
   var f=new FileSystemWatcher(folder,Path.GetFileName(FileName(2))){NotifyFilter=NotifyFilters.FileName|NotifyFilters.LastWrite|NotifyFilters.Size,IncludeSubdirectories=false};
   watch27=f;var pending=new int[1];
   f.Changed+=(s,e)=>Signal27(s,pending);f.Created+=(s,e)=>Signal27(s,pending);f.Deleted+=(s,e)=>Signal27(s,pending);f.Renamed+=(s,e)=>Signal27(s,pending);f.Error+=(s,e)=>Signal27(s,pending);
   f.EnableRaisingEvents=true;
  }catch{StopWatch27();Note("Автообновление недоступно. Откройте журнал заново.");}
  tries27=0;ReadWatch27(true);
 }
 void DrawHistory27(){
  if(panel!=2||priv)return;
  if(render27==null||lists[2].Count==0){ShowPanel(2);return;}
  var scroll=Get<ScrollViewer>("SideScroll");double offset=scroll.VerticalOffset;
  render27();scroll.ScrollToVerticalOffset(offset);
 }
}