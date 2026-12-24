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
using System.IO.Compression;
partial class Browser {

 static void Reject16(byte[] contents,string name){
  bool denied=false;try{using(var stream=new MemoryStream(contents))Unpack16(stream);}catch{denied=true;}
  OK7(denied,"16 refused "+name);
 }
 static byte[] Fake16(string name,bool twice,int attr,byte[] value,bool compressed,bool wrong){
  using(var buf=new MemoryStream()){
   using(var z=new ZipArchive(buf,ZipArchiveMode.Create,true)){
    string manifest="LUMAKI-LOCAL-1\n"+name+"\t"+Digest16(wrong?new byte[]{1,2}:value);
    using(var f=z.CreateEntry("manifest.txt").Open()){var bytes=utf16safe.GetBytes(manifest);f.Write(bytes,0,bytes.Length);}
    for(int i=0;i<(twice?2:1);i++){
     var row=z.CreateEntry(name,compressed?CompressionLevel.Optimal:CompressionLevel.NoCompression);
     row.ExternalAttributes=attr;using(var f=row.Open())f.Write(value,0,value.Length);
    }
   }
   return buf.ToArray();
  }
 }
 async Task TransferTest16(){
  var from=SwitchProfile("Источник16",true);
  from.lists[1].Add(new Entry("Миниатюры","https://article.test/story.html"){Group="Арт"});
  from.lists[1].Add(new Entry("Пропуск","https://article.test/path?token=private16"));
  from.lists[1].Add(new Entry("Пропуск","https://article.test/reset/private16"));
  from.lists[1].Add(new Entry("Атлас","https://atlas.test/book"));from.Save(1);
  from.Remember("https://journal.test/","private16");from.note16="private16";from.SaveBuddy16();
  from.v11.memo="private16";from.v11.tiles=112;from.v11.color="#AF0066";from.v11.season=1;from.wallpaper="Summer";from.engine=2;from.vertical16=true;
  var set=new Set15{Name="Игры"};set.Pages.Add(new Entry("title","https://atlas.test/book"){Flags="pa",Group=""});set.Pages.Add(new Entry("title","https://article.test/"){Group="Арт"});from.StoreSet15(set,false);
  from.ShowPanel(15);await from.Shot("LUMAKI-16-Export");
  var pack=from.Build16(15);
  string content=String.Join("\n",pack.Texts.Values);
  OK7(pack.Skipped==2&&pack.Marks.Count==2&&!content.Contains("private16")&&!content.Contains("journal.test")&&!content.Contains(folder)&&pack.Desks.Count==1,"16 excluded history note URL secrets and paths");
  var path=Path.Combine(folder,"copy16.lumaki");Export16(path,pack);
  var bytes=File.ReadAllBytes(path);bool refused=false;try{Export16(path,pack);}catch{refused=true;}
  OK7(refused&&bytes.SequenceEqual(File.ReadAllBytes(path)),"16 export refuses overwrite");
  var loaded=Open16(path);OK7(loaded.Texts.Count==4&&loaded.Texts.All(kv=>pack.Texts[kv.Key]==kv.Value),"16 exact checksum round trip");
  from.w.Close();
  var dest=SwitchProfile("Приёмник16",true);
  dest.lists[1].Add(new Entry("Оставить","https://old.test/"));dest.Save(1);
  dest.v11.memo="local16";dest.note16="do not replace";dest.SaveBuddy16();
  dest.ShowPanel(15);dest.Backup16(loaded);await dest.Shot("LUMAKI-16-Import");
  var prev=File.ReadAllBytes(dest.FileName(1));bool reverted=false;
  try{dest.ApplyTransfer16(loaded,true,true);}catch(IOException){reverted=true;}
  OK7(reverted&&prev.SequenceEqual(File.ReadAllBytes(dest.FileName(1)))&&dest.lists[1].Count==1,"16 forced failure restored prior bytes");
  var dir=dest.ApplyTransfer16(loaded,false);
  OK7(File.Exists(Path.Combine(dir,"bookmarks.tsv"))&&dest.lists[1].Count==3&&dest.engine==2&&dest.vertical16&&dest.v11.tiles==112&&dest.v11.memo=="local16"&&dest.ReadSets15().Single().Pages.Count==2,"16 merged four categories retains local memo");
  dest.ApplyTransfer16(loaded,false);
  OK7(dest.lists[1].Count==3&&dest.ReadSets15().Count==1,"16 merge deduplicate");
  dest.ApplyTransfer16(loaded,true);
  OK7(dest.lists[1].Count==2&&dest.lists[1][0].Group=="Арт"&&dest.note16=="do not replace"&&dest.lists[2].Count==0,"16 replace scoped only");
  var secret=dest.NewWindow(true);bool blocked=false;try{secret.Build16(15);}catch{blocked=true;}
  OK7(blocked,"16 private transfer denied");secret.w.Close();
  dest.w.Close();w.Activate();
  var snap=Path.Combine(dest.folder,"BeforeImport-20260101-050505-a1b2c3");
  Directory.CreateDirectory(snap);File.Copy(dest.FileName(1),Path.Combine(snap,"bookmarks.tsv"));
  dest.Journal16(snap,new[]{dest.FileName(1)});
  File.WriteAllText(dest.FileName(1),"Interrupted transfer");
  OK7(File.Exists(dest.PendingImport16),"16 simulate interruption between atomic replacements");
  var empty=new byte[0];
  Reject16(Fake16("../bookmarks.tsv",false,0,empty,false,false),"traversal");
  Reject16(Fake16("bookmarks.tsv",true,0,empty,false,false),"duplicate");
  Reject16(Fake16("bookmarks.tsv",false,unchecked((int)0xa0000000),empty,false,false),"symbolic link");
  Reject16(Fake16("bookmarks.tsv",false,0,new byte[250000],true,false),"excess expansion");
  Reject16(Fake16("bookmarks.tsv",false,0,empty,false,true),"checksum");
  Reject16(Fake16("bookmarks.tsv",false,0,new byte[]{255,255},false,false),"invalid UTF8");
  Reject16(Fake16("bookmarks.tsv",false,0,utf16safe.GetBytes("\tName\tfile:///demo"),false,false),"file link");
  Reject16(Fake16("options.tsv",false,0,utf16safe.GetBytes("9,9,9"),false,false),"invalid flags");
  Reject16(Fake16("image.svg",false,0,empty,false,false),"active format");
 }
 void TransferRestart16(){
  var b=SwitchProfile("Приёмник16",false);b.LoadBuddy16();
  OK7(!File.Exists(b.PendingImport16)&&b.lists[1].Count==2&&b.lists[1][0].Name=="Миниатюры","16 interrupted commit restored on next launch");
  OK7(b.engine==2&&b.vertical16&&b.v11.memo=="local16"&&b.v11.tiles==112&&b.wallpaper=="Summer"&&b.ReadSets15().Count==1&&b.lists[1].Count==2&&b.note16=="do not replace","16 imported state after restart");
 }
}
