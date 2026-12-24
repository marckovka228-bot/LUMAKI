// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Text;
using System.Linq;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
partial class Browser{
 async Task Press35(CoreWebView2 c,int y){
  foreach(var mode in new[]{"mousePressed","mouseReleased"})await c.CallDevToolsProtocolMethodAsync("Input.dispatchMouseEvent","{\"type\":\""+mode+"\",\"x\":34,\"y\":"+y+",\"button\":\"left\",\"clickCount\":1}");
 }
 async Task Probe35(string site,string label,bool close){
  NewTab();
  var tab=current;var c=await Visit(site);var previous35=tabs.First(x=>x!=current);
  if(label=="split"){Start17(previous35);Select(tab);}
  bool accept=false;int prompts=0;
  EventHandler<CoreWebView2ScriptDialogOpeningEventArgs> dialog=(s,e)=>{
   Log7("35 dialog "+label+" "+e.Kind);if(e.Kind==CoreWebView2ScriptDialogKind.Beforeunload){prompts++;if(accept)e.Accept();}
  };
  c.Settings.AreDefaultScriptDialogsEnabled=false;c.ScriptDialogOpening+=dialog;
  try{
   await Visit("https://article.test/unsaved35.html");
   await Press35(c,34);await Task.Delay(120);
   Log7("35 form "+label+" "+c.DocumentTitle+" "+await c.ExecuteScriptAsync("typeof onbeforeunload"));
   bool active=await c.ExecuteScriptAsync("navigator.userActivation.hasBeenActive")=="true";
   Log7("35 activation "+label+" "+active);
   OK7(active&&c.DocumentTitle=="Activated","35 activated "+label);
   if(close){Close(tab);await Task.Delay(250);Log7("35 direct close "+label+" dialogs "+prompts);return;}
   await Press35(c,118);await Task.Delay(750);
   bool stayed=c.Source.EndsWith("unsaved35.html");Log7("35 cancel "+label+" "+prompts+" stayed "+stayed);
   OK7(stayed&&prompts==1,"35 beforeunload cancel "+label);if(stayed){accept=true;await Press35(c,118);await Task.Delay(850);OK7(prompts==2&&c.Source==site,"35 beforeunload leave "+label);}
  }finally{if(label=="split")End17();if(!tab.Closed){c.ScriptDialogOpening-=dialog;c.Settings.AreDefaultScriptDialogsEnabled=true;Close(tab);}}
 }
 async Task Verify35(){
  string dir=Path.Combine(root07,"Fixture"),site="https://article.test/story.html",form="https://article.test/form35.html";
  if(restart7){
   var profile=SwitchProfile("Вход35",false);
   var c=await profile.Visit(form);
   OK7(c.Profile.IsPasswordAutosaveEnabled&&c.DocumentTitle=="Login35","35 native opt in persists");
   await Task.Delay(500);
   Log7("35 autofill pseudo-class only "+await c.ExecuteScriptAsync("!!document.querySelector('input[type=password]:-webkit-autofill')"));
   await profile.SetPassword(false,false);await profile.SetPassword(false,true);
   OK7(!c.Profile.IsPasswordAutosaveEnabled,"35 synthetic profile disabled and clear");profile.w.Close();return;
  }
  File.WriteAllText(Path.Combine(dir,"unsaved35.html"),@"<!doctype html><meta charset=utf-8><title>Draft</title><style>body{margin:0}textarea,a{display:block;height:80px;width:100%;padding:0}</style><textarea></textarea><a href='/story.html'>Next</a><script>document.querySelector('textarea').onclick=e=>{if(!e.isTrusted)return;document.title='Activated';window.onbeforeunload=function(ev){ev.preventDefault();ev.returnValue='draft';return 'draft';};};</script>");
  File.WriteAllText(Path.Combine(dir,"form35.html"),@"<!doctype html><title>Login35</title><style>input,button{display:block;width:200px;height:38px;margin:0;padding:0;box-sizing:border-box}</style><form method=post action='/accepted35.html'><input name=user autocomplete=username><input name=pass type=password autocomplete=current-password><button>Login</button></form>");
  File.WriteAllText(Path.Combine(dir,"accepted35.html"),"<!doctype html><title>Accepted35</title>Fixture");
  var main=await Visit(site);
  Log7("35 runtime "+main.Environment.BrowserVersionString+" sdk "+typeof(CoreWebView2).Assembly.GetName().Version);
  Log7("35 close API "+String.Join(",",typeof(CoreWebView2).GetMethods().Where(m=>m.Name.IndexOf("Close",StringComparison.OrdinalIgnoreCase)>=0).Select(m=>m.Name)));
  OK7(main.Settings.AreDefaultScriptDialogsEnabled&&main.Settings.IsReputationCheckingRequired&&!main.Settings.IsWebMessageEnabled&&!main.Settings.AreHostObjectsAllowed,"35 guard defaults");
  OK7(await main.ExecuteScriptAsync("isSecureContext && CSS.supports('display','grid') && CSS.supports('container-type','inline-size') && CSS.supports('selector(:has(*))') && [1,2].at(-1)===2 && typeof structuredClone==='function' && !!crypto.subtle && typeof indexedDB==='object' && typeof WebAssembly==='object' && !!document.querySelector('article')")=="true","35 modern secure context css js");
  Log7("35 codecs "+await main.ExecuteScriptAsync("[document.createElement('video').canPlayType('video/webm; codecs=vp9'),document.createElement('audio').canPlayType('audio/ogg; codecs=opus'),typeof Translator].join(',')"));
  await main.ExecuteScriptAsync("if(typeof Translator==='function')Translator.availability({sourceLanguage:'en',targetLanguage:'ru'}).then(x=>window.result35=x).catch(()=>window.result35='error')");
  await Task.Delay(600);Log7("35 offline en ru "+await main.ExecuteScriptAsync("window.result35"));
  await main.ExecuteScriptAsync("const ctx35=new OfflineAudioContext(1,4410,44100);const osc35=ctx35.createOscillator();osc35.connect(ctx35.destination);osc35.start();ctx35.startRendering().then(buf=>window.wave35=buf.getChannelData(0).some(x=>x>0.3));");
  await Task.Delay(550);OK7(await main.ExecuteScriptAsync("window.wave35===true")=="true","35 Web Audio rendered offline");
  int n=tabs.Count;await main.ExecuteScriptAsync("window.open('https://article.test/story.html?popup')");await Task.Delay(200);OK7(tabs.Count==n,"35 no automatic popup tab");
  await NativeTest16(site);
  var z=SwitchProfile("Дополнения16",false);
  var box=z.New31(1);var work=await z.Visit(site);
  OK7(z.Scope35()==work&&!z.MainExtension35(work.Profile)&&!work.Profile.IsPasswordAutosaveEnabled,"35 container no install");
  z.NewTab();var normal=await z.Visit(site);
  OK7(z.Scope35()==normal&&z.MainExtension35(normal.Profile),"35 normal extension target");
  string fixture=Path.Combine(root07,"LocalAddon16");bool broad;z.access09=ExtensionReview16(File.ReadAllText(Path.Combine(fixture,"manifest.json")),out broad);
  bool denied=false;try{await z.Install08(work.Profile,fixture);}catch(InvalidOperationException){denied=true;}
  OK7(denied,"35 refused container installation");
  var ext=await z.Install08(normal.Profile,fixture);
  OK7(z.Summary35(ext.Id)==z.access09&&!(await work.Profile.GetBrowserExtensionsAsync()).Any(e=>e.Id==ext.Id),"35 isolated addon summary");
  await z.Toggle35(normal.Profile,ext,false,true);
  denied=false;try{await z.Toggle35(normal.Profile,ext,true,false);}catch(InvalidOperationException){denied=true;}
  OK7(denied&&!(await normal.Profile.GetBrowserExtensionsAsync()).Single(e=>e.Id==ext.Id).IsEnabled,"35 cancel leaves disabled");
  await z.Toggle35(normal.Profile,ext,true,true);await z.Remove08(ext);OK7(!z.Managed08(ext.Id),"35 remove addon");
  z.Preferences(7);await z.Shot("Extensions35");z.w.Close();
  await Probe35(site,"normal",false);await Probe35(site,"normal",true);await Probe35(site,"split",false);
  var hidden=NewWindow(true);try{await hidden.Probe35(site,"private",false);OK7(hidden.Scope35()==null,"35 private no addon");}finally{hidden.w.Close();}
  var profile35=SwitchProfile("Вход35",true);
  var login=await profile35.Visit(form);await profile35.SetPassword(true,false);
  OK7(login.Profile.IsPasswordAutosaveEnabled&&login.Source==form,"35 local form opt-in");
  await Press35(login,22);
  await login.CallDevToolsProtocolMethodAsync("Input.insertText","{\"text\":\"fiction35\"}");
  await Press35(login,59);
  await login.CallDevToolsProtocolMethodAsync("Input.insertText","{\"text\":\""+Guid.NewGuid().ToString("N")+"\"}");
  await Press35(login,101);await Task.Delay(1600);
  OK7(login.DocumentTitle=="Accepted35","35 local POST virtual HTTPS");profile35.w.Close();
  Preferences(4);await Shot("Passwords35");HidePrefs();
 }
}