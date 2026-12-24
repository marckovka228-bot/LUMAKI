// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Automation;
using System.Windows.Input;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Web.WebView2.Core;
[assembly:System.Reflection.AssemblyVersion("0.41.1.0")]
[assembly:System.Reflection.AssemblyFileVersion("0.41.1.0")]
[assembly:System.Reflection.AssemblyProduct("LUMAKI Open Source Preview")]
[assembly:System.Reflection.AssemblyTitle("LUMAKI Open Source Preview")]
partial class Browser {
 UIElement Tile08(string url,TextBlock fallback){
  var host=new Uri(url).IdnHost;
  var grid=new Grid{Width=40,Height=40};
  Action<string,string> shape=(path,hex)=>grid.Children.Add(new System.Windows.Shapes.Path{Data=Geometry.Parse(path),Fill=Ink(hex)});
  if(host=="www.youtube.com"||host=="youtube.com"){
   grid.Children.Add(new Border{Height=27,CornerRadius=new CornerRadius(8),Background=Ink("#FC294A")});
   shape("M16,13 L28,20 16,27 Z","#FFFFFF");
  }else if(host=="ru.wikifur.com"||host=="wikifur.com"){
   shape("M5,31 C5,25 14,15 20,15 C26,15 35,25 35,31 C35,39 26,34 20,34 C14,34 5,39 5,31 Z","#FF86C1");
   foreach(Point p in new[]{new Point(5,16),new Point(14,8),new Point(26,8),new Point(35,16)})
    grid.Children.Add(new System.Windows.Shapes.Path{Data=new EllipseGeometry(p,4,5.5),Fill=Ink("#FF86C1")});
  }else if(host=="www.deviantart.com"||host=="deviantart.com"){
   shape("M4,28 L8,5 31,20 22,30 4,36 Z","#67F5A4");
   shape("M7,34 L15,22 18,24 8,35 Z M13,21 A4,4 0 1 0 21,21 A4,4 0 1 0 13,21","#323042");
   shape("M13,5 L18,1 37,14 33,19 Z","#ADFFE1");
  }else return fallback;
  return grid;
 }
 bool extensions08;
 string Flag08{get{return Path.Combine(folder,"extensions-opt-in");}}
 void Init08(){
   extensions08=false;
  LoadAds08();
  AutomationProperties.SetName(Get<TextBox>("Filter"),"Поиск по настройкам");
 }
 bool Dev08(){
  if(!Page())return false;
  try{var c=Core(current);if(!c.Settings.AreDevToolsEnabled)return false;c.OpenDevToolsWindow();return true;}
  catch(Exception){if(!test)MessageBox.Show(w,"Инструменты недоступны в этой версии WebView2.");return false;}
 }
 void ExtensionSettings08(){
  Setting(7,"Расширения: отключены",ExtensionDisabled40+" Запуск локальных расширений недоступен даже при старой настройке.", "Инвентаризация",()=>ExtensionInventory40());
 }
 void Dark09(Window dialog){
  dialog.SourceInitialized+=delegate{int yes=1;DwmSetWindowAttribute(new System.Windows.Interop.WindowInteropHelper(dialog).Handle,20,ref yes,4);};
 }
 string access09="";
 bool Review08(string path){
  var f=new FileInfo(path);
  if(f.Name.ToLowerInvariant()!="manifest.json"||new Uri(f.FullName).IsUnc||!CheckFolder14(f.DirectoryName)||(f.Attributes&FileAttributes.ReparsePoint)!=0||f.Length>262144)throw new InvalidDataException();
  var raw=File.ReadAllText(path);
  bool broad;var summary=ExtensionReview16(raw,out broad);access09=summary;
  var win=new Window{Owner=w,Title="Подтверждение доступа",Width=630,Height=550,WindowStartupLocation=WindowStartupLocation.CenterOwner,Background=Ink("#191922")};
  Dark09(win);var body=new DockPanel{Margin=new Thickness(16)};win.Content=body;
  var warn=new TextBlock{Text="Расширение запустится сразу. Оно может читать данные на доступных сайтах, в том числе вводимые пароли. Проверьте источник и файлы папки. Не устанавливайте непроверенный код."+(broad?"\nВнимание! Заявлен широкий или чувствительный доступ.":""),Foreground=Ink("#FF97C9"),TextWrapping=TextWrapping.Wrap,FontSize=15,Margin=new Thickness(0,0,0,12)};
  DockPanel.SetDock(warn,Dock.Top);body.Children.Add(warn);
  var bar=new WrapPanel();DockPanel.SetDock(bar,Dock.Bottom);body.Children.Add(bar);
  var cancel=ActionButton("Отмена",()=>win.Close());cancel.IsCancel=true;cancel.IsDefault=true;bar.Children.Add(cancel);
  bar.Children.Add(ActionButton("Установить",()=>win.DialogResult=true));
  body.Children.Add(new TextBox{Background=Ink("#11111B"),Foreground=Brushes.White,CaretBrush=Brushes.White,BorderThickness=new Thickness(0),Padding=new Thickness(12),Text=f.DirectoryName+"\n\nЗапрошенный доступ\n"+(summary==""?"В основных полях не указан":summary)+"\n\nМанифест\n"+raw,IsReadOnly=true,TextWrapping=TextWrapping.Wrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto});
  return win.ShowDialog()==true&&File.ReadAllText(path)==raw;
 }
 string Marker08(string id){
  if(id.Length!=32||id.Any(c=>c<'a'||c>'p'))throw new InvalidDataException();
  return Path.Combine(folder,"addon-"+id);
 }
 bool Managed08(string id){return id.Length==32&&id.All(c=>c>='a'&&c<='p')&&File.Exists(Marker08(id));}
 Task<CoreWebView2BrowserExtension> Install08(CoreWebView2Profile p,string dir){
  return Task.FromException<CoreWebView2BrowserExtension>(new InvalidOperationException(ExtensionDisabled40));
 }
 async Task Remove08(CoreWebView2BrowserExtension ext){
  string path=Marker08(ext.Id);await ext.RemoveAsync();File.Delete(path);
 }
 void Manage08(){ExtensionInventory40();}
}









