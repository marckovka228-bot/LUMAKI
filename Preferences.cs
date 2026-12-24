// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Collections.Generic;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
partial class Browser {
 bool prefs;
 int category;
 string[] sections={"Запуск и вкладки","Поиск","Внешний вид","Приватность","Пароли и ввод","Закладки","Доступность","Расширения","Профиль","Обновления"};
 string[] icons={"\uE80F","\uE721","\uE790","\uE72E","\uE8D7","\uE734","\uE776","\uEA86","\uE77B","\uE895"};
 string[] headings={"Запуск и новые вкладки","Поиск в интернете","Внешний вид","Приватность и защита","Пароли и автозаполнение","Управление закладками","Доступность","Локальные расширения","Профиль и аккаунт","Обновления"};
 void HidePrefs(){
  if(!prefs)return;prefs=false;Adjust16();Visibility15();
  Get<Grid>("Prefs").Visibility=Visibility.Collapsed;views.Visibility=Visibility.Visible;
  start.Visibility=current.Home&&Page386(current)==null?Visibility.Visible:Visibility.Collapsed;
  if(current.Home)Animate();
 }
 void Preferences(int n){ShowLook10(false);CloseReader();
  if(full)Keys(System.Windows.Input.Key.F11,0);
  End17();EndFind();ShowPanel(-1);prefs=true;Adjust16();Hide15();Visibility15();views.Visibility=start.Visibility=Visibility.Collapsed;
  Get<Grid>("Lumo").RenderTransform.BeginAnimation(TranslateTransform.YProperty,null);
  Get<Grid>("Prefs").Visibility=Visibility.Visible;category=n;Get<TextBox>("Filter").Clear();DrawPreferences();
  Get<ScrollViewer>("PrefScroll").ScrollToTop();Fade(Get<Grid>("Prefs"));
 }
 void ConfigurePassword(CoreWebView2 c){
  c.Profile.IsPasswordAutosaveEnabled=!priv&&savePasswords;
  if(c.Profile.IsPasswordAutosaveEnabled!=(!priv&&savePasswords))throw new InvalidOperationException("Не удалось применить параметры паролей WebView2.");
 }

 static HashSet<string> saving16=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
 async Task SetPassword(bool on,bool erase){
  if(priv)return;
  if(!saving16.Add(folder))throw new InvalidOperationException("Изменение уже выполняется.");
  WebView2 helper=null;
  try{
   Func<List<CoreWebView2Profile>> active=()=>windows.Where(q=>!q.priv&&q.folder==folder).SelectMany(q=>q.tabs.Where(t=>t.Box==0&&!t.Closed&&!t.Starting14).Select(t=>q.Core(t))).Where(c=>c!=null&&!c.Profile.IsInPrivateModeEnabled).Select(c=>c.Profile).ToList();
   var targets=active();
   if(targets.Count==0){
    helper=new WebView2{CreationProperties=Props(false),Visibility=Visibility.Hidden};views.Children.Add(helper);
    await helper.EnsureCoreWebView2Async();BaseSafety14(helper.CoreWebView2);
    targets=active();targets.Add(helper.CoreWebView2.Profile);
   }
   if(erase){await targets.First().ClearBrowsingDataAsync(CoreWebView2BrowsingDataKinds.PasswordAutosave);return;}
   string path=Path.Combine(folder,"offer-save");bool previous=savePasswords;
   try{
    foreach(var profile in targets)profile.IsPasswordAutosaveEnabled=on;
    if(targets.Any(profile=>profile.IsPasswordAutosaveEnabled!=on))throw new InvalidOperationException("WebView2 не применил настройку во всех вкладках.");
    if(on)Write16(path,"enabled");else if(File.Exists(path))File.Delete(path);
    foreach(var b in windows.Where(q=>!q.priv&&q.folder==folder))b.savePasswords=on;
   }catch{foreach(var profile in targets)try{profile.IsPasswordAutosaveEnabled=previous;}catch{}throw;}
  }finally{saving16.Remove(folder);if(helper!=null){views.Children.Remove(helper);helper.Dispose();}}
 }

