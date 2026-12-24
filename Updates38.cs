// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Windows.Threading;
using System.Globalization;
using System.Windows.Controls;
partial class Browser {
 internal interface ITrustedChannel38 {
  // Construct only from a release configuration embedded and reviewed by the publisher.
  string PublicXml{get;}
  Version Floor{get;}
  Task<byte[]> Fetch(string literalName,int maxBytes);
  bool VerifyAuthenticodeAndPublisher(string filename);
  // A signed external helper must re-verify the manifest and payload, wait for all
  // processes, refuse stale versions and take its own lock before atomic commit.
  void QueueAfterExit(string filename,byte[] manifest,byte[] signature);
 }
 internal interface IVersionBound40{Task<byte[]> FetchVersion40(string version,string name,int max);}
  static ITrustedChannel38 Publisher38(){return SignedFeed381.Open();}
 internal sealed class UpdatePlan38 {
  internal int failures;internal byte[] manifest,signature;
  internal string file;
  internal readonly ITrustedChannel38 feed;
  internal UpdatePlan38(ITrustedChannel38 source){feed=source;}
  internal TimeSpan Delay(bool failed,int jitter){
   failures=failed?Math.Min(failures+1,6):0;
   return TimeSpan.FromMinutes((failed?Math.Min(360,15*(1<<(failures-1))):360)+Math.Max(0,Math.Min(30,jitter)));
  }
  static void Need(bool ok){if(!ok)throw new InvalidDataException();}
  static string Hash(Stream s){using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(s)).Replace("-","");}
  internal string[] Inspect(byte[] m,byte[] sig,long now){
   Need(feed!=null);Version running=typeof(Browser).Assembly.GetName().Version;
   return ReleaseManifest40.Verify(m,sig,feed.PublicXml,feed.Floor>running?feed.Floor:running,now).Fields;
  }
  internal async Task Stage(string dir){
   file=null;if(feed==null)throw new InvalidOperationException();
   manifest=await feed.Fetch("manifest.txt",2048);if(manifest==null)return;
   var versioned=feed as IVersionBound40;
   string candidate=ReleaseManifest40.CandidateTag(manifest).Substring(1);
   signature=versioned==null?await feed.Fetch("manifest.sig",1024):await versioned.FetchVersion40(candidate,"manifest.sig",1024);
   var f=Inspect(manifest,signature,DateTimeOffset.UtcNow.ToUnixTimeSeconds());
   int size=int.Parse(f[7]);var body=versioned==null?await feed.Fetch(f[3],size):await versioned.FetchVersion40(f[4],f[3],size);
   using(var s=new MemoryStream(body))Need(body.Length==size&&Hash(s)==f[8]);
   dir=ReleasePath40.MakeDir(dir);
   var path=Path.Combine(dir,Guid.NewGuid().ToString("N")+".exe");
   using(var o=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None)){o.Write(body,0,size);o.Flush(true);}
   Verify(path,f);file=path;
  }
  void Verify(string path,string[] f){
   ReleasePath40.Check(path);using(var s=File.OpenRead(path))Need(s.Length==int.Parse(f[7])&&Hash(s)==f[8]&&feed.VerifyAuthenticodeAndPublisher(path));
  }
  internal void Exit(){
   if(file==null||feed==null)return;
   Verify(file,Inspect(manifest,signature,DateTimeOffset.UtcNow.ToUnixTimeSeconds()));feed.QueueAfterExit(file,manifest,signature);
  }
 }
 UpdatePlan38 plan38;DispatcherTimer clock38;bool automatic38,checking38;
 string status38="Источник обновлений не подключён";
 string Option38{get{return Path.Combine(folder,"auto38.on");}}
 void InitUpdates38(){
  if(priv||secondary||test)return;
  var source=Publisher38();if(source==null)return;
  plan38=new UpdatePlan38(source);automatic38=File.Exists(Option38);
  clock38=new DispatcherTimer();clock38.Tick+=delegate{Probe38();};
  w.ContentRendered+=Begin38;
  w.Closed+=delegate{clock38.Stop();if(automatic38&&!(plan38.feed is SignedFeed381))try{plan38.Exit();}catch{}};
 }
 void Begin38(object s,EventArgs e){w.ContentRendered-=Begin38;if(automatic38)Probe38();}
 async void Probe38(bool manual=false){
  if(plan38==null||(!manual&&!automatic38)||checking38||plan38.file!=null||!w.IsVisible)return;
  checking38=true;clock38.Stop();bool failed=false;
  try{await plan38.Stage(Path.Combine(folder,"Stage38"));status38=plan38.file==null?"Обновлений нет.":"Подписи проверены. Пакет подготовлен. Установка вручную.";}
  catch{failed=true;status38="Проверка не завершена. Установка запрещена.";}
  finally{
   checking38=false;
   if(w.IsVisible&&automatic38&&plan38.file==null){clock38.Interval=plan38.Delay(failed,new Random().Next(31));clock38.Start();}
   if(w.IsVisible&&prefs&&category==9)DrawPreferences();
  }
 }
 void Toggle38(){
  if(plan38==null||checking38)return;
  if(automatic38){File.Delete(Option38);automatic38=false;clock38.Stop();plan38.file=null;}
  else{Write16(Option38,"1");automatic38=true;Probe38();}
  DrawPreferences();
 }
 void UpdateCard38(){
  if(plan38!=null){Setting(9,"Подписанный канал",status38,"Проверить",()=>Probe38(true));Setting(9,"Автопроверка и подготовка пакета",status38,On(automatic38),Toggle38);return;}
  Setting(9,"Проверка обновлений",status38,"Проверить",()=>System.Windows.MessageBox.Show(w,"Проверка невозможна без доверенного ключа и адреса. Сетевых запросов не было.","LUMAKI"));Setting(9,"Автоматические обновления недоступны","Нет проверенного канала и ключа издателя. Браузер не выполняет фоновую проверку и не запускает установщики обновлений.","",null);
  var cb=new CheckBox{IsEnabled=false,IsChecked=false,Content="Проверять при запуске и устанавливать после выхода",Foreground=Ink("#D4CDD9"),Margin=new System.Windows.Thickness(14,4,0,14)};
  Get<StackPanel>("Cards").Children.Add(cb);
 }
}

