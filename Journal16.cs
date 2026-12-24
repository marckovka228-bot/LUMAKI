// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Automation;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Threading.Tasks;
partial class Browser {

 string PendingImport16{get{return Path.Combine(folder,"transfer16.pending");}}
 void Journal16(string dir,IEnumerable<string> files){
  Require16(!priv&&CheckFolder14(dir)&&!File.Exists(PendingImport16));
  var rows=new List<string>{Path.GetFileName(dir)};
  foreach(string f in files){
   var name=Path.GetFileName(f);var saved=Path.Combine(dir,name);
   rows.Add(name+"\t"+(File.Exists(saved)?Digest16(File.ReadAllBytes(saved)):"none"));
  }
  Write16(PendingImport16,String.Join("\n",rows));
 }
 void Recover16(){
  if(priv||!File.Exists(PendingImport16))return;
  Require16(CheckFolder14(folder)&&PlainFile16(PendingImport16)&&new FileInfo(PendingImport16).Length<4096);
  var rows=File.ReadAllLines(PendingImport16);
  Require16(rows.Length>=2&&rows.Length<=8&&System.Text.RegularExpressions.Regex.IsMatch(rows[0],@"\ABeforeImport-[0-9]{8}-[0-9]{6}-[a-f0-9]{6}\z"));
  string dir=Path.Combine(folder,rows[0]);Require16(CheckFolder14(dir)&&Directory.Exists(dir));
  var allowed=new HashSet<string>{"bookmarks.tsv","bookmarks.tsv.groups","collections15.tsv","settings03","design11.json","looks10.txt","layout16","season20.flag"};
  var map=new Dictionary<string,string>();
  foreach(string row in rows.Skip(1)){
   var data=row.Split('\t');Require16(data.Length==2&&allowed.Remove(data[0]));
   var saved=Path.Combine(dir,data[0]);var output=Path.Combine(folder,data[0]);
   Require16(PlainFile16(saved)&&PlainFile16(output));
   if(data[1]=="none"){Require16(!File.Exists(saved));map.Add(output,null);}
   else{Require16(File.Exists(saved)&&data[1]==Digest16(File.ReadAllBytes(saved)));map.Add(output,saved);}
  }
  foreach(var entry in map){
   if(entry.Value==null){if(File.Exists(entry.Key))File.Delete(entry.Key);continue;}
   string temp=entry.Key+"."+Guid.NewGuid().ToString("N");
   try{
    File.Copy(entry.Value,temp);
    if(File.Exists(entry.Key))File.Replace(temp,entry.Key,null);else File.Move(temp,entry.Key);
   }finally{if(File.Exists(temp))File.Delete(temp);}
  }
  File.Delete(PendingImport16);
 }
}
