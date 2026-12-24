// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Text.RegularExpressions;
using System.Collections.Generic;
internal sealed partial class Cloud38{
 // Only an ID was supplied. Opening an OAuth consent window is unsafe UX
 // until the desktop exchange has a reviewed, working configuration.
 internal static bool IdReady385{get{return Regex.IsMatch(Desktop384,@"\A000000000000-[a-z0-9]{32}\.apps\.googleusercontent\.com\z");}}
 internal static bool Configured384{get{return IdReady385&&ExchangeReady385();}}
 static bool ExchangeReady385(){return false;}
 sealed class OAuthError385{public string error,error_description;}
 internal enum Diagnostic385{DesktopParameterMissing,InvalidClient,InvalidRequest,RedirectMismatch,ExpiredGrant,GoogleDenied,Network,Unknown,ProviderCollision,ExternalBrowser,Cancelled}
 readonly Queue<Diagnostic385> events385=new Queue<Diagnostic385>();
 internal string Record385(Diagnostic385 eventId){
  if(events385.Count>=8)events385.Dequeue();events385.Enqueue(eventId);
  return "G"+(3850+(int)eventId).ToString(System.Globalization.CultureInfo.InvariantCulture);
 }
 internal string DiagnosticLog385(){return String.Join(", ",events385);}
 internal static Diagnostic385 Classify385(string raw){
  try{
   var e=Json().Deserialize<OAuthError385>(raw);
   switch(e.error){
    case "invalid_request":
     if(Regex.IsMatch(e.error_description??"","client[_ ]secret",RegexOptions.IgnoreCase))return Diagnostic385.DesktopParameterMissing;
     return Diagnostic385.InvalidRequest;
    case "invalid_client":return Diagnostic385.InvalidClient;
    case "invalid_grant":return Diagnostic385.ExpiredGrant;
    case "redirect_uri_mismatch":return Diagnostic385.RedirectMismatch;
    case "unauthorized_client":case "access_denied":return Diagnostic385.GoogleDenied;
   }
  }catch{}
  return Diagnostic385.Unknown;
 }
 internal string LastCode385{get;private set;}
 internal void Note385(Diagnostic385 code){LastCode385=Record385(code);}
 internal void Reset385(){events385.Clear();LastCode385=null;}
}
