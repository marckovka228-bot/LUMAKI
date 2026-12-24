// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Automation;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
partial class Browser{
 // Each mode stores theme, accent, clock format, alignment, font size, tile opacity, captions, stretch, compactness and four independent outlines.
 static int[] Defaults10(bool g){return new[]{g?1:0,g?1:0,0,0,16,65,1,0,g?1:0, 1,45,19,0,20, 0,55,10,0,20, 1,55,10,0,15, 0,60,12,0,20};}
 int[][] styles10={Defaults10(false),Defaults10(true)};
 int[] style10{get{return styles10[game?1:0];}}
 int section10,target10;
 int Offset10{get{return 9+5*target10;}}
 bool lookReady10,dirty10;
 Border look10;
 StackPanel options10;
 bool Showing10{get{return look10!=null&&look10.Visibility==Visibility.Visible;}}
 readonly string[] colors10={"#FF82C1","#67F5A4","#B399FF","#73CEFF","#FFB47C","#F7EEFF"};
 DispatcherTimer save10=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(340)};
 string LookFile10{get{return Path.Combine(folder,"looks10.txt");}}
 static BitmapImage LocalImage10(string path){
  if(path==null||path.Length<4||!Char.IsLetter(path[0])||path[1]!=':'||path[2]!='\\'||path.IndexOf(':',2)>=0)throw new IOException();
  string fullPath=Path.GetFullPath(path);var root=Path.GetPathRoot(fullPath);
  if(new DriveInfo(root).DriveType!=DriveType.Fixed||!new[]{".png",".jpeg",".jpg",".bmp"}.Contains(Path.GetExtension(fullPath).ToLowerInvariant()))throw new IOException();
  string part=root;
  foreach(string piece in fullPath.Substring(root.Length).Split('\\')){
   part=Path.Combine(part,piece);if((File.GetAttributes(part)&(FileAttributes.ReparsePoint|FileAttributes.Offline))!=0)throw new IOException();
  }
  using(var input=File.OpenRead(fullPath)){
   if(input.Length>25165824)throw new IOException();
   var frame=BitmapFrame.Create(input,BitmapCreateOptions.DelayCreation,BitmapCacheOption.None);
   if(frame.PixelWidth<1||frame.PixelHeight<1||(long)frame.PixelHeight*frame.PixelWidth>40000000)throw new IOException();
   input.Position=0;var pic=new BitmapImage();pic.BeginInit();pic.CacheOption=BitmapCacheOption.OnLoad;
   if(frame.PixelWidth>=frame.PixelHeight)pic.DecodePixelWidth=Math.Min(1800,frame.PixelWidth);else pic.DecodePixelHeight=Math.Min(1440,frame.PixelHeight);
   pic.StreamSource=input;pic.EndInit();pic.Freeze();return pic;
  }
 }
 void InitLook10(){
  look10=Get<Border>("Look10");options10=Get<StackPanel>("Options10");
  style10[0]=theme;style10[8]=compact?1:0;
  try{if(File.Exists(LookFile10)){
   var rows=priv?Read21(LookFile10,2048):Load22(LookFile10);int[] max={2,5,2,2,32,100,1,2,1},edge={4,100,26,2,360};
   for(int i=0;i<2;i++){
    var a=rows[i].Split(',').Select(int.Parse).ToArray();
    if(a.Length!=29||a[4]<12||a.Where((v,n)=>v<0||v>(n<9?max[n]:edge[(n-9)%5])).Any())continue;
    styles10[i]=a;
   }
  }}catch(Exception){}
  theme=style10[0];compact=style10[8]!=0;
  B("Palette10").Click+=delegate{ShowLook10(!Showing10);};
  B("LookClose10").Click+=delegate{ShowLook10(false);};B("LookReset10").Click+=delegate{Confirm10();};
  save10.Tick+=delegate{Flush10();};w.Closing+=delegate{Flush10();};
  w.SizeChanged+=delegate{if(Showing10)Width10();};
  Init11();lookReady10=true;
 }
 void Width10(){
  look10.Width=Math.Max(282,Math.Min(345,w.ActualWidth*.31));
  foreach(var b in Get<UniformGrid>("Sections10").Children.OfType<Button>())b.FontSize=look10.Width<320?10.5:12;
 }
 void QueueSave10(){
  style10[0]=theme;style10[8]=compact?1:0;if(priv)return;
  dirty10=true;save10.Stop();save10.Start();
 }
 void Flush10(){
  save10.Stop();if(!dirty10||priv)return;
  try{
   Save11();Save12();if(!hold22.Contains(LookFile10)&&!priv)WriteState22(LookFile10,Join16(styles10.Select(s=>String.Join(",",s))));dirty10=false;
  }catch(Exception){B("LookReset10").Content="Не удалось сохранить стиль";}
 }
 void Mode10(bool value){
  if(game==value)return;
  QueueSave10();game=value;LoadWall();theme=style10[0];compact=style10[8]==1;Apply();if(Showing10)Draw10();
 }
 void ShowLook10(bool show){
  if(look10==null)return;
  if(!show){pending20=null;look10.Visibility=Visibility.Collapsed;Adjust16();Flush10();options10.Children.Clear();return;}
  if(full)Keys(System.Windows.Input.Key.F11,0);
  HidePrefs();ShowPanel(-1);look10.Visibility=Visibility.Visible;Adjust16();Draw10();Width10();Fade(look10);
 }
 void Confirm10(){
  if(MessageBox.Show(w,"Сбросить оформление обоих режимов и удалить уменьшенные копии стикеров? Исходные изображения, заметка, история и закладки сохранятся.","Сброс оформления",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes)Reset10();
 }
 void Reset10(){
  Calendar20(false);pending20=null;undo20=null;ClearCopies12();scenes12=new[]{new Scene12(),new Scene12()};v11=new View11{memo=v11.memo};ResetTimer11();styles10=new[]{Defaults10(false),Defaults10(true)};ModeBar15(0);theme=0;compact=game=false;rail=clock=true;shade=1;wallpaper="";LoadWall();
  var m=Get<CheckBox>("Motion");m.IsChecked=SystemParameters.ClientAreaAnimation;
  if(!priv)m.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));Apply();if(Showing10)Draw10();if(prefs)DrawPreferences();
 }
 void Clock10(){
  var t=Get<TextBlock>("Clock");int[] a=style10;
  string text=clock?DateTime.Now.ToString(new[]{"HH:mm   ·   d MMMM","HH:mm","HH:mm:ss"}[a[2]],System.Globalization.CultureInfo.GetCultureInfo("ru-RU")):"";
  if(t.Text!=text)t.Text=text;
  t.FontSize=a[4];t.HorizontalAlignment=new[]{HorizontalAlignment.Left,HorizontalAlignment.Center,HorizontalAlignment.Right}[a[3]];
  t.Margin=new Thickness(16,6,16,0);
 }
 Brush Stroke10(int index){
  int[] a=style10;var col=(Color)ColorConverter.ConvertFromString(Accent11);
  Brush brush=a[index+3]==0?(Brush)new SolidColorBrush(col):new LinearGradientBrush(col,(Color)ColorConverter.ConvertFromString(Hex11(v11.second)?v11.second:colors10[a[1]==1?0:1]),a[index+4]);
  brush.Opacity=a[index+1]/100.0;brush.Freeze();return brush;
 }
 void Edge10(Border box,int index,bool active){
  if(box==null)return;
  var a=style10;box.CornerRadius=Shape11(index==19?v11.tabs:index==24?v11.cards:0,a[index+2]);
  box.BorderThickness=new Thickness(a[index]);box.BorderBrush=active?Stroke10(index):Brushes.Transparent;
 }
 void Tiles10(){
  var a=style10;var bg=new SolidColorBrush(Color.FromRgb(45,42,59)){Opacity=a[5]/100.0};bg.Freeze();
  foreach(var b in Get<WrapPanel>("Pins").Children.OfType<Button>()){
   b.Width=v11.tiles;Get<WrapPanel>("Pins").MaxWidth=4*(v11.tiles+10)+3;b.Background=bg;b.ApplyTemplate();Edge10(b.Template.FindName("Shell",b) as Border,24,true);
   var stack=b.Content as StackPanel;
   if(stack!=null&&stack.Children.Count==2){
    stack.Children[1].Visibility=a[6]==0?Visibility.Collapsed:Visibility.Visible;
    b.Height=a[6]==1?102:88;
   }else b.Height=a[6]==1?102:88;
  }
 }
 void Decorate10(){
  if(!lookReady10)return;
  var a=style10;var ink=Ink(Accent11);
  var tone=((SolidColorBrush)ink).Color;
  double light=.2126*tone.ScR+.7152*tone.ScG+.0722*tone.ScB;
  B("Find").Foreground=B("Go").Foreground=light<.19?Brushes.White:Ink("#101015");
  B("Find").Background=ink;B("Go").Background=ink;
  Get<TextBlock>("PanelTitle").Foreground=light<.31?Ink("#FFC2DF"):ink;
  Get<Image>("Wallpaper").Stretch=new[]{Stretch.UniformToFill,Stretch.Uniform,Stretch.Fill}[a[7]];
  Edge10(Get<Border>("SearchBox10"),9,true);Edge10(Get<Border>("AddressBox10"),14,true);
  foreach(var t in tabs)if(t.Capsule!=null)Edge10(t.Capsule,19,t==current);
  Clock10();Tiles10();Style11();
 }
 Button Pick10(string text,bool active,Action action){
  var b=ActionButton(text,action);((TextBlock)b.Content).MaxWidth=194;b.Background=active?Ink("#513148"):Ink("#292936");b.Foreground=active?Ink("#FFB4D9"):Ink("#D4D1DF");
  b.Padding=new Thickness(3,8,3,8);b.FontSize=12;b.ToolTip=text;AutomationProperties.SetName(b,text);
  b.Tag=text;return b;
 }
 void Caption10(string s,bool muted=false){
  options10.Children.Add(new TextBlock{Text=s,TextWrapping=TextWrapping.Wrap,Foreground=Ink(muted?"#BBB6CA":"#F3EDF6"),FontSize=muted?12:14,FontWeight=muted?FontWeights.Normal:FontWeights.SemiBold,Margin=new Thickness(3,12,3,6)});
 }
 void Choices10(string[] values,int active,Action<int> change,int columns=0){
  var grid=new UniformGrid{Columns=columns==0?values.Length:columns};
  for(int i=0;i<values.Length;i++){int n=i;grid.Children.Add(Pick10(values[i],i==active,()=>{change(n);Apply();Draw10();}));}
  options10.Children.Add(grid);
 }
 void Switch10(string title,bool on,Action act){
  var b=Pick10(title,false,()=>{act();Apply();Draw10();});
  var line=new DockPanel{Width=look10.Width<315?172:216,Margin=new Thickness(3,0,6,0)};
  var knob=new Border{Width=35,Height=19,CornerRadius=new CornerRadius(10),Background=Ink(on?"#67F5A4":"#565364"),Child=new Border{Width=13,Height=13,CornerRadius=new CornerRadius(7),Margin=new Thickness(3),HorizontalAlignment=on?HorizontalAlignment.Right:HorizontalAlignment.Left,Background=Ink(on?"#15221E":"#D8D7E3")}};
  DockPanel.SetDock(knob,Dock.Right);line.Children.Add(knob);line.Children.Add(new TextBlock{Text=title,TextWrapping=TextWrapping.Wrap,VerticalAlignment=VerticalAlignment.Center,FontSize=13});
  System.Windows.Automation.AutomationProperties.SetName(b,title+(on?" · включено":" · выключено"));b.Content=line;options10.Children.Add(b);
 }
 void Slider10(string title,int value,int min,int max,Action<int> change,string unit){
  var line=new DockPanel{Margin=new Thickness(4,10,4,0)};
  var readout=new TextBlock{Text=value+unit,Foreground=Ink("#67F5A4"),FontSize=13};
  DockPanel.SetDock(readout,Dock.Right);line.Children.Add(readout);
  line.Children.Add(new TextBlock{Text=title,FontSize=13,Foreground=Brushes.White});options10.Children.Add(line);
  var slider=new Slider{Minimum=min,Maximum=max,Value=value,Tag=title,IsSnapToTickEnabled=true,TickFrequency=1,IsMoveToPointEnabled=true,Margin=new Thickness(3,1,3,0)};
  AutomationProperties.SetName(slider,title);slider.ValueChanged+=delegate{int v=(int)Math.Round(slider.Value);readout.Text=v+unit;change(v);Decorate10();QueueSave10();};options10.Children.Add(slider);
 }
 void Draw10(){
  var offset=Get<ScrollViewer>("LookScroll10").VerticalOffset;
  var modes=Get<UniformGrid>("Modes10");modes.Children.Clear();modes.Children.Add(Pick10("Обычный",!game,()=>Mode10(false)));modes.Children.Add(Pick10("Game",game,()=>Mode10(true)));
  var sections=Get<UniformGrid>("Sections10");sections.Children.Clear();
  string[] labels={"Темы","Обои","Контур","Часы","Детали","Стикеры"};
  for(int i=0;i<labels.Length;i++){int n=i;var b=Pick10(labels[n],i==section10,()=>{pending20=null;section10=n;Draw10();Get<ScrollViewer>("LookScroll10").ScrollToTop();});b.Margin=new Thickness(1);b.Padding=new Thickness(0,7,0,7);sections.Children.Add(b);}
  Width10();options10.Children.Clear();var a=style10;
  if(current!=null&&!current.Home)options10.Children.Add(Pick10("Предпросмотр в новой вкладке",true,()=>Preview12(section10)));
  if(section10==0){
   Gallery11(true);if(pending20!=null)return;Caption10("Палитра окна");
   for(int i=0;i<3;i++){
    int n=i;var pick=Pick10(themes[i],theme==i,()=>{Remember20();Calendar20(false);theme=n;a[1]=n;v11.color="";v11.second="";v11.season=-1;Apply();Draw10();});
    var row=new StackPanel{Orientation=Orientation.Horizontal,Width=187};
    row.Children.Add(new Border{Width=65,Height=36,CornerRadius=new CornerRadius(8),Background=new LinearGradientBrush((Color)ColorConverter.ConvertFromString(new[]{"#49273E","#17443D","#402C55"}[i]),(Color)ColorConverter.ConvertFromString(colors10[i]),30)});
    row.Children.Add(new TextBlock{Text=themes[i]+(theme==i?"   ✓":""),FontSize=14,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(16,0,0,0)});pick.Content=row;options10.Children.Add(pick);
   }
   Caption10("Цвет акцента");
   var colors=new UniformGrid{Columns=6};
   string[] names={"Роза","Мята","Сирень","Небо","Персик","Жемчуг"};
   for(int i=0;i<6;i++){int n=i;var pick=Pick10(names[i],false,()=>{Remember20();Calendar20(false);v11.color="";a[1]=n;Apply();Draw10();});
    pick.Content=new Border{Width=22,Height=22,CornerRadius=new CornerRadius(11),Background=Ink(colors10[i]),Child=new TextBlock{Text=a[1]==i?"✓":"",Foreground=Brushes.Black,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center}};colors.Children.Add(pick);}
   options10.Children.Add(colors);Input11("Свой акцент #RRGGBB",v11.color,7,s=>v11.color=s,true);Input11("Второй цвет градиента #RRGGBB",v11.second,7,s=>v11.second=s,true);Caption10("У каждого режима свои цвета, контуры, плитки, стиль часов и плотность панелей.",true);
  }else if(section10==1){
   Gallery11(false);var pic=Get<Image>("Wallpaper").Source;
   Caption10("Фон новой вкладки");
   options10.Children.Add(new Border{CornerRadius=new CornerRadius(12),Height=109,Margin=new Thickness(2,2,2,9),Background=pic==null?start.Background:(Brush)new ImageBrush(pic){Stretch=Stretch.UniformToFill}});
   options10.Children.Add(Pick10("Выбрать с компьютера…",true,()=>{
    var dlg=new Microsoft.Win32.OpenFileDialog{Filter="Изображения|*.jpg;*.jpeg;*.png;*.bmp"};
    if(dlg.ShowDialog(w)!=true)return;
    try{var source=LocalImage10(dlg.FileName);Remember20();Calendar20(false);wallpaper=dlg.FileName;Get<Image>("Wallpaper").Source=source;Apply();Draw10();}catch(Exception){MessageBox.Show(w,"Выберите локальное изображение до 24 МБ и 40 мегапикселей.");}
   }));
   if(pic!=null){
    Caption10("Расположение");Choices10(new[]{"Заполнить","Вписать","Растянуть"},a[7],n=>a[7]=n);
    Caption10("Затемнение");Choices10(alphas.Select(v=>(100-v)+"%").ToArray(),shade,n=>shade=n);
    options10.Children.Add(Pick10("Убрать изображение",false,()=>{Remember20();Calendar20(false);wallpaper="";LoadWall();Apply();Draw10();}));
   }
   Caption10("Общее изображение для двух режимов. Поддерживаются PNG, JPEG и BMP на локальном диске.",true);
  }else if(section10==2){
   int k=Offset10;
   Caption10("Элемент");Choices10(new[]{"Поиск","Адрес","Вкладка","Плитки"},target10,n=>target10=n);
   Caption10("Линия");Choices10(new[]{"Без линии","Акцент","Градиент"},a[k]==0?0:a[k+3]+1,n=>{a[k]=n==0?0:Math.Max(1,a[k]);a[k+3]=Math.Max(0,n-1);});
   Slider10("Толщина",a[k],0,4,n=>{a[k]=n;foreach(var knob in options10.Children.OfType<Slider>().Where(h=>(string)h.Tag=="Яркость контура"||(string)h.Tag=="Угол градиента")){knob.IsEnabled=n>0;knob.Opacity=n>0?1:.35;}var line=options10.Children.OfType<UniformGrid>().ElementAt(1);for(int j=0;j<3;j++){var b=(Button)line.Children[j];bool match=j==(n==0?0:a[k+3]+1);b.Background=Ink(match?"#513148":"#292936");b.Foreground=Ink(match?"#FFB4D9":"#D4D1DF");}}," px");
   Slider10("Яркость контура",a[k+1],0,100,n=>a[k+1]=n,"%");
   if(a[k+3]==1)Slider10("Угол градиента",a[k+4],0,360,n=>a[k+4]=n,"°");
   if(a[k]==0)foreach(var knob in options10.Children.OfType<Slider>().Skip(1)){knob.IsEnabled=false;knob.Opacity=.35;}
   Slider10("Скругление",a[k+2],0,26,n=>a[k+2]=n," px");
   Caption10("Меняется только выбранный элемент. Цвет акцента доступен в разделе «Темы».",true);
  }else if(section10==3){
   Switch10("Показывать часы",clock,()=>clock=!clock);
   if(clock){
    Caption10("Формат");Choices10(new[]{"С датой","ЧЧ:ММ","С секундами"},a[2],n=>a[2]=n);
    Caption10("Расположение");Choices10(new[]{"Слева","По центру","Справа"},a[3],n=>a[3]=n);
    Slider10("Размер часов",a[4],12,32,n=>a[4]=n," px");
   }
   Options11();
  }else if(section10==5){Panel12();
  }else{
   Details11();Caption10("Плитки");Switch10("Подписи",a[6]==1,()=>a[6]=1-a[6]);Slider10("Плотность фона",a[5],0,100,n=>a[5]=n,"%");
   Caption10("Интерфейс");Switch10("Компактный режим",compact,()=>compact=!compact);Switch10("Боковая панель",rail,()=>rail=!rail);
   Caption10("Панель закладок");Choices10(modes15,Mode15,ModeBar15);
   if(!game&&!economy&&SystemParameters.ClientAreaAnimation){
    var m=Get<CheckBox>("Motion");Switch10("Анимации",m.IsChecked==true,()=>{m.IsChecked=m.IsChecked!=true;if(!priv)m.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));});
   }else Caption10("Анимации отключены режимом работы или параметрами Windows.",true);
  }
  Get<ScrollViewer>("LookScroll10").ScrollToVerticalOffset(offset);
 }
}
















