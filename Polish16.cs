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

 Tab visible16;
 void MoveVert16(Button item,Tab t){
  Point down=new Point();
  item.PreviewMouseLeftButtonDown+=(s,e)=>down=e.GetPosition(w);
  item.PreviewMouseMove+=(s,e)=>{
   if(dragged!=null||e.LeftButton!=MouseButtonState.Pressed||!item.IsMouseCaptured||Math.Abs(e.GetPosition(w).Y-down.Y)<8)return;
   dragged=t;item.ReleaseMouseCapture();
   try{DragDrop.DoDragDrop(item,new DataObject("Lumaki.Tab","tab"),DragDropEffects.Move);}
   finally{dragged=null;Queue16();}
  };
  item.AllowDrop=true;
  item.DragOver+=(s,e)=>{e.Effects=dragged!=null&&dragged!=t&&dragged.Pinned==t.Pinned?DragDropEffects.Move:DragDropEffects.None;e.Handled=true;};
  item.Drop+=(s,e)=>{if(dragged!=null)DropTab12(dragged,t.Group,t,e.GetPosition(item).Y>item.ActualHeight/2);e.Handled=true;};
  if(current==t&&visible16!=t){
   visible16=t;item.Loaded+=delegate{if(t==current&&item.IsVisible)item.BringIntoView();};
  }
 }
 void ContextVert16(Button item,Tab t){
  item.ContextMenuOpening+=delegate{
   if(t.Closed)return;
   var menu=item.ContextMenu;
   menu.Items.Clear();
   menu.Items.Add(Choice(t.Pinned?"Открепить":"Закрепить",()=>{if(!t.Closed)Pin(t);}));
   var move=new MenuItem{Style=(Style)w.FindResource("Choice293"),Header="Переместить в группу"};
   move.Items.Add(Choice("Новая группа…",()=>MoveGroup(t,AskName(w,"Новая группа",""))));
   foreach(var key in tabs.Select(a=>a.Group).Where(a=>a!=""&&a!=t.Group).Distinct())move.Items.Add(Choice(key,()=>MoveGroup(t,key)));
   if(t.Group!="")move.Items.Add(Choice("Без группы",()=>MoveGroup(t,"")));
   menu.Items.Add(move);
   if(!priv&&t.Group!="")menu.Items.Add(Choice("Сохранить группу…",()=>CollectionEditor15(t.Group)));
   menu.Items.Add(Choice("Дублировать",()=>{NewTab();if(Web(t.Url))Open(t.Url);}));
   menu.Items.Add(Choice("Закрыть вкладку",()=>Close(t)));
  };
  MoveVert16(item,t);
 }
 void ConfirmDesk16(Set15 next){
  if(priv)return;
  Items.Children.Clear();Get<TextBlock>("PanelTitle").Text="Смена пространства";
  Note(next.Name+"   ·   "+next.Pages.Count).Foreground=Ink("#99F3C0");
  Note(String.Join("\n",next.Pages.Take(5).Select(e=>new Uri(e.Url).IdnHost)));
  Note("Окно заменит вкладки. Введённый текст и несохранённые формы могут быть потеряны. Сохраняются только страницы с адресом.").Foreground=Ink("#FFA8CB");
  var title=Field09("Сохранить текущие вкладки как",desk16);title.MaxLength=46;Placeholder15(title,"Имя текущего набора");
  var status=Note("");status.Margin=new Thickness(3);status.Foreground=Ink("#FF99BD");
  Action<bool> change=save=>{
   if(save){
    string key=Clean(SingleLine12(title.Text,46));
    if(String.IsNullOrWhiteSpace(key)||String.Equals(next.Name,key,StringComparison.OrdinalIgnoreCase)){status.Text="Укажите другое имя текущего набора.";return;}
    try{
     var existing=ReadSets15().Any(s=>s.Name==key);
     if(existing&&MessageBox.Show(w,"Перезаписать «"+key+"» текущими адресами?","Подтвердите сохранение",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
     Collect15(key,tabs.Where(ValidTab15).ToList(),false,existing);
    }catch{status.Text="Проверьте название и число вкладок с адресом (1–60).";return;}
   }
   if(!Swap16(next))status.Text="Завершите загрузки или воспроизведение перед сменой.";
  };
  var cancel=ActionButton("Отмена",()=>ShowPanel(13));Items.Children.Add(cancel);cancel.Focus();
  var btn=ActionButton("Сохранить и перейти",()=>change(true));((TextBlock)btn.Content).MaxWidth=228;btn.Foreground=Ink("#91F5BE");btn.Background=Ink("#233E36");Items.Children.Add(btn);
  var replace=ActionButton("Перейти без сохранения",()=>change(false));replace.Foreground=Ink("#FFBAD8");((TextBlock)replace.Content).MaxWidth=228;Items.Children.Add(replace);
  Get<ScrollViewer>("SideScroll").ScrollToTop();
 }
 void ToggleBuddy16(){
  assistant16=!assistant16;
  if(!assistant16){StopBuddy16();Get<Border>("Alert16").Visibility=Visibility.Collapsed;}
  Persist16();Adjust16();DrawPreferences();
 }
}
