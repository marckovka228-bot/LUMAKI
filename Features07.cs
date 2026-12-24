// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Automation;
using System.Speech.Synthesis;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
partial class Browser {
 string root07,identity="Личный";
 bool stage7;
 HashSet<string> silentSites=new HashSet<string>();
 string ProfilesDir {get{return Path.Combine(root07,"Profiles");}}
 StackPanel Badge(int i,bool label){
  var row=new StackPanel{Orientation=Orientation.Horizontal};
  row.Children.Add(new Border{Width=21,Height=21,Background=Ink(new[]{"#DA552C","#326BD4","#087976","#C93130"}[i]),CornerRadius=new CornerRadius(8),Child=new TextBlock{Text=new[]{"D","G","b","Я"}[i],FontWeight=FontWeights.Bold,FontSize=14,Foreground=Brushes.White,VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Center}});
  row.Children.Add(new TextBlock{Text=label?providers[i]:"▾",Margin=new Thickness(6,0,4,0),VerticalAlignment=VerticalAlignment.Center});return row;
 }
 void UpdateProvider(){
  foreach(var b in new[]{B("ProviderBar"),B("ProviderHome")}){
   b.Content=chosen31==null?(object)Badge(engine,false):Text("!"+chosen31.key+" ▾",12,"#8EF1BC");b.ToolTip="Поиск · "+Preferred31;AutomationProperties.SetName(b,b.ToolTip.ToString());
  }
 }
 void ChooseEngine(int i){
  if(chosen31!=null&&!CommitSearch31(custom31,""))return;engine=i;Apply();
  if(!priv)foreach(var q in windows.Where(x=>x!=this&&!x.priv&&x.folder==folder)){q.engine=i;q.UpdateProvider();q.Get<TextBlock>("Hint").Text="Поиск "+providers[i]+" или адрес сайта";}
 }
 void Init07(){
  B("RailToggle").Content="\uE8A9";
  B("RailToggle").Click+=delegate{if(quiet17){Quiet17(false);return;}rail=!rail;if(!rail)ShowPanel(-1);Apply();};
  B("Profiles07").Visibility=Visibility.Collapsed;B("Profiles07").Click+=delegate{TogglePanel(8);};
  B("Passwords").Click+=delegate{Preferences(4);};
  foreach(var b in new[]{B("ProviderBar"),B("ProviderHome")})b.Click+=delegate{
   var menu=Menu293();menu.PlacementTarget=b;menu.Placement=System.Windows.Controls.Primitives.PlacementMode.Bottom;
   for(int i=0;i<4;i++){int n=i;var item=Choice(providers[n],()=>{ChooseEngine(n);(b==B("ProviderHome")?query:address).Focus();});item.Header=Badge(n,true);item.IsChecked=chosen31==null&&engine==n;menu.Items.Add(item);}
   if(!priv)MenuSearch31(menu);b.ContextMenu=menu;menu.IsOpen=true;
  };
  var brand=Get<TextBlock>("Brand");
  if(!priv){
   brand.Text=folder==root07?"LUMAKI OSS":identity;
   brand.MaxWidth=104;brand.TextTrimming=TextTrimming.CharacterEllipsis;
   brand.ToolTip= "Профиль · "+identity;brand.Cursor=Cursors.Hand;
   System.Windows.Shell.WindowChrome.SetIsHitTestVisibleInChrome(brand,true);
   brand.MouseLeftButtonDown+=(s,e)=>{e.Handled=true;TogglePanel(8);};
   w.Title="LUMAKI Open Source Preview · "+identity;
   try{if(File.Exists(AudioFile))silentSites.UnionWith(File.ReadAllLines(AudioFile));}catch(IOException){}
  }
  AutomationProperties.SetName(address,"Адрес или поиск");
  AutomationProperties.SetName(query,"Поиск на стартовой странице");
  foreach(string id in new[]{"Back","Next","Home","Refresh","Add","Menu","Library","Go","RailToggle","Profiles07","Passwords","Settings","CloseWin","MaxWin","MinWin"}){
   var b=B(id);if(b!=null)AutomationProperties.SetName(b,b.ToolTip==null?id:b.ToolTip.ToString());
  }
  w.Closing+=delegate{CloseReader();};
 }
 Dictionary<string,string> Accounts(){
  var result=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase){{"Личный",root07}};
  if(Directory.Exists(ProfilesDir))Real38(ProfilesDir);if(Directory.Exists(ProfilesDir))foreach(string path in Directory.GetDirectories(ProfilesDir)){
   Guid id;string name=Path.Combine(path,"name.txt");
   if(!Guid.TryParseExact(Path.GetFileName(path),"N",out id)||(File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0||!File.Exists(name))continue;
   string label;try{Real38(name);if(new FileInfo(name).Length>512)continue;label=Label38(File.ReadAllText(name));}catch{continue;}
   if(label!=""&&!result.ContainsKey(label))result.Add(label,path);
  }
  return result;
 }
 Browser SwitchProfile(string name,bool create){
  if(priv||String.IsNullOrWhiteSpace(name))return null;
  name=Label38(name);
  using(var gate=File.Open(Path.Combine(root07,"profile-list38.lock"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None)){
  var accounts=Accounts();string path;bool newly36=false;
  if(create&&accounts.ContainsKey(name))throw new IOException("Это имя уже занято. Другой профиль не открыт. Выберите новое имя.");
  if(!accounts.TryGetValue(name,out path)){
   if(!create)return null;
   path=Path.Combine(ProfilesDir,Guid.NewGuid().ToString("N"));
   Directory.CreateDirectory(path);File.WriteAllText(Path.Combine(path,"name.txt"),name);newly36=true;
  }
  if(!create&&path!=folder){
   if(path!=root07&&Guarded38(path)){if(!Prompt38(path,name,false,false))return null;}
   else if(!test&&MessageBox.Show(w,"Открыть отдельное окно профиля «"+name+"»? В нём могут быть активные сеансы сайтов.","Смена профиля",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return null;
  }
  var b=windows.LastOrDefault(x=>x.folder==path&&!x.priv);
  if(b!=null){if(b.w.WindowState==WindowState.Minimized)b.w.WindowState=WindowState.Normal;b.w.Activate();return b;}
  b=new Browser{created36=newly36,identity=name,folder=path,root07=root07,secondary=true,test=test,extra=extra,stage7=stage7};
  b.Init();if(b.restore)b.ArmRestore13();b.w.Show();return b;}
 }
 void ChooseProfile(string name,bool create){
  try{SwitchProfile(name,create);ShowPanel(8);}catch(Exception ex){MessageBox.Show(w,ex.Message,"Не удалось открыть профиль");}
 }
 void Profiles(){
  Get<TextBlock>("PanelTitle").Text="Локальные профили";
  if(priv)return;
  Note("Сейчас  ·  "+identity).Foreground=Ink("#67F5A4");
  try{var entries=Accounts();Note("На этом ПК  ·  "+entries.Count);foreach(var pair in entries)Row((pair.Value==folder?"✓   ":pair.Value!=root07&&Guarded38(pair.Value)?"🔒   ":"↗   ")+pair.Key,()=>ChooseProfile(pair.Key,false));}
  catch(Exception){Note("Не удалось прочитать список.");}
  Row("＋   Новый профиль",NewProfile386);
  Note("У каждого профиля свои закладки, история, настройки и данные сайтов. Профиль открывается в отдельном окне.");
  Row("Профиль и защита…",()=>Preferences(8));Note("Для разных людей используйте отдельные учётные записи Windows.");
 }
 string AudioFile{get{return Path.Combine(folder,"muted-sites.txt");}}
 void ApplyAudio(Tab t,CoreWebView2 c){
  try{var site=Origin(c.Source);if(site!=t.SoundOverride)t.SoundOverride="";c.IsMuted=t.ManualMute||(silentSites.Contains(site)&&t.SoundOverride!=site);}catch(NotImplementedException){}
 }
 void ToggleAudio(){
  if(!Page())return;
  var c=Core(current);
  if(silentSites.Contains(Origin(c.Source))){current.ManualMute=false;current.SoundOverride=c.IsMuted?Origin(c.Source):"";ApplyAudio(current,c);return;}
  current.ManualMute=!c.IsMuted;ApplyAudio(current,c);
 }
 void ToggleSite(){
  if(!Page())return;
  string site=Origin(Core(current).Source);if(site=="")return;
  bool mute=!silentSites.Contains(site);
  foreach(var b in windows.Where(x=>x.folder==folder&&x.priv==priv&&(!priv||x==this))){
   if(mute)b.silentSites.Add(site);else b.silentSites.Remove(site);
   foreach(var tab in b.tabs){
    var c=b.Core(tab);if(c!=null&&Origin(c.Source)==site){tab.ManualMute=false;tab.SoundOverride="";b.ApplyAudio(tab,c);}
   }
  }
  if(!priv)try{File.WriteAllLines(AudioFile,silentSites);}catch(Exception){MessageBox.Show(w,"Настройка звука действует только в этом сеансе.");}
 }
 DockPanel reader;TextBox article;SpeechSynthesizer voice;
 int size07=21,face07,theme07,width07=720;
 void CloseReader(){
  if(reader==null)return;SavePosition19();
  if(voice!=null){try{voice.SpeakAsyncCancelAll();voice.Dispose();}catch(Exception){}voice=null;}
  ((Grid)views.Parent).Children.Remove(reader);reader=null;article=null;views.Visibility=Visibility.Visible;if(current!=null&&current.Home){start.Visibility=Visibility.Visible;Animate();}
 }
 void Format07(bool save){
  var palette=new[]{"#161620","#F6EFDF","#FAFAFC"};
  reader.Background=Ink(palette[theme07]);article.Foreground=Ink(theme07==0?"#ECE9F4":"#25242A");
  article.FontFamily=new FontFamily(face07==0?"Georgia":"Segoe UI");article.FontSize=size07;article.MaxWidth=width07;
  if(save&&!priv)try{File.WriteAllLines(Path.Combine(folder,"reading.txt"),new[]{size07,face07,theme07,width07}.Select(x=>x.ToString()));}catch(Exception){}
 }
 void Speak07(bool startReading){
  try{
   if(voice!=null)voice.SpeakAsyncCancelAll();
   if(!startReading)return;
   if(voice==null)voice=new SpeechSynthesizer();
   voice.SpeakAsync(article.Text);
  }catch(Exception){MessageBox.Show(w,"Локальный голос Windows недоступен.");}
 }
 async void ReadPage(){
  if(reader!=null){CloseReader();return;}
  try{if(Page()&&!await Read07())MessageBox.Show(w,"На этой странице не удалось выделить текст статьи.");}
  catch(Exception){if(w.IsVisible)MessageBox.Show(w,"Режим чтения недоступен для этой страницы.");}
 }
 async Task<bool> Read07(){
  var c=Core(current);string url=c.Source;
  if(!Web(url)||current.Busy)return false;
  string json=await c.ExecuteScriptAsync(@"(()=>{
   const root=document.querySelector('article')||document.querySelector('main')||document.body;
   let out='';
   for(const el of root.querySelectorAll('h1,h2,h3,p,blockquote,li,pre')){
    if(!el.getClientRects().length||el.closest('nav,footer,aside,form,[contenteditable],[hidden],[aria-hidden=true]')||el.querySelector('textarea,input,select,script,style,button,[contenteditable],p,li'))continue;
    const line=el.innerText.trim();if(line)out+=line+'\n\n';if(out.length>=120000)break;
   }return out.slice(0,120000).trim();})()");
  if(!w.IsVisible||!Page()||Core(current)!=c||c.Source!=url||reader!=null||current.Busy)return false;
  string plain=new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<string>(json);
  if(String.IsNullOrWhiteSpace(plain))return false;return Display18(plain);
 }
 bool Display18(string plain){
  try{var a=File.ReadAllLines(Path.Combine(folder,"reading.txt")).Select(int.Parse).ToArray();
   if(a.Length==4&&a[0]>=14&&a[0]<=36&&a[1]>=0&&a[1]<=1&&a[2]>=0&&a[2]<=2&&(a[3]==720||a[3]==940)){
    size07=a[0];face07=a[1];theme07=a[2];width07=a[3];
   }
  }catch(Exception){}
  reader=new DockPanel();var tools=new WrapPanel{Background=Ink("#242332"),HorizontalAlignment=HorizontalAlignment.Stretch};
  DockPanel.SetDock(tools,Dock.Top);reader.Children.Add(tools);
  Action<string,Action> add=(label,run)=>{var b=ActionButton(label,run);b.Margin=new Thickness(3,5,3,5);b.Padding=new Thickness(10,6,10,6);AutomationProperties.SetName(b,label);tools.Children.Add(b);};
  add("А−",()=>{size07=Math.Max(14,size07-2);Format07(true);});add("А+",()=>{size07=Math.Min(36,size07+2);Format07(true);});
  add("Шрифт",()=>{face07=1-face07;Format07(true);});add("Ширина",()=>{width07=width07==720?940:720;Format07(true);});
  add("Тема",()=>{theme07=(theme07+1)%3;Format07(true);});
  add("▶  Слушать",()=>Speak07(true));add("■  Стоп",()=>Speak07(false));add("Закрыть  ·  F9",CloseReader);
  article=new TextBox{Text=plain,IsReadOnly=true,TextWrapping=TextWrapping.Wrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Padding=new Thickness(24,30,24,40),BorderThickness=new Thickness(0),Background=Brushes.Transparent};
  AutomationProperties.SetName(article,"Текст статьи");reader.Children.Add(article);Format07(false);
  End17();views.Visibility=Visibility.Collapsed;Panel.SetZIndex(reader,30);((Grid)views.Parent).Children.Add(reader);article.Focus();return true;
 }
}

