// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
partial class Browser{
 static readonly string[] spaces31={"Обычная","Работа","Личное","Игры"};
 static readonly string[] accents31={"#DAD9E3","#82D4FF","#FF91C6","#74F7AC"};
 static string Name31(int i){return "LumakiSpace"+i;}
 static string Prefix31(Tab t){return t.Box==0?"":spaces31[t.Box]+" · ";}
 CoreWebView2CreationProperties Props31(int i){
  var p=Props(priv);
  if(i!=0){
   if(priv||i<1||i>=spaces31.Length)throw new InvalidOperationException();
   p.ProfileName=Name31(i);
  }
  return p;
 }
 void Check31(CoreWebView2 c,int i){
  if(c.Profile.IsInPrivateModeEnabled!=priv||i>0&&(priv||!String.Equals(c.Profile.ProfileName,Name31(i),StringComparison.OrdinalIgnoreCase))||
     i==0&&c.Profile.ProfileName.StartsWith("LumakiSpace",StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Профиль WebView2 не подтверждён");
 }
 void Indicator31(Tab t){
  var badge=B("Identity31");
  badge.Visibility=t.Box==0?Visibility.Collapsed:Visibility.Visible;
  if(t.Box==0)return;
  badge.Content=spaces31[t.Box];badge.Foreground=Ink(accents31[t.Box]);
  badge.ToolTip="Контейнер · "+spaces31[t.Box]+" · Открыть другую вкладку";
  System.Windows.Automation.AutomationProperties.SetName(badge,badge.ToolTip.ToString());
 }
 Tab New31(int id){
  if(id!=0&&(priv||id<1||id>=spaces31.Length))return null;
  if(id>0&&busy31.Contains(folder)){Note("Идёт очистка. Повторите после завершения.");return null;}
  var t=CreateTab12(id);Select(t);return t;
 }
 void Duplicate31(Tab t){
  if(t.Closed)return;
  string url=t.Url;if(New31(t.Box)!=null&&Web(url))Open(url);
 }
 static readonly System.Collections.Generic.HashSet<string> busy31=new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
 bool BoxPerm31(Tab t){return t!=null&&t.Box==0&&!priv;}
 void Boxes31(){
  Get<TextBlock>("PanelTitle").Text="Контейнеры";
  if(priv){Note("В приватном окне контейнеры недоступны.");return;}
  Note("Новая пустая вкладка").Foreground=Ink("#83F6B4");
  for(int n=0;n<spaces31.Length;n++){
   int id=n;var row=Line("\uE710",spaces31[id],"     ·     "+tabs.Count(t=>t.Box==id).ToString(),()=>{ShowPanel(-1);New31(id);});
   row.Margin=new Thickness(0,2,0,2);row.HorizontalContentAlignment=HorizontalAlignment.Left;
   ((DockPanel)row.Content).Children.OfType<TextBlock>().ElementAt(1).Foreground=Ink(accents31[id]);
   row.Background=Ink(current.Box==id?"#43344A":"#292938");Items.Children.Add(row);
  }
  Note("У каждого контейнера свои cookies и хранилища сайтов. После закрытия вход может сохраниться. Плюс и Ctrl+T открывают обычную вкладку.");
  Note("В контейнерах нет автосохранения паролей, разрешений устройств и записи в общий журнал или сеанс. Закладки, загрузки, поисковики и сетевое подключение общие.");
  Note("Очистить данные контейнера").Foreground=Ink("#FF97C9");
  for(int n=1;n<spaces31.Length;n++){int id=n;Row(spaces31[id]+"…",()=>ConfirmBox31(id));}
 }
 void ConfirmBox31(int id){
  if(priv||id<1||id>3)return;
  Items.Children.Clear();Note("Очистить «"+spaces31[id]+"»? Будут удалены cookies, данные сайтов, журнал движка и кэш этого контейнера. Вход и локальные черновики могут быть потеряны. Закройте его вкладки во всех окнах.");
  Row("Отмена",()=>ShowPanel(32));
  var yes=ActionButton("Очистить контейнер",async ()=>{
   if(panel!=32)return;
   bool ok=false;try{ok=await ClearBox31(id);}catch{}
   if(panel==32){ShowPanel(32);var msg=Note(ok?"Очищено · "+spaces31[id]:"Закройте вкладки контейнера и другие окна профиля. Очистка не подтверждена.");Items.Children.Remove(msg);Items.Children.Insert(0,msg);}
  });Items.Children.Add(yes);
 }
 async Task<bool> ClearBox31(int id){
  if(priv||id<1||id>3||windows.Any(b=>b.folder==folder&&!b.priv&&b.tabs.Any(t=>t.Box==id)))return false;
  if(!busy31.Add(folder))return false;
  try{using(Begin26(false)){
   var helper=new WebView2{CreationProperties=Props31(id),Visibility=Visibility.Hidden};views.Children.Add(helper);
   try{await helper.EnsureCoreWebView2Async();var c=helper.CoreWebView2;Check31(c,id);BaseSafety14(c);
    if(windows.Any(b=>b.folder==folder&&!b.priv&&b.tabs.Any(t=>t.Box==id)))return false;
    await c.Profile.ClearBrowsingDataAsync(CoreWebView2BrowsingDataKinds.AllSite|CoreWebView2BrowsingDataKinds.DiskCache|CoreWebView2BrowsingDataKinds.BrowsingHistory|CoreWebView2BrowsingDataKinds.DownloadHistory);
    return true;
   }finally{views.Children.Remove(helper);helper.Dispose();}
  }}finally{busy31.Remove(folder);}
 }
}