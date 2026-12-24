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

 void EditMark15(Entry entry){
  if(priv||!lists[1].Contains(entry))return;
  ShowPanel(1);Items.Children.Clear();Get<TextBlock>("PanelTitle").Text="Изменить закладку";
  Note("Название");var title=Field09("Название закладки",SingleLine12(entry.Name,160));title.MaxLength=160;
  Note("Адрес");var url=Field09("HTTP или HTTPS",entry.Url);url.MaxLength=8192;
  Note("Папка");var group=Field09("Папка",entry.Group);group.MaxLength=60;Placeholder15(group,"Без папки");
  var status=Note("");status.Foreground=Ink("#FF94C9");
  Action save=()=>{
   if(!lists[1].Contains(entry)){ShowPanel(1);return;}
   var link=url.Text.Trim();
   if(link.StartsWith("//")){status.Text="Укажите полный адрес сайта.";return;}if(!link.Contains("://"))link="https://"+link;
   if(link.Length>8192||!Web(link)||link.Contains("\\")){status.Text="Проверьте адрес. Поддерживаются HTTP и HTTPS.";return;}
   link=new Uri(link).AbsoluteUri;
   if(lists[1].Any(e=>e!=entry&&e.Url==link)){status.Text="Этот адрес уже есть в закладках.";return;}
   var caption=SingleLine12(title.Text.Trim(),160);
   entry.Name=caption==""?new Uri(link).IdnHost:caption;
   entry.Url=link;entry.Group=Clean(SingleLine12(group.Text,60));Save(1);RefreshStar();ShowPanel(1);
  };
  foreach(var field in new[]{title,url,group})field.KeyDown+=(s,e)=>{if(e.Key==Key.Enter){e.Handled=true;save();}};
  var apply=ActionButton("Сохранить",save);apply.Foreground=Ink("#12251B");apply.Background=Ink("#67F5A4");Items.Children.Add(apply);
  Row("Отмена",()=>ShowPanel(1));Row("Удалить…",()=>ConfirmEntry14(1,entry));title.Focus();title.SelectAll();
 }
 Popup folderPopup15;
 void OpenFolder15(Button owner,string group){
  Hide15();
  if(folderPopup15!=null)folderPopup15.IsOpen=false;
  var popup=folderPopup15=new Popup{PlacementTarget=owner,Placement=PlacementMode.Bottom,VerticalOffset=5,AllowsTransparency=true,StaysOpen=false};
  var stack=new StackPanel();
  var root=new Border{Width=295,Background=Ink("#1C1B27"),BorderBrush=Ink("#544055"),BorderThickness=new Thickness(1),Padding=new Thickness(8),CornerRadius=new CornerRadius(8),Child=stack};
  root.Resources[typeof(ScrollBar)]=w.FindResource(typeof(ScrollBar));
  popup.Child=root;
  var title=Text(SingleLine12(group,60),14,"#80F5B6");title.Margin=new Thickness(9,3,8,8);title.FontWeight=FontWeights.SemiBold;stack.Children.Add(title);
  var filter=new TextBox{Style=(Style)w.FindResource(typeof(TextBox)),Padding=new Thickness(9,7,9,7),FontSize=13};
  Placeholder15(filter,"Поиск в папке");AutomationProperties.SetName(filter,"Поиск в папке");
  var field=new Border{Child=filter,Background=Ink("#12121C"),CornerRadius=new CornerRadius(8),Margin=new Thickness(0,0,0,6)};
  stack.Children.Add(field);
  var rows=new StackPanel();var scroll=new ScrollViewer{Content=rows,MaxHeight=Math.Max(78,Math.Min(360,w.ActualHeight-285)),VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};
  stack.Children.Add(scroll);
  var all=ActionButton("Все закладки     Ctrl+B",()=>{popup.IsOpen=false;ShowPanel(1);});((TextBlock)all.Content).MaxWidth=240;all.FontSize=12;all.Foreground=Ink("#FFADD4");stack.Children.Add(all);
  Action render=()=>{
   rows.Children.Clear();scroll.ScrollToTop();
   foreach(var e in lists[1].Where(x=>x.Group==group&&(x.Name+" "+x.Url).IndexOf(filter.Text.Trim(),StringComparison.OrdinalIgnoreCase)>=0).Take(32)){
    var item=ActionButton("",()=>{popup.IsOpen=false;if(lists[1].Contains(e)&&Web(e.Url))Open(e.Url);});
    var line=new DockPanel{Width=235};var star=Symbol("\uE735");star.FontSize=13;star.Width=23;star.Foreground=Ink("#FF9ECC");line.Children.Add(star);
    var body=new StackPanel();var name=Text(SingleLine12(e.Name,120),13);name.TextWrapping=TextWrapping.NoWrap;name.TextTrimming=TextTrimming.CharacterEllipsis;body.Children.Add(name);
    var site=Text(new Uri(e.Url).IdnHost,11,"#B8B5C9");site.TextWrapping=TextWrapping.NoWrap;site.TextTrimming=TextTrimming.CharacterEllipsis;body.Children.Add(site);
    line.Children.Add(body);item.Content=line;item.Margin=new Thickness(0,1,0,1);item.Padding=new Thickness(6,5,6,5);item.Background=Brushes.Transparent;item.ToolTip=e.Url;
    AutomationProperties.SetName(item,e.Name);rows.Children.Add(item);
   }
   if(rows.Children.Count==0)rows.Children.Add(Text("Нет совпадений",13,"#BAADC1"));
  };
  filter.TextChanged+=delegate{render();};
  filter.PreviewKeyDown+=(s,e)=>{
   var first=rows.Children.OfType<Button>().FirstOrDefault();if(first==null)return;
   if(e.Key==Key.Down){first.Focus();e.Handled=true;}
   if(e.Key==Key.Enter){e.Handled=true;first.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
  };
  root.PreviewKeyDown+=(s,e)=>{if(e.Key==Key.Escape){e.Handled=true;popup.IsOpen=false;owner.Focus();}};
  render();popup.IsOpen=true;filter.Focus();
 }

 void Composite15(FrameworkElement card,string file){
  var root=(FrameworkElement)w.Content;
  var bmp=new System.Windows.Media.Imaging.RenderTargetBitmap((int)root.ActualWidth,(int)root.ActualHeight,96,96,PixelFormats.Pbgra32);bmp.Render(root);
  var visual=new DrawingVisual();var pos=root.PointFromScreen(card.PointToScreen(new Point(0,0)));
  using(var dc=visual.RenderOpen())dc.DrawRectangle(new VisualBrush(card),null,new Rect(pos,card.RenderSize));
  bmp.Render(visual);var png=new System.Windows.Media.Imaging.PngBitmapEncoder();png.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bmp));
  using(var stream=File.Create(file+".png"))png.Save(stream);
 }
 async Task FolderTest15(StackPanel bar,string site){
  ((Button)bar.Children[0]).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await Task.Delay(280);
  OK7(folderPopup15!=null&&folderPopup15.IsOpen,"15 open folder");
  var card=(Border)folderPopup15.Child;var body=(StackPanel)card.Child;
  var filter=(TextBox)((Border)body.Children[1]).Child;var rows=(StackPanel)((ScrollViewer)body.Children[2]).Content;
  OK7(rows.Children.Count==2,"15 folder rows");Composite15(card,"LUMAKI-15-Folder");
  filter.Text="Атлас";OK7(rows.Children.Count==1&&((Button)rows.Children[0]).ToolTip.ToString()==site+"?atlas","15 filter folder");
  folderPopup15.IsOpen=false;var mark=lists[1][2];var old=mark.Url;EditMark15(mark);
  var fields=Items.Children.OfType<Border>().Select(b=>b.Child).OfType<TextBox>().ToList();var submit=Items.Children.OfType<Button>().First();
  fields[1].Text="file:///demo";submit.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));OK7(mark.Url==old,"15 bookmark editor rejects file");
  fields[1].Text=site;submit.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));OK7(mark.Url==old,"15 bookmark editor rejects duplicate");
  fields[1].Text=old;fields[0].Text="Творчество";await Shot("LUMAKI-15-Edit");submit.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));ShowPanel(-1);
  OK7(mark.Name=="Творчество"&&Search15("творчество").Single().Url==old,"15 saved bookmark refreshes index");
 }
}
