# Son Minibüs | Hat 07

Saat 20.12. Osmaniye’den esinlenen bir ilçede son minibüsü sürüyorsun. Garaja döndüğünde saat yine 20.12’yi gösteriyor. Aynı yolcular kapıda bekliyor. Bu kez kimi alacaksın?

**Son Minibüs**, Unity 6 ve C# ile geliştirilen Türkçe bir psikolojik gerilim oyunu. İki gecelik prototipte durakları araştır, ilk turda gördüklerini defterine kaydet ve ikinci turda yolcuların anlattıklarını bu kayıtlarla karşılaştır.

![Son Minibüs’te yağmurlu bir akşam, Eski Garaj ve Hat 07](Son-Minibus-Garaj.png)

## Unity’de oyna

1. Depoyu klonla veya ZIP olarak indirip çıkart. Unity Hub’da Projects > Add > Add project from disk ile Assets, Packages ve ProjectSettings klasörlerinin bulunduğu dizini seç.
2. Unity 6000.4.9f1 ile aç. Hub aktif lisans isterse kendi hesabındaki lisans durumunu kontrol et.
3. **Hat 07 > Oyunu Başlat** seçeneğini kullan. Açılışta boş ve değiştirilmemiş varsayılan sahne yerine Gece otomatik yüklenir. Gece zaten açıksa doğrudan Play tuşunu kullanabilirsin. Çizimler çalışırken Game sekmesinde görünür.
4. Windows için derlemek istersen Hat 07 > Windows Build komutunu kullan. Çıktı Build/SonMinibus.exe ve yanındaki veri klasörleridir.

## İlk sefer

Sarı işareti izle. Minibüsün solundan dolaşıp büfeye git. E ile anahtarı al. Durak panosunu incele, Nermin’e çayını ver. F ile araca binip sağdaki iç aynaya yürü. İnceleme bittiğinde F ile in. Nermin’i aldıktan sonra minibüsün yanındayken E ile hareket et.

| Tuş | İşlev |
|---|---|
| WASD veya oklar | Yürü, içeride A ve D ile koridorda ilerle |
| E | Etkileş, işlemler bitince araç yanından yola çık |
| F | Araca bin veya in |
| W, D, S veya boşluk | Gaz ver, sağa yanaş, fren yap |
| N, R, Esc | Defter, radyo, mola ve ayarlar |
| Fare, sayı tuşları veya oklar ve Enter | Menü ve diyalog seçimi |

Sürüşte alttaki beyaz çizgi sarı bölgeye girerken sağa yanaş ve hızını 6 km/sa altına düşür. Erken durursan tekrar gaz ver. Esc menüsünde otomatik yanaşma açılabilir. Durak kaçarsa dönüş cebi devreye girer.

Her gözlem ve karardan sonra otomatik kayıt alınır. Sürüş sırasında çıkarsan son durağın başından devam edersin. Yeni oyun mevcut kayıt üzerine yazmadan önce onay ister. Sonuç ekranından ikinci geceyi ilk gecenin kararlarını koruyarak tekrarlayabilirsin.

## Kapsam ve doğrulama

Üç durak, dört yolcu, iki gece, dört tur, 50 gözlem, sekiz yolcu kararı ve üç sonuç var. Planlanan 3–10. geceler, tüm kasabada serbest dolaşım, dallanan güzergâhlar ve dördüncü son bu sürümde yok. İlk iki gecenin gerçek oyuncu süresi ölçülmedi.

- Assets/Scripts/Story.cs gözlemleri ve konuşmaları içerir.
- Shift.cs ilerleme, sürüş, defter ve kayıt durumunu yönetir. Paint.cs katmanlı piksel sahnesini çizer. NightBus.cs Unity giriş, ses, görüntü ve kayıt bağlantısıdır.
- Assets/Resources/Atlas.bytes özgün piksel görsellerini taşıyan PNG dosyasıdır. Node 24 ile proje kökünde `node Tools/atlas.js` çalıştırılarak yeniden üretilir. Oyunu açmak için Node gerekmez.
- Tools/RouteTests.cs oyun mantığını 256 karar dizisiyle denetler. Testler PowerShell 7 üzerinden proje kökünde `./Tools/Test.ps1` ile çalıştırılabilir.
- Tools/Preview.cs bağımsız bir Windows çizim denemesidir. Unity projesi bunu kullanmaz. Önizleme görselleri ortak oyun kodunun test çıktısıdır.

Unity 6000.4.9f1 içinde Gece sahnesinin yüklenmesi, Play modunda ana menü, ilk diyalog ve garajın açılması doğrulandı. 256 karar dizisinin mantık testleri geçti. Windows oyuncu derlemesi henüz doğrulanmadı.
