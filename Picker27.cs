// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;
using System.Windows.Media;
using Microsoft.Web.WebView2.Core;
partial class Browser {

 bool choosing28;
 void CollectionEditor15(string group){
  if(priv)return;
  choosing28=true;try{ShowPanel(10);}finally{choosing28=false;}refreshList15=null;Items.Children.Clear();
  Get<TextBlock>("PanelTitle").Text="Новая подборка";
  var source=tabs.Where(t=>group==null||t.Group==group).ToList();
  var valid=source.Where(t=>ValidTab15(t)&&!t.Busy&&SafePage26(t.Url)).ToList();
  if(valid.Count==0){Note("Нет готовых страниц с подходящими адресами. Страницы с параметрами входа, фрагментами или значениями запроса не сохраняются.");Row("Отмена",()=>ShowPanel(30));return;}
  var urls=valid.ToDictionary(t=>t,t=>t.Url);
  var chosen=new HashSet<Tab>(valid.Take(Limit15));
  var name=Field09("Название подборки",group??"");Placeholder15(name,"Название подборки");name.MaxLength=46;
  var filter=Field09("Поиск страниц","");Placeholder15(filter,"Название, адрес или группа");filter.MaxLength=120;
  var count=Note("");count.Foreground=Ink("#80F5B6");
  var actions=new WrapPanel();Items.Children.Add(actions);
  var choices=new StackPanel();
  var boxes=new List<CheckBox>();
  var status=Note("");status.Foreground=Ink("#FFA8CB");status.Visibility=Visibility.Collapsed;
  Action<string> issue=msg=>{status.Text=msg;status.Visibility=Visibility.Visible;};
  var list=new ScrollViewer{MaxHeight=Math.Min(248,Math.Max(96,w.ActualHeight*.30)),HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Content=choices};
  Items.Children.Add(list);
  var save=ActionButton("Сохранить",()=>{});var shut=ActionButton("Сохранить и закрыть…",()=>{});
  ((TextBlock)shut.Content).MaxWidth=224;
  save.Background=Ink("#234339");save.Foreground=Ink("#95FFD1");
  Action sync=()=>{
   count.Text="Выбрано "+chosen.Count+" из "+valid.Count+"   ·   лимит "+Limit15;
   save.IsEnabled=shut.IsEnabled=chosen.Count>0;
   for(int k=0;k<boxes.Count;k++)boxes[k].IsChecked=chosen.Contains((Tab)boxes[k].Tag);
  };
  int offset=0;
  var pages=new WrapPanel();Items.Children.Add(pages);
  var nums=tabs.Select((tab,n)=>new{tab,n}).ToDictionary(a=>a.tab,a=>a.n+1);
  Func<Tab,string> caption=t=>SingleLine12(t.Deferred?t.SavedTitle15:t.Caption29,106);
  Action render=null;render=()=>{
   Stop28();list.IsEnabled=true;list.ScrollToTop();choices.Children.Clear();boxes.Clear();pages.Children.Clear();
   string term=filter.Text.Trim();
   var hits=term==""?valid:valid.Where(v=>(caption(v)+" "+urls[v]+" "+v.Group).IndexOf(term,StringComparison.CurrentCultureIgnoreCase)>=0).ToList();
   if(hits.Count==0)choices.Children.Add(Text("Совпадений нет",13));
   if(hits.Count>12||term!=""){
    Action<int> move=d=>{offset+=d;render();filter.Focus();};
    if(offset>0)pages.Children.Add(ActionButton("Назад",()=>move(-12)));
    pages.Children.Add(new TextBlock{Text=hits.Count==0?"0":(offset+1)+"–"+Math.Min(offset+12,hits.Count)+" / "+hits.Count,Margin=new Thickness(6,8,6,0),Foreground=Ink("#C6C2D6"),FontSize=12});
    if(offset+12<hits.Count)pages.Children.Add(ActionButton("Далее",()=>move(12)));
   }
   foreach(var t in hits.Skip(offset).Take(12)){
   string host=new Uri(urls[t]).IdnHost;
   string title=SingleLine12(t.Deferred?t.SavedTitle15:t.Caption29,106);
   if(String.IsNullOrWhiteSpace(title)||title.StartsWith("http"))title=host;
   title=nums[t]+" · "+title;
   var info=new StackPanel{Width=195};
   info.Children.Add(new TextBlock{Text=title,Foreground=Brushes.White,FontSize=13,FontWeight=FontWeights.SemiBold,TextTrimming=TextTrimming.CharacterEllipsis});
   info.Children.Add(new TextBlock{Text=(t==current?"Текущая · ":"")+host+(t.Group==""?"":" · "+t.Group),FontSize=12,Foreground=Ink("#C6C2D6"),TextTrimming=TextTrimming.CharacterEllipsis});
   var box=new CheckBox{Style=(Style)w.FindResource("Choose27"),Tag=t,ToolTip=urls[t],Content=info,Padding=new Thickness(7,1,1,1),Margin=new Thickness(5,5,5,5),VerticalContentAlignment=VerticalAlignment.Center,Cursor=System.Windows.Input.Cursors.Hand};
   AutomationProperties.SetName(box,title+" · "+host);
   var row=new Border{Child=box,Margin=new Thickness(1,2,4,2),CornerRadius=new CornerRadius(9),Background=Ink("#282837"),BorderThickness=new Thickness(1),BorderBrush=Brushes.Transparent};
   box.GotKeyboardFocus+=delegate{row.BorderBrush=Ink("#67F5A4");};box.LostKeyboardFocus+=delegate{row.BorderBrush=Brushes.Transparent;};
   box.Click+=delegate{
    status.Visibility=Visibility.Collapsed;
    if(box.IsChecked==true){if(chosen.Count>=Limit15)issue("Сначала снимите одну отметку.");else chosen.Add(t);}else chosen.Remove(t);
    sync();
   };
   boxes.Add(box);choices.Children.Add(row);
  }
   sync();
  };
  filter.TextChanged+=delegate{offset=0;list.IsEnabled=false;pages.Children.Clear();Later28(render);};
  filter.KeyDown+=(s,e)=>{if(e.Key==System.Windows.Input.Key.Enter||e.Key==System.Windows.Input.Key.Down){
    if(delay28!=null)render();if(boxes.Count>0)boxes[0].Focus();e.Handled=true;
  }};
  render();
  actions.Children.Add(ActionButton(valid.Count>Limit15?"Первые 60":"Все",()=>{chosen.Clear();chosen.UnionWith(valid.Take(Limit15));sync();}));
  actions.Children.Add(ActionButton("Снять все",()=>{chosen.Clear();sync();}));
  if(valid.Contains(current))actions.Children.Add(ActionButton("Текущая",()=>{chosen.Clear();chosen.Add(current);sync();}));
  Action<bool> commit=close=>{
   var take=valid.Where(t=>chosen.Contains(t)).ToList();
   Func<bool> stale=()=>take.Any(t=>!tabs.Contains(t)||t.Busy||!ValidTab15(t)||t.Url!=urls[t]||!SafePage26(t.Url));
   if(stale()){issue("Состав изменился. Заново откройте выбор вкладок.");return;}
   if(close&&MessageBox.Show(w,"Закрыть только выбранные страницы после сохранения? Несохранённый ввод будет потерян.","Подборка",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
   if(stale()){issue("Страница изменилась. Откройте выбор заново.");return;}
   try{Collect15(name.Text,take,close);ShowPanel(30);}
   catch(InvalidOperationException ex){issue(ex.Message);}
   catch{issue("Запись не удалась. Проверьте, закрыты ли другие копии браузера.");}
  };
  save.Click+=delegate{commit(false);};shut.Click+=delegate{commit(true);};
  Items.Children.Add(save);Items.Children.Add(shut);
  Row("Отмена",()=>ShowPanel(30));
  if(valid.Count<source.Count)Note("Пропущено · "+(source.Count-valid.Count)+". Пустые, загружающиеся и потенциально чувствительные страницы исключены.");
  sync();name.Focus();name.SelectAll();
 }
}