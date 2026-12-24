// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Net;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
partial class Browser {
 HashSet<string> folded=new HashSet<string>();
 HashSet<string> closedFolders=new HashSet<string>();
 static string Clean(string name){return new string(name.Where(c=>!char.IsControl(c)).Take(64).ToArray()).Trim();}
 string AskName(Window parent,string title,string previous){
  var win=new Window{Title=title,Owner=parent,Background=Ink("#1b1b26"),Width=387,Height=176,WindowStartupLocation=WindowStartupLocation.CenterOwner,ResizeMode=ResizeMode.NoResize};
  Dark09(win);var stack=new StackPanel{Margin=new Thickness(16)};win.Content=stack;
  var box=new TextBox{Background=Ink("#2A293B"),Foreground=Brushes.White,CaretBrush=Brushes.White,Text=previous,MaxLength=48,Padding=new Thickness(9),FontSize=16};stack.Children.Add(box);
  var actions=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(0,12,0,0)};stack.Children.Add(actions);
  var ok=ActionButton("Готово",()=>{if(Clean(box.Text)!="")win.DialogResult=true;});ok.IsDefault=true;
  var cancel=ActionButton("Отмена",()=>win.Close());cancel.IsCancel=true;
  actions.Children.Add(cancel);actions.Children.Add(ok);win.Loaded+=delegate{box.Focus();box.SelectAll();};
  return win.ShowDialog()==true?Clean(box.Text):null;
 }
 MenuItem Choice(string name,Action action){var m=new MenuItem{Style=(Style)w.FindResource("Choice293"),Header=name};m.Click+=delegate{action();};return m;}
 void MoveGroup(Tab tab,string name){
  if(tab.Closed||name==null)return;
  if(tab.Pinned)Pin(tab);
  tab.Group=name;folded.Remove(name);tabs.Remove(tab);
  int last=tabs.FindLastIndex(t=>t.Group==name);tabs.Insert(last<0?tabs.Count:last+1,tab);BuildStrip();
 }
 void RenameGroup(string name,string other){
  if(other==null||name==other)return;
  foreach(var t in tabs.Where(t=>t.Group==name))t.Group=other;
  if(folded.Remove(name)&&other!="")folded.Add(other);
  BuildStrip();
 }
 Tab dragged;
 void GroupMenu(Tab t,ContextMenu menu){
  var sub=new MenuItem{Style=(Style)w.FindResource("Choice293"),Header="Переместить в группу"};menu.Items.Insert(1,sub);sub.Items.Add(Choice("Создать группу…",()=>MoveGroup(t,AskName(w,"Новая группа",""))));
  sub.SubmenuOpened+=delegate{
   sub.Items.Clear();sub.Items.Add(Choice("Создать группу…",()=>MoveGroup(t,AskName(w,"Новая группа",""))));
   foreach(var key in tabs.Select(a=>a.Group).Where(a=>a!=""&&a!=t.Group).Distinct())sub.Items.Add(Choice(key,()=>MoveGroup(t,key)));
   if(t.Group!="")sub.Items.Add(Choice("Вне группы",()=>MoveGroup(t,"")));
  };
  Point down=new Point();t.Label.PreviewMouseLeftButtonDown+=(s,e)=>down=e.GetPosition(w);
  t.Label.PreviewMouseMove+=(s,e)=>{if(e.LeftButton==MouseButtonState.Pressed&&t.Label.IsMouseCaptured&&Math.Abs(e.GetPosition(w).X-down.X)>8){dragged=t;try{DragDrop.DoDragDrop(t.Label,new DataObject("Lumaki.Tab","tab"),DragDropEffects.Move);}finally{dragged=null;}}};
  MakeTarget(t.Label,()=>t.Group,t);
 }
 void MakeTarget(Button b,Func<string> group,Tab dest){
  b.AllowDrop=true;
  b.DragOver+=(s,e)=>{e.Effects=dragged!=null?DragDropEffects.Move:DragDropEffects.None;e.Handled=true;};
  b.Drop+=(s,e)=>{
   var t=dragged;
   if(t==null||t==dest)return;
   DropTab12(t,group(),dest,e.GetPosition(b).X>b.ActualWidth/2);e.Handled=true;
  };
 }
 void Fold(string name){
  if(!folded.Remove(name))folded.Add(name);
  BuildStrip();
 }
 const double slot29=108,step29=42;
 bool dirty29,painting29,point29;int start29=-1,finish29=-1,vfirst29=-1,vlast29=-1;
 // One recent viewport, limited even if the user visits hundreds of pages.

 List<object> strip29=new List<object>(); Dictionary<string,int> counts29=new Dictionary<string,int>();
 void Init29(){InitStrip32();
  Get<ScrollViewer>("TabScroll").ScrollChanged+=(s,e)=>{if(tabs.Count>24&&!closing12&&!dirty29)Window29(false,false);};
  Get<ScrollViewer>("Scroll29").ScrollChanged+=(s,e)=>{if(tabs.Count>24&&vertical16&&!closing12&&!renderQueued16&&dragged==null)VerticalRange29(false);};
 }
 void FocusStrip29(Tab t){
  if(tabs.Count<=24)return;
  point29=true;
  if(dirty29)BuildStrip();else Window29(true,false);
  if(!vertical16)point29=false;
 }
 void Window29(bool reveal,bool refresh){
  if(painting29||tabs.Count<=24||closing12)return;
  var view=Get<ScrollViewer>("TabScroll");
  double available=Math.Max(150,(w.ActualWidth>0?w.ActualWidth:w.Width)-(w.ActualWidth<840?(priv?394:345):432));
  view.MaxWidth=available;
  double width29=view.ViewportWidth>0?Math.Min(available,view.ViewportWidth):available;
  int factor=bar32.two?2:1;int outside=factor*Math.Max(1,(int)Math.Ceiling(available/slot29));
  int left=factor*Math.Max(0,(int)(view.HorizontalOffset/slot29));
  int index=strip29.IndexOf(current);
  if(index<0&&current!=null)index=strip29.IndexOf(current.Group);
  if(index>=0)index/=factor;double target=view.HorizontalOffset;
  if(reveal&&index>=0){
   double width=width29;
   if(index*slot29<target)target=index*slot29;
   else if((index+1)*slot29>target+width)target=Math.Max(0,(index+1)*slot29-width);
   left=factor*(int)(target/slot29);
  }
  int first=Math.Max(0,left-3),end=Math.Min(strip29.Count,left+outside+4);
  first=Math.Min(first,Math.Max(0,end-outside-4));
  if(factor==2){first-=first%2;end=Math.Min(strip29.Count,end+end%2);}if(reveal)view.ScrollToHorizontalOffset(target);
  if(!refresh&&start29>=0&&first>=start29-1&&end<=finish29+1&&left>=start29&&left+outside<=finish29)return;
  if(!refresh&&first==start29&&end==finish29)return;
  painting29=true;
  try{
   var bar=bar32.Children;
   var wanted=new HashSet<Tab>(strip29.Skip(first).Take(end-first).OfType<Tab>());
   var previous=new HashSet<Tab>(strip29.Skip(Math.Max(0,start29)).Take(Math.Max(0,finish29-start29)).OfType<Tab>().Where(t=>t.Head!=null&&!wanted.Contains(t)).Take(Math.Max(0,24-wanted.Count)));
   bar.Clear();start29=first;finish29=end;
   foreach(var t in tabs)if(t.Label!=null&&!wanted.Contains(t)&&!previous.Contains(t)&&t!=dragged&&t!=current&&!t.Label.ContextMenu.IsOpen){
    t.Label=null;t.Head=null;t.Capsule=null;t.X=null;
   }
   if(first>0)bar.Add(new Border{Tag="gap32",Width=first/factor*slot29});
   for(int i=first;i<end;i++){
    var t=strip29[i] as Tab;
    if(t==null){var key=(string)strip29[i];var title=Header29(key,counts29[key],folded.Contains(key));title.Margin=new Thickness(2,0,2,0);title.Width=slot29-4;title.Padding=new Thickness(3);((TextBlock)title.Content).MaxWidth=93;bar.Add(title);continue;}
    Mount29(t);t.Capsule.Visibility=Visibility.Visible;
    t.Capsule.Width=slot29-4;t.Label.Width=t.Pinned?88:63;t.Label.Padding=new Thickness(3,2,3,2);
    t.Capsule.Background=Ink(t==current?"#34273B":"#241E2D");Edge10(t.Capsule,19,t==current);Fit15(t);
    bar.Add(t.Capsule);
   }
   if(end<strip29.Count)bar.Add(new Border{Tag="gap32",Width=Math.Ceiling((strip29.Count-end)/(double)factor)*slot29});
  }finally{painting29=false;}
 }
 Button Header29(string key,int total,bool hide){
   var head=ActionButton((hide?"›  ":"⌄  ")+key+"  "+total,()=>Fold(key));
   head.Foreground=Ink("#67F5A4");head.Background=Ink("#203B36");head.FontSize=13;head.ToolTip=key+" · нажмите, чтобы свернуть или развернуть";
   head.ContextMenu=Menu293();
   if(!priv)head.ContextMenu.Items.Add(Choice("Сохранить группу…",()=>CollectionEditor15(key)));
   head.ContextMenu.Items.Add(Choice("Переименовать…",()=>RenameGroup(key,AskName(w,"Имя группы",key))));
   head.ContextMenu.Items.Add(Choice("Разгруппировать",()=>RenameGroup(key,"")));
   MakeTarget(head,()=>key,null);return head;
 }
 void BuildStrip(){
  dirty29=false;strip29.Clear();counts29.Clear();start29=finish29=-1;
  if(tabs.Count>24){
   var seen29=new HashSet<string>();var all=tabs.ToLookup(x=>x.Group);var ordered29=new List<Tab>();
   foreach(var tab in tabs){
    string key=tab.Group;if(key==""){ordered29.Add(tab);strip29.Add(tab);continue;}
    if(!seen29.Add(key))continue;
    var members=all[key].ToArray();counts29.Add(key,members.Length);strip29.Add(key);ordered29.AddRange(members);
    if(!folded.Contains(key))strip29.AddRange(members);
   }
   tabs=ordered29;if(vertical16)point29=true;Window29(true,true);Arrange15();Queue16();return;
  }
  foreach(var tab in tabs){Mount29(tab);tab.Capsule.Width=double.NaN;}

  var bar=bar32.Children;bar.Clear();
  var seen=new HashSet<string>();var ordered=new List<Tab>();
  foreach(var t in tabs.ToArray()){
   string key=t.Group;
   if(key==""){t.Capsule.Visibility=Visibility.Visible;bar.Add(t.Capsule);ordered.Add(t);continue;}
   if(!seen.Add(key))continue;
   var members=tabs.Where(a=>a.Group==key).ToList();bool hide=folded.Contains(key);
   bar.Add(Header29(key,members.Count,hide));
   foreach(var member in members){ordered.Add(member);member.Capsule.Visibility=hide?Visibility.Collapsed:Visibility.Visible;bar.Add(member.Capsule);}
  }
  tabs=ordered;Arrange15();Queue16();
 }
 void RestoreSet(){if(lists[3].Count>=4){RestoreLazy12();return;}
  Tab selected=null;var collapse=new HashSet<string>();
  foreach(var entry in lists[3].ToArray()){
   if(current.Deferred||!current.Home||current.View!=null)NewTab();
   var t=current;t.Group=entry.Group;
   if(entry.Flags.Contains("p"))Pin(t);
   if(entry.Flags.Contains("a"))selected=t;
   if(entry.Flags.Contains("c")&&t.Group!="")collapse.Add(t.Group);
   if(lists[3].Count>=4){t.Deferred=true;t.Url=entry.Url;Update(t);}else Open(entry.Url);
  }
  if(selected!=null)Select(selected);else if(current.Deferred)Select(current);
  folded.UnionWith(collapse);BuildStrip();
 }
 void FolderControls(Window win,ListBox list,WrapPanel buttons,Action reset){
  var move=ActionButton("В папку…",()=>{
   var item=list.SelectedItem as Entry;if(item==null)return;
   var popup=Menu293();
   Action<string> put=key=>{if(key==null)return;item.Group=key;Save(1);reset();};
   popup.Items.Add(Choice("Новая папка…",()=>put(AskName(win,"Новая папка",""))));
   foreach(var name in lists[1].Select(a=>a.Group).Where(a=>a!="").Distinct())popup.Items.Add(Choice(name,()=>put(name)));
   popup.Items.Add(Choice("Без папки",()=>put("")));popup.IsOpen=true;
  });buttons.Children.Add(move);
 }
 void FolderList(){
  foreach(var chunk in lists[1].GroupBy(a=>a.Group).OrderBy(g=>g.Key)){
   var name=chunk.Key;
   if(name!=""){
    Row((closedFolders.Contains(name)?"›  ":"⌄  ")+name+"   ·   "+chunk.Count(),()=>{if(!closedFolders.Remove(name))closedFolders.Add(name);ShowPanel(1);});
    var b=(Button)Items.Children[Items.Children.Count-1];b.Foreground=Ink("#67F5A4");
    b.ContextMenu=Menu293();b.ContextMenu.Items.Add(Choice("Переименовать папку…",()=>{
     var next=AskName(w,"Имя папки",name);if(next==null)return;
     foreach(var a in chunk)a.Group=next;Save(1);ShowPanel(1);
    }));
    if(closedFolders.Contains(name))continue;
   }
   foreach(var entry in chunk){
    var b=ActionButton(entry.Name,()=>{if(!current.Home)NewTab();Open(entry.Url);});b.ToolTip=entry.Url;
    var text=(TextBlock)b.Content;text.MaxWidth=210;text.FontSize=14;Items.Children.Add(b);
   }
  }
 }
 void Export(string file){
  using(var sw=new StreamWriter(file,false,Encoding.UTF8)){
   sw.WriteLine("<!DOCTYPE NETSCAPE-Bookmark-file-1>\n<META HTTP-EQUIV=\"Content-Type\" CONTENT=\"text/html; charset=UTF-8\">\n<TITLE>LUMAKI</TITLE>\n<H1>LUMAKI</H1>\n<DL><p>");
   foreach(var g in lists[1].Where(a=>Web(a.Url)).GroupBy(a=>a.Group)){
    if(g.Key!="")sw.WriteLine("<DT><H3>"+WebUtility.HtmlEncode(g.Key)+"</H3>\n<DL><p>");
    foreach(var e in g)sw.WriteLine("<DT><A HREF=\""+WebUtility.HtmlEncode(e.Url)+"\">"+WebUtility.HtmlEncode(e.Name)+"</A>");
    if(g.Key!="")sw.WriteLine("</DL><p>");
   }sw.WriteLine("</DL><p>");
  }
 }
}