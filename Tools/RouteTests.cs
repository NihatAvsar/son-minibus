using System;
using System.IO;
using Hat07;
public class RouteTests : IStage,ISettingsStage {
    Shift game;
    string saved="";
    int saveWrites;
    string endingTitle;
    int settingsFlags=1,settingsWrites;
    public int ReadSettings(){return settingsFlags;}
    public void SaveSettings(int flags){settingsFlags=flags;settingsWrites++;}
    public void Sprite(int u,int v,int w,int h,int x,int y,int width,int height){}
    public void Fill(int x,int y,int w,int h,uint rgba){}
    public void Write(string v,int x,int y,int w,int h,int px,uint col,bool center){if(x==248&&y==126)endingTitle=v;}
    public void Sound(int id){}
    public string Read(){return saved;}
    public void Save(string data){saved=data;saveWrites++;}
    public void Snap(string name){game.Draw();}
    public void Run(){File.WriteAllText("Work/tests.txt",RunToSummary());}
    public string RunToSummary(){VerifySettings();VerifyTitleSettings();game=new Shift(this);return Verify();}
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
    void VerifyTitleSettings(){
        foreach(string checkpoint in new[]{"","11|5|1|0|0|0"}){
            saved=checkpoint;settingsFlags=1;settingsWrites=0;
            int writes=saveWrites;
            game=new Shift(this);
            if(game.options.Length!=(checkpoint==""?4:5)||game.options[game.options.Length-1]!="Ayarlar")
                throw new Exception("title settings entry");
            // Exercise the same pointer hitbox used by the Unity menu, including its fifth row.
            game.Draw();game.Click(100,checkpoint==""?604:612,true);
            game.Draw();
            if(!game.cover||endingTitle!="Ayarlar    /    Hat 07"||game.options.Length!=4)
                throw new Exception("title settings pointer entry");
            game.Key("1");game.Key("2");game.Key("3");
            if(settingsFlags!=6||settingsWrites!=3||game.sound||!game.assist||!game.still)
                throw new Exception("title settings toggles");
            game.Key("escape");
            if(game.options[game.options.Length-1]!="Ayarlar"||saved!=checkpoint||saveWrites!=writes)
                throw new Exception("title settings escape/save isolation");
            game=new Shift(this);
            if(game.sound||!game.assist||!game.still)throw new Exception("title settings reload");
            game.Key(checkpoint==""?"4":"5");game.Pick(3);
            if(!game.cover||game.options[0]!=(checkpoint==""?"Geceye başla":"Kaldığın yerden")||
               saved!=checkpoint||saveWrites!=writes||settingsWrites!=3)
                throw new Exception("title settings explicit back");
            game.Pick(0);
            if(game.cover||game.sound||!game.assist||!game.still)
                throw new Exception("title settings active in play");
        }
        saved="";settingsFlags=1;settingsWrites=0;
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
        VerifyInvalidCompletion();
        int endings=0;
        for(int mask=0;mask<=256;mask++){
            bool practice=mask==256;
            string mainSave=saved;
            int mainWrites=saveWrites;
            if(practice){game.Menu();game.Pick(2);game.Pick(4);}
            else game.Start();
            game.Pick(0);game.assist=true;
            int routes=mask%4;
            int expectedWrong=0,expectedMissed=0;
            string finalStopSave=null;
            for(int n=practice?Line.Starts[4]:0;n<Line.Count;n++){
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
                if(!practice&&(n==4||n==28||n==33)){
                    var resume=new Shift(this);resume.Pick(0);
                    if(resume.scene!=n||resume.choice!=game.choice||resume.stop!=game.stop)throw new Exception("resume");
                    game=resume;game.assist=true;
                }
                if(n==Line.Count-1)finalStopSave=saved;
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
            string expectedEnding=expectedWrong!=0?"Sefer Bitmedi":expectedMissed!=0?"Boş Koltuk":"Sabah Oldu";
            game.Draw();
            if(endingTitle!=expectedEnding)throw new Exception("ending title "+mask);
            if(practice){
                if(saved!=mainSave||saveWrites!=mainWrites)throw new Exception("practice ending changed main save");
                game.Pick(1);
                if(saved!=mainSave||saveWrites!=mainWrites||game.finished||game.scene!=Line.Starts[4])
                    throw new Exception("practice retry changed main save");
                continue;
            }
            endings|=expectedWrong!=0?1:expectedMissed!=0?2:4;
            if(saved!=finalStopSave+"|1")throw new Exception("completed checkpoint "+mask);
            string completed=saved;
            int completedWrites=saveWrites;
            game=new Shift(this);game.Pick(0);
            game.Draw();
            if(!game.finished||game.driving||game.cover||!game.panel||game.scene!=Line.Count-1||
               game.wrong!=expectedWrong||game.missed!=expectedMissed||endingTitle!=expectedEnding||
               saved!=completed||saveWrites!=completedWrites)
                throw new Exception("completed resume "+mask);
            if(mask==0){
                game.Pick(0);game.Pick(1);game.Pick(0); // Cancel a new game from the finished save.
                if(saved!=completed||saveWrites!=completedWrites)throw new Exception("cancel replaced completion");
                game.Pick(0);
                if(!game.finished)throw new Exception("completed menu resume");
                saved=finalStopSave;
                game=new Shift(this);game.Pick(0);
                if(game.finished||game.cover||game.panel||game.scene!=Line.Count-1||saveWrites!=completedWrites)
                    throw new Exception("legacy final stop is not completion");
                saved=completed;
                game=new Shift(this);game.Pick(1);game.Pick(1);
                if(game.finished||game.scene!=0||saved!="0|0|0|0|0|0|0")
                    throw new Exception("new game must clear completion");
                saved=completed;
                game=new Shift(this);game.Pick(0);
            }
            if((game.wrong&255)!=(~mask&161)||(game.missed&255)!=(mask&94))throw new Exception("legacy flags");
            if(mask==161){Snap("ending");if((game.wrong|game.missed)!=0)throw new Exception("perfect route");}
            game.Pick(1);
            if(game.scene!=26||game.finished||game.wrong!=(expectedWrong&1048575)||game.missed!=(expectedMissed&1048575)||saved.Split('|').Length!=7)throw new Exception("retry");
            if(mask==255)saved=completed; // Start the final rehearsal from a finished main save.
        }
        if(endings!=7)throw new Exception("all three endings must be covered");
        int count=0;for(int v=0;v<Line.Count;v++)count+=Line.File(v,0).Length;
        return "PASS: 256 runs x "+Line.Count+" visits, "+count+" clues, 4 junction combinations, 4 puzzles, legacy save, resume, rehearsal, retry, persistent settings, title-menu settings, 256 completed-save reloads and rehearsal ending isolation.";
    }
    void VerifyInvalidCompletion(){
        int last=Line.Count-1;
        string ready=string.Join("|",new[]{last,Line.File(last,0).Length,Story.Riders[Line.Stop(last,0)].Length,0,0,0,0});
        foreach(string invalid in new[]{"0|0|0|0|0|0|0|1","35|0|0|0|0|0|0|1",
            ready+"|2",ready+"|0",ready+"|1|1","not-a-save"}){
            saved=invalid;
            game=new Shift(this);
            int writes=saveWrites;
            game.Pick(0);game.Draw();
            if(!game.cover||game.finished||!game.panel||endingTitle!="Kayıt okunamadı"||
               saved!=invalid||saveWrites!=writes)throw new Exception("invalid completion");
            game.Pick(0);
            if(game.options[0]!="Kaldığın yerden")throw new Exception("invalid save cannot return to menu");
        }
        saved="";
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
