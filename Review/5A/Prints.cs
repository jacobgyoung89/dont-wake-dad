using System;
using System.Drawing;
using System.Drawing.Drawing2D;
public class Prints{
 Bitmap b=new Bitmap(2048,2048);
 Graphics g;
 Random r=new Random(27);
 SolidBrush c(int n,int a=255){return new SolidBrush(Color.FromArgb(a,n>>16,n>>8&255,n&255));}
 void rect(int n,int x,int y,int w,int h,int a=255){using(var t=c(n,a))g.FillRectangle(t,x,y,w,h);}
 void circle(int n,int x,int y,int d,int a=255){using(var t=c(n,a))g.FillEllipse(t,x-d/2,y-d/2,d,d);}
 void poly(int n,params int[] p){var q=new Point[p.Length/2];for(int i=0;i<q.Length;i++)q[i]=new Point(p[i*2],p[i*2+1]);g.FillPolygon(c(n),q);}
 void label(string s,int n,int y,int size,string font="Arial Black"){var f=new Font(font,size,FontStyle.Bold,GraphicsUnit.Pixel);g.DrawString(s,f,c(n),256,y,new StringFormat{Alignment=StringAlignment.Center});}
 void tile(int i,int n){g.ResetClip();g.ResetTransform();g.TranslateTransform(512*(i%4),512*(i/4));g.SetClip(new Rectangle(0,0,512,512));rect(n,0,0,512,512);}
 void star(int n,int x,int y,int h){poly(n,x,y-h,x+h/4,y-h/4,x+h,y,x+h/4,y+h/4,x,y+h,x-h/4,y+h/4,x-h,y,x-h/4,y-h/4);}
 const int paper=0xffedbe,navy=0x132346,fire=0xf14e34,gold=0xffbe50;
 public void Run(){
 g=Graphics.FromImage(b);g.SmoothingMode=SmoothingMode.AntiAlias;
 for(int i=0;i<8;i++){
 tile(i,0xebe8df);
 if(i<2){
 for(int k=0;k<1450;k++){
 int y=r.Next(-20,525);var q=new PointF[65];double phase=r.NextDouble()*6.28;
 for(int j=0;j<=64;j++)q[j]=new PointF(j*8,(float)(y+Math.Sin(phase+j*.09817)*2+Math.Sin(j*.19635+y*.03)*3+18*Math.Exp(-Math.Pow((j-25)/6.0,2)-Math.Pow((y-290)/45.0,2))));
 using(var pen=new Pen(c(k%2==0?0x502719:0xffffff,r.Next(12,60)).Color,k%13==0?4:1))g.DrawLines(pen,q);}
 if(i==1)for(int j=0;j<8;j++){int x=r.Next(510);rect(0x421900,0,j*64,512,64,r.Next(30));rect(0x503122,0,j*64,512,2,174);rect(0xffffff,0,j*64+2,512,1);rect(0x543722,x,j*64,2,64,180);}
 }
 if(i==2)for(int y=0;y<512;y+=64)for(int x=0;x<512;x+=64){rect(0x583c26,x+5,y,3,64,24);star(0xcdc3ad,x+37,y+30,15);circle(0xfaf1d6,x+37,y+30,6);}
 if(i==3)for(int y=0;y<512;y+=256)for(int x=0;x<512;x+=256){rect(0x81796e,x,y,256,256);rect(0xfffffa,x+4,y+4,248,248);rect(0xeeeade,x+6,y+6,246,246);for(int m=0;m<2;m++)for(int l=0;l<2;l++)star(0x667974,x+l*256,y+m*256,40);}
 if(i==5)for(int j=0;j<2;j++){for(int x=0;x<512;x+=128){rect(0x655448,x,0,60,512,90);rect(0x68443a,x+89,0,5,512,120);rect(0xffffff,x+14,0,4,512);rect(0xffffff,x+44,0,4,512);}g.TranslateTransform(512,0);g.RotateTransform(90);}
 if(i==6){rect(navy,0,0,512,512);for(int j=0;j<3;j++)g.DrawRectangle(new Pen(c(paper).Color,3),12+j*9,12+j*9,488-j*18,488-j*18);
 for(int j=0;j<34;j++){star(paper,r.Next(40,472),r.Next(40,472),r.Next(2,12));}circle(0xd76b49,256,256,230);circle(gold,224,218,133,99);g.TranslateTransform(256,256);g.RotateTransform(-28);g.DrawArc(new Pen(c(paper).Color,14),-201,-36,402,72,-47,274);g.ResetTransform();g.TranslateTransform(1024,512);}
 if(i>=4&&i!=7)for(int j=0;j<512;j+=3){rect(0x190f09,j,0,1,512,38);rect(0xffffff,0,j,512,1,67);}
 for(int k=0;k<42000;k++)rect(k%2==0?0x513927:0xffffff,r.Next(512),r.Next(512),2,1,r.Next(i==7?46:30));
 }
 tile(8,navy);g.FillRectangle(new LinearGradientBrush(new Rectangle(0,0,512,367),c(0x081540).Color,c(0x7199cd).Color,90f),0,0,512,366);
 for(int i=0;i<130;i++)circle(paper,r.Next(512),r.Next(206),r.Next(1,4),176);
 for(int j=160;j>30;j-=5)circle(0xd4f7ff,353,94,j,7);
 circle(0xe4ffff,353,94,45);circle(0x466ba4,342,88,39);
 rect(0x142940,0,350,512,162);poly(0x40537a,168,366,210,366,405,512,286,512);
 for(int i=-1;i<=2;i++){int x=i*222+24;rect(0x29436b,x,284,190,88);for(int y=288;y<370;y+=6)rect(0x213960,x,y,190,1);rect(0x16284b,x+128,210,26,64);poly(0x101e39,x-12,291,x+68,204-i*14,x+209,291);
 for(int j=0;j<4;j++){int w=x+j*44+13;rect(0x0b162a,w-4,304,34,44);rect((i+j)%3==0?gold:0x516593,w,308,26,34);rect(navy,w+11,308,3,34);rect(navy,w,321,26,3);}}
 for(int j=0;j<3;j++){int x=j*225+19;rect(0x0b1426,x,214,16,219);for(int k=0;k<105;k++)circle(0x0c2032,x+r.Next(-42,50),r.Next(140,282),r.Next(9,68));}
 rect(navy,155,270,6,152);for(int j=154;j>0;j-=4)circle(gold,158,268,j,9);circle(paper,158,268,16);for(int j=0;j<512;j+=19)rect(0x263655,j,433,15,80);rect(0x111e39,0,453,512,12);
 tile(9,paper);rect(navy,15,15,482,482);
 for(int i=0;i<75;i++)star(paper,r.Next(24,488),r.Next(95,467),r.Next(2,8));
 circle(fire,203,280,303);circle(gold,116,226,111);
 poly(paper,28,486,321,212,174,486);poly(fire,74,486,302,244,127,486);
 poly(0x417b92,218,263,241,204,334,189,308,305,250,334);poly(paper,240,233,312,139,396,101,369,185,286,274);circle(navy,329,177,39);circle(0x5fb5c3,330,176,26);
 label("ORBIT   03",paper,8,76);label("L U N A R    •    P A T R O L",paper,445,23);
 tile(10,0x72a5bb);circle(paper,115,142,120);poly(0x384f55,0,289,159,103,234,200,366,81,512,248,512,512,0,512);rect(0xb29558,0,322,512,190);
 for(int j=0;j<3;j++){int x=new int[]{156,356,253}[j],y=new int[]{200,241,355}[j];circle(0x4a2923,x,y,139);circle(0xf6bd82,x,y+22,108);circle(j==0?navy:j==1?fire:gold,x,y+179,213);circle(0x4a2923,x-22,y+24,9);circle(0x4a2923,x+22,y+24,9);g.DrawArc(new Pen(Color.Brown,5),x-19,y+22,38,29,16,148);}
 tile(11,paper);rect(fire,0,0,512,96);label("OCT   2003",paper,4,62);for(int j=0;j<31;j++)g.DrawString((j+1).ToString(),new Font("Arial",21),c(navy),22+(j+3)%7*68,105+(j+3)/7*52);g.DrawEllipse(new Pen(Color.Red,5),370,305,55,47);label("Practice  •  4 pm!",0x315285,382,45,"Comic Sans MS");
 tile(12,0x972e27);circle(fire,255,256,496);for(int j=0;j<3;j++){int x=119+j*137,y=330+j%2*44;circle(0x77331f,x,y,167);circle(0xd99346,x,y-11,159);for(int k=0;k<14;k++)circle(0x48231b,x+r.Next(-46,47),y+r.Next(-56,38),r.Next(10,26));}
 label("MIDNIGHT",gold,13,57);label("CHIPS",navy,66,132);label("CHIPS",paper,57,132);label("CHOCOLATE   •   COOKIES",paper,453,27);
 tile(13,gold);circle(fire,256,240,399);for(int k=0;k<27;k++){int x=r.Next(55,451),y=r.Next(251,437);circle(navy,x,y,57);circle(gold,x,y-5,53);circle(fire,x,y-5,17);}label("SOLAR",navy,0,112);label("LOOPS",paper,113,111);label("HONEY   CRUNCH",navy,461,29);
 tile(14,0xfffaed);rect(0x226392,0,0,512,285);label("CLOVER",paper,20,69);label("MILK",0xffffff,88,148);circle(gold,351,358,99);circle(0x739c72,140,625,575);circle(0x4d795d,435,651,512);label("2%   •   DAIRY",paper,425,45);
 tile(15,0x0d0c15);label("2:37",0xff543d,8,206,"Consolas");label("A M     •     A L A R M",fire,326,32);
 b.Save("Assets/_Game/Textures/AfterHours.png",System.Drawing.Imaging.ImageFormat.Png);
 }
}
