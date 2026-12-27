# BUILD YOUR TRAIN
## Game Design Document (GDD)

**Sürüm:** 0.1.0 — ilk oynanabilir sürümle eşitlendi  
**Tarih:** 27 Aralık 2026  
**Proje türü:** Üniversite teknik proje + yayınlanabilir mobil oyun hedefi  
**Hedef platform:** Android (ilk testler Windows build'iyle yapılır)  
**Oyun motoru:** Unity 6.7 LTS / URP / C#  
**Görsel yön:** Renkli Low Poly 3D  
**Ekran yönü:** Dikey (portrait)  
**Kamera:** Trenin arkasından, yüksek açılı 3D takip  
**Oynanış yapısı:** Bölüm bazlı, sık makaslı kısa arcade yolculukları ve kalıcı tren geliştirme

> Bu doküman, verilen *Iron Caravan — Unity-101 Technical Onboarding* sunumundaki tren ve veri yapıları temasını mobil odaklı bir oyuna dönüştüren GDD'dir. Denge değerleri prototip testleriyle netleştirilecektir.

## v0.1.0 Kapsamı

Sürümde bulunanlar: ana menü, istasyon haritası, üç bölüm, özel makaslar, üç vagon türü, atölye ve kalıcı geliştirmeler, beş geçici güçlendirme, skor tablosu ve bölüm sonu manifestosu.

Sonraki sürümlere bırakılanlar (metinde anlatılsa bile oyunda **yoktur**):

- Ses ve efektler (sesli uyarılar dahil).
- Zırhlı Vagon (modeli hazır).
- Vagon deposu; trenden vagon çıkarıp takma.
- İsteğe bağlı bölüm görevleri.
- Yeşil Vadi dışındaki bölgeler; yıkık köprü, kırık ray, sis ve kar engelleri.
- Yük Sistemi ve Vagon Üretimi yükseltmeleri.
- PlayMode testleri.
- Android build'i ve mobil cihaz performans testi (v0.1.0 test amaçlı Windows build'idir).

---

# 1. Oyun Özeti

## 1.1 High Concept

Oyuncu eski ve küçük bir buharlı lokomotifle yola çıkar. Tren tek ray üzerinde ilerler, yol sık sık ikiye ayrılır ve oyuncu makasın koluna veya yön okuna dokunarak makası çevirir. Hangi koldan gideceğine karar vererek kömür, demir ve yük kasaları toplar, engellerden kaçar. Engele çarparsa en arkadaki vagonu kopar. İstasyona ulaştırılan yük kasaları altına dönüştürülür. Kazanılan altın ve toplanan demir ile lokomotif ve vagonlar kalıcı olarak geliştirilir.

Her yeni bölüm oyuncuya daha uzun, daha değerli ve daha tehlikeli bir rota sunar. Temel motivasyon, başlangıçtaki küçük treni zamanla uzun, güçlü ve kişiselleştirilmiş bir demiryolu aracına dönüştürmektir.

## 1.2 Elevator Pitch

**“Küçük bir buharlı trenle yola çık, makasları çevir, yolunu seç, vagonlarını koru, yükünü istasyona ulaştır ve kazandıklarınla daha uzun bir tren çekecek motoru inşa et.”**

## 1.3 Tür ve Konumlandırma

- **Ana tür:** Arcade / Casual (sık makaslı yol seçimi, bölüm bazlı yapı)
- **İkincil tür:** Hybrid Casual / Light Tycoon
- **Oturum yapısı:** Kısa, tamamlanabilir bölümler
- **Ana deneyim:** Yolculuk sırasında anlık kararlar + istasyonda kalıcı gelişim
- **Kontrol karmaşıklığı:** Düşük; tek elle, yalnızca makasa dokunarak yön değiştirme

Oyun klasik bir tren simülasyonu veya ayrıntılı bir demiryolu yönetim oyunu değildir. Oyuncudan gerçekçi tren sürüşü, sinyal yönetimi veya ray inşası beklenmez. Amaç, kolay öğrenilen bir yolculuk oynanışını uzun vadeli tren geliştirme motivasyonuyla birleştirmektir.

## 1.4 Tasarım Sütunları

1. **Gözle görülür gelişim:** Her kalıcı geliştirme trenin görünümüne veya kapasitesine yansımalıdır. Oyuncu treninin büyüdüğünü ekranda görerek anlamalıdır.
2. **Kolay öğrenilen yolculuk:** Tren otomatik ilerler. Oyuncunun tek temel hareketi öndeki makası çevirmektir.
3. **Tren hem kazanç hem candır:** Uzun tren daha çok yük taşır ve daha çok çarpışmayı kaldırır. Vagon kaybetmek oyuncunun hemen gördüğü bir bedeldir.
4. **Her yükseltme kazandırır:** Hiçbir satın alma oyunu oyuncu için zorlaştırmaz.
5. **Kısa ama anlamlı bölümler:** Her yolculuk net bir başlangıca, hedefe ve ödüle sahip olmalıdır.
6. **Basit ekonomi:** Yalnızca üç toplanabilir kaynak bulunur.
7. **Teknik gerekliliklerin doğal kullanımı:** Linked List, Queue, Stack, Ring Buffer, Heap, Graph ve Sorting oyunun sistemlerini destekleyen gerçek bileşenler olmalıdır.

---

# 2. Dünya ve Tema

## 2.1 Dünya Arka Planı

Oyun, 1887 dönemini andıran alternatif bir dünyada geçer. Büyük bir deprem yolları ve şehirler arasındaki bağlantıları tahrip etmiştir. Ulaşım için geriye kalan en önemli ağ demiryollarıdır. Oyuncu, terk edilmiş demiryolu hatlarını yeniden işler hâle getiren ve istasyonları birbirine bağlayan bir makinisttir.

Bu arka plan, orijinal *Iron Caravan* sunumundaki demiryolu ve şehirleri yeniden bağlama fikrini korur; fakat mobil oyunun temposuna uyacak şekilde hikâye anlatımı hafif tutulur.

## 2.2 Hikâyenin Oyundaki Rolü

- Hikâye, bölümlere ve biyomlara bağlam kazandırır.
- Oynanışı kesintiye uğratan uzun diyaloglar veya sinematikler temel sürümde bulunmaz.
- Her bölgenin bir ana istasyonu ve tamamlanma hedefi vardır.
- Bölüm sonunda yeni bir istasyonun veya demiryolu bağlantısının açılması, ilerleme hissini destekler.

## 2.3 Görsel Kimlik

- Renkli, okunaklı ve stilize Low Poly 3D.
- Tren ve kaynaklar çevreye göre yüksek görsel kontrasta sahip olmalıdır.
- Çevreler sıcak, davetkâr ve keşif hissi veren renk paletlerine sahip olmalıdır.
- Buhar, duman, kaynak toplama ve yükseltme efektleri abartılı ama temiz animasyonlarla gösterilmelidir.
- Gerçekçi, karanlık veya aşırı endüstriyel bir atmosfer hedeflenmez.

## 2.4 Model Üretim Kararları

- Stil: tombul, oyuncak gibi formlar, hafif pahlı kenarlar, düz gölgeleme, sıcak ve canlı renkler.
- Tüm modeller tek renk paleti dokusunu (`Art/Textures/Palette.png`) ve tek materyali (`Art/Materials/Palette.mat`) paylaşır.
- Çizim tarzı düz pasteldir: materyaller `Art/Shaders/FlatPastel.shader` kullanır; gölgeler tek tonlu ve renklidir, uzak mesafe pastel sisle erir.
- `Palette.mat` dosyasını ve içe aktarma ayarlarını `Scripts/Editor/Art/ModelImportSettings.cs` kurar.
- FBX dosyaları `Assets/_ProjectMain_/Art/Models/` altındadır.
- Kaynak dosyalar `Assets` dışında, proje kökündeki `ArtSource/` klasöründedir. Modeller `build_models.py` ile Blender'da yeniden üretilebilir.
- Üçgen bütçesi: lokomotif en çok 8 bin, vagon en çok 6 bin, motor parçaları en çok 6,5 bin, diğer modeller en çok 4,5 bin.

## 2.5 Model Listesi

