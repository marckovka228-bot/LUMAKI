// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Diagnostics;
using System.Threading.Tasks;
partial class Browser{
 void Press10(string tag){
  var list=Get<UniformGrid>("Sections10").Children.OfType<Button>().Concat(Get<UniformGrid>("Modes10").Children.OfType<Button>()).Concat(options10.Children.OfType<Button>()).Concat(options10.Children.OfType<UniformGrid>().SelectMany(row=>row.Children.OfType<Button>()));
  var b=list.First(x=>Equals(x.Tag,tag));b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
 }
 Slider Slide10(string tag){return options10.Children.OfType<Slider>().First(q=>Equals(q.Tag,tag));}
 void Verify10(){
  OK7(!game&&theme==2&&style10[1]==3&&style10[9]==3&&style10[13]==135&&style10[4]==23&&styles10[1][0]==1&&styles10[1][9]==2,"live style restart two modes");
  OK7(Get<Image>("Wallpaper").Source!=null&&Get<Image>("Wallpaper").Stretch==Stretch.Uniform&&shade==2,"local wallpaper restart");
 }
 async Task Ui10(string site){
  var init=current;await Shot("LUMAKI-10-Before");
  query.Text="Незавершённый запрос";Click("Palette10");
  OK7(Showing10&&start.IsVisible&&look10.IsVisible&&query.Text=="Незавершённый запрос","live page draft preserved");
  Press10("Слива");Press10("Небо");await Shot("LUMAKI-10-Themes");
  Press10("Контур");Press10("Градиент");
  var watch=Stopwatch.StartNew();var radius=Slide10("Скругление");
  for(int i=0;i<50;i++)radius.Value=i%25;
  watch.Stop();Log7("50 radius events ms "+watch.ElapsedMilliseconds);
  Slide10("Толщина").Value=3;Slide10("Яркость контура").Value=95;Slide10("Угол градиента").Value=135;radius.Value=14;
  var border=Get<Border>("SearchBox10");
  OK7(border.BorderThickness.Left==3&&border.BorderBrush is LinearGradientBrush&&border.CornerRadius.TopLeft==14&&Get<Border>("AddressBox10").BorderThickness.Left==0,"search outline isolated");
  query.Clear();await Shot("LUMAKI-10-Contour");
  Press10("Адрес");Press10("Акцент");Slide10("Скругление").Value=7;
  Press10("Вкладка");Slide10("Толщина").Value=2;
  Press10("Плитки");Press10("Градиент");Slide10("Скругление").Value=20;
  var tile=Get<WrapPanel>("Pins").Children.OfType<Button>().First();
  OK7(current.Capsule.BorderThickness.Left==2&&Get<Border>("AddressBox10").CornerRadius.TopLeft==7&&((Border)tile.Template.FindName("Shell",tile)).CornerRadius.TopLeft==20,"tab address tile controls");
  Press10("Часы");Press10("С секундами");Press10("По центру");Slide10("Размер часов").Value=23;
  OK7(Get<TextBlock>("Clock").Text.Length==8&&Get<TextBlock>("Clock").FontSize==23,"clock");
  Press10("Детали");Press10("Подписи");Press10("Компактный режим");Slide10("Плотность фона").Value=87;
  OK7(compact&&tile.Height==88&&Math.Abs(tile.Background.Opacity-.87)<.001,"tile density compact");
  double wide=w.Width;w.Width=725;await Shot("LUMAKI-10-Narrow");
  OK7(Get<ScrollViewer>("LookScroll10").ScrollableWidth==0&&start.ActualWidth>280,"narrow layout");
  w.Width=wide;Press10("Game");Press10("Контур");Press10("Поиск");Slide10("Толщина").Value=2;
  OK7(game&&Get<Image>("Art").Effect==null&&!Get<Grid>("Lumo").RenderTransform.HasAnimatedProperties&&theme==1,"game motion off");
  Press10("Обычный");OK7(theme==2&&style10[9]==3,"normal preset restored");
  bool refused=false;try{LocalImage10(@"\\example.invalid\image.png");}catch(IOException){refused=true;}
  OK7(refused,"UNC rejected before file access");
  var fixture=Path.Combine(folder,"wall.png");var landscape=new DrawingVisual();using(var g=landscape.RenderOpen()){
   g.DrawRectangle(new LinearGradientBrush(Color.FromRgb(29,35,73),Color.FromRgb(232,136,182),90),null,new Rect(0,0,1280,800));
   g.DrawEllipse(Ink("#FFE1B6"),null,new Point(1010,365),100,100);
   g.DrawGeometry(Ink("#524573"),null,Geometry.Parse("M0,480 L210,320 340,420 470,350 720,500 840,410 920,450 1190,300 1280,342 1280,800 0,800 Z"));
   g.DrawGeometry(Ink("#342F51"),null,Geometry.Parse("M0,430 L200,540 425,463 610,556 765,509 917,600 1130,469 1280,522 1280,800 0,800 Z"));
   g.DrawGeometry(Ink("#201E37"),null,Geometry.Parse("M0,530 L250,615 580,680 780,670 960,582 1100,625 1280,553 1280,800 0,800 Z"));
  }
  var raster=new System.Windows.Media.Imaging.RenderTargetBitmap(1280,800,96,96,PixelFormats.Pbgra32);raster.Render(landscape);
  var encoder=new System.Windows.Media.Imaging.PngBitmapEncoder();encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(raster));using(var dest=File.Create(fixture))encoder.Save(dest);
  wallpaper=fixture;LoadWall();Press10("Обои");Press10("Вписать");Press10("50%");
  OK7(Get<Image>("Wallpaper").Source!=null&&Get<Image>("Wallpaper").Opacity==.5,"wallpaper applied");
  await Shot("LUMAKI-10-Wallpaper");Press10("Контур");await Shot("LUMAKI-10-After");Click("LookClose10");OK7(!Showing10&&init==current,"panel close");
  NewTab();var c=await Visit(site);await c.ExecuteScriptAsync("window.lumUnchanged=19");string title=c.DocumentTitle;
  Click("Palette10");Press10("Темы");Press10("Хвоя");Press10("Слива");Press10("Небо");Click("LookClose10");
  OK7(Core(current)==c&&c.DocumentTitle==title&&await c.ExecuteScriptAsync("window.lumUnchanged")=="19","web page retained no reload");
  Close(current);Select(init);Flush10();
  var reset=SwitchProfile("Тест сброса",true);reset.lists[1].Add(new Entry("Site",site));reset.lists[2].Add(new Entry("Visit",site));reset.engine=2;reset.theme=2;reset.Apply();reset.v11.color="#030306";reset.Decorate10();
  OK7(reset.B("Find").Foreground==Brushes.White&&reset.B("Go").Foreground==Brushes.White,"12 contrast for dark custom accent");
  var original=Path.Combine(root07,"Fixture","sample-reset.png");
  using(var src=Resource("canonical-base.png"))using(var dest=File.Create(original))src.CopyTo(dest);
  reset.SetImage12(0,Decode12(original));reset.v11.memo="Сохранить заметку";reset.Reset10();
  OK7(!File.Exists(reset.CopyPath12(0))&&File.Exists(original)&&reset.v11.memo=="Сохранить заметку","12 reset keeps source and note, removes local copy");
  OK7(reset.theme==0&&reset.engine==2&&reset.lists[1].Count==1&&reset.lists[2].Count==1,"reset only styling");
  reset.w.Close();Log7("DPI "+VisualTreeHelper.GetDpi(w).PixelsPerInchX);
 }
}

