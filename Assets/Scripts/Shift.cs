using System;
using System.Collections.Generic;


namespace Hat07 {
public interface IStage {
    void Sprite(int u,int v,int w,int h,int x,int y,int width,int height);
    void Fill(int x,int y,int w,int h,uint rgba);
    void Write(string value,int x,int y,int w,int h,int px,uint color,bool center=false);
    string Read();
    void Save(string data);
    void Sound(int id);
}
// Optional: preferences are independent of story checkpoints and rehearsal.
public interface ISettingsStage {
    int ReadSettings();
    void SaveSettings(int flags);
}
public partial class Shift {
    readonly IStage io;
    public int scene,step,choice,taken,wrong,missed;
    int routes,firstNight;
    bool rehearsal;
    public int stop {get{return Line.Stop(scene,routes);}}
    public int turn {get{return Line.Turn(scene);}}
    public int night {get{return Line.Night(scene);}}
    public bool odd {get{return turn%2!=0;}}
    int nextStop {get{return Line.Stop((scene+1)%Line.Count,routes);}}
    Clue[] file {get{return Line.File(scene,routes);}}
    int[] riders {get{return Story.Riders[stop];}}
    bool solved {get{return step==file.Length;}}
    bool ready {get{return solved && choice==riders.Length;}}
    int target {get{return !solved?file[step].spot:ready?7:3+choice;}}
    readonly int[] xs={120,334,505,227,421,196,456,333};
    readonly int[] ys={176,177,176,195,199,223,223,269};
    string[] sites {get{return new[]{"Tezgâh","Durak panosu",new[]{"Emanet","Saatçi","Korkuluk","Fırın","Nöbet panosu"}[stop],Story.Names[riders[0]],stop==1?"Selma":"","Arka sıra","İç ayna","Minibüs"};}}
    public bool inside,driving,cover=true,finished,sound=true,assist,still;
    public float x=299,y=289,t,dist,speed;
    float timer,steer=0;
    string message="",heading="",body="";
    int dir,frame,selected;
    bool moving,crossed,radioPlayed;
    public bool panel {get{return options!=null;}}
    public string[] options;
    Action<int> confirm;
    Action cancel;
    public Shift(IStage output) {
        io=output;
        if(io is ISettingsStage settings){
            int flags=settings.ReadSettings();
            if(flags>=0&&flags<=7){
                sound=(flags&1)!=0;
                assist=(flags&2)!=0;
                still=(flags&4)!=0;
            }
        }
        Menu();
    }
    void PersistSettings(){
        if(io is ISettingsStage settings)settings.SaveSettings((sound?1:0)|(assist?2:0)|(still?4:0));
    }
    public void Menu(){
        cover=true;driving=false;inside=false;finished=false;rehearsal=false;puzzle=0;
        bool save=!String.IsNullOrEmpty(io.Read());
        Ask("","",save?new[]{"Kaldığın yerden","Yeni oyun","Gece seç","Nasıl oynanır?","Ayarlar"}:new[]{"Geceye başla","Gece seç","Nasıl oynanır?","Ayarlar"},i=>{
            if(save&&i==0){Load();return;}
            if(i==(save?1:0)){
                if(save)Ask("Yeni oyun","Mevcut sefer kaydı değişecek.",new[]{"Vazgeç","Yeni oyun başlat"},k=>{if(k==1)Start();else Menu();},Menu);
                else Start();
            }else if(i==(save?2:1)){
                scene=step=choice=taken=routes=0;Reset();cover=false;
                Ask("Gece seç","Seçtiğin geceden devam edersin. Bu oturum ana kaydını değiştirmez. Esc ile geri dön.",Line.Titles,j=>Begin(j,true),Menu);
            }else if(i==(save?3:2))Help(Menu);
            else TitleSettings();
        });
    }
    void TitleSettings(){
        Ask("Ayarlar    /    Hat 07","Tercihlerini sefere başlamadan değiştirebilirsin. Hikâye kaydın etkilenmez.",new[]{
            "Ses   "+(sound?"Açık":"Kapalı"),"Otomatik yanaşma   "+(assist?"Açık":"Kapalı"),
            "Yağmur hareketi   "+(still?"Kapalı":"Açık"),"Ana menü"},i=>{
            if(i==3){Menu();return;}
            if(i==0)sound=!sound;if(i==1)assist=!assist;if(i==2)still=!still;
            PersistSettings();TitleSettings();
        },Menu);
    }
    void Help(Action back){
        Ask("Hat 07   /   Şoför el kitabı","WASD veya oklarla yürü. Sarı işaretin yanına gel ve E’ye bas. Minibüsün önünde F ile içeri gir veya dışarı çık. İçeride koridor boyunca yürü.\n\nYolcuların işlemleri bitince minibüsün yanında E ile yola çık. W gaz, S veya boşluk fren. Durak çizgisinde yavaşla. N defter, R radyo, Esc ayarlar. Seçimler için oklar ve Enter ya da fare.",new[]{"Geri dön"},i=>back(),back);
    }
    public void Start(){Begin(0,false);}
    void Begin(int n,bool practice){
        firstNight=n;routes=0;rehearsal=practice;puzzle=0;
        scene=Line.Starts[n];step=choice=taken=wrong=missed=0;cover=false;finished=false;Close();Reset();Checkpoint();
        if(n>0){Intro();return;}
        Tell("01    /    Açık Çay","Yağmur akşama doğru başladı. Hasan büfenin ışığını senin için açık bırakmış.\n\n“Şoför, çay soğuyor!”\n\nSarı işarete doğru yürü. Tezgâhta E’ye bas.");
    }
    void Reset(){x=300;y=289;dir=3;inside=driving=false;dist=steer=speed=0;crossed=radioPlayed=false;moving=false;timer=0;}
    void Load(){
        try{
            string[] a=io.Read().Split('|');
            // The original six-field save and the route-aware seven-field save remain readable.
            if(a.Length<6||a.Length>8)throw new FormatException();
            int nextScene=int.Parse(a[0]),nextStep=int.Parse(a[1]),nextChoice=int.Parse(a[2]);
            int nextTaken=int.Parse(a[3]),nextWrong=int.Parse(a[4]),nextMissed=int.Parse(a[5]);
            int nextRoutes=a.Length>6?int.Parse(a[6]):0;
            bool completed=a.Length==8;
            if(nextScene<0||nextScene>=Line.Count||nextRoutes<0||nextRoutes>3)throw new FormatException();
            int clues=Line.File(nextScene,nextRoutes).Length;
            int passengers=Story.Riders[Line.Stop(nextScene,nextRoutes)].Length;
            if(nextStep<0||nextStep>clues||nextChoice<0||nextChoice>passengers||
               (nextStep!=clues&&nextChoice>0))throw new FormatException();
            if(completed&&(a[7]!="1"||nextScene!=Line.Count-1||nextStep!=clues||nextChoice!=passengers))
                throw new FormatException();
            // Only replace the in-memory state after all fields have been validated.
            scene=nextScene;step=nextStep;choice=nextChoice;taken=nextTaken;
            wrong=nextWrong;missed=nextMissed;routes=nextRoutes;
            firstNight=0;rehearsal=false;cover=false;finished=false;Reset();
            if(completed){End(false);return;}
            Notify("Sefer kaydı yüklendi");
        }catch(Exception){Ask("Kayıt okunamadı","Yeni oyun başlatabilirsin.",new[]{"Geri dön"},i=>Menu(),Menu);}
    }
    void Checkpoint(){
        if(!rehearsal){
            string data=string.Join("|",new[]{scene,step,choice,taken,wrong,missed,routes});
            // Do not treat the last stop checkpoint, before the drive home, as a completed game.
            io.Save(finished?data+"|1":data);
        }
    }
    void Beep(int n){if(sound)io.Sound(n);}
    void Notify(string s){message=s;timer=3.3f;}
    void Ask(string title,string text,string[] buttons,Action<int> action,Action back=null){
        heading=title;body=text;options=buttons;selected=0;confirm=action;cancel=back;
    }
    void Tell(string title,string text,Action next=null){
        Ask(title,text,new[]{"Devam et"},i=>{if(next!=null)next();},next??(()=>{}));
    }
    void Close(){puzzle=0;options=null;cancel=null;confirm=null;}
    public void Pick(int i){
        if(!panel||i<0||i>=options.Length)return;
        Action<int> f=confirm;Close();Beep(0);f(i);
    }
    int bookPage;
    void Journal(){
        var notes=new List<string>();
        for(int i=Line.Starts[firstNight];i<=scene;i++){
            var entries=Line.File(i,routes);
            for(int j=0;j<(i==scene?step:entries.Length);j++)
                notes.Add((Line.Night(i)+1)+". gece   /   "+(Line.Turn(i)%2+1)+". tur   /   "+Story.Stops[Line.Stop(i,routes)]+"\n"+entries[j].text);
        }
        int pages=Math.Max(1,(notes.Count+1)/2);
        bookPage=Math.Max(0,Math.Min(pages-1,bookPage));
        string s=notes.Count==0?"Henüz bir gözlem yok.":string.Join("\n\n",notes.GetRange(bookPage*2,Math.Min(2,notes.Count-bookPage*2)).ToArray());
        Ask("Yolcu defteri     "+(bookPage+1)+" / "+pages,s,new[]{"Önceki sayfa","Sonraki sayfa","Kapat"},i=>{if(i!=2){bookPage+=i==0?-1:1;Journal();}},()=>{});
    }
    void Pause(){
        Ask("Mola    /    Hat 07",(rehearsal?"Gece seçimi açık. Ana kayıt değişmez.":"İlerleme her ipucunda kaydedilir.")+"\n\nN   Defter       R   Radyo       F   Minibüs       E   İncele",new[]{"Devam et","Ses   "+(sound?"Açık":"Kapalı"),"Otomatik yanaşma   "+(assist?"Açık":"Kapalı"),"Yağmur hareketi   "+(still?"Kapalı":"Açık"),"Ana menü"},i=>{
            if(i==0)return;if(i==4){Menu();return;}
            if(i==1)sound=!sound;if(i==2)assist=!assist;if(i==3)still=!still;PersistSettings();Pause();
        },()=>{});
    }
    public void Key(string k){
        if(puzzle!=0){PuzzleKey(k);return;}
        if(panel){
            if(k=="up"||k=="w")selected=(selected+options.Length-1)%options.Length;
            else if(k=="down"||k=="s")selected=(selected+1)%options.Length;
            else if(k=="return"||k=="e"||k=="space")Pick(selected);
            else if(k=="escape"&&cancel!=null){Action f=cancel;Close();f();}
            else if(k.Length==1&&k[0]>='1'&&k[0]<='5')Pick(k[0]-'1');
            return;
        }
        if(k=="escape")Pause();
        if(k=="n"){bookPage=100;Journal();}
        if(k=="m")Map();
        if(k=="r"){Beep(2);Tell("Radyo    /    87.6 MHz",Line.Radio(turn));}
        if(driving)return;
        if(k=="f"){EnterBus();return;}
        if(k=="e"||k=="return")Interact();
    }
    bool Near(int j){return Math.Abs(x-xs[j])<=38&&Math.Abs(y-ys[j])<=32;}
    bool ByBus(){return x>=216&&x<=436&&y>=191&&y<=301;}
    void EnterBus(){
        if(!inside&&!ByBus()){Notify("Minibüse yaklaş ve F’ye bas");return;}
        inside=!inside;x=335;y=inside?223:282;Beep(1);
    }
    string TaskText(){
        if(driving&&night==4&&stop==1&&!crossed)return "Kavşakta güzergâhını seç";
        if(driving)return "Sonraki durak    /    "+Story.Stops[nextStop];
        if(inside&&target!=5&&target!=6)return "F ile minibüsten in";
        if(!inside&&(target==5||target==6))return "F ile minibüse bin  ·  "+sites[target];
        if(ready)return "Minibüse yaklaş ve E ile yola çık";
        return solved?sites[target]+" ile konuş":file[step].action;
    }
    void Interact(){
        int id=target;
        if(inside&&id!=5&&id!=6){EnterBus();return;}
        if(!inside&&(id==5||id==6)){EnterBus();return;}
        if(ready){if(!ByBus()){Notify("Minibüse yaklaş");return;}driving=true;dist=speed=steer=0;Beep(1);return;}
        if(!Near(id)){
            for(int i=0;i<file.Length;i++)if(i<step&&Near(file[i].spot)&&inside==(file[i].spot==5||file[i].spot==6)){Tell(file[i].action,file[i].text);return;}
            Notify("Sarı işarete yaklaş    /    "+sites[id]);return;
        }
        if(!solved){if(!OpenPuzzle())Inspect(file[step]);return;}
        int rider=riders[choice];
        string history=night==firstNight?"":(missed&Line.Bit(night-1,rider))!=0?"“Dün beni burada bıraktın. Sonra yürüdüm.”\n\n":(wrong&Line.Bit(night-1,rider))!=0?"“Dün seninle gelmedim. Kimi aldın?”\n\n":"";Ask(Story.Names[rider],history+"“"+Line.Quote(turn,rider)+"”\n\n"+(odd?"Kapıyı açmadan önce kararını ver.":"İlk turda yolcunun alışkanlıklarını gözle."),odd?new[]{"Kapıyı aç","Yolcuyu bırak","Tekrar düşün"}:new[]{"Minibüse al"},i=>{
            if(i==2)return;
            if(i==0)taken|=1<<rider;
            if(odd){
                if(i==0&&Line.Fake(night,rider))wrong|=Line.Bit(night,rider);
                if(i==1&&!Line.Fake(night,rider))missed|=Line.Bit(night,rider);
            }
            choice++;Checkpoint();Beep(1);
            Notify(Story.Names[rider]+(i==0?" minibüse bindi":" durakta kaldı"));
        },()=>{});
    }
    void Inspect(Clue a){
        bool quiz=a.answers.Length>0;
        string evidence=a.text;
        if(night==4&&step==0&&(stop==3||stop==4)){
            bool first=Line.Position(scene)==2;
            string voice=stop==3?"Mahir: “O filmi geri sararsan boş koltuğu göreceksin. İleri oynatınca orada sen varsın.”":
                "Derya: “Çıkış kartını okutan bendim. Sen ise o sırada acilin penceresinden bakıyordun.”";
            evidence=(first?voice:"Tanık durağa geçmiş. Kapıdaki kayıtta yalnızca bir anons var.")+"\n\n"+evidence;
        }
        Ask(a.action,evidence+(quiz?"\n\n"+a.question:""),quiz?a.answers:new[]{"Deftere yaz"},i=>{
            if(quiz&&i!=a.answer){Tell("Bir ayrıntı eksik","Bu açıklama önceki gözlemle uyuşmuyor. N ile defterini açıp ipuçlarına tekrar bakabilirsin.");return;}
            step++;Checkpoint();Notify("Deftere eklendi    /    "+a.action);
        },()=>{});
    }
    static float Clamp(float a,float b,float d){return Math.Min(d,Math.Max(b,a));}
    public void Tick(float dt,float dx,float dy,bool brake){
        dt=Math.Min(.06f,dt);t+=dt;timer-=dt;if(panel)return;
        if(driving){Drive(dt,dx,dy,brake);return;}
        moving=dx!=0||dy!=0;
        if(moving)dir=dx<0?2:dx>0?1:dy>0?0:3;
        frame=moving?((int)(t*8)%2)*2:1;
        float m=dt*89*(dx*dy==0?1:.7071f);
        if(inside){x=Clamp(x+dx*m,165,478);y=223;return;}
        float nx=Clamp(x+dx*m,27,609),ny=Clamp(y+dy*m,168,311);
        if(!(nx>247&&nx<397&&y>202&&y<267))x=nx;
        if(!(x>247&&x<397&&ny>202&&ny<267))y=ny;
    }
    void Drive(float dt,float dx,float dy,bool brake){
        speed=Clamp(speed+dt*(brake||dy>0?-49:dy<0?15:-7),0,42);
        steer=Clamp(steer+dx*dt*51,-27,30);
        if(assist&&dist>121){speed=Math.Min(speed,Math.Max(5,(157-dist)*.67f));steer=Math.Min(29,steer+dt*30);}
        dist+=dt*speed*.57f;
        if(dist>=60&&night==4&&stop==1&&!crossed){
            crossed=true;speed=0;Beep(2);
            Ask("Çınaraltı   /   Yol ayrımı","İlk durakta tanıkla yüz yüze konuşacaksın. Diğer durakta bıraktığı kaydı alabilirsin. İki yol da köprüye çıkar.",new[]{"Sol   /   Salı Pazarı → Hastane","Sağ   /   Hastane → Salı Pazarı"},i=>{
                int flag=odd?2:1;
                routes=i==0?routes&~flag:routes|flag;
                Notify("Yön    /    "+Story.Stops[nextStop]+"    ·    W ile ilerle");
            });
            return;
        }
        if(dist>50&&!crossed&&!(night==4&&stop==1)){crossed=true;Beep(stop==0?3:2);Notify(stop==0?"[Kasis]   Kaşık cama üç kez vurdu.":nextStop==0?"[Radyo]   Garaj ışıkları göründü.":"[Radyo]   Sıradaki durak    /    "+Story.Stops[nextStop]);}
        if(dist>95&&!radioPlayed){radioPlayed=true;Notify(odd?"[Ayna]   Arka sırada bir gölge kıpırdadı.":"Durağa yaklaşırken sağa geç ve fren yap.");}
        if(assist&&dist>151)speed=0;
        if(dist>=143&&dist<=170&&speed<6&&steer>=8){Arrive();return;}
        if(dist>170){dist=117;speed=9;Notify("Dönüş cebindesin. D ile sağa geç ve yavaşla.");}
    }
    void Arrive(){
        if(scene==Line.Count-1){End();return;}
        scene++;step=choice=taken=0;Reset();Checkpoint();
        if(stop!=0){Notify(Story.Stops[stop]+"   /   Yolcular indi");return;}
        Beep(2);
        if(!odd){Intro();return;}
        Tell("20.12    /    Yeniden","Garajın ışıkları bir an sönüyor. Saat geri sarıyor. Radyodan kendi sesin geliyor.\n\n"+Line.Radio(turn)+"\n\nİlk turun kayıtları hâlâ defterinde. Şimdi kimi alacağına sen karar vereceksin.");
    }
    void Intro(){
        string[] prologue={"","Hasan tezgâha bir zarf bırakıyor. “Bu sabah kapının altından attılar. Üstünde senin adın yazıyor.”",
            "Büfenin camına yapışmış bir fotoğraf. Yağmurda üç parçaya ayrılmış. Bir köşesinde hiç uğramadığın bir durak var.\n\nM ile yeni güzergâhı aç.",
            "Kapıları kilitledin. Kontağı kapattın. Yine de arka sıradan üç kısa vuruş duyuluyor.",
            "Hastanedeki son nöbetçi ile eski makinist aynı geceyi hatırlıyor. Çınaraltı’nda hangisine önce gideceğini seç."};
        Tell("0"+(night+1)+"   /   "+Line.Titles[night],(night>firstNight?Report(night-1)+"\n\n":"")+prologue[night]);
    }
    string Report(int n){
        string s="";
        for(int i=0;i<Line.RiderCount(n);i++){
            int b=Line.Bit(n,i);
            if((wrong&b)!=0)s+=Story.Names[i]+" adlı yolcunun taklidi bindi. ";
            if((missed&b)!=0)s+=Story.Names[i]+" durakta kaldı. ";
        }
        return s==""?"Herkes evine ulaştı. Araç boş.":s;
    }
    void End(bool persist=true){
        finished=true;driving=false;
        if(persist)Checkpoint();
        string title=wrong!=0?"Sefer Bitmedi":missed!=0?"Boş Koltuk":"Sabah Oldu";
        string status="";
        for(int n=firstNight;n<Line.Titles.Length;n++){
            int mask=(Line.Bit(n,Line.RiderCount(n))-Line.Bit(n,0));
            status+="0"+(n+1)+"    "+Line.Titles[n]+"    /    "+(((wrong|missed)&mask)==0?"Eksiksiz":"Yarım kalan sefer")+"\n";
        }
        Ask(title,status+"\n"+(wrong!=0?"Aynada şoför koltuğunda başka biri var.":missed!=0?"Uzakta bir durak lambası hâlâ yanıyor.":"Derya’nın zarfında senin adına kesilmiş bir yolcu bileti var."),new[]{"Ana menü","Son geceyi yeniden oyna"},i=>{
            if(i==0){Menu();return;}
            scene=Line.Starts[4];step=choice=taken=routes=0;
            int keep=Line.Bit(4,0)-1;
            wrong&=keep;missed&=keep;finished=false;Reset();Checkpoint();Intro();
        });
    }
    void Map(){
        string path="";
        int first=Line.Starts[night]+(odd?Line.Length(night):0);
        for(int i=0;i<Line.Length(night);i++){
            int v=first+i;
            path+=(v==scene?"›   ":"    ")+Line.Time(v)+"     "+Story.Stops[Line.Stop(v,routes)]+(v==scene?"     •   Buradasın":"")+"\n";
        }
        Tell("Hat 07    /    "+Line.Titles[night],path+"\n"+(night==4&&Line.Position(scene)<=1?"Hastane ve pazar sırası kavşakta değişebilir.":"Son duraktan sonra garaja dön."));
    }
}
}
