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


 async Task Verify22(string site){
  var p=FileName(1);string marker="FixturePrivate22";
  if(restart7){
   OK7(hold22.Contains(p)&&lists[1].Count==0&&Copy22(p)!=null,"22 startup isolated malformed bookmarks");
   ShowPanel(27);await Task.Delay(250);await Shot("LUMAKI-22-Support");
   Restore22(p);OK7(lists[1].Count==1&&lists[1][0].Name==marker&&lists[1][0].Group=="Group22"&&File.Exists(p+".damaged22"),"22 recovered group retains damaged");
   lists[1].Clear();Save(1);
   OK7(!File.Exists(p+".damaged22")&&!File.Exists(p+".safe22")&&!File.Exists(p+".groups.safe22")&&ReadText22(p)=="","22 removal no resurrection");
   OK7(!File.Exists(FileName(2)+".safe22")&&!File.Exists(FileName(3)+".safe22"),"22 no history session backups");
   return;
  }
  await Task.Delay(280);Flush10();
  var value=marker+"\t"+site+"\r\n";
  File.WriteAllText(p,value);OK7(Load22(p).Length==1,"22 legacy read");
  lists[1].Add(new Entry(marker,site){Group="Group22"});Save(1);
  OK7(Copy22(p)==value&&Copy22(p+".groups").Contains("Group22")&&!File.ReadAllText(p+".safe22").Contains(marker),"22 DPAPI protected current valid data");
  var snapshot=File.ReadAllText(p+".safe22");
  using(Lock22()){Save(1);OK7(trouble22.Contains(p)&&File.ReadAllText(p+".safe22")==snapshot,"22 exclusive contention");}
  Save(1);OK7(!trouble22.Contains(p),"22 retry");
  bool denied=false;try{WriteState22(Path.Combine(folder,"absent22","links.tsv"),value);}catch{denied=true;}
  OK7(denied,"22 unavailable destination");
  string link=FileName(0);
  WriteState22(link,value);File.WriteAllText(link,"other\t"+site+"\r\n");
  denied=false;try{WriteState22(link,value);}catch{denied=true;}
  OK7(denied&&ReadText22(link).StartsWith("other"),"22 stale writer refused");
  Load22(link);WriteState22(link,marker+"\t"+site+"?token=fixture\r\n");OK7(!File.Exists(link+".safe22"),"22 query mirror excluded");
  WriteState22(link,value+value);File.WriteAllText(link,value);
  Load22(link);OK7(hold22.Contains(link),"22 complete row truncation detected");Restore22(link);
  WriteState22(link,value);File.WriteAllText(link+".safe22","invalid");
  OK7(Load22(link).Length==1&&trouble22.Contains(link),"22 bad mirror keeps primary");WriteState22(link,"");
  WriteState22(Archive15,"Desk\tG\tp\t"+site+"\tSample\r\n");File.WriteAllText(Archive15,"truncated");
  OK7(Load22(Archive15).Length==0&&hold22.Contains(Archive15),"22 invalid workspace held");Restore22(Archive15);
  OK7(ReadSets15().Single().Pages.Count==1,"22 workspace restored");WriteState22(Archive15,"");
  OK7(Copy22(LookFile10)!=null,"22 palette backup");
  var before=Copy22(LookFile10);File.WriteAllText(LookFile10,"1,2");Load22(LookFile10);Apply();Flush10();
  OK7(ReadText22(LookFile10)=="1,2"&&Copy22(LookFile10)==before,"22 invalid style no autosave damage");Restore22(LookFile10);
  string report=Report22();OK7(!report.Contains(marker)&&!report.Contains("http")&&!report.Contains(folder)&&!report.Contains("article")&&report.Split('\n').Length==5,"22 aggregate report only");
  var inc=NewWindow(true);await Task.Delay(180);inc.Save(1);OK7(!inc.lists[1].Any()&&ReadText22(p)==value,"22 private isolated");inc.w.Close();
  var watch=System.Diagnostics.Stopwatch.StartNew();
  for(int i=0;i<40;i++){var t=CreateTab12();t.Deferred=true;t.Url=site;Close(t);}
  Log7("22 40 lazy tabs create-close ms "+watch.ElapsedMilliseconds+" host MiB "+System.Diagnostics.Process.GetCurrentProcess().WorkingSet64/1048576);
  OK7(tabs.Count==1&&tabs.All(t=>Core(t)==null),"22 no live webviews after rapid close");
  File.WriteAllText(p,"broken");OK7(Copy22(p)==value,"22 recovery ready");
 }
}