İlk sürüm için 31 temel model ve 9 lokomotif yükseltme parçası vardır. Oynanış nesnelerinin tamamı ve yalnızca Yeşil Vadi bölgesi kapsamdadır.

| Grup | Model dosyaları |
|---|---|
| Tren (5) | `Locomotive`, `Wagon_Cargo`, `Wagon_Coal`, `Wagon_Mining`, `Wagon_Armored` |
| Ray (5) | `Track_Straight`, `Track_Split`, `Track_Merge`, `Switch_Lever`, `Switch_Arrow` |
| Toplanabilir (5) | `Pickup_Coal`, `Pickup_Iron`, `Crate_Common`, `Crate_Valuable`, `Crate_Rare` |
| Güçlendirme (4) | `PowerUp_Turbo`, `PowerUp_Magnet`, `PowerUp_Shield`, `PowerUp_CargoGuard` |
| Engel (3) | `Obstacle_Rock`, `Obstacle_Log`, `Obstacle_Barrier` |
| İstasyon (2) | `Station_Building`, `Station_Platform` |
| Yeşil Vadi (7) | `Env_Tree_Round`, `Env_Tree_Pine`, `Env_Bush`, `Env_Rock_Small`, `Env_Fence`, `Env_Bridge_Wood`, `Env_Hill` |

Yıkık köprü, tünel ve diğer bölgelerin çevre modelleri sonraki aşamaya bırakılmıştır. ### Lokomotif yükseltme parçaları

`Locomotive` modeli üç kategorinin 1. seviyesidir. 2–4. seviyeler ayrı dosyalardır ve kategoriler birbirinden bağımsız değiştirilir.

| Kategori | Dosyalar | Değiştirdiği nesneler | Seviyeyle görünen fark |
|---|---|---|---|
| Motor | `Loco_Engine_L2`–`L4` | `Pistons`, `Wheels_*` | Renkli tekerlek çemberleri, büyük pistonlar; 3. seviyeden itibaren üç çekiş dingili; 4. seviyede çift silindir |
| Kazan | `Loco_Boiler_L2`–`L4` | `Boiler`, `SmokePoint` | Kalınlaşan kazan, büyüyen baca ve kubbeler; 4. seviyede ışıklı ocak ızgaraları ve ek farlar |
| Şasi | `Loco_Chassis_L2`–`L4` | `Chassis`, `Cab` | Perçinli zırh; 3. seviyeden itibaren kapalı ön küreme; 4. seviyede arma, çatı korkuluğu ve bayraklar |

Bir parça değiştirilirken aynı kategorinin eski nesneleri kaldırılır; yeni parça lokomotifin köküne sıfır konumla eklenir. `Coupler_Back` değişmez.

## 2.6 Model Ölçüleri ve Yerleşim

Değerler Unity birimindedir (1 birim = 1 m). Modellerin önü +Z yönüne bakar.

- **Ray:** Ray merkezleri x = ±0,5, ray üstü y = 0,2.
- **Ray parçaları:** Pivot parçanın başlangıcındadır ve parça +Z yönünde uzanır. Düz parça 4, ayrılma ve birleşme parçaları 8 birimdir. Kolların merkezi x = ±2'dir.
- **Araçlar:** Pivot ray ekseninde, zemin seviyesindedir; araç ile ray aynı y değerine konur.
- **Bağlantı noktaları:** Lokomotifte `Coupler_Back` z = -1,75; vagonlarda `Coupler_Front` z = +1,3 ve `Coupler_Back` z = -1,3. Lokomotif merkezi ile ilk vagon arası 3,05, vagonlar arası 2,6 birimdir.
- **Hareketli parçalar:** Tekerlek dingilleri (`Wheels_*`) kendi merkezlerinden döner. Makas kolu (`Lever`) Z ekseninde sağa sola yatar.
- **Yardımcı noktalar:** `SmokePoint` duman efekti içindir. Yük vagonundaki `Slot_0`–`Slot_3` kasa yerleridir; oyunda ilk üçü kullanılır.
- **Vagon yükü:** Kömür ve maden vagonlarındaki `Load` nesnesi gizlenebilir veya ölçeklenebilir.
- **Yön oku:** `Switch_Arrow` +Z yönünü gösterir; sağ ve sol için Y ekseninde döndürülür.
- **İstasyon:** `Station_Platform` başlangıç pivotludur ve rayın sağına, x ≈ 1,7'ye konur. `Station_Building` rayın sağında Y ekseninde -90° döndürülerek raya baktırılır.
- **Köprü:** `Env_Bridge_Wood` başlangıç pivotlu, 4 birimlik bir parçadır ve düz ray parçasının altına yerleştirilir.

---

# 3. Platform ve Teknik Hedefler

## 3.1 Platform

- Hedef platform Android'dir (en düşük sürüm: API 26).
- Başlangıç testleri için v0.1.0 Windows'a derlenir; pencere 540 × 960 dikey boyuttadır, fare tıklaması dokunuşun yerini tutar.
- Çoklu platform uyumluluğu için kod eklenmez.

Geliştirme ve testte düşük ve orta seviye cihazları gözeten bir performans hedefi belirlenmelidir.

## 3.2 Ekran Yönü

**Dikey ekran (portrait).** Oyun tek elle oynanır. Çatalın iki kolu ekran genişliğine sığar, ekranın yüksekliği ileriyi okumak için kullanılır. UI, güvenli alanı (çentik, kamera deliği) dikkate almalıdır.

## 3.3 Performans İlkeleri

- Hedef, desteklenen cihazlarda akıcı ve kararlı bir kare hızıdır.
- Oyun sırasında sık `Instantiate` / `Destroy` çağrılarından kaçınılmalı; kaynaklar, efektler ve engeller için Object Pool kullanılmalıdır.
- `Update` içinde gereksiz bellek ayırımı, LINQ ve string birleştirme yapılmamalıdır.
- Referanslar `Awake` veya uygun başlatma anında alınmalı ve önbelleğe konmalıdır.
- Önce Unity Profiler ile ölçüm yapılmalı, sonra optimizasyon uygulanmalıdır.
- Ray parçaları yok edilmez; `Queue` ile öne taşınıp yeniden kullanılır.
- Mobil pil tüketimi, ısınma ve uzun süreli oturum performansı test edilmelidir.

---

# 4. Kamera ve Kontroller

## 4.1 Kamera

- **Kamera tipi:** Trenin arkasından bakan yüksek açılı 3D takip kamerası. Tren ekranda aşağıdan yukarı ilerler.
- Lokomotif ekranın alt-orta bölümünde durur; ekranın büyük kısmı ileriyi göstermeye ayrılır.
- **En az iki makas ilerisi** ve kolların içeriği ekranda okunabilmelidir.
- Vagonlar lokomotifin altında uzanır. Uzun trenin kuyruğu ekran dışında kalabilir; trenin tamamı istasyonda, atölyede ve varış sahnesinde gösterilir.
- Kamera kollara girerken sert dönmez veya sağa sola savrulmaz; oyuncunun sağ/sol algısı bozulmaz.

## 4.2 Hareket Modeli

- Tren tek ray üzerinde otomatik ilerler; oyuncu hız veya fren kontrolü yapmaz.
- Yolculuk hızını motor seviyesi belirler. Hız artınca metre başına kömür tüketimi değişmez.
- Vagonlar lokomotifin izini takip eder ve lokomotifin girdiği koldan geçer. Makas sonradan çevrilse de arkadaki vagonların yolu değişmez.
- Çarpışma yalnızca lokomotif için hesaplanır.

## 4.3 Kontroller

| Girdi | Eylem |
|---|---|
| Makas koluna veya yön okuna dokunuş | O makası diğer yöne çevirir |
| Duraklat butonu | Oyunu duraklatır ve menüyü açar |

Güçlendirmeler alınır alınmaz çalışır; tek istisna Zamanı Geri Sarma'dır, ekrandaki düğmeyle kullanılır. Girdiler yeni Input System ile bir `.inputactions` dosyasından okunur.

## 4.4 Makaslar

