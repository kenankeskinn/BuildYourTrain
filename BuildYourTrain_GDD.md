# BUILD YOUR TRAIN
## Game Design Document (GDD)

**Sürüm:** 0.1 — İlk tasarım taslağı  
**Tarih:** 19 Aralık 2026  
**Proje türü:** Üniversite teknik proje + yayınlanabilir mobil oyun hedefi  
**Hedef platformlar:** Android ve iOS  
**Oyun motoru:** Unity 6 LTS / URP / C#  
**Görsel yön:** Renkli Low Poly 3D  
**Kamera:** İzometrik  
**Oynanış yapısı:** Bölüm bazlı, kısa arcade yolculukları ve kalıcı tren geliştirme

> Bu doküman, verilen *Iron Caravan — Unity-101 Technical Onboarding* sunumundaki tren ve veri yapıları temasını mobil odaklı bir oyuna dönüştüren ilk GDD taslağıdır. Oyunun tam kapsamı prototip testleriyle netleştirilecektir.

---

# 1. Oyun Özeti

## 1.1 High Concept

Oyuncu eski ve küçük bir buharlı lokomotifle yola çıkar. Demiryolu boyunca kömür, demir ve yük kasaları toplar; kavşaklarda hangi rotayı izleyeceğine karar verir; engellerden kaçınır ve yolculuğunu bir istasyonda tamamlar. İstasyona ulaştırılan yük kasaları altına dönüştürülür. Kazanılan altın ve toplanan demir ile lokomotif, vagonlar ve trenin kapasitesi kalıcı olarak geliştirilir.

Her yeni bölüm oyuncuya daha uzun, daha değerli ve daha tehlikeli bir rota sunar. Temel motivasyon, başlangıçtaki küçük treni zamanla büyük, güçlü ve kişiselleştirilmiş bir demiryolu aracına dönüştürmektir.

## 1.2 Elevator Pitch

**“Küçük bir buharlı trenle yola çık, kaynakları topla, rotanı seç, yükünü istasyona ulaştır ve kazandıklarınla trenini büyüt. Her bölümde biraz daha güçlü bir lokomotif ve biraz daha uzun bir tren inşa et.”**

## 1.3 Tür ve Konumlandırma

- **Ana tür:** Arcade / Casual
- **İkincil tür:** Hybrid Casual / Light Tycoon
- **Oturum yapısı:** Kısa, tamamlanabilir bölümler
- **Ana deneyim:** Yolculuk sırasında anlık kararlar + istasyonda kalıcı gelişim
- **Kontrol karmaşıklığı:** Düşük; mobil dokunmatik ekrana uygun

Oyun klasik bir tren simülasyonu veya ayrıntılı bir demiryolu yönetim oyunu değildir. Oyuncudan gerçekçi tren sürüşü, sinyal yönetimi veya karmaşık ray inşası beklenmez. Amaç, kolay öğrenilen bir yolculuk oynanışını uzun vadeli tren geliştirme motivasyonuyla birleştirmektir.

## 1.4 Tasarım Sütunları

1. **Gözle görülür gelişim:** Her kalıcı geliştirme trenin görünümüne veya kapasitesine yansımalıdır. Oyuncu treninin büyüdüğünü yalnızca bir sayıdan değil, ekranda görerek anlamalıdır.
2. **Kolay öğrenilen yolculuk:** Tren otomatik ilerler. Oyuncunun temel kararları kaynak toplama, kavşak seçimi ve geçici güçlendirmeleri kullanma üzerine kuruludur.
3. **Kısa ama anlamlı bölümler:** Her yolculuk net bir başlangıca, hedefe ve ödüle sahip olmalıdır.
4. **Basit ekonomi:** Yalnızca üç toplanabilir kaynak bulunur. Kaynakların ne işe yaradığı ilk dakikalarda anlaşılmalıdır.
5. **Teknik gerekliliklerin doğal kullanımı:** Linked List, Queue, Stack, Sorting ve Heap, yalnızca ödev gereği eklenmiş bağımsız örnekler değil; oyunun sistemlerini destekleyen gerçek teknik bileşenler olmalıdır.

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

---

# 3. Platform ve Teknik Hedefler

## 3.1 Platform

- Android
- iOS

İlk geliştirme ve test sürecinde tek bir mobil cihaz sınıfına göre değil, düşük ve orta seviye cihazları da gözeten performans hedefi belirlenmelidir.

## 3.2 Ekran Yönü

**İlk prototip için öneri: Yatay ekran (landscape).** İzometrik görünümde yaklaşan ray ayrımlarını ve trenin arkasındaki vagon zincirini aynı anda göstermek yatay ekranda daha kolay olabilir. Bu karar kamera ve UI prototipinde gerçek cihaz üzerinde doğrulanmalıdır.

## 3.3 Performans İlkeleri

- Hedef, desteklenen cihazlarda akıcı ve kararlı bir kare hızıdır.
- Oyun sırasında sık `Instantiate` / `Destroy` çağrılarından kaçınılmalı; kaynaklar, efektler ve engeller için Object Pool kullanılmalıdır.
- `Update` içinde gereksiz bellek ayırımı, LINQ ve string birleştirme yapılmamalıdır.
- Referanslar `Awake` veya uygun başlatma anında alınmalı ve önbelleğe konmalıdır.
- Önce Unity Profiler ile ölçüm yapılmalı, sonra optimizasyon uygulanmalıdır.
- Mobil pil tüketimi, ısınma ve uzun süreli oturum performansı test edilmelidir.

