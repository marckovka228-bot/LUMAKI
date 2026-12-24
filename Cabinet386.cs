// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Automation;
using System.Threading.Tasks;

partial class Browser {
 string CabinetPath386(string uid){
  using(var sha=SHA256.Create())return Path.Combine(folder,"local386-"+BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(uid))).Replace("-","")+".bin");
 }
 sealed class Local386{
  internal string Name="";internal byte[] Photo;internal bool Bookmarks,Settings;
 }
 byte[] Scope386(string uid){return Encoding.UTF8.GetBytes("LUMAKI/386/"+Path.GetFullPath(folder).ToUpperInvariant()+"/"+uid);}
 Local386 Load386(string uid){
  if(priv)throw new InvalidOperationException();
  string path=CabinetPath386(uid);if(!File.Exists(path))return new Local386();Real38(path);
  if(new FileInfo(path).Length>256000)throw new IOException();
  var bytes=ProtectedData.Unprotect(File.ReadAllBytes(path),Scope386(uid),DataProtectionScope.CurrentUser);
  using(var r=new BinaryReader(new MemoryStream(bytes))){
   if(r.ReadByte()!=1)throw new IOException();var v=new Local386{Name=r.ReadString(),Bookmarks=r.ReadBoolean(),Settings=r.ReadBoolean()};
   int n=r.ReadInt32();if(n<0||n>220000||n!=r.BaseStream.Length-r.BaseStream.Position||v.Name.Length>48)throw new IOException();
   if(n>0)v.Photo=r.ReadBytes(n);return v;
  }
 }
 void Save386(string uid,Local386 v){
  if(priv||v.Name.Length>48||(v.Photo!=null&&v.Photo.Length>220000))throw new IOException();
  var file=CabinetPath386(uid);if(File.Exists(file))Real38(file);Real38(folder);
  using(var m=new MemoryStream())using(var writer=new BinaryWriter(m)){
   writer.Write((byte)1);writer.Write(v.Name);writer.Write(v.Bookmarks);writer.Write(v.Settings);
   writer.Write(v.Photo==null?0:v.Photo.Length);if(v.Photo!=null)writer.Write(v.Photo);writer.Flush();
   var b=ProtectedData.Protect(m.ToArray(),Scope386(uid),DataProtectionScope.CurrentUser);
   var tmp=file+Guid.NewGuid().ToString("N");using(var s=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){s.Write(b,0,b.Length);s.Flush(true);}
   if(File.Exists(file))File.Replace(tmp,file,null);else File.Move(tmp,file);
  }
 }
 static BitmapSource Picture386(byte[] raw){
  using(var s=new MemoryStream(raw,false)){
   if(raw.Length<24||raw.Length>4194304||!(raw[0]==137&&raw[1]==80&&raw[2]==78&&raw[3]==71||raw[0]==255&&raw[1]==216&&raw[2]==255))throw new InvalidDataException();
   var dec=BitmapDecoder.Create(s,BitmapCreateOptions.DelayCreation|BitmapCreateOptions.IgnoreColorProfile,BitmapCacheOption.None);
   if(!(dec is PngBitmapDecoder||dec is JpegBitmapDecoder)||dec.Frames.Count!=1)throw new InvalidDataException();
   var f=dec.Frames[0];int x=f.PixelWidth,y=f.PixelHeight;
   if(x<=0||y<=0||x>4096||y>4096||(long)x*y>8388608)throw new InvalidDataException();

   int orientation=1;
   if(dec is JpegBitmapDecoder){
    try{var meta=f.Metadata as BitmapMetadata;if(meta!=null)orientation=Convert.ToInt32(meta.GetQuery("/app1/ifd/{ushort=274}"));}catch(NotSupportedException){}
   }
   var fmt=new FormatConvertedBitmap(f,PixelFormats.Bgra32,null,0);
   var pixels=new byte[x*y*4];fmt.CopyPixels(pixels,x*4,0);
   var bitmap=BitmapSource.Create(x,y,96,96,PixelFormats.Bgra32,null,pixels,x*4);bitmap.Freeze();
   return Orient389(bitmap,orientation);
  }
 }
 static BitmapSource Orient389(BitmapSource bitmap,int o){
  if(o<2||o>8)return bitmap;
  var m=new Matrix();
  if(o==2||o==5||o==7)m.Scale(-1,1);
  if(o==4)m.Scale(1,-1);
  if(o==3)m.Rotate(180);
  if(o==5||o==8)m.Rotate(-90);
  if(o==6||o==7)m.Rotate(90);
  var result=new TransformedBitmap(bitmap,new MatrixTransform(m));result.Freeze();return result;
 }
 sealed class Crop389 {
  internal readonly BitmapSource source;
  double x,y;
  internal int side;
  internal Int32Rect Area{get{return new Int32Rect((int)Math.Round(x),(int)Math.Round(y),side,side);}}
  internal Crop389(BitmapSource b){source=b;Zoom(1);Center();}
  internal void Center(){x=(source.PixelWidth-side)/2.0;y=(source.PixelHeight-side)/2.0;}
  internal void Zoom(double z){
   int n=Math.Max(1,(int)Math.Round(Math.Min(source.PixelWidth,source.PixelHeight)/Math.Max(1,Math.Min(6,z))));
   x+=(side-n)/2.0;y+=(side-n)/2.0;side=n;Move(0,0,1);
  }
  internal void Move(double dx,double dy,double width){
   x=Math.Max(0,Math.Min(source.PixelWidth-side,x-dx*side/width));
   y=Math.Max(0,Math.Min(source.PixelHeight-side,y-dy*side/width));
  }
  internal byte[] Export(){
   var frame=new CroppedBitmap(source,Area);
   var thumb=new TransformedBitmap(frame,new ScaleTransform(128.0/side,128.0/side));
   var pixels=new byte[65536];thumb.CopyPixels(pixels,512,0);
   var clean=BitmapSource.Create(128,128,96,96,PixelFormats.Bgra32,null,pixels,512);
   var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(clean));
   using(var output=new MemoryStream()){enc.Save(output);return output.ToArray();}
  }
 }
 static byte[] Photo386(string path){return new Crop389(Read389(path)).Export();}
 static BitmapSource Read389(string path){
  if(!Path.IsPathRooted(path)||path.StartsWith("\\")||path.Length<4||path.Substring(2).Contains(":")||new DriveInfo(Path.GetPathRoot(path)).DriveType!=DriveType.Fixed)throw new IOException();
  Real38(path);using(var f=File.OpenRead(path)){
   if(f.Length<24||f.Length>4194304)throw new IOException();
   return Picture386(new BinaryReader(f).ReadBytes((int)f.Length));
  }
 }
