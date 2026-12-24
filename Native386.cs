// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Automation;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
partial class Browser {
 sealed class Surface386:Grid{
  internal Action signout;internal string warning390="";internal Tab tab;internal Action close;internal event EventHandler Closed;
  internal bool dead;internal bool wizard;internal string account="",syncStatus="Обмен выключен";
  internal Action reflow;internal StackPanel nav;internal Grid columns;internal bool busy;internal StackPanel body;internal ScrollViewer scroll;internal Border card;
  internal void Close(){if(!dead)close();}
  internal void ClearInputs(){
   foreach(var x in body.Children.OfType<PasswordBox>())x.Clear();
   foreach(var x in body.Children.OfType<TextBox>())x.Clear();
   foreach(var x in body.Children.OfType<Image>())x.Source=null;
  }
  internal void End(){
   if(dead)return;dead=true;ClearInputs();
   if(Closed!=null)Closed(this,EventArgs.Empty);
   signout=null;Closed=null;reflow=null;body.Children.Clear();Children.Clear();account="";close=null;
  }
 }
 Surface386 account386,setup386;
 Surface386 Page386(Tab tab){return tab==null?null:account386!=null&&account386.tab==tab?account386:setup386!=null&&setup386.tab==tab?setup386:null;}
 void Release386(Tab t){
  var page=Page386(t);if(page==null)return;
  if(page==account386)account386=null;else setup386=null;
  views.Children.Remove(page);page.End();if(!page.wizard&&!Active390())Avatar386(null);
 }
 void Select386(Tab t){
  foreach(var page in new[]{account386,setup386})if(page!=null)page.Visibility=page.tab==t?Visibility.Visible:Visibility.Collapsed;
  if(Page386(t)!=null){start.Visibility=Visibility.Collapsed;views.Visibility=Visibility.Visible;}
 }
 void Init386(){
  B("Account386").Click+=delegate{Menu386();};
  #if QA38
   w.ContentRendered+=delegate{if(!test&&!priv)Start390();};
#endif
   w.Closed+=delegate{closed390=true;if(checking390!=null)checking390.Dispose();if(account386!=null)Release386(account386.tab);if(setup386!=null)Release386(setup386.tab);};
 }
 static bool Day386(int mode){
  if(mode==2)return true;if(mode!=1)return false;
  try{return Convert.ToInt32(Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize","AppsUseLightTheme",0))==1;}catch{return false;}
 }
 int Mode386(){
  try{string path=Path.Combine(folder,"account-theme386");if(!priv&&File.Exists(path)&&PlainFile16(path)&&new FileInfo(path).Length<20){int n;if(int.TryParse(File.ReadAllText(path),out n)&&n>=0&&n<=2)return n;}}catch{}return 0;
 }
 Browser Owner386(){
  return windows.FirstOrDefault(x=>!x.priv&&x.folder==folder&&x.account386!=null&&!x.account386.dead);
 }
 void Menu386(){
  var menu=Menu293();var owner=Owner386();var page=priv||owner==null?null:owner.account386;
  bool cached=page==null&&Active390();bool active=cached||page!=null&&page.account!="";if(!active&&page==null)Avatar386(null);
  Action<string,Action> add=(name,run)=>{
   var item=new MenuItem{Header=name,IsEnabled=run!=null};if(run!=null)item.Click+=delegate{run();};menu.Items.Add(item);
  };
  add(priv?"Приватное окно":SingleLine12(identity,30)+"   ·   "+(active?"Вход выполнен":"Локальный профиль"),null);
  if(!priv){
   if(active)add(SingleLine12(cached?address390:page.account,42),null);
   add(page==null?(checking390!=null?"Проверяем сеанс…":message390??"Синхронизация не активна"):page.syncStatus,null);
   menu.Items.Add(new Separator());
   add(active?"Открыть аккаунт":page==null?(Stored390()?"Восстановить сеанс":"Войти"):"Вернуться к входу",OpenCloud381);
   if(active||Stored390())add("Выйти из аккаунта",()=>{if(page!=null){if(!page.dead)page.signout();}else Forget390();});
   menu.Items.Add(new Separator());
   add("Создать профиль",NewProfile386);add("Управление профилями",()=>{HidePrefs();ShowPanel(8);});
  }else add("Вход доступен в обычном окне",null);
  menu.PlacementTarget=B("Account386");menu.Placement=PlacementMode.Bottom;menu.IsOpen=true;
 }
 Surface386 Create386(bool wizard){
  End17();HidePrefs();ShowPanel(-1);ShowLook10(false);
  var t=CreateTab12();t.Home=true;t.SkipSave12=true;
  var p=new Surface386{tab=t,wizard=wizard,close=()=>Close(t)};
  if(wizard)setup386=p;else account386=p;
  p.nav=new StackPanel{Margin=new Thickness(14,22,0,14),Visibility=Visibility.Collapsed};p.columns=new Grid();p.columns.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});p.columns.ColumnDefinitions.Add(new ColumnDefinition());p.columns.Children.Add(p.nav);p.body=new StackPanel{Margin=new Thickness(28,22,28,24)};
  Grid.SetColumn(p.body,1);p.columns.Children.Add(p.body);
  p.card=new Border{MaxWidth=464,Margin=new Thickness(16,24,16,24),CornerRadius=new CornerRadius(22),BorderThickness=new Thickness(1),Child=p.columns,VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Stretch};
  var wrap=new Grid();wrap.Children.Add(p.card);
  p.scroll=new ScrollViewer{Content=wrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,HorizontalContentAlignment=HorizontalAlignment.Stretch,VerticalContentAlignment=VerticalAlignment.Stretch};
  p.scroll.SizeChanged+=delegate{wrap.MinHeight=Math.Max(0,p.scroll.ActualHeight-4);};
  p.SizeChanged+=delegate{if(p.reflow!=null)p.reflow();};p.Children.Add(p.scroll);views.Children.Add(p);Select(t);return p;
 }
 string[] Tints386={"#FF84BF","#67F5A4","#BA9AFF","#75CEFF"};
 void Head386(Surface386 p,string label,bool light,string accent){
  if(p.dead)throw new ObjectDisposedException("page");
  p.reflow=null;if(p.body.Children.Contains(p.nav)){p.body.Children.Remove(p.nav);p.columns.Children.Add(p.nav);}p.ClearInputs();p.body.Children.Clear();p.nav.Children.Clear();p.nav.Visibility=Visibility.Collapsed;p.card.MaxWidth=464;p.scroll.ScrollToTop();
  var baseColor=(Color)ColorConverter.ConvertFromString(light?"#F3F5FA":"#101015");
  var tint=(Color)ColorConverter.ConvertFromString(accent);
  var bg=new LinearGradientBrush(baseColor,baseColor,35);
  bg.GradientStops.Add(new GradientStop(Color.FromRgb((byte)((baseColor.R*8+tint.R)/9),(byte)((baseColor.G*8+tint.G)/9),(byte)((baseColor.B*8+tint.B)/9)),.35));
  p.Background=bg;p.card.Background=Ink(light?"#FFFFFF":"#1B1C26");p.card.BorderBrush=Ink(light?"#CCD1DF":"#393846");
  var brand=Text("🦝   L U M A K I",16,light?"#62426A":accent);brand.HorizontalAlignment=HorizontalAlignment.Center;brand.Margin=new Thickness(0,0,0,12);p.body.Children.Add(brand);
  var heading=Text(label,24,light?"#161621":"#FAF8FF");heading.TextWrapping=TextWrapping.Wrap;heading.FontWeight=FontWeights.SemiBold;heading.HorizontalAlignment=HorizontalAlignment.Center;heading.Margin=new Thickness(0,0,0,6);p.body.Children.Add(heading);
 }
 void OpenCloud381(){
#if !QA38
  if(!priv)MessageBox.Show(w,"Облачные аккаунты не настроены в открытой тестовой сборке. Локальные профили доступны.",BetaIdentity41.Name);
  return;
#else
  if(priv)return;
  if(checking390!=null){open390=true;return;}var existing=Owner386();
  if(existing!=null){
   if(existing.w.WindowState==WindowState.Minimized)existing.w.WindowState=WindowState.Normal;
   existing.w.Activate();existing.ShowPanel(-1);existing.Select(existing.account386.tab);return;
  }
  FileStream gate=null;Surface386 p=null;
  try{
   Real38(folder);string path=Path.Combine(folder,"cloud381.lock");if(File.Exists(path))Real38(path);
   gate=File.Open(path,FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
   p=Create386(false);p.Closed+=delegate{gate.Dispose();};ShowCloud381(p);
  }catch{
   if(p!=null)p.Close();if(gate!=null)gate.Dispose();
   if(!test)MessageBox.Show(w,"Закройте страницу аккаунта в другом окне профиля или проверьте доступ к папке.","LUMAKI");
  }
#endif
 }
 void NewProfile386(){
  if(priv)return;if(setup386!=null){Select(setup386.tab);return;}
  var p=Create386(true);int mode=Mode386(),tone=1;string name="";
  Action draw=null;
  draw=()=>{
   bool light=Day386(mode);var ink=light?"#353347":"#E2DFEA";var stack=p.body;
   Head386(p,"Новый профиль",light,Tints386[tone]);
   Action<string> label=s=>{var v=Text(s,14,ink);v.Margin=new Thickness(0,12,0,6);v.TextWrapping=TextWrapping.Wrap;stack.Children.Add(v);};
   label("Отдельное окно со своими закладками, историей и настройками. Регистрация не требуется.");
   label("Имя профиля");
   var input=new TextBox{Text=name,MaxLength=48,Padding=new Thickness(10),Background=Ink("#292A39"),Foreground=Brushes.White,CaretBrush=Brushes.White};
   AutomationProperties.SetName(input,"Имя профиля");stack.Children.Add(input);
   label("Стиль страниц профиля и аккаунта");
   var options=new WrapPanel();stack.Children.Add(options);
   for(int i=0;i<3;i++){int j=i;var pick=Button386((i==mode?"✓  ":"")+new[]{"Тёмный","Системный","Светлый"}[i],()=>{name=input.Text;mode=j;draw();});pick.Margin=new Thickness(2);options.Children.Add(pick);}
   label("Акцент браузера");
   var palette=new WrapPanel();stack.Children.Add(palette);
   for(int i=0;i<Tints386.Length;i++){int j=i;var pick=Button386((i==tone?"✓ ":"")+"●",()=>{name=input.Text;tone=j;draw();});pick.ToolTip=new[]{"Роза","Мята","Сирень","Небо"}[i];AutomationProperties.SetName(pick,pick.ToolTip.ToString());pick.Foreground=Ink(Tints386[j]);pick.FontSize=20;pick.MinWidth=64;pick.Margin=new Thickness(2);palette.Children.Add(pick);}
   var status=Text("",13,light?"#9B1853":"#FF94C6");status.TextWrapping=TextWrapping.Wrap;stack.Children.Add(status);
   var go=Button386("Создать и открыть",()=>{
    try{
     string chosen=Label38(input.Text);
     if(String.IsNullOrWhiteSpace(chosen)||chosen!=input.Text.Trim()){status.Text="Укажите короткое имя без специальных символов.";return;}
     if(Accounts().ContainsKey(chosen)){status.Text="Такой профиль уже есть. Выберите другое имя.";return;}
     var next=SwitchProfile(chosen,true);if(next==null||next==this)return;
     next.InitStyle386(mode,tone);p.Close();
    }catch{status.Text="Проверьте имя и доступ к папке профиля.";}
   });
   go.Margin=new Thickness(0,12,0,5);go.MinHeight=38;go.Foreground=Ink("#67F5A4");stack.Children.Add(go);
   stack.Children.Add(Button386("Отмена",()=>p.Close()));
  };draw();
 }
 void InitStyle386(int mode,int tone){
  if(priv||folder==root07||mode<0||mode>2||tone<0||tone>=4)return;
  Write16(Path.Combine(folder,"account-theme386"),mode.ToString());
  theme=tone==1?1:tone==2?2:0;style10[1]=tone;v11.color=Tints386[tone];Apply();Flush10();
 }
}



