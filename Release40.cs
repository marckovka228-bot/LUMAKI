// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Windows;
using System.Collections.Generic;
using Microsoft.Web.WebView2.Core;

partial class Browser {
 readonly Dictionary<CoreWebView2Environment,EventHandler<object>> updatesRuntime40=new Dictionary<CoreWebView2Environment,EventHandler<object>>();
 bool runtimePending40,runtimePrompt40,runtimeBound40;
 string runtimeCurrent40="",runtimeAvailable40="";
 static Version RuntimeNumber40(string source){
  Version result;
  return !String.IsNullOrEmpty(source)&&Version.TryParse(source.Split(' ')[0],out result)?result:null;
 }
 void ObserveRuntime40(CoreWebView2Environment env){
  // Test/private contexts are not used to prompt for production restarts.
  if(test||priv||env==null||updatesRuntime40.ContainsKey(env))return;
  EventHandler<object> callback=(sender,args)=>{
   try{w.Dispatcher.BeginInvoke(new Action(()=>RuntimeVersion40(env,true)));}catch(InvalidOperationException){}
  };
  try{env.NewBrowserVersionAvailable+=callback;updatesRuntime40.Add(env,callback);}catch(InvalidOperationException){}catch(System.Runtime.InteropServices.COMException){}
  if(!runtimeBound40){
   runtimeBound40=true;
   w.Closed+=delegate{
    foreach(var item in updatesRuntime40)try{item.Key.NewBrowserVersionAvailable-=item.Value;}catch{}
    updatesRuntime40.Clear();
   };
  }
  RuntimeVersion40(env,false);
 }
 void RuntimeVersion40(CoreWebView2Environment env,bool eventRaised){
  if(closing12||w==null||env==null)return;
  string currentText,availableText;
  try{currentText=env.BrowserVersionString;availableText=CoreWebView2Environment.GetAvailableBrowserVersionString();}catch{return;}
  var currentVersion=RuntimeNumber40(currentText);var availableVersion=RuntimeNumber40(availableText);
  if(currentVersion==null||availableVersion==null||availableVersion<=currentVersion)return;
  runtimeCurrent40=currentVersion.ToString();runtimeAvailable40=availableVersion.ToString();runtimePending40=true;
  if(!runtimePrompt40&&eventRaised&&w.IsActive&&w.IsVisible&&w.WindowState!=WindowState.Minimized){
   runtimePrompt40=true;
   MessageBox.Show(w,"Новая версия Microsoft WebView2 уже доступна ("+runtimeAvailable40+"). Сейчас используется "+runtimeCurrent40+". Сохраните незавершённые формы, завершите загрузки, закройте все окна LUMAKI и откройте браузер заново. Перезапуск не выполняется автоматически.","Обновление движка",MessageBoxButton.OK,MessageBoxImage.Information);
  }
 }
 void RuntimeUpdateCard40(){
  if(priv)return;
  if(!runtimePending40){Note("Перезапуск после обновления движка: индикатор появится, если WebView2 сообщит о новой версии и она отличается от работающей.");return;}
  Note("Доступна более новая версия WebView2: "+runtimeAvailable40+"; в работе: "+runtimeCurrent40+". Закройте все окна LUMAKI и откройте браузер вновь.").Foreground=Ink("#FFBA83");
  if(!test)Row("Закрыть это окно для ручного перезапуска",RuntimeClose40);
 }
 void RuntimeClose40(){
  if(priv||test||closing12||!runtimePending40)return;
  if(Pending25()>0||leaving25||clearing25){
   MessageBox.Show(w,"Дождитесь окончания загрузок или очистки данных. Закрытие не начато.", "Перезапуск WebView2");return;
  }
  if(MessageBox.Show(w,"Сохраните незавершённые формы: они не восстанавливаются браузером. Будет закрыто только это окно обычным способом, с действующими настройками сохранения сеанса и очистки. Затем закройте остальные окна LUMAKI и откройте браузер снова. Продолжить?","Перезапуск WebView2",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
  Flush10();
  if(dirty10){MessageBox.Show(w,"Не удалось сохранить оформление; окно остаётся открытым.","Перезапуск WebView2");return;}
  w.Close();
 }
}


