using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Threading;
using System.Windows.Forms;

static class Theme {
 public static Color Bg=Color.FromArgb(14,17,22), Side=Color.FromArgb(20,24,30), Panel=Color.FromArgb(26,31,38),
 Card=Color.FromArgb(33,39,47), Line=Color.FromArgb(57,68,79), Text=Color.FromArgb(240,244,248),
 Muted=Color.FromArgb(163,177,190), Accent=Color.FromArgb(130,209,226), Hover=Color.FromArgb(46,57,68);
 public static Font Font(float size,FontStyle style=FontStyle.Regular){return new Font("Segoe UI",size,style);}
 public static GraphicsPath Round(Rectangle r,int rad){
  int d=rad*2;var p=new GraphicsPath();
  p.AddArc(r.X,r.Y,d,d,180,90);p.AddArc(r.Right-d,r.Y,d,d,270,90);
  p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.X,r.Bottom-d,d,d,90,90);p.CloseFigure();return p;
 }
}
class FlatButton : Button {
 bool hot;
 public bool Active,LeftAlign;
 public FlatButton(string text){Text=text;Font=Theme.Font(9);ForeColor=Theme.Text;BackColor=Theme.Card;FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;Cursor=Cursors.Hand;SetStyle(ControlStyles.OptimizedDoubleBuffer|ControlStyles.UserPaint,true);}
 protected override void OnMouseEnter(EventArgs e){hot=true;Invalidate();base.OnMouseEnter(e);}
 protected override void OnMouseLeave(EventArgs e){hot=false;Invalidate();base.OnMouseLeave(e);}
 protected override void OnPaint(PaintEventArgs e){
  var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.Clear(Parent==null?Theme.Panel:Parent.BackColor);
  if(Width<10||Height<10)return;
  var r=new Rectangle(1,1,Width-3,Height-3);
  using(var p=Theme.Round(r,6)){
   using(var b=new SolidBrush(Active?Color.FromArgb(49,57,64):hot?Theme.Hover:Theme.Card))g.FillPath(b,p);
   using(var pen=new Pen(Active?Theme.Accent:Theme.Line))g.DrawPath(pen,p);
  }
  TextRenderer.DrawText(g,Text,Font,ClientRectangle,Enabled?ForeColor:Theme.Muted,(LeftAlign?TextFormatFlags.Left:TextFormatFlags.HorizontalCenter)|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.SingleLine);
 }
}
class FilterBox : FlatButton {
 string[] choices=new string[0];int index;
 public event EventHandler SelectedIndexChanged;
 public FilterBox():base(""){Click+=(s,e)=>ShowChoices();Height=30;}
 public object SelectedItem{get{return index>=0&&index<choices.Length?choices[index]:null;}}
 public int SelectedIndex{
  get{return index;}
  set{if(value<0||value>=choices.Length||value==index)return;index=value;Text=choices[index];Invalidate();if(SelectedIndexChanged!=null)SelectedIndexChanged(this,EventArgs.Empty);}
 }
 public void SetChoices(string[] values){choices=values;index=0;Text=values.Length>0?values[0]:"";}
 void ShowChoices(){
  var menu=new ContextMenuStrip{BackColor=Theme.Card,ForeColor=Theme.Text,ShowImageMargin=false,Renderer=new ToolStripProfessionalRenderer(new DarkMenuColors())};
  for(int i=0;i<choices.Length;i++){int n=i;var item=menu.Items.Add(choices[i]);item.Click+=(s,e)=>SelectedIndex=n;}
  menu.Closed+=(s,e)=>menu.Dispose();menu.Show(this,new Point(0,Height));
 }
 protected override void OnPaint(PaintEventArgs e){
  base.OnPaint(e);if(Width<30)return;
  int x=Width-15,y=Height/2;
  using(var b=new SolidBrush(Theme.Muted))e.Graphics.FillPolygon(b,new[]{new Point(x-4,y-2),new Point(x+4,y-2),new Point(x,y+3)});
 }
}
class DarkMenuColors : ProfessionalColorTable {
 public override Color ToolStripDropDownBackground{get{return Theme.Card;}}
 public override Color ImageMarginGradientBegin{get{return Theme.Card;}}
 public override Color ImageMarginGradientMiddle{get{return Theme.Card;}}
 public override Color ImageMarginGradientEnd{get{return Theme.Card;}}
 public override Color MenuItemSelected{get{return Theme.Hover;}}
 public override Color MenuItemBorder{get{return Theme.Line;}}
 public override Color MenuBorder{get{return Theme.Line;}}
}
class ScrollRail : Control {
 public int Offset,Maximum,Page=1;
 public event EventHandler ScrollChanged;
 bool dragging;int start,original;
 public ScrollRail(){Width=12;BackColor=Theme.Bg;Cursor=Cursors.Hand;SetStyle(ControlStyles.OptimizedDoubleBuffer|ControlStyles.UserPaint,true);}
 Rectangle Thumb{
  get{int h=Math.Max(28,(int)(Height*(double)Page/Math.Max(Page,Maximum+Page)));h=Math.Min(Height,h);
   int y=Maximum==0?0:(int)((Height-h)*(double)Offset/Maximum);return new Rectangle(3,y,6,h);}
 }
 protected override void OnPaint(PaintEventArgs e){
  e.Graphics.Clear(Theme.Bg);if(Maximum<=0||Height<1)return;
  var r=Thumb;if(r.Height<7)return;
  e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
  using(var p=Theme.Round(r,3))using(var b=new SolidBrush(dragging?Theme.Accent:Theme.Line))e.Graphics.FillPath(b,p);
 }
 void MoveTo(int n){int next=Math.Max(0,Math.Min(Maximum,n));if(next==Offset)return;Offset=next;Invalidate();if(ScrollChanged!=null)ScrollChanged(this,EventArgs.Empty);}
 protected override void OnMouseDown(MouseEventArgs e){
  base.OnMouseDown(e);if(Maximum<=0)return;
  if(!Thumb.Contains(e.Location)){MoveTo(Offset+(e.Y<Thumb.Top?-Page:Page));return;}
  dragging=true;start=e.Y;original=Offset;Capture=true;Invalidate();
 }
 protected override void OnMouseMove(MouseEventArgs e){
  base.OnMouseMove(e);if(dragging){int span=Height-Thumb.Height;if(span>0)MoveTo(original+(int)((e.Y-start)*(double)Maximum/span));}
 }
 protected override void OnMouseUp(MouseEventArgs e){base.OnMouseUp(e);dragging=false;Capture=false;Invalidate();}
 public void Wheel(int delta){MoveTo(Offset-delta/120*90);}
}
class ScrollViewport : Panel {
 readonly FlowLayoutPanel content;readonly ScrollRail rail=new ScrollRail();bool laying;
 public ScrollViewport(FlowLayoutPanel inner){
  content=inner;content.Dock=DockStyle.None;content.AutoScroll=false;Controls.Add(content);Controls.Add(rail);
  rail.Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Right;
  rail.ScrollChanged+=(s,e)=>{content.Top=-rail.Offset;};
  MouseWheel+=(s,e)=>rail.Wheel(e.Delta);Watch(content);
 }
 void Watch(Control c){
  c.MouseWheel+=(s,e)=>rail.Wheel(e.Delta);
  c.ControlAdded+=(s,e)=>Watch(e.Control);
  foreach(Control child in c.Controls)Watch(child);
 }
 protected override void OnLayout(LayoutEventArgs e){base.OnLayout(e);UpdateContent();}
 public void UpdateContent(){
  if(laying||content==null||ClientSize.Width<20)return;laying=true;
  try{
   int w=ClientSize.Width-12,h=ClientSize.Height;
   rail.Bounds=new Rectangle(w,0,12,h);
   content.SetBounds(0,-rail.Offset,w,Math.Max(1,h));content.PerformLayout();
   int bottom=content.Padding.Bottom;
   foreach(Control c in content.Controls)bottom=Math.Max(bottom,c.Bottom+c.Margin.Bottom+content.Padding.Bottom);
   rail.Page=Math.Max(1,h);rail.Maximum=Math.Max(0,bottom-h);rail.Offset=Math.Min(rail.Offset,rail.Maximum);
   content.SetBounds(0,-rail.Offset,w,Math.Max(h,bottom));rail.Invalidate();
  }finally{laying=false;}
 }
}
class GameTile : Control {
 public Entry Game;public Image Art;public bool Selected,Hot;
 public event EventHandler SelectedGame,Play,Star;
 public ContextMenuStrip Menu;
 public GameTile(Entry gm,Image art){
  Game=gm;Art=art;Margin=new Padding(7);Cursor=Cursors.Hand;TabStop=true;AccessibleName=gm.Name;
  SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.Selectable,true);
 }
 protected override void OnMouseEnter(EventArgs e){Hot=true;Invalidate();base.OnMouseEnter(e);}
 protected override void OnMouseLeave(EventArgs e){Hot=false;Invalidate();base.OnMouseLeave(e);}
 protected override void OnMouseClick(MouseEventArgs e){
  base.OnMouseClick(e);
  if(e.Button==MouseButtons.Right){if(SelectedGame!=null)SelectedGame(this,EventArgs.Empty);if(Menu!=null)Menu.Show(this,e.Location);return;}
  if(e.Button!=MouseButtons.Left)return;
  if(e.X>Width-37&&e.Y<37){if(Star!=null)Star(this,EventArgs.Empty);return;}
  if(e.X>Width-42&&e.Y>Height-42){if(Play!=null)Play(this,EventArgs.Empty);return;}
  if(SelectedGame!=null)SelectedGame(this,EventArgs.Empty);
 }
 protected override void OnMouseDoubleClick(MouseEventArgs e){base.OnMouseDoubleClick(e);if(e.Button==MouseButtons.Left&&e.X<Width-37&&e.Y<Height-42&&Play!=null)Play(this,EventArgs.Empty);}
 protected override void OnKeyDown(KeyEventArgs e){if(e.KeyCode==Keys.Enter&&Play!=null){Play(this,EventArgs.Empty);e.Handled=true;}base.OnKeyDown(e);}
 protected override void OnPaint(PaintEventArgs e){
  var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.Clear(Theme.Bg);
  if(Width<24||Height<60)return;
  var r=new Rectangle(1,1,Width-3,Height-3);
  using(var shape=Theme.Round(r,9)){
   var state=g.Save();g.SetClip(shape);
   using(var b=new SolidBrush(Theme.Card))g.FillRectangle(b,r);
   var art=new Rectangle(1,1,Width-3,Height-43);
   if(Art!=null){
    float scale=Math.Max((float)art.Width/Art.Width,(float)art.Height/Art.Height);
    int w=(int)(Art.Width*scale),h=(int)(Art.Height*scale);
    var clip=g.Save();g.SetClip(art,CombineMode.Intersect);
    g.DrawImage(Art,art.X+(art.Width-w)/2,art.Y+(art.Height-h)/2,w,h);g.Restore(clip);
   }else{
    using(var b=new LinearGradientBrush(art,Color.FromArgb(64,68,74),Color.FromArgb(24,25,29),LinearGradientMode.ForwardDiagonal))g.FillRectangle(b,art);
    using(var f=Theme.Font(36,FontStyle.Bold))TextRenderer.DrawText(g,Game.Name.Length>0?Game.Name.Substring(0,1).ToUpperInvariant():"?",f,art,Theme.Muted,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
   }
   using(var b=new SolidBrush(Theme.Card))g.FillRectangle(b,0,art.Bottom,Width,44);
   using(var f=Theme.Font(9,FontStyle.Bold))TextRenderer.DrawText(g,Game.Name,f,new Rectangle(8,art.Bottom+1,Width-49,40),Theme.Text,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.SingleLine);
   using(var f=Theme.Font(11,FontStyle.Bold))TextRenderer.DrawText(g,"▶",f,new Rectangle(Width-36,art.Bottom+3,30,36),Theme.Accent,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
   if(Game.Favorite||Hot){
    using(var b=new SolidBrush(Color.FromArgb(210,20,20,23)))g.FillEllipse(b,Width-35,5,29,29);
    using(var f=new Font("Segoe UI Symbol",13))TextRenderer.DrawText(g,Game.Favorite?"★":"☆",f,new Rectangle(Width-35,5,29,29),Game.Favorite?Color.FromArgb(244,202,113):Theme.Text,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
   }
   g.Restore(state);
   using(var pen=new Pen(Selected?Theme.Accent:Hot?Theme.Muted:Theme.Line,Selected?2:1))g.DrawPath(pen,shape);
  }
 }
}
class Menu : Form {
 Library lib;Entry selected;string category="Tümü";bool busy,closing,fullscreen;
 FormBorderStyle oldBorder;FormWindowState oldState;Rectangle oldBounds;
 readonly FlowLayoutPanel grid=new FlowLayoutPanel(),nav=new FlowLayoutPanel(),actions=new FlowLayoutPanel();
 ScrollViewport gridView,navView;
 readonly TextBox search=new TextBox();readonly FilterBox source=new FilterBox(),sort=new FilterBox(),extra=new FilterBox();
 readonly Label status=new Label(),heading=new Label(),sub=new Label();
 readonly System.Windows.Forms.Timer syncTimer=new System.Windows.Forms.Timer(),resizeTimer=new System.Windows.Forms.Timer();
 readonly Dictionary<string,FlatButton> navButtons=new Dictionary<string,FlatButton>();
 DateTime retry=DateTime.MinValue,lastPlay=DateTime.MinValue;
 bool scanning;
 public Menu(){
  lib=Data.Load();Text="Oyunlar Menüsü";BackColor=Theme.Bg;ForeColor=Theme.Text;
  Size=new Size(1280,820);MinimumSize=new Size(930,540);StartPosition=FormStartPosition.CenterScreen;AutoScaleMode=AutoScaleMode.Dpi;KeyPreview=true;
  var top=new Panel{Dock=DockStyle.Top,Height=83,BackColor=Theme.Panel};
  heading.Text="OYUNLAR MENÜSÜ";heading.Font=Theme.Font(21,FontStyle.Bold);heading.ForeColor=Theme.Text;heading.AutoSize=true;heading.Location=new Point(20,7);
  sub.Text="Kişisel oyun kütüphanesi";sub.Font=Theme.Font(10);sub.ForeColor=Theme.Muted;sub.AutoSize=true;sub.Location=new Point(23,49);
  top.Controls.Add(heading);top.Controls.Add(sub);
  var searchPanel=new FlowLayoutPanel{Dock=DockStyle.Right,Width=273,Padding=new Padding(0,25,15,0),BackColor=Theme.Panel,WrapContents=false};
  searchPanel.Controls.Add(new Label{Text="Ara",ForeColor=Theme.Muted,AutoSize=true,Margin=new Padding(0,6,6,0),Font=Theme.Font(10)});
  search.Width=218;search.BackColor=Theme.Card;search.ForeColor=Theme.Text;search.BorderStyle=BorderStyle.FixedSingle;search.Font=Theme.Font(11);searchPanel.Controls.Add(search);top.Controls.Add(searchPanel);
  actions.Dock=DockStyle.Top;actions.Height=86;actions.Padding=new Padding(14,8,10,5);actions.BackColor=Theme.Side;actions.WrapContents=true;actions.AutoScroll=true;
  actions.Height=91;actions.WrapContents=false;actions.FlowDirection=FlowDirection.TopDown;actions.AutoScroll=true;
  var toolsRow=new FlowLayoutPanel{Size=new Size(925,35),Margin=new Padding(0,0,0,3),BackColor=Theme.Side,WrapContents=false};
  var socialRow=new FlowLayoutPanel{Size=new Size(840,35),Margin=new Padding(0),BackColor=Theme.Side,WrapContents=false};
  actions.Controls.Add(toolsRow);actions.Controls.Add(socialRow);
  FlowLayoutPanel row=toolsRow;
  Action<string,int,Action> add=(text,w,fn)=>{var b=new FlatButton(text){Size=new Size(w,31),Margin=new Padding(4,1,4,1)};b.Click+=(s,e)=>fn();row.Controls.Add(b);};
  add("▶ Oyna",77,()=>WithGame(Play));
  add("Oyun ekle",94,AddGame);
  add("Kapak değiştir",111,()=>WithGame(ChangeCover));
  add("Kapak bul",83,()=>WithGame(FindCover));
  add("Türleri düzenle",112,()=>WithGame(EditTags));
  add("Menüden kaldır",121,()=>WithGame(RemoveGame));
  add("Yenile",70,()=>RefreshLibrary(true));
  add("Rastgele",80,()=>{var choices=lib.Games.Where(g=>!g.Hidden&&Match(g)).ToList();if(choices.Count>0){selected=choices[new Random().Next(choices.Count)];Render();status.Text="Rastgele seçildi: "+selected.Name;}else status.Text="Bu filtrede oyun yok.";});
  add("Ayarlar",71,Settings);
  row=socialRow;
  add("Steam arkadaşları",139,()=>Open("steam://open/friends"));
  add("Epic arkadaşları",133,OpenEpicFriends);
  add("Steam",70,()=>Open("steam://open/games"));
  add("Epic",65,OpenEpic);
  add("Klasör",65,()=>Open(Data.Root));
  add("Oyun konumu",108,()=>WithGame(OpenLocation));
  add("Bağlantı seç",100,()=>WithGame(LinkGame));
  var side=new Panel{Dock=DockStyle.Left,Width=200,BackColor=Theme.Side,Padding=new Padding(10,12,8,8)};
  nav.FlowDirection=FlowDirection.TopDown;nav.WrapContents=false;nav.BackColor=Theme.Side;
  navView=new ScrollViewport(nav){Dock=DockStyle.Fill,BackColor=Theme.Side};side.Controls.Add(navView);
  nav.Controls.Add(new Label{Text="KÜTÜPHANE",Font=Theme.Font(9,FontStyle.Bold),ForeColor=Theme.Muted,AutoSize=true,Margin=new Padding(7,5,0,7)});
  foreach(string cat in new[]{"Tümü","Favoriler","Son oynananlar","Gizlenenler"})NavButton(cat);
  nav.Controls.Add(new Label{Text="OYUN TÜRLERİ",Font=Theme.Font(9,FontStyle.Bold),ForeColor=Theme.Muted,AutoSize=true,Margin=new Padding(7,14,0,7)});
  foreach(string cat in Data.Tags)NavButton(cat);
  var main=new Panel{Dock=DockStyle.Fill,BackColor=Theme.Bg};
  var filters=new FlowLayoutPanel{Dock=DockStyle.Top,Height=47,Padding=new Padding(16,8,0,0),BackColor=Theme.Bg,WrapContents=false};
  filters.Controls.Add(new Label{Text="Kaynak",ForeColor=Theme.Muted,AutoSize=true,Margin=new Padding(0,5,4,0)});
  StyleCombo(source,new[]{"Tümü","Steam","Epic","Riot","Diğer"},110);filters.Controls.Add(source);
  filters.Controls.Add(new Label{Text="Sırala",ForeColor=Theme.Muted,AutoSize=true,Margin=new Padding(14,5,4,0)});
  StyleCombo(sort,new[]{"Ada göre","Son oynanan","Favoriler önce","Eklenme sırası"},150);filters.Controls.Add(sort);
  filters.Controls.Add(new Label{Text="Ek tür",ForeColor=Theme.Muted,AutoSize=true,Margin=new Padding(14,5,4,0)});
  StyleCombo(extra,(new[]{"Tümü"}).Concat(Data.Tags).ToArray(),120);filters.Controls.Add(extra);
  grid.WrapContents=true;grid.Padding=new Padding(12,7,10,10);grid.BackColor=Theme.Bg;
  gridView=new ScrollViewport(grid){Dock=DockStyle.Fill,BackColor=Theme.Bg};
  main.Controls.Add(gridView);main.Controls.Add(filters);
  var foot=new Panel{Dock=DockStyle.Bottom,Height=31,BackColor=Theme.Panel};
  status.Dock=DockStyle.Fill;status.Font=Theme.Font(9);status.ForeColor=Theme.Muted;status.TextAlign=ContentAlignment.MiddleLeft;status.Padding=new Padding(16,0,0,0);foot.Controls.Add(status);
  Controls.Add(main);Controls.Add(side);Controls.Add(foot);Controls.Add(actions);Controls.Add(top);
  search.TextChanged+=(s,e)=>Render();source.SelectedIndexChanged+=(s,e)=>Render();sort.SelectedIndexChanged+=(s,e)=>Render();extra.SelectedIndexChanged+=(s,e)=>Render();
  resizeTimer.Interval=160;resizeTimer.Tick+=(s,e)=>{resizeTimer.Stop();Render();};
  gridView.Resize+=(s,e)=>{resizeTimer.Stop();resizeTimer.Start();};
  syncTimer.Interval=180000;syncTimer.Tick+=(s,e)=>{if(lib.AutoSync)RefreshLibrary(false);};
  KeyDown+=(s,e)=>{if(e.Control&&e.KeyCode==Keys.F){search.Focus();e.SuppressKeyPress=true;}else if(e.KeyCode==Keys.F5){RefreshLibrary(true);e.SuppressKeyPress=true;}else if(e.KeyCode==Keys.F11){Full();e.SuppressKeyPress=true;}else if(e.KeyCode==Keys.Escape&&fullscreen){Full();e.SuppressKeyPress=true;}};
  Shown+=(s,e)=>{
   if(Environment.GetCommandLineArgs().Contains("--preview"))return;
   WindowState=FormWindowState.Maximized;
   if(Data.LoadNotice!="")MessageBox.Show(this,Data.LoadNotice,"Kayıt kurtarma",MessageBoxButtons.OK,MessageBoxIcon.Information);
   if(!lib.SetupComplete||lib.Revision<1){
    var answer=MessageBox.Show(this,"Kapak ve tür bilgilerini almak için oyun adları veya Steam kimlikleri Steam mağazasına gönderilebilir. Çevrimiçi bilgiyi açmak ister misin? Ayarlardan değiştirebilirsin.","Çevrimiçi kapaklar",MessageBoxButtons.YesNo,MessageBoxIcon.Information);
    lib.OnlineMetadata=answer==DialogResult.Yes;lib.SetupComplete=true;lib.Revision=1;Save();
   }
   RefreshLibrary(false);syncTimer.Start();
  };
  FormClosing+=(s,e)=>{closing=true;syncTimer.Stop();Save();};
  Render();
 }
 void StyleCombo(FilterBox c,string[] options,int width){
  c.Width=width;c.Font=Theme.Font(9);c.SetChoices(options);
 }
 void NavButton(string cat){
  var b=new FlatButton(cat){Width=151,Height=29,Margin=new Padding(3,2,3,2),LeftAlign=true,Active=cat==category};
  b.Click+=(s,e)=>{category=cat;foreach(var kv in navButtons){kv.Value.Active=kv.Key==cat;kv.Value.Invalidate();}selected=null;Render();};
  navButtons[cat]=b;nav.Controls.Add(b);
 }
 public void PreviewMode(string mode){
  if(mode=="co-op"||mode=="Favoriler"){
   category=mode=="co-op"?"Co-op":"Favoriler";
   foreach(var kv in navButtons){kv.Value.Active=kv.Key==category;kv.Value.Invalidate();}
  }else if(mode=="Steam")source.SelectedIndex=1;
  else if(mode=="kapak")selected=lib.Games.FirstOrDefault();
  Render();
 }
 bool Match(Entry g){
  if(category=="Gizlenenler"){if(!g.Hidden)return false;}else if(g.Hidden)return false;
  if(category=="Favoriler"&&!g.Favorite)return false;
  if(category=="Son oynananlar"&&g.Played==0)return false;
  if(Data.Tags.Contains(category)&&!(g.Tags??new List<string>()).Contains(category))return false;
  if(source.SelectedItem!=null&&source.Text!="Tümü"&&g.Source!=source.Text)return false;
  if(extra.SelectedItem!=null&&extra.Text!="Tümü"&&!(g.Tags??new List<string>()).Contains(extra.Text))return false;
  return g.Name.IndexOf(search.Text.Trim(),StringComparison.CurrentCultureIgnoreCase)>=0;
 }
 readonly Dictionary<Entry,Image> images=new Dictionary<Entry,Image>();
 Image Art(Entry gm){
  if(images.ContainsKey(gm))return images[gm];Image im=null;
  try{string path=Data.Full(gm.Cover);if(File.Exists(path))using(var src=Image.FromFile(path))im=new Bitmap(src);}catch{}
  images[gm]=im;return im;
 }
 void Render(){
  if(lib==null||grid.IsDisposed)return;
  var list=lib.Games.Where(Match).ToList();
  if(sort.Text=="Son oynanan")list=list.OrderByDescending(g=>g.Played).ThenBy(g=>g.Name).ToList();
  else if(sort.Text=="Favoriler önce")list=list.OrderByDescending(g=>g.Favorite).ThenBy(g=>g.Name).ToList();
  else if(sort.Text!="Eklenme sırası")list=list.OrderBy(g=>g.Name,StringComparer.CurrentCultureIgnoreCase).ToList();
  if(selected!=null&&!list.Contains(selected))selected=null;
  int available=grid.ClientSize.Width-grid.Padding.Horizontal;
  int cols=Math.Min(8,Math.Max(2,available/168));int w=Math.Min(300,Math.Max(105,(available-cols*14)/cols));
  grid.SuspendLayout();
  foreach(Control c in grid.Controls.Cast<Control>().ToArray()){var t=c as GameTile;if(t!=null&&t.Menu!=null)t.Menu.Dispose();c.Dispose();}
  grid.Controls.Clear();
  foreach(var gm in list){
   var t=new GameTile(gm,Art(gm)){Size=new Size(w,(int)(w*1.5)+42),Selected=gm==selected};
   t.SelectedGame+=(s,e)=>Select(((GameTile)s).Game);
   t.Play+=(s,e)=>Play(((GameTile)s).Game);
   t.Star+=(s,e)=>{var g=((GameTile)s).Game;g.Favorite=!g.Favorite;Save();Render();};
   var menu=new ContextMenuStrip{BackColor=Theme.Card,ForeColor=Theme.Text,ShowImageMargin=false,Renderer=new ToolStripProfessionalRenderer(new DarkMenuColors())};
   Action<string,Action> item=(name,fn)=>{var it=menu.Items.Add(name);it.Click+=(s,e)=>fn();};
   item("Oyna",()=>Play(gm));item("Favoriyi değiştir",()=>{gm.Favorite=!gm.Favorite;Save();Render();});
   item("Kapak değiştir",()=>ChangeCover(gm));item("Kapak bul",()=>FindCover(gm));item("Steam kapak numarası gir",()=>SetCoverId(gm));item("Türleri düzenle",()=>EditTags(gm));
   item("Bağlantıyı değiştir",()=>LinkGame(gm));item("Oyun konumunu aç",()=>OpenLocation(gm));
   item(gm.Hidden?"Geri getir":"Menüden kaldır",()=>RemoveGame(gm));
   t.Menu=menu;grid.Controls.Add(t);
  }
  grid.ResumeLayout();if(gridView!=null)gridView.UpdateContent();if(navView!=null)navView.UpdateContent();
  status.Text=category+"  •  "+list.Count+" oyun  |  Tek tık seçer, çift tık açar  |  Sağ tık: işlemler  |  F11: tam ekran";
 }
 void Select(Entry gm){selected=gm;foreach(Control c in grid.Controls){var t=c as GameTile;if(t!=null){t.Selected=t.Game==gm;t.Invalidate();}}status.Text="Seçili: "+gm.Name+"  |  "+String.Join(" · ",gm.Tags??new List<string>());}
 void WithGame(Action<Entry> action){
  if(selected!=null){action(selected);return;}
  using(var dlg=Dialog("Oyun seç",380,460)){
   var list=new ListBox{Dock=DockStyle.Fill,BackColor=Theme.Card,ForeColor=Theme.Text,Font=Theme.Font(11),IntegralHeight=false};
   var items=lib.Games.Where(g=>g.Hidden==(category=="Gizlenenler")).OrderBy(g=>g.Name).ToList();
   foreach(var g in items)list.Items.Add(g.Name);
   var ok=new FlatButton("Seç"){Dock=DockStyle.Bottom,Height=36};ok.Click+=(s,e)=>{if(list.SelectedIndex>=0)dlg.DialogResult=DialogResult.OK;};
   dlg.Controls.Add(list);dlg.Controls.Add(ok);if(items.Count>0)list.SelectedIndex=0;
   if(dlg.ShowDialog(this)==DialogResult.OK&&list.SelectedIndex>=0){selected=items[list.SelectedIndex];action(selected);}
  }
 }
 Form Dialog(string text,int w,int h){return new Form{Text=text,Size=new Size(w,h),StartPosition=FormStartPosition.CenterParent,BackColor=Theme.Panel,ForeColor=Theme.Text,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false};}
 void Save(){try{Data.Save(lib);}catch(Exception ex){MessageBox.Show(this,ex.Message,"Kayıt hatası");}}
 void Open(string p){try{Process.Start(new ProcessStartInfo(p){UseShellExecute=true});}catch(Exception ex){MessageBox.Show(this,ex.Message,"Açılamadı");}}
 void OpenEpic(){
  string desktop=Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
  string link=Path.Combine(desktop,"Epic Games Launcher.lnk");
  string exe=@"C:\Program Files (x86)\Epic Games\Launcher\Portal\Binaries\Win64\EpicGamesLauncher.exe";
  if(File.Exists(link))Open(link);else if(File.Exists(exe))Open(exe);else MessageBox.Show(this,"Epic Games başlatıcısı bulunamadı.");
 }
 void OpenEpicFriends(){OpenEpic();MessageBox.Show(this,"Epic Games açıldıktan sonra profil simgesinin yanındaki Sosyal paneli aç. Arkadaş listen orada.","Epic arkadaşları");}
 void OpenLocation(Entry g){
  if(!String.IsNullOrEmpty(g.InstallDir)&&Directory.Exists(g.InstallDir)){Open(g.InstallDir);return;}
  string p=Data.Full(g.Target);
  try{
   if(File.Exists(p)&&p.EndsWith(".lnk",StringComparison.OrdinalIgnoreCase)){
    var shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
    var shortcut=shell.GetType().InvokeMember("CreateShortcut",System.Reflection.BindingFlags.InvokeMethod,null,shell,new object[]{p});
    p=Convert.ToString(shortcut.GetType().InvokeMember("TargetPath",System.Reflection.BindingFlags.GetProperty,null,shortcut,null));
   }
   if(File.Exists(p))Open(Path.GetDirectoryName(p));else if(Directory.Exists(p))Open(p);else MessageBox.Show(this,"Bu oyun için yerel klasör yolu bulunamadı.");
  }catch{MessageBox.Show(this,"Oyun konumu açılamadı.");}
 }
 void Play(Entry g){
  if((DateTime.Now-lastPlay).TotalMilliseconds<900)return;lastPlay=DateTime.Now;
  if(String.IsNullOrWhiteSpace(g.Target)){LinkGame(g);return;}
  string p=Data.Full(g.Target);
  bool uri=g.Target.Contains("://");
  if(!uri&&!File.Exists(p)){if(MessageBox.Show(this,"Kısayol bulunamadı. Yeni bağlantı seçilsin mi?","Oyun",MessageBoxButtons.YesNo)==DialogResult.Yes)LinkGame(g);return;}
  try{Process.Start(new ProcessStartInfo(uri?g.Target:p){UseShellExecute=true});g.Played=DateTime.UtcNow.Ticks;Save();Select(g);}
  catch(Exception ex){MessageBox.Show(this,ex.Message,"Oyun açılamadı");}
 }
 void LinkGame(Entry g){
  using(var d=new OpenFileDialog()){d.Title=g.Name+" için kısayol seç";d.Filter="Oyunlar|*.exe;*.lnk;*.url";
   if(d.ShowDialog(this)==DialogResult.OK){g.Target=d.FileName;Save();Render();}}
 }
 void AddGame(){
  using(var d=new OpenFileDialog()){d.Title="Oyun veya kısayol seç";d.Filter="Oyunlar|*.exe;*.lnk;*.url";d.Multiselect=true;
   if(d.ShowDialog(this)!=DialogResult.OK)return;
   int added=0;Entry last=null;
   foreach(string file in d.FileNames){
    var g=new Entry{Name=Path.GetFileNameWithoutExtension(file),Target=file};Data.Identify(g);g.Tags=Data.Classify(g.Name);
    var old=lib.Games.FirstOrDefault(x=>x.Id==g.Id||Data.Norm(x.Name)==Data.Norm(g.Name));
    if(old!=null){if(old.Hidden){old.Hidden=false;last=old;}continue;}
    lib.Games.Add(g);last=g;added++;
   }
   Save();category="Tümü";foreach(var kv in navButtons){kv.Value.Active=kv.Key==category;kv.Value.Invalidate();}source.SelectedIndex=0;extra.SelectedIndex=0;search.Clear();selected=last;Render();MetadataWork();
   status.Text=added+" yeni oyun eklendi.";
  }
 }
 void ChangeCover(Entry g){
  using(var d=new OpenFileDialog()){d.Title=g.Name+" kapağını seç";d.Filter="Görseller|*.png;*.jpg;*.jpeg;*.bmp";
   if(d.ShowDialog(this)!=DialogResult.OK)return;
   try{
    g.Cover=Artwork.CopyLocal(d.FileName);
    if(images.ContainsKey(g)&&images[g]!=null)images[g].Dispose();images.Remove(g);Save();Render();
   }catch(Exception ex){MessageBox.Show(this,ex.Message,"Kapak değiştirilemedi");}
  }
 }
 void FindCover(Entry g){
  if(!lib.OnlineMetadata){
   if(MessageBox.Show(this,"Kapak aramak için oyun adı veya Steam kimliği Steam mağazasına gönderilecek. Çevrimiçi bilgiyi açalım mı?","Kapak bul",MessageBoxButtons.YesNo,MessageBoxIcon.Information)!=DialogResult.Yes)return;
   lib.OnlineMetadata=true;lib.SetupComplete=true;Save();
  }
  requested=g;coverTried.Remove(g);retry=DateTime.MinValue;MetadataWork();
  status.Text="Kapak aranıyor: "+g.Name;
 }
 void SetCoverId(Entry g){
  using(var dlg=Dialog("Steam kapak numarası",390,170)){
   var label=new Label{Text="Steam mağaza adresindeki sayısal oyun numarası",Location=new Point(16,14),AutoSize=true,ForeColor=Theme.Text};
   var box=new TextBox{Location=new Point(18,44),Width=220,Text=g.SteamId>0?g.SteamId.ToString():""};
   var ok=new FlatButton("Kaydet"){Location=new Point(260,42),Size=new Size(100,30)};
   ok.Click+=(s,e)=>{int id;if(Int32.TryParse(box.Text,out id)&&id>0){g.SteamId=id;dlg.DialogResult=DialogResult.OK;}else MessageBox.Show(dlg,"Geçerli bir oyun numarası gir.");};
   dlg.Controls.Add(label);dlg.Controls.Add(box);dlg.Controls.Add(ok);
   if(dlg.ShowDialog(this)==DialogResult.OK){forceCover.Add(g);Save();FindCover(g);}
  }
 }
 void EditTags(Entry g){
  using(var dlg=Dialog("Türler • "+g.Name,350,520)){
   var list=new CheckedListBox{Dock=DockStyle.Fill,BackColor=Theme.Card,ForeColor=Theme.Text,Font=Theme.Font(10),CheckOnClick=true};
   foreach(var tag in Data.Tags)list.Items.Add(tag,(g.Tags??new List<string>()).Contains(tag));
   var ok=new FlatButton("Kaydet"){Dock=DockStyle.Bottom,Height=37};ok.Click+=(s,e)=>dlg.DialogResult=DialogResult.OK;
   dlg.Controls.Add(list);dlg.Controls.Add(ok);
   if(dlg.ShowDialog(this)==DialogResult.OK){g.Tags=list.CheckedItems.Cast<string>().ToList();if(g.Tags.Count==0)g.Tags.Add("Diğer");g.ManualTags=true;Save();Render();}
  }
 }
 void RemoveGame(Entry g){
  if(g.Hidden){g.Hidden=false;Save();Render();return;}
  if(MessageBox.Show(this,g.Name+" menüden gizlensin mi? Oyun dosyaları korunur. Gizlenenler bölümünden geri getirebilirsin.","Menüden kaldır",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
  g.Hidden=true;selected=null;Save();Render();
 }
 void Settings(){
  using(var dlg=Dialog("Ayarlar",440,250)){
   var auto=new CheckBox{Text="Kurulu oyunları otomatik yenile",Checked=lib.AutoSync,Location=new Point(18,20),AutoSize=true,ForeColor=Theme.Text};
   var online=new CheckBox{Text="Çevrimiçi tür ve kapak bilgisi al",Checked=lib.OnlineMetadata,Location=new Point(18,52),AutoSize=true,ForeColor=Theme.Text};
   var note=new Label{Text="Açıkken Steam kimlikleri veya oyun adları Steam mağazasına gönderilir.",Location=new Point(18,86),Size=new Size(390,48),ForeColor=Theme.Muted};
   var ok=new FlatButton("Kaydet"){Location=new Point(290,150),Size=new Size(110,32)};ok.Click+=(s,e)=>dlg.DialogResult=DialogResult.OK;
   dlg.Controls.Add(auto);dlg.Controls.Add(online);dlg.Controls.Add(note);dlg.Controls.Add(ok);
   if(dlg.ShowDialog(this)==DialogResult.OK){lib.AutoSync=auto.Checked;lib.OnlineMetadata=online.Checked;Save();if(lib.OnlineMetadata)MetadataWork();}
  }
 }
 void RefreshLibrary(bool show){
  if(scanning){if(show)status.Text="Oyunlar zaten taranıyor.";return;}
  if(show)coverTried.Clear();
  scanning=true;status.Text="Kurulu oyunlar taranıyor…";
  ThreadPool.QueueUserWorkItem(_=>{
   var found=new Library();string error="";
   try{Data.Sync(found);}catch(Exception ex){error=ex.Message;}
   if(closing||IsDisposed)return;
   try{BeginInvoke((Action)(()=>{
    if(closing)return;
    int before=lib.Games.Count;
    foreach(var g in found.Games)Data.Add(lib,g);
    scanning=false;Save();Render();MetadataWork();
    status.Text=error!=""?"Tarama tamamlanamadı: "+error:(lib.Games.Count-before)+" yeni oyun bulundu. Kapaklar ve türler arka planda güncellenir.";
   }));}catch{}
  });
 }
 readonly HashSet<Entry> coverTried=new HashSet<Entry>();
 readonly HashSet<Entry> forceCover=new HashSet<Entry>();
 Entry requested;
 void MetadataWork(){
  if(busy||!lib.OnlineMetadata||closing)return;
  var queue=lib.Games.Where(g=>!g.Hidden&&!coverTried.Contains(g)&&(!g.Checked||!Artwork.Exists(g)||forceCover.Contains(g))).ToList();
  if(requested!=null){queue.Remove(requested);queue.Insert(0,requested);requested=null;}
  var pending=queue.Take(5).Select(g=>new {Game=g,g.Name,g.SteamId,g.Checked,g.Cover,Has=Artwork.Exists(g)&&!forceCover.Contains(g)}).ToList();
  if(pending.Count==0)return;
  foreach(var p in pending)coverTried.Add(p.Game);
  busy=true;
  ThreadPool.QueueUserWorkItem(_=>{
   var results=new List<Tuple<Entry,int,List<string>,string,bool,string>>();
   foreach(var p in pending){
    if(closing)break;
    int id=p.SteamId;var tags=new List<string>();bool done=p.Checked;
    if(id==0&&(!p.Has||!p.Checked))id=Artwork.FindId(p.Name);
    string cover=p.Has?"":Artwork.Fetch(id);
    if(!p.Checked){
     if(id>0)try{var meta=Data.Metadata(p.Name,id);tags=meta.Item2;done=true;}catch{}
     else done=true;
    }
    results.Add(Tuple.Create(p.Game,id,tags,cover,done,p.Cover));
    Thread.Sleep(1200);
   }
   if(closing||IsDisposed)return;
   try{BeginInvoke((Action)(()=>{
    if(closing)return;
    foreach(var r in results){
     var g=r.Item1;g.Checked=r.Item5;if(r.Item2>0)g.SteamId=r.Item2;
     if(!g.ManualTags&&r.Item3.Count>0)g.Tags=r.Item3;
     if(g.Cover==r.Item6&&(!Artwork.Exists(g)||forceCover.Contains(g))&&!String.IsNullOrEmpty(r.Item4)){
      g.Cover=r.Item4;Image old;if(images.TryGetValue(g,out old)&&old!=null)old.Dispose();images.Remove(g);
     }
     forceCover.Remove(g);
    }
    busy=false;Save();Render();
    if(requested!=null||lib.Games.Any(g=>!g.Hidden&&!coverTried.Contains(g)&&(!g.Checked||!Artwork.Exists(g)))){
     var timer=new System.Windows.Forms.Timer{Interval=2500};timer.Tick+=(s,e)=>{timer.Stop();timer.Dispose();MetadataWork();};timer.Start();
    }else if(results.Count==1&&!Artwork.Exists(results[0].Item1))status.Text="Kapak bulunamadı. Kapak değiştir ile görsel seçebilirsin.";
   }));}catch{}
  });
 }
 void Full(){
  if(!fullscreen){oldBorder=FormBorderStyle;oldState=WindowState;oldBounds=Bounds;var b=Screen.FromControl(this).Bounds;WindowState=FormWindowState.Normal;FormBorderStyle=FormBorderStyle.None;Bounds=b;fullscreen=true;}
  else{FormBorderStyle=oldBorder;Bounds=oldBounds;WindowState=oldState;fullscreen=false;}
 }
 protected override void OnFormClosed(FormClosedEventArgs e){
  foreach(var im in images.Values)if(im!=null)im.Dispose();syncTimer.Dispose();resizeTimer.Dispose();base.OnFormClosed(e);
 }
}
class Program {
 [STAThread]static void Main(string[] args){
  try{
   System.Net.ServicePointManager.SecurityProtocol=(System.Net.SecurityProtocolType)3072;
   if(args.Length>0&&args[0]=="--init"){var l=Data.Load();Data.Sync(l);Data.Save(l);return;}
   Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
   var m=new Menu();
   if(args.Length>=2&&args[0]=="--preview"){
    m.Size=new Size(1440,810);if(args.Length>=3)m.PreviewMode(args[2]);
    m.ShowInTaskbar=false;m.Opacity=0;m.Show();Application.DoEvents();
    using(var b=new Bitmap(m.Width,m.Height)){m.DrawToBitmap(b,new Rectangle(0,0,b.Width,b.Height));b.Save(args[1],System.Drawing.Imaging.ImageFormat.Png);}
    m.Close();return;
   }
   Application.Run(m);
  }catch(Exception ex){if(args.Length>0)Console.Error.WriteLine(ex.Message);else MessageBox.Show(ex.Message,"Oyunlar Menüsü");}
 }
}