---

# 4. Kamera ve Kontroller

## 4.1 Kamera

- **Kamera tipi:** İzometrik / yüksek açılı 3D takip kamerası.
- Kamera lokomotifi ve vagon zincirini rahatça gösterecek şekilde konumlanır.
- Görüş alanı, trenin önündeki yaklaşan kavşakları ve engelleri okuyabilecek kadar ileriye uzanır.
- Kamera trenin hareketini yumuşak biçimde takip eder; ani sıçramalar veya gereksiz kamera dönüşleri kullanılmaz.
- Ray yön değiştirdiğinde kamera dönüşü kontrollü ve oyuncunun yön algısını bozmayacak şekilde yapılır.

## 4.2 Hareket Modeli

**İlk prototip varsayımı:** Tren ray üzerinde otomatik ilerler. Oyuncu doğrudan hız veya fren kontrolü yapmaz. Böylece dikkat kaynak toplama, rota seçimi ve güçlendirme kararlarında kalır.

## 4.3 Kontroller

| Girdi | Eylem |
|---|---|
| Sola kaydırma veya sol rota butonu | Kavşakta sol rotayı seçer |
| Sağa kaydırma veya sağ rota butonu | Kavşakta sağ rotayı seçer |
| Güçlendirme butonuna dokunma | Hazır durumdaki geçici güçlendirmeyi etkinleştirir |
| Duraklat butonu | Oyunu duraklatır ve menüyü açar |

Kavşak seçiminin ekranda büyük ve anlaşılır işaretlerle sunulması gerekir. Kaydırma hareketi tek başına yeterince açık değilse sol/sağ rota butonları alternatif veya destekleyici kontrol olarak kullanılmalıdır.

## 4.4 Kontrol Tasarım İlkeleri

- Oyuncu bir bölümün temel kontrolünü ilk 30 saniye içinde öğrenebilmelidir.
- Ekranda aynı anda çok sayıda buton gösterilmemelidir.
- Rota seçimi için yeterli ön uyarı süresi verilmelidir.
- Güçlendirme butonu yalnızca kullanılabilir olduğunda belirginleşmelidir.
- Dokunma alanları küçük telefon ekranlarında da rahat kullanılabilecek büyüklükte olmalıdır.

---

# 5. Core Gameplay Loop

## 5.1 Ana Döngü

1. Oyuncu haritadan bir bölüm seçer.
2. İstasyonda trenini ve kalıcı geliştirmelerini kontrol eder.
3. Tren otomatik olarak yolculuğa başlar.
4. Oyuncu kömür, demir ve yük kasaları toplar.
5. Kavşaklarda kaynak, güvenlik veya daha kısa rota arasında seçim yapar.
6. Engellerden kaçınır ve yolculuk sırasında geçici güçlendirmeler edinir.
7. Hedef istasyona ulaşır.
8. Yük kasaları altına çevrilir; bölüm ve görev ödülleri verilir.
9. Oyuncu altın ve demir harcayarak kalıcı geliştirmeler yapar.
10. Yeni bölüm veya bölge açılır.

## 5.2 Oynanışın Üç Zaman Ölçeği

### Anlık Oynanış

- Kavşakta rota seçme.
- Kaynak kümelerini toplama.
- Engellerden kaçınma.
- Geçici güçlendirmeyi doğru zamanda kullanma.

### Bölüm İçi İlerleme

- Daha çok yük kasası toplama.
- Yakıtı dengeli kullanma.
- Tren hasarını kontrol etme.
- Bölüm hedeflerini ve isteğe bağlı görevleri tamamlama.

### Uzun Vadeli İlerleme

- Lokomotif seviyesini yükseltme.
- Yeni vagon tipleri açma ve trene ekleme.
- Vagon kapasitesini artırma.
- Yeni bölgeleri ve istasyonları açma.
- Daha zor bölümlere hazır hâle gelme.

## 5.3 Bölüm Süresi

**İlk hedef:** Bölüm başına yaklaşık 1–2 dakika. Bu süre kesin denge değeri değildir; prototip testlerinde bölüm uzunluğu, karar sıklığı ve tekrar oynama isteğine göre ayarlanmalıdır.

---

# 6. Bölüm Tasarımı

## 6.1 Bölüm Yapısı

Her bölüm dört temel parçadan oluşur:

1. **Başlangıç:** Oyuncuya bölümün hedefi ve ilk kaynak/engel türü gösterilir.
2. **Toplama:** Kaynak kümeleri, vagon fırsatları ve basit rota seçimleri sunulur.
3. **Meydan Okuma:** Daha karmaşık kavşaklar, engeller ve güçlendirme kullanımı gerektiren durumlar eklenir.
4. **Varış:** Tren hedef istasyona ulaşır; teslimat, ödül ve geliştirme ekranı açılır.

## 6.2 Bölüm Hedefleri

Her bölümün bir ana hedefi bulunur: hedef istasyona ulaşmak. Buna ek olarak isteğe bağlı görevler bulunabilir:

