using System;
namespace Hat07 {
public partial class Shift {
    const uint dark=0x091423ff,white=0xffedcaff,gold=0xffba5fff,gray=0xadc1c5ff,blue=0x183043ff;
    void Box(int x,int y,int w,int h,uint color){io.Fill(x,y,w,h,color);}
    void Text(string v,int x,int y,int w,int h,int px,uint color,bool mid=false){io.Write(v,x,y,w,h,px,color,mid);}
    void Img(int u,int v,int w,int h,int x,int y,int m=2){io.Sprite(u,v,w,h,x,y,w*m,h*m);}
    void Man(int kind,int x,int y){
        int k=kind==0?dir*3+frame:1;
        Img(937+k*26,2160+kind*40,26,40,x-26,y-78);
    }
    void Bus(int x,int y,int scale=2){Img(640,2160,252,120,x-90*scale,y-82*scale,scale);}
    void Rain(){
        if(still)return;
        for(int j=0;j<176;j++){
            int xx=(int)(j*1573L%1299)-(int)(t*57)%1299;if(xx<0)xx+=1299;
            int yy=(j*173+(int)(t*(260+j%5*37)))%726;
            Box(xx,yy,2,7,0xcbe8ff50);Box(xx-1,yy+7,2,4,0xcbe8ff39);
        }
    }
    void Road(){
        Img(0,2160,640,360,0,0);
        int shift=(int)(dist*12);
        for(int j=-1;j<7;j++){
            int xx=260*j-shift%260;Box(xx,573,136,5,0xe9d5bda0);
            if(j%2==0)Img(779,2290,76,180,xx,18);
            else Img(834,2302,98,174,xx,22);
        }
        int signX=402+(int)((152-dist)*12);
        Box(signX,281,7,140,dark);Box(signX-109,250,225,56,gold);
        Text(Story.Stops[nextStop],signX-108,250,222,56,23,dark,true);
        Box(signX-120,584,307,8,gold);
        Bus(402,531+(int)(steer*2)+(int)(Math.Sin(t*17)*1.7));
        Rain();
        Box(75,600,1130,86,dark);Box(370,643,768,6,blue);Box(370+143*4,638,108,16,gold);Box(368+(int)dist*4,629,6,34,white);
        Text((int)speed+" km/sa",95,611,185,60,31,white);
        Text(dist<117?"W  Gaz     D  Sağa geç     S  Fren":steer<8?"D ile sağa yanaş":dist<143?"Sarı alana kadar ilerle":"FREN   /   S veya boşluk",301,602,877,33,21,gold,true);
    }
    void Interior(){
        Box(0,0,1280,720,0x061322aa);Box(230,215,818,366,dark);Box(238,223,802,350,0xb9ac8fff);
        Box(249,233,780,330,0x253b47ff);
        for(int i=0;i<8;i++){
            int xx=263+i*89;Box(xx,245,80,38,0x4b667aff);Box(xx,248,80,3,gold);
            Box(xx,514,80,34,0x496579ff);
            if(i%2==0){for(int j=0;j<2;j++){
                if(i==6&&j==0)continue;int yy=j==0?300:462;
                Box(xx,yy,126,51,dark);Box(xx+4,yy+4,116,41,0x367175ff);Box(xx+4,yy+4,15,41,0x4a9091ff);
            }}
        }
        Box(892,274,100,77,dark);Box(898,280,88,65,0x628091ff);
        for(int i=0,seat=0;i<Story.Names.Length;i++)if((taken&(1<<i))!=0)Man(i+1,341+seat++*178,347);
        Man(0,(int)x*2,446);
        Text("ARKA SIRA",256,158,260,47,20,gray);Text("İÇ AYNA",875,158,200,47,20,gray);
    }
    void World(){
        Img(odd?640:0,stop*360,640,360,0,0);
        for(int j=choice;j<riders.Length;j++)Man(riders[j]+1,xs[3+j]*2,ys[3+j]*2);
        if(y<235&&!inside)Man(0,(int)x*2,(int)y*2);
        Bus(644,526);
        for(int j=0,seat=0;j<Story.Names.Length;j++)if((taken&(1<<j))!=0){Box(514+seat*48,426,13,14,dark);Box(510+seat++*48,440,21,11,dark);}
        if(y>=235&&!inside)Man(0,(int)x*2,(int)y*2);
        Img(640,2290,134,180,-246,230,4);Img(640,2290,134,180,1052,230,4);
        Rain();
        if(inside)Interior();
        int id=target;
        if(inside&&id!=5&&id!=6)return;
        if(!inside&&(id==5||id==6))id=7;
        int xx=2*xs[id],yy=ys[id]*2-(id==7?155:94)+(still?0:(int)(Math.Sin(t*4)*4));
        int w=Math.Max(116,sites[id].Length*15+22);
        Box(xx-w/2,yy-34,w,34,dark);Text(sites[id],xx-w/2,yy-34,w,34,20,gold,true);
        for(int i=0;i<10;i++)Box(xx-10+i,yy+3+i,21-i*2,1,gold);
    }
    bool TitleScreen {get{return cover&&heading=="";}}
    int RowHeight {get{return TitleScreen?(options.Length>4?44:56):51;}}
    int Top {get{return TitleScreen?431:525-options.Length*RowHeight;}}
    public void Click(int mx,int my,bool press){
        if(!panel)return;
        if(puzzle!=0){PuzzleClick(mx,my,press);return;}
        int left=TitleScreen?99:250;
        if(mx<left||mx>left+(TitleScreen?369:780)||my<Top)return;
        int n=(my-Top)/RowHeight;
        if((my-Top)%RowHeight>=RowHeight-6)return;
        if(n>=options.Length)return;
        selected=n;if(press)Pick(n);
    }
    public void Draw(){
        if(cover){
            Img(0,0,640,360,0,0);
            Bus(907,559,4);Rain();
            for(int j=0;j<36;j++)Box(0,0,260+j*16,720,0x07132110);
            Text("H A T   0 7      /      O S M A N İ Y E",100,85,640,50,21,gold);
            Text("SON",87,127,570,130,119,white);Text("MİNİBÜS",88,236,675,139,111,gold);
            Text("Saat yine 20.12. Bu sefer kimi alacaksın?",100,376,555,44,24,white);
            Text("BEŞ GECE     /     HAT 07",95,659,720,34,17,gray);
        }else{
            if(driving)Road();else World();
            Box(31,28,605,94,0x091423f2);Box(31,28,5,94,gold);
            Text("0"+(night+1)+"   /   "+(odd?"İKİNCİ TUR":"İLK TUR")+"      ·      "+Story.Stops[stop]+"      ·      "+Line.Time(scene),57,36,566,35,20,gold);
            Text(TaskText(),57,70,566,41,25,white);
            Box(848,28,401,55,0x091423ed);Text("M  Hat    N  Defter    R  Radyo    Esc",852,28,393,55,20,white,true);
            if(!driving){
                Box(220,643,840,54,0x091423f5);
                Text(inside?"A  D    Koridorda yürü       E    İncele       F    İn":"WASD    Yürü        E    Etkileşim        F    Minibüse bin",225,643,830,54,22,white,true);
            }
            if(rehearsal)Text("GECE SEÇİMİ   /   KAYIT KAPALI",848,86,401,34,16,gold,true);
            if(timer>0){Box(196,134,888,49,dark);Text(message,196,134,888,49,22,gold,true);}
        }
        if(!panel)return;
        if(puzzle!=0){DrawPuzzle();return;}
        bool menu=TitleScreen;
        if(!menu){
            Box(0,0,1280,720,0x040d1aa9);Box(211,69,858,560,0x557886ff);Box(214,72,852,554,dark);
            Box(248,108,48,5,gold);
            Text(heading,248,126,781,53,33,gold);
            Text(body,250,187,780,Top-194,body.Length>270?20:23,white);
            Text("↑ ↓   Seç     /     Enter   Onayla",250,551,775,42,18,gray);
        }
        for(int j=0;j<options.Length;j++){
            int xx=menu?99:250,yy=Top+RowHeight*j,w=menu?369:780,h=RowHeight-6;
            bool a=j==selected;Box(xx,yy,w,h,a?gold:blue);
            Text((j+1)+"     "+options[j],xx+19,yy,w-25,h,22,a?dark:white);
        }
    }
}
}


