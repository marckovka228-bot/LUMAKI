// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Microsoft.Web.WebView2.Core;
partial class Browser {
 void BaseSafety14(CoreWebView2 c){var path=Path.GetFullPath(c.Environment.UserDataFolder).TrimEnd((char)92);if(!String.Equals(path,Path.Combine(folder,"Profile"),StringComparison.OrdinalIgnoreCase)&&!String.Equals(path,Path.Combine(folder,"PrivateRuntime"),StringComparison.OrdinalIgnoreCase))throw new IOException("Unexpected WebView2 runtime data path.");
  c.Settings.IsWebMessageEnabled=false;
  c.Settings.AreHostObjectsAllowed=false;
  c.Settings.IsReputationCheckingRequired=true;
  if(!c.Settings.IsReputationCheckingRequired)throw new InvalidOperationException("Проверка репутации WebView2 недоступна.");
 }
 void DownloadAddress14(Tab tab,CoreWebView2 c,string uri){
  if(!NavigationReady14(tab,c))return;
  if(tab.Pending==uri)tab.Transferred=true;
  if(tab.Url!=uri&&!tab.Transferred)return;
  string last=c.Source;
  if(Web(last)&&last!=uri){
   tab.Url=last;
   if(tab==current&&!tab.Home)address.Text=last;
  }else{
   tab.SkipSave12=true;
   if(tab.Url==uri)tab.Url="";
  }
  if(tab.Error.EndsWith("ConnectionAborted"))tab.Error="";
  Update(tab);
 }
 DispatcherTimer delayed14;
 Tab watching14;
 ulong request14;
 void WaitStatus14(Tab tab,TextBlock status){
  if(tab!=current)return;
  if(tab.Home||!tab.Busy||tab.Error!=""||closing12){
   if(delayed14!=null)delayed14.Stop();watching14=null;return;
  }
  if(watching14==tab&&request14==tab.Navigation14){
   if(!delayed14.IsEnabled)Slow14(status);
   return;
  }
  if(delayed14==null){
   delayed14=new DispatcherTimer{Interval=TimeSpan.FromSeconds(15)};
   delayed14.Tick+=delegate{delayed14.Stop();Slow14(status);};
   w.Closed+=delegate{delayed14.Stop();watching14=null;};
  }
  delayed14.Stop();watching14=tab;request14=tab.Navigation14;delayed14.Start();
 }
 void Slow14(TextBlock status){
  if(!closing12&&current!=null&&current==watching14&&current.Busy&&current.Navigation14==request14&&!current.Home&&current.Error==""){
   status.Text="Загрузка занимает больше времени. Нажмите здесь, чтобы остановить.";
   status.ToolTip="Остановить загрузку · Esc";status.Visibility=Visibility.Visible;
  }
 }
 // Opt-in deterministic QA fixture, available only under test profiles. No public host is remapped.
 bool offline14;
 string First14{get{return offline14?"https://first.lumaki.test/index.html":"https://www.nuget.org/";}}
 string Second14{get{return offline14?"https://second.lumaki.test/index.html":"https://api.nuget.org/v3/index.json";}}
 string Keyword14{get{return offline14?"TestLUMAKI":"NuGet";}}
 void LocalPages14(CoreWebView2 c){
  if(!test||!offline14)return;
  foreach(string addr in new[]{First14,Second14}){
   var host=new Uri(addr).Host;
   var dir=Path.Combine(folder,"QA14",host);
   Directory.CreateDirectory(dir);
   File.WriteAllText(Path.Combine(dir,"index.html"),"<!doctype html><meta charset=utf-8><title>QA "+host+"</title><main><h1>"+Keyword14+"</h1><p>Local browser verification, no remote content. "+host+"</p></main>",Encoding.UTF8);
   c.SetVirtualHostNameToFolderMapping(host,dir,CoreWebView2HostResourceAccessKind.Deny);
  }
 }
}
