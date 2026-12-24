// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Automation;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Threading.Tasks;
partial class Browser {

 class Job16 {public string Name;public bool Done;}
 List<Job16> tasks16=new List<Job16>();
 string note16="",reminder16="";
 string BuddyFile16{get{return Path.Combine(folder,"local-lumo16.txt");}}
 DispatcherTimer clock16;DateTime due16;TextBlock left16;
 TextBox memo16;DispatcherTimer writeNote16;
 void LoadBuddy16(){
  if(priv)return;
  try{
   if(!File.Exists(BuddyFile16)||new FileInfo(BuddyFile16).Length>65536)return;
   var lines=File.ReadAllLines(BuddyFile16);
   if(lines.Length==0)return;
   note16=Encoding.UTF8.GetString(Convert.FromBase64String(lines[0]));
   tasks16=lines.Skip(1).Where(x=>x.Length>1).Take(32).Select(x=>new Job16{Done=x[0]=='1',Name=SingleLine12(x.Substring(1),120)}).ToList();
  }catch(Exception){Note("Не удалось прочитать локальные заметки.");}
 }
 void SaveBuddy16(){
  if(writeNote16!=null)writeNote16.Stop();if(priv)return;
  try{Write16(BuddyFile16,Convert.ToBase64String(Encoding.UTF8.GetBytes(note16))+"\n"+String.Join("\n",tasks16.Select(t=>(t.Done?"1":"0")+t.Name)));}
  catch(Exception){if(!closing12)Note("Не удалось сохранить заметку.");}
 }
 void StopBuddy16(){
  if(clock16!=null)clock16.Stop();if(writeNote16!=null&&writeNote16.IsEnabled)SaveBuddy16();
 }
 void Alarm16(TimeSpan delay,string text){
  if(clock16==null){clock16=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};clock16.Tick+=delegate{Tick16();};}
  due16=DateTime.UtcNow.Add(delay);reminder16=SingleLine12(text,72);
  Get<Border>("Alert16").Visibility=Visibility.Collapsed;
  clock16.Interval=TimeSpan.FromSeconds(1);clock16.Start();Tick16();
 }
 void Tick16(){
  var span=due16-DateTime.UtcNow;
  if(span.TotalSeconds>0){clock16.Interval=TimeSpan.FromSeconds(panel==14&&left16!=null?1:Math.Min(45,Math.Max(1,span.TotalSeconds)));if(left16!=null)left16.Text="Осталось  "+(int)span.TotalMinutes+":"+span.Seconds.ToString("00");return;}
  clock16.Stop();Get<TextBlock>("Alarm16").Text="Люмо   ·   "+(reminder16==""?"Время вышло":reminder16);
  Get<Border>("Alert16").Visibility=Visibility.Visible;if(left16!=null)left16.Text="Время вышло";
 }
 void Buddy16(){
  if(!assistant16)return;if(writeNote16!=null&&writeNote16.IsEnabled)SaveBuddy16();
  Get<TextBlock>("PanelTitle").Text="Люмо";LoadBuddy16();
  var hello=new DockPanel{Margin=new Thickness(3,0,4,10)};
  if(Original12(1)){
   var glow=new Border{Width=53,Height=58,Margin=new Thickness(0,0,8,0),Background=new LinearGradientBrush(Color.FromRgb(177,255,211),Color.FromRgb(50,221,157),90)};
   glow.OpacityMask=new ImageBrush(Get<Image>("Art").Source){Stretch=Stretch.Uniform};var hologram=new Grid{Width=56,Height=60,Margin=new Thickness(0,0,7,0)};glow.Opacity=.46;glow.Margin=new Thickness(0);hologram.Children.Add(new Image{Source=Get<Image>("Art").Source,Width=53,Height=58,Opacity=.82});hologram.Children.Add(glow);hello.Children.Add(hologram);
  }
  hello.Children.Add(Text(priv?"Приватное окно. Всё остаётся в памяти до закрытия.":"Локальные инструменты. Без ИИ и отправки данных в сеть.",13,"#99EDC3"));Items.Children.Add(hello);
  var modes=new UniformGrid{Columns=3};Items.Children.Add(modes);
  var content=new StackPanel();Items.Children.Add(content);
  Action<string> hint=s=>{var t=Text(s,12,"#C2BDCF");t.Margin=new Thickness(5,9,3,6);content.Children.Add(t);};
  Func<string,TextBox> field=s=>{var box=Field09(s,"");var host=(Border)box.Parent;Items.Children.Remove(host);content.Children.Add(host);Placeholder15(box,s);return box;};
  Action<int> draw=null;
  draw=mode=>{
   if(writeNote16!=null&&writeNote16.IsEnabled)SaveBuddy16();
   foreach(var btn in modes.Children.OfType<Button>())btn.Background=Ink((int)btn.Tag==mode?"#57334D":"#292835");
   content.Children.Clear();left16=null;memo16=null;
   if(mode==0){
    hint("Блокнот  ·  до 2 000 знаков");
    memo16=field("Запишите мысль…");memo16.AcceptsReturn=true;memo16.TextWrapping=TextWrapping.Wrap;memo16.VerticalContentAlignment=VerticalAlignment.Top;memo16.Height=94;memo16.VerticalScrollBarVisibility=ScrollBarVisibility.Auto;memo16.MaxLength=2000;memo16.Text=note16;
    memo16.TextChanged+=delegate{
     if(memo16==null)return;note16=memo16.Text;
     if(writeNote16==null){writeNote16=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(350)};writeNote16.Tick+=delegate{SaveBuddy16();};}
     writeNote16.Stop();writeNote16.Start();
    };
    hint("Задачи   ·   "+tasks16.Count(t=>t.Done)+" из "+tasks16.Count);
    var task=field("Новая задача");task.MaxLength=120;
    Action add=()=>{var name=SingleLine12(task.Text.Trim(),120);if(name=="")return;if(tasks16.Count>=32){hint("Лимит 32 задачи.");return;}tasks16.Add(new Job16{Name=name});SaveBuddy16();draw(0);};
    task.KeyDown+=(s,e)=>{if(e.Key==Key.Enter){e.Handled=true;add();}};
    var plus=ActionButton("＋  Добавить",add);plus.Background=Ink("#234039");plus.Foreground=Ink("#93F3BF");content.Children.Add(plus);
    foreach(var t in tasks16){
     var line=new DockPanel();var del=Tool16("\uE711","Удалить задачу",()=>{if(MessageBox.Show(w,"Удалить задачу?","Люмо",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes){tasks16.Remove(t);SaveBuddy16();draw(0);}});
     DockPanel.SetDock(del,Dock.Right);line.Children.Add(del);
     var b=ActionButton("",()=>{t.Done=!t.Done;SaveBuddy16();draw(0);});
     b.Content=Text((t.Done?"✓   ":"○   ")+t.Name,13,t.Done?"#81D8A9":"#F6ECF4");b.ToolTip=t.Name;AutomationProperties.SetName(b,t.Name);line.Children.Add(b);content.Children.Add(line);
    }
   }else if(mode==1){
    hint("Одно тихое напоминание в этом окне. Закрытие окна отменит таймер.");
    var title=field("Напомнить о…");title.MaxLength=72;title.Text=reminder16;
    var minutes=field("Минуты от 1 до 720");minutes.Text="25";minutes.MaxLength=3;
    left16=Text("Выберите длительность",15,"#98F4BD");left16.Margin=new Thickness(6,5,0,12);content.Children.Add(left16);
    if(clock16!=null&&clock16.IsEnabled)Tick16();
    var startButton=ActionButton("Запустить",()=>{int n;if(int.TryParse(minutes.Text,out n)&&n>=1&&n<=720)Alarm16(TimeSpan.FromMinutes(n),title.Text);else hint("Введите от 1 до 720 минут.");});
    content.Children.Add(startButton);content.Children.Add(ActionButton("Отменить",()=>{if(clock16!=null)clock16.Stop();left16.Text="Таймер выключен";}));
   }else{
    hint("Найти и переключиться");
    var search=field("Название или адрес");var hits=new StackPanel();content.Children.Add(hits);
    Action render=()=>{hits.Children.Clear();foreach(var t in tabs.Where(t=>!t.Closed&&(t.Caption29+" "+t.Url).IndexOf(search.Text.Trim(),StringComparison.OrdinalIgnoreCase)>=0).Take(6)){
     var b=ActionButton(t.Caption29,()=>{if(!t.Closed){ShowPanel(-1);Select(t);}});((TextBlock)b.Content).MaxWidth=198;b.FontSize=13;b.ToolTip=t.Url;hits.Children.Add(b);
    }};
    search.TextChanged+=delegate{render();};render();
    content.Children.Add(ActionButton("Новая вкладка",()=>{ShowPanel(-1);NewTab();}));
    var undo=ActionButton("Вернуть вкладку",()=>{ShowPanel(-1);Undo();});undo.IsEnabled=closed.Count>0;content.Children.Add(undo);
    content.Children.Add(ActionButton("Закладки",()=>ShowPanel(1)));
    content.Children.Add(ActionButton("Группы вкладок",()=>ShowPanel(10)));
    content.Children.Add(ActionButton("Закрыть текущую…",()=>{var t=current;if(MessageBox.Show(w,"Закрыть текущую вкладку? Ввод в формах может быть потерян.","Люмо",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)==MessageBoxResult.Yes&&!t.Closed){Close(t);draw(2);}}));
   }
  };
  foreach(string label in new[]{"Заметки","Таймер","Вкладки"}){
   int n=modes.Children.Count;var b=ActionButton(label,()=>draw(n));b.Tag=n;b.FontSize=12;b.Padding=new Thickness(2,7,2,7);modes.Children.Add(b);
  }
  draw(0);
 }
}
