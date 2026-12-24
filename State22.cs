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

using System.Threading.Tasks;
using System.Security.Cryptography;
partial class Browser {


 readonly HashSet<string> trouble22=new HashSet<string>(),hold22=new HashSet<string>();
 readonly Dictionary<string,string> known22=new Dictionary<string,string>();
 string[] Keys22(){return new[]{FileName(0),FileName(1),FileName(1)+".groups",Archive15,LookFile10};}
 bool Key22(string path){return Keys22().Contains(path);}
 void Warn22(string path){
  if(priv)return;
  trouble22.Add(path);
  if(w!=null){B("Menu").ToolTip="Не удалось прочитать или записать данные · Поддержка";B("Menu").Foreground=Ink("#FFBE70");}
 }
 static bool Valid22(string name,string[] rows,bool backup){
  if(rows.Length>20000)return false;
  if(name=="looks10.txt"){
   if(rows.Length!=2)return false;
   int[] max={2,5,2,2,32,100,1,2,1},edge={4,100,26,2,360};
   foreach(string line in rows){
    var a=line.Split(',');if(a.Length!=29)return false;
    for(int i=0;i<29;i++){int n;if(!int.TryParse(a[i],out n)||n<0||n>(i<9?max[i]:edge[(i-9)%5])||i==4&&n<12)return false;}
   }
   return true;
  }
  bool groups=name.EndsWith(".groups"),sets=name=="collections15.tsv";
  if(name=="links.tsv"&&rows.Length>8)return false;
  foreach(string line in rows){
   var a=line.Split('\t');
   DateTime parsed26;if(groups?a.Length!=3:sets?a.Length<4||a.Length>6||a[0].Trim()==""||a.Length==6&&!Date26(a[5],out parsed26):a.Length<2||a.Length>4)return false;
   string url=a[groups?0:sets?3:1];
   if(!Web(url)||backup&&!PortableUrl16(url))return false;
  }
  return true;
 }
 static string[] Rows22(string text){
  if(text.Length==0)return new string[0];
  var lines=text.Replace("\r\n","\n");if(lines.EndsWith("\n"))lines=lines.Substring(0,lines.Length-1);
  return lines.Split('\n');
 }
 static string ReadText22(string path){
  Require16(PlainFile16(path));using(var input=File.OpenRead(path)){
   Require16(input.Length<=16777216);
   using(var r=new StreamReader(input,new System.Text.UTF8Encoding(false,true),false)){
    string t=r.ReadToEnd().TrimStart('\uFEFF');Require16(!t.Contains("\0"));return t;
   }
  }
 }
 static string Stamp22(string text){return Digest16(utf16safe.GetBytes(text));}
 static byte[] Identity22(string path){return utf16safe.GetBytes("LUMAKI/22/"+Path.GetFileName(path));}
 static string Copy22(string path){
  string file=path+".safe22";
  if(!File.Exists(file))return null;
  string data=ReadText22(file);
  var raw=ProtectedData.Unprotect(Convert.FromBase64String(data),Identity22(path),DataProtectionScope.CurrentUser);
  string text=utf16safe.GetString(raw);Require16(text.Length!=0&&Valid22(Path.GetFileName(path),Rows22(text),true));return text;
 }
 void Mirror22(string path,string value){
  if(priv||!Key22(path))return;
  string file=path+".safe22";Require16(PlainFile16(file));
  if(value==""||utf16safe.GetByteCount(value)>4194304||!Valid22(Path.GetFileName(path),Rows22(value),true)){
   if(File.Exists(file))File.Delete(file);return;
  }
  var data=ProtectedData.Protect(utf16safe.GetBytes(value),Identity22(path),DataProtectionScope.CurrentUser);
  Write16(file,Convert.ToBase64String(data));
 }
 FileStream Lock22(){var f=Path.Combine(folder,"state22.lock");Require16(PlainFile16(f));return File.Open(f,FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);}
 void Observe22(string path,string text){
  foreach(var b in windows.Concat(new[]{this}).Distinct().Where(q=>!q.priv&&q.folder==folder))
   b.known22[path]=Stamp22(text);
 }
 string[] Load22(string path){
  if(priv)return new string[0];
  try{
   string value=ReadText22(path);Require16(path!=LookFile10||value.Length<=2048);var rows=Rows22(value);
   if(!Valid22(Path.GetFileName(path),rows,false))throw new InvalidDataException();
   known22[path]=Stamp22(value);
   if(Key22(path)&&File.Exists(path+".safe22")){
    try{
     string backup=Copy22(path);
     if(backup!=value){Warn22(path);if(path==LookFile10||backup.StartsWith(value,StringComparison.Ordinal))hold22.Add(path);}
    }catch{Warn22(path);}
   }
   return rows;
  }catch{Warn22(path);hold22.Add(path);return new string[0];}
 }
 void Persist22(string path,string value,bool restore=false){
  if(priv)return;
  Require16(PlainFile16(path)&&utf16safe.GetByteCount(value)<=16777216&&Valid22(Path.GetFileName(path),Rows22(value),false));
  if(!restore&&hold22.Contains(path)&&value!="")throw new InvalidDataException();
  bool exists=File.Exists(path);string old=null;
  if(exists&&!restore){
   if(value!=""||!hold22.Contains(path))old=ReadText22(path);
   string known;if(value!=""&&known22.TryGetValue(path,out known)&&known!=Stamp22(old))throw new IOException();
  }
  if(Key22(path)){
   string copy=path+".safe22";Require16(PlainFile16(copy));
   if(!restore&&old==value&&value!=""&&File.Exists(copy)&&!trouble22.Contains(path))return;
   if(!restore&&File.Exists(copy)&&value=="")File.Delete(copy);
   if(!restore&&File.Exists(path+".damaged22")&&PlainFile16(path+".damaged22"))File.Delete(path+".damaged22");
  }
  if(old!=value||restore)Write16(path,value);
  Observe22(path,value);hold22.Remove(path);
  try{Mirror22(path,value);trouble22.Remove(path);}catch{Warn22(path);if(File.Exists(path+".safe22")&&PlainFile16(path+".safe22"))File.Delete(path+".safe22");}
 }
 void WriteState22(string path,string value){
  try{using(Lock22())Persist22(path,value);}catch{Warn22(path);throw;}
 }
 void ImportDone22(Dictionary<string,string> files){
  foreach(var pair in files.Where(x=>Key22(x.Key))){
   try{Observe22(pair.Key,pair.Value);hold22.Remove(pair.Key);Mirror22(pair.Key,pair.Value);}catch{Warn22(pair.Key);}
  }
 }
 void Restore22(string path){
  Require16(!priv&&Key22(path)&&trouble22.Contains(path)&&!windows.Any(q=>q!=this&&q.folder==folder&&!q.priv));
  using(Lock22()){
   var copy=Copy22(path);Require16(copy!=null&&PlainFile16(path)&&File.Exists(path));
   var damaged=path+".damaged22";
   if(!File.Exists(damaged))File.Copy(path,damaged,false);
   else throw new IOException();
   Persist22(path,copy,true);
  }
  if(path==LookFile10){
   var rows=Load22(path);if(rows.Length==2){styles10=rows.Select(r=>r.Split(',').Select(int.Parse).ToArray()).ToArray();theme=style10[0];compact=style10[8]==1;Apply();}
  }else if(path!=Archive15){
   int i=path==FileName(0)?0:1;lists[i].Clear();ReadList22(i);index15=null;if(i==0)Pins();else{Bar();RefreshStar();}
  }
 }
 string Report22(){
  var v=typeof(Browser).Assembly.GetName().Version.ToString(3);Version version;
  string engineVersion="unknown";try{if(Version.TryParse(CoreWebView2Environment.GetAvailableBrowserVersionString().Split(' ')[0],out version))engineVersion=version.ToString();}catch{}
  int count=0;if(!priv)foreach(var key in Keys22())try{if(File.Exists(key)&&Copy22(key)!=null)count++;}catch{}
  return "LUMAKI "+v+"\r\nWebView2 "+engineVersion+"\r\nАрхитектура "+(Environment.Is64BitProcess?"x64":"x86")+"\r\nРезервных файлов "+count+"\r\nОшибок текущего сеанса "+trouble22.Count;
 }
 void Support22(){
  Get<TextBlock>("PanelTitle").Text="Поддержка";
  string report=Report22();Note(report).Foreground=Ink("#67F5A4");
  if(priv){Note("Проверка файлов доступна в обычном окне.");return;}
  Note("Одна локальная копия на файл. Защита Windows привязана к вашей учётной записи. История, сеанс и списки с потенциально секретными адресами не дублируются.");
  string[] labels={"Ссылки","Закладки","Папки закладок","Подборки","Оформление"};int i=0;
  foreach(var key in Keys22()){
   string path=key;bool available=false;
   try{available=File.Exists(path)&&Copy22(path)!=null;}catch{}
   bool issue=trouble22.Contains(path);string label=labels[i++];
   Note(label+" · "+(issue?"проверьте файл":available?"копия доступна":"нет копии"));
   if(issue&&available)Row("Восстановить · "+label,()=>{
    if(MessageBox.Show(w,"Заменить файл локальной копией? Изменения могут быть потеряны. Исходный файл останется рядом до следующего сохранения.","Восстановление",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
    try{Restore22(path);ShowPanel(27);}catch{Note("Оставьте одно окно и проверьте доступ. Повторное повреждение требует ручной проверки.");}
   });
  }
  if(trouble22.Contains(FileName(2)))Note("Журнал · ошибка чтения или записи.");
  if(trouble22.Contains(FileName(3))||trouble22.Contains(FileName(3)+".groups"))Note("Сеанс · ошибка чтения или записи.");
  if(trouble22.Count>0)Note("Часть данных недоступна или не сохранена. Проверьте место и права доступа, закройте другие копии браузера. Повреждённая история не восстанавливается.");
  Row("Сохранить сводку…",()=>{
   var dlg=new Microsoft.Win32.SaveFileDialog{Filter="Текст|*.txt",FileName="LUMAKI-support.txt",OverwritePrompt=false};
   if(dlg.ShowDialog(w)!=true)return;
   try{Require16(dlg.FileName.EndsWith(".txt",StringComparison.OrdinalIgnoreCase)&&SafeTarget12(dlg.FileName)&&CheckFolder14(Path.GetDirectoryName(dlg.FileName)));
    using(var f=new FileStream(dlg.FileName,FileMode.CreateNew))using(var sw=new StreamWriter(f))sw.Write(report);
   }catch{Note("Выберите новое имя на локальном диске.");}
  });
  Note("В файл попадут только пять строк сводки вверху. Ничего не отправляется.");
 }
}