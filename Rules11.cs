// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using Microsoft.Web.WebView2.Core;
partial class Browser{
 static string Kind11(CoreWebView2WebResourceContext k){
  switch(k){
   case CoreWebView2WebResourceContext.Image:return "$image";
   case CoreWebView2WebResourceContext.Script:return "$script";
   case CoreWebView2WebResourceContext.Stylesheet:return "$stylesheet";
   case CoreWebView2WebResourceContext.XmlHttpRequest:
   case CoreWebView2WebResourceContext.Fetch:return "$xmlhttprequest";
   case CoreWebView2WebResourceContext.Font:return "$font";
   case CoreWebView2WebResourceContext.Media:return "$media";
   case CoreWebView2WebResourceContext.Ping:return "$ping";
   default:return null;
  }
 }
 partial class Network09{
  public HashSet<string> typed=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  public Dictionary<string,HashSet<string>> hide=new Dictionary<string,HashSet<string>>(StringComparer.OrdinalIgnoreCase);
  HashSet<string> skip=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  static Regex selector=new Regex(@"\A[.#][a-zA-Z_][a-zA-Z0-9_-]{0,63}\z",RegexOptions.CultureInvariant);
  bool Cosmetic11(string s){
   int pos=s.IndexOf('#');if(pos<4||pos>253)return false;
   string h=Host23(s.Substring(0,pos));if(h=="")return false;
   string a=s.Substring(pos);bool white=a.StartsWith("#@#",StringComparison.Ordinal);
   if(!white&&!a.StartsWith("##",StringComparison.Ordinal))return false;
   string mask=a.Substring(white?3:2);if(!selector.IsMatch(mask))return false;
   if(white)return skip.Add(h+mask);
   HashSet<string> list;if(!hide.TryGetValue(h,out list))hide[h]=list=new HashSet<string>();
   return list.Count<40&&list.Add(mask);
  }
  public string[] Masks(string h){
   h=Host23(h);HashSet<string> list;if(!hide.TryGetValue(h,out list))return null;
   var result=new List<string>();
   foreach(var mask in list){
    string d=h;bool exempt=false;
    while(d.Contains(".")){if(skip.Contains(d+mask)){exempt=true;break;}d=d.Substring(d.IndexOf('.')+1);}
    if(!exempt)result.Add(mask);
   }
   return result.Count==0?null:result.ToArray();
  }
 }
 async void HideAds11(Tab tab,CoreWebView2 c){
  try{
   if(!blockAds||Paused23(tab,Site08(c.Source))||!Web(c.Source)||exceptions08.Contains(Site08(c.Source)))return;
   var uri=new Uri(c.Source);var mask=network.Masks(uri.IdnHost);
   if(mask==null||mask.Length==0)return;
   var json=new JavaScriptSerializer();
   await c.ExecuteScriptAsync(@"(()=>{if(location.href!=="+json.Serialize(uri.AbsoluteUri)+@")return;
    for(const el of document.querySelectorAll("+json.Serialize(String.Join(",",mask))+@")){
     if(['DIV','ASIDE','SPAN'].includes(el.tagName)&&!el.closest('form,main article,article,[contenteditable]')&&!el.querySelector('form,input,textarea,button,video,audio,main,article,[contenteditable]'))el.hidden=true;
    }})()");
  }catch(Exception){}
 }
}