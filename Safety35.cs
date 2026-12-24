// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
partial class Browser {
 bool MainExtension35(CoreWebView2Profile p){
   return false; // Security Edition: mutable unpacked extensions disabled.
 }
 CoreWebView2 Scope35(){
  if(priv||!extensions08||folder==root07)return null;
  var target=current!=null&&current.Box!=0?current:tabs.FirstOrDefault(t=>t.Box==0&&Core(t)!=null);
  var c=Core(target);if(c!=null)Check31(c,target.Box);
  return c;
 }
 string Summary35(string id){
  try{
   string f=Marker08(id);
   if(!PlainFile16(f)||!File.Exists(f)||new FileInfo(f).Length>204800)return null;
   var text=File.ReadAllText(f,new System.Text.UTF8Encoding(false,true));
   if(text.Length<1||text.Length>49152||text.Any(x=>x!='\n'&&x!='\r'&&HiddenChar14(x)))return null;
   return text;
  }catch{return null;}
 }
 async Task Toggle35(CoreWebView2Profile p,CoreWebView2BrowserExtension ext,bool on,bool confirmed){
  if(!confirmed||priv||!extensions08||p.IsInPrivateModeEnabled||folder==root07||on&&(!MainExtension35(p)||Summary35(ext.Id)==null))throw new InvalidOperationException();
  var active=(await p.GetBrowserExtensionsAsync()).Single(x=>x.Id==ext.Id);await active.EnableAsync(on);
  if((await p.GetBrowserExtensionsAsync()).Single(x=>x.Id==ext.Id).IsEnabled!=on)throw new InvalidOperationException();
 }
 bool Confirm35(Window owner,string title,string what){
  return MessageBox.Show(owner,what+" «"+title+"»? Изменения действуют для профиля выбранной вкладки.","Расширения",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)==MessageBoxResult.Yes;
 }
}