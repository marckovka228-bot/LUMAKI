// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
partial class Browser {
 async Task Verify33(){
  w.Width=1100;w.Height=740;await Idle29();
  if(restart7){
   OK7(lists[1].Count==3&&lists[1][0].Group=="Игры / Мир"&&lists[1].Last().Name=="Сохранить"&&lists[1].Last().Group=="Нужная","33 restart inline folders");return;
  }
  string url="https://example.org/Page?q=1#A";
  OK7(External33(new[]{"--url",url})&&External33(new[]{"--url","http://example.test/a?x=y&v=2"}),"33 http https");
  foreach(var bad in new[]{"file:///test","javascript:void(0)","data:text/plain,ok","https://user:pass@x.test/","https://x.test/\" --test","https://x.test/%0a", @"\\a\b","https://x.test/a b"})OK7(!External33(new[]{"--url",bad}),"33 reject invalid argument");
  OK7(!External33(new[]{"--url",url,"--test"}),"33 extra args");
  foreach(var sensitive in new[]{url+"?access_token=DEMO","https://e.test/?%74oken=DEMO","https://e.test/#auth=demo","https://e.test/%2574oken","https://e.test/?X-Amz-Signature=demo"})OK7(!Accept33(sensitive),"33 skip token");
  string html=Path.Combine(folder,"export.html"),txt=Path.Combine(folder,"list.txt");
  File.WriteAllText(html,"<!DOCTYPE NETSCAPE-Bookmark-file-1>\n<DL><p><DT><H3>Игры</H3><DL><DT><H3 ADD_DATE='1'>Мир</H3><DL><DT><A HREF=\""+url+"\" ICON=\"data:test\">Тест &amp; игра</A>\n<DT><A href='"+url+"'>Дубль</A></DL></DL></DL><a href='file:///x'>x</a><a href='https://e.test/?token=demo'>x</a><a href='javascript:void(0)'>x</a>");
  var a=Read33(html);OK7(a.duplicate==1&&a.blocked==3&&a.add.Count==1&&a.add[0].Group=="Игры / Мир"&&a.add[0].Name=="Тест & игра","33 nested html");
  Preview33(a);await Shot("Preview33");ShowPanel(-1);OK7(lists[1].Count==0,"33 cancel untouched");
  using(Lock22())OK7(!Add33(a)&&lists[1].Count==0,"33 lock conflict");
  OK7(Add33(a)&&!Add33(a)&&Read33(html).duplicate==2,"33 apply stale check");
  File.WriteAllText(txt,"# text/uri-list\nhttps://example.org/Page?q=2#A"+"\nhttps://example.org/Page?q=2#A\nhttps://example.org/Page?q=1#B\n");
  var b=Read33(txt);OK7(b.add.Count==2&&b.duplicate==1&&Add33(b),"33 uri list");
  OK7(!Find33().groups.Any(),"33 query fragment");
  foreach(string data in new[]{"url,login,password\nhttps://x.test/,fake,demo","not html","file:///test","https://example.org/a\njavascript:void(0)"}){
   File.WriteAllText(txt,data);bool rejected=false;try{Read33(txt);}catch{rejected=true;}OK7(rejected,"33 reject wrong list");
  }
  File.WriteAllText(html,"<html><a href='https://e.test/'>test</a></html>");
  bool fail=false;try{Read33(html);}catch{fail=true;}OK7(fail,"33 wrong html");
  using(var f=File.Create(html))f.SetLength(4194305);
  fail=false;try{Read33(html);}catch{fail=true;}OK7(fail,"33 bounded");
  var original=Mark33();
  string link="https://example.com/guide";
  string sample="<!DOCTYPE NETSCAPE-Bookmark-file-1><DL><H3>Работа</H3><DL><H3>Читать</H3><DL><A HREF='"+link+"'>Инструкция</A></DL></DL><H3>Аки</H3><DL><H3>Ссылки</H3><DL><A HREF='"+link+"'>Справка</A></DL></DL><A HREF='"+link+"?view=short'>Кратко</A><A HREF='"+link+"#notes'>Заметки</A></DL>";
  File.WriteAllText(html,sample);var folders=Read33(html);
  OK7(folders.add.Count==4&&folders.duplicate==0&&Add33(folders),"33 folder aware add");
  var matches=Find33().groups.Single();
  OK7(matches.Length==2&&matches[0].Name=="Инструкция"&&matches[0].Group=="Работа / Читать"&&matches[1].Name=="Справка"&&matches[1].Group=="Аки / Ссылки","33 exact across folders");
  Dups33(Find33());await Shot("Folders33");ShowPanel(-1);
  var again=Read33(html);
  OK7(again.duplicate==4&&again.add.Count==0&&lists[1].Count==7,"33 repeated fixture query and fragment");
  OK7(!Undo33(folders,original)&&Undo33(folders,Mark33())&&Mark33()==original&&lists[1].Count==3,"33 undo only imported");
  var extra=new Entry("Сохранить",lists[1][1].Url){Group="Нужная"};
  OK7(Commit33(Mark33(),lists[1].Concat(new[]{extra}).ToList()),"33 setup duplicates");
  var d=Find33();var g=d.groups.Single();OK7(d.Toggle(g,g[0])&&!d.Toggle(g,g[1]),"33 keep one");
  Dups33(d);await Shot("Duplicates33");
  OK7(!Drop33(d,false)&&lists[1].Count==4,"33 removal cancel");
  var before=ReadText22(FileName(1));
  using(File.Open(FileName(1),FileMode.Open,FileAccess.Read,FileShare.Read))OK7(!Drop33(d,true)&&lists[1].Count==4,"33 file locked");
  OK7(before==ReadText22(FileName(1))&&Drop33(d,true)&&lists[1].Count==3&&lists[1].Last()==extra,"33 atomic choice");
  ShowPanel(-1);Export(html);OK7(Read33(html).duplicate==3,"33 roundtrip");
  var other=NewWindow(true);try{await other.Idle29();OK7(!other.Commit33(other.Mark33(),lists[1])&&other.lists[1].Count==0,"33 private deny");}finally{other.w.Close();}
  Preferences(5);await Shot("Settings33");HidePrefs();
 }
}