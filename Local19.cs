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
 static readonly string[] symbols19={"abcdefghijklmnopqrstuvwxyz","ABCDEFGHIJKLMNOPQRSTUVWXYZ","0123456789","!#$%&()*+,-.:;=?@[]^_{}~"};
 static char[] Make19(int length,int mask){
  if(length<16||length>64||mask<1||mask>15)throw new ArgumentOutOfRangeException();
  var sets=symbols19.Where((s,i)=>(mask&(1<<i))!=0).ToArray();string pool=String.Concat(sets);
  int max=256-256%pool.Length;
  var answer=new char[length];var entropy=new byte[128];
  try{
   using(var random=System.Security.Cryptography.RandomNumberGenerator.Create()){
    for(int trial=0;trial<256;trial++){
     int pos=0;
     while(pos<length){
      random.GetBytes(entropy);
      foreach(byte b in entropy)if(b<max){
       answer[pos++]=pool[b%pool.Length];if(pos==length)break;
      }
     }
     if(sets.All(set=>answer.Any(ch=>set.Contains(ch))))return answer;
    }
   }
   throw new InvalidOperationException();
  }finally{Array.Clear(entropy,0,entropy.Length);}
 }
 char[] generated19;TextBlock output19;
 void Forget19(){
  if(generated19!=null)Array.Clear(generated19,0,generated19.Length);generated19=null;
  if(output19!=null)output19.Text="";output19=null;
 }
 void Generator19(){
  Get<TextBlock>("PanelTitle").Text="Генератор паролей";
  var hint=Note("Длина · 24 знака");
  var length=new Slider{Minimum=16,Maximum=64,Value=24,TickFrequency=1,IsSnapToTickEnabled=true,Margin=new Thickness(8,0,8,10)};
  System.Windows.Automation.AutomationProperties.SetName(length,"Длина пароля");Items.Children.Add(length);
  var options=new List<CheckBox>();var names=new[]{"Строчные латинские","Заглавные латинские","Цифры","Спецсимволы"};
  foreach(var name in names){var chk=new CheckBox{Content=name,Foreground=Ink("#EAE7F2"),IsChecked=true,Margin=new Thickness(7,6,4,6)};options.Add(chk);Items.Children.Add(chk);}
  var warning=Note("");var shown=new TextBlock{TextWrapping=TextWrapping.Wrap,FontFamily=new FontFamily("Consolas"),FontSize=16,Foreground=Ink("#A0F4CB"),MaxWidth=228};
  Items.Children.Add(new Border{Child=shown,MinHeight=50,Background=Ink("#101017"),CornerRadius=new CornerRadius(9),Padding=new Thickness(10),Margin=new Thickness(4,5,4,6)});
  var create=ActionButton("Создать",()=>{});var reveal=ActionButton("Показать",()=>{});var copy=ActionButton("Скопировать",()=>{});
  foreach(var button in new[]{create,reveal,copy}){button.HorizontalAlignment=HorizontalAlignment.Stretch;Items.Children.Add(button);}
  create.Background=Ink("#214338");create.Foreground=Ink("#97F5C3");
  bool clear=true;int mask=0;
  Action refresh=()=>{
   Forget19();output19=shown;clear=true;copy.IsEnabled=reveal.IsEnabled=false;
   ((TextBlock)reveal.Content).Text="Показать";
   mask=0;int alphabet=0;
   for(int i=0;i<4;i++)if(options[i].IsChecked==true){mask|=1<<i;alphabet+=symbols19[i].Length;}
   int n=(int)Math.Round(length.Value);hint.Text="Длина · "+n;
   create.IsEnabled=mask!=0;
   bool weak=alphabet<1||n*Math.Log(alphabet,2)<90;
   warning.Foreground=Ink(weak?"#FFB775":"#C7C5D5");
   warning.Text=mask==0?"Выберите хотя бы один набор.":weak?"Лучше увеличить длину или добавить наборы.":"При создании попадёт знак из каждого набора.";
  };
  length.ValueChanged+=delegate{refresh();};foreach(var opt in options){opt.Click+=delegate{refresh();};}
  refresh();
  create.Click+=delegate{
   if(panel!=22)return;refresh();
   try{generated19=Make19((int)Math.Round(length.Value),mask);shown.Text=new string('•',generated19.Length);reveal.IsEnabled=copy.IsEnabled=true;}
   catch{Forget19();warning.Text="Не удалось создать пароль.";}
  };
  reveal.Click+=delegate{if(generated19==null||shown!=output19)return;clear=!clear;shown.Text=clear?new string('•',generated19.Length):new string(generated19);((TextBlock)reveal.Content).Text=clear?"Показать":"Скрыть";};
  copy.Click+=delegate{
   if(generated19==null||shown!=output19)return;
   try{Clipboard.SetText(new string(generated19));warning.Text="Скопировано. Буфер обмена не очищается автоматически.";}catch{warning.Text="Буфер обмена недоступен.";}
  };
  Note("Локально, без сохранения. Закройте панель, чтобы убрать пароль. При копировании запись может попасть в историю или синхронизацию буфера Windows.");
 }
 string opened19;
 void SavePosition19(){
  var id=opened19;opened19=null;
  if(priv||id==null||article==null)return;
  try{
   var file=BookFile18(id);if(!File.Exists(file))return;
   double max=article.ExtentHeight-article.ViewportHeight;if(max<1)return;
   Write16(file+".position",Math.Min(10000,Math.Max(0,(int)Math.Round(10000*article.VerticalOffset/max))).ToString());
  }catch{}
 }
 async void ReadPosition19(string id){
  opened19=id;var box=article;
  try{
   string path=BookFile18(id)+".position";
   if(!File.Exists(path)||new FileInfo(path).Length>8||(File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)return;
   int pos=int.Parse(File.ReadAllText(path));if(pos<1||pos>10000)return;
   await Task.Delay(180);
   for(int i=0;i<8;i++){
    if(opened19!=id||box!=article||box==null||box.VerticalOffset>0)return;
    box.UpdateLayout();
    if(box.ExtentHeight>box.ViewportHeight&&box.ViewportHeight>0){
     box.ScrollToVerticalOffset((box.ExtentHeight-box.ViewportHeight)*pos/10000.0);return;
    }
    await Task.Delay(60);
   }
  }catch{}
 }
 int findBooks19;
 async Task<List<Book18>> FindBooks19(List<Book18> rows,string text,int version){
  if(priv)return new List<Book18>();
  return await Task.Run(()=>{
   var matches=new List<Book18>();
   foreach(var row in rows){
    if(System.Threading.Volatile.Read(ref findBooks19)!=version)break;
    try{string body;GetBook18(row.Id,out body,true);if((row.Name+" "+row.Site).IndexOf(text,StringComparison.OrdinalIgnoreCase)>=0||body.IndexOf(text,StringComparison.OrdinalIgnoreCase)>=0)matches.Add(row);}catch{}
   }
   return matches;
  });
 }
}