- Belirli miktarda kömür toplamak.
- Belirli miktarda demir toplamak.
- En az belirli sayıda yük kasasını teslim etmek.
- Hasar almadan varmak.
- Bir geçici güçlendirmeyi doğru noktada kullanmak.

İsteğe bağlı görevler ana ilerlemeyi engellememeli; ek ödül veya başarı hissi sağlamalıdır.

## 6.3 Bölge Önerileri

| Bölge | Görsel tema | Oynanışta tanıtılan unsur |
|---|---|---|
| Yeşil Vadi | Yeşil tepeler, ahşap köprüler, küçük istasyonlar | Temel kontrol ve kaynak toplama |
| Bozkır | Altın sarısı düzlükler, eski raylar | Daha sık kavşaklar ve uzun rotalar |
| Dağ Geçidi | Kayalıklar, tüneller, yüksek köprüler | Dar yollar ve çevresel engeller |
| Kar Bölgesi | Kar kaplı ormanlar ve buzlu raylar | Görüşü etkileyen hava olayları |
| Sanayi Bölgesi | Fabrikalar, depolar, metal köprüler | Daha yoğun engel dizilimleri ve değerli yükler |

İlk oynanabilir sürümde tüm bölgelerin yapılması gerekmez. İlk biyom, temel mekanikleri kanıtlamak için yeterlidir.

## 6.4 Zorluk Eğrisi

Zorluk yeni engelleri aynı anda ekleyerek değil, mekanikleri sırayla tanıtarak artırılmalıdır.

- İlk bölüm: Otomatik hareket ve tek rota seçimi.
- İkinci bölüm: Kömür ve demir toplama.
- Üçüncü bölüm: Yük kasası ve teslimat ödülü.
- Sonraki bölümler: Daha fazla kavşak, sınırlı yakıt, vagon kapasitesi ve geçici güçlendirme kararları.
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

- Lokomotif yolculuk boyunca belirli aralıklarla kömür tüketir.
- Oyuncu ray üzerinde kömür toplayarak yakıt miktarını yeniler.
- Kömür seviyesi düşerse trenin performansı azalabilir; ilk tasarımda yakıtın sıfırlanması anında bölüm kaybettirmemelidir.
- Düşük yakıt durumunda tren yavaşlar veya hızlanma kabiliyeti azalır.
- Kazan geliştirmeleri kömür kapasitesini artırabilir veya tüketimi azaltabilir.

Bu yapı, yakıtı anlamlı kılar ancak oyuncuyu tek bir kaynağı kaçırdığı için hemen cezalandırmaz.

## 7.3 Demir — Geliştirme Malzemesi

- Demir, yolculuk sırasında toplanır ve oyuncunun kalıcı envanterine eklenir.
- Lokomotif parçaları, vagon üretimi ve bazı yükseltmeler demir gerektirir.
- Demir, altınla birlikte geliştirme maliyetinin bir parçası olabilir.
- Demir kullanımı istasyon/atölye ekranında açıkça gösterilmelidir.

## 7.4 Yük Kasası — Teslimat ve Altın

- Yük kasaları trenin yük kapasitesine eklenir.
- Toplam yük kapasitesi, takılı yük vagonlarına bağlıdır.
- Kapasite dolduğunda oyuncu yeni kasa alamaz; daha fazla kapasite için yük vagonu eklemeli veya geliştirmelidir.
- Hedef istasyona ulaştırılan kasalar otomatik olarak teslim edilir ve altına çevrilir.
- Teslimat değeri, bölümün temel ödül tablosu üzerinden hesaplanır.

Yük kasalarının farklı değer katsayıları olabilir; bunlar yeni kaynak türleri değil, aynı yük kasası kaynağının kalite/değer özellikleridir. İlk MVP'de tek tip kasa kullanılması önerilir.

## 7.5 Altın — Oyun Para Birimi

- Yük kasalarının teslim edilmesinden kazanılır.
- Bölüm tamamlama ve isteğe bağlı hedeflerden eklenebilir.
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

Tren iki ana bileşenden oluşur:

- **Lokomotif:** Trenin hareketini, hızını, yakıt tüketimini ve genel dayanıklılığını belirler.
- **Vagonlar:** Kaynak veya yük taşıma kapasitesi sağlar; bazıları özel faydalar sunar.

Vagonlar trenin arkasına fiziksel olarak bağlanır. Yeni vagon eklendiğinde trenin uzunluğu ekranda görünür biçimde artar.

## 8.2 İlk Vagon Türleri

| Vagon | Ana işlev |
|---|---|
| Yük Vagonu | Taşınabilecek yük kasası kapasitesini artırır |
| Kömür Vagonu | Daha fazla yakıt taşınmasını sağlar |
| Maden Vagonu | Demir toplama/depolama kapasitesini artırır |
| Zırhlı Vagon | Çarpışmalarda treni korumaya yardımcı olur |

İlk MVP'de tüm vagon tiplerinin tamamlanması gerekmez. Yük vagonu ve bir destek vagonu ile başlamak yeterlidir.

## 8.3 Vagon Ekleme ve Çıkarma

- Oyuncu istasyondaki atölyeden yeni vagon satın alıp trene ekleyebilir.
- Vagonlar tren zincirinin sonuna eklenebilir.
- Atölyede oyuncu vagonların sırasını değiştirebilir.
- İstenmeyen vagon çıkarılabilir veya daha gelişmiş bir modelle değiştirilebilir.
- Vagon düzeni değiştiğinde tren takip mesafeleri ve görsel bağlantıları yeniden hesaplanmalıdır.

