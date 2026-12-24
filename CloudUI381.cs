// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;
using System.Windows.Media;
using System.Text;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Cryptography;
partial class Browser {

 string SessionPath390{get{return Path.Combine(folder,"session390.dpapi");}}
 string Bound390(){
  if(priv)throw new InvalidOperationException();
  string path=Path.Combine(folder,"identity381.bin");if(!File.Exists(path))return null;Real38(path);
  if(new FileInfo(path).Length>1024)throw new IOException();
  return Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(path),Encoding.UTF8.GetBytes("demo-lumaki-public/"+Path.GetFullPath(folder).ToUpperInvariant()),DataProtectionScope.CurrentUser));
 }
 byte[] Scope390(string id){return Encoding.UTF8.GetBytes("LUMAKI/session390/"+Path.GetFullPath(folder).ToUpperInvariant()+"/"+id);}
 bool Stored390(){return !priv&&File.Exists(SessionPath390);}
 void Clear390(){
  if(priv)throw new InvalidOperationException();
  Real38(folder);if(Stored390()){Real38(SessionPath390);File.Delete(SessionPath390);}
  Publish390(null,null);
 }
 void Write390(Cloud38 client){
  if(priv||!client.Active386||Bound390()!=client.Binding)throw new IOException();
  var bytes=client.Take390();if(bytes==null)throw new IOException();
  try{
   if(bytes.Length==0||bytes.Length>16384)throw new IOException();
   byte[] data=new byte[bytes.Length+2];data[0]=1;data[1]=(byte)(client.HasFactor386?1:0);Buffer.BlockCopy(bytes,0,data,2,bytes.Length);
   byte[] cipher;try{cipher=ProtectedData.Protect(data,Scope390(client.Binding),DataProtectionScope.CurrentUser);}finally{Array.Clear(data,0,data.Length);}
   Real38(folder);string path=SessionPath390,tmp=path+"."+Guid.NewGuid().ToString("N");
   using(var s=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){s.Write(cipher,0,cipher.Length);s.Flush(true);}
   try{if(File.Exists(path)){Real38(path);File.Replace(tmp,path,null);}else File.Move(tmp,path);}
   finally{if(File.Exists(tmp))File.Delete(tmp);}
  }finally{Array.Clear(bytes,0,bytes.Length);}
 }
 async Task<string> Read390(Cloud38 client,Func<bool> current390){
  if(!Stored390()||!current390())return null;
  string id=Bound390();if(String.IsNullOrEmpty(id)){Clear390();return null;}
  Real38(SessionPath390);
  if(new FileInfo(SessionPath390).Length>24576){Clear390();return null;}
  byte[] data;
  try{data=ProtectedData.Unprotect(File.ReadAllBytes(SessionPath390),Scope390(id),DataProtectionScope.CurrentUser);}
  catch(CryptographicException){Clear390();return null;}
  try{
   if(data.Length<3||data[0]!=1||data[1]>1){Clear390();return null;}
   var bytes=data.Skip(2).ToArray();
   try{
    string address=await client.Restore390(bytes,id,data[1]==1);
    if(!current390()||!Stored390()||Bound390()!=id)throw new OperationCanceledException();
    if(address==null){Clear390();return null;}
    Write390(client);Publish390(id,address);return address;
   }finally{Array.Clear(bytes,0,bytes.Length);}
  }finally{Array.Clear(data,0,data.Length);}
 }
 string address390;DateTime stamp390,expires390;
 bool Active390(){return Stored390()&&address390!=null&&DateTime.UtcNow<expires390&&File.GetLastWriteTimeUtc(SessionPath390)==stamp390;}
 void Publish390(string id,string address){
  foreach(var x in windows.Where(x=>!x.priv&&x.folder==folder).ToArray()){
   x.message390=null;x.address390=address;x.stamp390=File.GetLastWriteTimeUtc(SessionPath390);x.expires390=DateTime.UtcNow.AddMinutes(40);
   try{x.Avatar386(id==null?null:x.Load386(id).Photo);}catch{x.Avatar386(null);}
  }
 }
 FileStream Gate390(){
  if(priv)throw new IOException();
  Real38(folder);string path=Path.Combine(folder,"cloud381.lock");if(File.Exists(path))Real38(path);
  return File.Open(path,FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
 }
 Cloud38 Client390(){
#if QA38
  return new Cloud38(Guid.NewGuid(),"AIza"+new string('A',35),new ResetStub387());
#else
    throw new InvalidOperationException("Online accounts are not configured in this public-source preview.");
#endif
 }
 Cloud38 checking390;bool closed390,open390;string message390;
 async void Start390(){
  if(priv||closed390||checking390!=null||!Stored390()||Owner386()!=null)return;
  try{
   using(var gate=Gate390())using(var c=Client390()){
    checking390=c;
    var mail=await Read390(c,()=>!closed390&&checking390==c);
    message390=mail==null?"Войдите заново":null;
   }
  }catch{address390=null;message390="Не удалось восстановить сеанс";if(!closed390)Avatar386(null);}
  finally{checking390=null;if(open390&&!closed390){open390=false;OpenCloud381();}}
 }
 void Forget390(){
  try{
   if(checking390!=null){checking390.Dispose();checking390=null;open390=false;Clear390();}
   else using(var gate=Gate390()){Clear390();}
   message390=null;
  }catch{if(!test)MessageBox.Show(w,"Закройте вкладку аккаунта в другом окне и повторите выход.","LUMAKI");}
 }


 System.Windows.Controls.Button Button386(string label,Action click){
 var b=ActionButton(label,click);var t=(TextBlock)b.Content;t.MaxWidth=Double.PositiveInfinity;t.TextWrapping=TextWrapping.Wrap;t.TextTrimming=TextTrimming.None;t.TextAlignment=TextAlignment.Center;b.Height=Double.NaN;b.MinHeight=34;return b;
 } void ShowCloud381(Surface386 d){  var home=folder;
  var entropy=Encoding.UTF8.GetBytes("demo-lumaki-public/"+Path.GetFullPath(home).ToUpperInvariant());
  var file=Path.Combine(home,"identity381.bin");
  Func<string> bound=()=>{
   if(!File.Exists(file))return null;Real38(file);if(new FileInfo(file).Length>1024)throw new IOException();
   return Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(file),entropy,DataProtectionScope.CurrentUser));
  };
  var original=bound();
  var client=Client390();
   Action refresh387=null;
   var timer387=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};
   timer387.Tick+=delegate{if(refresh387!=null)refresh387();};
   d.Closed+=delegate{timer387.Stop();refresh387=null;};
   d.Closed+=delegate{client.Dispose();};
   bool remember=true,attempted=false;
   d.signout=()=>{
    if(d.dead)return;
    try{Clear390();}catch{if(!test)MessageBox.Show(w,"Не удалось удалить сеанс. Проверьте доступ к папке и повторите выход.","LUMAKI");return;}
    client.Dispose();d.Close();
   };
   bool light=Day386(Mode386());
   var stack=d.body;
   Action<string> line=t=>{var l=Text(t,14,light?"#4B435B":"#DDD9E9");l.TextWrapping=TextWrapping.Wrap;l.Margin=new Thickness(0,6,0,6);stack.Children.Add(l);};
   var state=Text("",14,light?"#9B2156":"#FF9FCA");state.TextWrapping=TextWrapping.Wrap;state.Margin=new Thickness(0,6,0,6);
   Func<string,PasswordBox> password=t=>{line(t);var p=new PasswordBox{Background=Ink("#262637"),Foreground=Brushes.White,BorderBrush=Ink("#967599"),CaretBrush=Brushes.White,Padding=new Thickness(9),MaxLength=256};AutomationProperties.SetName(p,t);stack.Children.Add(p);return p;};
   Action<string> title=t=>{Head386(d,t=="LUMAKI   /   Аккаунт"?"Вход в аккаунт":t,light,Accent11);stack.Children.Add(state);};
   bool busy=false;string email="";System.Threading.CancellationTokenSource cancel384=null;
   Func<string,bool> yes=q=>MessageBox.Show(w,q,"LUMAKI • "+identity,MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes;
   Action<string,Func<Task>> button=(label,run)=>{
    var b=Button386(label,()=>{});b.Margin=new Thickness(0,5,0,2);b.MinHeight=33;stack.Children.Add(b);
    b.Click+=async delegate{
     if(d.dead||busy||home!=folder||priv)return;
     busy=d.busy=true;stack.IsEnabled=false;state.Text="Подождите…";
     try{await run();if(state.Text=="Подождите…")state.Text="Готово";}
     catch(Exception ex){state.Text=Cloud38.Explain383(ex.Message)??(ex.Message=="Offline"?"Нет связи. Локальные данные сохранены.":ex.Message=="Retry later"?"Достигнут лимит. Повторите через две минуты.":"Запрос отклонён. Проверьте вход, код или ключ. При конфликте версий загрузите данные заново. При отказе сервера войдите повторно.");}
     finally{stack.IsEnabled=true;busy=d.busy=false;}
    };
   };
   d.Closed+=delegate{if(cancel384!=null)cancel384.Cancel();};
   Func<string,int> floor=id=>Sync382.Floor(home,client.Binding,id);
   var accepted=new System.Collections.Generic.Dictionary<string,int>();
   Action login=null,account=null,authDone=null,sync=null;
   Action exit=()=>{var b=Button386("Выйти и закрыть",()=>d.signout());b.Margin=new Thickness(0,10,0,0);stack.Children.Add(b);};
   Action guard=()=>{if(d.dead||folder!=home||priv||bound()!=client.Binding)throw new IOException();};
   sync=()=>{
    title("Зашифрованный обмен");line(email+"   •   "+identity);
    line("Только для тестовых данных до аудита. Обмен вручную. Перед отправкой получите текущий снимок. Удаления закладок не переносятся. Пароли, история, вкладки и cookies исключены.");
    foreach(string id in new[]{"bookmarks","settings"}){
     string label=id=="bookmarks"?"Закладки и папки":"Интерфейс";
     button(label+"   ·   получить",async ()=>{
      guard();var stamp=Mark33();var r=await client.Load(id,floor(id));guard();Sync382.Floor(home,client.Binding,id,r.Item1);
      if(r.Item2==null){accepted[id]=r.Item1;state.Text="Нет сохранённых данных.";return;}
      if(id=="settings"){
       if(!yes("Применить параметры? При отказе сохранится местный выбор.\n"+Describe382(r.Item2))){accepted[id]=r.Item1;state.Text="Снимок просмотрен. Оставлены местные параметры.";return;}guard();Apply382(r.Item2);accepted[id]=r.Item1;
      }else{
       var next=lists[1].ToList();int count=next.Count,conflicts=0;
       foreach(var item in r.Item2.bookmarks){
        string group=item.folder??"";
        if(item.url.Any(Char.IsControl)||item.url.Contains("\\")||item.url!=item.url.Trim())throw new IOException();
        var same=next.FirstOrDefault(x=>x.Url==item.url&&x.Group==group);if(same==null)next.Add(new Entry(item.name,item.url){Group=group});else if(same.Name!=item.name)conflicts++;
       }
       if(next.Count==count){accepted[id]=r.Item1;state.Text="Новых закладок нет. Различий названий • "+conflicts+". Оставлены местные.";return;}
       if(next.Count>5000||!yes("Добавить "+(next.Count-count)+" закладок без удаления текущих? Различий названий • "+conflicts+". Останутся местные.")){state.Text="Без изменений";return;}
       guard();if(!Commit33(stamp,next))throw new IOException();accepted[id]=r.Item1;
      }
     });
     button(label+"   ·   отправить",async ()=>{
      guard();int seen;var r=await client.Load(id,floor(id));guard();
      if(r.Item1>0&&(!accepted.TryGetValue(id,out seen)||seen!=r.Item1)){state.Text="Получите свежую версию перед отправкой. Облако не изменено.";return;}
      var payload=new Cloud38.Payload();string description;
      if(id=="settings"){payload=Current382();description=Describe382(payload);}
      else{
       var local=lists[1].Select(x=>new Cloud38.Bookmark{name=x.Name,url=x.Url,folder=x.Group}).Where(Sync382.Eligible).ToList();
       int conflicts;
       payload.bookmarks=Sync382.Combine(local,r.Item2==null?new System.Collections.Generic.List<Cloud38.Bookmark>():r.Item2.bookmarks,out conflicts);
       if(conflicts!=0&&!yes("Конфликт названий • "+conflicts+". Использовать первое местное название для каждой совпадающей пары папка и адрес?")){state.Text="Облако не изменено.";return;}
       description="Объединено закладок • "+payload.bookmarks.Count+". Пропущено локальных • "+(lists[1].Count-local.Count)+". Проверьте, что в путях нет секретов.";
       if(local.Count==0||payload.bookmarks.Count>1000){state.Text="Нужно от 1 до 1000 подходящих закладок.";return;}
      }
      if(!yes(email+"\n"+description+"\n"+(r.Item1>0?"Заменить облачную версию "+r.Item1+"? Новые записи других устройств могут исчезнуть. Сначала получите их.":"Отправить зашифрованную копию в Firebase?"))){state.Text="Отменено";return;}
      guard();await client.Save(id,payload,r.Item1,false);guard();Sync382.Floor(home,client.Binding,id,r.Item1+1);accepted[id]=r.Item1+1;state.Text="Сохранена версия "+(r.Item1+1);
     });
    }
    exit();
   };
   account=()=>{
    if(d.dead)return;d.account=email;title("Почта подтверждена");line(email+"   •   "+identity);
    if(bound()==null){
     line("Свяжите этот профиль только со своим аккаунтом. Для другого аккаунта создайте отдельный локальный профиль.");
     button("Привязать профиль",()=>{
      if(yes("Закрепить "+email+" за профилем «"+identity+"» на этом компьютере?")){
       byte[] data=ProtectedData.Protect(Encoding.UTF8.GetBytes(client.Binding),entropy,DataProtectionScope.CurrentUser);
       using(var f=File.Open(file,FileMode.CreateNew,FileAccess.Write,FileShare.None)){f.Write(data,0,data.Length);f.Flush(true);}
       original=bound();account();
      }return Task.CompletedTask;
     });
    }else{
     guard();
     if(!attempted&&!client.Restored390){
      attempted=true;
      try{
       if(remember){Write390(client);Publish390(client.Binding,email);}
       else{Clear390();var drop=client.Take390();if(drop!=null)Array.Clear(drop,0,drop.Length);}
      }catch{d.warning390="Сеанс не сохранён. После закрытия войдите заново.";}
     }
     d.syncStatus="Синхронизация недоступна";
     Action unlock=()=>{guard();if(!Cloud38.StoreEnabled386)return;title("Хранилище");
     guard();line("Ключ восстановления храните отдельно от пароля. Он нужен на каждом устройстве.");
     var key=password("Ключ восстановления • Base64");
     button("Открыть хранилище",async ()=>{guard();var bytes=Convert.FromBase64String(key.Password);key.Clear();try{await client.Unlock(bytes,false);sync();}finally{Array.Clear(bytes,0,bytes.Length);}});
     button("Первое устройство • создать ключ",()=>{
      guard();title("Ключ восстановления");line("Сохраните ключ в защищённом месте. При потере доступ к данным не восстановить. Новый ключ не заменяет существующий.");
      var bytes=Cloud38.NewRecovery();var show=new TextBox{IsReadOnly=true,Text=Convert.ToBase64String(bytes),Background=Ink("#262637"),Foreground=Brushes.White,Padding=new Thickness(8),TextWrapping=TextWrapping.Wrap};stack.Children.Add(show);
      d.Closed+=delegate{Array.Clear(bytes,0,bytes.Length);show.Clear();};
      button("Ключ сохранён • создать хранилище",async ()=>{guard();await client.Unlock(bytes,true);show.Clear();Array.Clear(bytes,0,bytes.Length);sync();});exit();return Task.CompletedTask;
     });
     exit();};
     Action reset=()=>{if(!client.Fresh390){d.signout();return;}
      guard();title("Восстановление пароля");line("Firebase отправит ссылку на подтверждённую почту. Требуется недавний вход. Ключ восстановления данных не изменится.");
      button("Запросить ссылку",async ()=>{if(!yes("Отправить письмо для сброса пароля на "+email+"?"))return;await client.ResetPassword386(email);state.Text="Firebase принял запрос. Проверьте почту.";});
      button("Назад",()=>{account();return Task.CompletedTask;});exit();
     };
     Action security=()=>{if(!client.Fresh390){d.signout();return;}
      guard();title("Аутентификатор");line("Подключение добровольное. После подключения для входа нужен шестизначный код. Понадобится свежий вход.");
      button("Назад в кабинет",()=>{account();return Task.CompletedTask;});
    button("Подключить приложение для кодов",async ()=>{
     if(!yes("Для второго фактора требуется недавний вход. Показать секрет на экране?"))return;
     var token=await client.BeginFactor();
     title("Второй фактор • TOTP");line("Добавьте ключ вручную в локальное приложение. SHA-1, 6 цифр, 30 секунд. Не загружайте его на сторонние сайты.");
     line("Google Authenticator, Microsoft Authenticator, Aegis, 2FAS или другой TOTP-аутентификатор.");
     var qr=LocalQR381.Render("otpauth://totp/LUMAKI:"+Uri.EscapeDataString(email)+"?secret="+token+"&issuer=LUMAKI&algorithm=SHA1&digits=6&period=30");var picture=new Image{Source=qr,Stretch=Stretch.None};stack.Children.Add(picture);
     var secret=new TextBox{Text=token,IsReadOnly=true,Foreground=Brushes.White,Background=Ink("#282735"),TextWrapping=TextWrapping.Wrap,Padding=new Thickness(7)};stack.Children.Add(secret);
     var code=password("Код из приложения");
     button("Подтвердить на сервере",async ()=>{var c=code.Password;code.Clear();secret.Clear();picture.Source=null;try{await client.Enroll(c);}catch{if(d.dead)return;login();state.Text="Подключение не подтверждено. Войдите снова и проверьте статус.";return;}if(d.dead)return;Clear390();login();state.Text="Фактор подключён. Войдите повторно.";});button("Отменить и войти заново",()=>{picture.Source=null;secret.Clear();code.Clear();login();return Task.CompletedTask;});exit();
    });exit();
     };
     Cabinet386(d,client,email,client.Binding,client.HasFactor386,security,unlock,reset);
     return;
    }
    button("Выйти",()=>{d.signout();return Task.CompletedTask;});
   };
   authDone=()=>{if(d.dead)return;
    if(client.Challenge){
     title("Подтвердите вход");line(email);var otp=password("6 цифр из приложения");
     button("Проверить код",async ()=>{var c=otp.Password;otp.Clear();try{if(await client.FinishLogin(c)){if(!d.dead)account();return;}}catch(Exception err){if(d.dead)return;var message=client.Explain388(err);login();state.Text=message;return;}if(!d.dead){authDone();}});button("Повторить вход",()=>{login();return Task.CompletedTask;});exit();
    }else{
     title("Подтвердите почту");
     state.Text=client.MailState383??"Адрес ещё не подтверждён. Если письма нет, запросите его ниже.";
     line(email+"\n\nПроверьте входящие и папку «Спам». Откройте ссылку из письма и войдите заново. Создавать второй аккаунт не нужно.");
     var timer=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromMilliseconds(500)};
     button("Отправить письмо",async ()=>{await client.SendVerificationOnClick();state.Text=client.MailState383;});
     var resend=(Button)stack.Children[stack.Children.Count-1];
     Action refresh=()=>{
      if(!stack.Children.Contains(resend)){timer.Stop();return;}
      int left=client.Wait383;resend.IsEnabled=left==0;
      resend.Content=left>0?"Повторить через "+left+" с":client.MailState383==null?"Отправить письмо":"Отправить повторно";
     };
     timer.Tick+=delegate{refresh();};d.Closed+=delegate{timer.Stop();};refresh();timer.Start();
     button("Войти заново",()=>{login();return Task.CompletedTask;});exit();
    }
   };
   login=()=>{attempted=false;d.warning390="";
    if(d.dead)return;d.account="";Avatar386(null);client.Logout();title("LUMAKI   /   Аккаунт");line(identity+"   •   "+(original==null?"Без привязки":"Профиль уже привязан"));
    line("Почта");
    var address=new TextBox{Text=email,MaxLength=254,Padding=new Thickness(9),Background=Ink("#262637"),Foreground=Brushes.White,CaretBrush=Brushes.White};AutomationProperties.SetName(address,"Электронная почта");stack.Children.Add(address);
    var pass=password("Пароль • при регистрации от 15 символов");pass.MaxLength=4096;
    var forgot=Button386("Забыли пароль?",()=>{
     if(d.dead||busy||home!=folder||priv)return;
     email=address.Text.Trim();pass.Clear();state.Text="";
     title("Восстановление доступа");
     line("Укажите почту аккаунта. Чтобы подтвердить доступ к ней и выбрать новый пароль, перейдите по ссылке из письма Firebase.");
     var field=new TextBox{Text=email,MaxLength=254,Padding=new Thickness(9),Background=Ink("#262637"),Foreground=Brushes.White,CaretBrush=Brushes.White};
     AutomationProperties.SetName(field,"Почта для восстановления");stack.Children.Add(field);
     var send=Button386("Отправить ссылку",()=>{});send.Margin=new Thickness(0,12,0,4);send.Foreground=Ink("#67F5A4");stack.Children.Add(send);
     Action tick=()=>{int left=Cloud38.Seconds387();send.IsEnabled=left==0;send.Content=left==0?"Отправить ссылку":"Повторить через "+left+" с";if(left==0)timer387.Stop();};
     refresh387=tick;tick();if(!send.IsEnabled)timer387.Start();
     send.Click+=async delegate{
      if(d.dead||busy||home!=folder||priv||!send.IsEnabled||refresh387!=tick)return;
      busy=d.busy=true;stack.IsEnabled=false;state.Text="Запрашиваем ссылку…";
      try{
       var result=await client.Recover387(field.Text.Trim());
       if(d.dead||home!=folder||priv||refresh387!=tick)return;
       switch(result){
        case Cloud38.Reset387.Invalid: state.Text="Введите корректный адрес электронной почты.";break;
        case Cloud38.Reset387.Neutral: state.Text="Если для этой почты доступен сброс пароля, проверьте входящие и папку «Спам». После смены пароля вернитесь ко входу.";break;
        case Cloud38.Reset387.Network: state.Text="Нет ответа от Firebase. Проверьте подключение и повторите позже.";break;
        case Cloud38.Reset387.Limit: state.Text="Сервис ограничил частоту запросов. Попробуйте позже.";break;
        case Cloud38.Reset387.Wait: state.Text="Подождите перед повторной отправкой.";break;
        default: state.Text="Сервис восстановления недоступен. Попробуйте позже.";break;
       }
       tick();if(!send.IsEnabled)timer387.Start();
      }finally{busy=d.busy=false;if(!d.dead)stack.IsEnabled=true;}
     };
     line("Страница сброса пароля — demo-lumaki-public.firebaseapp.com. Никому не передавайте ссылку.");
     line("Если вы входили только через Google, восстановите доступ в Google. Смена пароля не отключает двухфакторную проверку и не заменяет ключ шифрования.");
     stack.Children.Add(Button386("Вернуться ко входу",()=>{if(d.dead||busy)return;email=field.Text.Trim();refresh387=null;timer387.Stop();state.Text="";login();}));
     field.Focus();
    });
    forgot.HorizontalAlignment=HorizontalAlignment.Right;forgot.Background=Brushes.Transparent;forgot.Foreground=Ink(light?"#982258":"#FF91CB");forgot.Margin=new Thickness(0,3,0,0);stack.Children.Add(forgot);

    var keep=new CheckBox{Content="Оставаться в аккаунте",IsChecked=remember,Foreground=Ink(light?"#272137":"#F6F4FA"),Margin=new Thickness(0,5,0,6)};
    keep.Checked+=delegate{remember=true;};keep.Unchecked+=delegate{remember=false;};stack.Children.Add(keep);
    line("После привязки профиля • только в этой учётной записи Windows. Синхронизация недоступна.");
    foreach(bool create in new[]{false,true}){
     if(create&&original!=null)continue;
     button(create?"Создать аккаунт":"Войти",async ()=>{
      email=Cloud38.Normalize388(address.Text);var pw=pass.Password;pass.Clear();
      if(pw.Length==0||!email.Contains("@")){state.Text="Введите почту и пароль.";return;}if(create&&pw.Length<15){state.Text="Для регистрации нужно от 15 символов.";return;}
      if(create&&!yes("Создать аккаунт Firebase и отправить письмо для подтверждения на "+email+"?")){state.Text="Отменено";return;}
      try{original=bound();if(await client.Login(email,pw,create,original))account();else authDone();}catch(Exception err){if(d.dead)return;var message=(create?Cloud38.Explain383(err.Message):null)??client.Explain388(err);login();state.Text=message;}
     });
    }
    var google=Button386("Продолжить с Google",()=>{});
    google.IsEnabled=Cloud38.Configured384;google.Margin=new Thickness(0,6,0,2);google.MinHeight=38;google.Foreground=Ink("#67F5A4");
    AutomationProperties.SetName(google,"Продолжить с Google в системном браузере");
    stack.Children.Add(google);
    line(Cloud38.Configured384?"Откроется внешний браузер. LUMAKI не запрашивает пароль Google.":"Google пока недоступен. Не хватает параметра приложения для Windows. Используйте вход по почте.");
    google.Click+=async delegate{
     if(d.dead||busy||home!=folder||priv)return;
     if(!Cloud38.Configured384){client.Note385(Cloud38.Diagnostic385.DesktopParameterMissing);state.Text=client.LastCode385+" • Google требует дополнительную настройку приложения. Повторный вход не нужен.";return;}
     pass.Clear();address.Clear();email="";
     if(!yes("Открыть системный браузер и войти через Google? Firebase может создать аккаунт LUMAKI. Запрашиваются только идентификатор и почта."))return;
     var cancel=new System.Threading.CancellationTokenSource();cancel384=cancel;busy=true;
     title("Вход через Google");line("Выберите аккаунт в системном браузере. Ожидание до двух минут. Пароль и коды Google вводите только на сайте Google.");
     var abort=Button386("Отменить вход",()=>cancel.Cancel());stack.Children.Add(abort);
     try{
      var authorized384=await client.Google384(original,cancel.Token);
      if(cancel.IsCancellationRequested||home!=folder||priv)throw new OperationCanceledException();
      email=client.GoogleEmail384;
      if(authorized384)account();else authDone();
     }catch(Exception ex){
      var code385=client.LastCode385;login();
      state.Text=cancel.IsCancellationRequested||ex is OperationCanceledException?"Вход отменён или время истекло.":ex.Message=="Collision384"?"Firebase требует другой способ входа. Войдите прежним способом. Профили не объединены.":ex.Message=="External384"?"Требуется внешний системный браузер. Встроенное окно не используется.":"Не удалось подтвердить аккаунт Google. Проверьте выбранный профиль и подключение.";if(code385!=null)state.Text=code385+" • "+state.Text;
     }finally{busy=false;cancel384=null;cancel.Dispose();}
    };
    var close=Button386("Продолжить без входа",()=>d.Close());stack.Children.Add(close);
   };
      Func<Task> resume=null;
   resume=async ()=>{
    if(d.dead)return;
    d.account="";title("Восстановление сеанса");state.Text="Проверяем сеанс в Firebase…";
    d.busy=busy=true;
    stack.Children.Add(Button386("Выйти на этом устройстве",d.signout));
    try{
     var restored=await Read390(client,()=>!d.dead&&folder==home&&!priv);
     if(d.dead)return;
     if(restored==null){login();state.Text="Сеанс недействителен. Войдите заново.";return;}
     email=restored;state.Text="";account();
    }catch{
     if(d.dead)return;
     client.Logout();Publish390(null,null);message390="Не удалось восстановить сеанс";d.account="";Avatar386(null);title("Аккаунт LUMAKI");state.Text="Не удалось восстановить сеанс. Проверьте подключение и повторите позже.";
     var retryButton=Button386("Повторить",()=>{});retryButton.Click+=async delegate{if(!busy)await resume();};stack.Children.Add(retryButton);
     stack.Children.Add(Button386("Забыть сеанс и выйти",d.signout));
     stack.Children.Add(Button386("Продолжить без входа",d.Close));
    }finally{busy=d.busy=false;}
   };
   if(Stored390()){var task390=resume();}else{login();if(message390!=null){state.Text=message390;message390=null;}}
 var expires=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromSeconds(20)};
   expires.Tick+=async delegate{if(!busy&&!d.dead&&d.account!=""&&!client.Active386){if(Stored390()){await resume();return;}login();state.Text="Войдите заново. Сеанс завершён.";}};
   expires.Start();d.Closed+=delegate{expires.Stop();};
 }
}





