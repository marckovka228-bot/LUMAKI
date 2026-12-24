// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;
using System.Windows.Media;
using Microsoft.Web.WebView2.Core;
partial class Browser{
 class Transfer12 {
  public TextBlock status;
  public Border bar;
  public DateTime updated;
 }
 Dictionary<CoreWebView2DownloadOperation,Transfer12> cards12=new Dictionary<CoreWebView2DownloadOperation,Transfer12>();
 static bool SafeTarget12(string path){
  if(String.IsNullOrWhiteSpace(path)||path.Length<4||path[1]!=':'||!Char.IsLetter(path[0])||path[2]!='\\'||path.IndexOf(':',2)>=0)return false;
  try{
   string name=Path.GetFileName(path);
   return name.Length>0&&name==SingleLine12(name,255)&&name.TrimEnd(' ','.')==name&&name.IndexOfAny(Path.GetInvalidFileNameChars())<0;
  }catch(Exception){return false;}
 }
 static string Unit12(long bytes){
  if(bytes>=1048576)return (bytes/1048576.0).ToString("0.0")+" МБ";
  if(bytes>=1024)return (bytes/1024.0).ToString("0.0")+" КБ";
  return bytes+" Б";
 }
 void Progress(CoreWebView2DownloadOperation j){
  Transfer12 card;if(!cards12.TryGetValue(j,out card))return;
  if((DateTime.UtcNow-card.updated).TotalMilliseconds<140)return;
  card.updated=DateTime.UtcNow;
  try{
   var total=j.TotalBytesToReceive;long got=j.BytesReceived;
   bool done=j.State==CoreWebView2DownloadState.Completed;
   double ratio=done?1:total>0?Math.Max(0,Math.Min(1,got/(double)total.Value)):0;
   card.status.Text=State14(j)+"   ·   "+Unit12(got)+(total>0&&!done?" / "+Unit12((long)total.Value):"");
   card.bar.Width=ratio*200;
   card.bar.Background=Ink(done?"#67F5A4":Active(j)?"#FF82C1":"#F8B473");
  }catch(Exception){card.status.Text="Сведения недоступны";}
 }
 void Transfers12(){
  if(Pending25()>0)Note("Незавершённых загрузок · "+Pending25()+". Оставьте окно открытым до завершения. После закрытия продолжение не гарантировано.");
  if(notice14!="")Note(notice14);
  if(jobs.Count==0){
   var empty=new StackPanel{Margin=new Thickness(10,30,10,0)};
   var glyph=Symbol("\uE896");glyph.FontSize=23;glyph.Width=26;glyph.TextAlignment=TextAlignment.Center;empty.Children.Add(new Border{Width=48,Height=48,CornerRadius=new CornerRadius(15),Background=Ink("#253C39"),Child=glyph,HorizontalAlignment=HorizontalAlignment.Center});
   var title=Text("Загрузок пока нет",16);title.FontWeight=FontWeights.SemiBold;title.HorizontalAlignment=HorizontalAlignment.Center;title.Margin=new Thickness(0,16,0,6);empty.Children.Add(title);
   var info=Text("После подтверждения здесь появятся файлы и ход загрузки.",13,"#B7B2C7");info.TextWrapping=TextWrapping.Wrap;info.TextAlignment=TextAlignment.Center;empty.Children.Add(info);Items.Children.Add(empty);return;
  }
  foreach(var job in jobs.Take(60)){
   var j=job;
   try{
    var path=j.ResultFilePath;var stack=new StackPanel();
    var header=new DockPanel();header.Children.Add(Symbol("\uE8A5"));
    var name=Text(SingleLine12(Path.GetFileName(path),220),14);name.FontWeight=FontWeights.SemiBold;name.TextWrapping=TextWrapping.NoWrap;name.TextTrimming=TextTrimming.CharacterEllipsis;name.ToolTip=path;header.Children.Add(name);stack.Children.Add(header);
    var card=new Transfer12{status=Text("",12,"#CBC9D9"),bar=new Border{HorizontalAlignment=HorizontalAlignment.Left,CornerRadius=new CornerRadius(3)}};
    card.status.Margin=new Thickness(0,9,0,5);stack.Children.Add(card.status);
    stack.Children.Add(new Border{Background=Ink("#494655"),CornerRadius=new CornerRadius(3),Child=card.bar,Height=4,Width=200,HorizontalAlignment=HorizontalAlignment.Left});
    var dir=Text(Path.GetDirectoryName(path),11,"#B6B2C6");dir.TextWrapping=TextWrapping.NoWrap;dir.TextTrimming=TextTrimming.CharacterEllipsis;dir.ToolTip=path;dir.Margin=new Thickness(0,6,0,9);stack.Children.Add(dir);
    var actions=new WrapPanel();
    string note14;if(labels14.TryGetValue(j,out note14))stack.Children.Add(Text(note14,12,"#F2D4AE"));
    if(Active(j)||CanContinue14(j)){
     bool resume=!Active(j);if(!PendingCheck14(j))actions.Children.Add(Pick10(resume?"  Продолжить  ":"  Пауза  ",true,()=>Job(j,resume?2:0)));
     actions.Children.Add(Pick10("  Отмена  ",false,()=>Job(j,1)));
    }else if(j.State==CoreWebView2DownloadState.Completed&&verifiedZone40.Contains(j)&&ZoneStill40(path)){
     actions.Children.Add(Pick10("  Показать в папке  ",false,()=>{
      try{if(verifiedZone40.Contains(j)&&ZoneStill40(path))System.Diagnostics.Process.Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"explorer.exe"),"/select,\""+path+"\"");}
      catch(Exception){card.status.Text="Не удалось открыть папку";}
     }));
    }
    stack.Children.Add(actions);
    Items.Children.Add(new Border{CornerRadius=new CornerRadius(13),Padding=new Thickness(13),Margin=new Thickness(0,3,0,6),Background=Ink("#272634"),Child=stack});
    cards12[j]=card;Progress(j);
   }catch(Exception){Note("Сведения о загрузке недоступны.");}
  }
  Row("Убрать завершённые из списка",()=>{jobs.RemoveAll(j=>{try{if(j.State!=CoreWebView2DownloadState.Completed)return false;}catch(Exception){}labels14.Remove(j);return true;});notice14="";ShowPanel(4);});
 }
}