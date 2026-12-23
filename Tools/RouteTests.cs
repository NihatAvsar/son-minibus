using System;
using System.IO;
using Hat07;
public class RouteTests : IStage,ISettingsStage {
    Shift game;
    string saved="";
    int settingsFlags=1,settingsWrites;
    public int ReadSettings(){return settingsFlags;}
    public void SaveSettings(int flags){settingsFlags=flags;settingsWrites++;}
    public void Sprite(int u,int v,int w,int h,int x,int y,int width,int height){}
    public void Fill(int x,int y,int w,int h,uint rgba){}
    public void Write(string v,int x,int y,int w,int h,int px,uint col,bool center){}
    public void Sound(int id){}
    public string Read(){return saved;}
    public void Save(string data){saved=data;}
    public void Snap(string name){game.Draw();}
    public void Run(){File.WriteAllText("Work/tests.txt",RunToSummary());}
    public string RunToSummary(){VerifySettings();game=new Shift(this);return Verify();}
    void VerifySettings(){
        saved="11|5|1|0|0|0";
        string checkpoint=saved;
        game=new Shift(this);
        if(!game.sound||game.assist||game.still||settingsWrites!=0)throw new Exception("settings defaults");
        game.Pick(0);game.Key("escape");
        game.Pick(1);game.Pick(2);game.Pick(3);
        if(settingsFlags!=6||settingsWrites!=3||saved!=checkpoint)throw new Exception("settings save isolation");
        game=new Shift(this);
        if(game.sound||!game.assist||!game.still||settingsWrites!=3)throw new Exception("settings restart");
        game.Pick(0);game.Key("escape");game.Pick(0);
        if(settingsWrites!=3||saved!=checkpoint)throw new Exception("resume/settings isolation");
        game.Menu();game.Pick(2);game.Pick(2);game.Pick(0);game.Key("escape");
        game.Pick(1);game.Pick(2);game.Pick(3);
        if(settingsFlags!=1||settingsWrites!=6||saved!=checkpoint)throw new Exception("rehearsal settings");
        for(int flags=0;flags<8;flags++){
            settingsFlags=flags;game=new Shift(this);
            if(game.sound!=((flags&1)!=0)||game.assist!=((flags&2)!=0)||game.still!=((flags&4)!=0))
                throw new Exception("settings combination "+flags);
        }
        foreach(int invalid in new[]{-1,8,int.MaxValue}){
            settingsFlags=invalid;game=new Shift(this);
            if(!game.sound||game.assist||game.still)throw new Exception("invalid settings");
        }
        settingsFlags=1;settingsWrites=0;saved="";
    }
    string Verify(){
        Snap("menu");game.Key("return");game.Key("return");Snap("garage");
        game.Key("f");Snap("inside");game.Key("f");
        saved="11|5|1|0|0|0";
        game=new Shift(this);game.Pick(0);
        if(game.scene!=11||game.step!=5||game.choice!=1||game.cover)throw new Exception("legacy save");
        string previous=saved;
        game.Menu();game.Pick(2);Snap("select");game.Pick(2);game.Pick(0);
        if(game.scene!=12)throw new Exception("chapter select");
        Reach(0);game.Key("e");game.Pick(0);
        if(saved!=previous||game.step!=1)throw new Exception("practice overwrote save");
        for(int mask=0;mask<256;mask++){
            game.Start();game.Pick(0);game.assist=true;
            int routes=mask%4;
            int expectedWrong=0,expectedMissed=0;
            for(int n=0;n<Line.Count;n++){
                if(game.panel)game.Pick(0);
                if(game.scene!=n||game.stop!=Line.Stop(n,routes))throw new Exception("scene "+n);
                if(mask==0){
                    game.Key("m");game.Draw();game.Key("escape");
                    game.Key("r");game.Draw();game.Key("escape");
                    game.Key("n");game.Draw();game.Key("escape");
                    if(n==14)Snap("market");
                    if(n==29)Snap("clinic");
                }
                foreach(var clue in Line.File(n,routes)){
                    Reach(clue.spot);game.Key("e");if(!game.panel)throw new Exception("clue "+clue.action);
                    if(mask==0&&n==1&&clue.answers.Length>0)Snap("quiz");
                    if(game.Puzzle!=0){
                        int puzzle=game.Puzzle,step=game.step;
                        game.Key("escape");
                        if(game.step!=step||game.panel)throw new Exception("cancel puzzle");
                        game.Key("e");
                        if(mask==0)Snap("puzzle"+puzzle);
                        if(puzzle==1){
                            game.Click(225,340,true);game.Click(520,340,true);
                            game.Key("2");game.Key("3");
                        }
                        if(puzzle==2){game.Key("1");game.Key("right");game.Key("e");}
                        if(puzzle==3){
                            game.Key("1");game.Key("2");game.Key("3");
                            if(mask==0)Snap("listening");
                            game.Key("2");if(game.Puzzle==3)game.Key("3");
                        }
                        if(puzzle==4){game.Key("1");game.Key("3");game.Key("2");game.Key("3");}
                        if(game.Puzzle!=0||!game.panel)throw new Exception("puzzle "+puzzle);
                    }
                    game.Pick(clue.answer);
                }
                foreach(var id in Story.Riders[game.stop]){
                    Reach(game.choice+3);game.Key("e");
                    int bit=Line.Bit(game.night,id);
                    bool fake=Line.Fake(game.night,id);
                    bool skip=game.night<2?(mask&bit)!=0:mask==161?fake:(mask&(1<<id))!=0;
                    if(game.odd){
                        if(fake&&!skip)expectedWrong|=bit;
                        if(!fake&&skip)expectedMissed|=bit;
                    }
                    game.Pick(game.odd&&skip?1:0);
                }
                if(n==4||n==28||n==33){
                    var resume=new Shift(this);resume.Pick(0);
                    if(resume.scene!=n||resume.choice!=game.choice||resume.stop!=game.stop)throw new Exception("resume");
                    game=resume;game.assist=true;
                }
                Reach(7);game.Key("e");
                if(!game.driving)throw new Exception("boarding "+n);
                for(int j=0;j<500&&game.driving;j++){
                    if(game.panel){
                        if(mask==0)Snap("junction");
                        game.Pick((routes>>(game.odd?1:0))&1);
                    }
                    game.Tick(.05f,1,-1,false);if(mask==0&&n==0&&j==127)Snap("drive");
                }
            }
            if(!game.finished||game.wrong!=expectedWrong||game.missed!=expectedMissed)throw new Exception("ending "+mask);
            if((game.wrong&255)!=(~mask&161)||(game.missed&255)!=(mask&94))throw new Exception("legacy flags");
            if(mask==161){Snap("ending");if((game.wrong|game.missed)!=0)throw new Exception("perfect route");}
            game.Pick(1);
            if(game.scene!=26||game.finished||game.wrong!=(expectedWrong&1048575)||game.missed!=(expectedMissed&1048575))throw new Exception("retry");
        }
        int count=0;for(int v=0;v<Line.Count;v++)count+=Line.File(v,0).Length;
        return "PASS: 256 runs x "+Line.Count+" visits, "+count+" clues, 4 junction combinations, 4 puzzles, legacy save, resume, rehearsal, retry and persistent settings.";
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
