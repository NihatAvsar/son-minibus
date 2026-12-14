using System;

namespace Hat07 {
public partial class Shift {
    // E works both on a selected item and on its destination. Escape never advances a case.
    int puzzle,cursor,held,checkedSeats,source;
    int[] order;
    string feedback;
    public int Puzzle {get{return puzzle;}}
    bool OpenPuzzle(){
        int id=scene==14&&step==3?1:scene==18&&step==2?2:
            scene==23&&step==2?3:scene==35&&step==2?4:0;
        if(id==0)return false;
        puzzle=id;cursor=0;held=-1;checkedSeats=0;feedback="";
        source=1+((wrong^missed)&1);
        order=id==4?new[]{1,2,0}:new[]{2,0,1};
        Ask("","",new[]{"İncele"},i=>{},()=>{});
        return true;
    }
    int Items {get{return puzzle==3?4:3;}}
    void PuzzleKey(string key){
        if(key=="escape"){Close();return;}
        if(key=="left"||key=="a"||key=="up"||key=="w")cursor=(cursor+Items-1)%Items;
        if(key=="right"||key=="d"||key=="down"||key=="s")cursor=(cursor+1)%Items;
        if(key=="e"||key=="return"||key=="space")UseItem();
        else if(key.Length==1&&key[0]>='1'&&key[0]<'1'+Items){cursor=key[0]-'1';UseItem();}
    }
    int TileWidth {get{return puzzle==3?236:316;}}
    void PuzzleClick(int mx,int my,bool press){
        if(my<247||my>462||mx<166||mx>=166+Items*TileWidth)return;
        cursor=(mx-166)/TileWidth;
        if(press)UseItem();
    }
    void UseItem(){
        Beep(0);
        if(puzzle==2){
            if(cursor==1)CompleteEvidence();
            else feedback=cursor==0?"Sol tarafta sadece tente kazıkları var. İki pirinç vida ara.":"Tek bir paslı vida. Cemil iki pirinç vidadan bahsetmişti.";
            return;
        }
        if(puzzle==3){
            if(cursor==source&&(checkedSeats&(1<<cursor))!=0&&CountSeats()>=3){
                CompleteEvidence();return;
            }
            checkedSeats|=1<<cursor;
            int power=3-Math.Abs(cursor-source);
            Beep(power==3?3:1);
            feedback=power==3?"Üç metal vuruş. En az üç koltuğu dinledikten sonra burada tekrar E’ye bas.":
                power==2?"İki vuruş. Yan koltuklardan birinde ses daha net.":"Tek vuruş. Ses koridorun öbür ucundan geliyor.";
            return;
        }
        if(held==-1){
            held=cursor;
            feedback="Seçildi. Yer değiştirmek için ikinci parçayı seç.";
            if(puzzle==4)Beep(new[]{0,2,1}[order[cursor]]);
            return;
        }
        int temp=order[cursor];order[cursor]=order[held];order[held]=temp;held=-1;
        if(order[0]==0&&order[1]==1){CompleteEvidence();return;}
        feedback=puzzle==1?"Kenarlar uyuşmuyor. Manav solda, fırın sağda kalmalı.":"Sıra tutmadı. Derya önce kartını okuttu. Köprü damgası en son.";
    }
    int CountSeats(){
        int count=0;
        for(int i=0;i<4;i++)if((checkedSeats&(1<<i))!=0)count++;
        return count;
    }
    void CompleteEvidence(){
        Close();Inspect(file[step]);
    }
    void DrawPuzzle(){
        Box(0,0,1280,720,0x040c19cb);
        Box(110,66,1060,588,0x607b85ff);Box(113,69,1054,582,dark);
        Text("HAT 07    /    DELİL  0"+puzzle,167,100,860,28,18,gold);
        string title=puzzle==1?"Yırtık fotoğraf  ·  1998":puzzle==2?"Sökülen levha":puzzle==3?"Arka sıradaki ses":"Son vardiyanın kayıtları";
        Text(title,165,132,942,57,39,white);
        string hint=puzzle==1?"Fotoğrafın iki parçasını seçerek yerlerini değiştir. Sokağı soldan sağa birleştir.":
            puzzle==2?"Eski durak nerede? Fotoğraftaki konumu ve zemindeki izleri karşılaştır.":
            puzzle==3?"Koltukları dinle. En güçlü sesi bulduğunda aynı koltuğu yeniden incele.":
            "İki kaset seçerek yerlerini değiştir. Olayları en eskiden en yeniye doğru diz.";
        Text(hint,167,184,947,48,22,gray);
        for(int i=0;i<Items;i++){
            int xx=166+i*TileWidth,w=TileWidth-12;
            uint edge=i==held?0x6ed5c1ff:i==cursor?gold:0x395365ff;
            Box(xx,247,w,215,edge);Box(xx+4,251,w-8,207,blue);
            if(puzzle==1||puzzle==2){
                int part=puzzle==1?order[i]:i;
                int u=(puzzle==1?0:640)+new[]{50,247,440}[part];
                io.Sprite(u,1080+65,158,124,xx+10,257,w-20,170);
                if(puzzle==1)Box(xx+10,257,w-20,170,0xffb24a26);
                else{
                    Box(xx+10,385,w-20,42,0x18212fea);
                    for(int k=0;k<(i==1?2:1);k++){
                        int sx=xx+145+(k*2-1)*24;
                        Box(sx,399,16,12,i==1?gold:0xa27661ff);Box(sx+3,404,10,2,dark);
                    }
                }
                Text(puzzle==1?"PARÇA   "+(i+1):new[]{"Tente kazığı","İki pirinç vida","Paslı demir"}[i],xx,427,w,30,18,white,true);
            }else if(puzzle==3){
                bool listen=(checkedSeats&(1<<i))!=0;
                Box(xx+58,281,108,90,dark);Box(xx+64,287,96,70,0x417377ff);
                Box(xx+80,269,64,30,0x71a49bff);Box(xx+48,342,128,34,0x315258ff);
                Box(xx+48,342,128,6,0x76b4acff);
                int bars=listen?3-Math.Abs(i-source):0;
                for(int j=0;j<3;j++)Box(xx+55+j*40,394,33,10,j<bars?gold:dark);
                Text("KOLTUK   "+(i+1),xx,415,w,36,18,white,true);
            }else{
                int k=order[i];
                Box(xx+25,268,w-50,145,0x0d1422ff);Box(xx+33,278,w-66,52,0xe8d5adff);
                Text(new[]{"ÇIKIŞ ZİLİ","TELEFON","DAMGA"}[k],xx,277,w,53,21,dark,true);
                for(int j=0;j<2;j++){
                    int reel=xx+67+j*127;
                    Box(reel,341,43,43,gray);Box(reel+9,350,25,25,dark);Box(reel+16,357,11,11,gold);
                }
                bool fromWitness=k==((routes&1)==0?1:0);
                Text(fromWitness?new[]{"20.36","20.48"}[k]:"– – . – –",xx,418,w,35,20,white,true);
            }
            Box(xx+8,254,32,32,edge);Text((i+1).ToString(),xx+8,254,32,32,19,i==cursor||held==i?dark:white,true);
        }
        string start=puzzle==3?"En az üç koltuğu dinle.":puzzle==2?"Bir konum seç.":
            puzzle==4?"İlk turda görüştüğün tanığın kasetinde saat hâlâ okunuyor.":"Bir parçayı seçerek başla.";
        Text(feedback==""?start:feedback,166,474,948,80,22,gold,true);
        Box(166,566,935,2,blue);
        Text("A / D    Gez       E    Seç       1–"+Items+"    Doğrudan seç       Esc    Geri",166,579,945,44,20,gray,true);
    }
}
}
