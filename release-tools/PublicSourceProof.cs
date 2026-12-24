// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
static class PublicSourceProof{
 static int Main(){
  if(Cloud38.OnlineConfiguredOpen||Cloud38.StoreEnabled386||Cloud38.Configured384){Console.WriteLine("FAIL production service gate");return 1;}
  Console.WriteLine("PASS production online/sync/OAuth flags disabled");
  bool refused=false;
  try{using(var ignored=new Cloud38(Guid.NewGuid(),"AIza"+new string('A',35))){}}
  catch(InvalidOperationException){refused=true;}
  if(!refused){Console.WriteLine("FAIL production constructor accepted synthetic input");return 1;}
  Console.WriteLine("PASS actual production Cloud38 constructor rejects test key before network");
  return 0;
 }
}