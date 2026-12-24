// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Text;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

// Non-executing foundation. No installer is launched by this file.
internal static class ReleasePath40 {
 internal static string Check(string path,bool allowMissing=false) {
  string full=Path.GetFullPath(path),root=Path.GetPathRoot(full);
  if(root.Length!=3||root[1]!=':'||full.StartsWith(@"\\")||full.IndexOf(':',2)>=0||new DriveInfo(root).DriveType!=DriveType.Fixed)throw new IOException("Non-local release path");
  string part=root;
  CheckOne(part);
  foreach(string piece in full.Substring(root.Length).Split(new[]{'\\'},StringSplitOptions.RemoveEmptyEntries)){
   part=Path.Combine(part,piece);
   try{CheckOne(part);}catch(FileNotFoundException){if(allowMissing)return full;throw;}
   catch(DirectoryNotFoundException){if(allowMissing)return full;throw;}
  }
  return full;
 }
 static void CheckOne(string path){
  if((File.GetAttributes(path)&(FileAttributes.ReparsePoint|FileAttributes.Offline))!=0)throw new IOException("Release path is redirected");
 }
 internal static string MakeDir(string path){
  string full=Check(path,true);Directory.CreateDirectory(full);return Check(full);
 }
 internal static byte[] Read(string path,int max){
  Check(path);
  using(var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
   if(f.Length<1||f.Length>max)throw new InvalidDataException("Release file size");
   byte[] b=new byte[(int)f.Length];int p=0;while(p<b.Length){int n=f.Read(b,p,b.Length-p);if(n==0)throw new EndOfStreamException();p+=n;}
   if(f.ReadByte()!=-1)throw new InvalidDataException("Release file grew");return b;
  }
 }
 internal static void WriteNew(string path,byte[] bytes){
  Check(Path.GetDirectoryName(path));Check(path,true);
  using(var f=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None)){f.Write(bytes,0,bytes.Length);f.Flush(true);}
  Check(path);
 }
}

internal sealed class ReleaseManifest40 {
 static readonly Regex VersionPattern=new Regex(@"\A(?:0|[1-9][0-9]{0,5})(?:\.(?:0|[1-9][0-9]{0,5})){3}\z",RegexOptions.CultureInvariant);
 static readonly Regex HashPattern=new Regex(@"\A[0-9A-F]{64}\z",RegexOptions.CultureInvariant);
 internal readonly string[] Fields;
 internal readonly Version Version;
 internal readonly int Size;
 internal string Digest{get{return Fields[8];}}
 internal static string Hash(byte[] bytes){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(bytes)).Replace("-","");}
 static void Need(bool condition){if(!condition)throw new InvalidDataException("Untrusted release metadata");}
 internal static Version ParseVersion(string value){Version parsed;Need(value!=null&&VersionPattern.IsMatch(value)&&System.Version.TryParse(value,out parsed));return new Version(value);}
 internal static bool ValidHash(string h){return h!=null&&HashPattern.IsMatch(h);}
 static string[] FieldsOf(byte[] m){
  Need(m!=null&&m.Length>=20&&m.Length<=2048);
  foreach(byte b in m)Need(b>=32&&b<=126);
  var a=Encoding.ASCII.GetString(m).Split('|');
  Need(a.Length==9&&a[0]=="LUMAKI1"&&a[1]=="stable"&&a[2]=="win-x64"&&a[3]=="LUMAKI-Setup-x64.exe");
  return a;
 }
 // Only for routing a signature fetch; never grants trust.
 internal static string CandidateTag(byte[] m){return "v"+ParseVersion(FieldsOf(m)[4]).ToString();}
 ReleaseManifest40(string[] a,Version v,int size){Fields=a;Version=v;Size=size;}
 internal static ReleaseManifest40 Verify(byte[] m,byte[] sig,string publicXml,Version floor,long now){
  Need(sig!=null&&sig.Length>=384&&sig.Length<=1024&&floor!=null&&now>=0&&now<=253402300799L);
  var a=FieldsOf(m);
  using(var rsa=new RSACng()){rsa.FromXmlString(publicXml);Need(rsa.KeySize>=3072&&rsa.VerifyData(m,sig,HashAlgorithmName.SHA256,RSASignaturePadding.Pss));}
  var v=ParseVersion(a[4]);Need(v>floor);
  long issued=0,end=0;int size=0;
  Need(long.TryParse(a[5],NumberStyles.None,CultureInfo.InvariantCulture,out issued)&&long.TryParse(a[6],NumberStyles.None,CultureInfo.InvariantCulture,out end));
  Need(issued>=0&&end>=0&&issued<=now+300&&end>now&&end>issued&&end-issued<=2592000L);
  Need(int.TryParse(a[7],NumberStyles.None,CultureInfo.InvariantCulture,out size)&&size>0&&size<=64*1024*1024&&ValidHash(a[8]));
  return new ReleaseManifest40(a,v,size);
 }
 internal void VerifyBytes(byte[] bytes){Need(bytes!=null&&bytes.Length==Size&&Hash(bytes)==Digest);}
}

