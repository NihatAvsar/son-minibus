using System;
namespace Hat07 {

// Scene indices 0–11 and the first eight passenger bits belong to the original save format.
public static class Line {
    public static readonly string[] Titles={"Açık Çay","Yarım Bilet","Tabelası Sökülen Durak","Arka Sıra","Son Vardiya"};
    public static readonly int[] Starts={0,6,12,20,26,36};
    public const int Count=36;
    static readonly int[] Bits={0,4,8,14,20};
    static readonly int[][] Paths={
        new[]{0,1,2},new[]{0,1,2},new[]{0,1,3,2},new[]{0,1,2},new[]{0,1,3,4,2}
    };
    public static int Night(int visit){
        for(int i=0;i<Titles.Length;i++)if(visit<Starts[i+1])return i;
        throw new ArgumentOutOfRangeException("visit");
    }
    public static int Bit(int n,int rider){return 1<<(Bits[n]+rider);}
    public static int Length(int n){return Paths[n].Length;}
    public static int Position(int visit){
        int n=Night(visit);
        return (visit-Starts[n])%Length(n);
    }
    public static int Turn(int visit){
        int n=Night(visit);
        return n*2+(visit-Starts[n])/Length(n);
    }
    public static int Stop(int visit,int routes){
        int n=Night(visit),p=Position(visit);
        if(n==4&&(p==2||p==3)&&(routes&(1<<(Turn(visit)%2)))!=0)p=5-p;
        return Paths[n][p];
    }
    public static int RiderCount(int n){return Length(n)+1;}
    public static string Time(int visit){
        int minute=12+Position(visit)*12;
        return (20+minute/60)+"."+ (minute%60).ToString("00");
    }
    public static string Radio(int turn){
        return new[]{
            "“Gece hattı, saat 20.12. Son araç kalkmak üzere.”\n\n[Üç kısa parazit. Ses fazla tanıdık.]",
            "“Aynada gördüğün herkesi say. Bir de kendini.”\n\n[Anonsu yapan sensin.]",
            "“Tek zil çınar. İki zil köprü. Üç zil ...”\n\n[Bir çocuk konuşmaya çalışıyor.]",
            "“O bileti kimin kestiğini sorma. Şoför koltuğunun üstünde kimin adı yazıyor, ona bak.”",
            "“Salı Pazarı için manavı geç. Fırının bacasını gördüysen fazla geldin.”",
            "“Fotoğrafta gölgesi olan direği say. Yağmur yağdığında yalnızca onun dibi kuru kalır.”",
            "“Arka kapının üstündeki lambayı kapattım. İçeride kimse yok.”\n\n[Bir koltuk yayının gıcırtısı.]",
            "“Üç vuruş. Dur, dinle. Sese yaklaştıkça göstergenin ışığı artacak.”",
            "“Önce hastaneye uğrarsan Derya’yı yakalarsın. Pazarı seçersen Mahir kepengi henüz kapatmamış olur.”",
            "“Vardiya kaydını sırala. Önce çıkış, sonra çağrı, en son köprü.”"
        }[turn];
    }
    public static string Quote(int turn,int id){
        if(turn<4)return Story.Quotes[turn][id];
        return Dialogue[turn-4][id];
    }
    static readonly string[][] Dialogue={
        new[]{"Kâğıdı ıslatma. Mahir’in elinde bundan başka baskı yok.","Tenteyi bu sabah kurduk. Kırmızı hep en solda.","Fotoğrafı ters tutmadığından emin misin?","Demek eski yolun ağzını buldun.","Sinema kapandı. Tabelasını kaldırmaya elim varmadı."},
        new[]{"Bardağımı burada bırakayım. Fotoğraf sende kalsın.","Portakallar bende. Ya şu gölge?","Koltukta yer bıraktım. Çantayı dizime alırım.","Bak, anahtar gişenin kilidine hâlâ uyuyor.","Kâğıttaki küçük çocuğu tanıdın mı?"},
        new[]{"Şu kaşığı bana uzatıver. Bir tanesi eksik.","Yaylar ses yapar. Epey eskidi bu araba.","Neden sayıyorsun? Dört sıra işte.","Biletleri saydım. Fazladan bir koltuk yok."},
        new[]{"Elim boş. Duyduğun o ses benden mi geliyor?","Elimi silince leke çıkıyor. İstersen bak.","Arka kapıyı bana bırak. Ben zaten içerideyim.","O kaşığın sapına ben kazıdım adını."},
        new[]{"Sabah nöbetten çıkan kız bazen burada uyuyakalır.","Hangi yoldan dönersen dön, emaneti köprüye yetiştir.","Ben saate bakmam. Hastanenin zili yeter.","Nöbet kaydı sende mi?","Şu filmi Derya’ya teslim edebilir misin?","Ben yürürüm dedim. Mahir ısrar etti."},
        new[]{"Benim için çay koyma. Bu gece son kez biniyorum.","Saat doğruysa beni zaten gördün.","Hastanenin ışığı iki kez yandı. Sen de gördün mü?","Benim sesimi duyunca sakın durma.","Beni o kareden çıkarabilir misin?","O akşam da buradaydın. Ama direksiyonda değildin."}
    };
    public static bool Fake(int night,int id){
        if(night<2)return Story.FalseRider(night,id);
        return night==2?id==1:night==3?id==2:id==3||id==4;
    }
    public static Clue[] File(int visit,int routes){
        if(visit<12)return Story.Cases[visit];
        if(visit<26)return More[visit-12];
        return Vardiya[Turn(visit)%2*5+Stop(visit,routes)];
    }
    static Clue C(int spot,string name,string text){return new Clue(spot,name,text);}
    static readonly Clue[][] More={
        new[]{
            C(0,"Hasan’dan fotoğrafı al","“Dün gece büfenin altında buldum. Salı Pazarı yazıyor arkasında. Pazarda hiç durak olmadı ki.” Yağmur, fotoğrafı üç parçaya ayırmış."),
            C(3,"Nermin’e tarihi sor","“Kırmızı tenteyi annem dikmişti. Soldaki manav için. Fırın öbür uçtaydı.” Sağ alt köşede 1998 yazıyor."),
            C(2,"Dolaptan negatifleri çıkar","Küçük zarfta iki negatif ve bir pirinç vida var. Vidada kurumuş yeşil boya kalmış.")},
        new[]{
            C(4,"Selma’ya negatifleri göster","“Bak, iki dükkânın arasında durak camı var. Solunda manav, sağında fırın. Ama yazılar silinmiş.”"),
            C(3,"Emin’in tezgâhına bak","Gölgesi ayağına bağlı. Portakalları torbaya doldurdukça kolunun gölgesi de hareket ediyor."),
            C(1,"Eski hat çizgisini takip et","Çınaraltı’ndan çıkınca sola, Salı Pazarı’na. Çizginin sonunda üstü kazınmış bir dönüş cebi var.")},
        new[]{
            C(3,"Mahir’in baskısını incele","Mahir eski sinemanın makinisti. “Fotoğrafı ben çektim. Yolun karşısından. O gece tabelayı söktüler.”"),
            C(0,"Manavın tentesine bak","Tenteden sarkan sarı ampuller sol kenarı aydınlatıyor. Fotoğrafın ortasında cam bir sundurma vardı."),
            C(2,"Fırının yönünü belirle","Fırının turuncu bacası sağ köşede. Mahir fotoğrafı tezgâha seriyor. “Şunları bir sıraya dizsek…”"),
            C(1,"Fotoğrafı birleştir","Parçalar birleşti. Sundurmanın dibindeki çift cıvata ve manavın sarı lambaları aynı kareye girdi.")},
        new[]{
            C(0,"Gişede eski bileti ara","Yazı güçlükle okunuyor. KÖPRÜ – PAZAR / 22.10. Son geçiş 1998."),
            C(3,"Cemil’den güzergâhı dinle","“Yol değişince durağı kaldırdılar. Ama bankın ayakları orada durur. İki pirinç vida.”"),
            C(6,"Aynadaki ışıkları say","Arkadaki sarı ışıklar tek tek sönüyor. Sonuncusu sönmeden garajın kapısındasın.")},
        new[]{
            C(3,"Fotoğrafı Nermin’e geri ver","Nermin baskıyı avucunda düzeltiyor. “Bu annemin dikişi. Şu sökük bile aynı.”"),
            C(1,"Silinen durağı bul","Panoda artık Salı Pazarı yazmıyor. Fakat sende duran eski biletin mürekkebi hâlâ taze."),
            C(0,"Hasan’a ışıkları sor","“Sarı ampulleri ben sattım. Hepsi manavın önünde.”")},
        new[]{
            C(3,"Emin’den bir portakal iste","Emin portakalı sana atıyor. Gölgesi ise iki elini cebine sokuyor."),
            C(4,"Selma’nın gölgesine bak","Selma kolunu kaldırıyor. Tek lamba altında gölgesi kolunu kaldırıyor. Emin’inki hâlâ hareketsiz."),
            C(0,"Lambayı kapatıp aç","Büfeci ışığı söndürüyor. Karanlıkta Emin’in gölgesi duvarda kalıyor.")},
        new[]{
            C(3,"Mahir’den baskıyı iste","Mahir cebinden yıpranmış baskıyı çıkarıyor. Gölgesi onunla birlikte eğiliyor. “Tabelayı boş ver. Zemine bak.”"),
            C(2,"Fırın önündeki vidayı incele","Sağda bir tek paslı demir vida var. Sarı ampuller soldaki manavın önünde."),
            C(1,"Gerçek durağı işaretle","Sundurmanın dibinde iki pirinç vida. Aralarındaki okun ucu eski dönüş cebini gösteriyor."),
            C(5,"Koltuğun altındaki levhayı al","Yeşil boya dökülüyor. Levhanın arkasına birisi “07 • ESKİ DÖNÜŞ” kazımış.")},
        new[]{
            C(3,"Cemil’e levhayı göster","“Ben bunu suya attım.” Cemil’in gölgesi levhayı tuttuğu elini bırakmıyor."),
            C(0,"Anahtarı dene","Anahtar tek dönüşte kilidi açıyor. İçeride köprüden garaja uzanan ikinci bir yolun haritası var."),
            C(2,"Kıyıdaki oku eşleştir","Ok, köprünün altındaki kapalı cebe bakıyor. İçeriden bir kaşık sesi geliyor.")},
        new[]{
            C(3,"Nermin’e kaşığı uzat","Kaşığın sapında küçük bir N var. Nermin onu Hasan’a veriyor. “Bu akşam cam bardak taşımayacağım.”"),
            C(0,"Kaşığı çekmeceye koy","Çekmeceyi kapatıp mühürlüyorsun. Hasan mührün üzerine 20.12 yazıyor."),
            C(5,"Koltuk yaylarını dinle","Dört koltukta da eski bir yay sesi. Metal sesi yok. Döşemenin altında boydan boya uzanan bir kablo var.")},
        new[]{
            C(3,"Emin’in kasasını kaldır","Kasada bir anahtar sesi var. Emin anahtarı çıkarıp masaya koyunca ses kesiliyor."),
            C(4,"Selma’ya kapıyı açtır","Selma dışarıdan kapıyı çekiyor. Kapı rayındaki su avucuna akıyor."),
            C(2,"Saatçiden stetoskopu al","“Yayların altını bununla dinle. Ses yükseldikçe göstergedeki çizgi uzar.”")},
        new[]{
            C(3,"Cemil’den tutanağı al","Cemil’in defterinde bir not var. “Üç vuruş duyarsan önce eşyayı ara.”"),
            C(5,"Kabloyu takip et","Arka sıradaki kablo boşta. Minibüsün elektriğini kessen de bir yerden incecik çınlama geliyor."),
            C(6,"Aynadan koridoru say","Dört çift koltuk. Hepsi boş. Yalnızca bir başlık, birinin omzuna yaslanmış gibi eğik.")},
        new[]{
            C(0,"Çekmecenin mührünü kontrol et","20.12 yazısı yerinde. Camın arkasında N harfli kaşığı görebiliyorsun."),
            C(3,"Nermin’in ellerine bak","İki eli de boş. Nermin konuşurken arkadan üç kez metal sesi geliyor."),
            C(5,"Koridorda sesin kaynağını bul","Döşemeyi kaldırdın. N harfli ikinci bir kaşık, hiçbir yere değmeden titriyor."),
            C(6,"Aynadaki sesi sınamak için bekle","Kaşığı bezle sarınca ses kesiliyor. Nermin dışarıda, çekmece hâlâ mühürlü.")},
        new[]{
            C(4,"Selma’dan kapıyı çekmesini iste","Selma iki adım geride. Eli kıpırdamadan iç kapı kolu aşağı iniyor."),
            C(3,"Emin’in anahtarını kontrol et","Anahtarı tezgâha vurunca ses cama çarpıyor. Elini durdurunca ses kesiliyor."),
            C(6,"İç kapının yansımasını izle","Aynada Selma içeriden kapıya asılıyor. Dışarıdaki Selma’nın kolları iki yanında. İkisi de aynı anda konuşuyor.")},
        new[]{
            C(3,"Kaşığın sapını Cemil’e göster","Cemil “N” harfine parmağını sürünce siyah boya eline bulaşıyor. “Ben kazımıştım, boyamamıştım.”"),
            C(2,"Sahte kaşığı suya tut","Boya dağılıyor. Altında hastanenin eski amblemi beliriyor."),
            C(0,"Nöbet listesini aç","Derya. Gece vardiyası. Karşısına mavi kalemle yazılmış tek kelime var. “Tanık.”")}
    };
    static readonly Clue[][] Vardiya={
        new[]{C(0,"Nöbet mektubunu al","Derya çağrı kâğıdını ikiye bölmüş. Bir yarısı pazardaki makinistte. Diğeri hastanede."),C(3,"Nermin’e çağrıyı sor","“Kimin önce konuştuğunu bilemem. Ama önce çıkış zili çaldı.”")},
        new[]{C(3,"Emin’den pazar saatini öğren","“Mahir ilk araç geçince kepengi indirir. Sonra filmi kapı altına bırakır.”"),C(4,"Selma’dan nöbet saatini öğren","“Derya da ilk zilde nöbeti devreder. Geç kalırsan kapıdaki kaydı dinle.”"),C(1,"İki yolun tarifini al","Kavşakta seçtiğin ilk durakta tanığı, ikinci durakta bıraktığı kaydı bulacaksın. İki yol da köprüye çıkar.")},
        new[]{C(3,"Cemil’in fişine bak","Köprüdeki son damga 21.00. Kâğıdın arkasında bir çocuk el yazısıyla adını yazmış."),C(0,"Zamanları gişeye kaydet","Çıkış, telefon ve köprü. Bu sırayı kaybetme. Kasetleri artık etiketlerine göre tanıyamayacaksın.")},
        new[]{C(0,"Mahir’in film kutusunu bul","Kutunun üstünde 20.48 yazıyor. Mahir telefonda “Köprüye gidiyor” diyor."),C(3,"Mahir’in filmine ışık tut","Üç karede de Mahir’in eli, makaranın döndüğü yönde ilerliyor.")},
        new[]{C(2,"Nöbet çizelgesini oku","Derya kartını 20.36’da okutmuş. Çıkış zilini telefon sesinden önce duyuyorsun."),C(3,"Derya’nın kartını incele","Resimdeki kadın sana bakıyor. Plastik kart bükülünce resim de bükülüyor.")},
        new[]{C(3,"Nermin’den anahtarı al","Avucunda anahtarın dişleri iz bırakmış. Nermin elini açınca iz yavaşça kayboluyor."),C(0,"Boş kasetleri say","Üç etiketsiz kayıt. Hasan ilkine bir zil, ikincisine bir telefon, sonuncusuna bir damga çizmiş.")},
        new[]{C(4,"Selma’nın saatini dinle","Sarkacı sen durdurunca ses kesiliyor."),C(3,"Emin’in filmini çevir","Elindeki makaranın gölgesi duvarda aynı hızla dönüyor."),C(1,"Yol ayrımını incele","Eski yön levhası tersine çevrilmiş. Bu turda diğer tanığı önce görme şansın var.")},
        new[]{C(3,"Cemil’den son fişi iste","Damga izini fişin üstünde görüyorsun. Cemil’in elindeki mühürse hâlâ havada."),C(0,"Mührü tezgâhta dene","Sen mührü bastırınca kâğıtta yeni bir iz oluşuyor. Cemil elini kaldırınca onun damgası geriye doğru siliniyor."),C(6,"Üç kaydı sıraya koy","Zil, telefon, damga. Kayıtların arasından Derya’nın sesi duyuluyor. “O gece seni gördüm. En arka koltuktaydın.”")},
        new[]{C(0,"Projektörü durdur","Motor susuyor. Makara dönmüyor. Perdede Mahir başını çeviriyor."),C(3,"Mahir’in elini kontrol et","Eli hareketsiz. Perdedeki Mahir hâlâ makarayı sarıyor. Projektörün fişi cebinde.")},
        new[]{C(2,"Kart okuyucuyu kontrol et","Derya’nın kartını çıkarınca ışık sönüyor. Takınca aynı numara tekrar beliriyor."),C(3,"Derya’nın kaydını dinle","“Köprüdeki adamın mührü kâğıda hiç değmedi. Yolcu listesinin son satırını da sen doldurdun.”")}
    };
}
}
