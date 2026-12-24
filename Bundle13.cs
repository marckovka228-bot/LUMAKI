// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.IO.Compression;
class Bundle13 {
 static void Main(){
 const string target="LUMAKI-Portable-x64.zip";
 var tmp=target+Guid.NewGuid().ToString("N")+".tmp";
 using(var zip=ZipFile.Open(tmp,ZipArchiveMode.Create)){
  foreach(string name in "LUMAKI.exe Microsoft.Web.WebView2.Core.dll Microsoft.Web.WebView2.Wpf.dll WebView2Loader.dll LICENSE.txt NOTICE.txt README.txt rules09.txt uAssets-ads.txt uAssets-privacy.txt uAssets-notice.txt EasyList.txt FILTERS.txt".Split(' ')){var e=zip.CreateEntry(name,CompressionLevel.Optimal);e.LastWriteTime=new DateTimeOffset(2000,1,1,0,0,0,TimeSpan.Zero);e.ExternalAttributes=0;using(var src=File.OpenRead(name))using(var dst=e.Open())src.CopyTo(dst);}
 }
 if(File.Exists(target))File.Replace(tmp,target,target+".bak");else File.Move(tmp,target);
 }
}
