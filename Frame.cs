// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.Windows;
using System.Windows.Shell;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Input;
using System.Windows.Interop;
using System.Runtime.InteropServices;
using Microsoft.Web.WebView2.Core;
partial class Browser {
 WindowChrome chrome;
 bool book=true;
 bool strict,rail=true;
 int shade=1;
 int[] alphas={15,32,50,70};
 string tracking="Будет применено при открытии сайта";
 [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr hwnd,int attr,ref int value,int size);
 string offered;
 void Offer(string url){
  offered=url;Get<UIElement>("PopupBox").Visibility=url==null?Visibility.Collapsed:Visibility.Visible;
  var label=Get<TextBlock>("Destination");label.Text=url==null?"":"Запрос новой вкладки · "+new Uri(url).IdnHost;label.ToolTip=url;
 }
 // Keep the free grid column as native caption. Route middle and right presses only within the empty column.
 async System.Threading.Tasks.Task Middle291(){
  w.Width=1100;w.Height=650;await Idle29();
  await GapCheck291();
  w.Width=780;await Idle29();await GapCheck291();
  Layout16(true);await Idle29();await GapCheck291();Layout16(false);await Idle29();
  var b=NewWindow(true);
  try{await b.Idle29();int n=tabs.Count;await b.GapCheck291();OK7(tabs.Count==n&&b.priv,"291 separate private");}finally{b.w.Close();}
 }
 async System.Threading.Tasks.Task GapCheck291(){
  var gap=Get<Border>("TabGap291");var center=gap.TranslatePoint(new Point(gap.ActualWidth/2,gap.ActualHeight/2),w);
  OK7(gap.ActualWidth>2&&Hit(center.X,center.Y)==2&&w.InputHitTest(center)==gap,"291 caption "+gap.ActualWidth);
  var count=tabs.Count;var origin=current;int wc=windows.Count;bool secret=priv;var path=folder;
  var hwnd=new WindowInteropHelper(w).Handle;
  Action<Point> press=p=>{
   var screen=w.PointToScreen(p);
   var lp=new IntPtr(((int)screen.Y<<16)|((int)screen.X&65535));
   SendMessage(hwnd,0xA7,new IntPtr(2),lp);SendMessage(hwnd,0xA8,new IntPtr(2),lp);
  };
  foreach(FrameworkElement a in new FrameworkElement[]{B("Add"),B("MinWin"),B("MaxWin"),B("CloseWin"),B("Menu"),Get<StackPanel>("AddBox12")}){
   var p=a.TranslatePoint(new Point(a.ActualWidth/2,a.ActualHeight/2),w);press(p);
  }
  if(!vertical16)press(origin.Label.TranslatePoint(new Point(5,5),w));
  var wheel=new MouseWheelEventArgs(Mouse.PrimaryDevice,Environment.TickCount,120){RoutedEvent=Mouse.MouseWheelEvent};gap.RaiseEvent(wheel);
  await Idle29();OK7(count==tabs.Count&&origin==current&&!wheel.Handled,"291 excludes controls and wheel");
  press(center);await Idle29();
  OK7(tabs.Count==count+1&&current!=origin&&current.Home&&tabs.Last()==current&&windows.Count==wc&&priv==secret&&folder==path,"291 one new tab same window");
  var fresh=current;fresh.Head.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice,Environment.TickCount,MouseButton.Middle){RoutedEvent=Mouse.MouseDownEvent});
  await Idle29();OK7(tabs.Count==count&&origin==current,"291 middle closes tab");
  B("Add").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await Idle29();
  OK7(tabs.Count==count+1&&current.Home&&windows.Count==wc,"291 plus intact");Close(current);await Idle29();
 }
 ContextMenu Menu293(){
  var menu=new ContextMenu{Style=(Style)w.FindResource("Menu293")};
  menu.Resources[typeof(MenuItem)]=w.FindResource("Choice293");
  menu.Resources[typeof(Separator)]=w.FindResource("Divider293");
  menu.Resources[typeof(System.Windows.Controls.Primitives.ScrollBar)]=w.FindResource(typeof(System.Windows.Controls.Primitives.ScrollBar));
  Action paint=()=>{
   var bg=Ink(new[]{"#201F2B","#172C29","#302032"}[theme]);
   var line=Ink(new[]{"#494757","#416055","#664963"}[theme]);
   var key=((SolidColorBrush)Ink(Accent11)).Color;
   if(key.ScR*.2126+key.ScG*.7152+key.ScB*.0722<.29)key=Color.FromRgb(103,245,164);
   menu.Resources["Base293"]=menu.Background=bg;
   menu.Resources["Line293"]=menu.BorderBrush=line;
   menu.Resources["Key293"]=new SolidColorBrush(key);
   menu.Resources["Over293"]=new SolidColorBrush(Color.FromArgb(46,key.R,key.G,key.B));
   menu.MaxHeight=Math.Max(160,Math.Min(SystemParameters.WorkArea.Height-25,w.ActualHeight-30));
  };
  paint();menu.Opened+=delegate{paint();if(test)lastMenu293=menu;};
  return menu;
 }
 ContextMenu lastMenu293;
 void Snap293(FrameworkElement el,string name){
  el.UpdateLayout();var bmp=new System.Windows.Media.Imaging.RenderTargetBitmap((int)Math.Ceiling(el.ActualWidth),(int)Math.Ceiling(el.ActualHeight),96,96,PixelFormats.Pbgra32);
  bmp.Render(el);var enc=new System.Windows.Media.Imaging.PngBitmapEncoder();enc.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bmp));using(var fs=System.IO.File.Create(name+".png"))enc.Save(fs);
  byte[] corner=new byte[4];bmp.CopyPixels(new Int32Rect(0,0,1,1),corner,4,0);OK7(corner[3]<70,"293 transparent corner "+name);
 }
 async System.Threading.Tasks.Task Inspect293(){
  w.Width=750;w.Height=632;await Idle29();
  var t=current;var menu=t.Label.ContextMenu;
  for(int i=0;i<3;i++){
   theme=i;Apply();menu.PlacementTarget=t.Label;menu.IsOpen=true;await System.Threading.Tasks.Task.Delay(240);await Idle29();
   var close=menu.Items.OfType<MenuItem>().First(x=>x.Header.ToString()=="Закрыть");close.Focus();System.Windows.Input.FocusManager.SetFocusedElement(menu,close);await Idle29();
   OK7(menu.IsOpen&&close.Template.FindName("Plate293",close)!=null&&menu.Items.OfType<MenuItem>().Any(x=>!x.IsEnabled),"293 tab template and disabled");
   OK7(((UIElement)close.Template.FindName("Mark293",close)).Visibility==Visibility.Collapsed,"293 no gutter");
   Snap293(menu,"Tab293-"+i);
   if(i==0){
    var group=menu.Items.OfType<MenuItem>().First(x=>x.HasItems);group.Focus();group.IsSubmenuOpen=true;
    await System.Threading.Tasks.Task.Delay(320);await Idle29();
    var sub=(Border)group.Template.FindName("Sub293",group);
    OK7(sub.IsVisible&&sub.Background!=null&&group.Items.Count>=1,"293 group popup");
    Snap293(menu,"Parent293");Snap293(sub,"Sub293");group.IsSubmenuOpen=false;
   }
   menu.IsOpen=false;await System.Threading.Tasks.Task.Delay(230);
  }
  theme=0;Apply();
  var b=new Button();MarkMenu15(new Entry("Образец","https://article.test/"),b);var marks=b.ContextMenu;
  marks.PlacementTarget=B("Add");marks.IsOpen=true;await System.Threading.Tasks.Task.Delay(270);await Idle29();Snap293(marks,"Bookmark293");marks.IsOpen=false;await System.Threading.Tasks.Task.Delay(240);
  B("ProviderHome").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await System.Threading.Tasks.Task.Delay(250);await Idle29();
  var providers293=B("ProviderHome").ContextMenu;
  OK7(providers293!=null&&providers293.IsOpen&&providers293.Items.OfType<MenuItem>().Count(m=>m.IsChecked)==1,"293 engine check");
  Snap293(providers293,"Search293");providers293.IsOpen=false;await System.Threading.Tasks.Task.Delay(220);
  lists[2].Add(new Entry("2026-12-20 14:00   Studio","https://article.test/post"));ShowPanel(2);await Idle29();
  var row=Items.Children.OfType<StackPanel>().First().Children.OfType<DockPanel>().First();
  var more=row.Children.OfType<Button>().First(a=>a.ToolTip as string=="Действия");
  more.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await System.Threading.Tasks.Task.Delay(280);await Idle29();
  OK7(lastMenu293!=null&&lastMenu293.IsOpen,"293 journal");Snap293(lastMenu293,"History293");
  lastMenu293.IsOpen=false;ShowPanel(-1);await System.Threading.Tasks.Task.Delay(240);
 }
 ContextMenu stripMenu292;
 void ShowStrip292(Point? at){
  if(closing12||full||!w.IsVisible||!w.IsEnabled)return;
  if(stripMenu292!=null&&stripMenu292.IsOpen)return;
  var anchor=B("Add");
  var menu=Menu293();menu.PlacementTarget=at.HasValue?(UIElement)w:anchor;menu.StaysOpen=false;
  menu.Background=Ink(new[]{"#201F2B","#172C29","#302032"}[theme]);
  menu.BorderBrush=Ink(new[]{"#474456","#38574F","#60405F"}[theme]);
  menu.Placement=at.HasValue?System.Windows.Controls.Primitives.PlacementMode.RelativePoint:System.Windows.Controls.Primitives.PlacementMode.Bottom;
  if(at.HasValue){menu.HorizontalOffset=at.Value.X;menu.VerticalOffset=at.Value.Y;}
  System.Windows.Automation.AutomationProperties.SetName(menu,"Полоса вкладок");
  stripMenu292=menu;
  Action<string,string,string,Action> add=(label,glyph,hint,act)=>{
   var item=new MenuItem{Style=(Style)w.FindResource("Choice293"),Header=label,InputGestureText=hint,Icon=new TextBlock{Text=glyph,FontFamily=new FontFamily("Segoe MDL2 Assets"),FontSize=15,Foreground=Ink(theme==2?"#FF90C7":"#78EDAF")}};
   System.Windows.Automation.AutomationProperties.SetName(item,label);
   item.Click+=delegate{menu.IsOpen=false;if(stripMenu292==menu)stripMenu292=null;if(!closing12)act();};
   menu.Items.Add(item);
  };
  add("Вкладки и группы","\uE8A5","Ctrl+Shift+A",()=>B("OpenTabs12").RaiseEvent(new RoutedEventArgs(Button.ClickEvent)));
  add(vertical16?"Горизонтальные вкладки":"Вертикальные вкладки",vertical16?"\uE8FB":"\uE8A9","",()=>B("Layout16").RaiseEvent(new RoutedEventArgs(Button.ClickEvent)));
  if(!priv)add("Сохранённые подборки","\uE728","",()=>ShowPanel(30));
  menu.Closed+=delegate{if(stripMenu292==menu)stripMenu292=null;};
  menu.IsOpen=true;
  if(!at.HasValue)((MenuItem)menu.Items[0]).Focus();
 }
 void Connect292(Border gap){
  gap.MouseRightButtonUp+=(sender,e)=>{if(e.OriginalSource==gap){e.Handled=true;ShowStrip292(e.GetPosition(w));}};
  var add=B("Add");
  add.ToolTip="Новая вкладка (Ctrl+T) · Меню вкладок (Shift+F10)";
  add.PreviewKeyDown+=(s,e)=>{
   if(e.Key==Key.Apps||e.Key==Key.F10&&Keyboard.Modifiers==ModifierKeys.Shift){e.Handled=true;ShowStrip292(null);}
  };
  w.Closed+=delegate{if(stripMenu292!=null)stripMenu292.IsOpen=false;};
 }
 async System.Threading.Tasks.Task CheckStrip292(){
  w.Width=1120;w.Height=660;await Idle29();
  await CheckGap292(true);
  w.Width=745;await Idle29();await CheckGap292(false);
  for(int i=0;i<45;i++){var t=CreateTab12();t.Deferred=true;t.Url="https://article.test/story.html?"+i;t.SavedTitle15="Вкладка "+i;Update(t);}
  BuildStrip();await Idle29();await CheckGap292(false);
  var b=NewWindow(true);
  try{await b.Idle29();await b.CheckGap292(false);}finally{b.w.Close();}
 }
 async System.Threading.Tasks.Task CheckGap292(bool capture){
  var gap=Get<Border>("TabGap291");
  OK7(!B("Layout16").IsVisible&&!B("OpenTabs12").IsVisible&&B("Add").IsVisible&&gap.ActualWidth>5,"292 only plus");
  var hwnd=new WindowInteropHelper(w).Handle;int n=tabs.Count;
  Action<FrameworkElement> press=a=>{
   var p=a.PointToScreen(new Point(a.ActualWidth/2,a.ActualHeight/2));
   var arg=new IntPtr(((int)p.Y<<16)|((int)p.X&65535));
   SendMessage(hwnd,0xA4,new IntPtr(2),arg);SendMessage(hwnd,0xA5,new IntPtr(2),arg);
  };
  var other=current.Label.ContextMenu;
  foreach(var widget in new[]{current.Label,B("Add"),B("CloseWin")}){
   var center=widget.TranslatePoint(new Point(widget.ActualWidth/2,widget.ActualHeight/2),w);
   OK7(Hit(center.X,center.Y)!=2&&w.InputHitTest(center)!=gap,"292 widget not caption");
  }
  await Idle29();
  OK7((stripMenu292==null||!stripMenu292.IsOpen)&&other!=null&&other==current.Label.ContextMenu&&other.Items.Count>2,"292 excluded buttons and tab");
  Action<int> invoke=index=>((MenuItem)stripMenu292.Items[index]).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
  await System.Threading.Tasks.Task.Delay(230);press(gap);await Idle29();
  OK7(stripMenu292!=null&&stripMenu292.IsOpen&&stripMenu292.Items.Count==(priv?2:3),"292 context scope");
  if(capture){await Shot("Strip292");var el=stripMenu292;el.UpdateLayout();
   var bmp=new System.Windows.Media.Imaging.RenderTargetBitmap((int)Math.Ceiling(el.ActualWidth),(int)Math.Ceiling(el.ActualHeight),96,96,PixelFormats.Pbgra32);
   bmp.Render(el);var enc=new System.Windows.Media.Imaging.PngBitmapEncoder();enc.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bmp));using(var fs=System.IO.File.Create("Menu292.png"))enc.Save(fs);}
  invoke(0);await Idle29();Log7("292 panel "+panel+" closed "+(stripMenu292==null));OK7(panel==10&&stripMenu292==null,"292 search and groups");ShowPanel(-1);
  await System.Threading.Tasks.Task.Delay(230);press(gap);await Idle29();invoke(1);await Idle29();OK7(vertical16&&column16.IsVisible,"292 vertical");
  await System.Threading.Tasks.Task.Delay(230);press(gap);await Idle29();OK7(((MenuItem)stripMenu292.Items[1]).Header.ToString().StartsWith("Горизонтальные"),"292 reverse command");invoke(1);await Idle29();
  OK7(!vertical16&&tabs.Count==n,"292 horizontal without tab changes");
  if(!priv){await System.Threading.Tasks.Task.Delay(230);press(gap);await Idle29();invoke(2);await Idle29();OK7(panel==30,"292 saved sets");ShowPanel(-1);}
  Keys(Key.A,ModifierKeys.Control|ModifierKeys.Shift);OK7(panel==10,"292 shortcut");ShowPanel(-1);
  await System.Threading.Tasks.Task.Delay(230);ShowStrip292(null);await Idle29();OK7(stripMenu292!=null&&stripMenu292.IsOpen,"292 keyboard placement");stripMenu292.IsOpen=false;await System.Threading.Tasks.Task.Delay(245);await Idle29();
 }
 void WireGap291(){
  var gap=Get<Border>("TabGap291");
  Connect292(gap);gap.MouseDown+=(s,e)=>{
   if(e.ChangedButton!=MouseButton.Middle||e.OriginalSource!=gap||closing12||full)return;
   e.Handled=true;NewTab();
  };
  w.SourceInitialized+=delegate{
   var source=(HwndSource)PresentationSource.FromVisual(w);
   if(source==null)return;
   source.AddHook(GapMessage291);
   w.Closed+=delegate{if(!source.IsDisposed)source.RemoveHook(GapMessage291);};
  };
 }
 IntPtr GapMessage291(IntPtr hwnd,int message,IntPtr hit,IntPtr position,ref bool handled){
  const int middle=0x00A7,middleDouble=0x00A9,caption=2;
  bool right=message==0xA4||message==0xA5||message==0xA6;if((message!=middle&&message!=middleDouble&&!right)||hit.ToInt64()!=caption||closing12||full||!w.IsEnabled||(!right&&Mouse.Captured!=null))return IntPtr.Zero;
  var gap=Get<Border>("TabGap291");
  if(!gap.IsVisible||gap.ActualWidth<=0||!gap.IsEnabled)return IntPtr.Zero;
  long packed=position.ToInt64();
  var p=w.PointFromScreen(new Point(unchecked((short)packed),unchecked((short)(packed>>16))));
  if(w.InputHitTest(p)!=gap)return IntPtr.Zero;
  handled=true;if(right){if(message==0xA5)w.Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Input,new Action(()=>ShowStrip292(p)));return IntPtr.Zero;}
  w.Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Input,new Action(()=>{if(!closing12&&w.IsVisible&&w.IsEnabled)NewTab();}));
  return IntPtr.Zero;
 }
 void Frame(){
  B("Discard").Click+=delegate{Offer(null);};
  B("Accept").Click+=delegate{var url=offered;if(Web(url)){int box=current.Box;if(New31(box)!=null)Open(url);}};
  chrome=new WindowChrome{CaptionHeight=43,ResizeBorderThickness=new Thickness(6),GlassFrameThickness=new Thickness(1),CornerRadius=new CornerRadius(0),UseAeroCaptionButtons=false};
  WindowChrome.SetWindowChrome(w,chrome);WireGap291();
  w.SourceInitialized+=delegate{int yes=1;DwmSetWindowAttribute(new WindowInteropHelper(w).Handle,20,ref yes,4);RoundWindow();};
  var scroll=Get<ScrollViewer>("TabScroll");
  foreach(var element in new UIElement[]{scroll,Get<StackPanel>("AddBox12"),Get<StackPanel>("SystemButtons")})WindowChrome.SetIsHitTestVisibleInChrome(element,true);
  scroll.PreviewMouseWheel+=(s,e)=>{scroll.ScrollToHorizontalOffset(scroll.HorizontalOffset-e.Delta);e.Handled=true;};
  w.SizeChanged+=delegate{Arrange15();};
  foreach(var id in new[]{"MinWin","MaxWin","CloseWin"}){
   var b=B(id);b.FontFamily=new FontFamily("Segoe MDL2 Assets");b.FontSize=11;b.Padding=new Thickness(0);b.Margin=new Thickness(0,4,0,0);b.Width=46;b.Height=35;b.Background=Brushes.Transparent;
  }
  B("MinWin").Content="\uE921";B("CloseWin").Content="\uE8BB";
  B("CloseWin").MouseEnter+=delegate{B("CloseWin").Foreground=Brushes.LightPink;};
  B("CloseWin").MouseLeave+=delegate{B("CloseWin").Foreground=Brushes.White;};
  B("MinWin").Click+=delegate{SystemCommands.MinimizeWindow(w);};
  B("MaxWin").Click+=delegate{if(w.WindowState==WindowState.Maximized)SystemCommands.RestoreWindow(w);else SystemCommands.MaximizeWindow(w);};
  B("CloseWin").Click+=delegate{SystemCommands.CloseWindow(w);};
  B("Shield").Click+=delegate{TogglePanel(6);};
  w.StateChanged+=delegate{Bounds();};Bounds();
 }
 [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr hwnd,int attr,out int value,int size);
 int corner;
 void RoundWindow(){
  var h=new WindowInteropHelper(w).Handle;if(h==IntPtr.Zero)return;
  int choice=full||w.WindowState==WindowState.Maximized?1:2;
  if(DwmSetWindowAttribute(h,33,ref choice,4)==0)DwmGetWindowAttribute(h,33,out corner,4);
 }
 void Bounds(){
  RoundWindow();
  bool max=w.WindowState==WindowState.Maximized;
  Get<DockPanel>("Root").Margin=max&&!full?new Thickness(7):new Thickness(0);
  B("MaxWin").Content=max?"\uE923":"\uE922";B("MaxWin").ToolTip=max?"Восстановить":"Развернуть";
 }
 void StyleFrame(){
  Bar();
  Get<Grid>("Strip").Background=(Brush)new BrushConverter().ConvertFromString(new[]{"#49273E","#17443D","#402C55"}[theme]);
  Bounds();Get<Grid>("Strip").Height=TabHeight30+15;
  chrome.CaptionHeight=TabHeight30+9;Rows32();
  Get<UIElement>("Rail").Visibility=rail&&!full&&!quiet17?Visibility.Visible:Visibility.Collapsed;
  Get<Image>("Wallpaper").Opacity=alphas[shade]/100.0;
  B("Shield").Foreground=new SolidColorBrush(strict?Color.FromRgb(103,245,164):Color.FromRgb(226,220,241));
  var palette=new[]{"#1B1B26","#18322F","#321E39"};
  Get<Border>("Side").Background=(Brush)new BrushConverter().ConvertFromString(palette[theme]);
 }
 void Fade(UIElement part){
  if(!game&&!economy&&Get<CheckBox>("Motion").IsChecked==true&&SystemParameters.ClientAreaAnimation)
   part.BeginAnimation(UIElement.OpacityProperty,new DoubleAnimation(.78,1,TimeSpan.FromMilliseconds(135)){FillBehavior=FillBehavior.Stop});
 }
 void ResetLook(){
  ModeBar15(0);theme=0;compact=game=false;rail=clock=true;shade=1;wallpaper="";LoadWall();
  var m=Get<CheckBox>("Motion");m.IsChecked=SystemParameters.ClientAreaAnimation;
  if(!priv)m.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  Apply();ShowPanel(5);
 }
 void Track(CoreWebView2 c){
  if(c==null)return;
  try{
   var p=c.Profile;p.PreferredTrackingPreventionLevel=strict?CoreWebView2TrackingPreventionLevel.Strict:CoreWebView2TrackingPreventionLevel.Balanced;
   tracking="WebView2 · "+p.PreferredTrackingPreventionLevel;
  }catch(Exception){tracking="Уровень WebView2 не подтверждён";}
 }
 void Guard(Tab t,CoreWebView2 c){
  c.ServerCertificateErrorDetected+=(s,e)=>{e.Action=CoreWebView2ServerCertificateErrorAction.Cancel;};
  BaseSafety14(c);
  
  
  if(t.Box==0)ConfigurePassword(c);else{c.Profile.IsPasswordAutosaveEnabled=false;if(c.Profile.IsPasswordAutosaveEnabled)throw new InvalidOperationException();}c.Settings.IsGeneralAutofillEnabled=false;
  c.LaunchingExternalUriScheme+=(s,e)=>{e.Cancel=true;};
  TransportGuard40(t,c);
  c.FrameNavigationStarting+=(s,e)=>{if(!FrameTransport40(t,e.Uri))e.Cancel=true;};
  c.PermissionRequested+=(s,e)=>PermissionRequest40(t,c,e);
  Track(c);
 }
 int denied;
 void PrivacyPanel(){
  Get<TextBlock>("PanelTitle").Text="Приватность";
  AdsPanel08();Row("Данные и защита…",()=>ShowPanel(28));Note("Защита от отслеживания");
  Row(strict?"Строгая · сменить":"Сбалансированная · сменить",()=>{
   Strict25(!strict);Apply();ShowPanel(6);
  });
  Note(tracking);
  Note("Строгая защита может нарушить работу сайтов. После смены обновите страницу.");
  if(!priv)Row("Открыть InPrivate",()=>NewWindow(true));
  Note("InPrivate отделяет cookies и данные сайтов. Для завершения сеанса закройте все приватные окна. Загрузки остаются на диске.");
  Note("Сайты видят выходной IP и признаки устройства. WebView2 может отправлять диагностику Microsoft.");
  Row("Данные текущего сайта",()=>ShowPanel(24));Row("Разрешения сайтов",()=>ShowPanel(7));
  Row("Очистить историю",()=>{
   if(MessageBox.Show(w,"Очистить журнал переходов LUMAKI? Cookies, прошлые вкладки и сохранённые подборки останутся.","LUMAKI",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)==MessageBoxResult.Yes){ClearJournal26(null);}
  });
  Row("Очистить данные…",Clear);
  Row("Открыть настройки",()=>Preferences(3));
 }
}
partial class Browser{
 async System.Threading.Tasks.Task Access294(){
  await Palette294();
  var b=NewWindow(true);
  try{await b.Idle29();OK7(b.priv,"294 private");await b.Palette294();}finally{b.w.Close();}
 }
 async System.Threading.Tasks.Task Palette294(){
  Quiet17(false);ShowPanel(-1);ShowLook10(false);HidePrefs();
  if(!current.Home)Click("Add");
  if(!rail)Click("RailToggle");await Idle29();
  OK7(w.FindName("Customize10")==null&&B("Palette10").IsVisible&&System.Windows.Automation.AutomationProperties.GetName(B("Palette10"))=="Оформление","294 palette only "+priv);
  if(!priv)await Shot("Home294");
  var keep=current;query.Text="Draft";Click("Palette10");Press10("Темы");Press10("Слива");await Idle29();
  OK7(theme==2&&look10.IsVisible&&current==keep&&query.Text=="Draft","294 live theme "+priv);
  Press10("Стикеры");Press10("Без персонажей");await Idle29();
  OK7(!Visible12(0)&&!Visible12(1)&&!Background12,"294 clean "+priv);
  Press10("Свои слои");OK7(Visible12(0)&&Visible12(1),"294 restored "+priv);
  if(!priv)await Shot("Stickers294");
  Click("LookClose10");Click("RailToggle");await Idle29();
  OK7(!B("Palette10").IsVisible,"294 hidden "+priv);
  for(int i=0;i<2;i++){
   if(i==1)Quiet17(true);
   if(i==0)Click("Menu");else MenuKeys(System.Windows.Input.Key.F,System.Windows.Input.ModifierKeys.Alt);
   await Idle29();
   var row=commands.Children.OfType<Button>().Single(x=>Equals(x.Tag,"Оформление"));
   OK7(menu05.IsOpen&&row.IsEnabled&&row.Focusable,"294 menu "+priv+" "+i);
   row.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await Idle29();
   OK7(look10.IsVisible&&start.IsVisible&&current==keep,"294 preview "+priv+" "+i);
   Click("LookClose10");
  }
  Quiet17(false);Click("RailToggle");
 }
}