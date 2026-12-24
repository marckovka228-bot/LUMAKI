// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Collections.Generic;
partial class Browser {
 class Entry {
  public string Name,Url,Group="",Flags="";
  public Entry(string name,string url){Name=name.Replace('\t',' ').Replace('\r',' ').Replace('\n',' ');Url=url;}
  public override string ToString(){return (Group==""?"":"["+Group+"]  ")+Name+"   ·   "+Url;}
 }
 string[] names={"Мои ссылки","Закладки","История","Прошлые вкладки"};
 string[] files={"links","bookmarks","history","session"};
 List<Entry>[] lists={new List<Entry>(),new List<Entry>(),new List<Entry>(),new List<Entry>()};
 string FileName(int i){return Path.Combine(folder,files[i]+".tsv");}
 void Save(int i){
  if(i==1||i==2){index15=null;if(i==1&&folderPopup15!=null)folderPopup15.IsOpen=false;}if(i==1)Bar();
  if(priv)return;
  foreach(var q in windows.Where(q=>q!=this&&!q.priv&&q.folder==folder)){q.lists[i]=lists[i];if(i==1||i==2)q.index15=null;if(i==1){q.Bar();q.RefreshStar();}if(i==0)q.Pins();if(q.panel==i)q.ShowPanel(i);}
  try{
   var path=FileName(i);
   using(Lock22()){
    if(i==1||i==3)Persist22(path+".groups",Join16(lists[i].Select(a=>a.Url+"\t"+Clean(a.Group)+"\t"+Clean(a.Flags))));
    Persist22(path,Join16(lists[i].Select(a=>a.Name+"\t"+a.Url)));
   }
  }catch{Warn22(FileName(i));}
 }
 void ReadList22(int i){
  if(!priv&&File.Exists(FileName(i))){
   var rows33=Load22(FileName(i));foreach(var line in rows33){
    var pair=line.Split('\t');
    if(pair.Length>=2&&Web(pair[1]))lists[i].Add(new Entry(pair[0],pair[1]){Group=pair.Length>2?Clean(pair[2]):"",Flags=pair.Length>3?Clean(pair[3]):""});
   }
   string meta=FileName(i)+".groups";
   if((i==1||i==3)&&File.Exists(meta)){
    var entries=Load22(meta);
    for(int k=0;k<Math.Min(entries.Length,lists[i].Count);k++){
     var pair=entries[k].Split('\t');var entry=lists[i][k];
     if((i!=1||rows33[k].Split('\t').Length<4)&&pair.Length==3&&pair[0]==entry.Url){entry.Group=Clean(pair[1]);entry.Flags=Clean(pair[2]);}
    }
   }
  }
 }
 void InitHub(){

  Get<UIElement>("Glow").OpacityMask=new ImageBrush(Get<Image>("Art").Source){Stretch=Stretch.Uniform};
  for(int i=0;i<4;i++)ReadList22(i);
  if(!priv&&File.Exists(Archive15))Load22(Archive15);
  if(!priv&&!test)w.ContentRendered+=delegate{if(trouble22.Count>0&&panel<0)ShowPanel(27);};
  if(!priv&&!File.Exists(FileName(0))){
   lists[0].Add(new Entry("WikiFur","https://ru.wikifur.com/"));
   lists[0].Add(new Entry("Арт · DeviantArt","https://www.deviantart.com/"));
   lists[0].Add(new Entry("Видео · YouTube","https://www.youtube.com/"));
  }
  Pins();
  B("Star").Click+=delegate{ToggleStar();};
  B("Edit").Click+=delegate{ListWindow(0);};
  w.Closing+=(sender25,event25)=>{if(event25.Cancel||another26)return;
   Remember17();if(hold22.Contains(FileName(3))||hold22.Contains(FileName(3)+".groups")||verify||priv||restorePending13||windows.Any(q=>q!=this&&!q.priv&&q.folder==folder))return;
   lists[3]=tabs.Where(t=>t.Box==0&&!t.SkipSave12&&Web(t.Url)).Select(t=>new Entry(new Uri(t.Url).Host,t.Url){Group=t.Group,Flags=(t.Pinned?"p":"")+(folded.Contains(t.Group)?"c":"")+(current==t?"a":"")}).ToList();Save(3);
  };
 }
 Button ActionButton(string label,Action action){
  var b=new Button{Content=new TextBlock{Text=label,TextTrimming=TextTrimming.CharacterEllipsis,MaxWidth=129},Style=(Style)w.FindResource(typeof(Button))};
  if(!String.IsNullOrWhiteSpace(label))System.Windows.Automation.AutomationProperties.SetName(b,label);b.Click+=delegate{action();};return b;
 }
 void Pins(){
  var host=Get<WrapPanel>("Pins");host.Children.Clear();
  foreach(var item in lists[0]){
   var b=ActionButton(item.Name,()=>Open(item.Url));b.ToolTip=item.Url;
   b.Width=98;b.Height=102;b.Margin=new Thickness(5);b.Padding=new Thickness(4,9,4,5);b.Background=Ink("#99252332");TileActions09(b,item);
   var stack=new StackPanel();var label=(TextBlock)b.Content;b.Content=stack;
   if(item.Name=="Арт · DeviantArt")label.Text="DeviantArt";if(item.Name=="Видео · YouTube")label.Text="YouTube";
   label.MaxWidth=88;label.FontSize=14;label.FontWeight=FontWeights.SemiBold;label.HorizontalAlignment=HorizontalAlignment.Center;
   var mark=new TextBlock{Text=System.Globalization.StringInfo.GetNextTextElement(new Uri(item.Url).IdnHost.Replace("www.","").Replace("ru.wikifur.com","wikifur.com")).ToUpperInvariant(),FontSize=26,FontWeight=FontWeights.SemiBold,Foreground=Ink(host.Children.Count%2==0?"#67F5A4":"#FF94C9"),HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
   stack.Children.Add(new Border{Child=Tile08(item.Url,mark),Width=56,Height=56,CornerRadius=new CornerRadius(16),Background=Ink("#383345"),Margin=new Thickness(0,0,0,7),HorizontalAlignment=HorizontalAlignment.Center});
   stack.Children.Add(label);System.Windows.Automation.AutomationProperties.SetName(b,item.Name);host.Children.Add(b);
  }
  if(lists[0].Count<8&&!priv){var add=ActionButton("＋",()=>Editor09(null));add.FontSize=27;add.Width=98;add.Height=102;add.Margin=new Thickness(5);add.Foreground=Ink("#67F5A4");add.Background=Ink("#762B2837");add.ToolTip="Добавить ссылку";System.Windows.Automation.AutomationProperties.SetName(add,"Добавить ссылку");host.Children.Add(add);}if(lookReady10){Tiles10();Layout14(Get<Viewbox>("Body11"));}
 }
 void SavePin(int index,string name,string url){
  var pin=new Entry(name,url);
  if(index<0)lists[0].Add(pin);else lists[0][index]=pin;
  Save(0);Pins();if(panel==0)ShowPanel(0);
 }
 void RefreshStar(){
  B("Star").IsEnabled=!current.Home&&Web(current.Url);
  B("Star").ToolTip=priv?"Закладка до закрытия приватного окна · Ctrl+D":lists[1].Any(a=>a.Url==current.Url)&&!current.Home?"Изменить закладку · Ctrl+D":"В закладки · Ctrl+D";
  B("Star").Content=lists[1].Any(a=>a.Url==current.Url)&&!current.Home?"\uE735":"\uE734";
 }
 void ToggleStar(){
  if(!B("Star").IsEnabled)return;
  var url=current.Url;
  var previous=lists[1].FirstOrDefault(a=>a.Url==url);
  if(previous!=null){if(!priv){EditMark15(previous);return;}lists[1].Remove(previous);}else lists[1].Insert(0,new Entry(current.Caption29,url));
  Save(1);Bar();RefreshStar();if(panel==1)ShowPanel(1);
 }
 void Remember(string url,string title){
  AddHistory26(new Entry(DateTime.Now.ToString("yyyy-MM-dd HH:mm",System.Globalization.CultureInfo.InvariantCulture)+"   "+title,url));
 }
 void ListWindow(int i){ShowPanel(i);}
 void Snapshot(string file="LUMAKI-Home.png"){
  var root=(FrameworkElement)w.Content;
  root.UpdateLayout();
  var bmp=new RenderTargetBitmap((int)root.ActualWidth,(int)root.ActualHeight,96,96,PixelFormats.Pbgra32);
  bmp.Render(root);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bmp));
  using(var stream=File.Create(file))png.Save(stream);
 }
 void Verify(){
  bool ok=lists[0].Any(a=>a.Name==Keyword14)&&lists[1].Any(a=>a.Url==First14)&&lists[2].Count>=5&&lists[3].Count==1;
  for(int i=0;i<4;i++){lists[i].Clear();Save(i);ok=ok&&File.ReadAllLines(FileName(i)).Length==0;}
  Finish(ok?"PERSISTENCE + DELETE PASS":"FAIL");
 }
}