 async void ChangePassword(bool erase){
  if(priv)return;
  if(!erase&&!savePasswords&&extensions08&&MessageBox.Show(w,"Расширения с доступом к страницам могут видеть вводимые данные. Включить предложения WebView2?","Пароли",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
  if(erase&&MessageBox.Show(w,"Безвозвратно удалить сохранённые пароли из текущего профиля LUMAKI на этом ПК?","Удаление паролей",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
  try{await SetPassword(!savePasswords,erase);if(erase)MessageBox.Show(w,"Удаление завершено.");if(prefs)DrawPreferences();}
  catch(Exception ex){MessageBox.Show(w,ex.Message,"WebView2");}
 }
 void Change(Action action){
  action();Apply();
  if(!priv)try{Write16(Path.Combine(folder,"appearance05"),Join16(new[]{focusAddress.ToString(),defaultZoom.ToString()}));}catch(IOException ex){MessageBox.Show(w,ex.Message);}
  if(prefs)DrawPreferences();
 }
 string On(bool state){return state?"Включено":"Выключено";}
 int matches;
 void Setting(int group,string label,string hint,string value,Action action){
  string q=Get<TextBox>("Filter").Text.Trim();
  if(q==""?group!=category:!Match32(q,headings[group]+" "+label+" "+hint+" "+value))return;
  matches++;
  var box=new DockPanel();
  if(action!=null){
   var b=ActionButton(value,action);b.Tag=label;System.Windows.Automation.AutomationProperties.SetName(b,label+" · "+value);b.VerticalAlignment=VerticalAlignment.Center;b.Margin=new Thickness(14,0,0,0);b.Background=Ink("#373449");
   ((TextBlock)b.Content).MaxWidth=153;b.Foreground=Ink("#80F0B3");b.ToolTip=label;
   DockPanel.SetDock(b,Dock.Right);box.Children.Add(b);
  }
  var stack=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
  var title=Text(label,16);title.FontWeight=FontWeights.SemiBold;stack.Children.Add(title);
  var small=Text(hint,13,"#BCBACA");small.Margin=new Thickness(0,5,0,0);stack.Children.Add(small);box.Children.Add(stack);
  Get<StackPanel>("Cards").Children.Add(new Border{CornerRadius=new CornerRadius(13),Background=Ink("#21212D"),Padding=new Thickness(18,14,16,14),Margin=new Thickness(0,0,0,10),Child=box});
 }
 void DrawPreferences(){
  var left=Get<StackPanel>("Cats");left.Children.Clear();
  var cards=Get<StackPanel>("Cards");cards.Children.Clear();matches=0;
  bool searching=Get<TextBox>("Filter").Text.Trim()!="";
  Get<TextBlock>("FilterHint").Visibility=Get<TextBox>("Filter").Text==""?Visibility.Visible:Visibility.Hidden;
  for(int i=0;i<sections.Length;i++){
   int n=i;var b=Line(icons[i],sections[i],"",()=>Preferences(n));((DockPanel)b.Content).Width=164;b.Padding=new Thickness(9,12,9,12);
   if(!searching&&i==category)b.Background=Ink("#533348");left.Children.Add(b);
  }
  var header=Text(searching?"Результаты поиска":headings[category],23);header.FontWeight=FontWeights.SemiBold;header.Margin=new Thickness(0,0,0,16);cards.Children.Add(header);if(searching)Commands32();
  if(!priv)Setting(0,"Знакомство с LUMAKI","Посмотреть приветствие и перейти к оформлению.","Показать",Intro36);
  if(!priv)Setting(0,"Восстановление сеанса","Открывать последний сеанс и помнить до шести закрытых окон локально. Ctrl+Shift+N открывает список.",On(restore),()=>{SetRestore17(!restore);if(prefs)DrawPreferences();});
  if(!priv)Setting(0,"Сочетания клавиш","Найти команду или добавить сочетание клавиш.","Изменить",()=>ShowPanel(21));
  if(!priv)Setting(0,"Несохранённые изменения","При переходе по ссылке сайт может запросить подтверждение. При закрытии вкладки или окна предупреждение не гарантировано. Сохраните ввод перед закрытием.","",null);if(!priv)Setting(0,"Выбрать браузер по умолчанию","Регистрация для HTTP и HTTPS. Выбор остаётся за вами в параметрах Windows.","Настроить…",Register);
  Setting(0,"Новая вкладка","Куда направить ввод с клавиатуры после Ctrl+T.",focusAddress?"Адресная строка":"Поиск на старте",()=>Change(()=>focusAddress=!focusAddress));
  if(!priv)Setting(0,"Подборки вкладок","Сохраняйте группы или всё окно локально. Ctrl+Shift+A открывает список.","Вкладки",()=>ShowPanel(10));
  Setting(0,"Экономия энергии и сон вкладок","Меньше эффектов и сон неактивных страниц через 5 минут. Активные загрузки, звук и закрепления исключены.",On(economy),()=>{Economy19(!economy);DrawPreferences();});
  Setting(0,"Быстрые ссылки","Изменить названия и адреса плиток фурри-хаба.","Изменить",()=>ListWindow(0));
  Setting(1,"Поисковая система","Сервис для запросов со стартовой страницы и из адресной строки. Нажмите для переключения.",Preferred31,()=>Change(()=>ChooseEngine((engine+1)%4)));
  if(!priv){Setting(1,"Свои поисковики","Шаблоны HTTPS и команды !слово","Изменить",()=>ShowPanel(33));Setting(3,"Контейнеры","Отдельные входы и данные сайтов","Открыть",()=>ShowPanel(32));}Sources15();foreach(var service in providers){var name=service;Setting(1,name,"Поиск в интернете",Preferred31==name?"Выбран":"Выбрать",()=>Change(()=>ChooseEngine(Array.IndexOf(providers,name))));}
  Setting(2,"Оформление в браузере","Меняйте цвета и форму элементов с живым просмотром.","Настроить",()=>ShowLook10(true));
  Setting(2,"Стикеры и персонажи","Скрыть героев или заменить их своими изображениями. Предпросмотр на домашней странице.","Изменить",()=>Preview12(5));
  if(!searching){Setting(2,"Настроить панели","Расположение кнопок, раскладки и два ряда вкладок.","Настроить",()=>ShowPanel(31));Setting(2,"Жесты мышью","Настройка направлений и порога движения.",On(gesture32),()=>ShowPanel(34));}Setting(2,"Тема оформления","Цвет верхней панели, боковой панели и домашней страницы.",themes[theme],()=>Change(()=>{theme=(theme+1)%3;v11.season=-1;v11.color="";style10[1]=theme;}));
  Setting(2,"Компактный режим","Уменьшить высоту вкладок и панели инструментов.",On(compact),()=>Change(()=>compact=!compact));
  Setting(2,"Боковая панель","Показывать слева кнопки быстрых действий.",On(rail),()=>Change(()=>rail=!rail));
  Setting(2,"Панель закладок","Всегда, только на старте или скрыта. Ctrl+Shift+B показывает и скрывает панель с закладками.",modes15[Mode15],()=>Change(()=>ModeBar15((Mode15+1)%3)));
  Setting(2,"Дата и время","Показывать часы в углу домашней страницы.",On(clock),()=>Change(()=>clock=!clock));
  Setting(2,"Обои","Выберите локальное изображение для стартовой страницы.","Выбрать…",()=>{var dlg=new Microsoft.Win32.OpenFileDialog{Filter="Изображения|*.jpg;*.jpeg;*.png;*.bmp"};if(dlg.ShowDialog(w)==true)Change(()=>{wallpaper=dlg.FileName;if(scene12.mode==2)scene12.mode=0;LoadWall();});});
  if(wallpaper!=""){
   Setting(2,"Видимость обоев","Яркость изображения под поиском и плитками.",alphas[shade]+"%",()=>Change(()=>shade=(shade+1)%4));
   Setting(2,"Убрать обои","Исходный файл останется на компьютере.","Убрать",()=>Change(()=>{wallpaper="";LoadWall();}));
  }
  Setting(2,"Сбросить оформление","Вернуть исходную палитру, часы, панели и анимации.","Сбросить",()=>Confirm10());
  Setting(3,"Данные и защита",Summary25(),priv?"Сводка":"Сводка и очистка",()=>ShowPanel(28));
  Setting(3,"Защита от отслеживания",tracking+". Строгий режим может нарушить работу сайтов.",strict?"Строгая":"Сбалансированная",()=>Change(()=>{Strict25(!strict);}));
  Setting(3,"Блокировка рекламы","Локальные правила доменов рекламы и аналитики. Исключения открываются через щит.",On(blockAds),()=>{SetAds08(!blockAds);DrawPreferences();});
  Setting(3,"Данные текущего сайта","Выборочная очистка хранилищ HTTPS без удаления cookies.","Посмотреть",()=>ShowPanel(24));
  Setting(3,"Разрешения сайтов","По умолчанию доступ запрещён. Для HTTPS можно разрешить доступ для конкретного сайта.","Управление",()=>ShowPanel(7));
  Setting(3,"Приватное окно","Отдельные данные сайтов до закрытия всех приватных окон. IP и отпечаток устройства видны сайтам. Файлы загрузок сохраняются.","Открыть",()=>NewWindow(true));
  Setting(3,"Удалить данные сайтов","Без именованных контейнеров. Cookies, кэш, журнал и прошлая сессия. Пароли и закладки останутся.","Очистить…",Clear);
  PasswordInfo16();
  Setting(4,"Генератор паролей","Локально, без сохранения в браузере. От 16 до 64 знаков.","Создать…",()=>ShowPanel(22));
  Setting(4,"Хранение на этом ПК","WebView2 не предоставляет список сохранённых паролей для просмотра и редактирования в LUMAKI. Импорта из Firefox нет. Отдельного мастер-пароля и обязательной проверки Windows Hello нет. Вредоносная программа с правами вашей учётной записи может получить доступ к данным.","",null);

  Setting(5,"Список закладок","Ctrl+B открывает список. Нажмите F2, чтобы изменить выбранную закладку.","Управление",()=>ListWindow(1));
  if(!priv){
   Setting(5,"Импорт закладок","Экспорт Firefox, Chrome или Edge в HTML либо список ссылок UTF-8 по одной на строку. До 4 МБ. Сначала покажем результат.","Импорт…",()=>BookmarksFile(false));
   Setting(5,"Дубликаты закладок","Одинаковые адреса. Выберите, какие имена и папки оставить.","Проверить…",()=>Dups33(Find33()));Setting(5,"Экспорт закладок","Сохранить список сайтов в обычный HTML-файл. Ссылки могут содержать личные данные.","Экспорт…",()=>BookmarksFile(true));
  }
  Setting(6,"Масштаб новых страниц","Для текущей вкладки используйте Ctrl с плюсом или минусом.",defaultZoom+"%",()=>Change(()=>defaultZoom=defaultZoom>=175?75:defaultZoom+25));
  Setting(6,"Анимации","Плавные переходы и движение Люмо. При экономии ресурсов движение приостанавливается.",On(Get<CheckBox>("Motion").IsChecked==true),()=>Change(()=>{var m=Get<CheckBox>("Motion");m.IsChecked=m.IsChecked!=true;if(!priv)m.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}));
  Setting(6,"Игровой режим","Отключает свечение и движение Люмо, включает сон вкладок.",On(game),()=>{Mode10(!game);DrawPreferences();});
  if(!priv)Setting(0,"Локальные профили","Отдельные окна со своими настройками и данными на этом ПК. Без регистрации и синхронизации.","Управление",()=>ShowPanel(8));
  Setting(3,"Безопасность загрузок","Подтверждение файлов, SmartScreen и состояние Microsoft Defender.","Проверить",()=>ShowPanel(12));
  Account38(searching);FeatureSettings16();FilterSettings09();ExtensionSettings08();if(matches==0)cards.Children.Add(Text("Совпадений нет. Попробуйте «тема» или «пароли»."));
 }
 void BookmarksFile(bool output){
  try{
   if(output){var d=new Microsoft.Win32.SaveFileDialog{Filter="HTML|*.html",FileName="LUMAKI.html"};if(d.ShowDialog(w)==true)Export(d.FileName);}
   else{var d=new Microsoft.Win32.OpenFileDialog{Title="Выберите экспорт закладок или список HTTP(S)",Filter="Закладки HTML|*.html;*.htm|Ссылки UTF-8|*.txt;*.uris"};if(d.ShowDialog(w)==true)Import(d.FileName,true);}
  }catch(Exception ex){MessageBox.Show(w,ex.Message);}
 }
}
