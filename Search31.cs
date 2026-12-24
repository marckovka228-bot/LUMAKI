// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;
partial class Browser{
 class Engine31{
  public string name,key,url;
  public string Compile(string term){return url.Replace("{q}",Uri.EscapeDataString(term));}
  public string Line(){return name+"\t"+key+"\t"+url;}
 }
 readonly string[] quick31={"d","g","b","y"};
 List<Engine31> custom31=new List<Engine31>();Engine31 chosen31;
 string Preferred31{get{return chosen31==null?providers[engine]:chosen31.name;}}
 string enginesFile31{get{return Path.Combine(folder,"engines31.txt");}}
 bool ValidEngine31(Engine31 e){
  if(e==null||e.name.Length<1||e.name.Length>26||e.name.Trim()!=e.name||!Regex.IsMatch(e.name,@"\A[\p{L}\p{Nd} ._+-]+\z")||
   providers.Contains(e.name,StringComparer.OrdinalIgnoreCase)||!Regex.IsMatch(e.key,@"\A[a-z][a-z0-9]{0,7}\z")||quick31.Contains(e.key))return false;
  string s=e.url;
  if(s.Length>700||s.Contains("..")||!s.StartsWith("https://",StringComparison.Ordinal)||s.Any(c=>c<=32||c>126||"\\#@<>\"".Contains(c))||s.IndexOf("{q}",StringComparison.Ordinal)<0||
    s.IndexOf("{q}",StringComparison.Ordinal)!=s.LastIndexOf("{q}",StringComparison.Ordinal)||s.Replace("{q}","").IndexOfAny(new[]{'{','}'})>=0||Regex.IsMatch(s,"%(?![a-fA-F0-9]{2})"))return false;
  Uri u;
  if(!Uri.TryCreate(s.Replace("{q}","probe"),UriKind.Absolute,out u)||u.Scheme!="https"||u.UserInfo!=""||!u.IsDefaultPort||u.HostNameType!=UriHostNameType.Dns||!u.Host.Contains(".")||u.Host.EndsWith(".")||u.IsLoopback)return false;
  int q=s.IndexOf('?');if(q<=8||s.Substring(0,q).Contains("{q}"))return false;
  var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  foreach(var pair in s.Substring(q+1).Split('&')){
   int eq=pair.IndexOf('=');if(eq<1)return false;
   var name=pair.Substring(0,eq);var value=pair.Substring(eq+1);
   if(!Regex.IsMatch(name,@"\A[A-Za-z0-9._-]+\z")||!names.Add(name)||Regex.IsMatch(name,"token|auth|password|secret|key|session|signature",RegexOptions.IgnoreCase)||
    value!="{q}"&&!Regex.IsMatch(value,@"\A[a-zA-Z0-9_.~-]*\z"))return false;
  }
  return true;
 }
 bool ValidList31(List<Engine31> list,string preferred){
  return list.Count<=10&&list.All(ValidEngine31)&&list.Select(e=>e.key).Distinct().Count()==list.Count&&list.Select(e=>e.name).Distinct(StringComparer.OrdinalIgnoreCase).Count()==list.Count&&(preferred==""||list.Any(e=>e.key==preferred));
 }
 void Init31(){
  B("Identity31").Click+=delegate{ShowPanel(32);};
  if(priv)return;
  try{
   if(!File.Exists(enginesFile31)||!PlainFile16(enginesFile31)||new FileInfo(enginesFile31).Length>12288)return;
   var lines=File.ReadAllLines(enginesFile31);if(lines.Length<1||lines.Length>11||!lines[0].StartsWith("V1:"))return;
   string pref=lines[0].Substring(3);
   var list=new List<Engine31>();
   foreach(var line in lines.Skip(1)){
    var fields=line.Split('\t');if(fields.Length!=3)return;
    list.Add(new Engine31{name=fields[0],key=fields[1],url=fields[2]});
   }
   if(ValidList31(list,pref))SetSearch31(list,pref);
  }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 void SetSearch31(List<Engine31> list,string pref){
  custom31=list.ToList();chosen31=custom31.FirstOrDefault(e=>e.key==pref);
  UpdateProvider();Get<TextBlock>("Hint").Text="Поиск "+Preferred31+" или адрес сайта";
 }
 bool CommitSearch31(List<Engine31> list,string preferred){
  if(priv||!ValidList31(list,preferred))return false;
  try{
   if(!PlainFile16(enginesFile31))return false;
   Write16(enginesFile31,"V1:"+preferred+"\n"+String.Join("\n",list.Select(e=>e.Line())));
  }catch(Exception){return false;}
  foreach(var b in windows.Where(b=>!b.priv&&b.folder==folder))b.SetSearch31(list,preferred);
  return true;
 }
 string SearchUrl31(string text){return chosen31!=null?chosen31.Compile(text):engines[engine]+Uri.EscapeDataString(text);}
 string Alias31(string s){
  int space=s.IndexOf(' ');if(space<=1)return null;
  string key=s.Substring(1,space-1).ToLowerInvariant(),term=s.Substring(space+1).Trim();
  if(!Regex.IsMatch(key,@"\A[a-z][a-z0-9]{0,7}\z"))return null;
  if(term.Length==0)return null;
  int index=Array.IndexOf(quick31,key);
  if(index>=0)return engines[index]+Uri.EscapeDataString(term);
  var e=custom31.FirstOrDefault(p=>p.key==key);return e==null?null:e.Compile(term);
 }
 void MenuSearch31(ContextMenu menu){
  foreach(var e in custom31){
   var choice=Choice(e.name+"  ·  !"+e.key,()=>{if(custom31.Contains(e)&&!CommitSearch31(custom31,e.key))NoteError31();});
   choice.IsChecked=chosen31==e;choice.ToolTip=new Uri(e.url).IdnHost;menu.Items.Add(choice);
  }
  menu.Items.Add(Choice("Настроить поиск…",()=>ShowPanel(33)));
 }
 void NoteError31(){MessageBox.Show(w,"Настройку не удалось записать. Предыдущий выбор сохранён.","LUMAKI");}
 void SearchPanel31(){
  Get<TextBlock>("PanelTitle").Text="Поисковики";Items.Children.Clear();if(priv)return;
  Note("Сейчас · "+Preferred31).Foreground=Ink("#80EDBC");
  Note("Команды в обеих строках: !d DuckDuckGo, !g Google, !b Bing, !y Яндекс. Например, !g рисунок.");
  if(custom31.Count<10)Row("＋   Добавить поисковик",()=>Editor31(null));
  foreach(var e in custom31){
   Note(new Uri(e.url).IdnHost+"  ·  !"+e.key);
   Row((chosen31==e?"✓  ":"")+e.name,()=>{if(!CommitSearch31(custom31,e.key))NoteError31();else ShowPanel(33);});
   Row("Изменить или удалить…",()=>Editor31(e));
  }
  if(custom31.Count>0)Row("Вернуть стандартные…",()=>Delete31(null));
 }
 void Delete31(Engine31 e){
  Items.Children.Clear();Note(e==null?"Удалить все свои поисковики и вернуть DuckDuckGo?":"Удалить «"+e.name+"»?");
  Row("Отмена",()=>ShowPanel(33));
  Row("Подтвердить удаление",()=>{
   var kept=custom31.Where(x=>e!=null&&x!=e).ToList();
   if(!CommitSearch31(kept,e==null||chosen31==null||chosen31==e?"":chosen31.key)){NoteError31();return;}
   if(e==null)ChooseEngine(0);ShowPanel(33);
  });
 }
 TextBox Input31(string label,string value,int max){
  Note(label);
  var box=new TextBox{Text=value,MaxLength=max,Margin=new Thickness(4,0,4,2),Padding=new Thickness(8,6,8,6),MinHeight=32,Background=Ink("#302E40"),TextWrapping=TextWrapping.Wrap,MaxHeight=97,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
  AutomationProperties.SetName(box,label);Items.Children.Add(box);return box;
 }
 void Editor31(Engine31 old){
  Items.Children.Clear();Get<ScrollViewer>("SideScroll").ScrollToTop();
  var name=Input31("Название",old==null?"":old.name,26);
  var key=Input31("Команда без ! · латиница и цифры",old==null?"":old.key,8);
  var url=Input31("Адрес · https://example.org/?q={q}",old==null?"":old.url,700);
  Note("Только HTTPS. Запрос отправляется выбранному сайту при поиске. Не вставляйте ключи или личные ссылки.");
  var warning=Note("");warning.Foreground=Ink("#FF99BF");
  Row("Сохранить",()=>{
   var e=new Engine31{name=name.Text.Trim(),key=key.Text.Trim().ToLowerInvariant(),url=url.Text.Trim()};
   var list=custom31.Where(x=>x!=old).ToList();list.Add(e);
   string pref=chosen31==null?"":chosen31==old?e.key:chosen31.key;
   if(!ValidEngine31(e)){warning.Text="Проверьте имя, команду и адрес. Нужен один параметр вида q={q}.";return;}
   if(!ValidList31(list,pref)){warning.Text="Имя или команда уже заняты.";return;}
   if(!CommitSearch31(list,pref)){NoteError31();return;}ShowPanel(33);
  });
  Row("Отмена",()=>ShowPanel(33));if(old!=null)Row("Удалить…",()=>Delete31(old));name.Focus();
 }
}