Vagonların araya eklenmesi ve çıkarılması, teknik tarafta Doubly Linked List kullanımının temel gerekçesidir.

## 8.4 Tren Görsel Gelişimi

Kalıcı gelişim ekranda görünür olmalıdır:

- Lokomotif gövdesi, kazanı veya tekerlekleri yükseltme seviyesine göre değişebilir.
- Yeni vagonlar fiziksel olarak tren zincirine eklenir.
- Vagonların rengi, yük modeli veya küçük dekorasyonları geliştirilebilir.
- Yükseltme animasyonu oyuncuya satın almanın etkisini hissettirmelidir.

---

# 9. Kalıcı Geliştirmeler

Kalıcı geliştirmeler istasyondaki atölyede yapılır ve sonraki bölümlerde de korunur.

## 9.1 Geliştirme Kategorileri

| Kategori | Örnek geliştirme | Etkisi |
|---|---|---|
| Motor | Gelişmiş pistonlar | Hızlanma ve seyir hızı artar |
| Kazan | Verimli kazan | Kömür tüketimi azalır veya yakıt kapasitesi artar |
| Şasi | Güçlendirilmiş gövde | Çarpışma dayanımı artar |
| Yük Sistemi | Genişletilmiş yük alanı | Daha fazla yük kasası taşınır |
| Vagon Üretimi | Yeni vagon modelleri | Yeni taşıma veya savunma işlevleri açılır |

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

Geçici güçlendirmeler yolculuğun temposunu ve karar çeşitliliğini artırır. Bunlar kalıcı yükseltmelerle karıştırılmamalıdır.

## 10.1 Güçlendirme Örnekleri

| Güçlendirme | Etki | Tasarım notu |
|---|---|---|
| Turbo Buhar | Kısa süreli hız artışı | Tehlikeli veya uzun düzlüklere uygun |
| Mıknatıs | Yakındaki kaynakları kendine çeker | Kaynak toplama hatalarını azaltır |
| Koruma Kalkanı | Bir çarpışmayı engeller | Riskli bölümlerde kullanılabilir |
| Yük Koruması | Bir süre yük kaybını önler | Çok sayıda yük kasası taşırken değerlidir |

## 10.2 Kullanım Kuralları

- Güçlendirmeler bölüm sırasında pickup, ödül kapısı veya özel rota üzerinden kazanılır.
- İlk prototipte aynı anda yalnızca bir güçlendirme aktif olabilir.
- Güçlendirme ya süreyle ya da kullanım hakkıyla sınırlıdır.
- Aktif güçlendirme simgesi ve kalan süresi HUD üzerinde gösterilir.
- Güçlendirme süresi bittiğinde görsel ve sesli geri bildirim verilir.

## 10.3 Dengeleme

- Güçlendirmeler ana oynanışı gereksiz hâle getirmemelidir.
- Kalkan, kötü rota seçimini her zaman telafi eden sınırsız bir çözüm olmamalıdır.
- Mıknatıs kaynak toplama kolaylığı sağlar; kapasite sınırını ortadan kaldırmaz.
- Turbo, kontrolsüz hız artışı yüzünden kavşakların okunmasını zorlaştırmamalıdır.

---

# 11. Engeller, Hasar ve Başarı Koşulları

## 11.1 Engel Türleri

İlk bölüm setinde az sayıda ve görsel olarak ayırt edilebilir engel kullanılmalıdır:

- Kırık ray veya kapalı hat.
- Ray üzerindeki kaya/kütük gibi sabit engel.
- Dar köprü veya dar geçit.
- Hava olayı nedeniyle riskli hâle gelen rota.

Yeni engeller bölüm ilerledikçe tanıtılmalıdır.

## 11.2 Çarpışma Davranışı

İlk prototip için önerilen kural:

- Hafif çarpışma trenin hızını düşürür ve/veya taşınan yükün bir kısmına zarar verir.
- Zırhlı vagon veya koruma güçlendirmesi bir çarpışmanın etkisini azaltabilir.
- Ağır çarpışma lokomotif dayanıklılığını düşürür.
- Dayanıklılık tamamen biterse bölüm başarısız olur.

Bu sistemin cezalandırıcı olmaması gerekir. İlk bölümlerde oyuncuya hata payı tanınmalıdır.

## 11.3 Bölüm Başarısı

- Oyuncu hedef istasyona ulaşır.
- Teslim edilebilen yük kasaları altına çevrilir.
- Ana bölüm ödülü verilir.
- İlerleme kaydedilir ve sıradaki bölüm açılır.

## 11.4 Bölüm Başarısızlığı

- Lokomotif dayanıklılığının sıfırlanması gibi net bir başarısızlık koşulu gerçekleşir.
- Oyuncuya bölümde topladığı kaynakların ve kaybedilen yüklerin özeti gösterilir.
- Yeniden deneme seçeneği sunulur.
- Oyuncu gereksiz yere uzun menülerden geçirilmeden tekrar başlayabilir.

Yakıtın bitmesi tek başına anında başarısızlık sebebi olmamalıdır; ilk tasarımda düşük yakıt performansı düşürür. Bu kural prototip testlerinde tekrar değerlendirilebilir.

