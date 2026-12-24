// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
internal static class BetaIdentity41{
 internal const string Name="LUMAKI Open Source Preview";
 internal const string Version="0.41.1";
 internal const string UninstallKey=@"Software\Microsoft\Windows\CurrentVersion\Uninstall\LumakiOpenSourcePreview";
 internal static string Data(string local){return Path.Combine(local,"LumakiOpenSourcePreview","Data");}
 internal static string Install(string local){return Path.Combine(local,"Programs",Name);}
 internal static string Link(string programs){return Path.Combine(programs,Name+".lnk");}
 internal static string Local{get{return Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);}}
 internal static string Programs{get{return Environment.GetFolderPath(Environment.SpecialFolder.Programs);}}
 internal static string Profile{get{return Data(Local);}}
 internal static bool Under(string raw,string root){string p=Path.GetFullPath(raw).TrimEnd('\\'),r=Path.GetFullPath(root).TrimEnd('\\');return p.Equals(r,StringComparison.OrdinalIgnoreCase)||p.StartsWith(r+"\\",StringComparison.OrdinalIgnoreCase);}
 internal static void RequireDistinct(string local,string programs){
  if(Under(Data(local),Path.Combine(local,"Lumaki"))||Under(Data(local),Path.Combine(local,"LumakiSecurityBeta"))||Under(Data(local),Path.Combine(local,"LumakiReleaseCandidate"))||Under(Install(local),Path.Combine(local,"Programs","LUMAKI"))||Under(Install(local),Path.Combine(local,"Programs","LUMAKI Security Beta"))||Under(Install(local),Path.Combine(local,"Programs","LUMAKI Release Candidate"))||Link(programs).Equals(Path.Combine(programs,"LUMAKI.lnk"),StringComparison.OrdinalIgnoreCase)||Link(programs).Equals(Path.Combine(programs,"LUMAKI Security Beta.lnk"),StringComparison.OrdinalIgnoreCase)||Link(programs).Equals(Path.Combine(programs,"LUMAKI Release Candidate.lnk"),StringComparison.OrdinalIgnoreCase)||UninstallKey.EndsWith("LumakiMvp",StringComparison.OrdinalIgnoreCase)||UninstallKey.EndsWith("LumakiSecurityBeta",StringComparison.OrdinalIgnoreCase)||UninstallKey.EndsWith("LumakiReleaseCandidate",StringComparison.OrdinalIgnoreCase))throw new IOException("Beta identity collides with primary");
 }
 internal static void CheckLocal(string path){
  if(!Path.IsPathRooted(path)||path.StartsWith(@"\\")||new DriveInfo(Path.GetPathRoot(path)).DriveType!=DriveType.Fixed)throw new IOException("Local fixed-drive path required.");
  for(var d=new DirectoryInfo(path);d!=null;d=d.Parent)if(d.Exists&&(d.Attributes&FileAttributes.ReparsePoint)!=0)throw new IOException("Reparse path refused: "+d.Name);
 }
 internal static void CheckOverride(){foreach(var n in new[]{"WEBVIEW2_USER_DATA_FOLDER","WEBVIEW2_BROWSER_EXECUTABLE_FOLDER","WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS"})if(!String.IsNullOrEmpty(Environment.GetEnvironmentVariable(n)))throw new IOException("Unexpected WebView2 process override: "+n);} internal static void CheckProfile(string path){RequireDistinct(Local,Programs);if(!Under(path,Profile))throw new IOException("Beta profile outside own root.");CheckLocal(path);}
}