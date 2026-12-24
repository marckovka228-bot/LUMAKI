// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Automation;
partial class Browser{
 Entry dragging09;
 TextBox Field09(string name,string value){
  var box=new TextBox{Text=value,Padding=new Thickness(9,8,9,8),FontSize=14,MaxLength=4096,HorizontalScrollBarVisibility=ScrollBarVisibility.Hidden};
  AutomationProperties.SetName(box,name);box.ToolTip=name;
  var shell=new Border{Background=Ink("#13131E"),CornerRadius=new CornerRadius(10),BorderThickness=new Thickness(1),BorderBrush=Ink("#434152"),Margin=new Thickness(2,4,2,10),Child=box};
  box.GotKeyboardFocus+=delegate{shell.BorderBrush=Ink("#FF70B8");};box.LostKeyboardFocus+=delegate{shell.BorderBrush=Ink("#434152");};
  Items.Children.Add(shell);return box;
 }
 void Move09(Entry item,int target){
  if(priv||!lists[0].Contains(item)||target<0||target>=lists[0].Count)return;
  lists[0].Remove(item);lists[0].Insert(target,item);Save(0);Pins();if(panel==0)ShowPanel(0);
 }
 bool TileKey13(Key key,ModifierKeys mods){
  if(priv||!(key==Key.F2&&mods==0||mods==ModifierKeys.Alt&&(key==Key.Left||key==Key.Right)))return false;
  var host=Get<WrapPanel>("Pins");if(!host.IsKeyboardFocusWithin)return false;
  int index=host.Children.IndexOf(Keyboard.FocusedElement as UIElement);
  if(index<0||index>=lists[0].Count)return false;
  var item=lists[0][index];
  if(key==Key.F2){Editor09(item);return true;}
  int target=index+(key==Key.Left?-1:1);
  if(target>=0&&target<lists[0].Count){
   Move09(item,target);host.UpdateLayout();((Button)host.Children[target]).Focus();
  }
  return true;
 }
 void TileActions09(Button b,Entry item){
  if(!priv){
   b.ToolTip=item.Url+"\nF2 · Изменить     Alt + ← / → · Переместить";
   System.Windows.Automation.AutomationProperties.SetHelpText(b,b.ToolTip.ToString());
  }
  if(priv)return;
  Point down=new Point();
  b.PreviewMouseRightButtonUp+=(s,e)=>{e.Handled=true;Editor09(item);};
  b.PreviewMouseLeftButtonDown+=(s,e)=>down=e.GetPosition(w);
  b.PreviewMouseMove+=(s,e)=>{
   if(e.LeftButton!=MouseButtonState.Pressed||!b.IsMouseCaptured||(e.GetPosition(w)-down).Length<8||dragging09!=null)return;
   dragging09=item;b.ReleaseMouseCapture();try{DragDrop.DoDragDrop(b,new DataObject("Lumaki.Pin","local"),DragDropEffects.Move);}finally{dragging09=null;}
  };
  b.AllowDrop=true;b.DragOver+=(s,e)=>{e.Effects=dragging09==null?DragDropEffects.None:DragDropEffects.Move;e.Handled=true;};
  b.Drop+=(s,e)=>{if(dragging09!=null)Move09(dragging09,lists[0].IndexOf(item));e.Handled=true;};
 }
 void Editor09(Entry entry){
  if(priv)return;
  ShowPanel(0);Items.Children.Clear();Get<TextBlock>("PanelTitle").Text=entry==null?"Добавить сайт":"Изменить ссылку";
  Note("Адрес сайта");var url=Field09("Адрес сайта",entry==null?"":entry.Url);
  Note("Название плитки");var title=Field09("Название плитки",entry==null?"":entry.Name);title.MaxLength=48;
  var status=Note("Например, example.org");status.Foreground=Ink("#ADA8BE");
  Action commit=()=>{
   string u=url.Text.Trim();if(!u.Contains("://"))u="https://"+u;
   if(!Web(u)||!String.IsNullOrEmpty(new Uri(u).UserInfo)||u.Any(char.IsControl)||!new Uri(u).Host.Contains(".")){status.Text="Проверьте адрес сайта HTTP или HTTPS.";return;}
   int index=lists[0].IndexOf(entry);if(index<0&&lists[0].Count>=8){status.Text="На старте помещается до 8 ссылок.";return;}
   SavePin(index,String.IsNullOrWhiteSpace(title.Text)?new Uri(u).Host:Clean(title.Text),new Uri(u).AbsoluteUri);ShowPanel(-1);
  };
  title.KeyDown+=(s,e)=>{if(e.Key==Key.Enter){e.Handled=true;commit();}};
  var save=ActionButton("Сохранить",commit);save.Foreground=Ink("#101015");save.Background=Ink("#67F5A4");Items.Children.Add(save);
  Row("Назад к ссылкам",()=>ShowPanel(0));
  if(entry!=null){
   var both=new WrapPanel();Items.Children.Add(both);
   foreach(int delta in new[]{-1,1}){var move=ActionButton(delta==-1?"←  Раньше":"Позже  →",()=>Move09(entry,lists[0].IndexOf(entry)+delta));int pos=lists[0].IndexOf(entry)+delta;move.IsEnabled=pos>=0&&pos<lists[0].Count;both.Children.Add(move);}
   Row("Удалить ссылку",()=>ConfirmEntry14(0,entry));
  }
  url.Focus();url.SelectAll();
 }
 void Delete09(int i,Entry item){
  if(priv)return;
  if(i==2){ClearJournal26(item);return;}lists[i].Remove(item);Save(i);if(i==0)Pins();if(i==1){Bar();RefreshStar();}ShowPanel(i);
 }
 string Date09(Entry item,out string name,out string time){
  name=item.Name;time="";DateTime d;
  if(name.Length>=19&&DateTime.TryParseExact(name.Substring(0,16),"yyyy-MM-dd HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out d))name=name.Substring(19);
  else if(name.Length>=14&&DateTime.TryParseExact(name.Substring(0,11),"dd.MM HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out d)){name=name.Substring(14);if(d.Date>DateTime.Today)d=d.AddYears(-1);}
  else return "Ранее";
  time=d.ToString("HH:mm");return d.Date==DateTime.Today?"Сегодня":d.Date==DateTime.Today.AddDays(-1)?"Вчера":d.ToString("d MMMM yyyy",CultureInfo.GetCultureInfo("ru-RU"));
 }
 void Library09(int i){
  if(i==0&&!priv){
   Ideas20();if(lists[0].Count<8)Row("＋  Добавить сайт",()=>Editor09(null));
   Note("Перетащите плитку для сортировки. Правая кнопка открывает редактор.");
  }
  if(i==3&&lists[3].Count>0)Row("Открыть все",Reopen);
  if(i!=0&&lists[i].Count==0){Empty15(i);return;}
  TextBox query09=null;
  if(i!=0){
   query09=Field09("Поиск по списку","");Placeholder15(query09,"Название или адрес");
  }
  var body=new StackPanel();Items.Children.Add(body);int limit=i==2?14:28;
  Action render=null;
  render=()=>{
   body.Children.Clear();string q=query09==null?"":query09.Text.Trim();
   var rows=lists[i].Where(x=>(x.Name+" "+x.Url+" "+x.Group).IndexOf(q,StringComparison.CurrentCultureIgnoreCase)>=0);
   if(i==1)rows=rows.OrderBy(x=>x.Group);
   string last=null;int count=0;
   foreach(var item in rows){
    var host=new Uri(item.Url).IdnHost;string title=item.Name,time="",heading=i==1?(item.Group==""?"Без папки":item.Group):"";
    if(i==2)heading=Date09(item,out title,out time);
    if(heading!=""&&heading!=last){
     last=heading;
     var header=ActionButton(heading,()=>{if(i==1){if(!closedFolders.Remove(heading))closedFolders.Add(heading);render();}});
     header.ToolTip=heading;header.FontSize=13;header.FontWeight=FontWeights.SemiBold;header.Padding=new Thickness(5,6,5,4);header.HorizontalContentAlignment=HorizontalAlignment.Left;header.Background=Brushes.Transparent;header.Foreground=Ink("#67F5A4");header.IsHitTestVisible=i==1;header.Focusable=i==1;
     ((TextBlock)header.Content).MaxWidth=236;((TextBlock)header.Content).Text=(i==1?(closedFolders.Contains(heading)?"›  ":"⌄  "):"")+heading;
     if(i==1&&q!="")header.IsEnabled=false;
     if(i==1&&!priv&&item.Group!=""){header.ContextMenu=Menu293();header.ContextMenu.Items.Add(Choice("Переименовать папку",()=>Folder09(item,true)));}
     body.Children.Add(header);
    }
    if(i==1&&q==""&&closedFolders.Contains(heading))continue;
    if(++count>limit){body.Children.Add(ActionButton("Показать ещё",()=>{limit+=limit==14?14:28;render();}));break;}
    var line=new DockPanel{Margin=new Thickness(0,1,0,1)};
    ContextMenu menu=null;
    Action fresh=()=>{NewTab();Open(item.Url);};
    Action<UIElement> openMenu27=target27=>{
     if(menu==null){menu=Menu293();
    menu.Items.Add(Choice("В новой вкладке",fresh));
    if(i==0&&!priv)menu.Items.Add(Choice("Изменить",()=>Editor09(item)));
    if(i==1&&!priv)menu.Items.Add(Choice("Изменить закладку…",()=>EditMark15(item)));
    if(i==1&&!priv)menu.Items.Add(Choice("Переместить в папку…",()=>Folder09(item,false)));
    if(!priv)menu.Items.Add(Choice("Удалить",()=>ConfirmEntry14(i,item)));
     }
     menu.PlacementTarget=target27;menu.IsOpen=true;
    };
    var more=ActionButton("•••",()=>{});more.Padding=new Thickness(5,9,5,9);more.Background=Brushes.Transparent;more.ToolTip="Действия";more.Click+=delegate{openMenu27(more);};more.Width=29;more.FontSize=12;more.Foreground=Ink("#C6BED5");more.Padding=new Thickness(1);
    AutomationProperties.SetName(more,"Действия · "+title);DockPanel.SetDock(more,Dock.Right);line.Children.Add(more);
    if(String.IsNullOrWhiteSpace(title)||title.StartsWith("http"))title=host;
    var b=ActionButton(title,()=>Open(item.Url));b.PreviewMouseRightButtonUp+=(sender27,args27)=>{args27.Handled=true;openMenu27(b);};b.HorizontalContentAlignment=HorizontalAlignment.Stretch;b.Padding=new Thickness(8,7,7,7);b.Background=Ink("#742F2E3D");b.ToolTip=SingleLine12(title,120)+"\n"+item.Url;
    b.PreviewKeyDown+=(s,e)=>{if(e.Key==Key.Apps||e.Key==Key.F10&&Keyboard.Modifiers==ModifierKeys.Shift){e.Handled=true;openMenu27(b);return;}if(e.Key==Key.F2&&i==1&&!priv){e.Handled=true;EditMark15(item);}if(e.Key==Key.Delete&&!priv){e.Handled=true;ConfirmEntry14(i,item);}if(e.Key==Key.Enter&&Keyboard.Modifiers==ModifierKeys.Control){e.Handled=true;fresh();}};
    var grid=new DockPanel();
    var mark=new TextBlock{Text=(host.StartsWith("www.")&&host.Length>4?host.Substring(4):host).Substring(0,1).ToUpperInvariant(),FontSize=25,Foreground=Ink("#FF91C9"),FontWeight=FontWeights.Bold};
    grid.Children.Add(new Border{Width=29,Height=29,BorderBrush=Ink("#534B5D"),BorderThickness=new Thickness(1),Background=Ink("#302E40"),CornerRadius=new CornerRadius(9),Child=new Viewbox{Margin=new Thickness(6),Child=Tile08(item.Url,mark)}});
    var info=new StackPanel{Margin=new Thickness(9,0,0,0)};
    info.Children.Add(new TextBlock{Text=title,FontSize=13,FontWeight=FontWeights.SemiBold,TextTrimming=TextTrimming.CharacterEllipsis});
    info.Children.Add(new TextBlock{Text=(time==""?"":time+"  ·  ")+host,FontSize=12,Foreground=Ink("#B9B4CA"),TextTrimming=TextTrimming.CharacterEllipsis});
    grid.Children.Add(info);b.Content=grid;AutomationProperties.SetName(b,title+" "+host);line.Children.Add(b);body.Children.Add(line);
   }
   if(body.Children.Count==0)body.Children.Add(new TextBlock{Text="Ничего не найдено",Foreground=Brushes.LightGray,Margin=new Thickness(9)});
  };
  if(i==2&&!priv){
   render27=render;
   more27=(s27,e27)=>{
    if(limit!=14||panel!=2||e27.VerticalChange<=0||e27.ExtentHeight-e27.ViewportHeight-e27.VerticalOffset>130)return;
    limit=28;render();
   };
   Get<ScrollViewer>("SideScroll").ScrollChanged+=more27;
  }
  if(query09!=null){
   query09.TextChanged+=delegate{limit=i==2?14:28;render();};
   query09.PreviewKeyDown+=(s,e)=>{
    if(e.Key!=Key.Down&&e.Key!=Key.Enter)return;
    var first=body.Children.OfType<DockPanel>().FirstOrDefault();if(first==null)return;
    var target=first.Children.OfType<Button>().Last();e.Handled=true;
    if(e.Key==Key.Down)target.Focus();else target.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
   };
  }
  render();
  if(query09!=null)query09.Focus();
  if(i>0&&!priv)Row("Очистить список…",()=>{if(MessageBox.Show(w,"Очистить список «"+names[i]+"»?"+(i==2?" Сохранённые подборки и сессии останутся.":""),"LUMAKI",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)==MessageBoxResult.Yes){if(i==2){ClearJournal26(null);return;}lists[i].Clear();Save(i);Bar();RefreshStar();ShowPanel(i);}});
 }
 void Folder09(Entry entry,bool rename){
  string old=entry.Group;Items.Children.Clear();Note(rename?"Новое название папки":"Папка закладки · пусто для корневого списка");
  var field=Field09("Название папки",old);Row("Сохранить",()=>{foreach(var a in lists[1])if(rename?a.Group==old:a==entry)a.Group=Clean(field.Text);Save(1);ShowPanel(1);});
  Row("Отмена",()=>ShowPanel(1));field.Focus();field.SelectAll();
 }
}