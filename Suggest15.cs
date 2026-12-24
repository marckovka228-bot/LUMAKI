// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Automation;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Threading.Tasks;
partial class Browser {

 class Hit15 {
  public string Name,Url,Host,Key; public int Kind,Rank; public Tab Live;
 }
 List<Hit15> found15=new List<Hit15>(),index15;
 bool tabs15=true,marks15=true,past15=true,homeBar15;
 int picked15=-1;
 Popup hints15=new Popup();
 StackPanel rows15=new StackPanel();
 DispatcherTimer debounce15=new DispatcherTimer();
 Border sheet15;
 void Init15(){
  var anchor=Get<Border>("AddressBox10");
  sheet15=new Border{Child=rows15,Background=Ink("#1B1A26"),BorderBrush=Ink("#534052"),BorderThickness=new Thickness(1),Padding=new Thickness(6),CornerRadius=new CornerRadius(8)};
  hints15.Child=sheet15;hints15.PlacementTarget=anchor;hints15.Placement=PlacementMode.Bottom;hints15.VerticalOffset=5;hints15.AllowsTransparency=true;
  debounce15.Interval=TimeSpan.FromMilliseconds(95);
  debounce15.Tick+=delegate{debounce15.Stop();if(address.IsKeyboardFocused&&w.IsActive)Show15();};
  address.TextChanged+=delegate{
   Hide15();
   if(address.IsKeyboardFocused&&current!=null&&address.Text!=current.Url&&address.Text.Trim()!=""&&address.Text.Length<=256)debounce15.Start();
  };
  address.LostKeyboardFocus+=delegate{Hide15();};
  w.Deactivated+=delegate{Hide15();};w.Closed+=delegate{Hide15();if(folderPopup15!=null)folderPopup15.IsOpen=false;};
  w.LocationChanged+=delegate{Hide15();};w.SizeChanged+=delegate{Hide15();};
  w.PreviewMouseDown+=delegate{if(!anchor.IsMouseOver)Hide15();};
  Get<StackPanel>("BookmarksBar").SizeChanged+=(s,e)=>{if(e.WidthChanged)Bar();};
  AutomationProperties.SetName(address,"Адрес или поиск. Стрелка вниз открывает местные подсказки");
 }
 void Hide15(){
  debounce15.Stop();hints15.IsOpen=false;picked15=-1;found15.Clear();rows15.Children.Clear();
 }
 static Hit15 Candidate15(string title,string url,int kind,Tab live=null){
  if(url==null||url.Length>4096||url.Contains("\\")||!Web(url))return null;
  try{
   var uri=new Uri(url);
   string host=uri.IdnHost;
   if(host=="")return null;
   return new Hit15{Name=SingleLine12(String.IsNullOrWhiteSpace(title)?host:title,120),Url=url,Host=host,Key=uri.AbsoluteUri,Kind=kind,Live=live};
  }catch(ArgumentException){return null;}catch(UriFormatException){return null;}
 }
 static int Score15(Hit15 h,string text){
  if(text=="")return 1;
  var cmp=StringComparison.OrdinalIgnoreCase;
  var host=h.Host.StartsWith("www.",cmp)?h.Host.Substring(4):h.Host;
  if(host.Equals(text,cmp)||h.Name.Equals(text,cmp)||h.Url.Equals(text,cmp))return 100;
  if(host.StartsWith(text,cmp)||h.Name.StartsWith(text,cmp))return 70;
  if(h.Url.StartsWith(text,cmp))return 55;
  if(h.Host.IndexOf(text,cmp)>=0||h.Name.IndexOf(text,cmp)>=0)return 40;
  return h.Url.IndexOf(text,cmp)>=0?20:0;
 }
 List<Hit15> Search15(string text){
  var src=new List<Hit15>();
  if(tabs15)foreach(var t in tabs.Where(t=>t.Box==current.Box&&t!=current&&!t.Closed&&(!t.Home||t.Deferred))){
   var h=Candidate15(t.Deferred&&t.SavedTitle15!=""?t.SavedTitle15:t.Caption29,t.Url,0,t);if(h!=null)src.Add(h);
  }
  if(!priv&&current.Box==0){
   if(index15==null){
    index15=new List<Hit15>();
    foreach(int i in new[]{1,2})if(i==1?marks15:past15)foreach(var a in lists[i].Take(i==1?3000:600)){
     var h=Candidate15(i==2&&a.Name.Length>19&&a.Name[4]=='-'&&a.Name.Substring(16,3)=="   "?a.Name.Substring(19):a.Name,a.Url,i);if(h!=null)index15.Add(h);
    }
   }
   src.AddRange(index15);
  }
  var byKey=new Dictionary<string,Hit15>(StringComparer.Ordinal);
  var ordered=new List<Hit15>();
  foreach(var h in src){
   h.Rank=Score15(h,text);
   Hit15 prior;
   if(byKey.TryGetValue(h.Key,out prior)){prior.Rank=Math.Max(h.Rank,prior.Rank);continue;}
   byKey.Add(h.Key,h);ordered.Add(h);
  }
  return ordered.Where(h=>h.Rank>0).OrderByDescending(h=>h.Rank).ThenBy(h=>h.Kind).Take(w.ActualHeight<540?4:7).ToList();
 }
 void Show15(){
  Hide15();if(full||!address.IsVisible||address.Text.Length>256)return;
  string term=address.SelectionLength==address.Text.Length&&current!=null&&address.Text==current.Url?"":address.Text.Trim();
  found15=Search15(term);if(found15.Count==0)return;
  sheet15.Width=Math.Max(315,Get<Border>("AddressBox10").ActualWidth);
  bool small=sheet15.Width<440;
  var header=new DockPanel{Margin=new Thickness(10,4,10,5)};
  var help=Text("↑ ↓   Enter   Esc",11,"#BBB5C9");DockPanel.SetDock(help,Dock.Right);header.Children.Add(help);
  header.Children.Add(Text(priv?"Приватные вкладки":"На этом устройстве",12,"#9AF1BE"));rows15.Children.Add(header);
  for(int i=0;i<found15.Count;i++){
   int pos=i;var h=found15[i];
   string kind=new[]{"Вкладка","Закладка","История"}[h.Kind];
   var b=ActionButton("",()=>Accept15(pos));
   b.Focusable=false;b.Background=Brushes.Transparent;b.Padding=new Thickness(9,5,9,5);b.Margin=new Thickness(0,1,0,1);
   var line=new DockPanel{Width=sheet15.Width-36};
   var icon=Symbol(new[]{"\uE8A5","\uE735","\uE81C"}[h.Kind]);icon.Width=28;icon.Foreground=Ink(h.Kind==0?"#67F5A4":h.Kind==1?"#FF94C9":"#BEB9D2");line.Children.Add(icon);
   if(h.Live!=null)kind+=" "+(tabs.IndexOf(h.Live)+1);
   var badge=Text(kind,11,h.Kind==0?"#67F5A4":"#D4C7DA");badge.VerticalAlignment=VerticalAlignment.Center;badge.Margin=new Thickness(7,0,0,0);DockPanel.SetDock(badge,Dock.Right);line.Children.Add(badge);
   var column=new StackPanel();
   var name=Text(h.Name,13);var detail=Text(h.Host+(small?"":"   "+new Uri(h.Url).AbsolutePath),11,"#B6B1C7");
   foreach(var txt in new[]{name,detail}){txt.TextWrapping=TextWrapping.NoWrap;txt.TextTrimming=TextTrimming.CharacterEllipsis;column.Children.Add(txt);}
   line.Children.Add(column);b.Content=line;b.ToolTip=h.Url;AutomationProperties.SetName(b,kind+" "+h.Name+" "+h.Host);
   rows15.Children.Add(b);
  }
  hints15.IsOpen=true;
 }
 void Accept15(int index){
  if(index<0||index>=found15.Count)return;
  var h=found15[index];Hide15();
  if(h.Live!=null){if(!h.Live.Closed&&tabs.Contains(h.Live)&&h.Url==h.Live.Url)Select(h.Live);return;}
  if(!priv&&Web(h.Url)&&lists[h.Kind].Any(a=>a.Url==h.Url))Open(h.Url);
 }
 bool Keys15(Key k,ModifierKeys m){
  if(k==Key.L&&m==ModifierKeys.Control&&prefs)HidePrefs();
  if(k==Key.F11)Hide15();
  if(k==Key.B&&m==(ModifierKeys.Shift|ModifierKeys.Control)){Change(()=>ModeBar15(book?2:0));return true;}
  if(k==Key.L&&m==ModifierKeys.Control&&prefs)HidePrefs();
  if(k==Key.F11)Hide15();
  if(k==Key.B&&m==ModifierKeys.Control){TogglePanel(1);return true;}
  if(!address.IsKeyboardFocused||m!=0)return false;
  if(k==Key.Down||k==Key.Up){
   if(!hints15.IsOpen)Show15();
   if(found15.Count==0)return false;
   picked15=picked15<0?(k==Key.Up?found15.Count-1:0):(picked15+(k==Key.Up?-1:1)+found15.Count)%found15.Count;
   for(int i=0;i<found15.Count;i++)((Button)rows15.Children[i+1]).Background=i==picked15?Ink("#503450"):Brushes.Transparent;
   return true;
  }
  if(k==Key.Escape&&(hints15.IsOpen||debounce15.IsEnabled)){Hide15();return true;}
  if(k==Key.Enter&&picked15>=0){Accept15(picked15);return true;}
  if(k==Key.Enter||k==Key.Tab)Hide15();
  return false;
 }
 void Sources15(){
  Setting(1,"Подсказки из вкладок",priv?"Только открытые вкладки этого приватного окна.":"Стрелки ↑ ↓ и Enter переключают вкладку. Ввод остаётся на устройстве.",On(tabs15),()=>Source15(0));
  if(priv)return;
  Setting(1,"Подсказки из закладок","Локальный поиск по названиям и адресам в этом пространстве.",On(marks15),()=>Source15(1));
  Setting(1,"Подсказки из истории","Недавние страницы. Подсказки не отправляются поисковику.",On(past15),()=>Source15(2));
 }
}