#if QA38
 string file389;Crop389 model389;
#endif
 void Edit389(Surface386 p,Cloud38 client,string uid,string path,Action back){
  var crop=new Crop389(Read389(path));
  if(p.dead||priv)return;
#if QA38
  model389=crop;
#endif
  string home=folder;bool light=Day386(Mode386());
  Head386(p,"Настроить аватар",light,Accent11);
  var stack=p.body;
  var brush=new ImageBrush(crop.source){ViewboxUnits=BrushMappingMode.Absolute,Stretch=Stretch.Fill};
  var mask=new System.Windows.Shapes.Ellipse{Fill=brush,Width=228,Height=228,Focusable=true,Cursor=System.Windows.Input.Cursors.Hand,Stroke=Ink(Accent11),StrokeThickness=2,Margin=new Thickness(0,8,0,8)};
  AutomationProperties.SetName(mask,"Фрагмент аватара. Стрелки сдвигают фото, плюс и минус меняют масштаб.");
  stack.Children.Add(mask);
  var help=Text("Перетаскивайте фото или используйте стрелки. Масштаб меняется колесом и ползунком.",14,light?"#494458":"#D2D0DF");
  help.TextWrapping=TextWrapping.Wrap;help.TextAlignment=TextAlignment.Center;stack.Children.Add(help);
  var zoom=new Slider{Minimum=1,Maximum=6,Value=1,SmallChange=.1,LargeChange=.5,Margin=new Thickness(12,6,12,8),IsMoveToPointEnabled=true};
  AutomationProperties.SetName(zoom,"Масштаб аватара");
  var label=Text("",14,light?"#272137":"#F4F1FA");label.TextAlignment=TextAlignment.Center;label.Margin=new Thickness(0,10,0,0);
  stack.Children.Add(label);stack.Children.Add(zoom);
  Action draw=()=>{var r=crop.Area;brush.Viewbox=new Rect(r.X,r.Y,r.Width,r.Height);label.Text="Масштаб   "+Math.Round(zoom.Value*100)+" %";};
  zoom.ValueChanged+=delegate{crop.Zoom(zoom.Value);draw();};draw();
  Point last=new Point();
  mask.MouseLeftButtonDown+=(s,e)=>{mask.Focus();last=e.GetPosition(mask);mask.CaptureMouse();e.Handled=true;};
  mask.MouseMove+=(s,e)=>{if(!mask.IsMouseCaptured)return;var now=e.GetPosition(mask);crop.Move(now.X-last.X,now.Y-last.Y,mask.Width);last=now;draw();e.Handled=true;};
  mask.MouseLeftButtonUp+=(s,e)=>{mask.ReleaseMouseCapture();e.Handled=true;};
  mask.PreviewMouseWheel+=(s,e)=>{zoom.Value=Math.Max(1,Math.Min(6,zoom.Value*Math.Pow(1.12,e.Delta/120.0)));e.Handled=true;};
  mask.GotKeyboardFocus+=delegate{mask.StrokeThickness=4;};mask.LostKeyboardFocus+=delegate{mask.StrokeThickness=2;};
  mask.PreviewKeyDown+=(s,e)=>{
   switch(e.Key){
    case System.Windows.Input.Key.Left:crop.Move(-4,0,228);break;
    case System.Windows.Input.Key.Right:crop.Move(4,0,228);break;
    case System.Windows.Input.Key.Up:crop.Move(0,-4,228);break;
    case System.Windows.Input.Key.Down:crop.Move(0,4,228);break;
    case System.Windows.Input.Key.Add:case System.Windows.Input.Key.OemPlus:zoom.Value=Math.Min(6,zoom.Value+.1);break;
    case System.Windows.Input.Key.Subtract:case System.Windows.Input.Key.OemMinus:zoom.Value=Math.Max(1,zoom.Value-.1);break;
    default:return;
   }
   draw();e.Handled=true;
  };
  Action<string,Action,string,Action> pair=(a,act,b,run)=>{
   var row=new System.Windows.Controls.Primitives.UniformGrid{Columns=2};
   var l=Button386(a,act);var r=Button386(b,run);l.Margin=r.Margin=new Thickness(3);if(b=="Сохранить")r.Foreground=Ink("#67F5A4");
   row.Children.Add(l);row.Children.Add(r);stack.Children.Add(row);
  };
  pair("По центру",()=>{crop.Center();draw();},"Сбросить",()=>{zoom.Value=1;crop.Center();draw();});
  pair("Отмена",back,"Сохранить",()=>{
   if(p.dead||priv||folder!=home||!stack.Children.Contains(mask))return;
   try{
    if(client==null){
#if !QA38
     throw new InvalidOperationException();
#endif
    }else if(!client.Active386||client.Binding!=uid)throw new InvalidOperationException();
    var data=Load386(uid);data.Photo=crop.Export();Save386(uid,data);back();
   }catch{help.Text="Не удалось сохранить аватар. Проверьте сеанс и доступ к профилю.";}
  });
  mask.Focus();
 }

 void Avatar386(byte[] data){
  var b=B("Account386");b.Content=data==null?(object)"\uE77B":new System.Windows.Shapes.Ellipse{Width=22,Height=22,Fill=new ImageBrush(Picture386(data))};
 }
 void Cabinet386(Surface386 p,Cloud38 client,string mail,string uid,bool mfa,Action security,Action unlock,Action reset,int section=0){
  if(p.dead||priv)return;
  bool light=Day386(Mode386());string fg=light?"#252135":"#F6F4FA",soft=light?"#514E60":"#BDB9CB";
  var v=Load386(uid);Avatar386(v.Photo);
  string[] sections={"Профиль","Безопасность","Устройства","Синхронизация и приватность"};
  Head386(p,sections[section],light,Accent11);
  p.card.MaxWidth=920;p.nav.Visibility=Visibility.Visible;
  Action<int> show=i=>Cabinet386(p,client,mail,uid,mfa,security,unlock,reset,i);
  var nav=p.nav;var body=p.body;
  nav.Width=218;nav.Children.Add(Text("   Аккаунт LUMAKI",17,fg));
  for(int i=0;i<4;i++){
   int j=i;var b=Button386("",()=>{if(!p.busy)show(j);});b.Content=new TextBlock{Text=sections[i],TextWrapping=TextWrapping.Wrap,MaxWidth=182,Foreground=i==section?Ink("#67F5A4"):Brushes.White};
   AutomationProperties.SetName(b,sections[i]);b.HorizontalContentAlignment=HorizontalAlignment.Left;b.Margin=new Thickness(0,9,0,0);b.Padding=new Thickness(10);nav.Children.Add(b);
  }
  Action layout=()=>{bool narrow=p.ActualWidth<735;nav.Width=narrow?Double.NaN:218;
   if(narrow&&p.columns.Children.Contains(nav)){p.columns.Children.Remove(nav);body.Children.Insert(0,nav);}
   else if(!narrow&&body.Children.Contains(nav)){body.Children.Remove(nav);p.columns.Children.Add(nav);}
  };
  p.reflow=layout;layout();
  Func<string,string,StackPanel> row=(name,detail)=>{
   var panel=new StackPanel();var h=Text(name,16,fg);h.FontWeight=FontWeights.SemiBold;h.TextWrapping=TextWrapping.Wrap;panel.Children.Add(h);
   var note=Text(detail,14,soft);note.TextWrapping=TextWrapping.Wrap;note.Margin=new Thickness(0,6,0,6);panel.Children.Add(note);
   body.Children.Add(new Border{CornerRadius=new CornerRadius(14),Background=Ink(light?"#F0F1F7":"#272838"),Padding=new Thickness(16),Child=panel,Margin=new Thickness(0,8,0,4)});return panel;
  };
  Action<Panel,string,Action> add=(panel,text,act)=>{var b=Button386(text,()=>{try{if(!p.dead&&!p.busy)act();}catch{MessageBox.Show(w,"Не удалось применить изменение. Проверьте формат и доступ к файлу.","LUMAKI");}});b.Margin=new Thickness(0,6,0,0);b.MinHeight=34;panel.Children.Add(b);};
  if(p.warning390!="")row("Только в этом окне",p.warning390);if(section==0){
   var r=row(v.Name==""?"Ваш профиль":v.Name,mail+"  ·  Почта подтверждена");
   if(v.Photo!=null)r.Children.Insert(0,new System.Windows.Shapes.Ellipse{Width=64,Height=64,HorizontalAlignment=HorizontalAlignment.Left,Margin=new Thickness(0,0,0,10),Fill=new ImageBrush(Picture386(v.Photo))});
   var input=new TextBox{MaxLength=48,Text=v.Name,Padding=new Thickness(9),Background=Ink("#191925"),Foreground=Brushes.White,CaretBrush=Brushes.White};AutomationProperties.SetName(input,"Отображаемое имя");r.Children.Add(input);
   add(r,"Сохранить имя",()=>{v.Name=input.Text.Trim()==""?"":Label38(input.Text);Save386(uid,v);show(0);});
   var a=row("Аватар","На этом компьютере • PNG или JPEG до 4 МиБ. Сохраняется квадратная миниатюра без метаданных.");
   add(a,"Выбрать изображение",()=>{
#if QA38
    if(file389!=null){Edit389(p,client,uid,file389,()=>show(0));return;}
#endif
    var dialog=new Microsoft.Win32.OpenFileDialog{Filter="PNG, JPEG|*.png;*.jpg;*.jpeg",CheckFileExists=true};if(dialog.ShowDialog(w)==true&&!p.dead){Edit389(p,client,uid,dialog.FileName,()=>show(0));}});
   if(v.Photo!=null)add(a,"Убрать аватар",()=>{v.Photo=null;Save386(uid,v);show(0);});
  }else if(section==1){
   var r=row("Электронная почта",mail+"  ·  Подтверждена");
   bool fresh=client==null||client.Fresh390;if(!fresh)add(r,"Выйти для повторного входа и настройки защиты",p.signout);else if(client==null||client.GoogleEmail384==null)add(r,"Запросить сброс пароля",reset);
   var s=row("Двухфакторный вход",mfa?"Код TOTP проверен при входе.":"Не подключён. По желанию добавьте приложение для кодов TOTP. После подключения код понадобится при входе.");
   if(!mfa&&fresh)add(s,"Подключить аутентификатор",security);
  }else if(section==2){
   var r=row("Этот компьютер","Windows • LUMAKI "+Stable38+"\nПрофиль «"+identity+"». "+(Stored390()?"Вход сохранён на этом устройстве.":"Сеанс до закрытия вкладки.")+" Список других устройств недоступен.");
   add(r,"Выйти на этом устройстве",()=>p.signout());
  }else{
   var r=row("Обмен данными недоступен","Доступ к Firestore закрыт. Выбор сохраняется локально. Автоматической отправки нет.");
   add(r,"Закладки и папки   ·   "+On(v.Bookmarks),()=>{v.Bookmarks=!v.Bookmarks;Save386(uid,v);show(3);});
   add(r,"Настройки интерфейса   ·   "+On(v.Settings),()=>{v.Settings=!v.Settings;Save386(uid,v);show(3);});
   row("Приватность","Нет телеметрии аккаунта LUMAKI. Для авторизации используются сервисы Firebase. Пароли сайтов, история, cookies и приватные вкладки в обмен не включены.");
   if(Cloud38.StoreEnabled386&&(v.Bookmarks||v.Settings))add(r,"Открыть хранилище",unlock);
  }
  if(section!=2)add(body,"Выйти из аккаунта",()=>p.signout());
 }
}






