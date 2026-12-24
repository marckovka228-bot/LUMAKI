// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Automation;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Threading.Tasks;
partial class Browser {

 void PopupShot15(string path){
  sheet15.UpdateLayout();
  var bmp=new System.Windows.Media.Imaging.RenderTargetBitmap((int)Math.Ceiling(sheet15.ActualWidth*1.25),(int)Math.Ceiling(sheet15.ActualHeight*1.25),120,120,PixelFormats.Pbgra32);
  bmp.Render(sheet15);var png=new System.Windows.Media.Imaging.PngBitmapEncoder();png.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bmp));
  using(var stream=File.Create(path+".png"))png.Save(stream);
 }
 async Task Test15(string site){
  if(restart7){
   OK7(!past15&&marks15&&tabs15&&Mode15==1,"15 settings after process restart");
   var saved=ReadSets15().Single();OK7(saved.Pages.Count==3&&saved.Pages[0].Flags.Contains("p")&&saved.Pages[1].Group=="Студия","15 saved group persisted");
   Reopen15(saved);await Task.Delay(350);
   OK7(tabs[0].Pinned&&tabs[0].Deferred&&tabs.Count(t=>t.Group=="Студия")==2&&current.Url==site+"?three","15 reopen pinned lazy group after restart");
   StoreSet15(saved,true);OK7(ReadSets15().Count==0,"15 delete saved collection");return;
  }
  File.AppendAllText(Path.Combine(root07,"Fixture","story.html"),"<p>Ночное радио и утреннее радио.</p>");
  w.Activate();await Task.Delay(350);
  var ctrl=ModifierKeys.Control;var both=ctrl|ModifierKeys.Shift;
  var bar=Get<StackPanel>("BookmarksBar");
  lists[1].Add(new Entry("Лесное радио",site){Group="Студия"});
  lists[1].Add(new Entry("Лесная галерея",site+"?gallery"));
  lists[1].Add(new Entry("Зарисовки",site+"?draft"));
  lists[1].Add(new Entry("Атлас",site+"?atlas"){Group="Студия"});
  Save(1);Remember(site+"?news","Лесные новости");Remember(site,"Лесное радио");
  w.UpdateLayout();OK7(bar.Children.Count==4&&bar.IsVisible,"15 toolbar with folder and overflow");
  await FolderTest15(bar,site);
  Keys(Key.B,both);OK7(!bar.IsVisible,"15 hide toolbar");Keys(Key.B,both);OK7(bar.IsVisible,"15 show toolbar");
  Keys(Key.B,ctrl);OK7(panel==1,"15 bookmark shortcut");ShowPanel(-1);
  Change(()=>ModeBar15(1));var a=current;var core=await Visit(site);Pin(a);await FindTest15();
  Keys(Key.D,ctrl);OK7(panel==1&&lists[1].Count==4&&Items.Children.OfType<Border>().Count()==3,"15 repeat Ctrl+D edits without deleting");ShowPanel(-1);
  OK7(!bar.IsVisible&&core.DocumentTitle=="Лесное радио","15 toolbar hidden on actual page");
  NewTab();var home=current;w.Activate();Keys(Key.L,ctrl);address.Text="лес";for(int i=0;i<40&&!hints15.IsOpen;i++)await Task.Delay(50);w.UpdateLayout();
  Log7("UI "+address.Text+" "+debounce15.IsEnabled+" "+address.IsVisible+" "+w.IsActive+" "+address.IsKeyboardFocused+" "+hints15.IsOpen+" "+found15.Count);
  OK7(!Get<ProgressBar>("Busy").IsIndeterminate,"15 idle progress animation disabled");OK7(bar.IsVisible&&hints15.IsOpen&&found15.Count==3&&found15[0].Live==a&&address.Text=="лес","15 debounce switch dedupe and typed text intact");
  Keys(Key.Down,0);await Task.Delay(150);PopupShot15("LUMAKI-15-Suggestions");Composite15(sheet15,"LUMAKI-15-Address");await Shot("LUMAKI-15-Home");
  Keys(Key.Escape,0);OK7(!hints15.IsOpen&&current==home&&address.Text=="лес","15 escape cancels selection");
  Keys(Key.Down,0);Keys(Key.Enter,0);OK7(current==a&&tabs.Count==2,"15 Enter switches directly");
  Select(home);Keys(Key.L,ctrl);address.Text="галерея";Show15();
  OK7(found15.Count==1&&found15[0].Kind==1,"15 bookmark result");
  ((Button)rows15.Children[1]).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  for(int n=0;n<400&&(Core(home)==null||home.Busy||Core(home).Source!=site+"?gallery");n++)await Task.Delay(50);
  OK7(Core(home)!=null&&Core(home).Source==site+"?gallery"&&Core(home).DocumentTitle=="Лесное радио","15 click opens real bookmark");
  var b=home;MoveGroup(b,"Студия");NewTab();var c=current;await Visit(site+"?three");MoveGroup(c,"Студия");
  OK7(Search15("новости").Single().Kind==2&&Search15("article.test").Count>=5,"15 local history and host");
  OK7(new[]{"file:///demo","javascript:alert(0)","data:text/plain,hello","https://person:secret@article.test","https://article.test/\u202Ehtml"}.All(url=>Candidate15("test",url,1)==null),"15 reject unsupported links");
  var secret=NewWindow(true);secret.w.Width=715;secret.ShowPanel(2);await secret.Shot("LUMAKI-15-Private");OK7(secret.Get<TextBlock>("Brand").IsVisible&&secret.Get<TextBlock>("Brand").Text=="Прив.","15 private indicator narrow");OK7(secret.ReadSets15().Count==0&&secret.Search15("лес").Count==0,"15 private omits history and bookmarks");
  var hidden=secret.CreateTab12();hidden.Deferred=true;hidden.Url=site;secret.Update(hidden);
  OK7(secret.Search15("article").Single().Live==hidden,"15 private only own tabs");secret.w.Close();w.Activate();
  Preferences(1);Get<TextBox>("Filter").Text="Подсказки";await Shot("LUMAKI-15-Search");
  OK7(matches==3,"15 searchable source switches");
  var second15=NewWindow(false);Source15(2);OK7(!second15.past15&&second15.Search15("новости").Count==0,"15 same space applies privacy source");second15.w.Close();w.Activate();OK7(Search15("новости").Count==0,"15 disable history");
  HidePrefs();
  var set=Collect15("Вечерняя студия",tabs.ToList(),true);
  OK7(tabs.Count==1&&current.Home&&set.Pages.Count==3,"15 save and close");
  Reopen15(set);
  for(int n=0;n<400&&(Core(current)==null||current.Busy||Core(current).Source!=site+"?three");n++)await Task.Delay(50);
  OK7(tabs.Count(t=>t.View!=null)==1&&tabs[0].Pinned&&tabs[0].Deferred&&tabs[2].Url==site+"?gallery"&&current==tabs[3]&&current.Group=="Студия"&&Core(current).DocumentTitle=="Лесное радио","15 restored order pin active tab and lazy load");
  Select(tabs[1]);ShowPanel(10);stay15=true;var rows=Items.Children.OfType<StackPanel>().First();((Button)rows.Children[3]).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));OK7(panel==10&&current==tabs[3],"15 stay open sidebar");Select(tabs[1]);stay15=false;await Shot("LUMAKI-15-Groups");w.Width=715;await Shot("LUMAKI-15-Narrow");
  var strip=Get<ScrollViewer>("TabScroll");Log7("narrow overflow "+strip.ScrollableWidth+" dpi "+VisualTreeHelper.GetDpi(w).PixelsPerInchX);
  OK7(strip.ScrollableWidth<1,"15 four tabs fit compact strip");OK7(bar.Children.OfType<Button>().Last().TranslatePoint(new Point(0,0),w).X<w.ActualWidth-24,"15 narrow toolbar fits");
  ShowPanel(-1);Keys(Key.L,ctrl);address.Text="лес";Show15();await Task.Delay(150);PopupShot15("LUMAKI-15-Compact");Hide15();
  var original=lists[1];lists[1]=Enumerable.Range(0,2000).Select(i=>new Entry("Studio "+i,site+"?item="+i)).ToList();index15=null;
  var timer15=System.Diagnostics.Stopwatch.StartNew();Search15("Studio");var cold=timer15.Elapsed.TotalMilliseconds;timer15.Restart();
  for(int i=0;i<100;i++)Search15("Studio "+i);
  Log7("15 2000 synthetic bookmarks first ms "+cold.ToString("F2")+" warm avg ms "+(timer15.Elapsed.TotalMilliseconds/100).ToString("F2"));
  lists[1]=original;index15=null;
 }
}
