// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Threading.Tasks;
partial class Browser{
 Button Find30(string tag){return Items.Children.OfType<Panel>().SelectMany(p=>p.Children.OfType<Button>()).Concat(Items.Children.OfType<Button>()).First(b=>Equals(b.Tag,tag));}
 void Use30(string key){var b=Find30(key);if(!b.IsEnabled)throw new Exception("unavailable "+key);b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
 async Task Test30(string site){
  w.Width=745;w.Height=650;await Idle29();
  var initial=saved30.Encode();
  MainMenu();await Idle29();
  commands.Children.OfType<Button>().Single(x=>Equals(x.Tag,"Настроить панели")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  await Idle29();OK7(panel==31&&draft30!=null,"30 menu");
  Use30("size1");Use30("toggle3");Use30("6move-1");await Idle29();
  OK7(Find30("6move-1").Focusable&&Find30("6move-1").MoveFocus(new TraversalRequest(FocusNavigationDirection.Next)),"30 keyboard next");OK7(!B("Home").IsVisible&&TabHeight30==26&&B("Back").Height==27&&B("Shield").IsVisible&&B("Menu").IsVisible&&address.ActualWidth>70,"30 narrow compact toolbar");
  OK7(draft30.order[5]==6&&B("Downloads").TranslatePoint(new Point(),w).X<B("Star").TranslatePoint(new Point(),w).X,"30 reorder");
  await Shot("Toolbar30");Use30("zone1");Use30("toggle9");Use30("7move1");await Idle29();
  OK7(!B("Transfers").IsVisible&&B("Favorites").TranslatePoint(new Point(),w).Y>B("Journal").TranslatePoint(new Point(),w).Y,"30 rail");
  await Shot("Rail30");
  OK7(Keys(Key.Escape,0)&&draft30==null&&initial==saved30.Encode()&&B("Home").Visibility==Visibility.Visible,"30 rollback");
  ShowPanel(31);Use30("size2");Use30("toggle9");Use30("reset");OK7(draft30.hidden[9],"30 confirm first");Use30("reset");OK7(!draft30.hidden[9],"30 confirmed");
  Use30("preview");Use30("size2");Use30("toggle9");OK7(Commit30()&&File.ReadAllText(path30)==saved30.Encode(),"30 persisted");
  OK7(Layout30.Parse("0|1|-1,2,3,4,5,6,7,8,9,10,11,12,13,14")==null&&Layout30.Parse("bad")==null,"30 invalid layout denied");
  var reopened=NewWindow(false);try{await reopened.Idle29();OK7(reopened.saved30.Encode()==saved30.Encode()&&reopened.TabHeight30==30,"30 reload");}finally{reopened.w.Close();}
  var other=SwitchProfile("Layout30",true);try{await other.Idle29();OK7(other.folder!=folder&&!other.saved30.previews&&!other.saved30.hidden[9],"30 profile separation");}finally{other.w.Close();}
  var p=NewWindow(true);try{await p.Idle29();p.ShowPanel(31);p.Use30("size1");OK7(p.Commit30()&&!p.saved30.previews&&!await p.Snap30(p.current)&&File.ReadAllText(path30)==saved30.Encode(),"30 private no write");}finally{p.w.Close();}
  w.Width=1220;await Idle29();
  var a=current;var ca=await Visit(site);await Task.Delay(490);
  OK7(await Snap30(a)&&thumbs30[a].PixelWidth==220&&a.Label.ToolTip is ShotTip30,"30 native preview");
  var tip=(ShotTip30)a.Label.ToolTip;tip.PlacementTarget=a.Label;tip.IsOpen=true;await Task.Delay(300);var sample=thumbs30[a];using(var f=File.Create("Preview30.png")){var encoder=new System.Windows.Media.Imaging.PngBitmapEncoder();encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(sample));encoder.Save(f);}tip.IsOpen=false;
  NewTab();var b=current;await Visit(site+"?pair");await Idle29();
  OK7(!await Snap30(a)&&thumbs30.Count==1&&Start17(a),"30 no background capture and split");await Task.Delay(320);
  ShowPanel(31);Use30("size1");await Idle29();OK7(Core(a)==ca&&current==b&&ca.Source==site&&B("Menu").IsVisible,"30 two pages intact");
  ShowPanel(-1);End17();Select(a);await Visit(site+"?next");await Task.Delay(360);
  OK7(thumbs30.Count==0,"30 navigation clears");OK7(await Snap30(a),"30 recapture");Close(a);OK7(thumbs30.Count==0&&recent30.Count==0,"30 close clears");
  ShowPanel(31);Use30("reset");Use30("reset");OK7(Commit30()&&saved30.Encode()==initial,"30 restore defaults");
 }
}
