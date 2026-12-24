// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
// Original neutral geometric placeholders for the source preview. No third-party artwork.
static class GeneratePlaceholderAssets{
 static void SavePng(Bitmap image,string path){using(var f=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None))image.Save(f,ImageFormat.Png);}
 static void Mark(string path,bool alt){
  using(var b=new Bitmap(512,512,PixelFormat.Format32bppArgb))using(var g=Graphics.FromImage(b)){
   g.Clear(Color.Transparent);g.SmoothingMode=SmoothingMode.AntiAlias;
   using(var shadow=new SolidBrush(Color.FromArgb(220,34,37,48)))g.FillEllipse(shadow,48,48,416,416);
   using(var a=new SolidBrush(Color.FromArgb(255,244,117,185)))g.FillEllipse(a,110,110,292,292);
   using(var c=new SolidBrush(Color.FromArgb(255,105,234,184)))g.FillPolygon(c,alt?new[]{new Point(224,150),new Point(354,256),new Point(224,362),new Point(158,256)}:new[]{new Point(256,126),new Point(386,256),new Point(256,386),new Point(126,256)});
   SavePng(b,path);
  }
 }
 static void Wallpaper(string path,Color left,Color right){
  using(var b=new Bitmap(1280,720,PixelFormat.Format24bppRgb))using(var g=Graphics.FromImage(b))using(var grad=new LinearGradientBrush(new Rectangle(0,0,b.Width,b.Height),left,right,30f)){
   g.FillRectangle(grad,0,0,b.Width,b.Height);g.SmoothingMode=SmoothingMode.AntiAlias;
   using(var p=new Pen(Color.FromArgb(48,255,255,255),3))for(int i=0;i<5;i++)g.DrawEllipse(p,680+40*i,-150+20*i,800-75*i,800-75*i);
   using(var s=new SolidBrush(Color.FromArgb(56,255,255,255)))g.FillEllipse(s,180,180,170,170);
   SavePng(b,path);
  }
 }
 static void Icon(string path){
  // Conventional 32x32 uncompressed 32-bit ICO/DIB, opaque pixels, no external art.
  const int w=32,h=32,mask=4*h,bytes=40+4*w*h+mask;
  using(var f=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None))using(var writer=new BinaryWriter(f)){
   writer.Write((ushort)0);writer.Write((ushort)1);writer.Write((ushort)1);writer.Write((byte)w);writer.Write((byte)h);writer.Write((byte)0);writer.Write((byte)0);writer.Write((ushort)1);writer.Write((ushort)32);writer.Write((uint)bytes);writer.Write((uint)22);
   writer.Write((uint)40);writer.Write(w);writer.Write(h*2);writer.Write((ushort)1);writer.Write((ushort)32);writer.Write((uint)0);writer.Write((uint)(4*w*h+mask));writer.Write(0);writer.Write(0);writer.Write((uint)0);writer.Write((uint)0);
   for(int y=0;y<h;y++)for(int x=0;x<w;x++){
    int d=Math.Abs(2*x-31)+Math.Abs(2*y-31);Color c=d<19?Color.FromArgb(105,234,184):d<29?Color.FromArgb(244,117,185):Color.FromArgb(34,37,48);
    writer.Write(c.B);writer.Write(c.G);writer.Write(c.R);writer.Write((byte)255);
   }
   writer.Write(new byte[mask]);
  }
 }
 static int Main(string[] args){
  if(args.Length!=1)return 2;string root=Path.GetFullPath(args[0]);if(!Directory.Exists(root)||!Directory.Exists(Path.Combine(root,"Originals")))return 2;
  Mark(Path.Combine(root,"canonical-base.png"),false);Mark(Path.Combine(root,"Aki_shrug_v2.png"),true);
  Wallpaper(Path.Combine(root,"Originals","LUMAKI-Spring.png"),Color.FromArgb(31,67,65),Color.FromArgb(87,112,96));
  Wallpaper(Path.Combine(root,"Originals","LUMAKI-Summer.png"),Color.FromArgb(42,57,79),Color.FromArgb(115,89,79));
  Wallpaper(Path.Combine(root,"Originals","LUMAKI-Autumn.png"),Color.FromArgb(46,37,55),Color.FromArgb(118,72,78));
  Wallpaper(Path.Combine(root,"Originals","LUMAKI-Winter.png"),Color.FromArgb(27,39,58),Color.FromArgb(91,106,131));
  Icon(Path.Combine(root,"LUMAKI.ico"));return 0;
 }
}