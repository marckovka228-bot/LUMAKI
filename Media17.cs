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
 bool queuedMedia17;
 Tab pipOwner17;
 void Watch17(Tab t,CoreWebView2 c){
  c.NavigationStarting+=delegate{if(t==pipOwner17)PipWatch18(null);if(t==current)MediaChange17();};
  c.NavigationCompleted+=delegate{if(t==current)MediaChange17();};
  t.View.GotFocus+=delegate{if(!closing12&&paired17(t)&&current!=t&&!t.Closed&&!prefs&&reader==null)Select(t);};
  try{c.IsDocumentPlayingAudioChanged+=delegate{MediaChange17();};c.IsMutedChanged+=delegate{MediaChange17();};}catch(NotImplementedException){}
 }
 void MediaChange17(){
  if(panel!=17||closing12||queuedMedia17)return;
  queuedMedia17=true;w.Dispatcher.BeginInvoke(new Action(()=>{queuedMedia17=false;if(panel==17&&!closing12)ShowPanel(17);}));
 }
 void Mute17(Tab t){
  if(!ready17(t))return;
  var c=Core(t);
  if(silentSites.Contains(Origin(c.Source))){t.ManualMute=false;t.SoundOverride=c.IsMuted?Origin(c.Source):"";}
  else t.ManualMute=!c.IsMuted;
  ApplyAudio(t,c);MediaChange17();
 }
 void Media17(){
  Get<TextBlock>("PanelTitle").Text="Медиа";
  var all=tabs.Where(t=>ready17(t)&&(t==current||Core(t).IsMuted||Core(t).IsDocumentPlayingAudio)).OrderByDescending(t=>t==current).ToArray();
  if(all.Length==0){Note("Откройте страницу с аудио или видео. Здесь появятся звучащие и заглушённые вкладки.");return;}
  foreach(var t in all){
   var c=Core(t);
   var label=Note((t==current?"Текущая  ·  ":"")+(c.IsMuted?"Без звука":c.IsDocumentPlayingAudio?"Звучит":"Тишина"));
   label.Foreground=Ink("#84F7B7");
   Row(name17(t),()=>{if(!t.Closed){ShowPanel(-1);Select(t);}});
   ((Button)Items.Children[Items.Children.Count-1]).ToolTip=new Uri(c.Source).IdnHost;
   Row(c.IsMuted?"Включить звук":"Отключить звук",()=>Mute17(t));
   if(t==current){
    var id=t.Navigation14;var message=Note("Управление плеером на основной странице");
    Row("Проверить плеер",async ()=>{
     string state=await Control17(t,id,0);
     var pip=await Pip17(t,id,0);
     if(panel!=17||t!=current||!Items.Children.Contains(message))return;
     if(state!="play"&&state!="pause"){message.Text="Нет доступного плеера. Используйте управление сайта.";return;}
     message.Text="Управление на этой странице";
     var box=new StackPanel();int at=Items.Children.IndexOf(message)+1;
     if(!(Items.Children[at] is Button))return;Items.Children.RemoveAt(at);Items.Children.Insert(at,box);
     var button=ActionButton(state=="pause"?"Пауза":"Продолжить",async ()=>{
      string next=await Control17(t,id,state=="pause"?1:2);
      if(panel==17&&Items.Children.Contains(message)){if(next=="ok"){state=state=="pause"?"play":"pause";((TextBlock)((Button)box.Children[0]).Content).Text=state=="pause"?"Пауза":"Продолжить";}else message.Text="Плеер изменился или недоступен. Используйте кнопки сайта.";}
     });box.Children.Add(button);
     if(pip=="ready"||pip=="active"){
      Button pop=null;pop=ActionButton(pip=="ready"?"Картинка в картинке":"Вернуть в страницу",async ()=>{
       pop.IsEnabled=false;string next=await Pip17(t,id,pip=="ready"?1:2);pop.IsEnabled=true;
       if(next=="ready"||next=="active"){pip=next;((TextBlock)pop.Content).Text=pip=="ready"?"Картинка в картинке":"Вернуть в страницу";}
       else message.Text="Страница не разрешила переключить видео.";
      });((TextBlock)pop.Content).MaxWidth=235;box.Children.Add(pop);
     }
    });
   }
  }
 }
 async Task<string> Pip17(Tab t,ulong id,int action){
  if(t!=current||!ready17(t)||t.Busy||t.Navigation14!=id||!Page())return "";
  var c=Core(t);
  const string prefix="(()=>{const list=document.querySelectorAll('video');if(list.length!==1||!document.pictureInPictureEnabled)return '';const v=list[0];if(v.readyState<1||v.disablePictureInPicture||!v.requestPictureInPicture||!v.videoWidth)return '';";
  string part=action==0?"return document.pictureInPictureElement===v?'active':'ready';":action==1?"if(!document.pictureInPictureElement)v.requestPictureInPicture().catch(()=>{});":"if(document.pictureInPictureElement===v)document.exitPictureInPicture().catch(()=>{});";
  try{
   var result=await Limit18(c.ExecuteScriptAsync(prefix+part+"})()"),2500);
   if(action!=0){
    string expected=action==1?"active":"ready";for(int i=0;i<6;i++){await Task.Delay(150);if(await Pip17(t,id,0)==expected)return expected;}
    return "";
   }
   if(t==current&&Core(t)==c&&t.Navigation14==id){if(result=="\"active\"")PipWatch18(t);else if(pipOwner17==t)PipWatch18(null);return result=="\"active\""?"active":result=="\"ready\""?"ready":"";}
  }catch{}
  return "";
 }
 async Task<string> Control17(Tab t,ulong id,int op){
  if(t!=current||!ready17(t)||t.Busy||t.Navigation14!=id||!Page())return "";
  var c=Core(t);
  const string query="(()=>{const a=Array.from(document.querySelectorAll('audio,video')).filter(e=>e.readyState>=1&&!e.ended);if(a.length!==1)return '';const m=a[0];";
  string cmd=op==0?"return m.paused?'play':'pause';":op==1?"if(m.paused)return '';m.pause();return m.paused?'ok':'';":"if(!m.paused)return '';m.play().catch(()=>{});return 'ok';";
  try{
   var response=await c.ExecuteScriptAsync(query+cmd+"})()");
   if(op==2){await Task.Delay(280);return await Control17(t,id,0)=="pause"?"ok":"";}
   if(t==current&&Core(t)==c&&t.Navigation14==id){if(response=="\"pause\"")return "pause";if(response=="\"play\"")return "play";if(response=="\"ok\"")return "ok";}
  }catch{}
  return "";
 }
}