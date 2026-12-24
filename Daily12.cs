// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
partial class Browser{
 async Task Daily12(string site){
  await Task.Delay(200);Log7("12 dpi "+VisualTreeHelper.GetDpi(w).PixelsPerInchX+" caption "+Hit(w.ActualWidth*.59,20)+" resize "+Hit(1,100)+" close "+Hit(w.ActualWidth-25,20));
  Click("MaxWin");await Task.Delay(450);OK7(w.WindowState==WindowState.Maximized,"12 maximized");await Shot("LUMAKI-12-Max");Click("MaxWin");await Task.Delay(450);OK7(w.WindowState==WindowState.Normal,"12 restored");
  Keys(Key.F11,0);OK7(full&&Get<Grid>("Strip").Visibility==Visibility.Collapsed,"12 fullscreen hides strip");Keys(Key.F11,0);
  var ctrl=ModifierKeys.Control;
  for(int i=0;i<sections.Length;i++){Preferences(i);OK7(prefs&&category==i,"12 category "+i);}
  Preferences(2);await Shot("LUMAKI-12-Settings");HidePrefs();Click("Palette10");Press10("Стикеры");double width=w.Width;w.Width=715;await Shot("LUMAKI-12-Narrow");w.Width=width;Click("LookClose10");
  Click("OpenTabs12");OK7(panel==10,"12 tab finder button");ShowPanel(-1);
  var one=current;NewTab();var two=current;NewTab();var three=current;
  Keys(Key.D1,ctrl);OK7(current==one,"12 Ctrl+1");Keys(Key.D9,ctrl);OK7(current==three,"12 Ctrl+9");
  Keys(Key.PageUp,ctrl|ModifierKeys.Shift);OK7(tabs[1]==three,"12 keyboard reorder");
  DropTab12(three,"",two,true);OK7(tabs.Last()==three,"12 drop after");
  MoveGroup(two,"Студия");DropTab12(three,"Студия",two,false);OK7(three.Group=="Студия"&&tabs[1]==three,"12 move to group before");
  Keys(Key.A,ctrl|ModifierKeys.Shift);OK7(panel==10,"12 tab search keyboard");
  var searchField=Items.Children.OfType<Border>().Select(b=>b.Child).OfType<TextBox>().First();searchField.Text="Студия";
  OK7(Items.Children.OfType<StackPanel>().First().Children.Count==2,"12 tab group match");await Shot("LUMAKI-12-TabSearch");
  ShowPanel(-1);Close(three);Close(two);Select(one);
  Keys(Key.L,ctrl);OK7(address.IsKeyboardFocusWithin||address.IsFocused,"12 address focus");
  string[] forbidden={"javascript:alert(1)","file:///test","https://user:pass@example.org","ms-settings:privacy","mailto:nobody@example.org","data:text/plain,example","\\\\host\\share\\file","C:\\Local\\demo.txt"};
  OK7(forbidden.All(x=>Resolve(x)==null),"12 reject protocols and paths");
  OK7(SafeTarget12(@"C:\Downloads\demo.png")&&!SafeTarget12(@"C:\Downloads\demo:stream")&&!SafeTarget12(@"\\server\share\test.zip")&&!SafeTarget12("C:\\Test\\f\u202Etxt.exe"),"12 safe download names");
  var quick13=Get<WrapPanel>("Pins");var entry13=lists[0][0];w.Activate();w.UpdateLayout();
  ((Button)quick13.Children[0]).Focus();
  OK7(Keys(Key.Right,ModifierKeys.Alt)&&lists[0][1]==entry13&&quick13.Children[1].IsKeyboardFocusWithin,"13 move tile and follow focus");
  OK7(Keys(Key.Left,ModifierKeys.Alt)&&lists[0][0]==entry13&&Keys(Key.Left,ModifierKeys.Alt)&&lists[0][0]==entry13,"13 reverse tile and edge guard");
  OK7(Domain09("a-1.example")&&!Domain09("a..example")&&!Domain09("x-.example")&&!Domain09(new string('a',64)+".org")&&!Domain09("1.2.3.4"),"13 DNS labels");
  var c=await Visit(site);
  OK7(!c.Settings.AreHostObjectsAllowed&&!c.Settings.IsWebMessageEnabled&&c.Profile.IsInPrivateModeEnabled==false,"12 host bridge disabled");
  OK7(Get<TextBlock>("Scheme").ToolTip.ToString().Contains("HTTPS"),"12 committed HTTPS");address.Text="https://other.invalid";OK7(!Get<TextBlock>("Scheme").ToolTip.ToString().Contains("HTTPS"),"12 typed address neutral");address.Text=site;
  OK7(!Allowed(site,site,CoreWebView2PermissionKind.Camera)&&!Allowed(site,site,CoreWebView2PermissionKind.Microphone)&&!Allowed(site,site,CoreWebView2PermissionKind.Geolocation)&&!Allowed(site,site,CoreWebView2PermissionKind.Notifications),"12 four default denies");
  var t=current;Keys(Key.D,ctrl);OK7(lists[1].Any(a=>a.Url==site),"12 bookmark shortcut");
  Keys(Key.H,ctrl);OK7(panel==2,"12 journal shortcut");await Capture(c,2,"LUMAKI-12-Journal.png");
  Keys(Key.J,ctrl);OK7(panel==4,"12 downloads shortcut");ShowPanel(-1);
  Keys(Key.F,ctrl);OK7(Get<UIElement>("SearchBar").IsVisible,"12 find shortcut");EndFind();
  await c.ExecuteScriptAsync("localStorage.setItem('lumaki12','synthetic');document.cookie='l12=synthetic;path=/';");
  OK7(await c.ExecuteScriptAsync("localStorage.lumaki12==='synthetic'&&document.cookie.includes('l12=synthetic')")=="true","12 fixture cookies and storage");
  var secret=NewWindow(true);var sc=await secret.Visit(site);
  OK7(sc.Profile.IsInPrivateModeEnabled&&!sc.Profile.IsPasswordAutosaveEnabled&&await sc.ExecuteScriptAsync("!localStorage.lumaki12&&!document.cookie.includes('l12=synthetic')")=="true"&&secret.lists[2].Count==0&&!secret.extensions08,"12 private separation");
  secret.w.Close();await Task.Delay(250);
  Click("Menu");await Task.Delay(250);OK7(menu05.IsOpen,"12 menu");menu05.IsOpen=false;
  Fail12(t);OK7(Core(t)==null&&B("Refresh").IsEnabled&&t.Error!="","12 simulated failure detached");
  Click("Refresh");for(int n=0;n<170&&(Core(t)==null||Core(t).Source!=site||t.Busy);n++)await Task.Delay(100);
  c=Core(t);OK7(c!=null&&c.Source==site&&t.Error==""&&!c.Settings.IsWebMessageEnabled,"12 explicit retry protected");
  await Purge();OK7(await c.ExecuteScriptAsync("!localStorage.lumaki12&&!document.cookie.includes('l12=synthetic')")=="true"&&lists[2].Count==0&&lists[3].Count==0&&t.SkipSave12,"12 purge markers and no session rebound");
  Keys(Key.T,ctrl);OK7(current.Home&&tabs.Count==2,"12 new tab");Keys(Key.Tab,ctrl);OK7(t==current,"12 cycle");
  Click("Home");ShowPanel(1);await Shot("LUMAKI-12-Bookmarks");ShowPanel(-1);
 }
}
