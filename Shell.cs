// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
partial class Browser {
 bool game,priv,extra,restore,compact,economy,full,clock=true;
 int engine,panel=-1,theme;
 string wallpaper="";
 string[] engines={"https://duckduckgo.com/?q=","https://www.google.com/search?q=","https://www.bing.com/search?q=","https://yandex.ru/search/?text="};
 string[] providers={"DuckDuckGo","Google","Bing","Яндекс"};
 string[] themes={"Сумерки","Хвоя","Слива"};
 Stack<string> closed=new Stack<string>();
 List<CoreWebView2DownloadOperation> jobs=new List<CoreWebView2DownloadOperation>();
 DispatcherTimer timer=new DispatcherTimer();
 CoreWebView2 Core(Tab t){return t==null||t.Closed||t.View==null?null:t.View.CoreWebView2;}
 CoreWebView2CreationProperties Props(bool secret){
  var runtime=Path.Combine(folder,secret?"PrivateRuntime":"Profile");BetaIdentity41.CheckOverride();if(!test)BetaIdentity41.CheckProfile(runtime);var p=new CoreWebView2CreationProperties{UserDataFolder=runtime,AreBrowserExtensionsEnabled=false};
  if(secret){p.ProfileName="LumakiPrivate";p.IsInPrivateModeEnabled=true;}return p;
 }
 void InitShell(){
  string path=Path.Combine(folder,"settings03");
  if((File.Exists(path)||File.Exists(path+".previous"))&&(!test||audit!=null||uiTest||retest||stage7||mode06!=null)){
   var a=Load21(path);
   if(a.Length>=7){homeBar15=a.Length>12&&a[12]=="True";tabs15=a.Length<14||a[13]=="True";marks15=a.Length<15||a[14]=="True";past15=a.Length<16||a[15]=="True";book=a.Length<12||a[11]=="True";strict=a.Length>8&&a[8]=="True";rail=a.Length<10||a[9]=="True";if(a.Length>10){int.TryParse(a[10],out shade);shade=Math.Max(0,Math.Min(3,shade));}game=a.Length>=8&&a[7]=="True";
    int.TryParse(a[0],out engine);if(engine<0||engine>3)engine=0;
    int.TryParse(a[1],out theme);if(theme<0||theme>2)theme=0;
    compact=a[2]=="True";restore=a[3]=="True";economy=a[4]=="True";clock=a[5]=="True";wallpaper=a[6];
   }
  }
  if(priv){w.Title="LUMAKI Open Source Preview · InPrivate";Get<TextBlock>("Brand").Text="InPrivate";}
  foreach(var pair in "RailToggle:E700 Profiles07:E77B Back:E72B Next:E72A Refresh:E72C Home:E80F Go:E72A Add:E710 Menu:E700 Star:E734 Library:E8F1 Downloads:E896 Hub:E80A Favorites:E734 Journal:E81C Transfers:E896 Sessions:E8A7 Magnify:E721 Passwords:E8D7 Undo:E7A7 Shield:E72E Game:E7FC Settings:E713 Dismiss:E711".Split(' ')){
   var bits=pair.Split(':');var b=B(bits[0]);b.FontFamily=new FontFamily("Segoe MDL2 Assets");b.FontSize=16;
   b.Content=char.ConvertFromUtf32(Convert.ToInt32(bits[1],16));b.Width=36;b.Height=35;b.Padding=new Thickness(0);
   if(bits[0]!="Go")b.Background=Brushes.Transparent;
  }
  string[] ids={"Hub","Favorites","Journal","Sessions","Transfers","Settings"};
  for(int i=0;i<ids.Length;i++){int k=i;B(ids[i]).Click+=delegate{if(k==5&&audit==null)Preferences(0);else TogglePanel(k);};}
  B("Game").Click+=delegate{Mode10(!game);if(panel==5)ShowPanel(5);};
  B("OpenTabs12").Click+=delegate{TogglePanel(10);};B("Menu").Click+=delegate{MainMenu();};B("Library").Click+=delegate{TogglePanel(1);};
  B("Downloads").Click+=delegate{TogglePanel(4);};B("Dismiss").Click+=delegate{ShowPanel(-1);};
  B("Undo").Click+=delegate{Undo();};B("Magnify").Click+=delegate{Find();};
  B("Zoom").Click+=delegate{Zoom(0);};
  B("PrevHit").Click+=delegate{Search(-1);};B("NextHit").Click+=delegate{Search(1);};B("EndFind").Click+=delegate{EndFind();};
  Get<TextBox>("Term").KeyDown+=(s,e)=>{if(e.Key==Key.Enter){Search(Keyboard.Modifiers==ModifierKeys.Shift?-1:1);e.Handled=true;}};
  address.GotKeyboardFocus+=delegate{address.SelectAll();};
  var peer25=Peers25().FirstOrDefault(b=>b!=this);if(peer25!=null)strict=peer25.strict;
  InitLook10();Init20();LoadWall();Apply();
  Tune12();
 }
 void Apply(){
  StyleFrame();
  Get<Image>("Art").Effect=game||economy?null:new System.Windows.Media.Effects.DropShadowEffect{Color=Color.FromRgb(103,245,164),ShadowDepth=0,BlurRadius=14,Opacity=.8};
  B("Game").Foreground=game?Brushes.SpringGreen:Brushes.White;
  if(current!=null)Animate();
  var bg=new[]{"#101015","#101E1C","#211427"}[theme];var brush=(Brush)new BrushConverter().ConvertFromString(bg);
  Get<DockPanel>("Root").Background=brush;
  var grad=(RadialGradientBrush)start.Background.Clone();
  grad.GradientStops[0].Color=(Color)ColorConverter.ConvertFromString(new[]{"#261C30","#183E37","#422442"}[theme]);
  grad.GradientStops[1].Color=((SolidColorBrush)brush).Color;start.Background=grad;
  Get<TextBlock>("Clock").Text=clock?DateTime.Now.ToString("HH:mm   ·   d MMMM"):"";
  UpdateProvider();Get<TextBlock>("Hint").Text="Поиск "+Preferred31+" или адрес сайта";
  Get<DockPanel>("Toolbar").Margin=new Thickness(10,0,10,TabHeight30==26?2:TabHeight30==30?4:7);
  foreach(var child in Get<DockPanel>("Toolbar").Children.OfType<Button>())child.Height=TabHeight30+1;
  foreach(var t in tabs)if(t.Label!=null){t.Label.Height=t.X.Height=TabHeight30;}
  if(lookReady10){if(current!=null)Decorate10();QueueSave10();}
  if(!priv&&(!test||audit!=null||uiTest||retest||stage7||mode06!=null))try{Save21(Path.Combine(folder,"settings03"),new[]{engine.ToString(),theme.ToString(),compact.ToString(),restore.ToString(),economy.ToString(),clock.ToString(),wallpaper,game.ToString(),strict.ToString(),rail.ToString(),shade.ToString(),book.ToString(),homeBar15.ToString(),tabs15.ToString(),marks15.ToString(),past15.ToString()});}catch(IOException){}
 }
 string loaded20;void LoadWall(){loaded20=Paper20;
  var image=Get<Image>("Wallpaper");if(Paper20==""){image.Source=null;return;}
  try{image.Source=SeasonImage11(Paper20)??LocalImage10(Paper20);}catch(Exception){image.Source=null;wallpaper="";}
 }
 void WireTab(Tab t,Button x){
  t.Label.Background=x.Background=Brushes.Transparent;t.Label.Margin=x.Margin=new Thickness(0);
  t.X=x;x.Content="\uE711";x.FontFamily=new FontFamily("Segoe MDL2 Assets");x.FontSize=11;x.Width=25;x.Padding=new Thickness(0);
  x.Height=t.Label.Height=TabHeight30;t.Label.Padding=new Thickness(8,2,8,2);t.Label.FontSize=13;
  x.ToolTip="Закрыть (Ctrl+W)";
  var menu=Menu293();var pin=new MenuItem{Style=(Style)w.FindResource("Choice293"),Header="Закрепить"};menu.Items.Add(pin);
  pin.Click+=delegate{Pin(t);pin.Header=t.Pinned?"Открепить":"Закрепить";};
  var copy=new MenuItem{Style=(Style)w.FindResource("Choice293"),Header="Дублировать"};copy.Click+=delegate{Duplicate31(t);};menu.Items.Add(copy);
  var close=new MenuItem{Style=(Style)w.FindResource("Choice293"),Header="Закрыть"};close.Click+=delegate{Close(t);};menu.Items.Add(close);
  var pairAction=Choice("Открыть справа",()=>Start17(t));menu.Items.Add(pairAction);menu.Opened+=delegate{pairAction.IsEnabled=t!=current&&ready17(t)&&ready17(current);};GroupMenu(t,menu);menu.Items.Add(new Separator{Style=(Style)w.FindResource("Divider293")});MenuTab24(t,menu);PreviewAction30(t,menu);t.Label.ContextMenu=menu;menu.Opened+=delegate{pin.Header=t.Pinned?"Открепить":"Закрепить";};
  t.Head.MouseDown+=(s,e)=>{if(e.ChangedButton==MouseButton.Middle)Close(t);};
 }
 void Pin(Tab t){
  t.Group="";t.Pinned=!t.Pinned;if(t.Label!=null){t.Label.Width=t.Pinned?84:154;t.X.Visibility=t.Pinned?Visibility.Collapsed:Visibility.Visible;}
  tabs.Remove(t);int idx=tabs.Count(a=>a.Pinned);tabs.Insert(idx,t);
  BuildStrip();Update(t);
 }
 bool restorePending13;
 void ArmRestore13(){restorePending13=true;w.ContentRendered+=Restore;}
 void Restore(object s,EventArgs e){w.ContentRendered-=Restore;Reopen();restorePending13=false;}
 void Reopen(){RestoreSet();}
 void Undo(){if(closed.Count>0){NewTab();Open(closed.Pop());}}
 void Switch(Tab t){
  if(current!=null&&!current.Closed){current.Last=DateTime.Now;EndFind();}
  Resume14(t);
 }
 async void Sleep(Tab t){
  try{var c=Core(t);if(!CanSleep14(t,c)||c.IsSuspended)return;
  if(await c.TrySuspendAsync()&&!t.Closed&&Core(t)==c&&!CanSleep14(t,c))c.Resume();}catch(Exception){}
 }
 void State(Tab t){Shield08();
  bool busy=!t.Home&&t.Busy;
  var progress15=Get<ProgressBar>("Busy");progress15.IsIndeterminate=busy&&!game&&!economy&&Get<CheckBox>("Motion").IsChecked==true&&SystemParameters.ClientAreaAnimation;progress15.Visibility=busy?Visibility.Visible:Visibility.Collapsed;
  B("Refresh").Content=busy?"\uE711":"\uE72C";B("Refresh").ToolTip=busy?"Остановить":"Обновить (Ctrl+R)";
  B("Magnify").IsEnabled=!t.Home&&Core(t)!=null;B("Undo").IsEnabled=closed.Count>0;
  var scheme=Get<TextBlock>("Scheme");scheme.Text=t.Home?"\uE721":t.Url.StartsWith("https://")?"\uE774":"\uE7BA";
  scheme.ToolTip=t.Home?"Поиск":t.Url.StartsWith("https://")?"Адрес HTTPS":"Незащищённый адрес HTTP";
  Security12(t);double z=t.Home||t.View==null?1:t.View.ZoomFactor;B("Zoom").Visibility=Math.Abs(1-z)<.01?Visibility.Collapsed:Visibility.Visible;B("Zoom").Content=Math.Round(z*100)+"%";
 }
 static BitmapImage Icon29(Stream data){
  using(var mem=new MemoryStream()){
   byte[] buf=new byte[8192];int got;
   while((got=data.Read(buf,0,buf.Length))>0){if(mem.Length+got>1048576)return null;mem.Write(buf,0,got);}
   if(mem.Length<24)return null;
   var header=mem.GetBuffer();
   for(int k=16;k<=20;k+=4){
    int n=(header[k+2]<<8)+header[k+3];
    if(header[k]!=0||header[k+1]!=0||n==0||n>2048)return null;
   }
   mem.Position=0;
   var pic=new BitmapImage();pic.BeginInit();pic.CacheOption=BitmapCacheOption.OnLoad;pic.DecodePixelWidth=24;pic.StreamSource=mem;pic.EndInit();pic.Freeze();return pic;
  }
 }
 async void FetchIcon(Tab t,CoreWebView2 c){
  if(t.Fetching29){t.Again29=true;return;}t.Fetching29=true;
  try{
   var url=t.Url;var nav=t.Navigation14;
   using(var stream=await c.GetFaviconAsync(CoreWebView2FaviconImageFormat.Png)){
    if(!NavigationReady14(t,c)||url!=t.Url||nav!=t.Navigation14||stream==null)return;
    var pic=Icon29(stream);if(pic!=null){t.Icon=pic;Update(t);}
   }
  }catch(Exception){}
  finally{t.Fetching29=false;if(t.Again29){t.Again29=false;RetryIcon29(t);}}
 }
 void RetryIcon29(Tab t){w.Dispatcher.BeginInvoke(new Action(()=>{if(!t.Closed&&Core(t)!=null)FetchIcon(t,Core(t));}));}
 void WireWeb(Tab t,CoreWebView2 c){
  c.FaviconChanged+=delegate{if(!t.Closed)FetchIcon(t,c);};
  WireLinks24(t,c);t.View.ZoomFactor=defaultZoom/100.0;B("Zoom").ToolTip="Масштаб сайта в этом окне · сбросить (Ctrl+0)";
  t.View.ZoomFactorChanged+=delegate{if(!t.Closed&&current==t)State(t);};
  c.DownloadStarting+=(s,e)=>Request14(t,c,e);
  c.Find.MatchCountChanged+=delegate{if(Core(t)==c)Match15(t);};c.Find.ActiveMatchIndexChanged+=delegate{if(Core(t)==c)Match15(t);};
 }
 void Click(string id){if(B(id).IsEnabled)B(id).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
 WindowState previous;
 bool Keys(Key k,ModifierKeys m){if(Keys32(k,m))return true;if(k==Key.Escape&&panel==31&&draft30!=null){ShowPanel(-1);return true;}
  if(k==Key.F3&&(m==0||m==ModifierKeys.Shift)&&Page()){if(Get<UIElement>("SearchBar").IsVisible)Search(m==0?1:-1);else Find();return true;}
  if(Keys18(k,m))return true;if(Key17(k,m))return true;if(Keys15(k,m))return true;
  if(TileKey13(k,m))return true;
  if(k==Key.F12&&m==0&&Page()){Dev08();return true;}
  if(k==Key.F9&&m==0){ReadPage();return true;}
  if(k==Key.M&&m==ModifierKeys.Control){ToggleAudio();return true;}
  if(MenuKeys(k,m)||KeyTab12(k,m))return true;
  if(k==Key.F11){ShowLook10(false);
   full=!full;if(full){previous=w.WindowState;w.WindowState=WindowState.Normal;}
   System.Windows.Shell.WindowChrome.SetWindowChrome(w,full?null:chrome);
   w.ResizeMode=full?ResizeMode.NoResize:ResizeMode.CanResize;
   w.WindowStyle=full?WindowStyle.None:WindowStyle.SingleBorderWindow;
   w.WindowState=full?WindowState.Maximized:previous;
   foreach(var id in new[]{"Strip","Toolbar","Rail"})Get<UIElement>(id).Visibility=full?Visibility.Collapsed:Visibility.Visible;
   if(full)ShowPanel(-1);StyleFrame();Adjust16();Visibility15();return true;
  }
  if(k==Key.Escape){if(Showing10){ShowLook10(false);return true;}if(reader!=null){CloseReader();return true;}
   if(Get<UIElement>("SearchBar").IsVisible)EndFind();else if(panel>=0){ShowPanel(-1);address.Focus();}else if(full)Keys(Key.F11,0);else if(current.Busy&&Core(current)!=null)Core(current).Stop();else return false;return true;
  }
  if(k==Key.F5){Click("Refresh");return true;}
  if(m==ModifierKeys.Alt&&(k==Key.Left||k==Key.Right)){Click(k==Key.Left?"Back":"Next");return true;}
  if((m&ModifierKeys.Control)==0)return false;
  bool shift=(m&ModifierKeys.Shift)!=0;
  switch(k){
   case Key.T:if(shift)Undo();else NewTab();break;
   case Key.W:Close(current);break;
   case Key.L:if(full)Keys(Key.F11,0);address.Focus();address.SelectAll();break;
   case Key.R:Click("Refresh");break;
   case Key.F:Find();break;
   case Key.H:TogglePanel(2);break;
   case Key.J:TogglePanel(4);break;
   case Key.D:ToggleStar();break;
   case Key.Tab:Select(tabs[(tabs.IndexOf(current)+(shift?tabs.Count-1:1))%tabs.Count]);break;
   case Key.Add:case Key.OemPlus:Zoom(1);break;
   case Key.Subtract:case Key.OemMinus:Zoom(-1);break;
   case Key.D0:case Key.NumPad0:Zoom(0);break;
   default:return false;
  }return true;
 }

 string last="";
 void Find(){if(current.Home||Core(current)==null)return;bool fresh=!Get<UIElement>("SearchBar").IsVisible;Get<UIElement>("SearchBar").Visibility=Visibility.Visible;if(fresh)DelayFind15();var term=Get<TextBox>("Term");term.Focus();term.SelectAll();}
 void EndFind(){if(Get<UIElement>("SearchBar").Visibility!=Visibility.Visible)return;find15.Stop();findVersion15++;last="";if(Core(current)!=null)try{Core(current).Find.Stop();}catch(InvalidOperationException){}Get<UIElement>("SearchBar").Visibility=Visibility.Collapsed;Get<TextBlock>("Count").Text="";}
 async void Search(int step){
  try{await SearchAsync(step);}catch(Exception){last="";Get<TextBlock>("Count").Text="Поиск недоступен";}
 }
 StackPanel Items{get{return Get<StackPanel>("Items");}}
 void TogglePanel(int i){ShowPanel(panel==i?-1:i);}
 void Row(string name,Action act){
  var b=ActionButton(name,act);((TextBlock)b.Content).MaxWidth=218;b.HorizontalContentAlignment=HorizontalAlignment.Left;Items.Children.Add(b);
 }
 TextBlock Note(string text){
  var label=new TextBlock{Text=text,FontSize=13,Foreground=Brushes.LightGray,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(6,9,4,5)};
  Items.Children.Add(label);return label;
 }
 void Option(string name,bool value,Action act){Row((value?"✓  ":"○  ")+name,()=>{act();Apply();ShowPanel(5);});}
 bool Active(CoreWebView2DownloadOperation j){try{return j.State==CoreWebView2DownloadState.InProgress;}catch{return false;}}
 void ShowPanel(int i){if(i!=31)Cancel30();
  if(i>=0){ShowLook10(false);HidePrefs();}
  Stop28();StopWatch27();Stop19();refreshList15=null;panel=i;Adjust16();Items.Children.Clear();B("Profiles07").Background=i==8?Ink("#532A45"):Brushes.Transparent;
  var nav=new[]{"Hub","Favorites","Journal","Sessions","Transfers","Settings"};
  for(int j=0;j<nav.Length;j++)B(nav[j]).Background=i==j?new SolidColorBrush(Color.FromRgb(83,42,69)):Brushes.Transparent;cards12.Clear();Get<Border>("Side").Visibility=i<0?Visibility.Collapsed:Visibility.Visible;
  if(i<0)return;Get<ScrollViewer>("SideScroll").ScrollToTop();
  Fade(Get<Border>("Side"));
  if(i==34){Gestures32();return;}if(i==32){Boxes31();return;}if(i==33){SearchPanel31();return;}if(i==31){Edit30();return;}if(i==30){Manage26();return;}if(i==29)return;if(i==28){Privacy25Panel();return;}if(i==27){Support22();return;}if(i==26){Quick21();return;}if(i==25){Awake20();return;}if(i==22){Generator19();return;}if(i==23){Resource19();return;}if(i==24){DataPanel19();return;}if(i==19){Shelf18();return;}if(i==20){Screens18();return;}if(i==21){Shortcuts18();return;}if(i==16){Pick17();return;}if(i==17){Media17();return;}if(i==18){Windows17();return;}if(i==13){Desks16();return;}
  if(i==14){Buddy16();return;}
  if(i==15){Backup16();return;}
  if(i==12){SecurityPanel14();return;}
  if(i==11){About14();return;}
  if(i==10){if(!choosing28)OpenList12();return;}
  if(i==9){PinPanel11(null);return;}
  if(i==8){Profiles();return;}
  if(i==7){PermissionsPanel();return;}
  if(i==6){PrivacyPanel();return;}
  Get<TextBlock>("PanelTitle").Text=i==0?"Фурри-хаб":i<4?names[i]:i==4?"Загрузки":"Настройки";
  Get<Border>("Side").Background=Ink(new[]{"#1B1B26","#162925","#2E1B30"}[theme]);if(i<4){if(i==2&&!priv)WatchHistory27();Library09(i);}else if(i==4){
   Transfers12();
  }else{
   Row("Приватность и защита",()=>ShowPanel(6));
   Note("Поиск и запуск");
   Row("Поиск · "+Preferred31,()=>{ChooseEngine((engine+1)%4);ShowPanel(5);});
   if(!priv)Option("Возвращать вкладки",restore,()=>SetRestore17(!restore));
   Option("Сон через 5 минут",economy,()=>economy=!economy);
   Note("Внешний вид");
   Row("Тема · "+themes[theme],()=>{theme=(theme+1)%3;Apply();ShowPanel(5);});
   Row("Закладки · "+modes15[Mode15],()=>Change(()=>ModeBar15((Mode15+1)%3)));
   Option("Боковая панель",rail,()=>rail=!rail);
   Option("Игровой режим",game,()=>game=!game);
   Option("Компактный режим",compact,()=>compact=!compact);
   Option("Дата и время",clock,()=>clock=!clock);
   Option("Анимации",Get<CheckBox>("Motion").IsChecked==true,()=>{
    var m=Get<CheckBox>("Motion");m.IsChecked=m.IsChecked!=true;Animate();if(!priv)m.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
   });
   if(economy||game)Note("Движение приостановлено для экономии ресурсов.");
   Row("Выбрать обои…",()=>{var dlg=new Microsoft.Win32.OpenFileDialog{Filter="Изображения|*.jpg;*.jpeg;*.png;*.bmp"};if(dlg.ShowDialog(w)==true){wallpaper=dlg.FileName;LoadWall();Apply();ShowPanel(5);}});
   Row("Видимость обоев · "+alphas[shade]+"%",()=>{shade=(shade+1)%4;Apply();ShowPanel(5);});
   if(wallpaper!="")Row("Убрать обои",()=>{wallpaper="";LoadWall();Apply();ShowPanel(5);});
   Row("Сбросить оформление",ResetLook);
   Note("Данные и окна");
   if(!priv)Row("Окно InPrivate",()=>System.Diagnostics.Process.Start(AssemblyPath(),"--private"));
   else Note("История и вкладки не сохраняются. Скачанные файлы остаются на ПК.");
   Row("Очистить данные…",Clear);
   Row("На весь экран · F11",()=>Keys(Key.F11,0));
  }
 }
 string AssemblyPath(){return System.Reflection.Assembly.GetExecutingAssembly().Location;}
 void Job(CoreWebView2DownloadOperation j,int op){
  try{if(op==0)j.Pause();else if(op==1)j.Cancel();else if(CanContinue14(j))j.Resume();ShowPanel(4);}catch(Exception ex){MessageBox.Show(ex.Message);}
 }
 async void Clear(){
  if(MessageBox.Show(w,"Удалить cookies, кэш, данные сайтов, историю и прошлые вкладки этого профиля? Именованные контейнеры очищаются отдельно. Сайты могут завершить сеансы. Открытые страницы, пароли, закладки и сохранённые подборки останутся.","LUMAKI",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
  try{await Purge();MessageBox.Show(w,"Очистка завершена.");}catch(Exception ex){MessageBox.Show(ex.Message);}
 }
 async Task Purge(){using(priv?null:Begin26(false))await PurgeCore26();}
 async Task PurgeCore26(){
  var v=new WebView2{CreationProperties=Props(priv),Visibility=Visibility.Hidden};views.Children.Add(v);
  try{await v.EnsureCoreWebView2Async();BaseSafety14(v.CoreWebView2);await v.CoreWebView2.Profile.ClearBrowsingDataAsync(CoreWebView2BrowsingDataKinds.AllSite | CoreWebView2BrowsingDataKinds.DiskCache | CoreWebView2BrowsingDataKinds.BrowsingHistory | CoreWebView2BrowsingDataKinds.DownloadHistory);}
  finally{views.Children.Remove(v);v.Dispose();}
  foreach(var instance in windows.Where(b=>b.folder==folder&&b.priv==priv)){
   instance.zoom24.Clear();instance.Hide15();instance.index15=null;instance.RevokeAll40();instance.closed.Clear();foreach(var page in instance.tabs)page.SkipSave12=true;
   instance.jobs.RemoveAll(j=>{if(instance.Active(j))return false;instance.labels14.Remove(j);return true;});instance.notice14="";if(instance.panel==4)instance.ShowPanel(4);
  }
  if(!priv){Write17(new List<Set15>());RefreshRecent17();}for(int i=2;i<=3;i++){lists[i].Clear();Save(i);}
 }
 void Assert(bool ok,string msg){
  File.AppendAllText("test.log",msg+" "+(ok?"PASS":"FAIL")+"\n");if(!ok)throw new Exception(msg);
 }
 async Task Capture(CoreWebView2 c,int side=1,string output="LUMAKI-Web.png"){
  ShowPanel(side);await Task.Delay(450);
  using(var stream=new MemoryStream()){
   await c.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,stream);
   stream.Position=0;var im=new BitmapImage();im.BeginInit();im.StreamSource=stream;im.CacheOption=BitmapCacheOption.OnLoad;im.EndInit();
   var screen=new Image{Source=im,Stretch=Stretch.Fill};views.Children.Add(screen);w.UpdateLayout();
   Snapshot(output);views.Children.Remove(screen);
  }
  ShowPanel(-1);
 }
 async Task Scenarios(Tab t){
  extra=true;
  var c=Core(t);
  Keys(Key.OemPlus,ModifierKeys.Control);Assert(t.View.ZoomFactor>1,"zoom");Zoom(0);
  Pin(t);Assert(t.Pinned,"pin");Pin(t);
  Keys(Key.F,ModifierKeys.Control);Get<TextBox>("Term").Text=Keyword14;await SearchAsync(1);
  await Task.Delay(500);Assert(c.Find.MatchCount>0,"find");EndFind();
  engine=1;Assert(Resolve("a b").Contains("google.com"),"provider");engine=0;
  Click("Game");Assert(game&&Get<Image>("Art").Effect==null,"game");Click("Game");
  theme=1;compact=true;Apply();ShowPanel(5);ShowPanel(-1);theme=0;compact=false;Apply();
  var other=new WebView2{CreationProperties=Props(true)};views.Children.Add(other);
  try{
   await other.EnsureCoreWebView2Async();var secret=other.CoreWebView2;BaseSafety14(secret);
   var m=c.CookieManager;var name="LumakiTest";var uri="https://lumaki.invalid/";
   m.AddOrUpdateCookie(m.CreateCookie(name,"normal","lumaki.invalid","/"));
   secret.CookieManager.AddOrUpdateCookie(secret.CookieManager.CreateCookie(name,"private","lumaki.invalid","/"));
   var normal=await m.GetCookiesAsync(uri);var hidden=await secret.CookieManager.GetCookiesAsync(uri);
   Assert(secret.Profile.IsInPrivateModeEnabled&&!c.Profile.IsInPrivateModeEnabled&&normal.Single(q=>q.Name==name).Value=="normal"&&hidden.Single(q=>q.Name==name).Value=="private","isolated profiles");
   await secret.Profile.ClearBrowsingDataAsync();Assert((await secret.CookieManager.GetCookiesAsync(uri)).Count==0,"clear data");
  }finally{views.Children.Remove(other);other.Dispose();}
  NewTab();await Task.Delay(250);bool slept=await c.TrySuspendAsync();Select(t);Assert(!c.IsSuspended,"resume "+slept);
  var blank=tabs.Last();Close(blank);
  Keys(Key.F11,0);Keys(Key.F11,0);Assert(!full,"fullscreen");
  Keys(Key.T,ModifierKeys.Control);Keys(Key.Tab,ModifierKeys.Control);Assert(current==t,"tab switch");Close(tabs.Last());
  using(var sample14=new LocalFile()){
   Fixture14(sample14.url,true);c.Navigate(sample14.url);
   for(int i=0;i<250&&(jobs.Count==0||Active(jobs[0]));i++)await Task.Delay(130);
   ShowPanel(4);Assert(jobs.Count>0&&jobs[0].State==CoreWebView2DownloadState.Completed&&new FileInfo(jobs[0].ResultFilePath).Length==LocalFile.size,"download");ShowPanel(-1);
  }
  var saved=t.Url;NewTab();current.Url=saved;Keys(Key.W,ModifierKeys.Control);Keys(Key.T,ModifierKeys.Control|ModifierKeys.Shift);
  var restored=current;
  for(int k=0;k<80&&(Core(restored)==null||Core(restored).Source!=saved||restored.Busy);k++)await Task.Delay(150);
  Assert(Core(restored)!=null&&Core(restored).Source==saved,"reopen");Close(restored);Select(t);
 }
}