- Yol bir makasta ikiye ayrılır ve iki kol bir sonraki makastan önce **yeniden birleşir**. Bölüm bu çatalların art arda dizilmesinden oluşur.
- İlk hedef **2–3 saniyede bir makas**tır; kesin sıklık testte belirlenir.
- Seçili yön makasın üzerinde okla gösterilir ve oyuncu değiştirene kadar aynı kalır.
- Lokomotif makasa çok yaklaştığında makas kilitlenir; kilit görsel olarak belli edilir.
- Kollardaki kaynak ve engeller önceden görünür.
- Ara sıra daha uzun kollu **özel makaslar** gelir; her kolda art arda üç içerik bulunur. Makasa yaklaşırken kolların ne sunduğu ekranın altında büyük ikonlarla, seçili kol vurgulanarak gösterilir (ör. güvenli ve kömürlü kol ya da değerli kasalı ama engelli kol).

## 4.5 Kontrol Tasarım İlkeleri

- Oyuncu temel kontrolü ilk 30 saniye içinde öğrenebilmelidir.
- Yolculukta duraklatma ve (güçlendirme alındığında) geri sarma dışında buton bulunmaz.
- Karar vermek için yeterli süre tanınmalıdır.
- Makasın dokunma alanı görünen koldan ve oktan geniş tutulmalıdır.
- Makas ve yön oku girdiye hemen tepki vermelidir.

---

# 5. Core Gameplay Loop

## 5.1 Ana Döngü

1. Oyuncu haritadan bir bölüm seçer.
2. İstasyonda trenini ve kalıcı geliştirmelerini kontrol eder.
3. Tren otomatik olarak yolculuğa başlar.
4. Oyuncu makasları çevirip kol seçerek kömür, demir ve yük kasaları toplar.
5. Engelli koldan kaçınır; çarparsa en arkadaki vagonu kaybeder.
6. Özel makaslarda kaynak, güvenlik veya daha kısa yol arasında seçim yapar.
7. Hedef istasyona ulaşır.
8. Yük kasaları altına çevrilir; bölüm ve görev ödülleri verilir.
9. Oyuncu altın ve demir harcayarak kalıcı geliştirmeler yapar.
10. Yeni bölüm veya bölge açılır.

## 5.2 Oynanışın Üç Zaman Ölçeği

### Anlık Oynanış

- Makas çevirme.
- Kaynak toplama.
- Güvenli kolu seçme.
- İki makas ilerisini okuyup plan yapma.

### Bölüm İçi İlerleme

- Daha çok yük kasası toplama.
- Yakıtı tükenmeden kömür bulma.
- Vagonları koruma.
- Bölüm hedeflerini ve isteğe bağlı görevleri tamamlama.

### Uzun Vadeli İlerleme

- Motoru yükselterek hızlanma, vagon yükseltmesiyle treni uzatma.
- Yeni vagon tipleri açma ve trene ekleme.
- Yakıt, şasi ve yük geliştirmeleri.
- Yeni bölgeleri ve istasyonları açma.

## 5.3 Bölüm Süresi

**İlk hedef:** Bölüm başına yaklaşık 1–2 dakika. Bu süre kesin denge değeri değildir; prototip testlerinde bölüm uzunluğu, karar sıklığı ve tekrar oynama isteğine göre ayarlanmalıdır.

---

# 6. Bölüm Tasarımı

## 6.1 Bölüm Yapısı

Her bölüm dört temel parçadan oluşur:

1. **Başlangıç:** Bölümün hedefi ve ilk kaynak/engel türü gösterilir.
2. **Toplama:** Kaynaklı kollar ve basit engeller sunulur.
3. **Meydan Okuma:** Daha sık makaslar, iki kolda da zor tercihler ve özel makaslar eklenir.
4. **Varış:** Tren hedef istasyona ulaşır; teslimat, ödül ve geliştirme ekranı açılır.

Her çatalda **en az bir kol güvenli olmalıdır.** Bölümler elle tasarlanır ve tekrar oynanabilir.

## 6.2 Bölüm Hedefleri

Her bölümün ana hedefi hedef istasyona ulaşmaktır. Buna ek olarak isteğe bağlı görevler bulunabilir:

- Belirli miktarda kömür toplamak.
- Belirli miktarda demir toplamak.
- En az belirli sayıda yük kasası teslim etmek.
- Hiç vagon kaybetmeden varmak.

İsteğe bağlı görevler ana ilerlemeyi engellememeli; ek ödül veya başarı hissi sağlamalıdır.

## 6.3 Bölge Önerileri

| Bölge | Görsel tema | Oynanışta tanıtılan unsur |
|---|---|---|
| Yeşil Vadi | Yeşil tepeler, ahşap köprüler, küçük istasyonlar | Temel kontrol ve kaynak toplama |
| Bozkır | Altın sarısı düzlükler, eski raylar | Daha sık makaslar ve uzun kollar |
| Dağ Geçidi | Kayalıklar, tüneller, yüksek köprüler | Yıkık köprüler ve çevresel engeller |
| Kar Bölgesi | Kar kaplı ormanlar ve buzlu raylar | Görüşü etkileyen hava olayları |
| Sanayi Bölgesi | Fabrikalar, depolar, metal köprüler | Daha yoğun engel dizilimleri ve değerli yükler |

İlk oynanabilir sürümde tüm bölgelerin yapılması gerekmez. İlk biyom, temel mekanikleri kanıtlamak için yeterlidir.

## 6.4 Zorluk Eğrisi

Mekanikler sırayla tanıtılır.

- İlk bölüm: Makas çevirme ve sabit engel.
- İkinci bölüm: Kömür ve demir toplama, yakıt tüketimi.
- Üçüncü bölüm: Yük kasası, teslimat ödülü ve güçlendirmeler.
- Sonraki bölümler: Daha sık makaslar, özel makaslar, daha yüksek bölüm hızı.
- İleri bölümler: Birden fazla mekaniğin aynı yolculukta birleşmesi.

---

# 7. Kaynaklar ve Ekonomi

## 7.1 Toplanabilir Kaynaklar

Oyunda **üç adet toplanabilir kaynak türü** bulunur.

| Kaynak | Nasıl elde edilir? | Kullanım amacı |
|---|---|---|
| Kömür | Ray üzerindeki kömür kümelerinden | Lokomotifin yakıtını besler |
| Demir | Maden parçaları ve demir kümelerinden | Kalıcı geliştirmeler ve vagon üretimi |
| Yük Kasası | Ray üzerindeki yük paketlerinden | Hedef istasyona ulaştırıldığında altın kazandırır |

**Altın, dördüncü bir toplanabilir kaynak değildir.** Yük kasaları teslim edildiğinde kazanılan ana oyun para birimidir. Bu ayrım, oyundaki toplanabilir kaynak sayısını üçte tutar.

## 7.2 Kömür — Yakıt

- Lokomotif yolculuk boyunca kömür tüketir.
- Oyuncu ray üzerinde kömür toplayarak yakıtı yeniler.
- Kömür bittiğinde tren **süzülmeye başlar** ve kısa sürede yavaşlayarak durur.
- Süzülürken kömür alınırsa tren normal hızına döner.
- Tren durursa bölüm başarısız olur.
- Süzülme başladığında görsel ve sesli uyarı verilir.
- Kazan geliştirmeleri ve kömür vagonu yakıt kapasitesini veya verimliliği artırır.
- Yakıt, lokomotif deposu ve kömür vagonlarına kapasiteleri oranında dağılmış sayılır. Kömür vagonu koparsa içindeki pay gider.
- Yolculuk deponun %60 dolu hâliyle başlar.
- Yakıt göstergesi yolculuk başındaki dolu depoya göre çizilir; kömür vagonu kopunca hem yakıt hem doldurulabilecek üst sınır azalır.
- Başlangıç değerleri: lokomotif 60, kömür vagonu 40, tüketim metrede 0,5, bir kömür +25. Başlangıç yakıtı bölümü bitirmeye yetmez; kömürlerin çoğu toplanmalıdır.

Süzülme süresi, hatayı düzeltme fırsatı verecek kadar uzun olmalıdır.

## 7.3 Demir — Geliştirme Malzemesi

- Demir maden vagonunda taşınır; yük kasalarının yerini kullanmaz. Her maden vagonu 2 demir taşır.
- Demir toplandıkça vagondaki yığın büyür. Kapasite dolduğunda yeni demir alınamaz.
- Maden vagonu koparsa içindeki demir kaybedilir.
- Yolculuk bitince, başarısız olsa bile, trende kalan demir kalıcı envantere eklenir.
- Lokomotif parçaları, vagon üretimi ve yükseltmeler demir gerektirir.

