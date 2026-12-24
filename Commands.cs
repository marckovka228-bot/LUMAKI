// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Windows.Documents;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
partial class Browser {
 static List<Browser> windows=new List<Browser>();
 bool uiTest,retest,secondary,focusAddress,savePasswords;
 int defaultZoom=100;
 Popup menu05;
 StackPanel commands;
 Brush Ink(string value){return CachedBrush12(value);}
 TextBlock Text(string value,int size=14,string color="#ECEBF5"){
  return new TextBlock{FontFamily=new FontFamily("Segoe UI"),Text=value,Foreground=Ink(color),FontSize=size,TextWrapping=TextWrapping.Wrap,VerticalAlignment=VerticalAlignment.Center};
 }
 TextBlock Symbol(string v){
  var label=Text(v,16,"#78E9AF");label.FontFamily=new FontFamily("Segoe MDL2 Assets");label.Width=30;return label;
 }
 Button Line(string icon,string label,string key,Action act,bool enabled=true){
  var row=new DockPanel{LastChildFill=true};var hot=Text(key,12,"#BAAFC5");DockPanel.SetDock(hot,Dock.Right);row.Children.Add(hot);
  row.Children.Add(Symbol(icon));row.Children.Add(Text(label));
  var b=ActionButton(label,act);b.Content=row;b.Background=Brushes.Transparent;b.IsEnabled=enabled;
  b.ToolTip=label+(key==""?"":"  ·  "+key);b.Tag=label;b.Padding=new Thickness(10,6,10,6);b.Margin=new Thickness(0,1,0,1);
  System.Windows.Automation.AutomationProperties.SetName(b,label);return b;
 }
 void Init05(){
  windows.Add(this);w.Closed+=delegate{windows.Remove(this);if(menu05!=null)menu05.IsOpen=false;};
  var path=Path.Combine(folder,"appearance05");if(File.Exists(path)){
   var a=Read21(path,512);if(a.Length>1){focusAddress=a[0]=="True";int z;if(int.TryParse(a[1],out z)&&z>=75&&z<=200)defaultZoom=z;}
  }
  savePasswords=!priv&&File.Exists(Path.Combine(folder,"offer-save"));
  B("DonePrefs").Click+=delegate{HidePrefs();if(current.Home)query.Focus();else if(current.View!=null)current.View.Focus();else address.Focus();};
  Get<TextBox>("Filter").TextChanged+=delegate{DrawPreferences();};
 }
 Browser NewWindow(bool secret){
  var b=new Browser{priv=secret,secondary=true,test=test,folder=folder,root07=root07,identity=identity,stage7=stage7,extra=extra};
  if(test){b.uiTest=uiTest;b.retest=retest;}
  b.Init();b.w.Show();return b;
 }
 void Item(string icon,string label,string key,Action act,bool enabled=true){
  var b=Line(icon,label,key,()=>{menu05.IsOpen=false;act();},enabled);
  ((DockPanel)b.Content).Width=265;commands.Children.Add(b);
 }
 void Rule(){commands.Children.Add(new Border{Height=1,Background=Ink("#42404F"),Margin=new Thickness(8,5,8,5)});}
 bool Page(){return !prefs&&!current.Home&&Core(current)!=null;}
 string menuKey27="";
 void MainMenu(){
  if(menu05!=null&&menu05.IsOpen){menu05.IsOpen=false;return;}
  bool page=Page();
  var c27=page?Core(current):null;
  string origin27=page?Origin(c27.Source):"";
  string key=string.Join("|",new[]{page,priv,assistant16,quiet17,reader==null,left17==null,closed.Count>0,page&&c27.IsMuted,origin27!="",silentSites.Contains(origin27),compact}.Select(v=>v?"1":"0"))+"/"+theme+"/"+(page?Math.Round(current.View.ZoomFactor*100):100);
  if(menu05!=null&&key==menuKey27){
   var border=(Border)menu05.Child;var sc=(ScrollViewer)border.Child;
   sc.MaxHeight=Math.Max(215,w.ActualHeight-147);sc.ScrollToTop();menu05.IsOpen=true;Fade(border);
   if(Keyboard.Modifiers==ModifierKeys.Alt||B("Menu").IsKeyboardFocused)commands.Children.OfType<Button>().First().Focus();
   return;
  }
  menuKey27=key;
  commands=new StackPanel();TextElement.SetFontFamily(commands,new FontFamily("Segoe UI"));
  var body=new Border{Width=324,Background=Ink("#20202C"),BorderBrush=Ink("#51485D"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(8),Padding=new Thickness(9),Child=new ScrollViewer{Content=commands,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,MaxHeight=Math.Max(215,w.ActualHeight-147)}};
  body.Resources[typeof(ScrollBar)]=w.FindResource(typeof(ScrollBar));menu05=new Popup{AllowsTransparency=true,StaysOpen=false,PlacementTarget=B("Menu"),Placement=PlacementMode.Bottom,HorizontalOffset=-284,VerticalOffset=6,Child=body};
  Item("\uE710","Новая вкладка","Ctrl+T",NewTab);if(!priv)Item("\uE8F1","Контейнеры","",()=>ShowPanel(32));
  Item("\uE78B","Новое окно","Ctrl+N",()=>NewWindow(priv));
  Item("\uE72E","Приватное окно","Ctrl+Shift+P",()=>NewWindow(true));
  Rule();

  Item("\uE734","Закладки","Ctrl+B",()=>ShowPanel(1));
  Item("\uE81C","История","Ctrl+H",()=>ShowPanel(2));
  Item("\uE896","Загрузки","Ctrl+J",()=>ShowPanel(4));
  Item("\uE7A7","Вернуть вкладку","Ctrl+Shift+T",Undo,closed.Count>0);
  Rule();
  Item("\uE8A5","Вкладки и группы","Ctrl+Shift+A",()=>TogglePanel(10));
  if(!priv)Item("\uE8F1","Рабочие пространства","",()=>ShowPanel(13));
  Item("\uE89F",left17==null?"Две страницы рядом":"Завершить разделение","Ctrl+Shift+2",Toggle17);
  Item("\uE768","Медиа","Ctrl+Shift+M",()=>TogglePanel(17));
  if(!priv)Item("\uE81C","Закрытые окна","Ctrl+Shift+N",()=>TogglePanel(18));
  if(assistant16)Item("\uE8BD","Люмо","",()=>ShowPanel(14));
  if(!priv){
   Item("\uE70F","Заметки к PDF","",Notes34);Item("\uE823","Напоминания"+(due34>0?" · "+due34:""),"",Reminders34);Item("\uECAA","Веб-приложения","",Apps34);Item("\uE8F1","Для чтения","",()=>TogglePanel(19));
   Item("\uE722","Снимок страницы","Ctrl+Shift+S",()=>TogglePanel(20),page&&reader==null);
   Item("\uE765","Сочетания клавиш","",()=>TogglePanel(21));
  }
  Item("\uE72E","Генератор паролей","",()=>TogglePanel(22));
  Item("\uE9D9","Ресурсы и питание","",()=>TogglePanel(23));
  Item("\uE72E","Данные сайта","",()=>TogglePanel(24));
  Item("\uE736","Режим чтения","F9",ReadPage,page);
  Item("\uE767",page&&Core(current).IsMuted?"Включить звук":"Выключить звук","Ctrl+M",ToggleAudio,page);
  if(page&&Origin(Core(current).Source)!="")Item("\uE74F",silentSites.Contains(Origin(Core(current).Source))?"Вернуть звук сайта":"Отключить звук сайта","",ToggleSite);
  Rule();
  var bar=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(10,3,0,3)};
  bar.Children.Add(Symbol("\uE8A3"));var title=Text("Масштаб");title.Width=92;bar.Children.Add(title);
  var pct=ActionButton(page?Math.Round(current.View.ZoomFactor*100)+"%":"100%",()=>Zoom(0));pct.Width=68;
  foreach(int direction in new[]{-1,0,1}){
   var b=direction==0?pct:ActionButton(direction<0?"−":"+",()=>Zoom(direction));b.FontFamily=new FontFamily("Segoe UI");b.IsEnabled=page;b.Padding=new Thickness(9,5,9,5);b.Background=Ink("#373545");
   b.ToolTip=direction==0?"Сбросить · Ctrl+0":direction<0?"Уменьшить · Ctrl+−":"Увеличить · Ctrl++";
   b.Click+=delegate{menuKey27="";if(Page())pct.Content=Math.Round(current.View.ZoomFactor*100)+"%";};bar.Children.Add(b);
  }
  commands.Children.Add(bar);
  Item("\uE721","Найти на странице","Ctrl+F",Find,page);
  Item("\uE749","Печать…","Ctrl+P",()=>Document(0),page);
  Item("\uE74E","Сохранить страницу…","Ctrl+S",()=>Document(1),page);
  Item("\uEA90","Сохранить PDF…","",()=>Document(2),page);
  Rule();
  Item("\uE943","Инструменты разработчика","F12",()=>Dev08(),page);
  Item("\uE721","Настройки и команды","Ctrl+Shift+K",SearchEntry32);Item("\uE713","Настроить панели","",()=>ShowPanel(31));Item("\uE790","Оформление","",()=>ShowLook10(true));
  if(!priv)Item("\uE77B","Профиль и аккаунт","",()=>Preferences(8));Item("\uE713","Настройки","Ctrl+,",()=>Preferences(0));
  Item("\uE72E","Безопасность","",()=>ShowPanel(12));
  if(!priv)Item("\uE82D","Знакомство","",()=>ShowPanel(26));
  Item("\uE9D9","Поддержка","",()=>ShowPanel(27));
  Item("\uE946","О LUMAKI","",()=>ShowPanel(11));
  Item("\uE7B3",quiet17?"Вернуть панели":"Режим фокуса","F8",()=>Quiet17(!quiet17));
  Item("\uE740","Полный экран","F11",()=>Keys(Key.F11,0));
  Item("\uE8BB","Закрыть окно","Alt+F4",()=>w.Close());
  body.PreviewKeyDown+=(s,e)=>{
   if(e.Key==Key.Escape){e.Handled=true;menu05.IsOpen=false;B("Menu").Focus();}
   else if(e.Key==Key.Down||e.Key==Key.Up){e.Handled=true;var element=Keyboard.FocusedElement as UIElement;if(element!=null)element.MoveFocus(new TraversalRequest(e.Key==Key.Down?FocusNavigationDirection.Next:FocusNavigationDirection.Previous));}
  };
  menu05.IsOpen=true;Fade(body);if(Keyboard.Modifiers==ModifierKeys.Alt||B("Menu").IsKeyboardFocused)commands.Children.OfType<Button>().First().Focus();
 }
 bool MenuKeys(Key k,ModifierKeys m){
  if(k==Key.F&&m==ModifierKeys.Alt){MainMenu();return true;}
  if(k==Key.Escape&&menu05!=null&&menu05.IsOpen){menu05.IsOpen=false;return true;}
  if(prefs&&k==Key.Escape){Click("DonePrefs");return true;}
  if(m==(ModifierKeys.Control|ModifierKeys.Shift)){
   if(k==Key.P){NewWindow(true);return true;}
   if(k==Key.O){ShowPanel(1);return true;}
  }
  if(m!=ModifierKeys.Control)return false;
  switch(k){
   case Key.N:NewWindow(priv);return true;
   case Key.OemComma:Preferences(0);return true;
   case Key.P:Document(0);return true;
   case Key.S:Document(1);return true;
   case Key.F:if(!prefs)return false;Get<TextBox>("Filter").Focus();Get<TextBox>("Filter").SelectAll();return true;
   default:return false;
  }
 }
 async void Document(int op){
  if(!Page())return;
  var c=Core(current);
  try{
   if(op==0)c.ShowPrintUI();
   if(op==1)await c.ShowSaveAsUIAsync();
   if(op==2){
    var box=new Microsoft.Win32.SaveFileDialog{Filter="PDF|*.pdf",FileName="LUMAKI.pdf",OverwritePrompt=true};
    if(box.ShowDialog(w)==true&&!await c.PrintToPdfAsync(box.FileName))throw new IOException("Не удалось создать PDF.");
   }
  }catch(Exception ex){MessageBox.Show(w,ex.Message,"LUMAKI");}
 }
 void MenuShot(){
  var root=(FrameworkElement)w.Content;var card=(FrameworkElement)menu05.Child;
  var bmp=new RenderTargetBitmap((int)root.ActualWidth,(int)root.ActualHeight,96,96,PixelFormats.Pbgra32);
  bmp.Render(root);
  var visual=new DrawingVisual();var p=root.PointFromScreen(card.PointToScreen(new Point(0,0)));
  using(var dc=visual.RenderOpen())dc.DrawRectangle(new VisualBrush(card),null,new Rect(p,card.RenderSize));
  bmp.Render(visual);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bmp));
  using(var stream=File.Create("LUMAKI-05-Menu.png"))png.Save(stream);
 }
}




