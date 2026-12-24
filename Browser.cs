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

partial class Browser {
 class Tab {public int Box;
  public string Group="",Pending="",SavedTitle15="";public bool Transferred;
  public StackPanel Head; public Border Capsule; public Button Label; public string Caption29="Новая вкладка"; public bool Fetching29,Again29;
  public WebView2 View;
  public string Committed40="",BlockedHttp40="",ApprovedHttp40="";
  public bool Starting14; public ulong Navigation14;public bool SkipSave12,Failed12,Deferred;public int Blocked;public string Pause23="";public bool Queued23;public string SoundOverride="";public bool ManualMute,Home=true, Closed, Busy, Pinned; public DateTime Last=DateTime.Now; public Button X; public BitmapImage Icon;
  public string Url="",Error="",Draft="";
 }
 List<Tab> tabs=new List<Tab>();
 Tab current;
 Window w;
 TextBox address,query;
 Grid views,start;
 bool test,verify;
 string folder=BetaIdentity41.Profile;
 T Get<T>(string key) where T:class {return (T)w.FindName(key);}
 Button B(string key){return Get<Button>(key);}
 static Stream Resource(string name){return Assembly.GetExecutingAssembly().GetManifestResourceStream(name);}
  [STAThread] static void Main(string[] args){
#if !QA38 && !QA40
   if(!ReleaseArgs40(args)){Environment.ExitCode=2;return;}
#endif
   if(!StandardUser40()){Environment.ExitCode=3;MessageBox.Show("В Security Edition запуск с повышенными правами запрещён. Запустите LUMAKI без прав администратора.","LUMAKI");return;}
   var app=new Application();
   var b=new Browser();
#if !QA38 && !QA40
   try{BetaIdentity41.CheckOverride();BetaIdentity41.CheckProfile(b.folder);}catch(Exception e){MessageBox.Show(e.Message,BetaIdentity41.Name);Environment.ExitCode=4;return;}
#endif
#if QA40
   if(args.Length==1&&args[0]=="--qa40"){b.securityTest40=true;args[0]="--stage7";}
#endif
   if(args.Length>0&&args[0]=="--app"){b.launch34=Arg34(args);if(b.launch34==null||b.FindApp34(b.launch34)==null)return;}
  if(args.Length==1&&args[0]=="--peer26"&&(File.Exists("Check26.flag")||File.Exists("Check27.flag"))){b.peer26=true;args[0]="--stage7";}
  if(args.Length==1){
   if(args[0]=="--local14"){b.offline14=true;args[0]="--test";}
   else if(args[0]=="--local-verify14"){b.offline14=true;args[0]="--verify";}
   else if(args[0]=="--local6"){b.offline14=true;args[0]="--stage6";}
   else if(args[0]=="--local-resume6"){b.offline14=true;args[0]="--resume6";}
  }
  b.mode06=args.Length==1&&(args[0]=="--stage6"||args[0]=="--resume6")?args[0]:null;
  if(args.Length>0&&args[0]=="--url"){if(!External33(args))return;b.initial=args[1];}
  b.uiTest=args.Length==1&&args[0]=="--ui-check";b.retest=args.Length==1&&args[0]=="--ui-restart";
  b.audit=args.Length==1&&new[]{"--audit","--audit-private","--audit-reopen","--audit-clear"}.Contains(args[0])?args[0]:null;
  b.priv=b.audit=="--audit-private"||b.audit=="--audit-reopen"||args.Length==1 && args[0]=="--private";b.verify=args.Length==1 && args[0]=="--verify";b.restart7=args.Length==1&&args[0]=="--restart7";b.stage7=b.restart7||args.Length==1&&args[0]=="--stage7";b.test=b.stage7||b.mode06!=null||b.uiTest||b.retest||b.audit!=null||b.verify||args.Length==1 && args[0]=="--test";
  try{
   CoreWebView2Environment.GetAvailableBrowserVersionString();
   b.Init(); app.Run(b.w);
  }catch(Exception e){
   if(b.test)File.WriteAllText("test.log",e.ToString());
   else if(e.Message==Busy26)MessageBox.Show(Busy26,"LUMAKI");else MessageBox.Show(e.Message,"LUMAKI · Проверьте Microsoft Edge WebView2 Runtime");
  }
 }
 static BitmapSource Picture28(string n,int h,int width){
  try{using(var s=Resource(n)){
   var b=new BitmapImage();b.BeginInit();b.CacheOption=BitmapCacheOption.OnLoad;
   if(h>0)b.DecodePixelHeight=h;else b.DecodePixelWidth=width;
   b.StreamSource=s;b.EndInit();b.Freeze();return b;
  }}catch{return null;}
 }
 static readonly Lazy<System.Threading.Tasks.Task<BitmapSource[]>> Art28=new Lazy<System.Threading.Tasks.Task<BitmapSource[]>>(
  ()=>System.Threading.Tasks.Task.Run(()=>new[]{Picture28("canonical-base.png",360,0),Picture28("Aki_shrug_v2.png",0,460)}));
 void Init(){try{InitCore26();}catch{Release26();throw;}}
 void InitCore26(){
  if(!test){BetaIdentity41.CheckOverride();BetaIdentity41.CheckProfile(folder);BetaIdentity41.CheckProfile(Path.Combine(folder,"Profile"));BetaIdentity41.CheckProfile(Path.Combine(folder,"PrivateRuntime"));}
  if(test&&!secondary)folder=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,stage7?"Isolated07":mode06!=null?"Tests06":(uiTest||retest)?"Check05C":audit==null?"TestData05":"Audit05");
  check36=stage7&&File.Exists("Check36.flag");fresh21=First36()||(!priv&&stage7&&File.Exists("Check21.flag")&&Fresh21(folder));Directory.CreateDirectory(folder);Join26();Recover16();if(root07==null)root07=folder;
  var artwork=Art28.Value;
  using(var s=Resource("Main.xaml"))w=(Window)XamlReader.Load(s);
  w.Width=Math.Min(1200,SystemParameters.WorkArea.Width*.92);
  w.Height=Math.Min(820,SystemParameters.WorkArea.Height*.92);
  address=Get<TextBox>("Address");query=Get<TextBox>("Query");
  views=Get<Grid>("Views");start=Get<Grid>("Start");
  var layers=artwork.GetAwaiter().GetResult();
  Get<Image>("Art").Source=layers[0];Get<Image>("Aki").Source=layers[1];Get<UIElement>("Fox").Visibility=Visibility.Collapsed;
  var motion=Get<CheckBox>("Motion");
  var pref=Path.Combine(folder,"motion-off");
  motion.IsChecked=SystemParameters.ClientAreaAnimation && !File.Exists(pref);
  motion.Click+=delegate{
   Animate();if(priv)return;
   try{if(motion.IsChecked==true)File.Delete(pref);else File.WriteAllText(pref,"off");}
   catch(IOException){MessageBox.Show("Не удалось сохранить настройку.");}
  };
  B("Add").Click+=delegate{NewTab();};
  B("Home").Click+=delegate{if(Page386(current)!=null){NewTab();return;}Forget30(current);current.Home=true;Select(current);};
  B("Back").Click+=delegate{if(current.Home){current.Home=false;Select(current);}else current.View.GoBack();};
  B("Next").Click+=delegate{current.View.GoForward();};
  B("Refresh").Click+=delegate{Refresh12();};
  B("Go").Click+=delegate{Open(address.Text);};
  B("Find").Click+=delegate{Open(query.Text);};
  Init25();Init15();InitFind15();InitRuntime12();Init08();InitHub();Frame();InitShell();Init05();Init07();Init16();Init17();Init18();Init29();Init30();Init31();Init32();
  query.TextChanged+=delegate{Get<TextBlock>("Hint").Visibility=query.Text.Length==0?Visibility.Visible:Visibility.Hidden;current.Draft=query.Text;};
  foreach(var box in new[]{address,query})box.KeyDown+=(s,e)=>{if(e.Key==Key.Enter){e.Handled=true;Open(((TextBox)s).Text);}};
  w.PreviewKeyDown+=(s,e)=>{e.Handled=Keys(e.Key==Key.System?e.SystemKey:e.Key,Keyboard.Modifiers);};
   w.Closed+=delegate{Stop19();SavePosition19();media40.Clear();foreach(var t in tabs)t.Closed=true;foreach(var t in tabs){FilterStop40(t);if(t.View!=null)t.View.Dispose();}};
  w.Closed+=delegate{Stop28();StopWatch27();Release26();};NewTab();Access21();InitUpdates38();Init386();
   if(secondary)return;
#if QA40
   if(securityTest40){extra=true;w.ContentRendered+=RunSecurity40;return;}
#endif
   #if QA38
  if(stage7&&File.Exists("Check38.flag")){w.ContentRendered+=Run38;return;}
#endif
  if(check36){w.ContentRendered+=Verify36;return;}if(stage7){extra=true;w.ContentRendered+=Test07;return;}
  if(launch34!=null){w.Loaded+=async delegate{await Launch34(launch34);};return;}if(initial!=null){w.Loaded+=delegate{Open(initial);};return;}
  if(mode06!=null){extra=true;if(restore)ArmRestore13();w.ContentRendered+=Test06;return;}
  if(uiTest||retest){extra=true;w.ContentRendered+=UiCheck;}else if(audit!=null){extra=true;w.ContentRendered+=Audit;}else if(test&&!secondary)w.ContentRendered+=RunTest;else if(!secondary&&restore&&!priv)ArmRestore13();
 }
 void Animate(){
  bool on=w.IsActive&&!prefs&&w.WindowState!=WindowState.Minimized&&Original12(1)&&!economy&&!game&&current.Home && Get<CheckBox>("Motion").IsChecked==true&&SystemParameters.ClientAreaAnimation;
  var a=new DoubleAnimation(0,-7,TimeSpan.FromSeconds(2.4)){AutoReverse=true,RepeatBehavior=RepeatBehavior.Forever};
  Get<Grid>("Lumo").RenderTransform.BeginAnimation(TranslateTransform.YProperty,on?a:null);
 }
 void NewTab(){Select(CreateTab12());}
 Tab CreateTab12(int box=0){
  var t=new Tab{Box=box};tabs.Add(t);
  if(tabs.Count<=24){Mount29(t);bar32.Children.Add(t.Capsule);}
  else dirty29=true;
  Arrange15();return t;
 }
 void Mount29(Tab t){
  if(t.Head!=null)return;
  t.Head=new StackPanel{Orientation=Orientation.Horizontal};t.Capsule=new Border{CornerRadius=new CornerRadius(10),Margin=new Thickness(2,0,2,0)};
  t.Label=new Button{Width=154};
  var close=new Button{Content="×",ToolTip="Закрыть вкладку"};
  close.Click+=delegate{Close(t);};t.Label.Click+=delegate{Select(t);};
  WireTab(t,close);t.Head.MouseEnter+=delegate{if(t.Label!=null)Fit15(t);};t.Head.MouseLeave+=delegate{if(t.Label!=null)Fit15(t);};close.IsKeyboardFocusedChanged+=delegate{if(t.Label!=null)Fit15(t);};
  t.Head.Children.Add(t.Label);t.Head.Children.Add(close);
  t.Capsule.Child=t.Head;
  t.X.Visibility=t.Pinned?Visibility.Collapsed:Visibility.Visible;
  Paint29(t,t.Caption29);
 }
 void Paint29(Tab t,string title){
  if(t.Label==null)return;
  if(t.Box!=0)t.Label.Foreground=Ink(accents31[t.Box]);t.Label.Content=new TextBlock{Text=(t.Pinned?"◆  ":"")+(t.Busy?"◌  ":"")+title,MaxWidth=t.Pinned?68:134,TextTrimming=TextTrimming.CharacterEllipsis};
  if(!t.Home&&!t.Busy&&t.Icon!=null){
   var label=(TextBlock)t.Label.Content;t.Label.Content=null;
   label.MaxWidth=t.Pinned?42:112;var line=new StackPanel{Orientation=Orientation.Horizontal};
   line.Children.Add(new Image{Source=t.Icon,Width=16,Height=16,Margin=new Thickness(0,0,6,0)});line.Children.Add(label);t.Label.Content=line;
  }
  Tip30(t,title);AutomationProperties15(t,title);Fit15(t);
 }
 void Close(Tab t){if(t.Closed||!tabs.Contains(t))return;
  if(paired17(t))End17();MediaChange17();if(t==pipOwner17)PipWatch18(null);if(t.Box==0&&!t.SkipSave12&&Web(t.Url))closed.Push(t.Url);
   Release386(t);Forget30(t);ForgetMedia40(t);int i=tabs.IndexOf(t);t.Closed=true;tabs.Remove(t);
  if(t.Capsule!=null)bar32.Children.Remove(t.Capsule);
  FilterStop40(t);if(t.View!=null){views.Children.Remove(t.View);t.View.Dispose();}
  BuildStrip();if(tabs.Count==0)NewTab();
  else if(current==t)Select(tabs[Math.Min(i,tabs.Count-1)]);
 }
 void Select(Tab t){if(t==null||t.Closed)return;if(left17!=null&&(!paired17(t)||t.Home))End17();if(panel==10&&!stay15)ShowPanel(-1);CloseReader();
  if(folded.Remove(t.Group))BuildStrip();HidePrefs();Offer(null);Hide15();Switch(t);if(current!=null&&current!=t&&current.X!=null)current.X.Opacity=.55;current=t;Select386(t);Indicator31(t);FocusStrip29(t);MediaChange17();RefreshList15();Visibility15();if(t.Deferred){t.Deferred=false;Open(t.Url);return;}
  foreach(var item in tabs){
   if(item.Capsule!=null)item.Capsule.Background=new SolidColorBrush(item==t?Color.FromRgb(31,30,42):Color.FromArgb(55,12,11,22));
   if(item.View!=null)item.View.Visibility=paired17(item)||item==t&&!t.Home?Visibility.Visible:Visibility.Collapsed;
  }
  if(left17!=null){Heading17(left17);Heading17(right17);}if(t.Home)Decorate10();else foreach(var candidate in tabs)if(candidate.Capsule!=null)Edge10(candidate.Capsule,19,candidate==t);
  start.Visibility=t.Home&&Page386(t)==null?Visibility.Visible:Visibility.Collapsed;
  query.Text=t.Draft;address.Text=t.Home?"":t.Url;Update(t);Animate();
  if(tabs.Count<=24)w.Dispatcher.BeginInvoke(new Action(()=>{if(current==t&&t.Head!=null)t.Head.BringIntoView();}));
  if(Page386(t)!=null){Page386(t).scroll.Focus();return;}if(t.Home){Fade(start);if(focusAddress)address.Focus();else query.Focus();}else if(t.View!=null)t.View.Focus();else address.Focus();
 }
 void Update(Tab t){
  if(t.Closed)return;
  var core=t.View==null?null:t.View.CoreWebView2;
  string title=t.Deferred?"○  "+(t.SavedTitle15!=""?t.SavedTitle15:new Uri(t.Url).Host):t.Home?"Новая вкладка":core==null?"Загрузка…":core.DocumentTitle;
  if(Page386(t)!=null)title=Page386(t).wizard?"Новый профиль":"Аккаунт LUMAKI";if(string.IsNullOrEmpty(title))title=t.Url;title=SingleLine12(title,256);
  title=Prefix31(t)+title;t.Caption29=title;Paint29(t,title);Heading17(t);RefreshList15();Queue16();
  if(t!=current)return;
  RefreshStar();State(t);PermissionStatus14();
  B("Back").IsEnabled=core!=null&&(t.Home||core.CanGoBack);
  B("Next").IsEnabled=!t.Home&&core!=null&&core.CanGoForward;
  B("Refresh").IsEnabled=!t.Home&&(core!=null||t.Failed12);
  var status=Get<TextBlock>("Status");status.Text=t.Error;status.ToolTip="Повторить попытку";
  status.Visibility=!t.Home&&t.Error!=""?Visibility.Visible:Visibility.Collapsed;WaitStatus14(t,status);
 }
 static bool Web(string s){
  Uri u;return !String.IsNullOrWhiteSpace(s)&&!s.Contains("\\")&&s==s.Trim()&&s.Length<=32768&&!s.Any(c=>Char.IsControl(c)||c>=0x202a&&c<=0x202e||c>=0x2066&&c<=0x2069)&&Uri.TryCreate(s,UriKind.Absolute,out u)&&(u.Scheme=="https"||u.Scheme=="http")&&u.Host!=""&&u.UserInfo=="";
 }
 string Resolve(string s){
  if(String.IsNullOrWhiteSpace(s)||s.StartsWith(@"\\")||s.StartsWith("//")||s.StartsWith("/")||s.Contains("\\")||s.Any(c=>Char.IsControl(c)||c>=0x202a&&c<=0x202e||c>=0x2066&&c<=0x2069))return null;
  if(Web(s))return new Uri(s).AbsoluteUri;if(s.StartsWith("!"))return Alias31(s);
  if(System.Text.RegularExpressions.Regex.IsMatch(s,@"^[a-zA-Z][a-zA-Z0-9+.-]*:")&&!System.Text.RegularExpressions.Regex.IsMatch(s,@"^(?:localhost|[a-zA-Z0-9.-]+\.[a-zA-Z]+):[0-9]{1,5}(/|$)",System.Text.RegularExpressions.RegexOptions.IgnoreCase))return null;
  if(!s.Contains(" ")&&!s.Contains("://")&&(s.Split('/')[0].Contains(".")||s.StartsWith("localhost"))&&Web("https://"+s))return "https://"+s;
  if(s.Contains("://")||Uri.IsWellFormedUriString(s,UriKind.Absolute))return null;
  return SearchUrl31(s);
 }
 async void Open(string input){
  string s=input.Trim();if(s.Length==0)return;
  string url=s.Length>16000?null:Resolve(s);
  if(url==null){MessageBox.Show(s.StartsWith("!")?"Неизвестная команда или нет запроса. Пример: !d еноты":"Введите HTTP(S)-адрес или поисковый запрос.");return;}
   if(Page386(current)!=null)NewTab();
   if(!Transport40(current,url)){BlockHttp40(current,url);ShowPanel(12);return;}
   HidePrefs();var t=current;t.Failed12=false;t.Home=false;t.Url=url;t.Error="";t.Draft="";t.Committed40="";
  if(t.View==null){
   t.View=new WebView2{CreationProperties=Props31(t.Box)};
   views.Children.Add(t.View);
  }
  Select(t);
  var opening14=t.View;
  try{
   var v=opening14;
   if(t.Starting14)return;
   if(v.Tag==null){
    t.Starting14=true;
    await v.EnsureCoreWebView2Async();await filtersReady12;
    if(t.Closed||t.View!=v)return;
    var c=v.CoreWebView2;
    if(v.Tag!=null)return;
    Check31(c,t.Box);if(c.Profile.IsInPrivateModeEnabled!=priv)throw new Exception("Неверный профиль WebView2");
    if(offline14)LocalPages14(c);
    if(stage7&&File.Exists("Check19.flag"))c.SetVirtualHostNameToFolderMapping("next.article.test",Path.Combine(root07,"Fixture"),CoreWebView2HostResourceAccessKind.Deny);if(stage7)c.SetVirtualHostNameToFolderMapping("article.test",Path.Combine(root07,"Fixture"),CoreWebView2HostResourceAccessKind.Deny);Guard(t,c);Filter08(t,c);WireWeb(t,c);Watch17(t,c);OnFailure12(t,c);
    c.Settings.AreHostObjectsAllowed=false;
    c.Settings.IsWebMessageEnabled=false;

    c.Settings.IsGeneralAutofillEnabled=false;
    c.NavigationStarting+=(o,e)=>{if(!NavigationReady14(t,c)){e.Cancel=true;return;}if(!BeginTransport40(t,e))return;Forget30(t);if(t==current)CloseReader();if(!e.IsRedirected)t.Blocked=0;t.Pending=e.Uri;if(Web(e.Uri))t.SkipSave12=false;t.Transferred=false;if(t==current)Offer(null);t.Busy=!e.Cancel;t.Error="";if(!e.Cancel)t.Icon=null;Update(t);};
    c.NewWindowRequested+=(o,e)=>{e.Handled=true;if(e.IsUserInitiated&&ActivePage21(t,c)&&Web(e.Uri))Offer(e.Uri);};
    c.SourceChanged+=delegate{if(!NavigationReady14(t,c))return;Forget30(t);bool editing15=t==current&&address.IsKeyboardFocused&&address.Text!=t.Url;t.Url=c.Source;if(t.Pause23!=""&&Site08(t.Url)!=t.Pause23)t.Pause23="";ApplyZoom24(t,c);ApplyAudio(t,c);if(t==current&&!t.Home&&!editing15)address.Text=t.Url;Update(t);};
    c.HistoryChanged+=delegate{Update(t);};
    c.DocumentTitleChanged+=delegate{if(NavigationReady14(t,c))Update(t);};
    c.NavigationCompleted+=(o,e)=>{
     if(!NavigationReady14(t,c)||e.NavigationId!=t.Navigation14)return;
      t.Busy=false;t.Committed40=e.IsSuccess&&Transport40(t,c.Source)&&t.BlockedHttp40==""?c.Source:"";
      if(!e.IsSuccess&&!(t.Transferred&&e.WebErrorStatus==CoreWebView2WebErrorStatus.ConnectionAborted)&&e.WebErrorStatus!=CoreWebView2WebErrorStatus.OperationCanceled)t.Error="Не удалось открыть страницу · "+e.WebErrorStatus;
     if(e.IsSuccess){ApplyZoom24(t,c);FetchIcon(t,c);HideAds11(t,c);}
     Update(t);
     if(t.Box==0&&!priv&&!t.SkipSave12&&e.IsSuccess&&Web(c.Source))Remember(c.Source,SingleLine12(c.DocumentTitle,256));
     if(test&&!extra)CheckPage(t,e);
    };
    v.Tag=true;t.Starting14=false;
   }
   if(v.Tag==null)throw new Exception("Защита WebView2 не настроена");
   if(v.CoreWebView2.Profile.IsInPrivateModeEnabled!=priv)throw new Exception("Неверный профиль WebView2");
   Check31(v.CoreWebView2,t.Box);v.CoreWebView2.Navigate(t.Url);
  }catch(Exception e){
   if(t.Closed||t.View!=opening14)return;
   t.Starting14=false;Fail12(t);
   if(test&&mode06==null&&audit==null)Finish(e.ToString());
  }
 }
 int stage;
 void RunTest(object sender,EventArgs args){
  w.ContentRendered-=RunTest;
  File.WriteAllText("test.log","Home loaded\n");
  if(verify){Verify();return;}
  lists[1].Clear();lists[2].Clear();
  Snapshot();
  SavePin(-1,Keyword14,First14);if(offline14)File.AppendAllText("test.log","LOCAL QA ONLY\n");
  var first=current;NewTab();Close(current);
  if(current!=first||!Resolve("тест а").StartsWith("https://duckduckgo.com/?q=%")||Resolve("file:///C:/")!=null){Finish("FAIL");return;}
  address.Text=offline14?First14:"www.nuget.org";
  B("Go").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
 }
 async void CheckPage(Tab t,CoreWebView2NavigationCompletedEventArgs e){
  try{
   var core=t.View.CoreWebView2;
   string heading=await core.ExecuteScriptAsync("document.body.innerText.toLowerCase().includes('"+Keyword14.ToLowerInvariant()+"')");
   File.AppendAllText("test.log",e.IsSuccess+" "+e.HttpStatusCode+" "+core.Source+" "+heading+" "+(e.IsSuccess?"OK":e.WebErrorStatus.ToString())+"\n");
   if(!e.IsSuccess||e.HttpStatusCode!=200||heading!="true"||new Uri(core.Source).Host!=new Uri(stage==0||stage==2?First14:Second14).Host){Finish("FAIL");return;}
   switch(stage++){
    case 0:ToggleStar();await Capture(core);Open(Second14);break;
    case 1:core.GoBack();break;
    case 2:core.GoForward();break;
    case 3:core.Reload();break;
    default:await Scenarios(t);B("Home").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));Finish(current.Home?"PASS":"FAIL");break;
   }
  }catch(Exception ex){Finish(ex.ToString());}
 }
 void Finish(string result){File.AppendAllText("test.log",result);w.Dispatcher.BeginInvoke(new Action(w.Close));}
}
