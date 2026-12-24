// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Text;
using System.Globalization;
using System.Security.Cryptography;

internal static class Release40Tests {
 static int count;
 static readonly Version floor=new Version("0.39.0.0");
 static long now=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
 static byte[] Txt(string value){return Encoding.ASCII.GetBytes(value);}
 static byte[] Manifest(string v,byte[] payload,long start,long end){
  return Txt("LUMAKI1|stable|win-x64|LUMAKI-Setup-x64.exe|"+v+"|"+start.ToString(CultureInfo.InvariantCulture)+"|"+end.ToString(CultureInfo.InvariantCulture)+"|"+payload.Length+"|"+ReleaseManifest40.Hash(payload));
 }
 static byte[] Sign(RSACng key,byte[] m){return key.SignData(m,HashAlgorithmName.SHA256,RSASignaturePadding.Pss);}
 static void Yes(bool pass,string description){if(!pass)throw new InvalidOperationException(description);count++;Console.WriteLine("PASS "+description);}
 static void Reject(Action action,string desc){
  try{action();}catch(InvalidDataException){Yes(true,desc);return;}catch(IOException){Yes(true,desc);return;}catch(CryptographicException){Yes(true,desc);return;}
  throw new InvalidOperationException("Accepted "+desc);
 }
 static string Stage(ReleaseStore40 store,RSACng key,string v,byte[] bytes){
  byte[] m=Manifest(v,bytes,now-30,now+300);return store.Stage(m,Sign(key,m),bytes,key.ToXmlString(false),now);
 }
 public static int Main(string[] args){
  try{
   if(args.Length!=2)throw new InvalidOperationException("fixture root and reparse path required");
   string root=Path.GetFullPath(args[0]),junc=Path.GetFullPath(args[1]);
   if(!root.StartsWith(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"TestRun-"),StringComparison.OrdinalIgnoreCase)||!junc.StartsWith(root+"\\",StringComparison.OrdinalIgnoreCase))throw new IOException("Fixture path");
   // Keys exist only in this test process; no files/certificates or production trust keys created.
   using(var key=new RSACng(3072))using(var badKey=new RSACng(3072)){
    string xml=key.ToXmlString(false);var s=new ReleaseStore40(Path.Combine(root,"store"),floor);s.InitializeNew();
    Yes(s.Floor()==floor&&s.Current()=="-","empty store floor anchored");
    byte[] a=Txt("synthetic non-executable release one"),b=Txt("synthetic non-executable release two");
    byte[] ma=Manifest("0.40.1.0",a,now-30,now+300),sa=Sign(key,ma),changed=(byte[])ma.Clone();changed[0]^=1;
    Reject(()=>s.Stage(changed,sa,a,xml,now),"tampered manifest denied");
    byte[] wrong=(byte[])sa.Clone();wrong[0]^=1;
    Reject(()=>s.Stage(ma,wrong,a,xml,now),"tampered signature denied");
    Reject(()=>s.Stage(ma,Sign(badKey,ma),a,xml,now),"untrusted signing key denied");
    var altered=(byte[])a.Clone();altered[0]^=1;
    Reject(()=>s.Stage(ma,sa,altered,xml,now),"tampered payload denied");
    Reject(()=>s.Stage(ma,sa,new byte[]{a[0]},xml,now),"truncated download denied");
    var expired=Manifest("0.40.1.0",a,now-500,now-1);
    Reject(()=>s.Stage(expired,Sign(key,expired),a,xml,now),"expired manifest denied");
    var old=Manifest("0.38.0.0",a,now-30,now+300);
    Reject(()=>s.Stage(old,Sign(key,old),a,xml,now),"older than bootstrap denied");
    var wrongName=Txt(Encoding.ASCII.GetString(ma).Replace("LUMAKI-Setup-x64.exe","../setup.exe"));
    Reject(()=>s.Stage(wrongName,Sign(key,wrongName),a,xml,now),"manifest traversal asset denied");
    Yes(ReleaseManifest40.CandidateTag(ma)=="v0.40.1.0","candidate tag binds canonical version");
    Stage(s,key,"0.40.1.0",a);Yes(s.Current()=="-","staging cannot activate");
    s=new ReleaseStore40(Path.Combine(root,"store"),floor);Yes(s.Current()=="-","recovery after staging leaves no new pointer");
    s.Commit("0.40.1.0",xml,now);Yes(s.Current()=="0.40.1.0"&&s.Floor()==new Version("0.40.1.0"),"atomic pointer commit one");
    Stage(s,key,"0.40.2.0",b);
    s=new ReleaseStore40(Path.Combine(root,"store"),floor);Yes(s.Current()=="0.40.1.0","interrupted between stage and commit leaves old pointer");
    s.Commit("0.40.2.0",xml,now);Yes(s.Current()=="0.40.2.0"&&s.Floor()==new Version("0.40.2.0"),"commit newer pointer");
    s.RollbackFailedHealth();Yes(s.Current()=="0.40.1.0"&&s.Floor()==new Version("0.40.2.0"),"rollback keeps higher anti-rollback floor");
    Reject(()=>Stage(s,key,"0.40.2.0",b),"replay after rollback denied");
    Stage(s,key,"0.40.3.0",b);
    string candidate=Path.Combine(root,"store","v0.40.3.0","release.bin");
    File.WriteAllBytes(candidate,Txt("corrupted inert fixture"));
    Reject(()=>s.Commit("0.40.3.0",xml,now),"payload reverified immediately at commit");
    Yes(s.Current()=="0.40.1.0","failed commit preserves verified current");
    Yes((File.GetAttributes(junc)&FileAttributes.ReparsePoint)!=0,"fixture junction exists");
    Reject(()=>ReleasePath40.Check(junc,true),"reparse parent denied");
    Reject(()=>ReleasePath40.MakeDir(Path.Combine(junc,"child")),"nested path through reparse denied");
    Console.WriteLine("PASS count="+count+"; no production binaries, keys, or authenticode success; payload inert; no execution");
    return 0;
   }
  }catch(Exception e){Console.WriteLine("FAIL "+e);return 1;}
 }
}

