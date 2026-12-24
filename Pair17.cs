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
 Tab left17,right17;
 Button[] caps17=new Button[2];
 GridSplitter sash17;
 double fraction17=.5;
 bool paired17(Tab t){return left17!=null&&(left17==t||right17==t);}
 bool ready17(Tab t){return tabs.Contains(t)&&!t.Closed&&!t.Home&&!t.Failed12&&!t.Starting14&&Core(t)!=null&&Web(Core(t).Source);}
 string name17(Tab t){return SingleLine12(t.Caption29,90);}
 Button leave17;
 void Init17(){
  leave17=ActionButton("Панели · Esc",()=>Quiet17(false));
  leave17.Visibility=Visibility.Collapsed;leave17.Foreground=Ink("#8AF8C4");leave17.Background=Ink("#292633");
  leave17.Margin=new Thickness(4,5,4,3);
  Get<StackPanel>("AddBox12").Children.Add(leave17);
  views.SizeChanged+=delegate{if(left17!=null&&views.ActualWidth<620)End17();};
 }
 void Heading17(Tab t){
  if(!paired17(t))return;
  var btn=caps17[t==left17?0:1];if(btn==null)return;
  var s=Core(t)==null?"":Core(t).Source;
  var u=Web(s)?new Uri(s):null;
  string label=(t==current?"●  ":"○  ")+(u==null?"…":u.Scheme+"://"+u.IdnHost+(u.IsDefaultPort?"":":"+u.Port));
  if(Convert.ToString(btn.Tag)!=label){btn.Tag=label;btn.Content=new TextBlock{Text=label,TextTrimming=TextTrimming.CharacterEllipsis,FlowDirection=FlowDirection.LeftToRight};}
  btn.ToolTip=label+"\nВыбрать область · F6";
  btn.Foreground=Ink(t==current?"#84F7B7":"#CBC8D3");btn.Background=Ink(t==current?"#253733":"#22212C");
 }
 bool Start17(Tab b){
  if(!ready17(current)||!ready17(b)||current==b||prefs||reader!=null)return false;
  ShowPanel(-1);ShowLook10(false);w.UpdateLayout();End17();
  if(!ready17(current)||!ready17(b)||current==b)return false;
  if(views.ActualWidth<620){ShowPanel(16);Note("Для двух страниц расширьте окно.");return false;}
  left17=current;right17=b;
  views.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(fraction17,GridUnitType.Star),MinWidth=285});
  views.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(8)});
  views.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1-fraction17,GridUnitType.Star),MinWidth=285});
  views.RowDefinitions.Add(new RowDefinition{Height=new GridLength(33)});
  views.RowDefinitions.Add(new RowDefinition());
  sash17=new GridSplitter{HorizontalAlignment=HorizontalAlignment.Stretch,VerticalAlignment=VerticalAlignment.Stretch,Background=Ink("#564356"),ResizeDirection=GridResizeDirection.Columns,ResizeBehavior=GridResizeBehavior.PreviousAndNext,ToolTip="Ширина областей · ← →"};
  Grid.SetColumn(sash17,1);Grid.SetRowSpan(sash17,2);views.Children.Add(sash17);
  for(int i=0;i<2;i++){
   var t=i==0?left17:right17;var v=t.View;Grid.SetColumn(v,i*2);Grid.SetRow(v,1);Resume14(t);v.Visibility=Visibility.Visible;
   var bar=new DockPanel();Grid.SetColumn(bar,i*2);views.Children.Add(bar);
   if(i==1){var x=ActionButton("×",End17);x.ToolTip="Выйти из разделения · Ctrl+Shift+2";x.Width=36;x.Padding=new Thickness(4);DockPanel.SetDock(x,Dock.Right);bar.Children.Add(x);}
   var button=ActionButton("",()=>Select(t));button.HorizontalContentAlignment=HorizontalAlignment.Stretch;button.Padding=new Thickness(10,3,10,3);bar.Children.Add(button);caps17[i]=button;Heading17(t);
  }
  current.View.Focus();return true;
 }
 void End17(){
  if(left17==null)return;
  var pair=new[]{left17,right17};left17=right17=null;
  if(views.ActualWidth>620)fraction17=Math.Min(.75,Math.Max(.25,views.ColumnDefinitions[0].ActualWidth/(views.ActualWidth-8)));
  foreach(var cap in caps17)views.Children.Remove((DockPanel)cap.Parent);
  caps17=new Button[2];views.Children.Remove(sash17);sash17=null;
  foreach(var t in pair)if(t.View!=null){Grid.SetRow(t.View,0);Grid.SetColumn(t.View,0);t.View.Visibility=t==current&&!t.Home?Visibility.Visible:Visibility.Collapsed;}
  views.ColumnDefinitions.Clear();views.RowDefinitions.Clear();
 }
 void Pick17(){
  Get<TextBlock>("PanelTitle").Text="Две страницы";
  if(!ready17(current)){Note("Сначала откройте веб-страницу в этой вкладке.");return;}
  var others=tabs.Where(t=>t!=current&&ready17(t)).ToArray();
  Note(others.Length==0?"Откройте ещё одну веб-страницу во вкладке этого окна.":"Выберите страницу справа. F6 переключает области.");
  foreach(var t in others){Row(name17(t),()=>Start17(t));((Button)Items.Children[Items.Children.Count-1]).ToolTip=new Uri(Core(t).Source).IdnHost;}
 }
 void Toggle17(){if(left17!=null)End17();else TogglePanel(16);}
 bool quiet17;
 void Quiet17(bool value){
  if(full)Keys(Key.F11,0);
  quiet17=value;leave17.Visibility=value?Visibility.Visible:Visibility.Collapsed;
  if(value){ShowLook10(false);ShowPanel(-1);}
  B("RailToggle").Content=value?"\uE72B":"\uE8A9";
  B("RailToggle").Foreground=Ink(value?"#83FBC1":"#F6F0F8");
  B("RailToggle").ToolTip=value?"Вернуть панели · Esc":"Показать или скрыть боковую панель";
  StyleFrame();Adjust16();Visibility15();Arrange15();
 }
 bool Key17(Key k,ModifierKeys m){
  if(k==Key.Escape&&quiet17&&!full&&m==0){Quiet17(false);return true;}
  if(k==Key.F8&&m==0){Quiet17(!quiet17);return true;}
  if(m==0&&k==Key.F6&&left17!=null){Select(current==left17?right17:left17);return true;}
  if(m!=(ModifierKeys.Control|ModifierKeys.Shift))return false;
  if(k==Key.D2){Toggle17();return true;}
  if(k==Key.M){TogglePanel(17);return true;}
  if(k==Key.N&&!priv){TogglePanel(18);return true;}
  return false;
 }
}