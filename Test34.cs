// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Web.WebView2.Core;
partial class Browser{
 static void Pdf34(string file){
  string red="0.95 0.05 0.05 rg 30 30 540 740 re f\n",blue="0.05 0.05 0.95 rg 30 30 540 740 re f\n";
  string[] objs={"<< /Type /Catalog /Pages 2 0 R >>","<< /Type /Pages /Kids [3 0 R 4 0 R] /Count 2 >>","<< /Type /Page /Parent 2 0 R /MediaBox [0 0 600 800] /Resources << >> /Contents 5 0 R >>","<< /Type /Page /Parent 2 0 R /MediaBox [0 0 600 800] /Resources << >> /Contents 6 0 R >>","<< /Length "+red.Length+" >>\nstream\n"+red+"endstream","<< /Length "+blue.Length+" >>\nstream\n"+blue+"endstream"};
  string pdf="%PDF-1.4\n",xref="xref\n0 7\n0000000000 65535 f \n";int i=0;
  foreach(string ob in objs){xref+=pdf.Length.ToString("0000000000")+" 00000 n \n";pdf+=(++i)+" 0 obj\n"+ob+"\nendobj\n";}
  File.WriteAllText(file,pdf+xref+"trailer\n<< /Size 7 /Root 1 0 R >>\nstartxref\n"+pdf.Length+"\n%%EOF\n",Encoding.ASCII);
 }
 async Task<int> Color34(CoreWebView2 c,string path){
  for(int i=0;i<12;i++){
   await Task.Delay(300);
   using(var f=File.Create(path))await c.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,f);
   using(var b=new System.Drawing.Bitmap(path)){
    var p=b.GetPixel(b.Width*2/3,b.Height/2);
    if(p.R>190&&p.B<80)return 1;if(p.B>190&&p.R<80)return 2;
   }
  }return 0;
 }
 async Task Verify34(){
  w.Width=1090;w.Height=730;await Idle29();
  string site="https://article.test/",doc=site+"demo.pdf",dir=Path.Combine(root07,"Fixture"),path=Path.Combine(dir,"demo.pdf");
  if(restart7){
   var rows=Cards34();var note=rows.Single(x=>x.kind=="pdf");var rem=rows.Single(x=>x.kind=="mark");var ap=rows.Single(x=>x.kind=="app");
   OK7(note.time==2&&note.text=="Мятный карандаш"&&When34(rem.time)!="Прочитано"&&FindApp34(ap.id)!=null,"34 restart");
   var first=Digest16(File.ReadAllBytes(path));OK7(Store34(note,null)&&first==Digest16(File.ReadAllBytes(path)),"34 delete preserves pdf");
   OK7(Store34(ap,null)&&FindApp34(ap.id)==null&&Store34(rem,null)&&Cards34().Count==0,"34 remove records");
   File.WriteAllText(Data34,"wrong");OK7(FindApp34(ap.id)==null&&!Store34(null,ap)&&File.ReadAllText(Data34)=="wrong","34 malformed closed");
   File.WriteAllText(Data34,"");return;
  }
  OK7(Cards34().Count==0&&Arg34(new[]{"--app","../x"})==null,"34 empty args");
  Pdf34(path);File.WriteAllText(Path.Combine(dir,"index.html"),"<title>Local</title><h1>Local app 34</h1>");
  var c=await Visit(site+"story.html");
  OK7(Document34()=="","34 regular site");
  Open(doc);
  for(int i=0;i<80&&Document34()=="";i++)await Task.Delay(100);
  OK7(Document34()!=""&&c.Source==doc,"34 pdf navigation");
  int red=await Color34(c,"Red34.png");Log7("34 pdf red "+red);
  var tab=current;string key=Document34();
  var a=new Card34{kind="pdf",key=key,name="Две страницы",text="Карандаш",time=1};
  OK7(Attached34(tab,key)&&Store34(null,a),"34 attach");
  var copy=a.Copy();copy.time=2;copy.text="Мятный карандаш";
  OK7(Store34(a,copy)&&!Store34(a,null)&&!ReadText22(Data34).Contains("demo.pdf"),"34 edit stale no address");
  Notes34();Items.Children.OfType<TextBox>().First().Text="мят";await Shot("Notes34");ShowPanel(-1);
  NewTab();OK7(!Attached34(tab,key),"34 wrong tab");Select(tab);
  await Visit(site+"story.html");Open(doc+"#page=2");await Task.Delay(1800);int blue=await Color34(c,"Blue34.png");Log7("34 pdf page 2 "+blue);
  long utc;string when=When34(DateTime.UtcNow.AddHours(3).Ticks);
  OK7(!Time34("31.02.2020 02:00",out utc)&&Time34(when,out utc)&&When34(utc)==when,"34 local utc roundtrip");
  await Visit(site+"story.html");ToggleStar();
  var reminder=new Card34{kind="mark",key=Hash18(c.Source),name="Лесное радио",time=DateTime.UtcNow.AddMinutes(-1).Ticks};
  EditTime34(null,reminder);ShowPanel(-1);OK7(Cards34().Count==1,"34 cancel");
  OK7(Store34(null,reminder)&&due34==1&&Get<TextBlock>("Due34").IsVisible,"34 due badge");
  Reminders34();await Shot("Reminders34");ShowPanel(-1);
  var read=reminder.Copy();read.time=0;OK7(Store34(reminder,read)&&due34==0,"34 read");
  reminder.time=utc;OK7(Store34(read,reminder)&&due34==0&&c.Source==site+"story.html","34 snooze no navigate");
  await SaveReading18();var book=Books18().First();
  var planned=new Card34{kind="book",key=book.Id,name=Label33(book.Name,80),time=utc};
  OK7(Store34(null,planned)&&Cards34().Single(z=>z.kind=="book").key==book.Id,"34 article reminder");
  EditTime34(planned,null);await Shot("Article34");ShowPanel(-1);
  OK7(Store34(planned,null)&&Books18().Any(z=>z.Id==book.Id),"34 remove reminder not article");
  OK7(red==1&&blue==2,"34 native pdf two colors");
  var app=new Card34{kind="app",key=site,name="Локальное радио"};
  OK7(Root34(site+"story.html?q=demo")==site&&Root34("http://article.test")==""&&Root34("https://user:pass@article.test/")==""&&Root34("https://article.test:444/")!=site&&Root34("https://next.article.test/")!=site,"34 origin port");
  OK7(Store34(null,app)&&!Store34(null,app.Copy())&&Arg34(new[]{"--app",app.id})==app.id,"34 catalog args");
  Apps34();await Shot("Apps34");ShowPanel(-1);
  var mini=await Launch34(Arg34(new[]{"--app",app.id}));OK7(mini!=null,"34 launch");
  try{
   for(int i=0;i<90&&!mini.loaded;i++)await Task.Delay(100);
   var core=Core(mini.tab);
   await Task.Delay(500);
   Log7("34 diagnostic "+mini.loaded+" "+core.Source+" "+core.DocumentTitle+" "+core.Settings.IsReputationCheckingRequired+" "+core.Settings.IsWebMessageEnabled+" "+core.Settings.AreHostObjectsAllowed);
   OK7(mini.loaded&&core.Source==site&&core.DocumentTitle=="Local"&&core.Settings.IsReputationCheckingRequired&&!core.Settings.IsWebMessageEnabled&&!core.Settings.AreHostObjectsAllowed,"34 app safety");
   core.Navigate(site+"story.html");
   for(int i=0;i<70&&core.Source!=site+"story.html";i++)await Task.Delay(100);
   OK7(core.Source==site+"story.html","34 same origin");
   core.Navigate("https://next.article.test/");
   for(int i=0;i<40&&mini.outside==null;i++)await Task.Delay(100);
   OK7(mini.outside=="https://next.article.test/"&&core.Source==site+"story.html","34 blocked external");
  }finally{mini.win.Close();}
  var hidden=NewWindow(true);try{OK7(!hidden.Store34(null,app)&&hidden.FindApp34(app.id)==null&&hidden.Document34()=="","34 private");}finally{hidden.w.Close();}
  var alt=new Browser{folder=Path.Combine(folder,"empty34")};Directory.CreateDirectory(alt.folder);
  OK7(alt.Cards34().Count==0&&alt.FindApp34(app.id)==null,"34 profile");
 }
}