---

# 12. UI / UX Tasarımı

## 12.1 Ana Ekran Akışı

1. Ana Menü
2. Bölge / Bölüm Haritası
3. İstasyon ve Atölye
4. Yolculuk
5. Bölüm Sonucu
6. Geliştirme / Ödül değerlendirmesi

## 12.2 Yolculuk HUD'ı

HUD mümkün olduğunca sade olmalıdır. Önerilen bileşenler:

- Kömür/yakıt göstergesi.
- Demir miktarı.
- Taşınan yük kasası sayısı ve toplam kapasite.
- Bölüm ilerleme göstergesi.
- Aktif geçici güçlendirme ve etkinleştirme butonu.
- Tren dayanıklılığı göstergesi.
- Duraklatma butonu.

## 12.3 Atölye Ekranı

- Tren 3D olarak merkezde gösterilir.
- Vagonlar seçilebilir ve sıraları değiştirilebilir.
- Lokomotif yükseltmeleri kategori bazında listelenir.
- Yükseltmenin maliyeti ve etkisi açıkça gösterilir.
- Satın alma sonrasında tren modeli/istatistikleri güncellenir.
- Vagon sırası düzenleme ekranında Undo/Redo kullanılabilir.

## 12.4 Bölüm Sonu Ekranı

- Teslim edilen yük kasası sayısı.
- Kazanılan altın.
- Toplanan demir.
- Kullanılan veya elde edilen güçlendirmeler.
- Ana ve isteğe bağlı hedeflerin durumu.
- Sonraki bölümün kilidini açma durumu.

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

**Kullanım alanı:** Trenin arkasındaki vagonların eklenmesi, araya yerleştirilmesi, çıkarılması ve yeniden sıralanması.

Önerilen sınıflar:

- `DoublyLinkedList<T>`
- `DLNode<T>`
- `TrainChain`
- `WagonRuntime`

Temel operasyonlar:

- `AddLast(wagon)`: Yeni vagonu trenin sonuna ekler.
- `InsertAfter(node, wagon)`: Seçili vagonun arkasına yeni vagon ekler.
- `Remove(node)`: Vagonu zincirden çıkarır.
- `MoveAfter(node, targetNode)`: Atölyede sıralama değişikliğini zincir bağlantılarıyla uygular.

**Neden Linked List?** Tren zinciri sık sık büyüyüp küçülebilir ve vagonlar araya eklenebilir. Bir vagon eklendiğinde/çıkarıldığında dizideki diğer bütün elemanları kaydırmak yerine komşu düğümlerin bağlantıları güncellenir.

**Karmaşıklık hedefi:** Bilinen node üzerinden ekleme/çıkarma O(1); zinciri baştan sona görüntülemek ve takip mesafelerini güncellemek O(n).

## 13.3 Queue — Bölüm Olayları ve Spawn Sırası

**Kullanım alanı:** Bölümde önceden tasarlanmış kaynak kümeleri, engel dizileri ve güçlendirme fırsatlarının doğru sırada oyuna çıkarılması.

Önerilen sınıflar:

- `RingQueue<T>` veya `ArrayQueue<T>`
- `TrackEventQueue`
- `TrackSpawnEvent`

Bölüm verisinde belirlenen olaylar başlangıçta kuyruğa eklenir. Tren ilgili mesafeye ulaştığında sıradaki olay kuyruktan çıkarılır ve dünyaya yerleştirilir.

FIFO davranışı, oyuncunun önündeki bölüm akışının tasarlanan sırayla işlenmesini sağlar. Döngüsel tampon kullanımı, baş/son indekslerinin sürekli kaydırılmasını engeller.

**Karmaşıklık hedefi:** Enqueue ve Dequeue amortize O(1); sabit kapasiteli ring queue'da normal durumda O(1).

## 13.4 Stack — Atölye Undo / Redo

**Kullanım alanı:** Oyuncunun atölyede vagon sıralamasında yaptığı değişiklikleri geri alması veya yeniden uygulaması.

Önerilen sınıflar:

- `ArrayStack<T>`
- `ITrainEditCommand`
- `TrainEditHistory`

İki stack tutulur:

- `UndoStack`: En son düzenleme komutunu saklar.
- `RedoStack`: Geri alınan komutları saklar.

Örnek komutlar:

- `AttachWagonCommand`
- `RemoveWagonCommand`
- `MoveWagonCommand`

Oyuncu yeni bir düzenleme yaptığında UndoStack'e komut eklenir ve RedoStack temizlenir. Undo, son komutu geri alıp RedoStack'e taşır. Redo, komutu tekrar uygular.

**Karmaşıklık hedefi:** Push ve Pop O(1).

## 13.5 Sorting — Atölye ve Kargo Manifestosu

**Kullanım alanı:** Atölyedeki yükseltmeleri maliyet, etki veya seviye bilgisine göre sıralamak; teslim edilen yüklerin manifestosunu değer veya toplama sırasına göre göstermek.

Önerilen algoritmalar:

- `InsertionSort`: Yeni açılan yükseltme veya küçük listenin neredeyse sıralı olduğu durumlarda.
- `MergeSort`: Daha büyük kargo manifestosu veya yükseltme listesinin kararlı biçimde sıralanmasında.

