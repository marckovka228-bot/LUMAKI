// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;
using System.Windows.Media;
using Microsoft.Web.WebView2.Core;
partial class Browser {

 static string Host23(string host){
  if(String.IsNullOrEmpty(host)||host.Length>254)return "";
  if(host.EndsWith(".",StringComparison.Ordinal))host=host.Substring(0,host.Length-1);
  if(host.Length==0||host.EndsWith(".",StringComparison.Ordinal))return "";
  bool unicode=false;
  foreach(char c in host){if(c>127)unicode=true;else if(!(c>='0'&&c<='9'||c>='A'&&c<='Z'||c>='a'&&c<='z'||c=='-'||c=='.'))return "";}
  try{
   if(unicode||host.IndexOf("xn--",StringComparison.OrdinalIgnoreCase)>=0){
    var map=new System.Globalization.IdnMapping{UseStd3AsciiRules=true};
    host=map.GetAscii(host);
    if(!String.Equals(map.GetAscii(map.GetUnicode(host)),host,StringComparison.OrdinalIgnoreCase))return "";
   }
   host=host.ToLowerInvariant();
   if(Domain09(host))return host;
   IPAddress ip;
   return IPAddress.TryParse(host,out ip)&&ip.AddressFamily==AddressFamily.InterNetwork&&ip.ToString()==host?host:"";
  }catch(ArgumentException){return "";}
 }
 static string Origin23(string url){
  Uri u;if(!Web(url)||!Uri.TryCreate(url,UriKind.Absolute,out u))return "";
  try{
   var h=u.IdnHost;
   if(u.HostNameType==UriHostNameType.IPv6){
    if(h.Contains("%"))return "";
    h="["+IPAddress.Parse(h.Trim('[',']')).ToString()+"]";
   }else if(!h.Equals("localhost",StringComparison.OrdinalIgnoreCase)){
    h=Host23(h);if(h=="")return "";
   }
   return u.Scheme+"://"+h+(u.IsDefaultPort?"":":"+u.Port);
  }catch{return "";}
 }
 partial class Network09{
  public readonly HashSet<string> typedAllow23=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  public int skipped23,accepted23;public long revision23;
  static readonly Dictionary<string,string> types23=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase){
   {"image","$image"},{"script","$script"},{"stylesheet","$stylesheet"},{"css","$stylesheet"},
   {"font","$font"},{"media","$media"},{"xhr","$xmlhttprequest"},{"xmlhttprequest","$xmlhttprequest"},{"ping","$ping"}
  };
  public int malformed24,options24,ambiguous24,conditional24,cosmetic24,other24,duplicate24;
  static readonly string[] known24=types23.Values.Distinct().ToArray();
  bool Skip24(ref int n){n++;return false;}
  public string Reasons24(){
   return "Неизвестные параметры · "+options24+"\nПротиворечия · "+ambiguous24+"\nДомен или адрес · "+malformed24+"\nУсловия списка · "+conditional24+"\nКосметика и её повторы · "+cosmetic24+"\nПовторы сетевых правил · "+duplicate24+"\nПрочие формы · "+other24;
  }
  bool Rule23(string s,bool white){
    bool accepted;if(ExtendedRule40(s,white,out accepted))return accepted;
   int start=white?4:2,end=s.IndexOf('^',start);if(end<=start)return Skip24(ref malformed24);
   string h=Host23(s.Substring(start,end-start));if(h=="")return Skip24(ref malformed24);
   if(end+1==s.Length)return (white?allow:deny).Add(h)||Skip24(ref duplicate24);
   if(s[end+1]!='$'||s.Length-end>128)return Skip24(ref options24);
   var parts=s.Substring(end+2).Split(',');if(parts.Length>14)return Skip24(ref options24);
   int include=0,exclude=0;
   foreach(string name in parts){
    bool negative=name.StartsWith("~",StringComparison.Ordinal);
    string mapped;if(!types23.TryGetValue(negative?name.Substring(1):name,out mapped))return Skip24(ref options24);
    int bit=1<<Array.IndexOf(known24,mapped);
    if(negative)exclude|=bit;else include|=bit;
   }
   if((include&exclude)!=0)return Skip24(ref ambiguous24);
   int mask=(include==0?(1<<known24.Length)-1:include)&~exclude;
   if(mask==0)return Skip24(ref ambiguous24);
   var target=white?typedAllow23:typed;
   bool added=false;
   for(int i=0;i<known24.Length;i++)if((mask&(1<<i))!=0)added|=target.Add(known24[i]+h);
   return added||Skip24(ref duplicate24);
  }
  public bool Matches23(string host,string kind){
   if(host.Length==0)return false;
   bool hit=hosts.Contains(host);
   bool ip=char.IsDigit(host[host.Length-1]);
   while(true){
    if(allow.Contains(host)||kind!=null&&typedAllow23.Contains(kind+host))return false;
    if(!hit&&(deny.Contains(host)||adHosts.Contains(host)||kind!=null&&typed.Contains(kind+host)))hit=true;
    if(ip)break;
    int dot=host.IndexOf('.');if(dot<0)break;host=host.Substring(dot+1);
   }
   return hit;
  }
  public string Stats23(){
   return "Домены · "+deny.Count+"   Hosts · "+hosts.Count+"\nПо типу запроса · "+typed.Count+"\nИсключения · "+allow.Count+" общих, "+typedAllow23.Count+" по типу\nПринято строк · "+accepted23+"\nПропущено · "+skipped23;
  }
  public void Version23(string row){
   if(!row.StartsWith("! Version: ",StringComparison.Ordinal))return;
   var token=row.Substring(11);DateTime parsed;
   if(!DateTime.TryParseExact(token,"yyyyMMddHHmm",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out parsed)||revision23!=0)throw new InvalidDataException();
   revision23=long.Parse(token,System.Globalization.CultureInfo.InvariantCulture);
  }
 }
 bool Paused23(Tab t,string top){return t!=null&&top!=""&&t.Pause23==top;}
 void Toggle23(Tab t,string top){
  if(t==null||t!=current||top==""||top!=Active08()||!blockAds||exceptions08.Contains(top))return;
  t.Pause23=Paused23(t,top)?"":top;Shield08();
 }
 void Count23(Tab t){
  if(t!=current||t.Queued23)return;
  t.Queued23=true;w.Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background,new Action(()=>{
   t.Queued23=false;if(!t.Closed&&t==current&&!closing12){Shield08();}
  }));
 }
 TextBlock counter23;Tab viewed23;string displayed23;bool queuedPanel23;
 void Refresh23(){
  if(panel!=6||closing12){viewed23=null;counter23=null;return;}
  if(viewed23==current&&displayed23==Active08()){
   if(counter23!=null)counter23.Text="Заблокировано запросов · "+current.Blocked;
   return;
  }
  if(queuedPanel23)return;
  queuedPanel23=true;
  w.Dispatcher.BeginInvoke(new Action(()=>{queuedPanel23=false;if(panel==6&&!closing12&&current!=null)ShowPanel(6);}));
 }
 static byte[] Local23(string file){
  CheckDisk12(file);Require16(file.EndsWith(".txt",StringComparison.OrdinalIgnoreCase)||file.EndsWith(".bak",StringComparison.OrdinalIgnoreCase));
  using(var f=File.OpenRead(file))using(var r=new BinaryReader(f)){
   Require16(f.Length>0&&f.Length<=6000000);return r.ReadBytes((int)f.Length);
  }
 }
 static Network09 Preview23(byte[] bytes,long minimum){
  Require16(bytes.Length<=6000000);string s=utf16safe.GetString(bytes).TrimStart('\uFEFF');
  var preview=new Network09();preview.ReadBase();preview.Easy(s.Replace("\r\n","\n").TrimEnd('\n').Split('\n'));
  Require16(preview.revision23>=minimum);return preview;
 }
 async void Import23(){
     if(!FilterFixture40()){MessageBox.Show(w,FilterState40());return;}if(priv||updating09)return;
  var pick=new Microsoft.Win32.OpenFileDialog{Filter="EasyList (*.txt)|*.txt",CheckFileExists=true,Multiselect=false};
  if(pick.ShowDialog(w)!=true||updating09)return;
  updating09=true;
  try{
   string file=pick.FileName;long min=network.revision23;
   var bytes=await Task.Run(()=>Local23(file));var preview=await Task.Run(()=>Preview23(bytes,min));
   if(closing12||!w.IsVisible)return;
   if(MessageBox.Show(w,"Заменить EasyList в обычных окнах пространства?\nВерсия "+preview.revision23+"\n"+preview.Stats23()+"\n"+preview.Reasons24()+"\n\nПоддерживаются домены и типы image, script, stylesheet, font, media, xhr, ping, включая исключения ~. Для скрытия блоков — только класс или ID.\nСтатистика вместе с базовыми правилами. Происхождение файла не проверяется. Выбирайте только доверенный источник.","Импорт фильтров",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
   var next=await Task.Run(()=>Replace09(bytes));
   foreach(var b in windows.Where(q=>!q.priv&&q.folder==folder))b.network=next;
   if(!closing12&&prefs)DrawPreferences();
  }catch{if(w.IsVisible)MessageBox.Show(w,"Нужен полный локальный EasyList до 6 МБ, не старше активной версии. Проверьте файл и права доступа.");}
  finally{updating09=false;}
 }
}