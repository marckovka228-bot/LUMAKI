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
partial class Browser {
 async Task<bool> Deny18(bool all){
  try{await Capture18(all);return false;}catch{return true;}
 }
 bool Mark18(byte[] bytes,bool red,bool end){
  var bmp=new FormatConvertedBitmap(BitmapFrame.Create(new MemoryStream(bytes),BitmapCreateOptions.None,BitmapCacheOption.OnLoad),PixelFormats.Bgra32,null,0);
  var pixel=new byte[4];bmp.CopyPixels(new Int32Rect(23,end?bmp.PixelHeight-26:26,1,1),pixel,4,0);
  Log7("18 sample "+String.Join(",",pixel)+" "+bmp.PixelWidth+"x"+bmp.PixelHeight);
  return red?pixel[2]>205&&pixel[1]<80:pixel[1]>205&&pixel[2]<100;
 }
 async Task Verify18(string site){
  if(restart7){
   OK7(custom18[7]==4&&custom18[0]==3,"18 shortcut restart");
   var book=Books18().Single();int before=lists[2].Count;
   OK7(tabs.All(t=>t.View==null),"18 no WebView at startup");
   ShowPanel(19);OpenBook18(book);await Task.Delay(480);
   OK7(article!=null&&article.Text.Contains("Лесное радио")&&tabs.All(t=>t.View==null)&&lists[2].Count==before,"18 offline text with no browser engine and no history update");
   await Shot("LUMAKI-18-Off");CloseReader();OK7(start.IsVisible,"18 home after offline");
   File.WriteAllText(Path.Combine(shelf18,"other.txt"),"keep");
   Delete18(book);OK7(Books18().Count==0&&File.ReadAllText(Path.Combine(shelf18,"other.txt"))=="keep","18 delete only one record");
   OK7(SetKey18(-1,0)&&custom18.Sum()==0,"18 reset");return;
  }
  string dir=Path.Combine(root07,"Fixture");
  var path=Path.Combine(dir,"story.html");
  File.AppendAllText(path,@"<article></article><style>body{background:#151820;color:#d4e2ed;font:17px/1.55 Segoe UI;padding:5%}h1{color:#6af5ab}</style>");
  File.WriteAllText(path,File.ReadAllText(path).Replace("</article>",@"<p>Тихая студия <span hidden>hidden-fixture</span><span style='opacity:0'>opacity-fixture</span><span style='display:none'>display-fixture</span></p>
   <p aria-hidden='true'>aria-fixture</p><p contenteditable>editor-fixture</p><p><textarea>textarea-fixture</textarea></p>
   <script type='text/plain'>ignored-fixture</script><p>&lt;script&gt;без запуска&lt;/script&gt;</p><p>https://example.test/?key=secret-fixture</p>
   <iframe srcdoc='<p>frame-fixture</p>'></iframe><form><input type=password><p>form-fixture</p></form></article>"));
  var a=current;var ca=await Visit(site+"?id=private-fixture");
  OK7(await Read07()&&article.Text.Contains("Лесное радио"),"18 original F9 reader");CloseReader();
  ShowPanel(19);Items.Children.OfType<Button>().First().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  for(int i=0;i<120&&Books18().Count==0;i++)await Task.Delay(60);
  var row=Books18().Single();string plain;GetBook18(row.Id,out plain,true);
  OK7(row.Site=="article.test"&&row.Name=="Лесное радио"&&plain.Contains("<script>без запуска</script>")&&!File.ReadAllText(BookFile18(row.Id)).Contains("-fixture")&&!plain.Contains("omit-me"),"18 article filters title unicode hidden forms URL and frames");
  var pending=SaveReading18();NewTab();string changed=await pending;OK7(changed.Contains("изменилась")&&Books18().Count==1,"18 switch cancels article save");Close(current);
  OK7((await SaveReading18()).Contains("Уже")&&Books18().Count==1,"18 identical text dedup");
  var box=Items.Children.OfType<TextBox>().Single();var results=Items.Children.OfType<StackPanel>().First();
  box.Text="xyz";OK7(results.Children[0] is TextBlock,"18 search absent");box.Text="радио";OK7(results.Children[0] is StackPanel,"18 search title");box.Clear();
  await Shot17("Shelf");ShowPanel(-1);
  OpenBook18(row);OK7(current.Home&&current.View==null&&address.Text==""&&reader!=null,"18 dedicated reader no unrelated URL");CloseReader();Close(current);await Task.Delay(330);
  OK7(current==a,"18 origin tab retained");OK7(await Deny18(false),"18 password form capture denied");
  var p=NewWindow(true);await p.Visit(site);OK7(p.Books18().Count==0&&await p.Deny18(true)&&!(await p.SaveReading18()).Contains("Сохранено"),"18 no private shelf or capture");p.w.Close();
  File.WriteAllText(Path.Combine(dir,"long.html"),@"<!doctype html><meta charset=utf-8><title>Полный снимок</title><style>html,body{margin:0}body{background:#142032;color:white;font:24px Segoe UI}header{height:180px;background:#ef2238}main{height:2500px;padding-left:9%;background:linear-gradient(#402841,#212534)}footer{height:180px;background:#24eb99}</style><header></header><main>Маяк у моря · длинная страница</main><footer></footer>");
  NewTab();var b=current;var cb=await Visit("https://article.test/long.html");
  var privateLong=NewWindow(true);await privateLong.Visit("https://article.test/long.html");OK7(await privateLong.Deny18(false),"18 private no-password page denied");privateLong.w.Close();w.Activate();
  OK7(Start17(a),"18 split long left");await Task.Delay(550);
  Keys(Key.S,ModifierKeys.Control|ModifierKeys.Shift);await Task.Delay(500);OK7(panel==20&&paired17(a),"18 capture panel split");await Shot17("Screenshot");
  var zoom=b.View.ZoomFactor;string pos=await cb.ExecuteScriptAsync("scrollY");
  var elapsed=System.Diagnostics.Stopwatch.StartNew();var all=await Capture18(true);Log7("18 entire ms "+elapsed.ElapsedMilliseconds+" bytes "+all.Length);var view=await Capture18(false);
  OK7(Number18(all,20)>Number18(view,20)&&Mark18(all,true,false)&&Mark18(all,false,true)&&Mark18(view,true,false),"18 PNG top bottom and visible markers");
  OK7(zoom==b.View.ZoomFactor&&pos==await cb.ExecuteScriptAsync("scrollY"),"18 zoom scroll unchanged");
  await cb.ExecuteScriptAsync("window.scrollTo(0,700)");await Task.Delay(290);
  string scrolled=await cb.ExecuteScriptAsync("scrollY");var afterScroll=await Capture18(true);
  OK7(scrolled!="0"&&scrolled==await cb.ExecuteScriptAsync("scrollY")&&Mark18(afterScroll,true,false)&&Mark18(afterScroll,false,true),"18 full capture at nonzero scroll");
  string shot=Path.GetFullPath("full18.png");StorePng18(shot,all);StorePng18(Path.GetFullPath("visible18.png"),view);
  bool rejected=false;try{StorePng18(shot,view);}catch(IOException){rejected=true;}OK7(rejected&&File.ReadAllBytes(shot).SequenceEqual(all),"18 atomic export and no overwrite");
  bool ext=false;try{StorePng18(Path.GetFullPath("wrong.html"),all);}catch(IOException){ext=true;}OK7(ext&&!File.Exists("wrong.html"),"18 non PNG extension rejected");
  await cb.ExecuteScriptAsync("document.body.style.height='90000px'");await Task.Delay(200);
  OK7(await Deny18(true)&&Png18(await Capture18(false)),"18 oversized denied preview available");
  await cb.ExecuteScriptAsync("document.body.style.height=''");await Task.Delay(220);
  var raced=Deny18(false);Select(a);OK7(await raced,"18 reject focus race");
  Select(b);var navigated=Deny18(true);Open(site);OK7(await navigated,"18 reject navigation race");
  await Task.Delay(600);ShowPanel(-1);End17();Close(b);
  OK7(!SetKey18(0,2)&&!SetKey18(3,10)&&SetKey18(0,3)&&!SetKey18(2,3)&&SetKey18(7,4),"18 conflict and reserved shortcuts");
  address.Focus();OK7(!Keys18(Key.D3,ModifierKeys.Control|ModifierKeys.Shift)&&!Keys18(Key.D3,0),"18 no alias in text input");
  B("Menu").Focus();int n=tabs.Count;OK7(Keys(Key.D3,ModifierKeys.Control|ModifierKeys.Shift)&&tabs.Count==n+1,"18 alias creates tab");Close(current);
  NewTab();ShowPanel(21);var filter=Items.Children.OfType<TextBox>().First();filter.Text="фокус";OK7(Items.Children.OfType<StackPanel>().First().Children.Count==1,"18 shortcuts filter");filter.Clear();await Shot17("Keys");ShowPanel(-1);Close(current);await Task.Delay(300);
  ca.IsMuted=true;
  await ca.ExecuteScriptAsync(@"(()=>{const v=document.createElement('video');v.muted=true;const el=document.createElement('canvas');el.width=180;el.height=90;v.srcObject=el.captureStream(8);document.body.appendChild(v);window.draw18=setInterval(()=>el.getContext('2d').fillRect(0,0,180,90),130);v.play().catch(()=>{});})()");
  await Task.Delay(1500);OK7(await Pip17(a,a.Navigation14,1)=="active"&&pipOwner17==a,"18 native PiP enter");
  await ca.ExecuteScriptAsync("document.exitPictureInPicture().catch(()=>{})");await Task.Delay(2800);
  OK7(pipOwner17==null,"18 external PiP exit recognized");
  OK7(await Pip17(a,a.Navigation14,1)=="active","18 PiP re-enter");Close(a);await Task.Delay(1750);
  OK7(pipOwner17==null&&current.Home,"18 close PiP tab safely");
 }
}