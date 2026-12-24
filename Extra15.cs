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

 void Empty15(int i){
  var wrap=new StackPanel{Margin=new Thickness(7,22,7,0)};
  var heading=Text(i==1?"Сохраните важное":i==2?(priv?"Приватное окно":"История пуста"):"Сеанс пока пуст",16);heading.FontWeight=FontWeights.SemiBold;
  var glyph=Symbol(i==1?"\uE734":i==2?"\uE81C":"\uE8A7");glyph.FontSize=23;glyph.Width=26;glyph.TextAlignment=TextAlignment.Center;
  wrap.Children.Add(new Border{Width=48,Height=48,Background=Ink("#253C39"),CornerRadius=new CornerRadius(15),Child=glyph,Margin=new Thickness(0,0,0,12),HorizontalAlignment=HorizontalAlignment.Center});
  heading.TextAlignment=TextAlignment.Center;wrap.Children.Add(heading);
  var desc=Text(i==1?(priv?"Ctrl+D добавит ссылку только до закрытия этого окна.":"Нажмите звезду или Ctrl+D на сайте. Повторное нажатие откроет редактор."):i==2?(priv?"Просмотры этого окна не попадают в журнал.":"Здесь появятся страницы, которые вы открывали в этом пространстве."):(priv?"Вкладки приватного окна не сохраняются.":"Здесь можно вернуть страницы после закрытия окна."),13,"#BCB9D0");
  desc.Margin=new Thickness(6,9,6,15);desc.TextAlignment=TextAlignment.Center;wrap.Children.Add(desc);
  if(i==1&&!priv)wrap.Children.Add(ActionButton("Импорт из HTML…",()=>BookmarksFile(false)));
  if(i==3&&!priv)wrap.Children.Add(ActionButton("Подборки вкладок",()=>ShowPanel(10)));
  Items.Children.Add(wrap);
 }
 void ApplyShared15(){
  if(priv)return;
  foreach(var next in windows.Where(b=>b!=this&&b.folder==folder&&!b.priv)){
   next.tabs15=tabs15;next.marks15=marks15;next.past15=past15;next.index15=null;next.Hide15();
   next.book=book;next.homeBar15=homeBar15;next.Bar();
  }
 }
 void Source15(int kind){
  Change(()=>{if(kind==0)tabs15=!tabs15;else if(kind==1)marks15=!marks15;else past15=!past15;index15=null;ApplyShared15();});
 }
 void PrivateBadge15(bool small){
  var badge=Get<TextBlock>("Brand");
  badge.Visibility=small&&!priv?Visibility.Collapsed:Visibility.Visible;
  if(priv){
   badge.Text=small?"Прив.":"InPrivate";badge.Foreground=Ink("#9DF6C6");
   badge.ToolTip="InPrivate · журнал этого окна не сохраняется";
   
  }
 }
}