## 7.4 Yük Kasası — Teslimat ve Altın

- Yük kasaları yük vagonlarında taşınır; her yük vagonu 2 kasa taşır, toplam kapasite takılı yük vagonlarına bağlıdır.
- Kasalar öndeki yük vagonundan başlayarak dolar.
- Kapasite dolduğunda yeni kasa alınamaz.
- Vagon koparsa içindeki kasalar kaybedilir.
- Hedef istasyona ulaştırılan kasalar otomatik teslim edilir ve altına çevrilir.

Yük kasalarının **üç değer seviyesi** vardır (ör. sıradan, değerli, nadir). Bunlar yeni kaynak türü değil, aynı kaynağın değer özelliğidir. Bölüm sonunda yük manifestosunda listelenir ve sıralanabilir.

## 7.5 Altın — Oyun Para Birimi

- Yük kasalarının teslim edilmesinden kazanılır.
- Bölüm bonusu yalnızca bölüm ilk kez tamamlandığında verilir; tekrar oynamada yük geliri devam eder.
- İsteğe bağlı hedeflerden eklenebilir.
- Başarısız bölümde altın kazanılmaz.
- Kalıcı geliştirmelerin ana para maliyetidir.
- İlk sürümde gerçek para, premium para veya karmaşık para birimi katmanları bulunmaz.

## 7.6 Ekonomi İlkeleri

- Oyuncu her başarılı bölümden sonra anlamlı bir ilerleme hissetmelidir.
- Bir yükseltmenin maliyeti ve sağlayacağı fayda satın alma öncesinde açıkça gösterilmelidir.
- Oyuncu, tek bir kaynağı toplamadı diye uzun süre ilerleyemez duruma düşmemelidir.
- Ekonomi değerleri prototip ve test verileri üzerinden dengelenmelidir; bu GDD'deki değerler tasarım hedefidir, nihai fiyat listesi değildir.

---

# 8. Tren ve Vagon Sistemi

## 8.1 Tren Yapısı

- **Lokomotif:** Trenin hızını, yakıt deposunu ve darbe dayanımını belirler.
- **Vagonlar:** Yük, yakıt veya özel fayda sağlar; aynı zamanda çarpışmalara karşı canın yerini tutar.

Vagonlar trenin arkasına fiziksel olarak bağlanır. Yeni vagon eklendiğinde tren ekranda görünür biçimde uzar.

## 8.2 İlk Vagon Türleri

| Vagon | Ana işlev |
|---|---|
| Yük Vagonu | Taşınabilecek yük kasası kapasitesini artırır |
| Kömür Vagonu | Yakıt kapasitesini artırır |
| Maden Vagonu | Toplanan demiri taşır |
| Zırhlı Vagon | En sondayken bölüm başına bir darbeyi emer ve kopmaz |

İlk MVP'de tüm vagon tiplerinin tamamlanması gerekmez. Yük vagonu ve bir destek vagonu ile başlamak yeterlidir.

## 8.3 Motor ve Vagon Seviyeleri

| Seviye | Motor: hız (m/sn) | Yük vagonu: sayı / kasa sınırı | Maden vagonu: sayı / demir sınırı |
|---|---|---|---|
| 1 | 8 | 1 / 2 | 1 / 2 |
| 2 | 9 | 2 / 4 | 2 / 4 |
| 3 | 10 | 3 / 6 | — |
| 4 | 11 | — | — |

Oyuncu 1 yük, 1 maden ve 1 kömür vagonuyla başlar. Takılı olmayan vagonlar depoda durur.

## 8.4 Vagon Kopması

- Lokomotif engele çarptığında **en arkadaki vagon** yüküyle birlikte kopar.
- Kopan vagonun sağladığı kapasite bölüm boyunca kaybolur; kömür vagonu yakıttaki payını da götürür (bkz. 7.2).
- Vagon kalıcı olarak silinmez; bölüm sonunda geri gelir.
- Vagonsuz lokomotif çarparsa bölüm başarısız olur.

Bu yüzden **vagon sırası önemlidir:** oyuncu korumak istediği vagonu öne, gözden çıkarabileceğini veya zırhlı vagonu sona koyar.

## 8.5 Vagon Düzenleme

- Oyuncu atölyede yük ve maden vagonlarını ayrı ayrı satın alabilir.
- Vagon sırası atölyenin Vagonlar sekmesinde tutup sürükleyerek değiştirilir; ilk kopacak vagon işaretlenir ve sıra kaydedilir.
- Satın alınan vagon trenin sonuna takılır.
- Sıralama işlemleri Undo/Redo ile geri alınabilir. Satın alma geri alınmaz.
- Vagon düzeni değiştiğinde takip mesafeleri ve görsel bağlantılar yeniden hesaplanır.
- **Otomatik Diz** vagonları koruma önceliğine göre önden arkaya sıralar: kömür, yük, maden. Zırhlı vagon eklenirse sona gider.
- **Ters Çevir** vagon sırasını baştan sona çevirir.
- Otomatik Diz ve Ters Çevir de Undo/Redo ile geri alınabilir.

## 8.6 Tren Görsel Gelişimi

- Lokomotif gövdesi, kazanı veya tekerlekleri yükseltme seviyesine göre değişebilir.
- Yeni vagonlar fiziksel olarak tren zincirine eklenir.
- Vagonların rengi, yük modeli veya küçük dekorasyonları geliştirilebilir.
- Yükseltme animasyonu satın almanın etkisini hissettirmelidir.
- Lokomotif modelinde şasi (`Chassis`), kazan (`Boiler`), kabin (`Cab`) ve tekerlekler ayrı nesnelerdir; pistonlar da (`Pistons`) ayrıdır. Yükseltme görselleri bu parçalar değiştirilerek yapılır (bkz. 2.5).

---

# 9. Kalıcı Geliştirmeler

Kalıcı geliştirmeler istasyondaki atölyede yapılır ve sonraki bölümlerde de korunur.

## 9.1 Geliştirme Kategorileri

| Kategori | Örnek geliştirme | Etkisi |
|---|---|---|
| Motor | Gelişmiş pistonlar | Tren hızlanır; metre başına kömür tüketimi değişmez |
| Yük vagonu | Ek yük vagonu | Trene bir yük vagonu eklenir; kasa sınırı 2 artar |
| Maden vagonu | Ek maden vagonu | Trene bir maden vagonu eklenir; demir sınırı 2 artar |
| Kazan | Verimli kazan | Kömür tüketimi azalır veya yakıt kapasitesi artar |
| Şasi | Güçlendirilmiş gövde | Vagon kaybetmeden karşılanan darbe sayısı artar; her darbe bir seviyeyi kalıcı olarak kırar, yeniden satın alınır |
| Yük Sistemi | Genişletilmiş yük alanı | Her yük vagonu daha fazla kasa taşır |
| Vagon Üretimi | Yeni vagon modelleri | Yeni taşıma veya savunma işlevleri açılır |

Tren hızını yalnızca motor yükseltmesi artırır.

## 9.2 Geliştirme Kuralları

- Her geliştirme seviyesi somut bir fayda sağlamalıdır.
- Yükseltme maliyetleri altın ve/veya demir kullanabilir.
- Seviye arttıkça maliyet yükselir; ancak ilerleme tamamen duracak kadar sert ölçeklenmemelidir.
- Her yükseltme öncesinde mevcut seviye, sonraki seviye ve maliyet birlikte gösterilmelidir.
- Geliştirme sistemi ilk sürümde az sayıda, kolay anlaşılır yükseltmeyle sınırlı tutulmalıdır.

## 9.3 Kalıcı ve Geçici Geliştirme Ayrımı

| Kalıcı geliştirme | Geçici güçlendirme |
|---|---|
| İstasyonda satın alınır | Yolculukta kazanılır |
| Bölümler arasında korunur | Yalnızca aktif bölümde veya kısa süre çalışır |
| Tren istatistiklerini ve/veya modelini geliştirir | Anlık bir avantaj verir |
| Altın ve demir harcar | Genellikle ücretsiz toplanır |

---

# 10. Yolculuk İçi Geçici Güçlendirmeler

