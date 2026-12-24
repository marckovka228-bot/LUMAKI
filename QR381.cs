// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Text;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Imaging;
// ISO/IEC 18004, fixed QR Model 2, 10-L, byte mode, mask 0.
internal static class LocalQR381 {
 static int Times(int a,int b){int r=0;for(;b!=0;b>>=1){if((b&1)!=0)r^=a;a<<=1;if(a>255)a^=0x11d;}return r;}
 static byte[] Code(byte[] data){
  var g=new int[19];g[0]=1;int root=1;
  for(int i=1;i<=18;i++){for(int j=i;j>0;j--)g[j]^=Times(root,g[j-1]);root=Times(root,2);}
  var t=new byte[data.Length+18];data.CopyTo(t,0);
  for(int i=0;i<data.Length;i++){int n=t[i];for(int j=0;j<19;j++)t[i+j]^=(byte)Times(n,g[j]);}
  var r=new byte[18];Array.Copy(t,data.Length,r,0,18);return r;
 }
 public static BitmapSource Render(string uri){
  var data=Encoding.ASCII.GetBytes(uri);if(data.Length>271)return null;
  var bits=new List<int>();Action<int,int> append=(v,n)=>{for(int i=n-1;i>=0;i--)bits.Add((v>>i)&1);};
  append(4,4);append(data.Length,16);foreach(byte b in data)append(b,8);append(0,4);
  for(int i=0;bits.Count<274*8;i++)append((i%2==0)?236:17,8);
  int k=0;var blocks=new byte[8][];
  for(int a=0;a<4;a++){var t=blocks[a]=new byte[a<2?68:69];for(int j=0;j<t.Length;j++)for(int b=0;b<8;b++)t[j]=(byte)(t[j]*2+bits[k++]);blocks[a+4]=Code(t);}
  bits.Clear();for(int a=0;a<=4;a+=4)for(int i=0;i<69;i++)for(int j=a;j<a+4;j++)if(i<blocks[j].Length)append(blocks[j][i],8);
  const int N=57;var m=new bool?[N,N];
  for(int i=0;i<N;i++)m[6,i]=m[i,6]=i%2==0;
  Action<int,int,int> pattern=(x,y,r)=>{for(int i=-r;i<=r;i++)for(int j=-r;j<=r;j++){
   int d=Math.Max(Math.Abs(i),Math.Abs(j));
   if(x+i>=0&&x+i<N&&y+j>=0&&y+j<N)m[x+i,y+j]=r==4?d!=2&&d!=4:d!=1;
  }};
  pattern(3,3,4);pattern(53,3,4);pattern(3,53,4);
  foreach(int x in new[]{6,28,50})foreach(int y in new[]{6,28,50})if(!(x==6&&y!=28||y==6&&x!=28))pattern(x,y,2);
  for(int i=0;i<18;i++)m[46+i%3,i/3]=m[i/3,46+i%3]=(0x0a4d3&(1<<i))!=0;
  for(int i=0;i<15;i++){
   bool b=(0x77c4&(1<<i))!=0;
   if(i<8)m[8,i<6?i:i+1]=b;else m[i==8?7:14-i,8]=b;
   if(i<8)m[N-1-i,8]=b;else m[8,N-15+i]=b;
  }
  m[8,N-8]=true;k=0;bool up=true;
  for(int x=N-1;x>0;x-=2){if(x==6)x--;for(int i=0;i<N;i++){int y=up?N-1-i:i;for(int j=x;j>=x-1;j--)if(!m[j,y].HasValue)m[j,y]=(bits[k++]!=0)^((j+y)%2==0);}up=!up;}
  if(k!=bits.Count)throw new InvalidOperationException();
  int w=(N+8)*4;var pixels=new byte[w*w];
  for(int i=0;i<w;i++)for(int j=0;j<w;j++){int x=i/4-4,y=j/4-4;pixels[j*w+i]=(byte)(x>=0&&y>=0&&x<N&&y<N&&m[x,y]==true?0:255);}
  var bmp=BitmapSource.Create(w,w,96,96,PixelFormats.Gray8,null,pixels,w);bmp.Freeze();Array.Clear(pixels,0,pixels.Length);return bmp;
 }
}
