using System;

namespace Hat07 {
public class Clue {
    public int spot;
    public string action,text,question;
    public string[] answers;
    public int answer;
    public Clue(int point,string name,string message,string challenge="",int right=0,params string[] options) {
        spot=point;action=name;text=message;question=challenge;answer=right;answers=options;
    }
}
public static class Story {
    public static string[] Stops={"Eski Garaj","Çınaraltı","Taş Köprü","Salı Pazarı","Devlet Hastanesi"};
    public static string[] Names={"Nermin","Emin","Selma","Cemil","Mahir","Derya"};
    public static int[][] Riders={new[]{0},new[]{1,2},new[]{3},new[]{4},new[]{5}};
    public static string[][] Quotes={
        new[]{"Bir açık çay kaldı. Eve kadar dökmeden götürebilirsem iyi.","Portakalları koltuğa koyma. Dizimde taşırım.","Saatim babamdan kaldı. Tamire götürdüm ama içeri giremedim.","Biletin yarısı bende kalsın. Ya geri dönmek istersem?"},
        new[]{"Sür şoför. Şu kasisi ikimiz de biliyoruz.","İki tane kaldı. İstersen büfeciye sor.","Sen gelmeden önce de bu saati sordun. Üstelik aynı cümleyle.","Biletimi ona verme. Ben buradayım."},
        new[]{"Dün akşam gişeye bıraktığın şeyi getirdim.","Dünkü fileyi unut. Bugün sana başka bir emanetim var.","Bir saati kimse görmüyorsa çalıştığını nasıl anlarsın?","Yirmi senedir gişenin ışığını ilk kez yanarken görüyorum."},
        new[]{"Bardak boş diye beni burada bırakacak mısın?","Para üstünü almamışım. Dükkâna sorar mısın?","Bileğime bakma. Ses oradan gelmiyor.","Bu kez bileti sana ben vereceğim. Camı aç yeter."}
    };
    // 0 shop, 1 shelter, 2 right landmark, 3-4 passengers, 5 rear seat, 6 mirror.
    public static Clue[][] Cases={
        new[]{
            new Clue(0,"Büfeden anahtarı al","Hasan: “07 senin. Çayı da al. Nermin abla şekersiz içer. Önce çizelgeye imza atmayı unutma.”"),
            new Clue(1,"Çizelgeyi imzala","Kalkış 20.12. Çınaraltı 20.24. Taş Köprü 20.36. Dönüş satırında senden önce atılmış bir imza var. Mürekkep hâlâ yaş."),
            new Clue(3,"Nermin’e çayı ver","Nermin bardağı avuçlarının arasına alıyor. Açık çayın buharı yukarı süzülüyor. Kaşık camın içinde hareketsiz."),
            new Clue(6,"İç aynayı ayarla","Aynada sağ arka koltuk ve kapı aynı anda görünüyor. Nermin üç parmağını kaldırıyor. Yansıması da onu izliyor.")},
        new[]{
            new Clue(3,"Emin’in filesini incele","İki portakal var. Emin yere bakıyor. “Bir tanesi duraktan yuvarlandı. Saatçinin önüne doğru gitti.”"),
            new Clue(2,"Kasanın altına bak","Sırılsıklam bir portakal. Kabuğunda küçük bir yaprak var."),
            new Clue(3,"Portakalı geri ver","File iyice ağırlaşıyor. Emin’in kolu aşağı iniyor.","Filede şimdi kaç portakal var?",1,"İki","Üç","Dört"),
            new Clue(4,"Selma’nın saatini incele","Akrep sekizin az ilerisinde. Yelkovan on ikinci dakikada. Saniye kolu hiç kıpırdamıyor."),
            new Clue(1,"Durak saatiyle karşılaştır","Dijital durak saati 20.24’ü gösteriyor. Selma’nın saati ise 20.12’de durmuş.","İki saat arasında kaç dakika var?",2,"Dört","Yirmi dört","On iki")},
        new[]{
            new Clue(0,"Gişenin kepengini kaldır","Kepenk sıkışmış. Altından bir koçan görünüyor. Son bilet numarası 0712."),
            new Clue(3,"Cemil’den yarım bileti al","Cemil sağ eliyle bileti yırtıyor. Üstte bir oyuk, altta iki diş. Sol yarısı sende."),
            new Clue(2,"Köprü camını incele","Camda Cemil’in eli tam onunla birlikte kalkıyor. Suyun üstünde iki ayrı minibüsün farları titriyor."),
            new Clue(5,"Koltuk altındaki koçanı aç","Üç parça var. Soldaki parçanın üstte bir oyuğu, altta iki dişi vardı.","Hangi sağ kenar boşlukları tamamlar?",0,"Üstte bir diş, altta iki oyuk","Üç düz diş","Üstte bir oyuk, altta iki diş")},
        new[]{
            new Clue(1,"Yeni çizelgeyi oku","Saat yeniden 20.12. İkinci imzanın altında küçük bir not var. “Önce içeriyi dinle.”"),
            new Clue(5,"Arka koltuğu kontrol et","Araç duruyor. Arka sıradan üç vuruş geliyor. Koltuğun altı boş. Ses açık havalandırmadan geliyor."),
            new Clue(3,"Bardağa yakından bak","Bardak boş. Nermin’in elindeki kaşık hiç oynamadan cama üç kere vuruyor."),
            new Clue(0,"Hasan’a kasisi sor","“Kasis garaj çıkışından yüz metre sonra. Olduğun yerde o ses çıkmaz.”","İlk seferde kaşık ne zaman vurdu?",2,"Kontak kapalıyken","Kapı açılınca","Kasisin üzerinde")},
        new[]{
            new Clue(3,"Fileyi yeniden say","İki portakal. Emin ıslak parmaklarını gösteriyor. “Birini Hasan’ın kardeşine bıraktım.”"),
            new Clue(0,"Büfedeki tabağı incele","Masanın üstünde tek portakal. Kabuğunda küçük bir yaprak var. Büfeci Emin’e teşekkür ediyor."),
            new Clue(4,"Selma’ya saati sor","Saat 20.12’de duruyor. Camdaki yansımasında da saniye kolu sabit."),
            new Clue(2,"Saatçiye danış","“O saatin zembereğini söktüm ben. Çalışırsa getir bana.”","Hangi değişimin bir tanığı var?",0,"Eksik portakalın","Duran araçtaki kaşık sesinin","Geri dönen zamanın")},
        new[]{
            new Clue(2,"Camın önünde bekle","Cemil’in eli aşağıda. Yansıması ise elinde biletiyle kapıya doğru geliyor."),
            new Clue(3,"Cemil’den elini kaldırmasını iste","Cemil elini kaldırdığında hemen önündeki camda ikinci bir el de onunla beraber kalkıyor. İlk el hâlâ havada."),
            new Clue(6,"Aynadan gişeye bak","Aynanın kenarında fazladan bir adam görünüyor. Cemil’in arkasında, gişenin iç tarafında."),
            new Clue(0,"Bileti ışığa tut","Cemil’in parçası sendekiyle tam örtüşüyor. Gişedekinin iki eli de boş.","Hangi hareket açıklanamıyor?",1,"Cemil’in elini kaldırması","İlk elin havada kalması","Biletin yırtılması")},
        new[]{
            new Clue(0,"Hasan’dan emaneti al","Bir zarf ve gişe anahtarı. Zarfta senin imzan var. “Saatleri değil, biletleri sırala.”"),
            new Clue(3,"Nermin’e zarfı göster","“Dün akşam bunu bana verdin. Ama direksiyonda Rıza vardı.” Nermin’in çantasında kaşık yok."),
            new Clue(2,"Emanet dolabını aç","İki fiş buldun. 0711 numarada Çınaraltı, 0713 numarada Eski Garaj yazıyor."),
            new Clue(1,"Aradaki fişi belirle","Biletler durak sırasına göre kesilmiş. Dün son bilet gişedeydi.","0712 hangi durakta kesildi?",1,"Eski Garaj","Taş Köprü","Çınaraltı")},
        new[]{
            new Clue(4,"Selma’nın eski fotoğrafına bak","Fotoğrafta saatçi solda, çınar sağda. Tabelalardaki bütün harfler tersten okunuyor."),
            new Clue(2,"Saatçinin vitrinini incele","Camda büfenin tabelasını ters görüyorsun. Fotoğraf aynı camın önünden çekilmiş."),
            new Clue(3,"Emin’den makara kutusunu al","“Bu makarayı gişede dinle. Etikete bakma, ilk anonsu ben kaydettim.”"),
            new Clue(5,"Kutuyu arka sırada aç","İçinde küçük bir kâğıt. “Durakta gördüğünün tersini, camda gördüğünün aslını ara.”","Fotoğrafta saatçi neden solda?",2,"Dükkân taşındı","Saat bozuldu","Fotoğraf bir yansıma")},
        new[]{
            new Clue(0,"Gişeyi anahtarla aç","Makara dönüyor. Çınaraltı’nda tek zil. Köprüde iki. Garajda üç. Sonra bir çocuk “Abi burada ineceğim” diyor."),
            new Clue(2,"Korkulukta numarayı bul","Pirinç plakada 12 yazıyor. Altındaki iki çizik de aynı yöne bakıyor."),
            new Clue(3,"Cemil’e çocuğu sor","“O gece onu almadık ki nasıl insin?” Avucuna iki çentikli 0712 numaralı bileti bırakıyor."),
            new Clue(1,"Zil kodunu çöz","Boş fişin arkasında iki çizik var.","Hangi anonsu yeniden dinlemelisin?",0,"İki zil · Taş Köprü","Üç zil · Garaj","Tek zil · Çınaraltı")},
        new[]{
            new Clue(3,"Nermin’in boş bardağına bak","“Çay içmedim bu akşam.” Ellerini açıyor. Bu kez kaşık da yok."),
            new Clue(0,"Çay hesabını kontrol et","Hasan’ın defterinde bugün Nermin’e ait tek kalem var. Bir şişe su."),
            new Clue(5,"Sesin kaynağını ara","Koltukta makara kutusu var. Şeridi elle çevirince üç vuruşu duyuyorsun. Çevirmeyi bırakınca susuyor."),
            new Clue(6,"Aynayı arka sıraya çevir","Kutunun üzerindeki küçük hoparlör titriyor.","Vuruşlar nereden geldi?",1,"Nermin’in bardağından","Makara kutusundan","Kasisin altından")},
        new[]{
            new Clue(3,"Emin’in parasını al","Emin madeni parayı uzatıyor. Parmaklarını açınca para yere düşmek yerine yukarı kayıyor."),
            new Clue(0,"Büfeciye bozukluğu sor","“Biraz önce bozdurdum. Hepsi normaldi.” Tezgâhtaki parayı yere bırakıyorsun. Taşa çarpıyor."),
            new Clue(4,"Selma’nın bileğine bak","Saat 20.12’de. Tıkırtı var. Selma camı işaret ediyor."),
            new Clue(2,"Saatçinin duvarını kontrol et","Duvar saatinin sarkacını durdurunca tıkırtı kesiliyor. Selma’nın saati hiç çalışmadı.","Hangi olayın ikinci bir açıklaması yok?",2,"Bilekteki saat","Duyduğun tıkırtı","Yukarı giden para")},
        new[]{
            new Clue(3,"Cemil’in biletini al","Cemil bileti kapalı camın içinden uzatıyor. Camın yüzeyinde tek bir damla kıpırdamıyor."),
            new Clue(2,"Biletin damgasını oku","0712. Kâğıt kuru. Alt kenarda üç çentik var. Yırtığı sendeki parçaya uymuyor."),
            new Clue(0,"Makarayı geriye sar","İki zil, çocuk sesi, sonra kapı. Arka planda bir adam “Cemil gişeden çıkmadı” diyor."),
            new Clue(1,"Gişe kayıt defterini kontrol et","Son satırın altında iki çentik var. Garajın damgasında ise üç."),
            new Clue(6,"Aynada iki parçayı birleştir","Aynada çentikler kayboluyor. Elindeki biletler hâlâ birbirine uymuyor.","Köprüdeki gerçek bilette kaç çentik olmalı?",1,"Üç","İki","Bir")}
    };
    public static bool FalseRider(int night,int id) {return night==0?id==0:id==1||id==3;}
}
}