Geçici güçlendirmeler ray üzerinden toplanır ve **alınır alınmaz çalışır.**

## 10.1 Güçlendirmeler

| Güçlendirme | Etki | Tasarım notu |
|---|---|---|
| Turbo Buhar | Kısa süre hızlanır ve önündeki engelleri parçalar | Bitince kısa bir koruma süresi verilir |
| Mıknatıs | Seçilmeyen koldaki kaynakları da çeker | Kapasite sınırını kaldırmaz |
| Koruma Kalkanı | Bir çarpışmayı engeller | Kullanılana kadar veya süresi dolana kadar kalır |
| Zamanı Geri Sarma | Oyuncu düğmeye dokununca treni son birkaç saniyenin başına döndürür | Bir kez çalışır. Vagon koparacak veya bölümü bitirecek çarpışmada oyun 3 sn durur ve düğme ortaya gelir; dokunulmazsa darbe uygulanır |
| Yük Koruması | Süre boyunca kopan vagonun yükü güvene alınır ve istasyonda teslim edilir | Son vagon doluyken değerlidir |

Süreler: Turbo 4 sn (hız ×1,5), Mıknatıs 8 sn, Koruma Kalkanı 15 sn, Yük Koruması 12 sn. Zamanı Geri Sarma kullanılana kadar bekler ve treni en fazla 3,5 saniye geri götürür.

## 10.2 Kullanım Kuralları

- Aynı anda yalnızca bir güçlendirme aktiftir; yenisi alınırsa eskisinin yerini alır.
- Aktif güçlendirmenin simgesi ve kalan süresi HUD'da gösterilir.
- Süre bitmek üzereyken ve bittiğinde görsel ve sesli geri bildirim verilir.

## 10.3 Dengeleme

- Güçlendirmeler ana oynanışı gereksiz hâle getirmemelidir.
- Turbo sırasında ve hemen sonrasında oyuncu makasları okuyabilmelidir.
- Kalkan sınırsız bir çözüm olmamalıdır.

---

# 11. Engeller, Çarpışma ve Başarı Koşulları

## 11.1 Engel Türleri

- Kırık ray veya kapalı hat.
- Ray üzerindeki kaya/kütük gibi sabit engel.
- Yıkık köprü: yalnızca sağlam kol geçilebilir.
- Sis veya kar: kolların içeriği daha geç görünür.

Yeni engeller bölüm ilerledikçe tanıtılmalıdır.

## 11.2 Çarpışma Davranışı

Bir çarpışmada koruma şu sırayla uygulanır:

1. Turbo aktifse engel parçalanır.
2. Koruma kalkanı varsa darbeyi karşılar.
3. En arkadaki vagon zırhlıysa ve hakkını kullanmadıysa darbeyi emer.
4. Şasi darbe hakkı varsa bir şasi seviyesi kalıcı olarak kırılır.
5. Zamanı Geri Sarma hazırsa oyuncuya 3 sn süre verilir; dokunursa tren geri sarılır ve güçlendirme biter, dokunmazsa güçlendirme saklanır.
6. Aksi hâlde en arkadaki vagon kopar.
7. Vagon yoksa bölüm başarısız olur.

Her darbeden sonra kısa bir dokunulmazlık süresi verilir; art arda engeller treni bir anda dağıtmamalıdır.

## 11.3 Bölüm Başarısı

- Tren hedef istasyona ulaşır.
- Kalan yük kasaları altına çevrilir.
- Bölüm ödülü verilir, ilerleme kaydedilir ve sıradaki bölüm açılır.
- Kopan vagonlar geri gelir.

## 11.4 Bölüm Başarısızlığı

- İki koşul vardır: **vagonsuz lokomotifin çarpması** veya **kömürsüz trenin durması.**
- Trende kalan demir oyuncuda kalır; altın verilmez.
- Toplanan kaynakların ve kaybedilen yüklerin özeti gösterilir.
- Oyuncu uzun menülerden geçmeden yeniden deneyebilir.

---

# 12. UI / UX Tasarımı

## 12.1 Ana Ekran Akışı

1. Ana Menü
2. Bölge / Bölüm Haritası
3. İstasyon ve Atölye
4. Yolculuk
5. Bölüm Sonucu
6. Geliştirme / Ödül değerlendirmesi

### Ana menü

- Kayıt varsa "Devam et" ve "Yeni oyun", yoksa yalnızca "Oyna" görünür; ikisinde de "Çıkış" bulunur.
- "Yeni oyun" onay ister; altın, demir, yükseltmeler ve açılan hatlar silinir, skor tablosu kalır.
- Haritadaki "Ana Menü" butonu buraya döner.
- Ekranlar arası sahne geçişleri kısa bir kararmayla yapılır.

### İstasyon haritası

Bölümler düz bir liste değil, istasyonları birbirine bağlayan dallanan bir demiryolu ağıdır. Her hat bir bölümdür.

- Açık hatlarla ulaşılabilen istasyonlar aydınlık, diğerleri soluk görünür.
- Bir istasyon seçildiğinde oraya giden en kısa rota çizilir.
- "Yola çık" rotadaki ilk hattın bölümünü başlatır; tren vardığı istasyonda kalır ve sonraki rota oradan hesaplanır.
- Bir bölüm ilk kez bitirildiğinde sıradaki hat açılır.
- İlk sürümde üç hat (Yeşilova, Köprübaşı, Değirmenönü) oynanabilir; Bozkır ve Dağ Geçidi soluk görünür.

### Skor tablosu

Tamamlanan yolculuklar teslim edilen yükün değerine göre puan alır ve haritadan açılan yerel skor tablosunda sıralanır. Tablo en iyi 10 yolculuğu tutar; bölüm sonu ekranında en değerli beş kasa "İlk 5" sekmesiyle görülür.

## 12.2 Yolculuk HUD'ı

| Bölge | Bileşen |
|---|---|
| Üst | Kömür/yakıt göstergesi, bölüm ilerleme çubuğu |
| Üst köşe | Duraklatma butonu |
| Üst bölümün altı | Trendeki demir / kapasite, yük kasası sayısı / kapasite |
| Üst bölümün altı | Aktif güçlendirme simgesi ve kalan süre, şasi darbe hakkı |
| Dünya içinde | Sıradaki makasın yön oku ve kilit durumu |
| Alt | Boş; dokunma ve tren görünümü için |

Ayrı bir dayanıklılık göstergesi yoktur; trenin kalan vagonları bunu gösterir.

## 12.3 Atölye Ekranı

- Tren 3D olarak ekranın üst bölümünde gösterilir; yatay kaydırmayla tamamı incelenebilir.
- Takılı vagonlar Vagonlar sekmesinde listelenir.
- Vagonlar sürüklenerek sıralanabilir.
- Lokomotif yükseltmeleri kategori bazında listelenir; maliyet ve etki açıkça gösterilir.
- Satın alma sonrasında tren modeli ve istatistikleri güncellenir.
- Vagon düzenlemede Undo/Redo butonları bulunur.

## 12.4 Bölüm Sonu Ekranı

- Teslim edilen yük manifestosu (değere veya toplanma sırasına göre sıralanabilir).
- En değerli beş kasa.
- Kazanılan altın ve toplanan demir.
- Kaybedilen vagon ve kasa sayısı.
- Sonraki bölümün kilit durumu.

## 12.5 UX İlkeleri

- Ana eylemler tek veya iki dokunuşla tamamlanmalıdır.
- Kaynak türleri yalnızca renkle değil, şekil ve ikonla da ayırt edilmelidir.
- Kaynak kapasitesi dolduğunda oyuncuya neden yeni kaynak alamadığı açıklanmalıdır.
- Başarılı toplama, teslimat ve yükseltme anlarında anlık geri bildirim verilmelidir.
- Oyuncunun yaptığı bir hata, belirsiz bir kamera veya kontrol sorunu yüzünden oluşmamalıdır.

---

# 13. Teknik Tasarım ve Veri Yapıları

Bu bölüm, dersin teknik hedefleriyle oyunun oynanış sistemlerini bağlar. Seçilen veri yapıları mümkün olduğunca özel C# implementasyonlarıyla yazılmalıdır. Oyun mantığında `List<T>.Sort`, `OrderBy` veya doğrudan hazır Stack/Queue kullanımı yerine proje gereksinimine uygun kendi yapılarımız tercih edilmelidir.