// Versioned inert payload store. Production must separately verify Authenticode, use an
// independently signed helper and protect publisher/root metadata and state from local tampering.
// Journal/pointer commit does not launch or replace any program.
internal sealed class ReleaseStore40 {
 sealed class State {
  internal Version Floor;
  internal string Current,CurrentHash,Previous,PreviousHash;
 }
 readonly string root,journal;
 readonly Version bootstrap;
 const string Empty="-";
 internal ReleaseStore40(string directory,Version minimum){
  if(minimum==null)throw new ArgumentNullException("minimum");
  root=ReleasePath40.MakeDir(directory);journal=Path.Combine(root,"release-state.txt");bootstrap=minimum;
 }
 FileStream Lock(){
  ReleasePath40.Check(root);string path=Path.Combine(root,"release.lock");ReleasePath40.Check(path,true);
  return new FileStream(path,FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
 }
 string Folder(string version){return Path.Combine(root,"v"+ReleaseManifest40.ParseVersion(version));}
 void WriteState(State s,bool first){
  byte[] bytes=Encoding.ASCII.GetBytes("LUMAKI-STATE1|"+s.Floor+"|"+s.Current+"|"+s.CurrentHash+"|"+s.Previous+"|"+s.PreviousHash);
  string temp=Path.Combine(root,"journal-"+Guid.NewGuid().ToString("N")+".tmp");
  ReleasePath40.WriteNew(temp,bytes);ReleasePath40.Check(root);
  if(first)File.Move(temp,journal);else{ReleasePath40.Check(journal);File.Replace(temp,journal,null);}
  ReleasePath40.Check(journal);
 }
 internal void InitializeNew(){
  using(Lock()){
   if(File.Exists(journal)||Directory.GetFileSystemEntries(root).Length!=1)throw new InvalidDataException("Store is not empty");
   WriteState(new State{Floor=bootstrap,Current=Empty,CurrentHash=Empty,Previous=Empty,PreviousHash=Empty},true);
  }
 }
 static bool Pair(string version,string hash){if(version==Empty||hash==Empty)return version==Empty&&hash==Empty;return ReleaseManifest40.ParseVersion(version)!=null&&ReleaseManifest40.ValidHash(hash);}
 State ReadState(){
  string[] a=Encoding.ASCII.GetString(ReleasePath40.Read(journal,1024)).Split('|');
  if(a.Length!=6||a[0]!="LUMAKI-STATE1"||!Pair(a[2],a[3])||!Pair(a[4],a[5]))throw new InvalidDataException("Journal corrupt");
  var floor=ReleaseManifest40.ParseVersion(a[1]);if(floor<bootstrap||(a[2]!=Empty&&ReleaseManifest40.ParseVersion(a[2])>floor)||(a[4]!=Empty&&ReleaseManifest40.ParseVersion(a[4])>floor)||(a[2]==Empty&&a[4]!=Empty))throw new InvalidDataException("Journal floor");
  return new State{Floor=floor,Current=a[2],CurrentHash=a[3],Previous=a[4],PreviousHash=a[5]};
 }
 void CheckPayload(string version,string hash){
  if(version==Empty)return;
  byte[] bytes=ReleasePath40.Read(Path.Combine(Folder(version),"release.bin"),64*1024*1024);
  if(ReleaseManifest40.Hash(bytes)!=hash)throw new InvalidDataException("Committed payload corrupted");
 }
 State ReadCurrent(){var s=ReadState();CheckPayload(s.Current,s.CurrentHash);return s;}
 internal Version Floor(){using(Lock())return ReadCurrent().Floor;}
 internal string Current(){using(Lock())return ReadCurrent().Current;}
 // A staged candidate, even fully written, is never the active pointer.
 internal string Stage(byte[] manifest,byte[] signature,byte[] payload,string publicXml,long now){
  using(Lock()){
   var s=ReadCurrent();var m=ReleaseManifest40.Verify(manifest,signature,publicXml,s.Floor,now);m.VerifyBytes(payload);
   string target=Folder(m.Version.ToString());ReleasePath40.Check(target,true);
   if(Directory.Exists(target)||File.Exists(target))throw new IOException("Version already staged");
   string temp=ReleasePath40.MakeDir(Path.Combine(root,"pending-"+Guid.NewGuid().ToString("N")));
   ReleasePath40.WriteNew(Path.Combine(temp,"release.bin"),payload);
   ReleasePath40.WriteNew(Path.Combine(temp,"manifest.txt"),manifest);
   ReleasePath40.WriteNew(Path.Combine(temp,"manifest.sig"),signature);
   m.VerifyBytes(ReleasePath40.Read(Path.Combine(temp,"release.bin"),64*1024*1024));
   ReleasePath40.Check(root);ReleasePath40.Check(temp);Directory.Move(temp,target);ReleasePath40.Check(target);return m.Version.ToString();
  }
 }
 internal void Commit(string version,string publicXml,long now){
  using(Lock()){
   var s=ReadCurrent();string dir=Folder(version);ReleasePath40.Check(dir);
   var m=ReleaseManifest40.Verify(ReleasePath40.Read(Path.Combine(dir,"manifest.txt"),2048),ReleasePath40.Read(Path.Combine(dir,"manifest.sig"),1024),publicXml,s.Floor,now);
   if(m.Version.ToString()!=version)throw new InvalidDataException("Version path mismatch");
   m.VerifyBytes(ReleasePath40.Read(Path.Combine(dir,"release.bin"),64*1024*1024));
   WriteState(new State{Floor=m.Version,Current=version,CurrentHash=m.Digest,Previous=s.Current,PreviousHash=s.CurrentHash},false);
  }
 }
 // Explicit local recovery only, not a network downgrade; floor never decreases.
 internal void RollbackFailedHealth(){
  using(Lock()){
   var s=ReadState();if(s.Previous==Empty)throw new InvalidOperationException("No prior verified payload");
   CheckPayload(s.Previous,s.PreviousHash);
   WriteState(new State{Floor=s.Floor,Current=s.Previous,CurrentHash=s.PreviousHash,Previous=Empty,PreviousHash=Empty},false);
  }
 }
}