Kullanıcıya sunulabilecek sıralama seçenekleri:

- Maliyete göre düşükten yükseğe.
- Etkiye göre yüksekten düşüğe.
- Toplanma sırasına göre.

Bu listeleme sistemi oynanışı yavaşlatmamalı; esas amaç veriyi anlaşılır sunmak ve sıralama algoritmalarını gerçek bir oyun ekranında kullanmaktır.

**Karmaşıklık hedefi:** Insertion Sort genel durumda O(n²), neredeyse sıralı küçük listelerde verimli; Merge Sort O(n log n), ek bellek kullanır ve kararlıdır.

## 13.6 Heap — Öncelikli Olay Zamanlayıcısı

**Kullanım alanı:** Yolculuk sırasında mesafe veya zamana göre tetiklenmesi gereken dinamik olayları öncelik sırasıyla işlemek.

Önerilen sınıflar:

- `MinHeap<TItem, TPriority>`
- `EventScheduler`
- `ScheduledEvent`

Örnek olaylar:

- Bir sonraki hava olayı.
- Zamanlı güçlendirme fırsatı.
- Özel engel uyarısı.
- Bölüm içi bonus olayı.

En yakın tetikleme mesafesine veya en yüksek öncelik değerine sahip olay Heap'in tepesinde tutulur. Yeni olay eklendiğinde veya önceliği değiştiğinde heap düzeni güncellenir.

**Karmaşıklık hedefi:** Push ve Pop O(log n); en yüksek öncelikli olayı görme O(1).

## 13.7 Veri Yapısı Eşleştirme Özeti

| Veri yapısı | Oyun sistemi | Oyuncuya görünen karşılık |
|---|---|---|
| Doubly Linked List | `TrainChain` | Vagon ekleme, çıkarma ve sıralama |
| Queue | `TrackEventQueue` | Bölüm olaylarının sırayla ortaya çıkması |
| Stack | `TrainEditHistory` | Atölyede Undo / Redo |
| Sorting | `UpgradeBoard`, `CargoManifest` | Yükseltme ve yük listesini sıralama |
| Heap | `EventScheduler` | Yaklaşan özel olayların öncelikli tetiklenmesi |

## 13.8 Test Gereksinimleri

### EditMode Testleri

- Linked List başa/sona/araya ekleme ve çıkarma sonrası bağlantılar doğru mu?
- Tek elemanlı ve boş listede Remove güvenli mi?
- Queue dolduğunda veya ring indeksleri döndüğünde sıra korunuyor mu?
- Stack boşken Pop/TryPop doğru davranıyor mu?
- Undo ardından Redo, vagon sırasını tam olarak geri getiriyor mu?
- Sorting eşit değerlerde kararlı sıralamayı koruyor mu?
- Heap'e farklı öncelikte olaylar eklendiğinde doğru sırada çıkarılıyor mu?

### PlayMode Testleri

- Lokomotif hareket ettiğinde vagonlar doğru mesafede takip ediyor mu?
- Vagon eklendiğinde tren zinciri görsel olarak güncelleniyor mu?
- Kaynak toplama kapasite sınırlarına uyuyor mu?
- Yük kasaları istasyona varıldığında doğru altın miktarına dönüşüyor mu?
- Geçici güçlendirme süresi bittiğinde etkisi kaldırılıyor mu?
- Bölüm tamamlanınca doğru bölüm ve ekonomi verileri kaydediliyor mu?

Her veri yapısı değişikliği ilgili testlerle birlikte teslim edilmelidir. Karmaşıklık notları kod incelemesinde belirtilmelidir.

---

# 14. Unity Proje Yapısı Önerisi

```text
Assets/_Project/
├── Art/
│   ├── Environment/
│   ├── Trains/
│   ├── Wagons/
│   └── UI/
├── Audio/
├── Data/
│   ├── Levels/
│   ├── Wagons/
│   ├── Upgrades/
│   ├── Resources/
│   └── PowerUps/
├── Prefabs/
│   ├── Locomotive/
│   ├── Wagons/
│   ├── Pickups/
│   ├── Obstacles/
│   └── VFX/
├── Scenes/
│   ├── Boot/
│   ├── MainMenu/
│   ├── Workshop/
│   └── Level/
├── Scripts/
│   ├── Core/
│   │   ├── Collections/
│   │   └── Simulation/
│   ├── Gameplay/
│   ├── Train/
│   ├── Economy/
│   ├── Levels/
│   ├── UI/
│   └── Audio/
└── Tests/
    ├── EditMode/
    └── PlayMode/
```

Önerilen assembly ayrımı:

- `Game.Collections`: Unity referansı olmayan özel koleksiyonlar.
- `Game.Core`: Saf C# veri modelleri ve simülasyon kuralları.
- `Game.Runtime`: Unity bileşenleri, input, görsel temsil ve sahne bağlantısı.
- `Game.Tests`: EditMode ve PlayMode testleri.

Unity bağımlılıkları alt katmanlara doğru akmalı; saf C# koleksiyonları doğrudan `MonoBehaviour` veya `UnityEngine` sınıflarına bağlı olmamalıdır.

---

# 15. Veri Tabanlı Tasarım

Aşağıdaki tanımların ScriptableObject tabanlı olması önerilir:

