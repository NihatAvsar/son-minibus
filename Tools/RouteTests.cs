using System;
using System.IO;
using Hat07;
public class RouteTests : IStage {
    Shift game;
    string saved="";
    public void Sprite(int u,int v,int w,int h,int x,int y,int width,int height){}
    public void Fill(int x,int y,int w,int h,uint rgba){}
    public void Write(string v,int x,int y,int w,int h,int px,uint col,bool center){}
    public void Sound(int id){}
    public string Read(){return saved;}
    public void Save(string data){saved=data;}
    public void Snap(string name){game.Draw();}
    public void Run(){game=new Shift(this);Verify();}
    void Verify(){
        Snap("menu");game.Key("return");game.Key("return");Snap("garage");
        game.Key("f");Snap("inside");game.Key("f");
        for(int mask=0;mask<256;mask++){
            game.Start();game.Pick(0);game.assist=true;
            for(int n=0;n<12;n++){
                if(game.panel)game.Pick(0);
                if(game.scene!=n)throw new Exception("scene "+n);
                foreach(var clue in Story.Cases[n]){
                    Reach(clue.spot);game.Key("e");if(!game.panel)throw new Exception("clue "+clue.action);
                    if(mask==0&&n==1&&clue.answers.Length>0)Snap("quiz");
                    game.Pick(clue.answer);
                }
                foreach(var id in Story.Riders[n%3]){
                    Reach(game.choice+3);game.Key("e");game.Pick(game.odd?(mask>>(4*game.night+id))&1:0);
                }
                if(mask==0&&n==4){var resume=new Shift(this);resume.Pick(0);if(resume.scene!=n||resume.choice!=2)throw new Exception("resume");game=resume;game.assist=true;}
                Reach(7);game.Key("e");
                if(!game.driving)throw new Exception("boarding");
                for(int j=0;j<500&&game.driving;j++){
                    game.Tick(.05f,1,-1,false);if(mask==0&&n==0&&j==127)Snap("drive");
                }
            }
            if(!game.finished||game.wrong!=(~mask&161)||game.missed!=(mask&94))throw new Exception("ending "+mask);
            if(mask==161)Snap("ending");
        }
        File.WriteAllText("Work/tests.txt","PASS - 256 routes, 50 clues, 12 visits, saved game, all endings.");
    }
    void Reach(int id){
        int[] a={120,334,505,227,421,196,456,333},b={176,177,176,195,199,223,223,269};
        bool cabin=id==5||id==6;
        if(game.inside&&!cabin)game.Key("f");
        if(!game.inside){
            if(game.y>=267){Walk(212,game.y);Walk(212,180);}
            Walk(game.x,180);
            if(cabin||id==7){Walk(331,180);Walk(331,197);if(cabin)game.Key("f");}
            else {Walk(a[id],180);Walk(a[id],b[id]);}
        }
        if(cabin)Walk(a[id],223);
    }
    void Walk(float x,float y){
        for(int i=0;i<155;i++){
            float dx=x-game.x,dy=y-game.y;
            if(Math.Abs(dx)<3&&Math.Abs(dy)<3)return;
            game.Tick(.05f,Math.Abs(dx)<3?0:Math.Sign(dx),Math.Abs(dy)<3?0:Math.Sign(dy),false);
        }
        throw new Exception("walking "+game.scene+" "+game.x+" "+game.y);
    }
}
