using System;
using System.Collections.Generic;
using System.Globalization;

namespace Hat07 {
public interface IStage {
    void Sprite(int u,int v,int w,int h,int x,int y,int width,int height);
    void Fill(int x,int y,int w,int h,uint rgba);
    void Write(string value,int x,int y,int w,int h,int px,uint color,bool center=false);
    string Read();
    void Save(string data);
    void Sound(int id);
}
public partial class Shift {
    readonly IStage io;
    public int scene,step,choice,taken,wrong,missed;
    public int stop {get{return scene%3;}}
    public int turn {get{return scene/3;}}
    public int night {get{return scene/6;}}
    public bool odd {get{return turn%2!=0;}}
    Clue[] file {get{return Story.Cases[scene];}}
    int[] riders {get{return Story.Riders[stop];}}
    bool solved {get{return step==file.Length;}}
    bool ready {get{return solved && choice==riders.Length;}}
    int target {get{return !solved?file[step].spot:ready?7:3+choice;}}
    readonly int[] xs={120,334,505,227,421,196,456,333};
    readonly int[] ys={176,177,176,195,199,223,223,269};
    string[] sites {get{return new[]{"Tezgâh","Durak panosu",new[]{"Emanet","Saatçi","Korkuluk"}[stop],Story.Names[riders[0]],stop==1?"Selma":"","Arka sıra","İç ayna","Minibüs"};}}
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
    public Shift(IStage output) {io=output;Menu();}
    public void Menu(){
        cover=true;driving=false;inside=false;finished=false;
        bool save=!String.IsNullOrEmpty(io.Read());
        Ask("","",save?new[]{"Kaldığın yerden","Yeni oyun","Nasıl oynanır?"}:new[]{"Geceye başla","Nasıl oynanır?"},i=>{
            if(save&&i==0){Load();return;}
            if(i==(save?1:0)){
                if(save)Ask("Yeni oyun","Mevcut sefer kaydı değişecek.",new[]{"Vazgeç","Yeni oyun başlat"},k=>{if(k==1)Start();else Menu();},Menu);
                else Start();
            }else Help(Menu);
        });
    }
    void Help(Action back){
        Ask("Hat 07   /   Şoför el kitabı","WASD veya oklarla yürü. Sarı işaretin yanına gel ve E’ye bas. Minibüsün önünde F ile içeri gir veya dışarı çık. İçeride koridor boyunca yürü.\n\nYolcuların işlemleri bitince minibüsün yanında E ile yola çık. W gaz, S veya boşluk fren. Durak çizgisinde yavaşla. N defter, R radyo, Esc ayarlar. Seçimler için oklar ve Enter ya da fare.",new[]{"Geri dön"},i=>back(),back);
    }
    public void Start(){
        scene=step=choice=taken=wrong=missed=0;cover=false;finished=false;Close();Reset();Checkpoint();
        Tell("01    /    Açık Çay","Yağmur akşama doğru başladı. Hasan büfenin ışığını senin için açık bırakmış.\n\n“Şoför, çay soğuyor!”\n\nSarı işarete doğru yürü. Tezgâhta E’ye bas.");
    }
    void Reset(){x=300;y=289;dir=3;inside=driving=false;dist=steer=speed=0;crossed=radioPlayed=false;moving=false;timer=0;}
    void Load(){
        try{
            string[] a=io.Read().Split('|');scene=int.Parse(a[0]);step=int.Parse(a[1]);choice=int.Parse(a[2]);taken=int.Parse(a[3]);wrong=int.Parse(a[4]);missed=int.Parse(a[5]);
            if(scene<0||scene>=12||step<0||step>file.Length||choice<0||choice>riders.Length)throw new FormatException();
            cover=false;Reset();Notify("Sefer kaydı yüklendi");
        }catch(Exception){Ask("Kayıt okunamadı","Yeni oyun başlatabilirsin.",new[]{"Geri dön"},i=>Menu(),Menu);}
    }
    void Checkpoint(){io.Save(string.Join("|",new[]{scene,step,choice,taken,wrong,missed}));}
    void Beep(int n){if(sound)io.Sound(n);}
    void Notify(string s){message=s;timer=3.3f;}
    void Ask(string title,string text,string[] buttons,Action<int> action,Action back=null){
        heading=title;body=text;options=buttons;selected=0;confirm=action;cancel=back;
    }
    void Tell(string title,string text,Action next=null){
        Ask(title,text,new[]{"Devam et"},i=>{if(next!=null)next();},next??(()=>{}));
    }
    void Close(){options=null;cancel=null;confirm=null;}
    public void Pick(int i){
        if(!panel||i<0||i>=options.Length)return;
        Action<int> f=confirm;Close();Beep(0);f(i);
    }
    int bookPage;
    void Journal(){
        var notes=new List<string>();
        for(int i=0;i<=scene;i++)for(int j=0;j<(i==scene?step:Story.Cases[i].Length);j++)
            notes.Add((i/6+1)+". gece   /   "+(i/3%2+1)+". tur   /   "+Story.Stops[i%3]+"\n"+Story.Cases[i][j].text);
        int pages=Math.Max(1,(notes.Count+1)/2);
        bookPage=Math.Max(0,Math.Min(pages-1,bookPage));
        string s=notes.Count==0?"Henüz bir gözlem yok.":string.Join("\n\n",notes.GetRange(bookPage*2,Math.Min(2,notes.Count-bookPage*2)).ToArray());
        Ask("Yolcu defteri     "+(bookPage+1)+" / "+pages,s,new[]{"Önceki sayfa","Sonraki sayfa","Kapat"},i=>{if(i!=2){bookPage+=i==0?-1:1;Journal();}},()=>{});
    }
    void Pause(){
        Ask("Mola    /    Hat 07","Her ipucundan sonra kayıt alınır. Yolda çıkarsan son duraktan devam edersin.\n\nN   Defter       R   Radyo       F   Minibüs       E   İncele",new[]{"Devam et","Ses   "+(sound?"Açık":"Kapalı"),"Otomatik yanaşma   "+(assist?"Açık":"Kapalı"),"Yağmur hareketi   "+(still?"Kapalı":"Açık"),"Ana menü"},i=>{
            if(i==0)return;if(i==4){Menu();return;}
            if(i==1)sound=!sound;if(i==2)assist=!assist;if(i==3)still=!still;Pause();
        },()=>{});
    }
    public void Key(string k){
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
        if(k=="r"){Beep(2);Tell("Radyo    /    87.6 MHz",new[]{"“Gece hattı, saat 20.12. Son araç kalkmak üzere.”\n\n[Üç kısa parazit. Ses fazla tanıdık.]","“Aynada gördüğün herkesi say. Bir de kendini.”\n\n[Anonsu yapan sensin.]","“Tek zil çınar. İki zil köprü. Üç zil ...”\n\n[Bir çocuk konuşmaya çalışıyor.]","“O bileti kimin kestiğini sorma. Şoför koltuğunun üstünde kimin adı yazıyor, ona bak.”"}[turn]);}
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
        if(driving)return "Sonraki durak    /    "+Story.Stops[(stop+1)%3];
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
        if(!solved){Inspect(file[step]);return;}
        int rider=riders[choice];
        string history=night==0?"":(missed&(1<<rider))!=0?"“Dün beni burada bıraktın. Sonra yürüdüm.”\n\n":(wrong&(1<<rider))!=0?"“Dün seninle gelmedim. Kimi aldın?”\n\n":"";Ask(Story.Names[rider],history+"“"+Story.Quotes[turn][rider]+"”\n\n"+(odd?"Kapıyı açmadan önce kararını ver.":"İlk turda yolcunun alışkanlıklarını gözle."),odd?new[]{"Kapıyı aç","Yolcuyu bırak","Tekrar düşün"}:new[]{"Minibüse al"},i=>{
            if(i==2)return;
            if(i==0)taken|=1<<rider;
            if(odd){
                if(i==0&&Story.FalseRider(night,rider))wrong|=1<<(night*4+rider);
                if(i==1&&!Story.FalseRider(night,rider))missed|=1<<(night*4+rider);
            }
            choice++;Checkpoint();Beep(1);
            Notify(Story.Names[rider]+(i==0?" minibüse bindi":" durakta kaldı"));
        },()=>{});
    }
    void Inspect(Clue a){
        bool quiz=a.answers.Length>0;
        Ask(a.action,a.text+(quiz?"\n\n"+a.question:""),quiz?a.answers:new[]{"Deftere yaz"},i=>{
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
        if(dist>50&&!crossed){crossed=true;Beep(stop==0?3:2);Notify(stop==0?"[Kasis]   Kaşık cama üç kez vurdu.":stop==1?"[Radyo]   Taş Köprü’ye iki zil kaldı.":"[Radyo]   Garaj ışıkları göründü.");}
        if(dist>95&&!radioPlayed){radioPlayed=true;Notify(odd?"[Ayna]   Arka sırada bir gölge kıpırdadı.":"Durağa yaklaşırken sağa geç ve fren yap.");}
        if(assist&&dist>151)speed=0;
        if(dist>=143&&dist<=170&&speed<6&&steer>=8){Arrive();return;}
        if(dist>170){dist=117;speed=9;Notify("Dönüş cebindesin. D ile sağa geç ve yavaşla.");}
    }
    void Arrive(){
        if(scene==11){End();return;}
        scene++;step=choice=0;Reset();
        if(stop==0)taken=0;
        Checkpoint();
        if(stop!=0){Notify(Story.Stops[stop]+"   /   Yolcular indi");taken=0;Checkpoint();return;}
        Beep(2);
        if(turn==2){
            string report=Report(0);
            Tell("02   /   Yarım Bilet",report+"\n\nErtesi akşam. Hasan tezgâha bir zarf bırakıyor. “Bu sabah kapının altından attılar. Üstünde senin adın yazıyor.”");
        }else Tell("20.12    /    Yeniden","Garajın ışıkları bir an sönüyor. Saat geri sarıyor. Radyodan kendi sesin geliyor.\n\n“"+(night==0?"Son araç kalkmak üzere.":"Bu kez camın öbür tarafına bak.")+"”\n\nİlk turun kayıtları hâlâ defterinde. Şimdi kimi alacağına sen karar vereceksin.");
    }
    string Report(int n){
        string s="";
        for(int i=0;i<4;i++){
            int b=1<<(n*4+i);
            if((wrong&b)!=0)s+=Story.Names[i]+"’in taklidi araca bindi. ";
            if((missed&b)!=0)s+=Story.Names[i]+" durakta kaldı. ";
        }
        return s==""?"Herkes evine ulaştı. Araç boş.":s;
    }
    void End(){
        finished=true;driving=false;
        string title=wrong!=0?"Sefer Bitmedi":missed!=0?"Boş Koltuk":"Sabah Oldu";
        Ask(title,"Birinci gece   /   "+Report(0)+"\n\nİkinci gece   /   "+Report(1)+"\n\n"+(wrong!=0?"Aynada kendi koltuğunu görüyorsun. Orada başka biri var.":missed!=0?"Büfe açılırken uzakta bir durak lambası hâlâ yanıyor.":"Çaydan ilk buhar yükseliyor. Bu kez doğru yöne.")+"\n\nİki gecelik bölüm tamamlandı.",new[]{"Ana menü","İkinci geceyi yeniden oyna"},i=>{if(i==0){Menu();return;}scene=6;step=choice=taken=0;wrong&=15;missed&=15;finished=false;Reset();Checkpoint();});
    }
}
}

