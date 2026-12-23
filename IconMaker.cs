using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
class IconMaker {
 static GraphicsPath Round(float x,float y,float w,float h,float r){
  var p=new GraphicsPath();float d=r*2;
  p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);
  p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();return p;
 }
 static byte[] Frame(int size){
  using(var b=new Bitmap(size,size,PixelFormat.Format32bppArgb)){
   using(var g=Graphics.FromImage(b)){
    g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(size/256f,size/256f);
    using(var p=Round(8,8,240,240,48))
    using(var br=new LinearGradientBrush(new Rectangle(8,8,240,240),Color.FromArgb(49,64,78),Color.FromArgb(15,20,27),45f))g.FillPath(br,p);
    using(var p=Round(9,9,238,238,47))using(var pen=new Pen(Color.FromArgb(91,116,132),3))g.DrawPath(pen,p);
    for(int y=0;y<2;y++)for(int x=0;x<2;x++){
     int left=46+x*88,top=46+y*88;
     using(var p=Round(left,top,76,76,17))
     using(var br=new LinearGradientBrush(new Rectangle(left,top,76,76),
      x==1&&y==0?Color.FromArgb(153,235,248):Color.FromArgb(144,167,184),
      x==1&&y==0?Color.FromArgb(59,156,181):Color.FromArgb(65,87,105),45f))g.FillPath(br,p);
    }
   }
   using(var ms=new MemoryStream()){b.Save(ms,ImageFormat.Png);return ms.ToArray();}
  }
 }
 static void Main(string[] args){
  int[] sizes={16,32,48,64,128,256};byte[][] frames=new byte[sizes.Length][];
  for(int i=0;i<sizes.Length;i++)frames[i]=Frame(sizes[i]);
  using(var w=new BinaryWriter(File.Create(args[0]))){
   w.Write((ushort)0);w.Write((ushort)1);w.Write((ushort)sizes.Length);
   int offset=6+16*sizes.Length;
   for(int i=0;i<sizes.Length;i++){
    byte n=(byte)(sizes[i]==256?0:sizes[i]);w.Write(n);w.Write(n);w.Write((byte)0);w.Write((byte)0);
    w.Write((ushort)1);w.Write((ushort)32);w.Write(frames[i].Length);w.Write(offset);offset+=frames[i].Length;
   }
   foreach(var f in frames)w.Write(f);
  }
 }
}
