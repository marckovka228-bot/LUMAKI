// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Security.Cryptography;
internal static class Sync382{
 internal static string Identity(Cloud38.Bookmark b){return (b.folder??"")+"\t"+b.url;}
 internal static bool Eligible(Cloud38.Bookmark b){
  Uri u;
  if(b==null||b.name==null||b.name.Length>256||(b.folder??"").Length>64||String.IsNullOrEmpty(b.url)||b.url.Length>2048)return false;
  if((b.name+(b.folder??"")+b.url).Any(c=>Char.IsControl(c)||Char.GetUnicodeCategory(c)==System.Globalization.UnicodeCategory.Format))return false;
  return b.url.Trim()==b.url&&!b.url.Contains("\\")&&!b.url.Contains("?")&&!b.url.Contains("#")&&
   Uri.TryCreate(b.url,UriKind.Absolute,out u)&&u.Scheme=="https"&&u.UserInfo==""&&!u.IsLoopback&&u.HostNameType==UriHostNameType.Dns;
 }
 internal static List<Cloud38.Bookmark> Combine(IEnumerable<Cloud38.Bookmark> first,IEnumerable<Cloud38.Bookmark> second,out int conflicts){
  conflicts=0;var map=new Dictionary<string,string>(StringComparer.Ordinal);
  var result=new List<Cloud38.Bookmark>();
  foreach(var row in first.Concat(second)){
   if(!Eligible(row))throw new InvalidDataException();
   string k=Identity(row),title;
   if(map.TryGetValue(k,out title)){if(title!=row.name)conflicts++;continue;}
   map.Add(k,row.name);result.Add(row);
  }
  if(result.Count>1000)throw new InvalidDataException();return result;
 }
 internal static int Floor(string home,string uid,string category,int? advance=null){
  if(category!="bookmarks"&&category!="settings")throw new InvalidDataException();
  var path=Path.Combine(home,"revision382-"+category+".bin");
  var entropy=Encoding.UTF8.GetBytes("LUMAKI|"+Path.GetFullPath(home).ToUpperInvariant()+"|"+uid+"|"+category);
  int current=0;
  if(File.Exists(path)){
   if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0||new FileInfo(path).Length>2048)throw new InvalidDataException();
   var decoded=ProtectedData.Unprotect(File.ReadAllBytes(path),entropy,DataProtectionScope.CurrentUser);
   if(decoded.Length!=4||(current=BitConverter.ToInt32(decoded,0))<0)throw new InvalidDataException();
  }
  if(advance.HasValue&&advance.Value<current)throw new InvalidDataException();
  if(advance.HasValue&&advance.Value>current){
   var bytes=ProtectedData.Protect(BitConverter.GetBytes(advance.Value),entropy,DataProtectionScope.CurrentUser);
   string tmp=path+"."+Guid.NewGuid().ToString("N");
   using(var f=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){f.Write(bytes,0,bytes.Length);f.Flush(true);}
   if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
   current=advance.Value;
  }
  return current;
 }
}
#if !PROOF
partial class Browser {
 Cloud38.Payload Current382(){return new Cloud38.Payload{compact=compact,rail=rail,clock=clock,focusAddress=focusAddress,bar=Mode15};}
 string Describe382(Cloud38.Payload p){
  return "Компактность • "+On(p.compact.Value)+(p.rail.HasValue?"\nБоковая панель • "+On(p.rail.Value)+"\nЧасы • "+On(p.clock.Value)+"\nФокус • "+(p.focusAddress.Value?"Адрес":"Поиск")+"\nПанель закладок • "+modes15[p.bar.Value]:"");
 }
 void Apply382(Cloud38.Payload p){
  Change(()=>{compact=p.compact.Value;if(p.rail.HasValue){rail=p.rail.Value;clock=p.clock.Value;focusAddress=p.focusAddress.Value;ModeBar15(p.bar.Value);}});
 }
}
#endif
