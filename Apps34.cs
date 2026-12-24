// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
partial class Browser{
 string launch34;
 static string Root34(string url){
  try{
   if(!Web(url)||url.Length>8192||!url.StartsWith("https://",StringComparison.OrdinalIgnoreCase)||url.Any(char.IsWhiteSpace)||url.Contains("\"")||!Uri.IsWellFormedUriString(url,UriKind.Absolute))return "";
   Uri u=new Uri(url);
   if(u.HostNameType!=UriHostNameType.Dns&&u.HostNameType!=UriHostNameType.IPv4||u.IdnHost.EndsWith(".")||u.Port<1)return "";
   return "https://"+u.IdnHost.ToLowerInvariant()+(u.IsDefaultPort?"":":"+u.Port)+"/";
  }catch{return "";}
 }
 static string Arg34(string[] args){return args.Length==2&&args[0]=="--app"&&Id34(args[1])?args[1]:null;}
 Card34 FindApp34(string id){
  try{return priv||!Id34(id)?null:Cards34().SingleOrDefault(a=>a.kind=="app"&&a.id==id);}catch{return null;}
 }
 void Apps34(){
  var all=List34("Веб-приложения");if(all==null)return;
  Note("Отдельное окно сайта · основной контейнер этого профиля. Запуск только по команде. Нужен интернет. Звук отключён. Разрешения, загрузки и всплывающие окна здесь запрещены.");
  var root=Page()&&current.Box==0&&Core(current)!=null&&!current.Busy?Root34(Core(current).Source):"";
  if(root!=""&&!all.Any(x=>x.kind=="app"&&x.key==root)){
   var tab=current;
   Note("Будет сохранён только адрес сайта\n"+root).Foreground=Ink("#67F5A4");
   var name=Input34("Название",Label33(new Uri(root).IdnHost,60),60);
   Row("Добавить в каталог",()=>{
    if(current!=tab||tab.Box!=0||!Page()||Core(tab)==null||Root34(Core(tab).Source)!=root){Note("Сайт изменился.");return;}
    Change34(null,new Card34{kind="app",name=Label33(name.Text,60),key=root},Apps34);
   });
  }else if(root=="")Note("Чтобы добавить сайт, откройте HTTPS-страницу без контейнера.");
  foreach(var item in all.Where(x=>x.kind=="app")){
   var a=item;Note(a.name+"\n"+a.key).Foreground=Ink("#95F6C8");
   Row("◇  Открыть окно",async()=>{await Launch34(a.id);});
   Row("Удалить из каталога…",()=>Delete34(a,Apps34));
  }
 }
 class Mini34{
  public Window win;public Tab tab;public string outside;public bool loaded;
 }
 async Task<Mini34> Launch34(string id){
  var app=FindApp34(id);
  if(app==null||closing12||priv)return null;
  var view=new WebView2{CreationProperties=Props31(0)};
  var tab=new Tab{View=view,Home=false,Url=app.key};
  var win=new Window{Title="LUMAKI  ·  "+app.key+"  ·  "+app.name,Width=860,Height=640,MinWidth=660,MinHeight=320,Owner=w,Background=Ink("#101015"),WindowStartupLocation=WindowStartupLocation.CenterOwner,ShowActivated=!test};
  var state=new Mini34{tab=tab,win=win};
  var grid=new DockPanel();win.Content=grid;
  var bar=new DockPanel{Background=Ink("#21212C"),LastChildFill=true};
  DockPanel.SetDock(bar,Dock.Top);grid.Children.Add(bar);grid.Children.Add(view);
  var target=new TextBox{Text=app.key,IsReadOnly=true,Background=Brushes.Transparent,Foreground=Ink("#67F5A4"),BorderThickness=new Thickness(0),VerticalContentAlignment=VerticalAlignment.Center,Padding=new Thickness(8)};
  var msg=new TextBlock{Foreground=Ink("#FFA6CD"),TextWrapping=TextWrapping.Wrap,Margin=new Thickness(8),MaxHeight=55,Visibility=Visibility.Collapsed};
  Action<string> status=s=>{msg.Text=s;msg.Visibility=s==""?Visibility.Collapsed:Visibility.Visible;};
  var outside=ActionButton("В браузер…",()=>{
   var dest=state.outside;
   if(!Web(dest)||Root34(dest)==""||app.key==Root34(dest))return;
   if(MessageBox.Show(win,"Открыть в обычной вкладке?\n"+dest,"Другой сайт · "+Root34(dest),MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes){
    w.Activate();if(New31(0)!=null)Open(dest);
   }
  });
  outside.Visibility=Visibility.Collapsed;
  Action<string> block=s=>{
   state.outside=Root34(s)==""?null:s;outside.Visibility=state.outside==null?Visibility.Collapsed:Visibility.Visible;
   status("Переход остановлен · "+(state.outside==null?"адрес недоступен":Root34(s)));
  };
  var back=ActionButton("Назад",()=>{if(Core(tab)!=null&&Core(tab).CanGoBack)Core(tab).GoBack();});
  var sound=ActionButton("Звук",()=>{var core=Core(tab);if(core!=null){core.IsMuted=!core.IsMuted;status(core.IsMuted?"Звук отключён":"Звук включён");}});
  var home=ActionButton("Домой",()=>{if(Core(tab)!=null)Core(tab).Navigate(app.key);});
  Action<Button> put=b=>{DockPanel.SetDock(b,Dock.Left);bar.Children.Add(b);};
  put(back);put(home);put(sound);put(outside);
  var lines=new StackPanel{Margin=new Thickness(4)};lines.Children.Add(target);lines.Children.Add(msg);bar.Children.Add(lines);
  win.Closed+=delegate{tab.Closed=true;view.Dispose();};
  win.Show();
  try{
   await view.EnsureCoreWebView2Async();await filtersReady12;
   if(tab.Closed)return null;
   var c=Core(tab);Check31(c,0);Guard(tab,c);Filter08(tab,c);c.IsMuted=true;
   c.Settings.AreDefaultContextMenusEnabled=false;c.Settings.IsGeneralAutofillEnabled=false;
   c.Settings.AreBrowserAcceleratorKeysEnabled=false;
   c.Settings.AreDevToolsEnabled=false;
   if(stage7&&app.key=="https://article.test/"){
    c.AddWebResourceRequestedFilter("https://article.test/*",CoreWebView2WebResourceContext.Document,CoreWebView2WebResourceRequestSourceKinds.Document);
    c.WebResourceRequested+=(sender,e)=>{if(e.Request.Uri==app.key||e.Request.Uri==app.key+"story.html")e.Response=c.Environment.CreateWebResourceResponse(new MemoryStream(File.ReadAllBytes(Path.Combine(root07,"Fixture",e.Request.Uri==app.key?"index.html":"story.html"))),200,"OK","Content-Type: text/html");};
   }
   c.DownloadStarting+=(s,e)=>{e.Cancel=true;e.Handled=true;status("Загрузка запрещена. Откройте сайт в обычной вкладке.");};
   c.NewWindowRequested+=(s,e)=>{e.Handled=true;if(!e.IsUserInitiated)return;if(Root34(e.Uri)==app.key)c.Navigate(e.Uri);else block(e.Uri);};
   c.NavigationStarting+=(s,e)=>{
    if(Root34(e.Uri)!=app.key){e.Cancel=true;block(e.Uri);return;}
    state.loaded=false;state.outside=null;outside.Visibility=Visibility.Collapsed;status("");tab.Blocked=0;
   };
   c.SourceChanged+=delegate{
    if(Root34(c.Source)!=app.key){view.Visibility=Visibility.Hidden;c.Stop();status("Адрес вне сайта");return;}
    view.Visibility=Visibility.Visible;tab.Url=c.Source;target.Text=c.Source;target.ToolTip=c.Source;target.ScrollToHome();
   };
   c.NavigationCompleted+=(s,e)=>{state.loaded=e.IsSuccess&&Root34(c.Source)==app.key;if(!e.IsSuccess&&e.WebErrorStatus!=CoreWebView2WebErrorStatus.OperationCanceled)status("Страница недоступна · "+e.WebErrorStatus);};
   c.Navigate(app.key);return state;
  }catch{if(!tab.Closed){win.Close();if(!test)MessageBox.Show(w,"Не удалось запустить защищённое окно сайта.");}return null;}
 }
}