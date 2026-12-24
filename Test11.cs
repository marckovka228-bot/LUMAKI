// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Threading.Tasks;
partial class Browser{
 void Verify11(){
  OK7(v11.week&&v11.world&&v11.focus&&v11.memo=="Эскиз"&&v11.tiles==108&&wallpaper=="Winter"&&dock11.Count==2&&dock11[0].Name=="B","season widgets dock restart");
 }
 async Task Ui11(string site){
  await Task.Delay(350);Click("Palette10");Press10("Темы");
  for(int n=0;n<4;n++){
   Press10(names11[n]);OK7(Get<Image>("Wallpaper").Source.Width>0&&wallpaper==art11[n]&&v11.pos==0,"season "+art11[n]);
   if(n!=0)Click("LookClose10");await Shot("LUMAKI-11-"+art11[n]);if(n!=0)Click("Palette10");
  }
  Press10("Обои");Press10("Сакура");OK7(v11.season==3&&wallpaper=="Spring","independent wall");Press10("Снег");
  Press10("Часы");Press10("Табло");Press10("Мировое время");Press10("Токио");Press10("Неделя");Press10("Фокус");Press10("Заметка");
  options10.Children.OfType<TextBox>().Last().Text="Эскиз";
  Play11();OK7(running11,"start");Play11();OK7(!running11,"pause");ResetTimer11();Play11();end11=DateTime.UtcNow.AddSeconds(-1);Tick11();OK7(finished11&&world11.Text.Contains("Токио"),"focus end and zone");ResetTimer11();
  Press10("Детали");Slide10("Ширина плитки").Value=108;Press10("Georgia");Press10("Лист");Press10("Быстрые ссылки");OK7(!v11.links&&current.Capsule.CornerRadius.TopRight==2,"shapes and hide");Press10("Быстрые ссылки");
  double old=w.Width;w.Width=720;await Shot("LUMAKI-11-Narrow");OK7(Get<ScrollViewer>("LookScroll10").ScrollableWidth==0,"narrow 720");w.Width=old;Click("LookClose10");await Shot("LUMAKI-11-Widgets");
  dock11.Clear();foreach(string s in new[]{"A","B"}){
   Click("Plus11");var boxes=Items.Children.OfType<Border>().Select(b=>b.Child).OfType<TextBox>().ToArray();
   boxes[0].Text=site+"?"+s;boxes[1].Text=s;Items.Children.OfType<Button>().First().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  }
  MovePin11(dock11[1],0);OK7(dock11.First().Name=="B"&&Core(current)==null,"pin reorder lazy");
  await Visit(dock11[0].Url);var selected=current;NewTab();OpenPin11(dock11[0]);OK7(selected==current,"pin reuse");
  var fixture=Path.Combine(root07,"Fixture");
  File.WriteAllText(Path.Combine(fixture,"filter.html"),"<meta http-equiv='Content-Security-Policy' content=\"default-src 'none';img-src 'self'\"><div class='adtest'>ad</div><div id='keep'>ok</div><img src='/demo.png'>");
  var rules=Load09(null);Log7("typed "+rules.typed.Count+" cosmetic hosts "+rules.hide.Count);
  rules.Parse(new[]{"article.test##.adtest","article.test###keep,body","||article.test^$image","ok.test##.ad","ok.test#@#.ad"});
  OK7(rules.Masks("ok.test")==null&&!rules.Block("article.test","$script")&&rules.Block("article.test","$image"),"scoped exceptions");
  network=rules;string page="https://article.test/filter.html";var c=await Visit(page);await Task.Delay(300);
  Log7("blocked "+current.Blocked+" dom "+await c.ExecuteScriptAsync("document.body.innerText"));
  OK7(await c.ExecuteScriptAsync("document.querySelector('.adtest').hidden&&!document.querySelector('#keep').hidden")=="true","simple div under CSP");
  exceptions08.Add("https://article.test");await Visit(page+"?allow");await Task.Delay(180);
  OK7(current.Blocked==0&&await c.ExecuteScriptAsync("document.querySelector('.adtest').hidden")=="false","exception network + cosmetic");
  exceptions08.Clear();
  using(var server=new Server08()){
   rules.typed.Add("$script127.0.0.1");
   await Visit(server.top+"/story?filter");
   OK7(server.hits==0&&server.good==1&&current.Blocked==1,"typed script stopped, ordinary passed");
   exceptions08.Add(server.top);await Visit(server.top+"/story?allow");
   OK7(server.hits==1&&server.good==2&&current.Blocked==0,"typed script exception reached server");exceptions08.Clear();
  }
  Flush10();Verify11();
 }
}
