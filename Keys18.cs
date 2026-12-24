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
 string[] actions18={"Новая вкладка","Закрыть вкладку","Вернуть вкладку","Поиск вкладок","Режим фокуса","Две страницы рядом","Снимок страницы","Для чтения","Медиа"};
 string[] shortcuts18={"Ctrl+T","Ctrl+W","Ctrl+Shift+T","Ctrl+Shift+A","F8","Ctrl+Shift+2","Ctrl+Shift+S","","Ctrl+Shift+M"};
 int[] custom18=new int[9];
 string keyFile18{get{return Path.Combine(folder,"aliases18.txt");}}
 void Init18(){
  if(!priv)try{
   if(!File.Exists(keyFile18)||new FileInfo(keyFile18).Length>64)return;
   var a=File.ReadAllText(keyFile18).Split(',').Select(Int32.Parse).ToArray();if(ValidKeys18(a))custom18=a;
  }catch{}
 }
 bool ValidKeys18(int[] a){return a.Length==9&&a.All(x=>x==0||x>=3&&x<=9)&&a.Where(x=>x!=0).Distinct().Count()==a.Count(x=>x!=0);}
 bool SetKey18(int index,int value){
  if(priv||index< -1||index>=custom18.Length)return false;
  var a=index==-1?new int[9]:(int[])custom18.Clone();if(index>=0)a[index]=value;if(!ValidKeys18(a))return false;
  try{Write16(keyFile18,String.Join(",",a));}catch{return false;}
  custom18=a;foreach(var b in windows)if(b.folder==folder&&!b.priv)b.custom18=(int[])a.Clone();
  return true;
 }
 bool Keys18(Key k,ModifierKeys m){
  if(m!=(ModifierKeys.Control|ModifierKeys.Shift)||priv)return false;
  if(k==Key.S){TogglePanel(20);return true;}
  if(k<Key.D3||k>Key.D9||Keyboard.FocusedElement is System.Windows.Controls.Primitives.TextBoxBase||Keyboard.FocusedElement is PasswordBox||Keyboard.FocusedElement is ComboBox)return false;
  int n=Array.IndexOf(custom18,(int)k-(int)Key.D0);
  switch(n){
   case 0:NewTab();break;case 1:Close(current);break;case 2:Undo();break;case 3:TogglePanel(10);break;
   case 4:Quiet17(!quiet17);break;case 5:Toggle17();break;case 6:TogglePanel(20);break;case 7:TogglePanel(19);break;case 8:TogglePanel(17);break;
   default:return false;
  }
  return true;
 }
 void Shortcuts18(){
  Get<TextBlock>("PanelTitle").Text="Сочетания клавиш";
  Note("Поиск команды или сочетания");
  var box=new TextBox{Margin=new Thickness(5),Padding=new Thickness(9,6,9,6),Background=Ink("#111119"),Foreground=Brushes.White,BorderThickness=new Thickness(0),MaxLength=60};
  System.Windows.Automation.AutomationProperties.SetName(box,"Поиск команд");Items.Children.Add(box);
  var body=new StackPanel();Items.Children.Add(body);
  Action draw=null;
  draw=()=>{
   body.Children.Clear();
   var extra=new[]{"Адресная строка    Ctrl+L","Поиск по странице    Ctrl+F","Новая приватная    Ctrl+Shift+P","Закрытые окна    Ctrl+Shift+N","Переход между областями    F6","Режим чтения    F9","Полный экран    F11","Журнал    Ctrl+H","Закладки    Ctrl+B","Загрузки    Ctrl+J","Меню    Alt+F"};
   for(int i=0;i<actions18.Length;i++){
    int j=i;string label=actions18[j]+"   "+shortcuts18[j];if(custom18[j]!=0)label+="   ·   Ctrl+Shift+"+custom18[j];
    if(label.IndexOf(box.Text.Trim(),StringComparison.OrdinalIgnoreCase)<0)continue;
    var b=ActionButton("",()=>{
     if(priv)return;body.Children.Clear();
     body.Children.Add(new TextBlock{Text=actions18[j]+"\nДобавить Ctrl+Shift и цифру",Foreground=Ink("#91F3C4"),Margin=new Thickness(6,10,6,6)});
     foreach(int v in new[]{0,3,4,5,6,7,8,9}){
      int owner=v==0?-1:Array.IndexOf(custom18,v);bool busy=owner>=0&&owner!=j;
      var choice=ActionButton(v==0?"Без дополнительной клавиши":v+(busy?"  ·  "+actions18[owner]:owner==j?"   ✓":""),()=>{
       if(SetKey18(j,v))draw();else Note("Не удалось сохранить сочетание.");
      });choice.IsEnabled=!busy;((TextBlock)choice.Content).MaxWidth=225;body.Children.Add(choice);
     }
     body.Children.Add(ActionButton("Назад",draw));
    });
    var card=new StackPanel{Width=220};
    card.Children.Add(new TextBlock{Text=actions18[j],FontWeight=FontWeights.SemiBold});
    string combo=shortcuts18[j]+(custom18[j]==0?"":(shortcuts18[j]==""?"":"    ·    ")+"Ctrl+Shift+"+custom18[j]);
    card.Children.Add(new TextBlock{Text=combo==""?"Добавить сочетание":combo,Margin=new Thickness(0,3,0,0),FontSize=12,Foreground=Ink(custom18[j]!=0?"#88F4BC":"#CDC4D4")});
    b.Content=card;b.ToolTip="Добавить сочетание · "+actions18[j];System.Windows.Automation.AutomationProperties.SetName(b,label);b.HorizontalContentAlignment=HorizontalAlignment.Left;b.IsEnabled=!priv;body.Children.Add(b);
   }
   foreach(string line in extra.Where(x=>x.IndexOf(box.Text.Trim(),StringComparison.OrdinalIgnoreCase)>=0))body.Children.Add(new TextBlock{Text=line,Foreground=Ink("#D2CFDD"),TextWrapping=TextWrapping.Wrap,Margin=new Thickness(8,6,4,4)});
   if(body.Children.Count==0)body.Children.Add(new TextBlock{Text="Команда не найдена",Foreground=Brushes.LightGray,Margin=new Thickness(8)});
  };
  draw();box.TextChanged+=delegate{draw();};
  if(!priv){
   Note("Выберите команду для дополнительного Ctrl+Shift+3…9. Основные клавиши сохраняются. Веб-приложения могут использовать те же сочетания. В текстовых полях интерфейса дополнительные команды отключены.");
   Row("Сбросить дополнительные…",()=>{if(MessageBox.Show(w,"Удалить все дополнительные сочетания?","LUMAKI",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes){if(SetKey18(-1,0))draw();else Note("Не удалось сохранить.");}});
  }
 }
 int generation18;
 void PipWatch18(Tab t){
  if(t==pipOwner17)return;pipOwner17=t;int gen=++generation18;
  if(t!=null)TrackPip18(t,gen);
 }
 async void TrackPip18(Tab t,int gen){
  ulong nav=t.Navigation14;var c=Core(t);int fails=0;
  while(gen==generation18&&!closing12&&pipOwner17==t&&!t.Closed&&Core(t)==c&&nav==t.Navigation14){
   await Task.Delay(1600);if(gen!=generation18||closing12||t.Closed||Core(t)!=c||nav!=t.Navigation14)break;
   try{
    var state=await Limit18(c.ExecuteScriptAsync("!!document.pictureInPictureElement"),2000);
    if(state=="false")break;
    if(state!="true"){if(++fails>=2)break;}else fails=0;
   }catch{if(++fails>=2)break;}
  }
  if(gen!=generation18)return;pipOwner17=null;
  if(!closing12&&panel==17&&current==t)MediaChange17();
 }
}