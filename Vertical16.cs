// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Automation;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Threading.Tasks;
partial class Browser {

 bool vertical16,mini16,renderQueued16,assistant16=true;
 string desk16="";
 Border column16;TextBox search16;StackPanel rows16;
 string UiFile16{get{return Path.Combine(folder,"layout16");}}
 void Write16(string path,string value){
  string temp=path+"."+Guid.NewGuid().ToString("N");
  try{File.WriteAllText(temp,value,new UTF8Encoding(false,true));if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);}
  finally{if(File.Exists(temp))File.Delete(temp);}
 }
 void Persist16(){
  if(priv)return;
  try{Write16(UiFile16,(vertical16?"1":"0")+(mini16?"1":"0")+(assistant16?"1":"0"));}
  catch(Exception){MessageBox.Show(w,"Не удалось запомнить раскладку.");}
 }
 Button Tool16(string glyph,string help,Action action){
  var b=ActionButton("",action);b.Content=glyph;b.FontFamily=new FontFamily("Segoe MDL2 Assets");b.FontSize=14;b.Height=30;b.Width=31;b.Padding=new Thickness(0);b.Margin=new Thickness(1);b.Background=Brushes.Transparent;b.ToolTip=help;AutomationProperties.SetName(b,help);return b;
 }
 void Init16(){
  try{if(File.Exists(UiFile16)){var x=File.ReadAllText(UiFile16);if(x.Length==3){vertical16=x[0]=='1';mini16=x[1]=='1';assistant16=x[2]=='1';}}}catch(IOException){}
  column16=Get<Border>("Column16");rows16=Get<StackPanel>("Rows16");search16=Get<TextBox>("Search16");Placeholder15(search16,"Поиск по вкладкам");
  search16.TextChanged+=delegate{Get<ScrollViewer>("Scroll29").ScrollToTop();VerticalRows16();};
  search16.PreviewKeyDown+=(s,e)=>{if(e.Key==Key.Escape&&search16.Text!=""){search16.Clear();e.Handled=true;}else if(e.Key==Key.Enter||e.Key==Key.Down){
   var first=rows16.Children.OfType<DockPanel>().FirstOrDefault();if(first==null)return;
   var b=first.Children.OfType<Button>().Last();if(e.Key==Key.Enter)b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));else b.Focus();e.Handled=true;
  }};
  B("Layout16").Click+=delegate{if(quiet17)Quiet17(false);Layout16(!vertical16);};
  B("Shrink16").Click+=delegate{mini16=!mini16;Persist16();Adjust16();};
  B("New16").Click+=delegate{NewTab();};
  B("Spaces16").Click+=delegate{TogglePanel(13);};
  B("HideAlarm16").Click+=delegate{Get<Border>("Alert16").Visibility=Visibility.Collapsed;};
  B("Buddy16").Click+=delegate{TogglePanel(14);};
  B("OpenTabs12").ContextMenu=Menu293();
  B("OpenTabs12").ContextMenu.Items.Add(Choice("Сменить расположение вкладок",()=>Layout16(!vertical16)));
  w.SizeChanged+=delegate{Adjust16();};
  w.Activated+=delegate{if(current!=null&&current.Home&&!closing12)Animate();};
  w.Deactivated+=delegate{if(current!=null&&current.Home&&!closing12)Animate();};
  w.Closed+=delegate{StopBuddy16();};
  Adjust16();
 }
 void Layout16(bool value){
  visible16=null;point29=value;vertical16=value;if(!value){rows16.Children.Clear();if(tabs.Count>24)Window29(true,true);}Persist16();Adjust16();if(prefs)DrawPreferences();
 }
 void Adjust16(){
  if(column16==null)return;if(bar32!=null&&bar32.two!=Two32){Rows32();Arrange15();}
  bool narrow=w.ActualWidth<1010&&(panel>=0||Showing10||prefs);
  bool tiny=mini16||narrow;
  Get<ScrollViewer>("TabScroll").Visibility=vertical16||quiet17?Visibility.Collapsed:Visibility.Visible;
  column16.Visibility=vertical16&&!full&&!quiet17?Visibility.Visible:Visibility.Collapsed;
  column16.Width=tiny?54:229;
  B("Layout16").Foreground=Ink(vertical16?"#67F5A4":"#C6BCCA");
  B("Layout16").ToolTip=vertical16?"Горизонтальные вкладки":"Вертикальные вкладки";
  B("Buddy16").Visibility=assistant16?Visibility.Visible:Visibility.Collapsed;
  B("Spaces16").Visibility=priv||tiny?Visibility.Collapsed:Visibility.Visible;
  B("Spaces16").Content=desk16==""?"Пространства":desk16.Length>14?desk16.Substring(0,13)+"…":desk16;
  B("Spaces16").ToolTip=desk16==""?"Рабочие пространства":desk16;
  B("Shrink16").Content=tiny?"\uE76C":"\uE76B";B("Shrink16").IsEnabled=!narrow;B("Shrink16").ToolTip=narrow?"Закройте соседнюю панель для расширения":tiny?"Развернуть":"Свернуть";
  Get<Border>("SearchWrap16").Visibility=tiny?Visibility.Collapsed:Visibility.Visible;
  if(tiny)search16.Clear();
  B("New16").Content=tiny?"＋":"＋   Новая вкладка";
  Queue16();
 }
 void Queue16(){
  if(dragged!=null||!vertical16||column16==null||full||renderQueued16||closing12)return;
  renderQueued16=true;w.Dispatcher.BeginInvoke(DispatcherPriority.Background,new Action(()=>{renderQueued16=false;if(!closing12&&vertical16&&!full&&dragged==null)VerticalRows16();}));
 }
 void VerticalRows16(){VerticalRange29(true);}
 void VerticalRange29(bool force){
  bool large=tabs.Count>24;
  if(!large){vfirst29=vlast29=-1;}
  int first=0,last=int.MaxValue,pos=0,total=0;
  if(large){
   var view=Get<ScrollViewer>("Scroll29");double offset=view.VerticalOffset;double height=view.ViewportHeight>0?view.ViewportHeight:Math.Max(120,w.ActualHeight-220);
   if(search16.Text.Trim().Length==0){
    total=strip29.Count;
    if(point29){
     int at=strip29.IndexOf(current);if(at<0&&current!=null)at=strip29.IndexOf(current.Group);
     if(at>=0){if(at*step29<offset)offset=at*step29;else if((at+1)*step29>offset+height)offset=Math.Max(0,(at+1)*step29-height);view.ScrollToVerticalOffset(offset);}
    }
   }else{
    string q=search16.Text.Trim();
    total=tabs.Count(tab=>(tab.Caption29+" "+tab.Group+" "+tab.Url).IndexOf(q,StringComparison.OrdinalIgnoreCase)>=0);
    if(force)offset=0;
   }
   point29=false;offset=Math.Max(0,Math.Min(offset,total*step29-height));
   first=Math.Max(0,(int)(offset/step29)-3);last=Math.Min(total,(int)Math.Ceiling((offset+height)/step29)+3);
   if(!force&&first==vfirst29&&last==vlast29)return;
   vfirst29=first;vlast29=last;
  }
  rows16.Children.Clear();if(first>0)rows16.Children.Add(new Border{Height=first*step29});bool small=column16.Width<100;
  var seen=new HashSet<string>();var term=search16.Text.Trim();
  foreach(var t in tabs.ToArray()){
   string name=t.Caption29;if(t.Deferred&&name.StartsWith("○  "))name=name.Substring(3);if(String.IsNullOrWhiteSpace(name))name="Новая вкладка";
   if((name+" "+t.Group+" "+t.Url).IndexOf(term,StringComparison.OrdinalIgnoreCase)<0)continue;
   var g=t.Group;
   if(g!=""&&term==""){
    if(seen.Add(g)&&pos++>=first&&pos<=last){
     var header=ActionButton((folded.Contains(g)?"›":"⌄")+(small?"":"   "+g),()=>Fold(g));
     header.ToolTip=g;header.Background=Ink("#213B35");header.Foreground=Ink("#80EDB5");header.FontSize=13;header.Padding=new Thickness(3,5,3,5);
     header.ContextMenu=Menu293();header.ContextMenu.Items.Add(Choice("Переименовать…",()=>RenameGroup(g,AskName(w,"Имя группы",g))));
     if(!priv)header.ContextMenu.Items.Add(Choice("Сохранить группу…",()=>CollectionEditor15(g)));
     header.ContextMenu.Items.Add(Choice("Разгруппировать",()=>RenameGroup(g,"")));MakeTarget(header,()=>g,null);if(large){header.Height=step29;header.Margin=new Thickness(0);}rows16.Children.Add(header);
    }
    if(folded.Contains(g))continue;
   }
   if(pos++<first)continue;if(pos>last)break;
   var row=new DockPanel{Margin=new Thickness(0,1,0,1)};if(large)row.Height=step29-2;
   if(!small){
    var x=Tool16("\uE711","Закрыть  ·  "+name,()=>Close(t));x.FontSize=10;x.Width=22;x.Foreground=Ink("#C7BDCF");DockPanel.SetDock(x,Dock.Right);row.Children.Add(x);
   }
   var btn=ActionButton("",()=>{if(search16.Text!="")search16.Clear();Select(t);});btn.Tag=t;btn.ToolTip=name+(Web(t.Url)?"\n"+t.Url:"");AutomationProperties.SetName(btn,name);
   btn.Padding=new Thickness(3,8,3,8);btn.Margin=new Thickness(0,1,0,1);btn.Background=Ink(t==current?"#59374F":"#22222F");if(t.Box!=0){btn.BorderBrush=Ink(accents31[t.Box]);btn.BorderThickness=new Thickness(3,0,0,0);}
   var line=new DockPanel{Width=small?19:151};
   FrameworkElement icon;
   if(t.Icon!=null&&!t.Home)icon=new Image{Source=t.Icon,Width=16,Height=16};
   else{var symbol=Symbol(t.Pinned?"\uE718":t.Deferred?"\uE823":t.Home?"\uE80F":"\uE774");symbol.Width=18;symbol.FontSize=14;symbol.Foreground=Ink(t==current?"#FFA7D1":"#91EDBC");icon=symbol;}
   line.Children.Add(icon);
   if(!small){var label=Text(name,13);label.TextWrapping=TextWrapping.NoWrap;label.TextTrimming=TextTrimming.CharacterEllipsis;label.Margin=new Thickness(8,0,0,0);line.Children.Add(label);}
   btn.Content=line;SideActions15(btn,t);
   ContextVert16(btn,t);
   row.Children.Add(btn);rows16.Children.Add(row);
  }
  if(total>last)rows16.Children.Add(new Border{Height=(total-last)*step29});
  if(rows16.Children.Count==0)rows16.Children.Add(Text("Нет совпадений",13,"#C5BDD1"));
 }
 void FeatureSettings16(){
  Setting(0,"Расположение вкладок","Нажмите правой кнопкой на свободной полосе справа от «+». В узком окне список сжимается до значков.",vertical16?"Вертикально":"Горизонтально",()=>Layout16(!vertical16));
  if(!priv){
   Setting(0,"Рабочие пространства","Наборы страниц этого профиля. Закладки, история и авторизация остаются общими.","Управление",()=>ShowPanel(13));
   Setting(5,"Резервная копия LUMAKI","Перенос выбранных данных без паролей, истории и расширений.","Перенос",()=>ShowPanel(15));
  }
  Setting(0,"Помощник Люмо","Локальные команды, таймер и задачи. Без подключения к чат-ботам.",On(assistant16),ToggleBuddy16);
 }
 void Desks16(){
  Get<TextBlock>("PanelTitle").Text="Пространства";if(priv)return;
  Note("Снимки вкладок одного профиля. Закладки и входы на сайты общие. Обновляйте снимок перед сменой задач.");
  var title=Field09("Название пространства",desk16);Placeholder15(title,"Игры, работа, личное…");title.MaxLength=46;
  var status=Note("");status.Margin=new Thickness(2);status.Foreground=Ink("#FFA9CE");
  Action save=()=>{
   try{
    var name=Clean(SingleLine12(title.Text,46));if(name==""){status.Text="Введите название.";return;}
    bool exists=ReadSets15().Any(s=>s.Name==name);
    if(exists&&MessageBox.Show(w,"Обновить «"+name+"» текущими страницами?","Рабочее пространство",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
    Collect15(name,tabs.Where(ValidTab15).ToList(),false,exists);desk16=name;Adjust16();ShowPanel(13);
   }catch(InvalidOperationException ex){status.Text=ex.Message;}catch{status.Text="Не удалось сохранить набор.";}
  };
  Row("Сохранить текущие сайты",save);title.KeyDown+=(s,e)=>{if(e.Key==Key.Enter){e.Handled=true;save();}};
  Row("Управление подборками",()=>ShowPanel(30));
  Note("Подборки  ·  переключение заменит вкладки окна. Пустые вкладки и содержимое форм в снимок не входят.");
  List<Set15> sets;try{sets=ReadSets15();}catch{Note("Не удалось прочитать подборки.");return;}
  foreach(var set in sets){
   var row=new DockPanel();
   var remove=Tool16("\uE74D","Удалить набор",()=>{
    if(MessageBox.Show(w,"Удалить «"+set.Name+"»? Страницы, история и закладки останутся.","Подборки",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
    try{StoreSet15(set,true);if(desk16==set.Name)desk16="";Adjust16();ShowPanel(13);}catch{status.Text="Не удалось удалить.";}
   });DockPanel.SetDock(remove,Dock.Right);row.Children.Add(remove);
   var open=ActionButton(set.Name+"   ·   "+set.Pages.Count,()=>{
    ConfirmDesk16(set);
   });
   open.Foreground=Ink(set.Name==desk16?"#80F5B6":"#FAE6F0");open.ToolTip=set.Name+"\n"+String.Join("\n",set.Pages.Take(5).Select(e=>new Uri(e.Url).IdnHost));
   ((TextBlock)open.Content).MaxWidth=185;row.Children.Add(open);Items.Children.Add(row);
  }
 }
 bool Swap16(Set15 set){
  if(priv||set.Pages.Count==0||set.Pages.Any(p=>!Web(p.Url)||p.Url.Contains("\\"))||jobs.Any(Active))return false;
  var old=tabs.ToArray();
  try{if(old.Any(t=>t.Starting14||t.Busy||Core(t)!=null&&Core(t).IsDocumentPlayingAudio))return false;}catch{return false;}
  ShowPanel(-1);NewTab();var blank=current;
  foreach(var t in old)Close(t);
  folded.Clear();Reopen15(set);Close(blank);desk16=set.Name;Adjust16();return true;
 }
}