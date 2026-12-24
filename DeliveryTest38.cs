// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
#if QA38
using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Text;
partial class Browser {
 sealed class Fixture38:ITrustedChannel38,IDisposable{
  internal RSACng key=new RSACng(3072);
  internal byte[] data=Encoding.ASCII.GetBytes("inert delivery fixture");internal bool trusted=false;internal int calls;
  public string PublicXml{get{return key.ToXmlString(false);}}
  public Version Floor{get{return new Version(0,36,0,0);}}
  public byte[] Manifest(string version,long end,string path="LUMAKI-Setup-x64.exe"){
   string hash;using(var sha=SHA256.Create())hash=BitConverter.ToString(sha.ComputeHash(data)).Replace("-","");
   return Encoding.ASCII.GetBytes("LUMAKI1|stable|win-x64|"+path+"|"+version+"|"+(end-3600)+"|"+end+"|"+data.Length+"|"+hash);
  }
  byte[] m;
  public byte[] Sign(byte[] bytes){return key.SignData(bytes,HashAlgorithmName.SHA256,RSASignaturePadding.Pss);}
  public Task<byte[]> Fetch(string file,int max){
   if(file=="manifest.txt")return Task.FromResult(m=Manifest("0.41.2.0",DateTimeOffset.UtcNow.ToUnixTimeSeconds()+3000));
   return Task.FromResult(file=="manifest.sig"?Sign(m):data);
  }
  public bool VerifyAuthenticodeAndPublisher(string p){return trusted;}
  public void QueueAfterExit(string p,byte[] m,byte[] sig){calls++;}
  public void Dispose(){key.Dispose();}
 }
 async Task Delivery38(){
  Assert38(Publisher38()==null&&plan38==null&&clock38==null,"no production feed, no timer");
  using(var f=new Fixture38()){
   var p=new UpdatePlan38(f);long now=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
   Assert38(p.Delay(false,0).TotalHours==6&&p.Delay(true,0).TotalMinutes==15&&p.Delay(true,0).TotalMinutes==30,"6h and backoff");
   int count=0;
   foreach(var m in new[]{f.Manifest("0.37.0.0",now+100),f.Manifest("0.41.2.0",now-2),f.Manifest("0.41.2.0",now+50,"../test")}){
    try{p.Inspect(m,f.Sign(m),now);}catch(InvalidDataException){count++;}
   }
   Assert38(count==3,"reject old version, expired, path");
   var raw=f.Manifest("0.41.2.0",now+60);var sig=f.Sign(raw);raw[0]^=1;
   try{p.Inspect(raw,sig,now);}catch(InvalidDataException){count++;}
   Assert38(count==4,"signature rejected after mutation");
   var dir=Path.Combine(folder,"InertUpdate");
   try{await p.Stage(dir);}catch(InvalidDataException){count++;}
   Assert38(count==5&&p.file==null&&f.calls==0,"publisher mismatch denied");
   f.trusted=true;await p.Stage(dir);Assert38(f.calls==0,"mock trusted text staged only");
   File.AppendAllText(p.file,"x");try{p.Exit();}catch(InvalidDataException){count++;}
   Assert38(count==6&&f.calls==0,"recheck at exit rejects changed bytes");
   await p.Stage(dir);p.Exit();Assert38(f.calls==1,"exit signals fake helper once, no execution");
  }
 }
}
#endif

