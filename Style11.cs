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
using System.Windows.Threading;
using System.Web.Script.Serialization;
using System.Text.RegularExpressions;
partial class Browser{
 public class View11{
  public int season=-1,pos=1,font,size=48,tiles=98,buttons,tabs,cards,zone,minutes=25,dial;
  public bool logo=true,links=true,world,week,note,focus,hello;
  public string name="",memo="",color="",second="";
 }
 View11 v11=new View11();
 static string[] art11={"Spring","Summer","Autumn","Winter"},names11={"Сакура","Закат","Янтарь","Снег"},fonts11={"Segoe UI","Georgia","Consolas","Trebuchet MS"},zones11={"Tokyo Standard Time","GMT Standard Time","Eastern Standard Time","Russian Standard Time"},cities11={"Токио","Лондон","Нью-Йорк","Москва"};
 static BitmapImage[] previews11=new BitmapImage[4];
 static BitmapImage Picture11(int n,bool small){
  if(small&&previews11[n]!=null)return previews11[n];
  using(var input=Resource("LUMAKI-"+art11[n]+".png")){
   var pic=new BitmapImage();pic.BeginInit();pic.CacheOption=BitmapCacheOption.OnLoad;if(small)pic.DecodePixelWidth=260;
   pic.StreamSource=input;pic.EndInit();pic.Freeze();if(small)previews11[n]=pic;return pic;
  }
 }
 static BitmapImage SeasonImage11(string id){int i=Array.IndexOf(art11,id);return i<0?null:Picture11(i,false);}
 string file11{get{return Path.Combine(folder,"design11.json");}}
 static bool Hex11(string s){return s!=null&&Regex.IsMatch(s,@"\A#[0-9a-fA-F]{6}\z");}
 void Init11(){
  if(!priv&&File.Exists(file11))try{
   var p=new JavaScriptSerializer{MaxJsonLength=8192}.Deserialize<View11>(File.ReadAllText(file11));
   if(p.season>=-1&&p.season<=3&&new[]{p.pos,p.font,p.zone,p.buttons,p.tabs,p.cards,p.dial}.All(x=>x>=0&&x<=3)&&p.pos<3&&p.dial<3&&p.size>=26&&p.size<=72&&p.tiles>=86&&p.tiles<=130&&p.minutes>=1&&p.minutes<=90&&p.name.Length<=18&&p.memo.Length<=140)v11=p;
  }catch(Exception){}
  Init12();LoadPins11();start.SizeChanged+=delegate{Layout11();};
  Get<Image>("Mini11").Source=Get<Image>("Art").Source;
  if(!test&&!fresh21&&v11.hello)w.ContentRendered+=Welcome11;
 }
 void Welcome11(object sender,EventArgs args){
  w.ContentRendered-=Welcome11;if(!start.IsVisible||!Original12(1))return;
  var hello=Get<Border>("Hello11");hello.Visibility=Visibility.Visible;Fade(hello);
  var timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(2)};
  System.Windows.Input.KeyEventHandler key=null;System.Windows.Input.MouseButtonEventHandler mouse=null;
  Action end=()=>{timer.Stop();hello.Visibility=Visibility.Collapsed;w.PreviewKeyDown-=key;w.PreviewMouseDown-=mouse;};
  key=delegate{end();};mouse=delegate{end();};w.PreviewKeyDown+=key;w.PreviewMouseDown+=mouse;timer.Tick+=delegate{end();};timer.Start();
 }
 void Save11(){
  string tmp=file11+".new";File.WriteAllText(tmp,new JavaScriptSerializer().Serialize(v11));
  if(File.Exists(file11))File.Replace(tmp,file11,null);else File.Move(tmp,file11);
 }
 void Gallery11(bool paired){if(paired){Catalog20();return;}
  Caption10(paired?"Времена года":"Сменить только фон");
  var grid=new UniformGrid{Columns=2};
  for(int i=0;i<4;i++){
   int n=i;var b=Pick10(names11[i],wallpaper==art11[i],()=>{
    Remember20();Calendar20(false);wallpaper=art11[n];
    if(paired){theme=n==0?1:n==3?2:0;style10[1]=new[]{0,4,4,3}[n];v11.season=n;v11.pos=0;v11.color=new[]{"#FF9BC3","#FFAA8C","#FFBE62","#97D9FF"}[n];}
    LoadWall();Apply();Draw10();
   });
   var card=new StackPanel();card.Children.Add(new Border{Width=94,Height=55,CornerRadius=new CornerRadius(8),Background=new ImageBrush(Picture11(i,true)){Stretch=Stretch.UniformToFill}});
   card.Children.Add(new TextBlock{Text=names11[i],HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,4,0,0)});b.Content=card;grid.Children.Add(b);
  }
  options10.Children.Add(grid);
 }
 void Input11(string label,string text,int limit,Action<string> change,bool hex=false){
  Caption10(label,true);var field=new TextBox{Background=Ink("#15151F"),Foreground=Brushes.White,CaretBrush=Brushes.White,Text=text,MaxLength=limit,Padding=new Thickness(7),Margin=new Thickness(3),BorderBrush=Ink("#484456")};
  System.Windows.Automation.AutomationProperties.SetName(field,label);
  field.TextChanged+=delegate{if(hex&&field.Text!=""&&!Hex11(field.Text)){field.BorderBrush=Ink("#FF7099");return;}field.BorderBrush=Ink("#67F5A4");change(field.Text);Decorate10();QueueSave10();};
  options10.Children.Add(field);
 }
 void Details11(){
  var p=v11;
  Caption10("Поиск и плитки");Choices10(new[]{"Слева","Центр","Справа"},scene12.mode==0?p.pos:scene12.position,n=>{if(scene12.mode==0)p.pos=n;else scene12.position=n;});
  Switch10("Логотип",p.logo,()=>p.logo=!p.logo);
  if(p.logo){
   Input11("Своё название · пусто для LUMAKI",p.name,18,s=>p.name=s);
   Choices10(fonts11,p.font,n=>p.font=n,2);Slider10("Размер названия",p.size,26,72,n=>p.size=n," px");
  }
  Switch10("Быстрые ссылки",p.links,()=>p.links=!p.links);
  Slider10("Ширина плитки",p.tiles,86,130,n=>p.tiles=n," px");
  var shapes=new[]{"Мягкие","Прямые","Лист","Овал"};
  Caption10("Вкладки");Choices10(shapes,p.tabs,n=>p.tabs=n);
  Caption10("Кнопки навигации");Choices10(shapes,p.buttons,n=>p.buttons=n);
  Caption10("Форма плиток");Choices10(shapes,p.cards,n=>p.cards=n);
  Switch10("Приветствие при запуске",p.hello,()=>p.hello=!p.hello);
  Caption10("Формы, виджеты и свои цвета общие для обоих режимов.",true);
 }
 CornerRadius Shape11(int variant,int radius){
  return variant==1?new CornerRadius(0):variant==2?new CornerRadius(17,2,17,2):new CornerRadius(variant==3?65:radius);
 }
 void Layout11(){
  var image=Get<Image>("Wallpaper");if(Seasonal12&&style10[7]==0){image.Visibility=Visibility.Hidden;var frame=Get<Border>("Season11");var old=frame.Background as ImageBrush;if(old==null||old.ImageSource!=image.Source||old.Opacity!=alphas[shade]/100.0)frame.Background=new ImageBrush(image.Source){Stretch=Stretch.UniformToFill,AlignmentX=AlignmentX.Right,Opacity=alphas[shade]/100.0};}else{image.Visibility=Background12?Visibility.Visible:Visibility.Hidden;Get<Border>("Season11").Background=null;}
  int position=scene12.mode==0?v11.pos:scene12.position;var box=Get<Viewbox>("Body11");bool middle=position==1||start.ActualWidth<610;
  box.HorizontalAlignment=middle?HorizontalAlignment.Center:position==0?HorizontalAlignment.Left:HorizontalAlignment.Right;
  box.MaxWidth=middle?680:Math.Max(300,start.ActualWidth*.48);
  box.Margin=new Thickness(15,46,15,Get<StackPanel>("Cards11").Children.Count>0?85:48);Layout14(box);
 }
 void Style11(){if(loaded20!=Paper20)LoadWall();
  var p=v11;
  
  if(p.season>=0)Get<Grid>("Strip").Background=Ink(new[]{"#412B40","#572F38","#4B3026","#26354E"}[p.season]);
  var title=Get<TextBlock>("Word11");title.FontSize=p.size;title.MaxWidth=624;title.TextTrimming=TextTrimming.CharacterEllipsis;title.ToolTip=p.name==""?null:p.name;title.FontFamily=new FontFamily(fonts11[p.font]);
  title.Visibility=Get<TextBlock>("Sub11").Visibility=p.logo?Visibility.Visible:Visibility.Collapsed;
  if(title.Tag as string!=p.name){
   title.Tag=p.name;title.Inlines.Clear();
   if(p.name!="")title.Text=p.name;else{
    title.Inlines.Add(new System.Windows.Documents.Run("LUM"){Foreground=Ink("#67F5A4")});
    title.Inlines.Add(new System.Windows.Documents.Run("AKI"){Foreground=Ink("#FF82C1")});
   }
  }
  var host=Get<WrapPanel>("Pins");host.Visibility=B("Edit").Visibility=p.links?Visibility.Visible:Visibility.Collapsed;
  foreach(string id in new[]{"Find","Go","Back","Next","Refresh","Home"}){
   var b=B(id);b.ApplyTemplate();var border=b.Template.FindName("Shell",b) as Border;if(border!=null)border.CornerRadius=Shape11(p.buttons,10);
  }
  Tone20();Arrange12();Cards11();Layout11();Tune12();
 }
 string Accent11{get{return calendar20?accents20[Now20]:Hex11(v11.color)?v11.color:colors10[style10[1]];}}
 TextBlock world11,focus11;Button play11;TimeZoneInfo zone11;
 DateTime end11;int remaining11;bool running11,finished11;
 void Options11(){
  var p=v11;
  if(clock){Caption10("Циферблат");Choices10(new[]{"Текст","Плашка","Табло"},p.dial,n=>p.dial=n);}
  Switch10("Мировое время",p.world,()=>p.world=!p.world);
  if(p.world)Choices10(cities11,p.zone,n=>p.zone=n,2);
  Switch10("Неделя",p.week,()=>p.week=!p.week);
  Switch10("Фокус",p.focus,()=>{p.focus=!p.focus;ResetTimer11();});
  if(p.focus){Caption10("Минуты · выбор сбросит отсчёт",true);Choices10(new[]{"1","15","25","45"},Array.IndexOf(new[]{1,15,25,45},p.minutes),n=>{p.minutes=new[]{1,15,25,45}[n];ResetTimer11();});}
  if(!priv){Switch10("Заметка",p.note,()=>p.note=!p.note);if(p.note)Input11("Только в этом пространстве",p.memo,140,s=>p.memo=s);}
 }
 void ResetTimer11(){running11=finished11=false;remaining11=v11.minutes*60;Tick11();Tune12();}
 void Play11(){
  if(!running11){if(remaining11<=0)ResetTimer11();end11=DateTime.UtcNow.AddSeconds(remaining11);}
  running11=!running11;Tick11();Tune12();
 }
 void Tick11(){
  if(world11!=null&&zone11!=null)world11.Text=cities11[v11.zone]+"\n"+TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow,zone11).ToString("HH:mm");
  if(focus11==null)return;
  if(running11){
   remaining11=Math.Max(0,(int)Math.Ceiling((end11-DateTime.UtcNow).TotalSeconds));
   if(remaining11==0){running11=false;finished11=true;if(!test)System.Media.SystemSounds.Asterisk.Play();}
  }
  focus11.Text=finished11?"Перерыв":TimeSpan.FromSeconds(remaining11).ToString(@"mm\:ss");
  play11.Content=running11?"Ⅱ":"▶";play11.ToolTip=running11?"Пауза":"Старт";
 }
 TextBlock Card11(string text){
  var t=new TextBlock{Text=text,Foreground=Ink("#EAFFF5"),VerticalAlignment=VerticalAlignment.Center,TextWrapping=TextWrapping.Wrap,MaxWidth=180,MaxHeight=45,TextTrimming=TextTrimming.CharacterEllipsis,FontSize=14};
  var row=new StackPanel{Orientation=Orientation.Horizontal};row.Children.Add(t);
  Get<StackPanel>("Cards11").Children.Add(new Border{Background=Ink("#E41D1C2A"),CornerRadius=new CornerRadius(13),Height=58,Margin=new Thickness(0,0,7,0),Padding=new Thickness(12,4,12,4),Child=row});return t;
 }
 string signature11="";
 void Cards11(){
  var p=v11;var t=Get<TextBlock>("Clock");
  t.FontFamily=new FontFamily(p.dial==2?"Consolas":"Segoe UI");
  t.Background=p.dial==0?null:Ink(p.dial==1?"#DA282337":"#E411231F");t.Padding=new Thickness(p.dial==0?0:9,4,9,4);
  t.Foreground=Ink(p.dial==2?"#67F5A4":"#FFFFFF");t.Visibility=clock?Visibility.Visible:Visibility.Collapsed;
  string signature=""+p.world+p.week+p.focus+p.note+p.zone+DateTime.Today.Ticks+p.memo;
  if(signature==signature11)return;signature11=signature;
  Get<StackPanel>("Cards11").Children.Clear();world11=focus11=null;
  if(p.world)try{zone11=TimeZoneInfo.FindSystemTimeZoneById(zones11[p.zone]);world11=Card11("");}catch(Exception){Card11("Пояс недоступен");}
  if(p.week){
   var today=DateTime.Today;var mon=today.AddDays(-(((int)today.DayOfWeek+6)%7));
   var label=Card11("Пн  Вт  Ср  Чт  Пт  Сб  Вс\n");label.FontFamily=new FontFamily("Consolas");label.MaxWidth=235;
   foreach(int n in Enumerable.Range(0,7)){var day=mon.AddDays(n);label.Inlines.Add(new System.Windows.Documents.Run(day.ToString("dd")+(n==6?"":"  ")){Foreground=day==today?Ink("#67F5A4"):Brushes.White,FontWeight=day==today?FontWeights.Bold:FontWeights.Normal});}
  }
  if(p.focus){
   focus11=Card11("");if(remaining11==0&&!finished11)remaining11=p.minutes*60;
   var row=(StackPanel)focus11.Parent;row.Children.Add(play11=ActionButton("▶",Play11));var reset=ActionButton("↺",ResetTimer11);reset.ToolTip="Сбросить";row.Children.Add(reset);
  }
  if(p.note&&!priv)Card11(p.memo==""?"Заметка · Оформление → Часы":p.memo).ToolTip=p.memo;
  Tick11();
 }
}
















