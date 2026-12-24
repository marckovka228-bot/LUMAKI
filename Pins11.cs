// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
partial class Browser{
 List<Entry> dock11=new List<Entry>();Entry moving11;
 string DockPath11{get{return Path.Combine(folder,"sidebar11.txt");}}
 void LoadPins11(){
  if(!priv&&File.Exists(DockPath11))try{
   foreach(string line in File.ReadLines(DockPath11).Take(100)){
    var pair=line.Split('\t');if(pair.Length==2&&Web(pair[1]))dock11.Add(new Entry(pair[0],pair[1]));
   }
  }catch(IOException){}
  B("Plus11").Click+=delegate{TogglePanel(9);};DrawPins11();
 }
 void CommitPins11(){
  DrawPins11();if(priv)return;
  try{var f=DockPath11;File.WriteAllLines(f+".tmp",dock11.Select(q=>q.Name+"\t"+q.Url));
   if(File.Exists(f))File.Replace(f+".tmp",f,null);else File.Move(f+".tmp",f);
  }catch(Exception){MessageBox.Show(w,"Изменения доступны до закрытия окна.");}
 }
 void MovePin11(Entry entry,int n){
  if(n<0||n>=dock11.Count||!dock11.Remove(entry))return;
  dock11.Insert(n,entry);CommitPins11();((Button)Get<StackPanel>("Dock11").Children[n]).Focus();
 }
 void OpenPin11(Entry item){
  ShowPanel(-1);var found=tabs.FirstOrDefault(t=>t.Box==current.Box&&t.Url==item.Url);
  if(found!=null){found.Home=false;Select(found);return;}
  if(!current.Home||Web(current.Url)){if(New31(current.Box)==null)return;}Open(item.Url);
 }
 void DrawPins11(){
  var host=Get<StackPanel>("Dock11");host.Children.Clear();
  foreach(var pin in dock11){
   var item=pin;var b=ActionButton("",()=>OpenPin11(item));var uri=new Uri(item.Url);
   b.Content=uri.Host.Substring(0,1).ToUpperInvariant();b.Foreground=Ink("#83F8CB");b.Background=Ink("#302F43");b.Padding=new Thickness(1);b.Height=32;
   b.ToolTip=item.Name+"\n"+uri.Host+" · ПКМ / F2 — изменить · Alt + ↑ ↓";System.Windows.Automation.AutomationProperties.SetName(b,item.Name);
   Action edit=()=>{ShowPanel(9);PinPanel11(item);};
   b.PreviewMouseRightButtonUp+=(s,e)=>{e.Handled=true;edit();};
   b.PreviewKeyDown+=(s,e)=>{var k=e.Key==Key.System?e.SystemKey:e.Key;
    if(k==Key.F2){edit();e.Handled=true;}
    if(Keyboard.Modifiers==ModifierKeys.Alt&&(k==Key.Up||k==Key.Down)){e.Handled=true;MovePin11(item,dock11.IndexOf(item)+(k==Key.Up?-1:1));}
   };
   Point origin=new Point();b.PreviewMouseLeftButtonDown+=(s,e)=>origin=e.GetPosition(b);
   b.PreviewMouseMove+=(s,e)=>{if(e.LeftButton==MouseButtonState.Pressed&&b.IsMouseCaptured&&Math.Abs(e.GetPosition(b).Y-origin.Y)>6){
    b.ReleaseMouseCapture();moving11=item;try{DragDrop.DoDragDrop(b,new DataObject("LUMAKI11","pin"),DragDropEffects.Move);}finally{moving11=null;}
   }};
   b.AllowDrop=true;b.DragOver+=(s,e)=>{e.Effects=moving11!=null?DragDropEffects.Move:DragDropEffects.None;e.Handled=true;};
   b.Drop+=(s,e)=>{if(moving11!=null)MovePin11(moving11,dock11.IndexOf(item));e.Handled=true;};host.Children.Add(b);
  }
 }
 void PinPanel11(Entry pin){
  Items.Children.Clear();Get<TextBlock>("PanelTitle").Text=pin==null?"Закрепить сайт":"Изменить сайт";
  Note(priv?"Только до закрытия окна InPrivate":"Закреплённые сайты загружаются по нажатию.");
  Note("Адрес HTTP или HTTPS");var url=Field09("Адрес",pin!=null?pin.Url:current!=null&&!current.Home&&Web(current.Url)?current.Url:"");
  Note("Название");var name=Field09("Название",pin==null?"":pin.Name);name.MaxLength=48;
  var warning=Note("");
  Row(pin==null?"＋ Закрепить":"Сохранить",()=>{
   if(!Web(url.Text.Trim())){warning.Text="Укажите полный адрес с https:// или http://";return;}
   string address=new Uri(url.Text.Trim()).AbsoluteUri;
   if(dock11.Any(x=>x!=pin&&x.Url==address)){warning.Text="Уже закреплено";return;}
   if(pin==null&&dock11.Count>=100){warning.Text="До 100 сайтов";return;}
   var entry=new Entry(String.IsNullOrWhiteSpace(name.Text)?new Uri(address).Host:name.Text.Trim(),address);
   if(pin!=null)dock11[dock11.IndexOf(pin)]=entry;else dock11.Add(entry);CommitPins11();ShowPanel(-1);
  });
  if(pin!=null){
   Row("↑ Выше",()=>MovePin11(pin,dock11.IndexOf(pin)-1));Row("↓ Ниже",()=>MovePin11(pin,dock11.IndexOf(pin)+1));
   Row("Открепить",()=>{dock11.Remove(pin);CommitPins11();ShowPanel(-1);});
  }
  if(lists[1].Count>0){Note("Выбрать из закладок");foreach(var q in lists[1].Where(x=>Web(x.Url)).Take(100)){var a=q;Row(a.Name,()=>{name.Text=a.Name;url.Text=a.Url;url.Focus();});}}
 }
}