## 13.1 Teknik Mimari İlkeleri

- **Pure C# Core:** Veri yapıları ve temel simülasyon mantığı Unity bağımlılığı olmadan çalışabilmelidir.
- **Thin MonoBehaviours:** Unity bileşenleri giriş, görsel temsil ve yaşam döngüsü bağlantısı görevini üstlenmelidir.
- **Data-driven Design:** Vagon, yükseltme, bölüm, kaynak ve güçlendirme tanımları ScriptableObject verileriyle tutulmalıdır.
- **Test-first yaklaşım:** Veri yapıları ve kritik oyun mantığı için EditMode unit testleri yazılmalıdır.
- **Performans:** Update içinde gereksiz allocation yapılmamalı; sık oluşturulan nesnelerde pooling değerlendirilmelidir.

## 13.2 Linked List — Tren Vagon Zinciri

**Kullanım alanı:** Vagonların takılması, çıkarılması, yeniden sıralanması ve çarpışmada sondan kopması.

Önerilen sınıflar:

- `DoublyLinkedList<T>`
- `DLNode<T>` (mevcut tek yönlü `Node<T>` sınıfından ayrıdır)
- `TrainChain`
- `Wagon`

Temel operasyonlar:

- `AddLast(wagon)`: Vagonu trenin sonuna ekler.
- `RemoveLast()`: Çarpışmada en arkadaki vagonu koparır.
- `InsertAfter(node, wagon)`: Seçili vagonun arkasına vagon ekler.
- `Remove(node)`: Vagonu zincirden çıkarır.
- `MoveAfter(node, targetNode)`: Atölyede sıra değişikliğini uygular.
- `SplitAfter(node)` ve `Concat(other)`: Kopan bölümü ayırır, bölüm sonunda geri bağlar.
- `Reverse()`: Atölyedeki Ters Çevir.

**Neden Linked List?** Zincir sık sık uzayıp kısalır ve vagonlar araya eklenebilir. Ekleme ve çıkarmada yalnızca komşu düğümlerin bağlantıları güncellenir.

**Karmaşıklık hedefi:** Bilinen node ve kuyruk üzerinden ekleme/çıkarma O(1); takip mesafelerini güncellemek O(n).

## 13.3 Queue — Bölüm Dizilimi

**Kullanım alanı:** Bölümde önceden tasarlanmış çatalların (kol içerikleri: kaynak, engel, güçlendirme) sırayla dünyaya yerleştirilmesi.

Sınıflar:

- `Queue<T>` (düğüm tabanlı)
- `TrackStreamer`

Bölüm başında çatallar kuyruğa eklenir. Geride kalan ray parçası kuyruktan alınır, sıradaki çatalla öne yerleştirilir ve tekrar kuyruğa eklenir.

**Karmaşıklık hedefi:** Enqueue ve Dequeue O(1).

## 13.4 Stack — Atölye Undo / Redo

**Kullanım alanı:** Atölyede vagon takma, çıkarma ve sıralama işlemlerini geri almak veya yeniden uygulamak.

Sınıflar:

- `Stack<T>` (düğüm tabanlı; en kısa rotayı geri izlerken de kullanılır)
- `EditHistory<T>`

İki stack tutulur: `undoStack` ve `redoStack`. Sürükleme, Otomatik Diz ve Ters Çevir işlemlerinden önceki vagon sırası `undoStack`'e eklenir ve `redoStack` temizlenir. Undo şu anki sırayı `redoStack`'e taşıyıp önceki sırayı geri yükler; Redo bunun tersini yapar. Satın alma geri alınmaz; yeni vagon satın alınınca geçmiş temizlenir.

**Karmaşıklık hedefi:** Push ve Pop O(1); sırayı geri yüklemek O(n).

## 13.5 Sorting — Atölye ve Yük Manifestosu

**Kullanım alanı:** Atölyedeki yükseltmeleri sıralamak; bölüm sonunda üç değer seviyesindeki yük kasalarının manifestosunu sıralamak.

Önerilen algoritmalar:

- `InsertionSort`: Küçük veya neredeyse sıralı listeler (yükseltme listesi).
- `MergeSort`: Kararlı sıralama gereken yük manifestosu.
- `MergeSort`: Atölyedeki Otomatik Diz; aynı türdeki vagonların kendi arasındaki sırası korunur.
- Hibrit `QuickSort`: Skor tablosu.
- Heap ile kısmi sıralama: En değerli beş kasa; O(n log k).

Sıralama seçenekleri:

- Maliyete göre düşükten yükseğe.
- Değere veya etkiye göre yüksekten düşüğe.
- Toplanma sırasına göre.

**Karmaşıklık hedefi:** Insertion Sort en kötü O(n²), neredeyse sıralı listede O(n)'e yakın; Merge Sort O(n log n), ek bellek kullanır ve kararlıdır.

## 13.6 Heap — Zamanlı Olay Zamanlayıcısı

**Kullanım alanı:** Yolculuk sırasında **oyun içinde doğan** ve ileride tetiklenecek olayları işlemek. Önceden tasarlanmış bölüm dizilimi Queue'nun işidir.

Önerilen sınıflar:

- `MinHeap<T>`
- `EventScheduler`
- `ScheduledEvent`

Zamanlanan olaylar:

- Aktif güçlendirmenin bitişi ve bitiş uyarısı.
- Darbe sonrası dokunulmazlığın bitişi.

En yakın zamanlı olay Heap'in tepesinde tutulur. Geçersiz kalan olaylar (ör. yeni güçlendirme alınınca eskisinin bitişi) iptal edilir.

**Karmaşıklık hedefi:** Push ve Pop O(log n); en yakın olayı görme O(1).

## 13.7 Ring Buffer — Zamanı Geri Sarma

**Kullanım alanı:** Yolculuk sırasında trenin son birkaç saniyelik durumunu sabit bellekle saklamak.

- `RingBuffer<T>`: Sabit kapasiteli halka. `Overwrite` doluyken en eski kaydın üzerine yazar, `DequeueRear` geri sararken en yeniyi verir.
- `TimeRewind`: Güçlendirme aktifken mesafe, hız, yakıt ve yük sayılarını kaydeder. Geri sarınca vagon kopmaz; makaslar ve kollardaki nesneler mesafeye göre yeniden açılır.

**Karmaşıklık hedefi:** Kayıt ekleme ve geri alma O(1); yolculuk sırasında bellek ayırımı yok.

## 13.8 Graph — İstasyon Haritası

**Kullanım alanı:** İstasyonlar düğüm, hatlar (bölümler) uzunluğu olan kenarlardır.

- `StationGraph`
- `RoutePlanner`: BFS ile ulaşılabilen istasyonları, Dijkstra ile en kısa rotayı bulur.

BFS kuyruk olarak `Queue`, Dijkstra öncelik kuyruğu olarak `MinHeap` kullanır; daha kısa bir yol bulunduğunda istasyon heap'e yeniden eklenir, ziyaret edilmiş istasyonun eski kaydı atlanır.

**Karmaşıklık hedefi:** BFS O(V + E); Dijkstra O((V + E) log V). Hız, testte üretilen 200 istasyon ve 600 hatlık haritayla ölçülür (hedef 1 ms altı).

## 13.9 Veri Yapısı Eşleştirme Özeti

| Veri yapısı | Oyun sistemi | Oyuncuya görünen karşılık |
|---|---|---|
| Doubly Linked List | `TrainChain` | Vagon takma, sıralama ve kopma |
| Queue | `TrackStreamer`, `TrainChain`, `StationGraph`, `RoutePlanner` | Bölüm diziliminin ve rayların sırayla ortaya çıkması |
| Stack | `EditHistory`, `RoutePlanner` | Atölyede Undo / Redo, rotanın çıkarılması |
| Ring Buffer | `TimeRewind` | Zamanı Geri Sarma |
| Sorting | `WorkshopScreen`, `CargoManifest`, `ScoreBoard`, `TrainUpgrades` | Yükseltme, yük ve skor listeleri; Otomatik Diz |
| Heap | `EventScheduler`, `CargoManifest` | Güçlendirme süreleri, uyarılar ve en değerli beş kasa |
| Graph (BFS, Dijkstra) | `RoutePlanner` | İstasyon haritasında ulaşılabilirlik ve en kısa rota |

