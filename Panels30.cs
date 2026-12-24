// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;

partial class Browser {
 static readonly string[] ids30="Back Next Refresh Home Shield Star Downloads Favorites Journal Transfers Sessions Magnify Passwords Undo".Split(' ');
 static readonly string[] labels30="Назад|Вперёд|Обновить|Домой|Защита|Закладка|Загрузки|Закладки|История|Загрузки|Прошлые вкладки|Найти|Пароли|Вернуть вкладку".Split('|');
 static readonly int[] zone30={0,4,7,14};
 class Layout30{
  public int density;
  public bool previews,two;
  public int[] order=Enumerable.Range(0,14).ToArray();
  public bool[] hidden=new bool[14];
  public string Encode(){return (two?"R:":"")+density+"|"+(previews?"1":"0")+"|"+String.Join(",",order.Select(i=>(hidden[i]?"-":"")+(i+1)));}
  public static Layout30 Parse(string raw){
   if(raw==null||raw.Length>96)return null;
   bool two=raw.StartsWith("R:");string original=raw;if(two)raw=raw.Substring(2);var a=raw.Split('|');if(a.Length!=3||a[0].Length!=1||!"0123".Contains(a[0])||(a[1]!="1"&&a[1]!="0"))return null;
   var l=new Layout30{two=two,density=a[0][0]-'0',previews=a[1]=="1"};var keys=a[2].Split(',');
   if(keys.Length!=14)return null;
   for(int z=0;z<3;z++)for(int k=zone30[z];k<zone30[z+1];k++){
    int n;if(!int.TryParse(keys[k],out n)||n< -14||n>14)return null;
    int id=Math.Abs(n)-1;if(id<zone30[z]||id>=zone30[z+1]||n<0&&(id<3||id==4))return null;
    l.order[k]=id;l.hidden[id]=n<0;
   }
   return l.order.Distinct().Count()==14&&original==l.Encode()?l:null;
  }
 }
 Layout30 saved30=new Layout30(),draft30;
 Layout30 Active30{get{return draft30??saved30;}}
 int TabHeight30{get{return Active30.density==0?(compact?26:34):22+4*Active30.density;}}
 string path30{get{return Path.Combine(folder,"panels30.txt");}}
 void Init30(){
  try{if(!priv&&PlainFile16(path30)&&File.Exists(path30)&&new FileInfo(path30).Length<=96)saved30=Layout30.Parse(File.ReadAllText(path30))??saved30;}catch(Exception){}
  Render30();w.Closed+=delegate{ClearThumbs30();};
 }
 void Render30(){
  var l=Active30;
  for(int z=0;z<3;z++){
   var controls=l.order.Skip(zone30[z]).Take(zone30[z+1]-zone30[z]).Select(id=>B(ids30[id])).ToList();
   if(z==1)controls.Reverse();
   var root=(Panel)controls.First().Parent;
   int start=controls.Min(b=>root.Children.IndexOf(b));
   if(!controls.SequenceEqual(root.Children.Cast<UIElement>().Skip(start).Take(controls.Count))){
    foreach(var b in controls)root.Children.Remove(b);
    foreach(var b in controls)root.Children.Insert(start++,b);
   }
  }
  for(int i=0;i<14;i++){var b=B(ids30[i]);b.Visibility=l.hidden[i]?Visibility.Collapsed:Visibility.Visible;if(i>=7)b.Height=l.density==0?35:TabHeight30+1;}
  int h=TabHeight30;Get<Grid>("Strip").Height=h+15;chrome.CaptionHeight=h+9;
  var toolbar=Get<DockPanel>("Toolbar");toolbar.Margin=new Thickness(10,0,10,h==26?2:h==30?4:7);
  foreach(var b in toolbar.Children.OfType<Button>())b.Height=h+1;
  foreach(var t in tabs)if(t.Label!=null)t.Label.Height=t.X.Height=h;Rows32();Arrange15();
 }
 void Cancel30(){if(draft30==null)return;draft30=null;Render30();}
 bool Commit30(){
  if(draft30==null)return false;
  if(!priv)try{if(!PlainFile16(path30))return false;Write16(path30,draft30.Encode());}catch(Exception){return false;}
  saved30=draft30;draft30=null;if(!saved30.previews)ClearThumbs30();ShowPanel(-1);return true;
 }
 Button Btn30(string text,string hint,Action act,int width=0){
  var b=ActionButton(text,act);((TextBlock)b.Content).MaxWidth=244;b.ToolTip=hint;AutomationProperties.SetName(b,hint);
  b.Padding=new Thickness(5,5,5,5);b.Margin=new Thickness(2);b.MinHeight=29;if(width>0)b.Width=width;return b;
 }
 int group30;
 void Edit30(string focus=null,bool reset=false){
  if(draft30==null)draft30=Layout30.Parse(saved30.Encode());
  var l=draft30;
  Get<TextBlock>("PanelTitle").Text="Настроить панели";Items.Children.Clear();
  var pair=new System.Windows.Controls.Primitives.UniformGrid{Columns=2};
  var save=Btn30(priv?"Применить":"Сохранить","Применить раскладку",()=>{if(!Commit30())Note("Не удалось записать раскладку.");});
  save.Background=Ink("#355747");pair.Children.Add(save);pair.Children.Add(Btn30("Отмена","Отмена · Esc",()=>ShowPanel(-1)));Items.Children.Add(pair);
  if(priv)Note("Только в этом приватном окне. Миниатюры недоступны.");
  Note("Плотность • масштаб страниц сохраняется");
  var density=new System.Windows.Controls.Primitives.UniformGrid{Columns=2};Items.Children.Add(density);
  Button found=null;
  Action<Button,string,bool> paint=(button,key,on)=>{button.Tag=key;if(on){button.Background=Ink("#54324C");button.Foreground=Ink("#FFC6E6");}if(key==focus)found=button;};
  var rows=Btn30((l.two?"✓  ":"○  ")+"Два ряда вкладок","Два ряда · горизонтально от 840 DIP",()=>{l.two=!l.two;Render30();Edit30("double");});paint(rows,"double",l.two);Items.Children.Add(rows);if(l.two&&(vertical16||w.ActualWidth<840||quiet17))Note("Два ряда видны в горизонтальном режиме от 840 DIP вне фокуса.");if(!priv){var sets=Btn30("Мои раскладки…","Сохранить и выбрать раскладку",List32);paint(sets,"sets",false);Items.Children.Add(sets);}foreach(var n in Enumerable.Range(0,4)){
   var key="size"+n;var label=new[]{"По теме","Плотно","Средне","Свободно"}[n];
   var b=Btn30(label,"Плотность · "+label,()=>{l.density=n;Render30();Edit30(key);});paint(b,key,l.density==n);density.Children.Add(b);
  }
  var chooser=new System.Windows.Controls.Primitives.UniformGrid{Columns=2,Margin=new Thickness(0,10,0,4)};Items.Children.Add(chooser);
  foreach(int n in new[]{0,1}){
   string label=n==0?"Сверху":"Слева";var key="zone"+n;
   var b=Btn30(label,label,()=>{group30=n;Edit30(key);});paint(b,key,n==group30);chooser.Children.Add(b);
  }
  if(group30==1&&(!rail||quiet17))Note("Панель скрыта. Изменения будут видны после её включения.");
  foreach(int z in group30==1?new[]{2}:new[]{0,1}){
   Note(new[]{"Перед адресом","После адреса","Инструменты"}[z]);
   foreach(int k in Enumerable.Range(zone30[z],zone30[z+1]-zone30[z])){
    int id=l.order[k];string label=labels30[id];
    var line=new DockPanel{Margin=new Thickness(0,1,0,1)};
    foreach(int delta in new[]{1,-1}){
     var target=k+delta;string key=id+"move"+delta;
     var b=Btn30(z==2?(delta>0?"↓":"↑"):(delta>0?"→":"←"),label+(delta>0?" · позже":" · раньше"),()=>{
      l.order[k]=l.order[target];l.order[target]=id;Render30();
      Edit30(target==zone30[z]||target==zone30[z+1]-1?id+"move"+(-delta):key);
     },31);
     paint(b,key,false);b.IsEnabled=target>=zone30[z]&&target<zone30[z+1];DockPanel.SetDock(b,Dock.Right);line.Children.Add(b);
    }
    if(id<3||id==4)line.Children.Add(Text("  "+label,13));
    else{
     var key="toggle"+id;var b=Btn30((l.hidden[id]?"○  ":"✓  ")+label,(l.hidden[id]?"Показать ":"Скрыть ")+label,()=>{l.hidden[id]=!l.hidden[id];Render30();Edit30(key);});
     paint(b,key,false);b.HorizontalContentAlignment=HorizontalAlignment.Left;b.Foreground=Ink(l.hidden[id]?"#BBBBCB":"#9DEAC6");line.Children.Add(b);
    }
    Items.Children.Add(line);
   }
  }
  if(!priv){
   var opt=Btn30((l.previews?"✓  ":"○  ")+"Миниатюры по запросу","Разрешить снимки выбранных вкладок",()=>{l.previews=!l.previews;Edit30("preview");});
   paint(opt,"preview",l.previews);Items.Children.Add(opt);
   if(l.previews)Note("После сохранения нажмите правой кнопкой на активную вкладку → «Снять миниатюру». Видимая часть страницы может содержать личные данные. До 6 снимков в памяти окна.");
  }
  var clear=Btn30(reset?"Подтвердить сброс панелей":"Сбросить панели…",reset?"Подтвердить сброс":"Сбросить раскладку",()=>{if(reset){draft30=new Layout30();Render30();Edit30("reset");}else Edit30("reset",true);});
  paint(clear,"reset",false);Items.Children.Add(clear);
  if(found!=null){found.Focus();found.BringIntoView();}
 }
 class ShotTip30:ToolTip{
  public string title;
  public override string ToString(){return title;}
 }
 readonly Dictionary<Tab,BitmapSource> thumbs30=new Dictionary<Tab,BitmapSource>();
 readonly Queue<Tab> recent30=new Queue<Tab>();
 bool capturing30;
 int revision30;
 void Tip30(Tab t,string title){
  BitmapSource bmp;
  if(priv||!thumbs30.TryGetValue(t,out bmp)){t.Label.ToolTip=title;return;}
  var card=new StackPanel{Width=220};card.Children.Add(new Image{Source=bmp,Stretch=Stretch.Uniform,MaxHeight=142});
  var line=Text(title,13);line.MaxHeight=38;line.Margin=new Thickness(4,6,4,3);card.Children.Add(line);
  card.Children.Add(Text("Снимок вкладки",11,"#95EABE"));
  var tip=new ShotTip30{title=title,Background=Ink("#21202A"),BorderBrush=Ink("#484552"),Padding=new Thickness(8),Content=card};
  ToolTipService.SetInitialShowDelay(t.Label,620);ToolTipService.SetBetweenShowDelay(t.Label,0);t.Label.ToolTip=tip;
 }
 void Forget30(Tab t){
  if(!thumbs30.Remove(t))return;
  for(int i=recent30.Count;i>0;i--){var u=recent30.Dequeue();if(u!=t)recent30.Enqueue(u);}
  if(t.Label==null)return;
  var old=t.Label.ToolTip as ShotTip30;if(old!=null){old.IsOpen=false;old.Content=null;t.Label.ToolTip=old.title;}
  t.Label.ClearValue(ToolTipService.InitialShowDelayProperty);t.Label.ClearValue(ToolTipService.BetweenShowDelayProperty);
 }
 void ClearThumbs30(){revision30++;foreach(var t in thumbs30.Keys.ToArray())Forget30(t);}
 bool CanSnap30(Tab t){
  return !priv&&saved30.previews&&Active30.previews&&t==current&&ready17(t)&&!t.Busy&&t.View.IsVisible&&w.WindowState!=WindowState.Minimized&&t.View.ActualWidth>0&&t.View.ActualHeight>0;
 }
 async Task<bool> Snap30(Tab t){
  if(capturing30||!CanSnap30(t))return false;
  capturing30=true;
  try{
   var dpi=PresentationSource.FromVisual(w).CompositionTarget.TransformToDevice;
   if(t.View.ActualWidth*t.View.ActualHeight*dpi.M11*dpi.M22>4608000)return false;
   var c=Core(t);var nav=t.Navigation14;string uri=c.Source;int rev=revision30;
   using(var stream=new MemoryStream()){
    await c.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,stream);
    if(rev!=revision30||!CanSnap30(t)||nav!=t.Navigation14||Core(t)!=c||uri!=c.Source||stream.Length>20000000)return false;
    stream.Position=0;
    var image=new BitmapImage();image.BeginInit();image.CacheOption=BitmapCacheOption.OnLoad;
    image.DecodePixelWidth=220;image.StreamSource=stream;image.EndInit();image.Freeze();
    if(image.PixelHeight>600)return false;
    int h=image.PixelHeight;
    var pixels=new byte[220*h*4];var src=new FormatConvertedBitmap(image,PixelFormats.Bgra32,null,0);
    src.CopyPixels(pixels,880,0);
    var thumb=BitmapSource.Create(220,h,96,96,PixelFormats.Bgra32,null,pixels,880);thumb.Freeze();
    Forget30(t);if(thumbs30.Count>=6)Forget30(recent30.Peek());
    thumbs30[t]=thumb;recent30.Enqueue(t);if(t.Label!=null)Tip30(t,t.Caption29);return true;
   }
  }catch(Exception){return false;}finally{capturing30=false;}
 }
 void PreviewAction30(Tab t,ContextMenu menu){
  if(priv)return;
  var item=Choice("Снять миниатюру",async ()=>{
   if(thumbs30.ContainsKey(t)){Forget30(t);return;}
   if(!await Snap30(t)&&!t.Closed&&w.IsVisible)MessageBox.Show(w,"Не удалось снять видимую страницу. Дождитесь загрузки или уменьшите окно.","LUMAKI");
  });
  menu.Items.Add(item);item.Visibility=Visibility.Collapsed;
  menu.Opened+=delegate{
   bool has=thumbs30.ContainsKey(t);
   item.Visibility=has||CanSnap30(t)?Visibility.Visible:Visibility.Collapsed;
   item.Header=has?"Убрать миниатюру":"Снять миниатюру";
  };
 }
}
