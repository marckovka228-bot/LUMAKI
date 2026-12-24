// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
partial class Browser{
 void Expect(bool ok,string item){File.AppendAllText("check05.log",item+" "+(ok?"PASS":"FAIL")+"\n");if(!ok)throw new Exception(item);}
 void Act05(string label){
  var border=Get<StackPanel>("Cards").Children.OfType<Border>().First(b=>((DockPanel)b.Child).Children.OfType<Button>().Any(btn=>(string)btn.Tag==label));
  ((DockPanel)border.Child).Children.OfType<Button>().First().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
 }
 async Task FormCheck(bool secret){
  var view=new WebView2{CreationProperties=Props(secret)};views.Children.Add(view);
  try{
   await view.EnsureCoreWebView2Async();var c=view.CoreWebView2;
   c.Settings.IsReputationCheckingRequired=true;c.Settings.AreHostObjectsAllowed=false;c.Settings.IsWebMessageEnabled=false;
   if(secret)c.Profile.IsPasswordAutosaveEnabled=false;else ConfigurePassword(c);
   Expect(c.Profile.IsInPrivateModeEnabled==secret&&c.Profile.IsPasswordAutosaveEnabled==!secret,secret?"InPrivate saving disabled":"native saving enabled");
   var root=Path.Combine(folder,"fixture");Directory.CreateDirectory(root);
   File.WriteAllText(Path.Combine(root,"login.html"),"<form action='ok.html' method='get'><input id='login' autocomplete='username' value='fixture@example.invalid'><input autofocus id='secret' type='password' autocomplete='current-password'><button type='submit'>Test</button></form>");
   File.WriteAllText(Path.Combine(root,"ok.html"),"<p>Local test complete</p>");
   c.SetVirtualHostNameToFolderMapping("fixture.test",root,CoreWebView2HostResourceAccessKind.Deny);
   c.Navigate("https://fixture.test/login.html");
   for(int i=0;i<80&&(c.Source!="https://fixture.test/login.html"||await c.ExecuteScriptAsync("document.readyState")!="\"complete\"");i++)await Task.Delay(80);
   Expect(c.Source=="https://fixture.test/login.html","local fixture");
   if(retest){
    var filled=await c.ExecuteScriptAsync("document.querySelector('input[type=password]').matches(':autofill')");
    File.AppendAllText("check05.log","native autofill detected "+filled+"\n");return;
   }
   var dummy=Guid.NewGuid().ToString("N")+"xA9";
   view.Focus();await c.ExecuteScriptAsync("document.getElementById('secret').focus()");
   await c.CallDevToolsProtocolMethodAsync("Input.insertText","{\"text\":\""+dummy+"\"}");
   await c.ExecuteScriptAsync("document.querySelector('button').click()");
   for(int i=0;i<65&&!c.Source.StartsWith("https://fixture.test/ok.html");i++)await Task.Delay(100);
   Expect(c.Source=="https://fixture.test/ok.html"||c.Source=="https://fixture.test/ok.html?","synthetic submit without field transmission");
   await Task.Delay(1200);
   foreach(var file in Directory.GetFiles(folder).Concat(Directory.GetFiles(Environment.CurrentDirectory,"*.log")).Concat(Directory.GetFiles(Environment.CurrentDirectory,"*.exe"))){
    var data=File.ReadAllBytes(file);
    if(System.Text.Encoding.UTF8.GetString(data).Contains(dummy)||System.Text.Encoding.Unicode.GetString(data).Contains(dummy))throw new Exception("unexpected test value");
   }
   Expect(true,"no test secret in app files");
  }finally{views.Children.Remove(view);view.Dispose();}
 }
 async void UiCheck(object sender,EventArgs args){
  w.ContentRendered-=UiCheck;
  try{
   await Task.Delay(350);File.AppendAllText("check05.log",retest?"restart\n":"start\n");
   if(retest){
    Expect(focusAddress&&theme==1&&savePasswords&&defaultZoom==125,"preferences after restart");
    await FormCheck(false);await SetPassword(false,true);await SetPassword(false,false);Expect(!savePasswords,"disable and clear fixture only");
   }else{
    Expect(!savePasswords,"initially disabled");
    Expect(corner==2&&Hit(w.ActualWidth*.59,19)==2&&Hit(1,100)==10,"DWM round and hit-test");
    Click("MaxWin");await Task.Delay(350);Expect(w.WindowState==WindowState.Maximized&&corner==1,"maximized square");
    Click("MaxWin");await Task.Delay(350);Expect(w.WindowState==WindowState.Normal&&corner==2,"restore round");
    Keys(Key.F11,0);await Task.Delay(300);Expect(full&&corner==1,"F11 square");Keys(Key.F11,0);await Task.Delay(300);Expect(!full&&corner==2,"exit F11 round");
    Click("Menu");await Task.Delay(400);Expect(menu05.IsOpen,"menu");MenuShot();
    commands.Children.OfType<Button>().First(b=>(string)b.Tag=="Настройки").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    for(int i=0;i<sections.Length;i++){
     ((Button)Get<StackPanel>("Cats").Children[i]).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));w.UpdateLayout();Expect(prefs&&category==i&&matches>0,"category "+i);
     if(i==2||i==4){await Task.Delay(180);Snapshot(i==2?"LUMAKI-05-Settings.png":"LUMAKI-05-Passwords.png");}
    }
    Get<TextBox>("Filter").Text="пароли";Expect(matches>=2,"filter passwords");Get<TextBox>("Filter").Text="zz-no-match";Expect(matches==0,"empty search");
    Preferences(0);Act05("Новая вкладка");Preferences(2);Act05("Тема оформления");Preferences(6);Act05("Масштаб новых страниц");Click("DonePrefs");
    Expect(!prefs&&focusAddress&&theme==1&&defaultZoom==125,"apply settings");
    lists[1].Clear();lists[1].Add(new Entry("Test & <site>","https://example.org/"));
    string path=Path.Combine(folder,"selected.html");Export(path);lists[1].Clear();File.AppendAllText(path,"<a href='file:///invalid'>X</a>");
    Expect(Import(path)==1&&Import(path)==0&&lists[1][0].Name=="Test & <site>","bookmark roundtrip");
    var other=NewWindow(false);await Task.Delay(380);Expect(other.w.IsVisible&&other.folder==folder&&other.lists[1].Count==1,"second window");other.w.Close();
    var pv=NewWindow(true);await Task.Delay(320);Expect(pv.priv&&!pv.savePasswords&&pv.lists[2].Count==0,"private window");pv.w.Close();
    await SetPassword(true,false);await FormCheck(false);await FormCheck(true);
    var c=await Visit("https://www.nuget.org/");
    Expect(c.Profile.IsPasswordAutosaveEnabled&&c.Settings.AreHostObjectsAllowed==false&&c.Settings.IsWebMessageEnabled==false,"profile and host policy");
    Zoom(1);Expect(current.View.ZoomFactor>1.25,"zoom controls");
    var pdf=Path.Combine(folder,"page.pdf");Expect(await c.PrintToPdfAsync(pdf)&&new FileInfo(pdf).Length>1024,"PDF");
   }
   File.AppendAllText("check05.log","END OK\n");
  }catch(Exception ex){File.AppendAllText("check05.log",ex.ToString()+"\n");}
  finally{if(menu05!=null)menu05.IsOpen=false;w.Close();}
 }
}