Kod konumu: `Assets/_ProjectMain_/Scripts/Core/DataStructures/`

## 13.10 Test Gereksinimleri

Testler Unity Test Framework ile yazılır ve `Scripts/Tests/` altındadır. `Core` ayrı bir assembly'dir ve Unity'ye bağımlı değildir.

### EditMode Testleri

- Linked List ekleme ve çıkarma sonrası bağlantılar doğru mu?
- Tek elemanlı ve boş listede Remove / RemoveLast güvenli mi?
- Queue sırayı koruyor mu; boşaltılıp yeniden doldurulunca doğru çalışıyor mu?
- RewindBuffer doluyken en eski kaydı mı siliyor, geri sararken en yeniyi mi veriyor?
- BFS ulaşılamayan istasyonu dışarıda bırakıyor mu; Dijkstra en kısa rotayı buluyor mu?
- Stack boşken Pop doğru davranıyor mu?
- Undo ardından Redo vagon sırasını tam olarak geri getiriyor mu?
- Sorting eşit değerlerde kararlı mı (Merge Sort)?
- Heap olayları doğru sırada çıkarıyor mu?
- Çarpışma koruma sırası doğru uygulanıyor mu?

### PlayMode Testleri (sonraki sürüm)

- Vagonlar lokomotifin girdiği koldan, doğru mesafede geçiyor mu?
- Makas kilitlendikten sonra o makasa yapılan dokunuş yok sayılıyor mu?
- Çarpışmada yalnızca en arkadaki vagon kopuyor ve yükü düşüyor mu?
- Kömür bitince tren duruyor, süzülürken kömür alınınca devam ediyor mu?
- Kaynak toplama kapasite sınırlarına uyuyor mu?
- Yük kasaları istasyonda doğru altın miktarına dönüşüyor mu?
- Güçlendirme süresi bitince etkisi kaldırılıyor mu?
- Bölüm sonunda ekonomi verileri kaydediliyor ve kopan vagonlar geri geliyor mu?

Her veri yapısı değişikliği ilgili testlerle birlikte teslim edilmelidir. Karmaşıklık kod incelemesinde belirtilmelidir.

---

# 14. Unity Proje Yapısı

```text
Assets/
├── _ProjectMain_/
│   ├── Art/            (Materials, Models, Textures)
│   ├── Audio/          (Music, SFX)
│   ├── Data/           (Levels, Wagons, Upgrades, Resources, PowerUps)
│   ├── Prefabs/
│   ├── Scenes/
│   └── Scripts/
│       ├── Core/       (olay sistemi, servisler, DataStructures)
│       ├── Gameplay/
│       ├── UI/
│       ├── Editor/
│       ├── Tests/      (EditMode, PlayMode)
│       └── OneShots/
└── AssetPacks/

ArtSource/              (Assets dışında; .blend ve üretim betikleri)
```

- Script'ler yalnızca `Assets/_ProjectMain_/Scripts/` altına yazılır.
- Namespace biçimi `BuildYourTrain.<Klasör>` şeklindedir (ör. `BuildYourTrain.Core`).
- Kod kuralları için `CLAUDE.md` esas alınır.

---

# 15. Veri Tabanlı Tasarım

ScriptableObject tabanlı tanımlar:

- `UpgradeDefinition`: Yükseltme adı, maliyeti, seviyesi ve etkisi.
- `LevelDefinition`: Bölüm numarası, adı, çatal dizilimi ve kol içerikleri, ödül, hız bonusu.
- `RailMap`: İstasyonlar ve hatlar.

Vagon değerleri prefab'larda, güçlendirme süreleri `PowerUps` bileşeninde tutulur. Statik tanımlar ScriptableObject içinde tutulmalı; anlık yakıt, toplanan demir, güçlendirme süresi ve vagonların mevcut durumu ayrı runtime sınıflarında saklanmalıdır.

---

# 16. MVP — İlk Oynanabilir Sürüm

İlk sürümün amacı tüm oyunu bitirmek değil, temel döngünün eğlenceli olduğunu kanıtlamaktır.

## 16.1 MVP İçeriği

- Dikey ekranda, trenin arkasından bakan takip kamerası.
- Otomatik ilerleyen lokomotif ve makasa dokunarak yön değiştirme.
- Ayrılıp birleşen çatallar ve en az bir özel makas.
- Kömür, demir ve yük kasası toplama.
- Yakıt tüketimi, süzülme ve durma davranışı.
- Yük kasalarının hedef istasyonda altına dönüşmesi.
- Linked List ile çalışan vagon zinciri ve çarpışmada vagon kopması.
- En az iki vagon türü.
- En az iki kalıcı lokomotif geliştirmesi (Motor ve Kazan).
- En az iki geçici güçlendirme.
- Basit engeller.
- Atölye ve bölüm sonu ekranı.
- İlk biyomda üç kısa bölüm.
- Bölüm 13'teki veri yapıları ve algoritmaların implementasyonu ve testleri.

Modeller dört vagon türü ve dört güçlendirme için de hazırdır (bkz. 2.5); oynanışta MVP için yukarıdaki en az sayılar yeterlidir.

## 16.2 MVP Dışında Tutulacaklar

- Sonsuz yolculuk modu.
- Çok oyunculu veya rekabetçi özellikler.
- Karmaşık tren simülasyonu.
- Serbest ray inşa sistemi.
- Büyük açık dünya.
- Çok sayıda kaynak türü.
- Karmaşık yolcu yönetimi.
- Gelişmiş ticaret pazarı ve dinamik fiyat ekonomisi.
- Birden fazla para birimi veya premium ekonomi.

Bunlar ancak temel oynanış doğrulandıktan sonra değerlendirilebilir.

---

# 17. Geliştirme Yol Haritası

## Sprint 1 — Temel Hareket ve Kamera

**Hedef:** Dikey ekranda lokomotifin raylar üzerinde ilerlemesi ve makastan kol seçmesi.

- `Stack` ve `Queue` testleri.
- `Journey` sahnesi, düz ve çatal ray parçaları (`Queue` ile geri dönüşüm).
- Otomatik tren hareketi.
- `.inputactions` ile makasa dokunma.
- Kamera takibi.
- İlk cihaz testi ve performans kontrolü.

## Sprint 2 — Tren Zinciri ve Vagonlar

**Hedef:** Trenin uzayıp kısalabilmesi.

- Doubly Linked List ve unit testleri.
- Vagonların lokomotifin izini takip etmesi.
- Vagon ekleme ve sondan koparma.
- En az bir vagon prefabı.

## Sprint 3 — Kaynaklar ve Bölüm Akışı

**Hedef:** Yolculuğun toplama ve kaçınma döngüsü.

- Kömür, demir ve yük kasası pickup'ları.
- Yakıt ve kapasite sistemi.
- Queue tabanlı bölüm dizilimi.
- Engeller, çarpışma ve başarısızlık koşulları.
- Hedef istasyon ve teslimat.

## Sprint 4 — Atölye ve Kalıcı Geliştirme

**Hedef:** Kazanılanların harcanabilmesi.

- Atölye ekranı ve depo.
- Altın/demir maliyet sistemi.
- Motor ve diğer ilk yükseltmeler.
- Stack tabanlı Undo/Redo.
- Otomatik Diz (bağlı liste üzerinde Merge Sort) ve Ters Çevir.
- İlerlemenin kaydedilmesi.

## Sprint 5 — Güçlendirmeler, Özel Makaslar ve Zamanlayıcı

**Hedef:** Bölüm içi karar çeşitliliği.

- Heap tabanlı EventScheduler.
- Ring buffer tabanlı Zamanı Geri Sarma.
- Geçici güçlendirmeler.
- Özel makaslar ve kol bilgilendirmesi.
- Güçlendirme HUD'ı.

## Sprint 6 — Sıralama, Test ve Dikey Dilim

**Hedef:** Baştan sona oynanabilir demo.

- UpgradeBoard / CargoManifest / ScoreBoard ve sorting implementasyonları.
- İstasyon haritası (BFS ve Dijkstra).
- Üç tamamlanabilir bölüm.
- UI ve ses geri bildirimleri.
- EditMode / PlayMode testleri.
- Mobil cihaz performans testi.

