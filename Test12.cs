// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
partial class Browser {
 void Verify12(){
  OK7(!game&&scene12.mode==1&&scene12.layers[0].custom&&scene12.layers[0].scale==74&&cache12[0]!=null&&scenes12[1].mode==2&&Visible12(0)&&!Visible12(1),"12 layers after save, game clean");
 }
 async Task Ui12(string site){
  await Task.Delay(280);Click("Palette10");Press10("Темы");Press10("Сакура");Press10("Стикеры");Press10("Без персонажей");
  OK7(!Background12&&!Visible12(0)&&!Visible12(1)&&Get<Grid>("Duo11").Visibility==Visibility.Collapsed&&Get<Border>("Season11").Background==null&&Get<Image>("Wallpaper").Visibility!=Visibility.Visible&&Get<TextBlock>("Sub11").Visibility==Visibility.Collapsed,"12 clean hides seasonal with both characters");
  await Shot("LUMAKI-12-Clean");
  Press10("Исходный фон");OK7(Seasonal12&&Get<Border>("Season11").Background!=null,"12 season preserved");Press10("Свои слои");
  Press10("Показать Аки");OK7(!Visible12(0)&&Visible12(1),"12 hide Aki");Press10("Показать Аки");Press10("Люмо");Press10("Показать Люмо");OK7(Visible12(0)&&!Visible12(1),"12 hide Lumo");Press10("Показать Люмо");
  Press10("Аки");await Shot("LUMAKI-12-Panel");
  string png=Path.Combine(folder,"sample12.png"),jpg=Path.Combine(folder,"sample12.jpg");
  var frame=new DrawingVisual();using(var d=frame.RenderOpen()){
   d.DrawEllipse(Ink("#FBD06F"),null,new Point(120,120),103,103);
   foreach(int x in new[]{81,159})d.DrawEllipse(Ink("#282839"),null,new Point(x,105),10,14);
   d.DrawEllipse(Ink("#FF90AD"),null,new Point(120,148),21,14);
  }
  var bitmap=new RenderTargetBitmap(240,240,96,96,PixelFormats.Pbgra32);bitmap.Render(frame);
  var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(bitmap));using(var stream=File.Create(png))enc.Save(stream);
  var jpeg=new JpegBitmapEncoder();jpeg.Frames.Add(BitmapFrame.Create(bitmap));using(var stream=File.Create(jpg))jpeg.Save(stream);
  byte[] original=File.ReadAllBytes(jpg);
  SetImage12(0,Decode12(png));SetImage12(1,Decode12(jpg));Apply();Draw10();
  var pixel=new byte[4];cache12[0].CopyPixels(new Int32Rect(0,0,1,1),pixel,4,0);
  OK7(pixel[3]==0&&Visible12(1)&&!Original12(1)&&!Original12(0)&&Get<Grid>("Projector12").Visibility==Visibility.Collapsed,"12 PNG alpha + JPEG replace both");
  string webp=Path.Combine(folder,"demo.webp");File.WriteAllBytes(webp,Convert.FromBase64String("UklGRiIAAABXRUJQVlA4IBYAAAAwAQCdASoBAAEADsD+JaQAA3AAAAAA"));
  try{Log7("WebP WIC width "+Decode12(webp).PixelWidth);}catch(Exception x){Log7("WebP WIC unavailable "+x.GetType().Name);}
  var alpha12=Path.Combine(folder,"sample-alpha.webp");File.WriteAllBytes(alpha12,Convert.FromBase64String("UklGRnwCAABXRUJQVlA4WAoAAAAwAAAACwAACwAASUNDUMgBAAAAAAHIAAAAAAQwAABtbnRyUkdCIFhZWiAH4AABAAEAAAAAAABhY3NwAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAQAA9tYAAQAAAADTLQAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAlkZXNjAAAA8AAAACRyWFlaAAABFAAAABRnWFlaAAABKAAAABRiWFlaAAABPAAAABR3dHB0AAABUAAAABRyVFJDAAABZAAAAChnVFJDAAABZAAAAChiVFJDAAABZAAAAChjcHJ0AAABjAAAADxtbHVjAAAAAAAAAAEAAAAMZW5VUwAAAAgAAAAcAHMAUgBHAEJYWVogAAAAAAAAb6IAADj1AAADkFhZWiAAAAAAAABimQAAt4UAABjaWFlaIAAAAAAAACSgAAAPhAAAts9YWVogAAAAAAAA9tYAAQAAAADTLXBhcmEAAAAAAAQAAAACZmYAAPKnAAANWQAAE9AAAApbAAAAAAAAAABtbHVjAAAAAAAAAAEAAAAMZW5VUwAAACAAAAAcAEcAbwBvAGcAbABlACAASQBuAGMALgAgADIAMAAxADZBTFBIHwAAAAEXIBBIUp98jYgIBwUByDBC0k9XdiJE9H8CUF2S+gAAVlA4IGYAAACQAgCdASoMAAwAAMASJbACdLoAyv+yKwWj5cPFQAD++2ECu4pXmvle6Hz4LcOuB+DoAjhlMf8rvDi8NRIr5l2t71W/xnv9HH8nb/f+f3Rm6/8zb/+B83/F//80//wIqeL//6G4AAA="));
  var actual12=Decode12(alpha12);SetImage12(1,actual12);var saved12=Decode12(CopyPath12(1));
  foreach(var bitmap12 in new[]{actual12,saved12}){
   int[] points12={0,2,7};int[] expected12={0,128,255};
   for(int z=0;z<3;z++){
    bitmap12.CopyPixels(new Int32Rect(points12[z],points12[z],1,1),pixel,4,0);
    OK7(pixel[3]==expected12[z],"12 WebP alpha "+expected12[z]);
   }
  }
  Apply();Draw10();
  string fake=Path.Combine(folder,"fake.png");File.WriteAllText(fake,"<svg/>");bool rejected=false;try{Decode12(fake);}catch(Exception){rejected=true;}
  OK7(rejected,"12 reject renamed SVG");
  var large=Path.Combine(folder,"oversize.png");using(var f=File.Create(large))f.SetLength(12582913);rejected=false;try{Decode12(large);}catch(Exception){rejected=true;}
  OK7(rejected,"12 reject over 12 MiB");
  Slide10("Масштаб").Value=74;Slide10("Непрозрачность").Value=88;Slide10("По горизонтали").Value=72;Slide10("По вертикали").Value=85;
  await Shot("LUMAKI-12-Custom");
  Press10("Люмо");Press10("Вернуть оригинал");OK7(Original12(1)&&!File.Exists(CopyPath12(1))&&File.ReadAllBytes(jpg).SequenceEqual(original),"12 restore deletes copy only");
  Press10("Показать Люмо");Press10("Game");Press10("Без персонажей");Press10("Обычный");
  await Shot("LUMAKI-12-Solo");Click("LookClose10");Flush10();Verify12();
  OK7(!File.ReadAllText(path12).Contains(folder),"12 no input path in settings");
 }
}








