# Son Minibüs | Hat 07

Saat 20.12. Osmaniye’den esinlenen bir ilçede son minibüsü sürüyorsun. Garaja döndüğünde saat yine 20.12’yi gösteriyor. Aynı yolcular kapıda bekliyor. Bu kez kimi alacaksın?

**Son Minibüs**, Unity 6 ve C# ile geliştirilen Türkçe bir psikolojik gerilim oyunu. Beş gecelik prototipte durakları araştır, ilk turda gördüklerini defterine kaydet ve ikinci turda yolcuların anlattıklarını bu kayıtlarla karşılaştır.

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
| M, N, R, Esc | Güzergâh, defter, radyo, mola ve ayarlar |
| Fare, sayı tuşları veya oklar ve Enter | Menü ve diyalog seçimi |

Sürüşte alttaki beyaz çizgi sarı bölgeye girerken sağa yanaş ve hızını 6 km/sa altına düşür. Erken durursan tekrar gaz ver. Esc menüsünde otomatik yanaşma açılabilir. Durak kaçarsa dönüş cebi devreye girer. Ana menüdeki **Ayarlar** seçeneğiyle sefere başlamadan ses, otomatik yanaşma ve yağmur hareketini değiştirebilirsin. Aynı tercihler oyun içindeki Esc menüsünden de değiştirilebilir. Unity sürümünde bu ayarlar oyun kapatılıp açıldığında da korunur; bu tercihler hikâye kaydından bağımsızdır.

Ana hikâyede gözlemler ve yolcu kararları otomatik kaydedilir. Sürüş sırasında çıkarsan son durağa dönersin. Yeni oyun mevcut kaydın üzerine yazmadan önce onay ister. Sonuç ekranından beşinci geceyi önceki kararları koruyarak tekrarlayabilirsin. Bütün sefer tamamlandığında sonuç da kaydedilir: oyunu kapatıp **Kaldığın yerden** seçeneğini açarsan son yolculuğu tekrar sürmek zorunda kalmadan sonuç ekranına dönersin. Son geceyi tekrarlamak yeni bir ilerleme kaydı başlatır; eski sürümlerin altı ve yedi alanlı kayıtları okunmaya devam eder.

**Gece seç** menüsü seçtiğin geceden itibaren kayıt yapmadan oynamanı sağlar. İki gecelik sürümdeki kaydını kullanmak için **Kaldığın yerden** seçeneğini kullan.

| Gece | Oynanış |
|---|---|
| Açık Çay | Yolcuların alışkanlıklarını öğren ve ikinci turdaki değişimleri araştır. |
| Yarım Bilet | Taş Köprü’deki gişede biletlerle yansımaları karşılaştır. |
| Tabelası Sökülen Durak | Mahir’in fotoğrafını birleştir ve Salı Pazarı’ndaki durağın yerini bul. |
| Arka Sıra | Koltukları dinle. Ses kapalıysa çubukları karşılaştır. |
| Son Vardiya | İki turda da kavşakta yol seç, hastane ve pazar kayıtlarını sırala. |

Bulmacalarda A ve D ile gez, E ile seç. Fareyle ya da sayı tuşlarıyla da seçim yapabilirsin. İki parçayı art arda seçmek yerlerini değiştirir.

## Kapsam ve doğrulama

Unity’yi açmadan önce Node 24 ile `node Tools/check-project.js` çalıştırabilirsin. Komut Gece sahnesinin derleme ayarlarında etkin olduğunu, NightBus bağlantısını ve temel proje dosyalarını kontrol eder; hiçbir dosyayı değiştirmez. Kontrol aracının testleri: `node --test Tools/check-project.test.js`. Bu, Unity derlemesinin veya oyun testinin yerine geçmez.

Beş durak, altı yolcu, on tur, 118 gözlem ve üç sonuç var. Planlanan 6–10. geceler ve dördüncü son bu sürümde yok. Gerçek oyuncu süresi henüz ölçülmedi.

- Assets/Scripts/Story.cs ve Line.cs gözlemleri, konuşmaları ve durak sırasını içerir. Evidence.cs dört görsel bulmacayı yönetir.
- Shift.cs ilerleme, sürüş, defter ve kayıt durumunu yönetir. Paint.cs katmanlı piksel sahnesini çizer. NightBus.cs Unity giriş, ses, görüntü ve kayıt bağlantısıdır.
- Assets/Resources/Atlas.bytes özgün piksel görsellerini taşıyan PNG dosyasıdır. Node 24 ile proje kökünde `node Tools/atlas.js` çalıştırılarak yeniden üretilir. Oyunu açmak için Node gerekmez. Görselleri değiştirdikten sonra `node Tools/atlas.js --check` ile depodaki atlasın çizim kaynaklarıyla eşleştiğini dosyaya yazmadan doğrulayabilirsin.
- Tools/RouteTests.cs beş gece boyunca 256 örnek akışı, dört yol kombinasyonunu, bulmacaları, kayıt uyumluluğunu, 256 tamamlanmış seferin yeniden yüklenmesini, kayıtsız provanın ana sonucu değiştirmediğini ve ayarların ana menüden erişimini, oturumlar arasında korunmasını denetler. Testleri Unity veya PowerShell kurmadan Windows, macOS ve Linux üzerinde .NET 10 SDK ile proje kökünden `dotnet run --project Tools/RouteTests/RouteTests.csproj` komutuyla çalıştırabilirsin. Başarıda özet ekrana yazılır, hatada komut sıfırdan farklı çıkış kodu döndürür. Eski PowerShell 7 komutu (`./Tools/Test.ps1`) da kullanılabilir; o komut sonucu `Work/tests.txt` dosyasına yazar.
- Tools/Preview.cs bağımsız bir Windows çizim denemesidir. Unity projesi bunu kullanmaz. Önizleme görselleri ortak oyun kodunun test çıktısıdır.

Unity 6000.4.9f1 içinde Gece sahnesinin yüklenmesi, Play modunda ana menü, ilk diyalog ve garajın açılması doğrulandı. 256 karar dizisinin mantık testleri geçti. Windows oyuncu derlemesi henüz doğrulanmadı.