- `WagonDefinition`: Vagon türü, kapasite, ağırlık, prefab ve görsel bilgiler.
- `UpgradeDefinition`: Yükseltme adı, maliyeti, seviyesi ve etkisi.
- `LevelDefinition`: Bölüm uzunluğu, olay sırası, kaynak yerleşimleri, hedef istasyon.
- `ResourceDefinition`: Kaynak türü, ikon, değer ve toplama efekti.
- `PowerUpDefinition`: Güçlendirme türü, süresi, etki değeri ve prefab/ikon bilgisi.

Statik tanımlar ScriptableObject içinde tutulmalı; oyuncunun anlık yakıtı, topladığı demir, aktif güçlendirme süresi ve vagonların mevcut durumu gibi çalışma zamanı verileri ayrı runtime sınıflarında saklanmalıdır.

---

# 16. MVP — İlk Oynanabilir Sürüm

İlk sürümün amacı tüm oyunu bitirmek değil, temel döngünün eğlenceli olduğunu kanıtlamaktır.

## 16.1 MVP İçeriği

- İzometrik takip kamerası.
- Otomatik ilerleyen lokomotif.
- Kavşaklarda iki rota arasından seçim.
- Kömür, demir ve yük kasası toplama.
- Yük kasalarının hedef istasyonda altına dönüşmesi.
- Linked List ile çalışan vagon zinciri.
- En az iki vagon türü.
- En az iki kalıcı lokomotif geliştirmesi.
- En az iki geçici güçlendirme.
- Basit engeller ve çarpışma/hasar davranışı.
- Bölüm sonu ödül ekranı.
- İlk biyomda üç kısa bölüm.
- Seçilen beş teknik konunun temel implementasyonu ve testleri.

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

**Hedef:** İzometrik kamera altında lokomotifin ray üzerinde hareket etmesi.

Teslimatlar:
- Basit test sahnesi ve ray yolu.
- Otomatik tren hareketi.
- Kamera takibi.
- Temel input prototipi.
- İlk performans kontrolü.

## Sprint 2 — Tren Zinciri ve Vagonlar

**Hedef:** Trenin fiziksel olarak büyüyebilmesi.

Teslimatlar:
- Doubly Linked List.
- Lokomotif ve vagon takip sistemi.
- Vagon ekleme/çıkarma.
- En az bir vagon prefabı.
- Linked List unit testleri.

## Sprint 3 — Kaynaklar ve Bölüm Akışı

**Hedef:** Yolculuğun kaynak toplama döngüsünü oluşturmak.

Teslimatlar:
- Kömür, demir ve yük kasası pickup'ları.
- Kaynak kapasitesi ve yakıt sistemi.
- Queue tabanlı bölüm olay akışı.
- Hedef istasyon ve bölüm tamamlama.
- Teslimat karşılığı altın kazanma.

## Sprint 4 — Atölye ve Kalıcı Geliştirme

**Hedef:** Oyuncunun yolculuktan kazandıklarını harcayabilmesi.

Teslimatlar:
- Atölye ekranı.
- Altın/demir maliyet sistemi.
- İlk kalıcı yükseltmeler.
- Vagon sıralama ekranı.
- Stack tabanlı Undo/Redo.

## Sprint 5 — Güçlendirmeler ve Olay Zamanlayıcısı

**Hedef:** Bölüm içi karar çeşitliliği oluşturmak.

Teslimatlar:
- Geçici güçlendirmeler.
- Heap tabanlı EventScheduler.
- Engeller ve hasar sistemi.
- Güçlendirme HUD'ı.

## Sprint 6 — Sıralama, Test ve Dikey Dilim

**Hedef:** Baştan sona oynanabilir bir demo.

Teslimatlar:
- UpgradeBoard/CargoManifest sıralama sistemi.
- Sorting implementasyonları ve testleri.
- Üç tamamlanabilir bölüm.
- UI ve ses geri bildirimleri.
- EditMode / PlayMode testleri.
- Mobil cihaz performans testi.
- Oynanabilir dikey dilim.

---

# 18. Başarı Ölçütleri ve Test Soruları

Bu proje için ilk aşamada ticari başarı rakamları belirlemek yerine oynanışın çalışıp çalışmadığı ölçülmelidir.

## 18.1 Oynanış Testleri

- Oyuncu trenin nasıl kontrol edildiğini açıklama olmadan anlayabiliyor mu?
- Oyuncu kavşak kararını zamanında verebiliyor mu?
- Kaynakların ne işe yaradığını karıştırıyor mu?
- Bir bölüm sonunda yaptığı geliştirmeyi görsel olarak fark ediyor mu?
- Yeni vagon eklemek oyuncuya yeterince tatmin edici geliyor mu?
- Bölüm süresi tekrar denemek için uygun mu?
- Kömür azaldığında oyuncu bunun nedenini ve çözümünü anlayabiliyor mu?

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
| Tren çok uzadığında kamera ve takip sistemi karmaşıklaşır | Vagonlar görünmez veya üst üste biner | Kamera mesafesi ve takip aralığı için maksimum tren uzunluğu testi |
| İzometrik kamerada rota seçimi okunmaz | Oyuncu yanlışlıkla rota seçer | Kavşak öncesi işaret, renk ve yeterli karar süresi |
| Kaynak ekonomisi gereğinden karmaşıklaşır | Oyuncu neyi neden topladığını anlayamaz | Üç kaynak türü sınırını korumak; her kaynağa tek ana görev vermek |
| Bölümler birbirine benzer | Tekrar oynama isteği azalır | Yeni biyom, rota düzeni ve engelleri kontrollü biçimde tanıtmak |
| Kalıcı gelişim çok yavaş hissedilir | Oyuncu ilerleme motivasyonunu kaybeder | Erken bölümlerde sık ve görünür yükseltmeler vermek |
| Teknik sistemler yalnızca ders için eklenmiş görünür | Kod ve oynanış arasında bağ kopar | Her veri yapısını gerçek bir oyun sistemine bağlamak ve test etmek |
| Mobil cihazlarda performans düşer | Akıcılık bozulur | Object Pool, düşük maliyetli materyaller, sade geometri ve Profiler testi |

