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
 class Theme20{
  public Pack16 pack;public BitmapSource image;public string digest;
 }
 Theme20 pending20;
 const int cap20=12585000;
 byte[] Encode20(Pack16 pack,BitmapSource pic){
  var meta=utf16safe.GetBytes(pack.Texts[kinds16[2]]);Require16(meta.Length<1024);
  int width=pic==null?0:pic.PixelWidth,height=pic==null?0:pic.PixelHeight;Bounds20(width,height);
  using(var s=new MemoryStream())using(var wr=new BinaryWriter(s)){
   wr.Write(0x314D554C);wr.Write(meta.Length);wr.Write(width);wr.Write(height);wr.Write(meta);
   if(pic!=null){
    var converted=new FormatConvertedBitmap(pic,PixelFormats.Bgra32,null,0);
    byte[] bits=new byte[width*height*4];converted.CopyPixels(bits,width*4,0);wr.Write(bits);
   }
   wr.Flush();wr.Write(utf16safe.GetBytes(Digest16(s.ToArray())));wr.Flush();return s.ToArray();
  }
 }
 static void Bounds20(int w20,int h20){
  Require16((w20==0&&h20==0)||(w20>0&&h20>0&&w20<=2400&&h20<=2400&&(long)w20*h20<=3145728));
 }
 Theme20 Decode20(byte[] data){
  Require16(data.Length>80&&data.Length<=cap20);
  using(var s=new MemoryStream(data))using(var br=new BinaryReader(s)){
   Require16(br.ReadInt32()==0x314D554C);
   int len=br.ReadInt32(),width=br.ReadInt32(),height=br.ReadInt32();
   Bounds20(width,height);Require16(len>0&&len<1024&&data.Length==80+len+width*height*4);
   string sum=utf16safe.GetString(data,data.Length-64,64);
   using(var hash=System.Security.Cryptography.SHA256.Create())Require16(sum==BitConverter.ToString(hash.ComputeHash(data,0,data.Length-64)).Replace("-",""));
   var themePack=Parse16(new Dictionary<string,string>{{kinds16[2],utf16safe.GetString(br.ReadBytes(len))}});
   var item=new Theme20{pack=themePack,digest=sum};
   if(width>0){var bits=br.ReadBytes(width*height*4);item.image=BitmapSource.Create(width,height,96,96,PixelFormats.Bgra32,null,bits,width*4);item.image.Freeze();}
   return item;
  }
 }
 Theme20 ReadTheme20(string path){
  CheckDisk12(path);Require16(!priv&&Path.GetExtension(path).Equals(".lumtheme",StringComparison.OrdinalIgnoreCase));
  using(var fs=File.OpenRead(path))using(var br=new BinaryReader(fs)){Require16(fs.Length>80&&fs.Length<=cap20);return Decode20(br.ReadBytes((int)fs.Length));}
 }
 void WriteTheme20(string path,BitmapSource picture){
  Require16(!priv&&path.EndsWith(".lumtheme",StringComparison.OrdinalIgnoreCase)&&path.IndexOf(':',2)<0&&SafeFolder18(Path.GetDirectoryName(path))&&!File.Exists(path));
  var data=Encode20(Build16(4),picture);Decode20(data);
  string temp=Path.Combine(Path.GetDirectoryName(path),Guid.NewGuid().ToString("N")+".tmp");bool own=false;
  try{using(var fs=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){own=true;fs.Write(data,0,data.Length);}File.Move(temp,path);own=false;}
  finally{if(own)File.Delete(temp);}
 }
 void ExportTheme20(){
  if(priv)return;
  try{
   var include=MessageBox.Show(w,"Добавить одно изображение с компьютера? Оно будет видно получателю. «Нет» сохранит оформление без личных изображений. Стикеры и текст не входят в тему.","Экспорт темы",MessageBoxButton.YesNoCancel,MessageBoxImage.Question,MessageBoxResult.No);
   if(include==MessageBoxResult.Cancel)return;BitmapSource picture=null;
   if(include==MessageBoxResult.Yes){
    var src=new Microsoft.Win32.OpenFileDialog{Filter="PNG и JPEG|*.png;*.jpg;*.jpeg",CheckFileExists=true};
    if(src.ShowDialog(w)!=true)return;
    CheckDisk12(src.FileName);
    using(var f=File.OpenRead(src.FileName)){
     byte[] sig=new byte[8];Require16(f.Length<=12582912&&f.Read(sig,0,8)==8);
     string hex=BitConverter.ToString(sig);Require16(hex=="89-50-4E-47-0D-0A-1A-0A"||hex.StartsWith("FF-D8-FF"));
    }
    picture=LocalImage10(src.FileName);Bounds20(picture.PixelWidth,picture.PixelHeight);
   }
   var save=new Microsoft.Win32.SaveFileDialog{Filter="LUMAKI|*.lumtheme",DefaultExt=".lumtheme",FileName="LUMAKI-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".lumtheme",OverwritePrompt=false};
   if(save.ShowDialog(w)!=true)return;WriteTheme20(save.FileName,picture);
   MessageBox.Show(w,"Тема сохранена в выбранной папке.");
  }catch{MessageBox.Show(w,"Не удалось сохранить тему. Выберите новое имя на локальном диске и PNG или JPEG до 12 МиБ.");}
 }
 void ImportTheme20(){
  if(priv)return;
  var dlg=new Microsoft.Win32.OpenFileDialog{Filter="LUMAKI|*.lumtheme",CheckFileExists=true};
  if(dlg.ShowDialog(w)!=true)return;
  try{pending20=ReadTheme20(dlg.FileName);Draw10();Get<ScrollViewer>("LookScroll10").ScrollToTop();}
  catch{pending20=null;MessageBox.Show(w,"Файл не прошёл проверку формата, размера или контрольной суммы.");}
 }
 void PreviewTheme20(){
  var pending=pending20;var pack=pending.pack;
  Caption10("Предпросмотр темы");
  var frame=pack.Styles[game?1:0];int index=pack.Look[12]-1;
  var thumb=pending.image!=null?(Brush)new ImageBrush(pending.image){Stretch=Stretch.UniformToFill}:Card20(index>=0?index:4+frame[0]);
  var card=new Border{Height=132,CornerRadius=new CornerRadius(12),Background=thumb,Margin=new Thickness(3,9,3,6)};
  card.Child=new Border{Width=133,Height=23,CornerRadius=new CornerRadius(frame[11]),Background=Ink("#ED242430"),BorderBrush=Ink(Hex11(pack.Colors[0])?pack.Colors[0]:colors10[frame[1]]),BorderThickness=new Thickness(2)};
  options10.Children.Add(card);
  Caption10((pending.image!=null?"Локальные обои":index>=0?names11[index]:"Без изображения")+" · плитки "+pack.Look[4]+" px");
  Caption10("Оба режима, цвета, формы, часы и видимость ссылок. Сами ссылки, стикеры и режим без персонажей сохраняются. Активный автосезон выключится.",true);
  options10.Children.Add(Pick10("Отмена",false,()=>{pending20=null;Draw10();}));
  options10.Children.Add(Pick10("Применить тему",true,()=>{
   if(pending20!=pending)return;
   try{Use20(pending,false);pending20=null;Draw10();}
   catch{MessageBox.Show(w,"Проверьте доступ к папке и оставьте одно обычное окно этого профиля.");}
  }));
 }
 void Use20(Theme20 item,bool simulate){
  Require16(!priv&&!windows.Any(b=>b!=this&&!b.priv&&b.folder==folder));
  string file=null;bool made=false;bool was=calendar20;var last=undo20;var old=previousWall20;var cal=previousCalendar20;
  Remember20();
  try{
   if(item.image!=null){
    file=Path.Combine(folder,"theme20-"+Guid.NewGuid().ToString("N")+".png");
    Atomic12(file,s=>{var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(item.image));enc.Save(s);});made=true;
    Require16(LocalImage10(file)!=null);
   }
   ApplyTransfer16(item.pack,false,simulate,file,false);
  }catch{
   if(made&&wallpaper!=file)File.Delete(file);
   undo20=last;previousWall20=old;previousCalendar20=cal;
   calendar20=was;throw;
  }
 }
}