// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Markup;
using Microsoft.Web.WebView2.Wpf;
using Microsoft.Web.WebView2.Core;

using System.Threading.Tasks;
partial class Browser {
 async Task<T> Limit18<T>(Task<T> task,int ms){
  if(await Task.WhenAny(task,Task.Delay(ms))!=task){Observe18(task);throw new TimeoutException();}
  return await task;
 }
 async void Observe18(Task task){try{await task;}catch{}}
 class Size18{public double width{get;set;}public double height{get;set;}}
 class Metrics18{public Size18 cssContentSize{get;set;}public Size18 cssVisualViewport{get;set;}}
 class Payload18{public string data{get;set;}}
 bool capturing18;
 static bool Fits18(double width,double height){return width>=1&&height>=1&&width<=8192&&height<=16000&&width*height<=12000000;}
 int Number18(byte[] a,int n){return ((int)a[n]<<24)|(a[n+1]<<16)|(a[n+2]<<8)|a[n+3];}
 bool Png18(byte[] a){
  return a!=null&&a.Length>40&&a.Length<=16777216&&a[0]==137&&a[1]==80&&a[2]==78&&a[3]==71&&Fits18(Number18(a,16),Number18(a,20));
 }
 async Task<byte[]> Preview18(CoreWebView2 c){
  using(var stream=new MemoryStream()){await c.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,stream);if(stream.Length>16777216)throw new InvalidDataException();return stream.ToArray();}
 }
 async Task<byte[]> Capture18(bool entire){
  if(capturing18||priv||!ready17(current)||!Page()||reader!=null||!current.View.IsVisible)throw new InvalidOperationException();
  var t=current;var c=Core(t);var nav=t.Navigation14;var src=c.Source;
  Func<bool> good=()=>CanRead18(t,c,nav,src)&&t.View.IsVisible;
  if(!good())throw new InvalidOperationException();
  capturing18=true;
  try{
   var dpi=VisualTreeHelper.GetDpi(t.View);double scale=Math.Max(1,dpi.DpiScaleX*t.View.ZoomFactor);
   if(!Fits18(Math.Ceiling(t.View.ActualWidth*dpi.DpiScaleX),Math.Ceiling(t.View.ActualHeight*dpi.DpiScaleY)))throw new InvalidDataException();
   var check=await Limit18(c.ExecuteScriptAsync("!!document.querySelector('input[type=password],input[autocomplete=current-password],input[autocomplete=new-password]')"),3000);
   if(check!="false"||!good())throw new InvalidOperationException();
   byte[] bytes;
   if(entire){
    var json=new System.Web.Script.Serialization.JavaScriptSerializer{MaxJsonLength=23000000,RecursionLimit=8};
    var metrics=json.Deserialize<Metrics18>(await Limit18(c.CallDevToolsProtocolMethodAsync("Page.getLayoutMetrics","{}"),4000));
    var size=metrics.cssContentSize;var x=Math.Ceiling(size.width);var y=Math.Ceiling(size.height);
    if(!Fits18(x*scale,y*scale))throw new InvalidDataException();
    if(!good())throw new InvalidOperationException();
    string opts=json.Serialize(new {format="png",captureBeyondViewport=true,fromSurface=true,clip=new{x=0,y=0,width=(int)x,height=(int)y,scale=1}});
    string reply=await Limit18(c.CallDevToolsProtocolMethodAsync("Page.captureScreenshot",opts),14000);
    if(reply.Length>22400000)throw new InvalidDataException();
    bytes=Convert.FromBase64String(json.Deserialize<Payload18>(reply).data);
   }else bytes=await Limit18(Preview18(c),8500);
   if(!good()||await Limit18(c.ExecuteScriptAsync("!!document.querySelector('input[type=password],input[autocomplete=current-password],input[autocomplete=new-password]')"),3000)!="false"||!good())throw new InvalidOperationException();
   if(!Png18(bytes))throw new InvalidDataException();
   return bytes;
  }finally{capturing18=false;}
 }
 void StorePng18(string path,byte[] png){
  if(priv||!Png18(png)||path.IndexOf(':',2)>=0||!Path.IsPathRooted(path)||path.StartsWith(@"\\")||path.IndexOf(':',2)>=0||!path.EndsWith(".png",StringComparison.OrdinalIgnoreCase)||File.Exists(path)||!SafeFolder18(Path.GetDirectoryName(path)))throw new IOException();
  string tmp=Path.Combine(Path.GetDirectoryName(path),Guid.NewGuid().ToString("N")+".tmp");
  bool own=false;
  try{using(var f=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){own=true;f.Write(png,0,png.Length);}File.Move(tmp,path);own=false;}
  finally{if(own)File.Delete(tmp);}
 }
 async void SavePng18(bool fullPage,TextBlock message){
  var t=current;if(priv||!ready17(t)||reader!=null||capturing18)return;
  var c=Core(t);var id=t.Navigation14;string src=c.Source;
  var dlg=new Microsoft.Win32.SaveFileDialog{Filter="PNG|*.png",AddExtension=true,DefaultExt=".png",FileName="LUMAKI-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".png",Title="Сохранить локально · на снимке могут быть личные данные",OverwritePrompt=false};
  try{
   if(dlg.ShowDialog(w)!=true)return;
   if(!CanRead18(t,c,id,src)||panel!=20||!Items.Children.Contains(message))throw new InvalidOperationException();
   message.Text="Создаю снимок…";byte[] data=await Capture18(fullPage);
   if(!CanRead18(t,c,id,src)||panel!=20||!Items.Children.Contains(message))return;
   StorePng18(dlg.FileName,data);message.Text="Сохранено · "+Number18(data,16)+" × "+Number18(data,20);
  }catch(InvalidDataException){message.Text="Слишком большой снимок. Попробуйте видимую область.";}
  catch(IOException){message.Text="Выберите новое имя PNG в обычной локальной папке.";}
  catch(TimeoutException){message.Text="Страница не ответила вовремя. Попробуйте видимую область.";}
  catch{message.Text="Снимок недоступен. Страница изменилась, защищена или содержит поле пароля.";}
 }
 void Screens18(){
  Get<TextBlock>("PanelTitle").Text="Снимок страницы";
  if(priv||reader!=null||!ready17(current)){Note("Откройте сайт в обычной вкладке.");return;}
  Note("Только активная страница. На снимке могут быть личные данные, включая содержимое встроенных блоков. Проверьте страницу перед сохранением.");
  var status=Note("PNG  ·  до 12 Мп и 16 МиБ");status.Foreground=Ink("#88F5BC");
  Row("Вся страница…",()=>SavePng18(true,status));Row("Видимая область…",()=>SavePng18(false,status));
  Note("Выберите новое имя на локальном диске. Приватные вкладки и страницы с полями пароля в основном документе исключены. Защищённые видео и ещё не загруженные блоки могут отсутствовать.");
 }
}