---

# 20. Yayın ve Genişletme Planı

## 20.1 İlk Yayın Hedefi

İlk hedef, temel tren geliştirme döngüsünü ve bölüm tasarımını yeterince iyi çalışan küçük bir mobil sürüme dönüştürmektir. İlk sürümde çok sayıda sistem eklemek yerine, az sayıda ama tamamlanmış bölüm ve anlaşılır yükseltme sistemi tercih edilmelidir.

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

# 21. Açık Tasarım Varsayımları

Aşağıdaki kararlar GDD'nin oynanabilir bir ilk sürüme dönüşebilmesi için öneri olarak eklenmiştir. Prototip testleriyle doğrulanmalıdır:

1. **Ekran yönü:** İzometrik görünüm ve tren zincirinin okunabilirliği için yatay ekran önerilmiştir.
2. **Tren hareketi:** Tren otomatik ilerler; oyuncu hız/fren yerine kavşaklarda rota seçer.
3. **Bölüm süresi:** İlk hedef yaklaşık 1–2 dakikadır.
4. **Yakıtın bitmesi:** Kömürün sıfırlanması doğrudan başarısızlık yaratmaz; performans düşürür.
5. **Hasar:** Çarpışma dayanıklılığı düşürür; dayanıklılık sıfırlanırsa bölüm başarısız olur.
6. **Güçlendirme yuvası:** İlk prototipte aynı anda bir güçlendirme aktif tutulur.
7. **Vagon düzenleme:** Oyuncu atölyede vagon sırasını değiştirebilir; bu işlem Undo/Redo ile geri alınabilir.
8. **İlk içerik kapsamı:** İlk dikey dilim bir biyom ve üç kısa bölümden oluşur.

Bu varsayımlar tasarımın tamamlanmış ve değiştirilemez hükümleri değildir. İlk prototipte en çok kamera okunabilirliği, rota seçimi, trenin fiziksel büyüme hissi ve bölüm sonundaki ödül-geliştirme döngüsü test edilmelidir.

---

# 22. Kaynak Dokümanla Teknik Uyum

Bu GDD, verilen *IRON CARAVAN — Unity-101 Technical Onboarding* sunumundaki temel teknik çerçeveyi mobil oyun kapsamına göre seçerek kullanır:

- **Sayfa 6:** Oyuncunun gördüğü mekaniklerle veri yapılarının eşleştirilmesi.
- **Sayfa 7:** Özel koleksiyonlar, saf C# çekirdeği, ince MonoBehaviour bileşenleri, ScriptableObject verileri ve test gerekliliği.
- **Sayfa 8–12:** Unity bileşen/lifecycle ilkeleri, proje yapısı, data-driven tasarım ve performans yaklaşımı.
- **Sayfa 13:** Vagon zinciri için Doubly Linked List.
- **Sayfa 14:** FIFO olay akışı için Queue.
- **Sayfa 15:** Undo/Redo için Stack + Command.
- **Sayfa 17:** Sorting algoritmaları.
- **Sayfa 18:** Öncelikli olaylar için Min-Heap.
- **Sayfa 19–20:** Unit testleri ve Git/ekip çalışma ilkeleri.

Tüm sunum mekaniklerinin oyuna aktarılması hedeflenmez. Bu GDD, özellikle kullanılması kararlaştırılan Linked List, Queue, Stack, Sorting ve Heap sistemlerine odaklanır.

---

# 23. GDD Kapanış Özeti

**BuildYourTrain**, kısa ve anlaşılır izometrik tren yolculuklarını kalıcı tren geliştirme sistemiyle birleştiren renkli Low Poly bir mobil arcade oyunudur. Oyuncu otomatik ilerleyen treninin rotasını seçer; kömür, demir ve yük kasaları toplar; yüklerini istasyona ulaştırarak altın kazanır; yeni vagonlar ve lokomotif geliştirmeleriyle trenini büyütür. Yolculuk sırasında kazanılan geçici güçlendirmeler anlık kararları çeşitlendirirken, istasyondaki kalıcı yükseltmeler uzun vadeli ilerlemeyi sağlar.

İlk geliştirme hedefi, üç kısa bölümden oluşan ve baştan sona oynanabilen bir dikey dilimdir. Bu sürüm, eğlenceli temel döngüyü kanıtlamalı ve Linked List, Queue, Stack, Sorting ve Heap veri yapılarını gerçek oyun sistemlerinde kullanmalıdır.
