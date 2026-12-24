// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.IO;
using System.Windows.Controls;
using Microsoft.Win32;
using Microsoft.Web.WebView2.Core;
partial class Browser {
 string initial,mode06;
 void Register(){MessageBox.Show(w,"Регистрация браузером по умолчанию отключена в Open Source Preview. Основной LUMAKI не изменяется.",BetaIdentity41.Name);}
 readonly Dictionary<CoreWebView2PermissionKind,string> permissions=new Dictionary<CoreWebView2PermissionKind,string>{
  {CoreWebView2PermissionKind.ClipboardRead,"Чтение буфера по действию"},
  {CoreWebView2PermissionKind.Camera,"Камера"},{CoreWebView2PermissionKind.Microphone,"Микрофон"},
  {CoreWebView2PermissionKind.Geolocation,"Геолокация"},{CoreWebView2PermissionKind.Notifications,"Уведомления"}
 };
 HashSet<string> grants=new HashSet<string>(StringComparer.Ordinal);
 string Origin(string url){
  Uri u;if(!Web(url)||!Uri.TryCreate(url,UriKind.Absolute,out u)||u.Scheme!="https")return "";
  string host=u.IdnHost;
  if(u.HostNameType==UriHostNameType.IPv6){
   System.Net.IPAddress ip;
   if(host.Contains("%")||!System.Net.IPAddress.TryParse(host.Trim('[',']'),out ip))return "";
   host="["+ip.ToString().ToLowerInvariant()+"]";
  }
  return "https://"+host+(u.IsDefaultPort?"":":"+u.Port);
 }
 bool Allowed(string top,string request,CoreWebView2PermissionKind kind){
  string site=Origin(top);
  return !priv&&site!=""&&site==Origin(request)&&permissions.ContainsKey(kind)&&grants.Contains(site+" "+kind);
 }
 void PermissionsPanel(){
  Get<TextBlock>("PanelTitle").Text="Разрешения";
  var c=Core(current);string site=permissionOrigin14=PermissionOrigin14();
  if(current.Box!=0){Note(Prefix31(current)+"Разрешения сайтов запрещены.");return;}if(priv){Note("В приватном окне запросы запрещены.");return;}
  Note("По умолчанию запрещено. Исключения действуют только до закрытия окна. Для прекращения уже начатой передачи закройте соответствующие вкладки.");
  if(denied>0)Note("Отклонено запросов в этом окне — "+denied);
  if(site=="")Note("Откройте HTTPS-сайт, чтобы управлять доступом.");
  else{
   Note(site);
   foreach(var pair in permissions){
    string key=site+" "+pair.Key;
    Row((grants.Contains(key)?"✓  ":"○  ")+pair.Value,()=>{
     if(Core(current)!=c||PermissionOrigin14()!=site){ShowPanel(7);return;}
     if(!RevokeGrantUi40(key)&&MessageBox.Show(w,"Разрешить доступ «"+pair.Value+"» для "+site+" до закрытия этого окна?","Разрешение сайта",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)==MessageBoxResult.Yes&&Core(current)==c&&PermissionOrigin14()==site)grants.Add(key);
     ShowPanel(7);
    });
   }
  }
  if(grants.Count>0)Row("Отозвать все в окне",()=>{RevokeAllUi40();ShowPanel(7);});
  Row("К приватности",()=>ShowPanel(6));
 }
}
