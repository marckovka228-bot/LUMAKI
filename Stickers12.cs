// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Web.Script.Serialization;
using System.Threading.Tasks;

partial class Browser {
 public class Layer12 {
  public bool enabled=true,custom;
  public int scale=86,x=50,y=50,opacity=100;
  public bool Valid(){return scale>=35&&scale<=100&&x>=0&&x<=100&&y>=0&&y<=100&&opacity>=15&&opacity<=100;}
 }
 public class Scene12 {
  public int mode,position=1;
  public Layer12[] layers={new Layer12(),new Layer12()};
  public bool Valid(){return position>=0&&position<=2&&mode>=0&&mode<=2&&layers!=null&&layers.Length==2&&layers.All(l=>l!=null&&l.Valid());}
 }
 Scene12[] scenes12={new Scene12(),new Scene12()};
 Scene12 scene12{get{return scenes12[game?1:0];}}
 readonly BitmapSource[] cache12=new BitmapSource[4];
 int selected12;
 bool importing12;
 string issue12="";
 int Slot12(int i){return (game?2:0)+i;}
 string path12{get{return Path.Combine(folder,"stickers12.json");}}
 string CopyPath12(int slot){return Path.Combine(folder,"local-sticker12-"+slot+".png");}
 bool Background12{get{return scene12.mode!=2&&(scene12.mode==0||!art11.Contains(wallpaper));}}
 bool Seasonal12{get{return scene12.mode==0&&art11.Contains(Paper20);}}
 bool Visible12(int i){return scene12.mode!=2&&!Seasonal12&&scene12.layers[i].enabled;}
 bool Original12(int i){return Visible12(i)&&!scene12.layers[i].custom;}
 static void CheckDisk12(string file){
  if(String.IsNullOrWhiteSpace(file)||file.Length<4||file[1]!=':'||file[2]!='\\'||file.IndexOf(':',2)>=0||!Char.IsLetter(file[0]))throw new IOException();
  var full=Path.GetFullPath(file);var part=Path.GetPathRoot(full);
  if(new DriveInfo(part).DriveType!=DriveType.Fixed)throw new IOException();
  foreach(var piece in full.Substring(part.Length).Split('\\')){
   part=Path.Combine(part,piece);
   if((File.GetAttributes(part)&(FileAttributes.ReparsePoint|FileAttributes.Offline))!=0)throw new IOException();
  }
 }
 static BitmapSource Decode12(string file){
  CheckDisk12(file);string ext=Path.GetExtension(file).ToLowerInvariant();
  using(var src=new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.Read)){
   if(src.Length<16||src.Length>12*1024*1024)throw new InvalidDataException();
   byte[] h=new byte[12];if(src.Read(h,0,12)!=12)throw new IOException();
   var hex=BitConverter.ToString(h);bool png=ext==".png"&&hex.StartsWith("89-50-4E-47-0D-0A-1A-0A");
   bool jpeg=(ext==".jpg"||ext==".jpeg")&&hex.StartsWith("FF-D8-FF");
   bool web=ext==".webp"&&hex.StartsWith("52-49-46-46")&&hex.EndsWith("57-45-42-50");
   if(!(png||jpeg||web))throw new InvalidDataException();
   src.Position=0;
   var frame=BitmapFrame.Create(src,BitmapCreateOptions.DelayCreation|BitmapCreateOptions.IgnoreColorProfile,BitmapCacheOption.None);
   int w=frame.PixelWidth,hg=frame.PixelHeight;
   if(w<1||hg<1||w>6144||hg>6144||(long)w*hg>16000000)throw new InvalidDataException();
   src.Position=0;   BitmapSource bits;
   if(web){
    // WPF's BitmapImage pipeline can discard alpha for the Windows WebP decoder.
    var raw=BitmapFrame.Create(src,BitmapCreateOptions.PreservePixelFormat|BitmapCreateOptions.IgnoreColorProfile,BitmapCacheOption.OnLoad);
    var rgba=new FormatConvertedBitmap(raw,PixelFormats.Bgra32,null,0);
    double scale=Math.Min(1.0,640.0/Math.Max(w,hg));
    bits=scale<1?(BitmapSource)new TransformedBitmap(rgba,new ScaleTransform(Math.Max(scale,1.0/w),Math.Max(scale,1.0/hg))):rgba;
    if(bits.Format!=PixelFormats.Bgra32)bits=new FormatConvertedBitmap(bits,PixelFormats.Bgra32,null,0);
   }else{
    var image=new BitmapImage();image.BeginInit();image.CacheOption=BitmapCacheOption.OnLoad;
    image.CreateOptions=BitmapCreateOptions.IgnoreColorProfile;image.StreamSource=src;
    if(w>hg)image.DecodePixelWidth=Math.Min(640,w);else image.DecodePixelHeight=Math.Min(640,hg);
    image.EndInit();bits=new FormatConvertedBitmap(image,PixelFormats.Bgra32,null,0);
   }
   if(bits.PixelWidth>641||bits.PixelHeight>641)throw new InvalidDataException();
   int stride=checked(bits.PixelWidth*4);var pixels=new byte[checked(bits.PixelHeight*stride)];bits.CopyPixels(pixels,stride,0);
   var result=BitmapSource.Create(bits.PixelWidth,bits.PixelHeight,96,96,PixelFormats.Bgra32,null,pixels,stride);result.Freeze();return result;
  }
 }
 static void Atomic12(string file,Action<Stream> write){
  string tmp=Path.Combine(Path.GetDirectoryName(file),Guid.NewGuid().ToString("N")+".new");
  try{
   using(var output=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None))write(output);
   if(File.Exists(file)){CheckDisk12(file);File.Replace(tmp,file,null);}else File.Move(tmp,file);
  }finally{if(File.Exists(tmp))File.Delete(tmp);}
 }
 void Init12(){
  if(priv||!File.Exists(path12))return;
  try{
   CheckDisk12(path12);if(new FileInfo(path12).Length>8192)throw new InvalidDataException();
   var data=new JavaScriptSerializer{MaxJsonLength=8192}.Deserialize<Scene12[]>(File.ReadAllText(path12));
   if(data==null||data.Length!=2||!data.All(d=>d!=null&&d.Valid()))throw new InvalidDataException();scenes12=data;
   for(int s=0;s<4;s++)if(data[s/2].layers[s%2].custom){
    try{cache12[s]=Decode12(CopyPath12(s));}
    catch(Exception){data[s/2].layers[s%2].enabled=false;issue12="Локальная копия недоступна. Выберите изображение снова.";}
   }
  }catch(Exception){issue12="Не удалось прочитать настройки стикеров.";scene12.mode=2;}
 }
 string last12="";
 void Save12(){
  if(priv)return;
  string json=new JavaScriptSerializer().Serialize(scenes12);if(json==last12)return;
  Atomic12(path12,stream=>{var bytes=System.Text.Encoding.UTF8.GetBytes(json);stream.Write(bytes,0,bytes.Length);});last12=json;
 }
 void SetImage12(int slot,BitmapSource source){
  if(!priv){
   var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(source));
   Atomic12(CopyPath12(slot),f=>encoder.Save(f));
  }
  cache12[slot]=source;
  var settings=scenes12[slot/2];settings.layers[slot%2]=new Layer12{custom=true};settings.mode=1;Save12();
 }
 void ClearCopies12(){
  if(importing12)importToken12++;
  for(int slot=0;slot<cache12.Length;slot++){
   if(!priv&&scenes12[slot/2].layers[slot%2].custom&&cache12[slot]!=null){
    try{var path=CopyPath12(slot);if(File.Exists(path)){CheckDisk12(path);File.Delete(path);}}
    catch(Exception){issue12="Не удалось убрать прежнюю копию с диска.";}
   }
   cache12[slot]=null;
  }
 }
 int importToken12;
 void Restore12(int slot){
  if(!priv&&cache12[slot]!=null&&scenes12[slot/2].layers[slot%2].custom&&File.Exists(CopyPath12(slot))){CheckDisk12(CopyPath12(slot));File.Delete(CopyPath12(slot));}
  cache12[slot]=null;scenes12[slot/2].layers[slot%2]=new Layer12();scenes12[slot/2].mode=1;Save12();
 }
 async void File12(int i){
  if(importing12)return;
  var dlg=new Microsoft.Win32.OpenFileDialog{Title="Локальный стикер",Filter="Изображения|*.png;*.jpg;*.jpeg;*.webp",CheckFileExists=true,Multiselect=false};
  if(dlg.ShowDialog(w)!=true)return;
  int slot=Slot12(i);var file=dlg.FileName;int token=++importToken12;
  importing12=true;issue12="Подготовка…";Draw10();
  try{
   var src=await Task.Run(()=>Decode12(file));if(!w.IsVisible||token!=importToken12)return;
   SetImage12(slot,src);issue12="";
  }catch(Exception){issue12="Не удалось загрузить файл. Нужен локальный PNG, JPEG или поддерживаемый Windows WebP до 12 МБ и 16 Мп.";}
  finally{importing12=false;if(w.IsVisible){Apply();if(Showing10)Draw10();}}
 }
 void Arrange12(){
  var duo=Get<Grid>("Duo11");bool both=Visible12(0)&&Visible12(1);bool any=Visible12(0)||Visible12(1);
  duo.Visibility=any?Visibility.Visible:Visibility.Collapsed;
  Get<TextBlock>("Sub11").Visibility=v11.logo&&(Seasonal12||(Original12(0)&&Original12(1)))?Visibility.Visible:Visibility.Collapsed;
  if(!Original12(1))Get<Border>("Hello11").Visibility=Visibility.Collapsed;
  for(int i=0;i<2;i++){
   var layer=scene12.layers[i];var custom=Get<Image>(i==0?"UserA12":"UserB12");
   custom.Source=cache12[Slot12(i)];custom.Visibility=Visible12(i)&&layer.custom?Visibility.Visible:Visibility.Collapsed;
   var original=Get<FrameworkElement>(i==0?"Aki":"Projector12");original.Visibility=Original12(i)?Visibility.Visible:Visibility.Collapsed;
   FrameworkElement node=layer.custom?(FrameworkElement)custom:original;
   if(!Visible12(i))continue;
   double width=both?302:608,baseX=both?10+i*308:11;
   double scale=layer.scale/100.0,sz=224*scale,ht=202*scale;
   double center=baseX+sz/2+(width-sz)*layer.x/100.0;
   double top=3+(202-ht)*layer.y/100.0;
   node.Opacity=layer.opacity/100.0;
   if(i==1&&!layer.custom){
    node.Margin=new Thickness(center-300,top,300-center,0);node.RenderTransformOrigin=new Point(.5,0);node.RenderTransform=new ScaleTransform(scale,scale);
   }else{node.Width=sz;node.Height=ht;node.Margin=new Thickness(center-sz/2,top,0,0);}
  }
 }
 void Panel12(){
  var sc=scene12;int i=selected12;var layer=sc.layers[i];int slot=Slot12(i);
  Caption10("Персонажи и стикеры");
  Choices10(new[]{"Исходный фон","Свои слои"},sc.mode,n=>sc.mode=n);
  options10.Children.Add(Pick10("Без персонажей",sc.mode==2,()=>{sc.mode=2;Apply();Draw10();}));
  Caption10(sc.mode==2?"Чистый градиент. Обои и слои сохранены.":art11.Contains(wallpaper)?"Аки и Люмо нарисованы на сезонных обоях. Для отдельных слоёв используется градиент.":"Выберите локальный фон в разделе «Обои». Нарисованных на нём героев нельзя скрыть отдельно.",true);
  if(sc.mode!=0){Caption10("Положение поиска");Choices10(new[]{"Слева","Центр","Справа"},sc.position,n=>sc.position=n);}
  if(sc.mode==2)return;
  Choices10(new[]{"Аки","Люмо"},i,n=>selected12=n);
  if(Seasonal12)options10.Children.Add(Pick10("Перейти на отдельные слои",true,()=>{sc.mode=1;Apply();Draw10();}));
  Switch10(i==0?"Показать Аки":"Показать Люмо",layer.enabled,()=>{sc.mode=1;layer.enabled=!layer.enabled;});
  var pic=layer.custom?cache12[slot]:Get<Image>(i==0?"Aki":"Art").Source;
  options10.Children.Add(new Border{Background=Ink("#161620"),Margin=new Thickness(3,6,3,5),Padding=new Thickness(4),CornerRadius=new CornerRadius(12),Child=new Image{Height=76,Source=pic,Stretch=Stretch.Uniform}});
  options10.Children.Add(Pick10("Заменить стикер…",true,()=>File12(i)));
  options10.Children.Add(Pick10("Вернуть оригинал",false,()=>{if(importing12)return;try{Restore12(slot);issue12="";}catch(Exception){issue12="Не удалось изменить локальную копию.";}Apply();Draw10();}));
  if(issue12!="")Caption10(issue12,true);
  if(layer.enabled&&!Seasonal12){
   Slider10("Масштаб",layer.scale,35,100,n=>layer.scale=n,"%");
   Slider10("По горизонтали",layer.x,0,100,n=>layer.x=n,"%");
   Slider10("По вертикали",layer.y,0,100,n=>layer.y=n,"%");
   Slider10("Непрозрачность",layer.opacity,15,100,n=>layer.opacity=n,"%");
  }
  Caption10(priv?"Изменения действуют до закрытия приватного окна.":"PNG и JPEG до 12 МБ, WebP при наличии кодека Windows. Сохраняется уменьшенная копия без метаданных. Настройки слоёв раздельны для обычного режима и Game.",true);
 }
}














