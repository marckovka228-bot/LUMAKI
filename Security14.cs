// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using Microsoft.Web.WebView2.Core;
partial class Browser {
 static bool HiddenChar14(char ch){
  var category=Char.GetUnicodeCategory(ch);
  return Char.IsControl(ch)||category==UnicodeCategory.Format||category==UnicodeCategory.LineSeparator||
   category==UnicodeCategory.ParagraphSeparator||ch=='\u034F'||ch=='\u115F'||ch=='\u1160'||ch=='\u3164'||ch=='\uFFA0'||(ch>='\uFE00'&&ch<='\uFE0F')||
   (ch!=' '&&Char.IsWhiteSpace(ch));
 }
 static bool ValidName14(string name){
  if(string.IsNullOrWhiteSpace(name)||name.Length>175||name[0]=='.'||name!=name.Trim()||name.EndsWith(".")||
    name.Any(HiddenChar14)||name.IndexOfAny(Path.GetInvalidFileNameChars())>=0||name.Contains("  ")||name.Contains(".."))return false;
  var baseName=name.Split('.')[0].TrimEnd().Normalize(NormalizationForm.FormKC).ToUpperInvariant();
  if(new[]{"CON","PRN","AUX","NUL","CONIN$","CONOUT$","CLOCK$","DESKTOP","AUTORUN"}.Contains(baseName))return false;
  if(baseName.Length==4&&(baseName.StartsWith("COM")||baseName.StartsWith("LPT"))&&Char.IsDigit(baseName[3]))return false;
  return true;
 }
 static bool CheckFolder14(string dir){
  if(string.IsNullOrEmpty(dir)||dir.Length<3||dir[1]!=':'||dir[2]!='\\'||!Char.IsLetter(dir[0])||dir.IndexOf(':',2)>=0||dir.Contains("/")||dir.Contains("..")||dir.Any(HiddenChar14))return false;
  var root=Path.GetPathRoot(dir);if(new DriveInfo(root).DriveType!=DriveType.Fixed)return false;
  var p=root;
  foreach(var part in dir.Substring(3).Split('\\')){
   if(part=="")continue;
   if(part.TrimEnd(' ','.')!=part||part.IndexOfAny(Path.GetInvalidFileNameChars())>=0)return false;
   p=Path.Combine(p,part);
   try{var attrs=File.GetAttributes(p);if((attrs&FileAttributes.ReparsePoint)!=0||(attrs&FileAttributes.Directory)==0)return false;}
   catch(FileNotFoundException){}catch(DirectoryNotFoundException){}
  }
  return true;
 }
 static bool Free14(string path){
  if(path.Length>245||!SafeTarget12(path)||!ValidName14(Path.GetFileName(path))||!CheckFolder14(Path.GetDirectoryName(path)))return false;
  try{File.GetAttributes(path);return false;}
  catch(FileNotFoundException){return true;}catch(DirectoryNotFoundException){return true;}
 }
 static string NewPath14(string dir,string name){
  if(!CheckFolder14(dir)||!ValidName14(name))throw new InvalidDataException();
  var result=Path.Combine(dir,name);
  if(!Free14(result)){
   var suffix=" ("+Guid.NewGuid().ToString("N").Substring(0,8)+")";
   result=Path.Combine(dir,Path.GetFileNameWithoutExtension(name)+suffix+Path.GetExtension(name));
  }
  if(!Free14(result))throw new IOException();
  return result;
 }
 static bool Risk14(string name,string source,string type,string disp){
  string ext=Path.GetExtension(name).ToLowerInvariant();
  string mime=type.Split(';')[0].Trim().ToLowerInvariant();
  if(name.Count(ch=>ch=='.')!=1)return true;
  bool ordinary=(ext==".png"&&mime=="image/png")||((ext==".jpg"||ext==".jpeg")&&mime=="image/jpeg")||
   (ext==".webp"&&mime=="image/webp")||(ext==".txt"&&mime=="text/plain")||(ext==".gif"&&mime=="image/gif")||
   (ext==".mp3"&&mime=="audio/mpeg")||(ext==".mp4"&&mime=="video/mp4");
  if(!ordinary||!source.StartsWith("https://",StringComparison.OrdinalIgnoreCase))return true;
  var last=Uri.UnescapeDataString(new Uri(source).AbsolutePath.Split('/').Last());
  return !String.Equals(last,name,StringComparison.OrdinalIgnoreCase)||
   (disp.Length>0&&!String.Equals(disp,"attachment; filename=\""+name+"\"",StringComparison.OrdinalIgnoreCase)&&
    !String.Equals(disp,"attachment; filename="+name,StringComparison.OrdinalIgnoreCase));
 }
 static bool Forbidden14(CoreWebView2DownloadInterruptReason reason){
  switch(reason){
   case CoreWebView2DownloadInterruptReason.FileMalicious:
   case CoreWebView2DownloadInterruptReason.FileBlockedByPolicy:
   case CoreWebView2DownloadInterruptReason.FileSecurityCheckFailed:
   case CoreWebView2DownloadInterruptReason.FileHashMismatch:
   case CoreWebView2DownloadInterruptReason.ServerCertificateProblem:
   case CoreWebView2DownloadInterruptReason.ServerForbidden:
   case CoreWebView2DownloadInterruptReason.ServerBadContent:
   case CoreWebView2DownloadInterruptReason.ServerCrossOriginRedirect:return true;
  }
  return false;
 }
 static bool PendingCheck14(CoreWebView2DownloadOperation j){
  var size=j.TotalBytesToReceive;
  return j.State==CoreWebView2DownloadState.InProgress&&size.HasValue&&size.Value>0&&j.BytesReceived>=0&&(ulong)j.BytesReceived>=size.Value;
 }
 static bool CanContinue14(CoreWebView2DownloadOperation j){
  if(j.State!=CoreWebView2DownloadState.Interrupted||!j.CanResume||Forbidden14(j.InterruptReason))return false;
  switch(j.InterruptReason){
   case CoreWebView2DownloadInterruptReason.UserPaused:
   case CoreWebView2DownloadInterruptReason.NetworkDisconnected:
   case CoreWebView2DownloadInterruptReason.NetworkTimeout:
   case CoreWebView2DownloadInterruptReason.NetworkFailed:
   case CoreWebView2DownloadInterruptReason.NetworkServerDown:return true;
  }
  return false;
 }
 static string State14(CoreWebView2DownloadOperation j){
  if(j.State==CoreWebView2DownloadState.Completed)return "Готово";
  if(j.State==CoreWebView2DownloadState.InProgress)return PendingCheck14(j)?"Ожидание WebView2":"Загрузка";
  if(Forbidden14(j.InterruptReason))return "Заблокировано · "+j.InterruptReason;
  if(j.InterruptReason==CoreWebView2DownloadInterruptReason.UserCanceled)return "Отменено";
  if(j.InterruptReason==CoreWebView2DownloadInterruptReason.UserPaused)return "На паузе";
  return "Прервано · "+j.InterruptReason;
 }
 [DllImport("kernel32.dll",EntryPoint="CreateFileW",CharSet=CharSet.Unicode,ExactSpelling=true,SetLastError=true)]
 static extern SafeFileHandle OpenZone14(string file,uint access,uint share,IntPtr sec,uint disposition,uint flags,IntPtr template);
 static string Zone14(string path){return InternetZone40(path)?"Метка происхождения ZoneId 3/4 подтверждена.":"Метка происхождения не подтверждена.";}
 static bool asking14;
 static readonly HashSet<string> pending14=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
 Dictionary<CoreWebView2DownloadOperation,string> labels14=new Dictionary<CoreWebView2DownloadOperation,string>();
 string notice14="";
 DateTime quiet14=DateTime.MinValue;
 int refused14;
 static string Source14(string raw){
  if(String.IsNullOrEmpty(raw)||raw.Length>8192||raw.Any(HiddenChar14)||raw.Contains("\\"))return "";
  string web=raw.StartsWith("blob:",StringComparison.OrdinalIgnoreCase)?raw.Substring(5):raw;
  if(!Web(web)||Uri.UnescapeDataString(web).Any(HiddenChar14))return "";
  return new Uri(web).IdnHost;
 }
 static bool Header14(string content){
  if(content.Length>4096||content.Any(HiddenChar14))return false;
  var s=Uri.UnescapeDataString(content);
  if(s.Any(HiddenChar14)||s.Contains("/")||s.Contains("\\")||s.Contains(":"))return false;
  return true;
 }
 async void Request14(Tab t,CoreWebView2 c,CoreWebView2DownloadStartingEventArgs e){
  e.Handled=true;
  var def=e.GetDeferral();bool accept=false,owns=false,reserved=false;
  string target=null;
  try{
   var j=e.DownloadOperation;
   DownloadAddress14(t,c,j.Uri);
   if(asking14||DateTime.UtcNow<quiet14||!NavigationReady14(t,c)||t!=current||t.Home||prefs||w.WindowState==WindowState.Minimized){
    refused14++;notice14="Фоновая или повторная загрузка отменена.";return;
   }
   asking14=owns=true;
   var url=j.Uri??"";string domain=Source14(url),type=j.MimeType??"",disp=j.ContentDisposition??"";
   string name=Path.GetFileName(e.ResultFilePath);
   if(!DownloadTransport41(t,url)||domain==""||type.Any(HiddenChar14)||type.Length>256||!ValidName14(name)||!Header14(disp)||!SafeTarget12(e.ResultFilePath))throw new InvalidDataException();
   var parent=test?Path.Combine(folder,"Receipts14"):Path.Combine(c.Profile.DefaultDownloadFolderPath,"LUMAKI");
   if(!CheckFolder14(parent)||!String.Equals(new DriveInfo(Path.GetPathRoot(parent)).DriveFormat,"NTFS",StringComparison.OrdinalIgnoreCase))throw new IOException("Загрузки разрешены только на проверенном локальном NTFS-томе.");
   target=NewPath14(parent,name);
   if(pending14.Contains(target))throw new InvalidDataException();
   bool risk=Risk14(name,url,type,disp);
   string source=c.Source;
   await Task.Yield();
   if(closing12||!NavigationReady14(t,c)||current!=t||c.Source!=source)return;
   bool confirmed=await Ask14(target,url,domain,type,disp,j.TotalBytesToReceive,risk);
   if(!confirmed){notice14="Загрузка отменена. Файл не открыт.";refused14++;return;}
   if(!DownloadTransport41(t,j.Uri)||!NavigationReady14(t,c)||t!=current||t.Home||c.Source!=source||!Free14(target)||Forbidden14(j.InterruptReason))throw new InvalidDataException();
   Directory.CreateDirectory(parent);
   if(!Free14(target)||!pending14.Add(target))throw new IOException();
   reserved=true;e.ResultFilePath=target;
   jobs.Insert(0,j);labels14[j]=risk?"Повышенный риск. Не запускайте без проверки.":"Проверяйте источник перед открытием.";
   if(t.Pending==j.Uri)DownloadAddress14(t,c,j.Uri);
   j.StateChanged+=delegate{TransferChange14(j,target);};
   j.BytesReceivedChanged+=delegate{if(!closing12&&panel==4)Progress(j);};
   notice14="";accept=true;
  }catch(Exception){notice14="Загрузка отклонена. Проверьте источник, имя, путь и состояние защиты.";refused14++;}
  finally{
   if(owns){asking14=false;if(!test)quiet14=DateTime.UtcNow.AddSeconds(2);}
   try{e.Cancel=!accept;}catch{accept=false;}
   try{def.Complete();}catch{accept=false;}
   if(!accept&&reserved)pending14.Remove(target);
   if(owns&&!test&&!closing12)ShowTransfersLater14();
  }
 }
 void ShowTransfersLater14(){w.Dispatcher.BeginInvoke(new Action(()=>{if(!closing12)ShowPanel(4);}));}
 void TransferChange14(CoreWebView2DownloadOperation j,string path){
  try{
   if(j.State==CoreWebView2DownloadState.Completed){
    pending14.Remove(path);
    if(String.Equals(path,j.ResultFilePath,StringComparison.OrdinalIgnoreCase)){
     bool marked=InternetZone40(path);if(marked)verifiedZone40.Add(j);else verifiedZone40.Remove(j);
     labels14[j]+="\n"+(marked?"Метка происхождения ZoneId 3/4 подтверждена. Это не результат антивирусной проверки.":"Метка происхождения не подтверждена. Открытие через браузер недоступно; проверьте файл в Windows.");
    }
    else labels14[j]="Путь изменился. Метка интернета не проверена.";
   }else if(j.State==CoreWebView2DownloadState.Interrupted&&!CanContinue14(j)){
    pending14.Remove(path);
    if(Forbidden14(j.InterruptReason))labels14[j]="Сохранение остановлено защитой или проверкой целостности. Возобновление недоступно.";
   }
   if(!closing12&&panel==4)w.Dispatcher.BeginInvoke(new Action(()=>{if(panel==4&&!closing12)ShowPanel(4);}));
  }catch(Exception){}
 }
 string fixtureUrl14="";
 bool consent14;
 int prompts14;
 bool warning14,cancelDefault14;
 void Fixture14(string local,bool agree){
  Uri u;if(!test||!Uri.TryCreate(local,UriKind.Absolute,out u)||u.Host!="127.0.0.1"||u.Scheme!="http")throw new InvalidOperationException();
  fixtureUrl14=local;consent14=agree;
 }
 async Task<bool> Ask14(string target,string url,string host,string mime,string disp,ulong? total,bool risk){
  bool synthetic=test&&url==fixtureUrl14&&url.StartsWith("http://127.0.0.1:",StringComparison.Ordinal);
  if(test&&!synthetic)return false;
  fixtureUrl14="";
  var panel14=new StackPanel{Margin=new Thickness(23,20,23,18)};
  var canvas=new DockPanel();
  var dialog=new Window{Owner=w,WindowStartupLocation=WindowStartupLocation.CenterOwner,ShowInTaskbar=false,
    Title="LUMAKI · Подтверждение загрузки",Width=Math.Min(530,SystemParameters.WorkArea.Width-24),
    Height=Math.Min(588,SystemParameters.WorkArea.Height-22),WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,Background=Ink("#191923"),
    Content=new Border{Background=Ink("#191923"),BorderThickness=new Thickness(1),BorderBrush=Ink(risk?"#E4709C":"#68CDA5"),Child=canvas}};
  var actions=new Grid{Margin=new Thickness(20,6,20,19)};
  actions.ColumnDefinitions.Add(new ColumnDefinition());actions.ColumnDefinitions.Add(new ColumnDefinition());
  var no=ActionButton("Отмена",()=>dialog.DialogResult=false);no.IsCancel=true;no.IsDefault=true;
  var yes=ActionButton("Сохранить",()=>dialog.DialogResult=true);yes.IsEnabled=false;
  no.Content="Отмена";yes.Content="Только сохранить";no.Background=Ink("#67F5A4");no.Foreground=Ink("#11161A");yes.Background=Ink("#3B3240");yes.Foreground=Ink("#FFFFFF");
  no.Height=yes.Height=42;no.Margin=new Thickness(0,0,6,0);yes.Margin=new Thickness(6,0,0,0);Grid.SetColumn(yes,1);
  actions.Children.Add(no);actions.Children.Add(yes);DockPanel.SetDock(actions,Dock.Bottom);canvas.Children.Add(actions);
  var scroll=new ScrollViewer{VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,Content=panel14};
  canvas.Children.Add(scroll);
  panel14.Children.Add(Text("LUMAKI    /    ЗАГРУЗКИ",12,"#81EBB0"));
  var title=Text(risk?"Файл требует особой осторожности":"Сохранить файл?",22,risk?"#FFA2CF":"#FFEEF8");title.Margin=new Thickness(0,8,0,8);title.FontWeight=FontWeights.SemiBold;panel14.Children.Add(title);
  panel14.Children.Add(Text(risk?"Тип файла, адрес, имя или соединение требуют проверки. Если вы не запрашивали файл, нажмите «Отмена».":"Если загрузка началась неожиданно, нажмите «Отмена».",14,"#D5CEDD"));
  Action<string,string> detail=(name,value)=>{
   var caption=Text(name,12,"#ADA5BF");caption.Margin=new Thickness(0,12,0,3);panel14.Children.Add(caption);
   var label=Text(value,14);label.FlowDirection=FlowDirection.LeftToRight;label.TextWrapping=TextWrapping.Wrap;panel14.Children.Add(label);
  };
  detail("Сайт загрузки",host);
  detail("Файл на диске",Path.GetFileName(target));
  string ext=Path.GetExtension(target);
  if(risk)detail("Последнее расширение",ext==""?"Нет расширения":ext.ToUpperInvariant());
  detail("Тип и размер",(mime==""?"Тип неизвестен":mime)+"   ·   "+(total.HasValue?total.Value.ToString("N0")+" байт":"Размер неизвестен"));
  detail("Папка",Path.GetDirectoryName(target));
  detail("Полный адрес",url);
  if(disp!="")detail("Заголовок сервера",disp);
  detail("Важно","Сохранение не запускает файл. Перед открытием проверьте его в Windows. Даже HTTPS не гарантирует безопасность.");
  prompts14++;warning14=risk;cancelDefault14=no.IsDefault&&no.IsCancel&&!yes.IsDefault;
  var wait=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};
  int left=45;wait.Tick+=delegate{if(--left<=0)dialog.Close();else yes.IsEnabled=true;};
  dialog.Closed+=delegate{wait.Stop();};
  dialog.ContentRendered+=async delegate{
   no.Focus();wait.Start();
   if(!synthetic)return;
   try{
    await Task.Delay(1250);
    if(!dialog.IsVisible)return;
    if(stage7&&File.Exists("Security14.flag")){
     var view=(FrameworkElement)dialog.Content;view.UpdateLayout();
     var snap=new System.Windows.Media.Imaging.RenderTargetBitmap((int)view.ActualWidth,(int)view.ActualHeight,96,96,PixelFormats.Pbgra32);
     snap.Render(view);var png=new System.Windows.Media.Imaging.PngBitmapEncoder();png.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(snap));
     using(var fs=File.Create("LUMAKI-14-Warning-"+prompts14+".png"))png.Save(fs);
    }
    var button=consent14?yes:no;if(button.IsEnabled)button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));else dialog.Close();
   }catch(Exception){if(dialog.IsVisible)dialog.Close();}
  };
  await System.Windows.Threading.Dispatcher.Yield(System.Windows.Threading.DispatcherPriority.Background);
  if(closing12)return false;
  return dialog.ShowDialog()==true;
 }
 static string Defender14(){
  try{
   using(var query=new System.Management.ManagementObjectSearcher(@"root\Microsoft\Windows\Defender","SELECT AntivirusEnabled, RealTimeProtectionEnabled, DefenderSignaturesOutOfDate, AntivirusSignatureLastUpdated FROM MSFT_MpComputerStatus")){
    query.Options.Timeout=TimeSpan.FromSeconds(5);
    using(var list=query.Get()){
     foreach(System.Management.ManagementObject info in list)using(info){
      string value=info["AntivirusEnabled"] is bool&&info["RealTimeProtectionEnabled"] is bool?
       "Антивирус "+((bool)info["AntivirusEnabled"]?"включён":"выключен")+"\nЗащита в реальном времени "+((bool)info["RealTimeProtectionEnabled"]?"включена":"выключена"):"Состояние защиты неизвестно";
      if(info["DefenderSignaturesOutOfDate"] is bool&&(bool)info["DefenderSignaturesOutOfDate"])value+="\nБазы устарели. Проверьте обновления в «Безопасности Windows».";
      if(info["AntivirusSignatureLastUpdated"]!=null)value+="\nДата баз — "+System.Management.ManagementDateTimeConverter.ToDateTime(info["AntivirusSignatureLastUpdated"].ToString()).ToString("dd.MM.yyyy");
      return value;
     }
    }
   }
  }catch(Exception){}
  return "Статус Microsoft Defender недоступен. Проверьте его в «Безопасности Windows».";
 }
 void SecurityPanel14(){
   TransportCard40();
   Get<TextBlock>("PanelTitle").Text="Безопасность";
  Note("Загрузки").Foreground=Ink("#67F5A4");
  Note("Каждый файл требует подтверждения. Фоновые запросы отклоняются. Файлы не запускаются. Проверка имени не заменяет антивирус.");
  Note("Microsoft SmartScreen").Foreground=Ink("#67F5A4");
  string status="Откройте веб-страницу для проверки статуса вкладки.";
  try{var c=Core(current);if(c!=null&&!current.Home)status=c.Settings.IsReputationCheckingRequired?"Проверка репутации запрошена.":"Запрос проверки не подтверждён.";}catch(Exception){status="Статус недоступен.";}
  Note(status+" Фактическая работа зависит от политики Windows. Возможны обращения к сервисам Microsoft, включая приватные окна.");
  Note("Microsoft Defender").Foreground=Ink("#67F5A4");
  var caption=Note("Проверяется только состояние защиты. Сканирование файлов не запускается.");
  var check=ActionButton("Статус Defender",()=>{});check.Click+=async delegate{
   check.IsEnabled=false;caption.Text="Запрос статуса…";
   try{var query=Task.Run(()=>Defender14());caption.Text=await Task.WhenAny(query,Task.Delay(6500))==query?await query:"Статус недоступен.";if(caption.Text.Contains("устарели")||caption.Text.Contains("выключен"))caption.Foreground=Ink("#FFC597");}
   finally{check.IsEnabled=true;}
  };Items.Children.Add(check);
  Note("Разрешения и фильтры").Foreground=Ink("#67F5A4");
  Note("Проверяйте домен в адресной строке. HTTPS шифрует связь, но не подтверждает честность сайта. Не открывайте неожиданные вложения.");
  Row("Разрешения сайта",()=>ShowPanel(7));
  Row("Конфиденциальность",()=>ShowPanel(6));
  Note((blockAds&&!Paused23(current,Active08())&&!exceptions08.Contains(Active08())?"Блокировка включена":"Блокировка отключена")+" · доменных правил EasyList в памяти — "+network.easy+". Блокировка рекламы не заменяет защиту от вирусов.");
  Row("Фильтры и данные",()=>Preferences(3));
  try{Note("WebView2 Evergreen  "+CoreWebView2Environment.GetAvailableBrowserVersionString()+"\nОбновляется средствами Microsoft. Если обновление недоступно, проверьте официальный установщик Runtime.");}catch(Exception){}
  Row("Сайт Microsoft WebView2",()=>{NewTab();Open("https://developer.microsoft.com/microsoft-edge/webview2/");});
 }
}
