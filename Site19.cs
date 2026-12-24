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
 int shownBox31;string shownOrigin19="";
 string DataOrigin19(){
  if(!Page()||reader!=null||current.Busy||current.Failed12||current.Error!=""||!ready17(current))return "";
  return Origin(Core(current).Source);
 }
 string WithPort19(string origin){
  if(origin=="")return "";
  var u=new Uri(origin);return origin+(u.IsDefaultPort?":443":"");
 }
 void DataPanel19(){
  Get<TextBlock>("PanelTitle").Text="Данные сайта";
  shownBox31=current.Box;string origin=shownOrigin19=DataOrigin19();
  if(origin==""){Note("Откройте загруженную страницу HTTPS в активной вкладке.");return;}
  Note(WithPort19(origin)).Foreground=Ink("#84F7B7");
  if(current.Box!=0){Note(Prefix31(current)+"Разрешения запрещены.");Row("Данные контейнеров",()=>ShowPanel(32));return;}Note(priv?"Приватное окно · запросы разрешений запрещены.":"Разрешения действуют только в этом окне. По умолчанию доступ запрещён.");
  foreach(var item in permissions){
   string key=origin+" "+item.Key;
   bool granted=!priv&&grants.Contains(key);
   if(granted)Row("Отозвать · "+item.Value,()=>{if(DataOrigin19()==origin)RevokeGrantUi40(key);ShowPanel(24);});
   else Note("×   "+item.Value);
  }
  if(!priv)Row("Изменить разрешения",()=>ShowPanel(7));
  Note("Очистка затронет только localStorage, sessionStorage, IndexedDB и Cache Storage для этого HTTPS-адреса и порта в текущем профиле. Могут пропасть черновики во всех его вкладках.");
  Row("Очистить хранилища…",()=>ConfirmSite19(origin));
  Note("Cookies, пароли, HTTP-кэш и разрешения останутся. Для выхода используйте кнопку сайта. Открытая страница может заново записать данные.");
 }
 void ConfirmSite19(string origin){
  if(current.Box!=0||panel!=24||origin==""||origin!=DataOrigin19())return;
  var t=current;var c=Core(t);var version=t.Navigation14;
  Items.Children.Clear();Note("Подтвердите удаление").Foreground=Ink("#FF91BF");
  Note(WithPort19(origin));Note("Удалить localStorage, sessionStorage, IndexedDB и Cache Storage в "+(priv?"приватном":"обычном")+" профиле? Возможна потеря локальных данных. Cookies и разрешения сохранятся.");
  var cancel=ActionButton("Отмена",()=>ShowPanel(24));Items.Children.Add(cancel);cancel.Focus();
  var yes=ActionButton("Удалить данные",()=>{});yes.Foreground=Ink("#FF98C6");Items.Children.Add(yes);
  yes.Click+=async delegate{
   if(!Items.Children.Contains(yes)||panel!=24)return;
   yes.IsEnabled=false;cancel.IsEnabled=false;
   string status;
   try{
    bool sent=await ClearSite19(t,c,version,origin);
    status=sent?"WebView2 обработал команду. Сайт может заполнить хранилище снова.":"Страница изменилась. Очистка отменена.";
   }catch{status="Движок не подтвердил завершение. Проверьте данные сайта.";}
   if(!closing12&&panel==24&&Items.Children.Contains(yes)){Items.Children.Clear();Note(WithPort19(origin));Note(status);Row("К данным сайта",()=>ShowPanel(24));}
  };
 }
 async Task<bool> ClearSite19(Tab t,CoreWebView2 c,ulong nav,string origin){
  if(t.Box!=0||origin==""||current!=t||Core(t)!=c||t.Navigation14!=nav||DataOrigin19()!=origin||c.Profile.IsInPrivateModeEnabled!=priv)return false;
  var opts=new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{origin=origin,storageTypes="local_storage,indexeddb,cache_storage"});
  await Limit18(c.CallDevToolsProtocolMethodAsync("Storage.clearDataForOrigin",opts),10000);return true;
 }
}