---

# 18. Başarı Ölçütleri ve Test Soruları

Bu proje için ilk aşamada ticari başarı rakamları belirlemek yerine oynanışın çalışıp çalışmadığı ölçülmelidir.

## 18.1 Oynanış Testleri

- Oyuncu dokunma kontrolünü açıklama olmadan anlayabiliyor mu?
- Makas sıklığı ne sıkıcı ne de bunaltıcı mı?
- Oyuncu hangi makasın çevrileceğini ve seçili yönü zamanında anlayabiliyor mu?
- Vagonun neden koptuğunu ve sıranın önemini kavrıyor mu?
- Kömür bittiğinde nedenini ve çözümünü anlayabiliyor mu?
- Motor yükseltmesinin kazancını fark ediyor mu?
- Bölüm süresi tekrar denemek için uygun mu?

## 18.2 Teknik Kabul Kriterleri

- Seçilen veri yapıları özel C# implementasyonlarıdır.
- Her veri yapısı için temel ve sınır durumlarını kapsayan unit testleri vardır.
- Tren zincirine vagon ekleme/çıkarma bağlantıları bozulmaz.
- Queue ve Heap olayları beklenen sırada işlenir.
- Stack Undo/Redo düzenlemeyi doğru geri yükler.
- Sorting sonucu doğru ve tanımlı sıralama kuralına uygundur.
- Oyun döngüsünde gereksiz bellek tahsisi ve sürekli nesne oluşturma en aza indirilmiştir.
- Unity Profiler ile temel mobil performans kontrolü yapılmıştır.

---

# 19. Riskler ve Önlemler

| Risk | Etkisi | Önlem |
|---|---|---|
| Uzun tren dikey ekrana sığmaz | Kuyruk görünmez, kopma fark edilmez | En fazla 6 vagon; kopma efekti ve HUD bildirimi |
| Küçük makas hedefi ıskalanır | Oyuncu haksız çarptığını düşünür | Dokunma alanını geniş tutmak ve cihazda test etmek |
| Vagonlar çatallarda doğal görünmez | Görsel kalite düşer | İz takibini Sprint 2'de erken prototiplemek |
| Art arda çatallar okunmaz | Yanlış kol seçilir | Yön oku, net kol içerikleri, yeterli makas aralığı |
| Tek hareket tekrara düşer | Oyun çabuk sıkar | Özel makaslar, yeni engeller ve güçlendirmelerle çeşitlendirmek |
| Vagon kaybı fazla cezalandırır | Oyuncu oyunu bırakır | Darbe sonrası dokunulmazlık, zırh ve şasi hakları |
| Yükseltmeler küçük hissedilir | İlerleme motivasyonu düşer | Motor hızını belirgin artırmak, yeni vagonu görünür bir animasyonla takmak |
| Bölümler birbirine benzer | Tekrar oynama isteği azalır | Biyom, dizilim ve engelleri kontrollü biçimde çeşitlendirmek |
| Ekonomi karmaşıklaşır | Oyuncu neyi neden topladığını anlayamaz | Üç kaynak sınırını korumak |
| Mobil performans düşer | Akıcılık bozulur | Object Pool, sade materyal ve geometri, Profiler testi |

---

# 20. Yayın ve Genişletme Planı

## 20.1 İlk Yayın Hedefi

İlk hedef, temel döngüyü iyi çalışan küçük bir Android sürümüne dönüştürmek ve Google Play'de yayınlamaktır. Çok sayıda sistem yerine az sayıda ama tamamlanmış bölüm ve anlaşılır yükseltme sistemi tercih edilmelidir.

## 20.2 Sonradan Eklenebilecek İçerikler

- Yeni biyomlar ve istasyonlar.
- Yeni lokomotif gövdeleri ve kozmetik parçalar.
- Yeni vagon tipleri.
- Yeni geçici güçlendirmeler.
- Günlük/haftalık görevler.
- Daha zorlu özel bölümler.
- Sonsuz yolculuk modu.

## 20.3 Para Kazanma Yaklaşımı

İlk prototipte reklam veya uygulama içi satın alma bulunmamalıdır. Oyun yayınlanacak olgunluğa ulaşırsa, isteğe bağlı ve oynanışı zorunlu olarak kesmeyen reklamlar veya yalnızca kozmetik içerikler değerlendirilebilir. Ücretli güç, rastgele ödül kutusu veya ilerlemeyi yapay biçimde yavaşlatan sistemler temel tasarımın parçası değildir.

---

# 21. Alınan Kararlar ve Test Edilecek Değerler

## 21.1 Alınan Kararlar

1. Dikey ekran; hedef Android, ilk testler Windows.
2. Tek ray ve sık makaslar; tek temel hareket makasa dokunarak yön değiştirmek.
3. Trenin arkasından yüksek açılı kamera.
4. Çarpışmada en arkadaki vagon kopar; vagonsuz çarpışma bölümü bitirir.
5. Kömürsüz tren süzülüp durur.
6. Güçlendirmeler alınır alınmaz çalışır.
7. Motor hızı artırır, kömür tüketimini değiştirmez; vagon sayısı ayrı bir yükseltmedir.
8. İlk dikey dilim bir biyom ve üç kısa bölümden oluşur.
9. Model kapsamı 31 temel model ve 9 lokomotif yükseltme parçasıdır: oynanış nesnelerinin tamamı ve Yeşil Vadi (bkz. 2.5).
10. Modeller tek renk paleti dokusunu ve tek materyali paylaşır (bkz. 2.4).
11. Ders sunumundaki veri yapıları ve algoritmaların tamamı oyunda kullanılır (bkz. 13.9).

## 21.2 Prototipte Belirlenecek Değerler

- Bölüm süresi (ilk hedef 1–2 dakika).
- Bölüm hızları, makas sıklığı ve kilitlenme mesafesi.
- Kömür tüketimi ve süzülme süresi.
- Darbe sonrası dokunulmazlık süresi.
- Güçlendirme süreleri.
- Kapasiteler, maliyetler ve ödüller.

---

# 22. Kaynak Dokümanla Teknik Uyum

Bu GDD, verilen *IRON CARAVAN — Unity-101 Technical Onboarding* sunumundaki temel teknik çerçeveyi mobil oyun kapsamına göre seçerek kullanır:

- **Sayfa 6:** Oyuncunun gördüğü mekaniklerle veri yapılarının eşleştirilmesi.
- **Sayfa 7:** Özel koleksiyonlar, saf C# çekirdeği, ince MonoBehaviour bileşenleri, ScriptableObject verileri ve test gerekliliği.
- **Sayfa 8–12:** Unity bileşen/lifecycle ilkeleri, proje yapısı, data-driven tasarım ve performans yaklaşımı.
- **Sayfa 13:** Vagon zinciri için Doubly Linked List.
- **Sayfa 14:** FIFO olay akışı için Queue.
- **Sayfa 15:** Undo/Redo için Stack + Command.
- **Sayfa 16:** Zamanı geri sarma için Ring Buffer.
- **Sayfa 17:** Sorting algoritmaları.
- **Sayfa 18:** Öncelikli olaylar için Min-Heap; rota için BFS ve Dijkstra.
- **Sayfa 19–20:** Unit testleri ve Git/ekip çalışma ilkeleri.

Sunumdaki mekaniklerin aynısı oyuna aktarılmaz; veri yapıları ve algoritmaların tamamı bu oyunun kendi sistemlerinde kullanılır.

---

# 23. GDD Kapanış Özeti

**BuildYourTrain**, dikey ekranda oynanan renkli Low Poly bir Android arcade oyunudur. Oyuncu otomatik ilerleyen treninin önündeki makaslara dokunarak yön değiştirir; doğru kolu seçip kömür, demir ve yük kasaları toplar, engellerden kaçar ve vagonlarını korur. İstasyona ulaştırdığı yüklerle altın kazanır, motorunu güçlendirip daha uzun bir tren kurar.

İlk geliştirme hedefi, üç kısa bölümden oluşan ve baştan sona oynanabilen bir dikey dilimdir. Bu sürüm temel döngüyü kanıtlamalı ve bölüm 13'teki veri yapıları ile algoritmaları gerçek oyun sistemlerinde kullanmalıdır.
