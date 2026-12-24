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
using Microsoft.Web.WebView2.Core;
using System.Web.Script.Serialization;
partial class Browser {

 static string ExtensionReview16(string raw,out bool broad){
  var json=new JavaScriptSerializer{MaxJsonLength=262144,RecursionLimit=32};
  var data=json.Deserialize<Dictionary<string,object>>(raw);
  Require16(data!=null&&data.ContainsKey("manifest_version")&&Convert.ToInt32(data["manifest_version"])==3);
  var title=Safe16((string)data["name"],160);var version=Safe16((string)data["version"],48);
  Require16(!String.IsNullOrWhiteSpace(title)&&!String.IsNullOrWhiteSpace(version));
  string[] fields={"permissions","host_permissions","optional_permissions","optional_host_permissions","content_scripts","background","externally_connectable","web_accessible_resources","declarative_net_request","oauth2","update_url"};
  string[] descriptions={"Права","Доступ к сайтам","Дополнительные права","Дополнительные сайты","Сценарии на страницах","Фоновый код","Внешние подключения","Открытые ресурсы","Правила сети","OAuth","Адрес обновлений"};
  var lines=new List<string>{title+"   ·   "+version};
  for(int i=0;i<fields.Length;i++){
   object val;
   if(data.TryGetValue(fields[i],out val)){
    string part=json.Serialize(val).Replace("\\u003c","<").Replace("\\u003e",">").Replace("\\u003C","<").Replace("\\u003E",">");
    Require16(part==SingleLine12(part,24576));lines.Add(descriptions[i]+"   "+part);
   }else if(i<2||i==4||i==5)lines.Add(descriptions[i]+"   —");
  }
  var summary=String.Join("\n",lines);Require16(summary.Length<=49152);
  broad=new[]{"all_urls","*://","http://*","https://*","nativeMessaging","debugger","clipboardRead","cookies","webRequest","history","proxy"}.Any(x=>summary.IndexOf(x,StringComparison.OrdinalIgnoreCase)>=0);
  return summary;
 }
 void PasswordInfo16(){
  string state=priv?"Приватное окно. Новые пароли не сохраняются.":"По умолчанию выключено. Только обычные вкладки без контейнера. Запросом управляет WebView2. Появление запроса и подстановка после перезапуска не подтверждены.";
  Setting(4,"Предлагать сохранение паролей",state,On(savePasswords),priv?null:(Action)(()=>ChangePassword(false)));
  if(!priv){
   Setting(4,"Автозаполнение WebView2","Защита зависит от учётной записи Windows. Отдельного запроса Windows Hello нет. Отключение убирает новые запросы. Ранее сохранённые пароли могут по-прежнему подставляться. Для их удаления есть отдельная команда.","",null);
   Setting(4,"Удалить сохранённые пароли","Только из текущего профиля LUMAKI. Очистка данных сайтов не удаляет пароли. Действие требует подтверждения.","Удалить…",()=>ChangePassword(true));
  }
  if(extensions08)Setting(4,"Проверьте расширения","Дополнения с доступом к страницам могут видеть вводимые данные. Отключите непроверенные расширения до входа.","Расширения",()=>Preferences(7));
 }
 async Task NativeTest16(string site){
  var demo=SwitchProfile("Лаборатория16",true);
  var html=Path.Combine(root07,"Fixture","native16.html");
  File.WriteAllText(html,"<!DOCTYPE html><meta charset=utf-8><title>Локальная форма</title><form method=post action='/done'><input autocomplete=username name=name><input type=password autocomplete=current-password name=password><button>Войти</button></form>");
  var c=await demo.Visit("https://article.test/native16.html");
  OK7(!c.Profile.IsPasswordAutosaveEnabled&&!demo.savePasswords&&!demo.extensions08&&c.DocumentTitle=="Локальная форма","16 synthetic form default off");
  var peer16=demo.NewWindow(false);var peerCore16=await peer16.Visit(site);
  await demo.SetPassword(true,false);Log7("opt-in readback "+c.Profile.IsPasswordAutosaveEnabled+" "+peerCore16.Profile.IsPasswordAutosaveEnabled+" "+demo.savePasswords);OK7(peerCore16.Profile.IsPasswordAutosaveEnabled&&peer16.savePasswords,"16 native setting shared between windows");
  OK7(c.Profile.IsPasswordAutosaveEnabled&&demo.savePasswords&&File.ReadAllText(Path.Combine(demo.folder,"offer-save"))=="enabled","16 native profile opt-in on local form");
  var secret=demo.NewWindow(true);var s=await secret.Visit("https://article.test/native16.html");
  OK7(!s.Profile.IsPasswordAutosaveEnabled&&s.Profile.IsInPrivateModeEnabled,"16 private never opts in");
  secret.w.Close();
  await demo.SetPassword(false,false);OK7(!peerCore16.Profile.IsPasswordAutosaveEnabled&&!peer16.savePasswords,"16 both windows disabled");peer16.w.Close();await demo.SetPassword(false,true);
  OK7(!demo.savePasswords&&!c.Profile.IsPasswordAutosaveEnabled&&!File.Exists(Path.Combine(demo.folder,"offer-save")),"16 native disable and clear call empty sandbox");
  demo.Preferences(4);await demo.Shot("LUMAKI-16-Passwords");demo.w.Close();
  var z=SwitchProfile("Дополнения16",true);File.WriteAllText(z.Flag08,"enabled");z.w.Close();z=SwitchProfile("Дополнения16",false);
  var core=await z.Visit(site);var profile=core.Profile;
  string raw=@"{""name"":""Studio · test"",""manifest_version"":3,""version"":""1.0.0"",""permissions"":[""storage""],""host_permissions"":[""https://article.test/*""]}";
  bool broad;var info=ExtensionReview16(raw,out broad);
  OK7(!broad&&info.Contains("1.0.0")&&info.Contains("storage")&&info.Contains("https://article.test/*"),"16 MV3 preview and scoped host");
  ExtensionReview16(raw.Replace("https://article.test/*","<all_urls>"),out broad);
  OK7(broad,"16 broad access flagged preview only");
  var fixture=Path.Combine(root07,"LocalAddon16");Directory.CreateDirectory(fixture);File.WriteAllText(Path.Combine(fixture,"manifest.json"),raw,new UTF8Encoding(false));
  z.access09=info;var ext=await z.Install08(profile,fixture);
  var id=ext.Id;OK7(ext.IsEnabled&&(await profile.GetBrowserExtensionsAsync()).Any(e=>e.Id==id)&&z.Managed08(id),"16 scoped addon enabled");
  await ext.EnableAsync(false);OK7(!(await profile.GetBrowserExtensionsAsync()).Single(e=>e.Id==id).IsEnabled,"16 addon disable");
  await ext.EnableAsync(true);OK7((await profile.GetBrowserExtensionsAsync()).Single(e=>e.Id==id).IsEnabled,"16 addon re-enable");
  await z.Remove08(ext);OK7(!(await profile.GetBrowserExtensionsAsync()).Any(e=>e.Id==id)&&!z.Managed08(id),"16 addon removed");
  z.w.Close();w.Activate();
 }
}
