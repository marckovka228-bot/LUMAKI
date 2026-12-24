// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Automation;
using System.Threading.Tasks;
using System.Security.Cryptography;
partial class Browser {
 const string Guard38="switch38.bin";
 const string Offline38="Облако не подключено";
 const string Stable38="0.39.0";
 static string Label38(string name){
  var n=Clean(name).Normalize(NormalizationForm.FormC);
  if(n.Length==0||n.Length>48||n.Any(x=>char.GetUnicodeCategory(x)==System.Globalization.UnicodeCategory.Format))throw new IOException("Укажите имя без невидимых знаков, до 48 символов.");
  return n;
 }
 static void Real38(string path){
  if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new IOException("Перенаправленные папки и файлы профиля недоступны.");
 }
 static string Path38(string dir){
  Guid id;if(!Guid.TryParseExact(Path.GetFileName(dir),"N",out id))throw new IOException("Требуется дополнительный профиль.");
  Real38(Path.GetDirectoryName(dir));Real38(dir);return Path.Combine(dir,Guard38);
 }
 static bool Guarded38(string dir){
  string path=Path38(dir);
  try{Real38(path);if((File.GetAttributes(path)&FileAttributes.Directory)!=0)throw new IOException("Недоступная запись.");return true;}
  catch(FileNotFoundException){return false;}
 }
 static byte[] Salt38(string dir){return Encoding.UTF8.GetBytes("LUMAKI/ProfileSwitch/1/"+Path.GetFileName(dir));}
 [System.Runtime.InteropServices.DllImport("bcrypt.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)]
 [System.Runtime.InteropServices.DefaultDllImportSearchPaths(System.Runtime.InteropServices.DllImportSearchPath.System32)]
 static extern int BCryptOpenAlgorithmProvider(out IntPtr handle,string id,string implementation,int flags);
 [System.Runtime.InteropServices.DllImport("bcrypt.dll")]
 [System.Runtime.InteropServices.DefaultDllImportSearchPaths(System.Runtime.InteropServices.DllImportSearchPath.System32)]
 static extern int BCryptDeriveKeyPBKDF2(IntPtr handle,byte[] password,int passwordSize,byte[] salt,int saltSize,ulong iterations,[System.Runtime.InteropServices.Out]byte[] output,int outputSize,int flags);
 [System.Runtime.InteropServices.DllImport("bcrypt.dll")]
 [System.Runtime.InteropServices.DefaultDllImportSearchPaths(System.Runtime.InteropServices.DllImportSearchPath.System32)]
 static extern int BCryptCloseAlgorithmProvider(IntPtr handle,int flags);
 static byte[] Verifier38(string secret,byte[] salt){
  IntPtr h;if(BCryptOpenAlgorithmProvider(out h,"SHA256",null,8)!=0)throw new CryptographicException();
  byte[] raw=Encoding.UTF8.GetBytes(secret),output=new byte[32];
  try{if(BCryptDeriveKeyPBKDF2(h,raw,raw.Length,salt,salt.Length,600000,output,32,0)!=0)throw new CryptographicException();return output;}
  finally{Array.Clear(raw,0,raw.Length);BCryptCloseAlgorithmProvider(h,0);}
 }
 static bool Verify38(string dir,string secret){
  if(String.IsNullOrEmpty(secret)||secret.Length>128||!Guarded38(dir))return false;
  try{
   string path=Path38(dir);if(new FileInfo(path).Length>2048)return false;
   byte[] data=ProtectedData.Unprotect(File.ReadAllBytes(path),Salt38(dir),DataProtectionScope.CurrentUser);
   if(data.Length!=48)return false;
   byte[] computed=Verifier38(secret,data.Take(16).ToArray());int diff=0;for(int i=0;i<32;i++)diff|=computed[i]^data[i+16];return diff==0;
  }catch(CryptographicException){return false;}
 }
 static void SetGuard38(string dir,string previous,string next){
  var file=Path38(dir);
  var lockFile=Path.Combine(dir,"switch38.lock");if(File.Exists(lockFile))Real38(lockFile);
  using(var gate=File.Open(lockFile,FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None)){
   bool exists=Guarded38(dir);
   if(exists&&!Verify38(dir,previous))throw new IOException("Старый пароль не подошёл или запись повреждена.");
   if(next==null){if(exists)File.Delete(file);return;}
   if(next.Length<12||next.Length>128||String.IsNullOrWhiteSpace(next))throw new IOException("Нужно от 12 до 128 символов.");
   byte[] salt=new byte[16];using(var rng=RandomNumberGenerator.Create())rng.GetBytes(salt);
   var protectedBytes=ProtectedData.Protect(salt.Concat(Verifier38(next,salt)).ToArray(),Salt38(dir),DataProtectionScope.CurrentUser);
   var temp=file+"."+Guid.NewGuid().ToString("N");using(var f=File.Open(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){f.Write(protectedBytes,0,protectedBytes.Length);f.Flush(true);}
   if(exists)File.Replace(temp,file,null);else File.Move(temp,file);
  }
 }
 bool Prompt38(string dir,string name,bool configure,bool disable){
  if(priv||dir==root07)return false;
  var guarded=Guarded38(dir);
  var dialog=new Window{Owner=w,Title="LUMAKI • "+name,Width=470,MaxHeight=SystemParameters.WorkArea.Height*.92,SizeToContent=SizeToContent.Height,ResizeMode=ResizeMode.NoResize,WindowStartupLocation=WindowStartupLocation.CenterOwner,Background=Ink("#181822")};
  Dark09(dialog);
  var stack=new StackPanel{Margin=new Thickness(22)};
  dialog.Content=new ScrollViewer{Content=stack,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
  var heading=Text((configure?(disable?"Снять защиту • ":"Защита • "):"Открыть профиль • ")+name,19,"#67F5A4");heading.TextWrapping=TextWrapping.Wrap;stack.Children.Add(heading);
  var note=Text("Локальный пароль проверяется при переключении. Он не шифрует файлы и не закрывает уже открытые окна. Для разных людей используйте отдельные учётные записи Windows.",13,"#CECADA");note.TextWrapping=TextWrapping.Wrap;note.Margin=new Thickness(0,8,0,5);stack.Children.Add(note);
  Func<string,PasswordBox> field=label=>{
   var cap=Text(label,14);cap.Margin=new Thickness(0,10,0,5);stack.Children.Add(cap);
   var box=new PasswordBox{Background=Ink("#282735"),Foreground=Brushes.White,CaretBrush=Brushes.White,BorderBrush=Ink("#997391"),MaxLength=128,Padding=new Thickness(9),FontSize=15};
   AutomationProperties.SetName(box,label);stack.Children.Add(box);return box;
  };
  var old=guarded?field("Пароль профиля"):null;
  var fresh=configure&&!disable?field("Новый пароль • не менее 12 символов"):null;
  var confirm=fresh!=null?field("Повторите пароль"):null;
  var state=Text(configure&&!disable?"Сохраните пароль отдельно. Восстановления нет.":"",13,"#FF9ACF");state.TextWrapping=TextWrapping.Wrap;state.Margin=new Thickness(0,12,0,12);stack.Children.Add(state);
  bool busy=false;var bar=new WrapPanel{HorizontalAlignment=HorizontalAlignment.Right};var cancel=ActionButton("Отмена",()=>dialog.Close());cancel.IsCancel=true;bar.Children.Add(cancel);
  var ok=ActionButton(configure?(disable?"Снять пароль":"Сохранить"):"Открыть",()=>{});ok.IsDefault=true;ok.Foreground=Ink("#67F5A4");bar.Children.Add(ok);stack.Children.Add(bar);
  dialog.Closing+=(s,e)=>{if(busy)e.Cancel=true;};
  ok.Click+=async delegate{
   if(busy)return;
   string before=old==null?"":old.Password,after=fresh==null?null:fresh.Password;
   if(confirm!=null&&after!=confirm.Password){state.Text="Пароли не совпадают.";return;}
   busy=true;stack.IsEnabled=false;state.Text="Проверка…";
   try{
    await Task.Run(delegate{
     if(configure)SetGuard38(dir,before,after);
     else if(!Verify38(dir,before))throw new IOException("Пароль не подошёл или запись повреждена.");
    });
    busy=false;dialog.DialogResult=true;
   }catch(Exception ex){state.Text=ex is IOException?ex.Message:"Доступ закрыт.";if(old!=null)old.Clear();}
   finally{busy=false;stack.IsEnabled=true;}
  };
  dialog.Loaded+=delegate{(old??fresh).Focus();};
  bool yes=dialog.ShowDialog()==true;foreach(var b in stack.Children.OfType<PasswordBox>())b.Clear();return yes;
 }
 void Configure38(bool disable){
  try{if(Prompt38(folder,identity,true,disable)){if(prefs)DrawPreferences();if(panel==8)ShowPanel(8);}}
  catch{MessageBox.Show(w,"Параметры защиты недоступны.");}
 }
 void Account38(bool searching){
  if(searching){Setting(8,"Профиль и аккаунт","Локальная защита и состояние облака","Открыть",()=>Preferences(8));Setting(9,"Обновления","Текущая версия и канал","Открыть",()=>Preferences(9));return;}
  if(category!=8&&category!=9)return;
  var box=new StackPanel();box.Children.Add(Text(category==9?"LUMAKI   /   "+Stable38:priv?"InPrivate":"Локальный профиль   •   "+identity,18,"#7DFFB5"));
  var note=Text(category==9?"Кандидат Windows x64   ·   обновление вручную":priv?"Вход отключён":"Без входа • локальный режим",14,"#F3E8F3");note.TextWrapping=TextWrapping.Wrap;note.Margin=new Thickness(0,8,0,0);box.Children.Add(note);
  Get<StackPanel>("Cards").Children.Add(new Border{Background=new LinearGradientBrush(Color.FromRgb(24,54,48),Color.FromRgb(49,29,52),16),CornerRadius=new CornerRadius(14),Padding=new Thickness(18),Margin=new Thickness(0,0,0,12),Child=box});matches++;
  if(category==9){
   UpdateCard38();
   Setting(9,"Компонент WebView2","Управляйте разрешениями сайтов и защитой от отслеживания в разделе «Приватность».","Безопасность",()=>Preferences(3));return;
  }
  if(priv){Setting(8,"Приватное окно","Управление профилями, регистрация и синхронизация недоступны.","",null);return;}
  Setting(8,"Аккаунт LUMAKI","Вход по почте • второй фактор • сохранение сеанса на этом устройстве.","Войти",OpenCloud381);Setting(8,"Локальные профили","В каждом окне свои закладки, история и данные сайтов. Для работы регистрация не нужна.","Управление",()=>ShowPanel(8));
  if(folder==root07)Setting(8,"Пароль переключения","Можно установить для дополнительного профиля. Откройте его и вернитесь в этот раздел. Основной профиль открывается без пароля.","",null);
  else try{
   bool locked=Guarded38(folder);
   Setting(8,locked?"Пароль включён":"Пароль переключения","Запрашивается при переходе из другого профиля. Открытые окна и локальные файлы остаются доступными.",locked?"Изменить":"Установить",()=>Configure38(false));
   if(locked)Setting(8,"Убрать пароль","Потребуется действующий пароль.","Отключить",()=>Configure38(true));
  }catch{Setting(8,"Защита недоступна","Проверьте доступ к папке профиля.","",null);}
  Setting(8,"Отдельная учётная запись Windows","Если компьютером пользуются несколько человек, создайте для каждого отдельную учётную запись Windows. Пароль переключения не шифрует данные.","",null);
  
 }
}











