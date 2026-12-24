// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.IO;

partial class Browser {
 // Only to compile the actual Feed381.cs in this isolated transport tester.
 internal interface ITrustedChannel38 {
  string PublicXml{get;}Version Floor{get;}
  Task<byte[]> Fetch(string name,int max);
  bool VerifyAuthenticodeAndPublisher(string path);
  void QueueAfterExit(string path,byte[] m,byte[] sig);
 }
 internal interface IVersionBound40 {Task<byte[]> FetchVersion40(string version,string name,int max);}
 sealed class TransportFixture40:HttpMessageHandler {
  internal const string Origin="https://github.com/example/fixture/releases/latest/download/";
  internal const string Target="https://release-assets.githubusercontent.com/github-production-release-asset/123/00000000-1111-2222-3333-444444444444?x=fixture";
  readonly bool wrongTag;
  internal int Calls;
  internal TransportFixture40(bool wrong){wrongTag=wrong;}
  protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage req,CancellationToken cancel){
   Calls++;
   if(req.Headers.Authorization!=null||req.Headers.Contains("Cookie"))throw new InvalidDataException("Credentials leaked");
   if(Calls==1){if(req.RequestUri.AbsoluteUri!=Origin.Replace("latest/download","download/v0.40.1.0")+"manifest.sig")throw new InvalidDataException("Not a version-specific request");
    var r=new HttpResponseMessage(HttpStatusCode.Redirect);
    r.Headers.Location=new Uri(wrongTag?Origin.Replace("latest/download","download/v0.40.2.0")+"manifest.sig":Target);
    return Task.FromResult(r);}
   if(Calls!=2||req.RequestUri.AbsoluteUri!=Target)throw new InvalidDataException("Unexpected transport request");
   var response=new HttpResponseMessage(HttpStatusCode.OK);response.Content=new ByteArrayContent(new byte[]{1,2});
   return Task.FromResult(response);
  }
 }
 static int passed;
 static void Pass(bool ok,string label){if(!ok)throw new InvalidDataException(label);passed++;Console.WriteLine("PASS "+label);}
 static async Task Run(){
  Pass(SignedFeed381.Open()==null,"real production feed remains closed");
  var ok=new TransportFixture40(false);
  var bytes=await SignedFeed381.DownloadFrom40(ok,TransportFixture40.Origin,"manifest.sig",2,"0.40.1.0");
  Pass(ok.Calls==2&&bytes.Length==2&&bytes[0]==1,"version-bound signature fetch exact tag and allowed CDN");
  var bad=new TransportFixture40(true);
  try{await SignedFeed381.DownloadFrom40(bad,TransportFixture40.Origin,"manifest.sig",2,"0.40.1.0");throw new Exception("wrong tag accepted");}
  catch(InvalidDataException){Pass(bad.Calls==1,"wrong tag redirect denied before second request");}
  try{await SignedFeed381.DownloadFrom40(new TransportFixture40(false),TransportFixture40.Origin,"manifest.sig",2,"../x");throw new Exception("bad version accepted");}
  catch(InvalidDataException){Pass(true,"unsafe version path denied");}
 }
 static int Main(){try{Run().GetAwaiter().GetResult();Console.WriteLine("PASS count="+passed+"; actual Feed381 code with inert fake HTTP handler only; no network");return 0;}catch(Exception e){Console.WriteLine("FAIL "+e);return 1;}}
}

