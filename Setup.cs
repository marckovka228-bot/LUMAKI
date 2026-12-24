// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly:System.Reflection.AssemblyVersion("0.41.1.0")]
[assembly:System.Reflection.AssemblyFileVersion("0.41.1.0")]
[assembly:System.Reflection.AssemblyProduct("LUMAKI Open Source Preview")]
[assembly:System.Reflection.AssemblyTitle("LUMAKI Open Source Preview")]
class Setup {
 static readonly string key=BetaIdentity41.UninstallKey;
 const string runtime=@"Software\Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}";
 static readonly string dir=BetaIdentity41.Install(BetaIdentity41.Local);
 static readonly string link=BetaIdentity41.Link(BetaIdentity41.Programs);
 static string self=Assembly.GetExecutingAssembly().Location;
 static string[] files={"LUMAKI.exe","Microsoft.Web.WebView2.Core.dll","Microsoft.Web.WebView2.Wpf.dll","WebView2Loader.dll","LICENSE.txt","NOTICE.txt","README.txt","rules09.txt","uAssets-ads.txt","uAssets-privacy.txt","uAssets-notice.txt","EasyList.txt","FILTERS.txt"};

 static void Requirements22(){
  if(!Environment.Is64BitOperatingSystem||!Environment.Is64BitProcess)throw new Exception("Нужна Windows x64.");
  using(var hive=RegistryKey.OpenBaseKey(RegistryHive.LocalMachine,RegistryView.Registry32))
  using(var net=hive.OpenSubKey(@"SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full")){
   if(net==null||Convert.ToInt32(net.GetValue("Release",0))<528040)
    throw new Exception("Требуется .NET Framework 4.8 или новее.\nhttps://dotnet.microsoft.com/download/dotnet-framework/net48");
  }
 }
 static bool Runtime(){
  foreach(var hive in new[]{RegistryHive.LocalMachine,RegistryHive.CurrentUser})
   using(var root=RegistryKey.OpenBaseKey(hive,RegistryView.Registry32))
   using(var k=root.OpenSubKey(runtime)){
    Version v;
    if(k!=null&&Version.TryParse(k.GetValue("pv") as string,out v)&&v.Major>0)return true;
   }
  return false;
 }
  static string Hash14(Stream stream){
  using(var sha=System.Security.Cryptography.SHA256.Create())return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","");
 }
 static void TrustedSdk14(){
  // Pinned to the three Microsoft-signed x64 WebView2 SDK 1.0.4402.50 files checked at build time.
  string[] pinned={"E0D7CE1A7CD11F5BA3CA15986EEF8FEE405B40B72AA69D0FA98030BAA910B9E7","DA9582C0B67B8B787AC66717C7D795BD36553F42BC0B76CE3E8D339A519A69F5","AAB9CEDC175F7C4173A864E4D8B5708CCDE7A2BD5FD07EA7365E85944E6AAFF3"};
  for(int i=0;i<pinned.Length;i++)using(var data=Assembly.GetExecutingAssembly().GetManifestResourceStream(files[i+1]))
   if(data==null||Hash14(data)!=pinned[i])throw new InvalidDataException("Компонент WebView2 отличается от проверенной версии. Установка остановлена.");
 }
 static void Local14(string path){
  if(!Path.IsPathRooted(path)||path.StartsWith(@"\\")||new DriveInfo(Path.GetPathRoot(path)).DriveType!=DriveType.Fixed)throw new IOException("Нужна локальная папка.");
  for(var d=new DirectoryInfo(path);d!=null;d=d.Parent)if(d.Exists&&(d.Attributes&FileAttributes.ReparsePoint)!=0)throw new IOException("Переадресованная папка не поддерживается.");
 }
 static bool Match14(string dir14,string name){
  string path=Path.Combine(dir14,name);
  if(!File.Exists(path)||(File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)return false;
  using(var data=Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
  using(var disk=File.OpenRead(path))return data!=null&&data.Length==disk.Length&&Hash14(data)==Hash14(disk);
 }
 static bool ShortcutOwned41(string path,string exe,string work){
  if(!File.Exists(path)||(File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)return false;
  dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
  dynamic item=shell.CreateShortcut(path);
  return String.Equals((string)item.TargetPath,exe,StringComparison.OrdinalIgnoreCase)&&String.Equals((string)item.WorkingDirectory,work,StringComparison.OrdinalIgnoreCase)&&String.IsNullOrEmpty((string)item.Arguments);
 }
 static void CreateShortcut41(string path,string exe,string work){
  Local14(Path.GetDirectoryName(path));Local14(work);
  if(File.Exists(path)||Directory.Exists(path))throw new IOException("Shortcut destination occupied.");
  dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
  dynamic shortcut=shell.CreateShortcut(path);shortcut.TargetPath=exe;shortcut.WorkingDirectory=work;shortcut.Save();
  if(!ShortcutOwned41(path,exe,work))throw new IOException("Shortcut verification failed.");
 }
 static void RemoveShortcut41(string path,string exe,string work){
  Local14(Path.GetDirectoryName(path));
  if(ShortcutOwned41(path,exe,work))File.Delete(path);
 }
 static bool SelfCopy41(string path){
  if(!File.Exists(path)||(File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)return false;
  using(var a=File.OpenRead(self))using(var b=File.OpenRead(path))return a.Length==b.Length&&Hash14(a)==Hash14(b);
 }
 static void CleanupPayload41(string target){
  if(!Directory.Exists(target))return;
  Local14(target);var u=Path.Combine(target,"Uninstall.exe");
  if(SelfCopy41(u))File.Delete(u);
  Remove(target);
 }
 static void ProbeRemove41(string target){
  Local14(target);
  foreach(string name in files){
   var p=Path.Combine(target,name);
   if(!Match14(target,name))continue;
   using(File.Open(p,FileMode.Open,FileAccess.Read,FileShare.None)){}
  }
 }

 static void Extract(string target){
  if(Directory.Exists(target))throw new IOException("Папка уже существует. Удалите прежнюю сборку через настройки Windows.\n"+target);
  Local14(target);TrustedSdk14();Directory.CreateDirectory(target);Local14(target);
  foreach(string name in files)
   using(var src=Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
   using(var dst=new FileStream(Path.Combine(target,name),FileMode.CreateNew))src.CopyTo(dst);
  foreach(string name in files)if(!Match14(target,name))throw new IOException("Не удалось сверить файл "+name);
 }
 static void Remove(string target){
  Local14(target);foreach(string f in files)if(Match14(target,f))File.Delete(Path.Combine(target,f));
  if(Directory.GetFileSystemEntries(target).Length==0)Directory.Delete(target);
 }
 static bool Ask(string text){return MessageBox.Show(text,BetaIdentity41.Name,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes;}
 static bool OwnedRegistry(string exe){
  using(var k=Registry.CurrentUser.OpenSubKey(key)){Guid installId;return k!=null&&Guid.TryParseExact(k.GetValue("InstallOwner41") as string,"N",out installId)&&String.Equals(k.GetValue("InstallLocation") as string,dir,StringComparison.OrdinalIgnoreCase)&&String.Equals(k.GetValue("DisplayIcon") as string,exe,StringComparison.OrdinalIgnoreCase)&&String.Equals(k.GetValue("DisplayName") as string,BetaIdentity41.Name,StringComparison.Ordinal);}
 }
 static bool ExistsKey(){using(var k=Registry.CurrentUser.OpenSubKey(key))return k!=null;}
 // Native creation disposition avoids opening and overwriting a competing existing registration.
 [System.Runtime.InteropServices.DllImport("advapi32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode,SetLastError=true)]
 static extern int RegCreateKeyEx(Microsoft.Win32.SafeHandles.SafeRegistryHandle parent,string subkey,int reserved,string cls,int options,int access,IntPtr security,out Microsoft.Win32.SafeHandles.SafeRegistryHandle created,out int disposition);
 static RegistryKey CreateFreshKey41(){
  Microsoft.Win32.SafeHandles.SafeRegistryHandle h;int disposition;
  int result=RegCreateKeyEx(Registry.CurrentUser.Handle,key,0,null,0,0x2001F,IntPtr.Zero,out h,out disposition);
  if(result!=0){if(h!=null)h.Dispose();throw new System.ComponentModel.Win32Exception(result);}
  if(disposition!=1){h.Dispose();throw new IOException("Uninstall registry ID already occupied.");}
  return RegistryKey.FromHandle(h);
 }
 static void InstallLocal41(string target,string shortcut,string exe){
  InstallPayload41(target);
  try{CreateShortcut41(shortcut,exe,target);}catch{
   try{RemoveShortcut41(shortcut,exe,target);}catch{}
   try{CleanupPayload41(target);}catch{}
   throw;
  }
 }
 static void InstallPayload41(string target){
  Local14(target);
  if(File.Exists(target)||Directory.Exists(target))throw new IOException("Destination occupied.");
  string stage=target+".stage-"+Guid.NewGuid().ToString("N");Local14(stage);
  try{Extract(stage);File.Copy(self,Path.Combine(stage,"Uninstall.exe"),false);
  // Same parent; Directory.Move refuses an occupied destination, never overwrites.
  Local14(stage);Local14(target);Directory.Move(stage,target);}catch{try{CleanupPayload41(stage);}catch{}throw;}
 }
#if QA_SETUP41
 static void AssertFixture41(string log,bool condition,string name){
  File.AppendAllText(log,(condition?"PASS ":"FAIL ")+name+"\n");if(!condition)throw new IOException(name);
 }
 static int Fixture41(){
  var root=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"InstallFixture-"+Guid.NewGuid().ToString("N"));
  Local14(root);Directory.CreateDirectory(root);
  var log=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"SetupFixture41.log");
  try{
   var d=Path.Combine(root,"App");var menu=Path.Combine(root,"Menu");Directory.CreateDirectory(menu);
   var exe=Path.Combine(d,"LUMAKI.exe");var shortcut=BetaIdentity41.Link(menu);
   InstallLocal41(d,shortcut,exe);
   AssertFixture41(log,Directory.Exists(d)&&Array.TrueForAll(files,n=>Match14(d,n))&&SelfCopy41(Path.Combine(d,"Uninstall.exe")),"actual stage and atomic move with 14 exact payloads");
   AssertFixture41(log,File.Exists(shortcut)&&ShortcutOwned41(shortcut,exe,d),"actual WScript Shell shortcut target working directory arguments");
   bool refused=false;try{InstallPayload41(d);}catch(IOException){refused=true;}
   AssertFixture41(log,refused&&Match14(d,"LUMAKI.exe"),"existing target refused; payload unchanged");
   refused=false;try{CreateShortcut41(shortcut,Path.Combine(root,"never.exe"),root);}catch(IOException){refused=true;}
   AssertFixture41(log,refused&&ShortcutOwned41(shortcut,exe,d),"existing shortcut refused and unchanged");
   var rollback=Path.Combine(root,"RollbackApp");refused=false;
   try{InstallLocal41(rollback,shortcut,Path.Combine(rollback,"LUMAKI.exe"));}catch(IOException){refused=true;}
   AssertFixture41(log,refused&&!Directory.Exists(rollback)&&ShortcutOwned41(shortcut,exe,d),"actual install failure rolls back only new payload; occupied link unchanged");
   refused=false;
   using(var hold=File.Open(exe,FileMode.Open,FileAccess.Read,FileShare.None)){try{ProbeRemove41(d);}catch(IOException){refused=true;}}
   AssertFixture41(log,refused&&Match14(d,"LUMAKI.exe"),"locked executable refuses uninstall preflight, files retained");
   string foreign=Path.Combine(menu,"Foreign.lnk");CreateShortcut41(foreign,exe,d);
   RemoveShortcut41(foreign,Path.Combine(root,"foreign.exe"),root);
   AssertFixture41(log,File.Exists(foreign),"foreign shortcut retained");
   ProbeRemove41(d);
   var keep=Path.Combine(d,"unrecognized.keep");File.WriteAllText(keep,"do not remove");
   var mod=Path.Combine(d,"README.txt");File.WriteAllText(mod,"modified synthetic payload");
   RemoveShortcut41(shortcut,exe,d);CleanupPayload41(d);
   AssertFixture41(log,!File.Exists(shortcut)&&!File.Exists(exe)&&!File.Exists(Path.Combine(d,"Uninstall.exe")),"owned shortcut and exact payload removed in fixture");
   AssertFixture41(log,File.Exists(foreign)&&File.ReadAllText(keep)=="do not remove"&&File.ReadAllText(mod)=="modified synthetic payload","unknown and modified files retained");
   File.AppendAllText(log,"DONE no actual Registry or installed Windows profile modified\n");return 0;
  }catch(Exception e){File.AppendAllText(log,"ERROR "+e.ToString()+"\n");return 1;}
 }
#endif

 [STAThread] static int Main(string[] args){
  try{using(var id=System.Security.Principal.WindowsIdentity.GetCurrent())if(new System.Security.Principal.WindowsPrincipal(id).IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator))return 3;}catch{return 3;}
  #if QA_SETUP41
   if(args.Length==1&&args[0]=="--install-fixture")return Fixture41();
#endif
   if(args.Length!=0&&(args.Length!=1||(args[0]!="--extract-test"&&args[0]!="--uninstall")))return 2;
  bool test=args.Length==1&&args[0]=="--extract-test";
  try{
   BetaIdentity41.RequireDistinct(BetaIdentity41.Local,BetaIdentity41.Programs);
   if(test){
    var basePath=AppDomain.CurrentDomain.BaseDirectory;
    InstallPayload41(Path.Combine(basePath,"ExtractTest"));
    // Read-only plan of the exact paths used by normal installer; no registry/shortcut/profile writes.
    using(var f=new StreamWriter(new FileStream(Path.Combine(basePath,"ExtractTest-identity.txt"),FileMode.CreateNew)))f.WriteLine("INSTALL="+dir+"\r\nDATA="+BetaIdentity41.Profile+"\r\nLINK="+link+"\r\nKEY="+key+"\r\nPROTOCOL_REGISTRATION=disabled");
    return 0;
   }
   Local14(dir);Local14(Path.GetDirectoryName(link));BetaIdentity41.CheckProfile(BetaIdentity41.Profile);
   string uninstall=Path.Combine(dir,"Uninstall.exe"),exe=Path.Combine(dir,"LUMAKI.exe");
   if(args.Length==1&&args[0]=="--uninstall"){
    if(!String.Equals(self,uninstall,StringComparison.OrdinalIgnoreCase)||!OwnedRegistry(exe))return 2;
    if(!Ask("Удалить только LUMAKI Open Source Preview? Тестовый профиль останется в "+BetaIdentity41.Profile+"."))return 0;
    TrustedSdk14();ProbeRemove41(dir);Remove(dir);RemoveShortcut41(link,exe,dir);
    Registry.CurrentUser.DeleteSubKey(key,false);
    File.Move(self,Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")+".tmp"));
    if(Directory.GetFileSystemEntries(dir).Length==0)Directory.Delete(dir);
    return 0;
   }
   Requirements22();if(!Runtime())throw new IOException("Microsoft Edge WebView2 Runtime Evergreen x64 required.");
   if(Directory.Exists(dir)||File.Exists(dir)||File.Exists(link)||Directory.Exists(link)||ExistsKey())throw new IOException("Open Source Preview уже существует или имя занято. Удалите только прежнюю Beta через Windows; основной LUMAKI не изменяется.");
   if(!Ask("Неподписанная тестовая сборка. Проверяйте источник и SHA-256.\n\nУстановить LUMAKI Open Source Preview отдельно? Старые файлы и профиль не копируются.\n"+dir+"\nНовый профиль: "+BetaIdentity41.Profile))return 0;
   // Refuse to replace any existing installation or shortcut; no upgrade or migration.
   if(Directory.Exists(dir)||File.Exists(dir)||File.Exists(link)||Directory.Exists(link)||ExistsKey())throw new IOException("Open Source Preview destination already occupied.");
   bool payloadReady=false;string nonce41=Guid.NewGuid().ToString("N");
   try{
    InstallLocal41(dir,link,exe);payloadReady=true;
    if(ExistsKey())throw new IOException("Open Source Preview uninstall identity already exists.");
    using(var k=CreateFreshKey41()){
     k.SetValue("InstallOwner41",nonce41);
     k.SetValue("DisplayName",BetaIdentity41.Name);k.SetValue("DisplayVersion",BetaIdentity41.Version);
     k.SetValue("DisplayIcon",exe);k.SetValue("InstallLocation",dir);
     k.SetValue("UninstallString","\""+uninstall+"\" --uninstall");k.SetValue("NoModify",1);k.SetValue("NoRepair",1);
    }
   }catch{
    try{bool mine;using(var k=Registry.CurrentUser.OpenSubKey(key))mine=k!=null&&String.Equals(k.GetValue("InstallOwner41") as string,nonce41,StringComparison.Ordinal);if(mine)Registry.CurrentUser.DeleteSubKey(key,false);}catch{}
    if(payloadReady){try{RemoveShortcut41(link,exe,dir);}catch{}try{CleanupPayload41(dir);}catch{}}
    throw;
   }
   MessageBox.Show("Open Source Preview установлена отдельно. Запустите LUMAKI Open Source Preview из меню «Пуск». Основной браузер не изменён.",BetaIdentity41.Name);return 0;
  }catch(Exception e){
   // Do not remove any unknown directory or registry key after partial failure. Report the exact exception instead.
   if(!test)MessageBox.Show(e.Message+"\nЕсли операция завершилась частично, не удаляйте основной LUMAKI.",BetaIdentity41.Name);
   return 1;
  }
 }
}
