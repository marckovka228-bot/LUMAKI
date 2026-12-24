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

 const string Busy26="Профиль занят. Закройте другие копии LUMAKI с этим профилем и повторите. Другие версии браузера следует закрывать до обновления.";
 FileStream use26,closing26;
 bool another26;
 string Shared26{get{return Path.Combine(folder,"active26.lock");}}
 static bool Contended26(IOException e){int code=e.HResult&65535;return code==32||code==33;}
 FileStream Gate26(){
  string file=Path.Combine(folder,"cleanup26.lock");
  if(!PlainFile16(file)||!PlainFile16(Shared26))throw new IOException(Busy26);
  for(int n=0;;n++)try{return File.Open(file,FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);}
  catch(IOException e){if(n>=8||!Contended26(e))throw new IOException(Busy26);System.Threading.Thread.Sleep(12);}
 }
 void Join26(){
  if(priv)return;
  if(Peers25().Any(b=>b.use26!=null&&b.clearing25)){use26=File.Open(Shared26,FileMode.Open,FileAccess.Read,FileShare.Read);return;}
  using(Gate26()){
   if(!File.Exists(Shared26))using(File.Open(Shared26,FileMode.CreateNew,FileAccess.Write,FileShare.None)){}
   use26=File.Open(Shared26,FileMode.Open,FileAccess.Read,FileShare.Read);
  }
 }
 void Release26(){
  if(use26!=null){use26.Dispose();use26=null;}
  if(closing26!=null){closing26.Dispose();closing26=null;}
 }
 // All normal windows hold an OS handle. New openers must pass the gate while we probe for other processes.
 FileStream Begin26(bool exit){
  var gate=Gate26();
  try{
   var same=Peers25().ToArray();
   if(!same.Contains(this)||same.Any(b=>b.use26==null))throw new IOException(Busy26);
   foreach(var b in same){b.use26.Dispose();b.use26=null;}
   bool elsewhere=false;
   try{using(File.Open(Shared26,FileMode.Open,FileAccess.ReadWrite,FileShare.None)){}}
   catch(IOException error){if(!Contended26(error))throw;elsewhere=true;}
   finally{
    foreach(var b in same)b.use26=File.Open(Shared26,FileMode.Open,FileAccess.Read,FileShare.Read);
   }
   if(elsewhere){
    if(!exit)throw new IOException(Busy26);
    another26=true;use26.Dispose();use26=null;gate.Dispose();return null;
   }
   return gate;
  }catch{gate.Dispose();throw;}
 }
 void ReadJournal26(){
  string path=FileName(2);
  if(hold22.Contains(path))throw new InvalidDataException();
  if(!File.Exists(path)){
   if(known22.ContainsKey(path))throw new IOException();
   return;
  }
  string now=ReadText22(path),seen;
  if(known22.TryGetValue(path,out seen)&&Stamp22(now)==seen)return;
  var rows=Rows22(now);Require16(Valid22(Path.GetFileName(path),rows,false));
  var fresh=rows.Take(250).Select(line=>line.Split('\t')).Select(a=>new Entry(a[0],a[1])).ToList();
  Observe22(path,now);
  foreach(var b in Peers25()){b.lists[2]=fresh;b.index15=null;b.Hide15();}
 }
 FileStream JournalLock26(){
  for(int attempt=0;;attempt++)try{return Lock22();}
   catch(IOException e){if(!Contended26(e)||attempt>=8)throw;System.Threading.Thread.Sleep(6+attempt);}
 }
 void AddHistory26(Entry visit){
  if(priv||leaving25||another26)return;
  string path=FileName(2);
  try{
   using(JournalLock26()){
    ReadJournal26();
    var fresh=new[]{visit}.Concat(lists[2]).Take(250).ToList();
    Persist22(path,Join16(fresh.Select(e=>e.Name+"\t"+e.Url)));
    foreach(var b in Peers25()){b.lists[2]=fresh;b.index15=null;}
   }
   foreach(var b in Peers25())if(b.panel==2)b.DrawHistory27();
  }catch{Warn22(path);}
 }
 void ClearJournal26(Entry single){
  if(priv)return;
  try{
   using(Begin26(false)){
    if(single==null)Trim25(0);
    else{
     using(Lock22()){
      ReadJournal26();
      if(!lists[2].Contains(single))throw new IOException();
      var fresh=lists[2].Where(x=>x!=single).ToList();
      Persist22(FileName(2),Join16(fresh.Select(e=>e.Name+"\t"+e.Url)));
      foreach(var b in Peers25()){b.lists[2]=fresh;b.index15=null;b.Hide15();}
     }
    }
   }
  }catch{MessageBox.Show(w,"Не удалось очистить журнал. "+Busy26);}
  foreach(var b in Peers25())if(b.panel==2)b.DrawHistory27();
 }
}