// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Text.RegularExpressions;
partial class Browser{
 string LayoutFile32{get{return Path.Combine(folder,"layouts32.txt");}}
 bool Name32(string name){return name!=null&&name.Trim()==name&&Regex.IsMatch(name,@"\A[\p{L}\p{Nd} _-]{1,24}\z");}
 Dictionary<string,string> Read32(){
  var d=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
  if(priv||!File.Exists(LayoutFile32))return d;
  if(!PlainFile16(LayoutFile32)||new FileInfo(LayoutFile32).Length>4096)throw new InvalidDataException();
  foreach(var row in File.ReadAllLines(LayoutFile32)){
   var a=row.Split('\t');if(a.Length!=2||!Name32(a[0])||Layout30.Parse(a[1])==null||d.Count>=10||d.ContainsKey(a[0]))throw new InvalidDataException();
   d.Add(a[0],a[1]);
  }
  return d;
 }
 bool Modify32(string prior,string name){
  if(priv||draft30==null)return false;
  try{
   var entries=Read32();string raw=draft30.Encode();
   if(prior!=null){if(!entries.TryGetValue(prior,out raw))return false;entries.Remove(prior);}
   if(name!=null){
    if(!Name32(name)||entries.ContainsKey(name)||entries.Count>=10)return false;
    entries.Add(name,raw);
   }
   Write16(LayoutFile32,String.Join("\n",entries.Select(a=>a.Key+"\t"+a.Value)));return true;
  }catch(Exception){return false;}
 }
 void List32(){
  if(priv||draft30==null)return;
  Items.Children.Clear();Get<ScrollViewer>("SideScroll").ScrollToTop();
  Row("←  В редактор",()=>Edit30("sets"));
  Note("Именованные раскладки").Foreground=Ink("#8DFAC2");
  Note("Сохраняются кнопки, плотность, ряды и режим миниатюр. Снимки и сайты не входят в раскладку. Изменения списка сохраняются сразу.");
  Dictionary<string,string> entries;
  try{entries=Read32();}catch{Note("Файл раскладок недоступен или повреждён. Изменения не записаны.");return;}
  if(entries.Count<10)Row("＋  Сохранить текущий вид",()=>NameEditor32(null));
  foreach(var pair in entries){
   var entry=pair;
   var line=new DockPanel{Margin=new Thickness(0,6,0,0)};
   var more=Btn30("•••","Управлять · "+entry.Key,()=>NameEditor32(entry.Key),42);
   DockPanel.SetDock(more,Dock.Right);line.Children.Add(more);
   var pick=Btn30(entry.Key,"Предпросмотр · "+entry.Key,()=>{
    draft30=Layout30.Parse(entry.Value);Render30();Edit30("sets");Get<ScrollViewer>("SideScroll").ScrollToTop();
   });
   ((TextBlock)pick.Content).MaxWidth=172;pick.Foreground=Ink("#90F9BE");line.Children.Add(pick);Items.Children.Add(line);
  }
  if(entries.Count!=0)Note("Выберите раскладку для просмотра. Нажмите «Сохранить» для применения или Esc для отмены.");
 }
 void NameEditor32(string name){
  Items.Children.Clear();var input=Input31(name==null?"Название раскладки":"Новое название",name??"",24);
  var msg=Note("До 24 букв и цифр, пробел, дефис или подчёркивание.");
  Row(name==null?"Добавить":"Переименовать",()=>{
   if(Modify32(name,input.Text.Trim()))List32();else msg.Text="Недопустимое или занятое имя либо ошибка записи.";
  });Row("Отмена",List32);
  if(name!=null)Row("Удалить…",()=>{
   Items.Children.Clear();Note("Удалить «"+name+"»? Текущий вид окна не изменится.");Row("Отмена",List32);
   Row("Удалить раскладку",()=>{if(Modify32(name,null))List32();else Note("Не удалось удалить.");});
  });input.Focus();input.SelectAll();
 }
 bool Match32(string input,string value){
  var norm=value.ToLowerInvariant().Replace('ё','е');
  return input.ToLowerInvariant().Replace('ё','е').Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries).All(term=>norm.Contains(term));
 }
 void SearchEntry32(){
  if(!prefs)Preferences(0);
  var box=Get<TextBox>("Filter");box.Focus();box.SelectAll();
 }
 void Result32(string title,string tags,string detail,Action action,string unavailable=""){
  if(!Match32(Get<TextBox>("Filter").Text,"команда "+title+" "+tags))return;
  matches++;
  var b=Line("\uE8A9",title,"",action,unavailable=="");
  b.Tag="command32";b.HorizontalContentAlignment=HorizontalAlignment.Left;b.Margin=new Thickness(0,0,0,3);b.Background=Ink("#282639");
  b.ToolTip=unavailable==""?detail:unavailable;
  var cards=Get<StackPanel>("Cards");cards.Children.Add(b);
  if(unavailable!=""){
   var reason=Text(unavailable,12,"#FFB0D2");reason.Margin=new Thickness(12,0,4,8);cards.Children.Add(reason);
  }
 }
 void Commands32(){
  string limit=priv?"Недоступно в приватном окне":"";
  Result32("Настроить панели","бар кнопки компактно плотность раскладки миниатюры два ряда двухъярусная","Порядок и видимость",()=>ShowPanel(31));
  Result32("Жесты мышью","мышь пкм движение свайп","Настройка направлений",()=>ShowPanel(34));
  Result32("Показать вкладки и группы","список найти поиск ctrl shift a","Ctrl+Shift+A",()=>ShowPanel(10));
  Result32("Вернуть вкладку","отмена закрытая история восстановить","Ctrl+Shift+T",()=>{HidePrefs();Undo();},closed.Count==0?"Нет закрытых вкладок":"");
  Result32("Открыть новую вкладку","пустая старт ctrl t","Ctrl+T",()=>{HidePrefs();NewTab();});
  Result32("Контейнеры","изоляция работа личное игры","Открыть список",()=>ShowPanel(32),limit);
  Result32("Поисковики","алиас поиск команда шаблон","Поисковые команды",()=>ShowPanel(33),limit);
  Result32("Показать загрузки","скачать файл ctrl j","Ctrl+J",()=>ShowPanel(4));
  Result32("Показать журнал","история посещения ctrl h","Ctrl+H",()=>ShowPanel(2),limit);
  Result32("Показать закладки","избранное ctrl b","Ctrl+B",()=>ShowPanel(1));
  Result32("Оформление","стикеры обои цвета тема персонажи","Предпросмотр",()=>ShowLook10(true));
  Result32("Вкладки рядом","разделить split разделение две","Выбрать вторую страницу",()=>ShowPanel(16),!ready17(current)?"Сначала откройте веб-страницу":!tabs.Any(t=>t!=current&&ready17(t))?"Нужна ещё одна открытая страница":"");
  Result32("Ресурсы вкладок","память расход экономия","Посмотреть нагрузку",()=>ShowPanel(23));
  Result32("Снимок страницы","скриншот screenshot png","Выбрать область",()=>ShowPanel(20),priv?limit:!ready17(current)?"Сначала откройте страницу":"");
  Result32("Приватность","куки cookies очистить безопасность","Проверить параметры",()=>ShowPanel(28),limit);
  Result32("Горячие клавиши","сочетания клавиатура шорткаты","Настройка",()=>ShowPanel(21),limit);
 }
 bool Keys32(Key k,ModifierKeys m){
  if(k==Key.Escape&&held32!=null){CancelGesture32();return true;}
  if(k==Key.K&&m==(ModifierKeys.Control|ModifierKeys.Shift)){SearchEntry32();return true;}
  if(!prefs||m!=0)return false;
  var input=Get<TextBox>("Filter");
  if(String.IsNullOrWhiteSpace(input.Text))return false;
  if(k==Key.Escape&&input.IsKeyboardFocused){input.Clear();return true;}
  if(k!=Key.Down&&k!=Key.Up&&k!=Key.Enter)return false;
  if(k==Key.Enter&&!input.IsKeyboardFocused)return false;
  var rows=Get<StackPanel>("Cards").Children.OfType<Button>().Where(x=>Equals(x.Tag,"command32")&&x.IsEnabled).ToList();
  int index=rows.FindIndex(x=>x.IsKeyboardFocused);
  if(rows.Count==0||index<0&&!input.IsKeyboardFocused)return false;
  if(k==Key.Up&&index<=0){input.Focus();return true;}
  var item=rows[Math.Min(rows.Count-1,index+(k==Key.Up?-1:1))];item.Focus();item.BringIntoView();return true;
 }
}