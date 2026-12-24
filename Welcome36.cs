// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Threading.Tasks;
partial class Browser {
 bool created36,check36;
 int shown36;
 string Flag36 {get{return Path.Combine(folder,"welcome36.done");}}
 bool First36(){
  if(priv||initial!=null||launch34!=null||test&&!check36||secondary&&!created36)return false;
  if(File.Exists(Flag36))return false;
  if(created36||Fresh21(folder))return true;
  try{return Directory.Exists(Path.Combine(folder,"PrivateRuntime"))&&Directory.EnumerateFileSystemEntries(folder).All(p=>Path.GetFileName(p)=="PrivateRuntime");}catch{return false;}
 }
 void Intro36(){
  if(priv||!w.IsVisible)return;
  Window card;
  using(var s=Resource("Welcome36.xaml"))card=(Window)XamlReader.Load(s);
  card.Owner=w;
  double scale=Math.Min(1,Math.Min((SystemParameters.WorkArea.Width-18)/980,(SystemParameters.WorkArea.Height-18)/566));
  card.Width=980*scale;card.Height=566*scale;
  ((ImageBrush)card.FindName("Spring")).ImageSource=Picture28("LUMAKI-Spring.png",900,0);
  var startNow=(Button)card.FindName("StartNow");var design=(Button)card.FindName("Design");
  bool customize=false;
  design.Click+=delegate{customize=true;card.Close();};
  startNow.Click+=delegate{card.Close();};
  card.PreviewKeyDown+=(s,e)=>{if(e.Key==Key.Escape){e.Handled=true;card.Close();}};
  card.MouseLeftButtonDown+=(s,e)=>{if(e.ButtonState==MouseButtonState.Pressed)card.DragMove();};
  card.ContentRendered+=delegate{startNow.Focus();if(check36)Inspect36(card,startNow,design);};
  shown36++;card.ShowDialog();
  if(fresh21){
   try{if(!File.Exists(Flag36)&&PlainFile16(Flag36))Write16(Flag36,"done");}catch(IOException){}catch(UnauthorizedAccessException){}
   fresh21=false;
  }
  if(!w.IsVisible)return;
  if(customize){section10=0;ShowLook10(true);}
  else if(!prefs&&current!=null&&current.Home)query.Focus();
 }
 void Assert36(bool ok,string msg){
  File.AppendAllText("result36.txt",(ok?"PASS ":"FAIL ")+msg+Environment.NewLine);
  if(!ok)throw new Exception(msg);
 }
 async void Inspect36(Window card,Button a,Button b){
  try{
   await Task.Delay(180);
   Assert36(a.IsKeyboardFocused&&a.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next))&&b.IsKeyboardFocused,"Tab cycle to customize");
   Assert36(b.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next))&&a.IsKeyboardFocused,"Tab cycle to start");
   Assert36(((ImageBrush)card.FindName("Spring")).ImageSource!=null,"embedded illustration");
   if(!restart7){
    foreach(double scale in new double[]{1.0,0.72}){
     card.Width=980*scale;card.Height=566*scale;card.UpdateLayout();await Task.Delay(180);
     double dpi=scale==1?96:120;
     var bmp=new RenderTargetBitmap((int)Math.Ceiling(card.ActualWidth*dpi/96),(int)Math.Ceiling(card.ActualHeight*dpi/96),dpi,dpi,PixelFormats.Pbgra32);
     bmp.Render((Visual)card.Content);
     var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bmp));
     using(var f=File.Create(scale==1?"Welcome36.png":"Compact36.png"))png.Save(f);
    }
   }
   (restart7?b:a).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  }catch(Exception ex){File.AppendAllText("result36.txt","FAIL "+ex);card.Close();}
 }
 async void Verify36(object sender,EventArgs args){
  w.ContentRendered-=Verify36;
  try{
   await Task.Delay(200);
   Assert36(shown36==(restart7?0:1)&&File.Exists(Flag36)&&!Showing10,"first run or restart");
   Assert36(current.Home&&Core(current)==null,"new tab offline");
   var inc=new Browser{priv=true,created36=true,test=true,check36=true,folder=folder};
   Assert36(!inc.First36(),"private gate");
   if(restart7){
    var secret=NewWindow(true);
    try{await Task.Delay(160);Assert36(secret.shown36==0&&secret.priv&&!secret.fresh21,"private window skipped");}finally{secret.w.Close();}
    Preferences(0);
    var open=Get<StackPanel>("Cards").Children.OfType<Border>().Select(x=>x.Child).OfType<DockPanel>().SelectMany(d=>d.Children.OfType<Button>()).Single(z=>Equals(z.Tag,"Знакомство с LUMAKI"));
    open.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    Assert36(Showing10&&!prefs&&shown36==1,"manual reopen and live appearance");}
   File.AppendAllText("result36.txt","DONE\n");
  }catch(Exception ex){File.AppendAllText("result36.txt","FAIL "+ex);}
  finally{w.Close();}
 }
}
