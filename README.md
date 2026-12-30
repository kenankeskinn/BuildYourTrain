# Build Your Train

Unity 6.7 LTS ile yapılmış, dikey ekranda oynanan Low Poly bir tren arcade oyunu. Üniversite projesi olarak ders konusu veri yapılarını ve algoritmaları gerçek oyun sistemlerinde kullanır. Hedef platform **Android**; **0.1.0** sürümü testler için Windows'a derlenir.

## Oynanış

Tren kendiliğinden ilerler. Ray sık sık ikiye ayrılır; **makasa tıklayarak** hangi koldan gideceğinizi seçersiniz.

- **Topla:** Kömür yakıtı doldurur, demir yükseltmelerde kullanılır, yük kasaları istasyonda altına dönüşür.
- **Kaçın:** Engele çarpınca en arkadaki vagon yüküyle birlikte kopar. Vagonsuz çarpmak veya kömürsüz kalmak bölümü bitirir.
- **Güçlendirmeler:** Turbo, Mıknatıs, Kalkan, Yük Koruması ve Zamanı Geri Sarma.
- **Geliştir:** Atölyede motor, kazan, şasi ve vagon yükseltmeleri alın; vagon sırasını düzenleyin.
- **İlerle:** İstasyon haritasında üç bölümü tamamlayın, skor tablosunda yerinizi görün.

Kontroller yalnızca faredir: makas, menüler ve vagon sürükleme.

## Veri yapıları

Hepsi projede sıfırdan yazıldı: `Assets/_ProjectMain_/Scripts/Core/DataStructures/`

| Veri yapısı | Nerede kullanılıyor | Ne için |
|---|---|---|
| Doubly Linked List | `TrainChain` | Vagon ekleme, sıralama, ters çevirme, sondan koparma |
| Queue | `TrackStreamer` | Çatalların sırayla gelmesi ve ray parçalarının yeniden kullanılması |
| Queue | `TrainChain` | Kopan vagonlar, sahip olunan vagonlar, güvene alınan yük |
| Queue | `StationGraph`, `RoutePlanner` | Komşu hat listeleri ve BFS |
| Stack | `EditHistory` | Atölyede Geri Al / Yinele |
| Stack | `RoutePlanner` | Bulunan rotayı baştan sona dizmek |
| Ring Buffer | `TimeRewind` | Zamanı Geri Sarma için son saniyelerin kaydı |
| Min-Heap | `EventScheduler` | Güçlendirme bitişi, uyarı ve dokunulmazlık süreleri |
| Min-Heap | `RoutePlanner` | Dijkstra öncelik kuyruğu |
| Min-Heap | `CargoManifest` | En değerli beş kasa |
| Graph | `StationGraph` | İstasyonlar (düğüm) ve hatlar (ağırlıklı kenar) |

## Algoritmalar

| Algoritma | Nerede kullanılıyor | Karmaşıklık |
|---|---|---|
| BFS | `RoutePlanner.FindReachable`: ulaşılabilen istasyonlar | O(V + E) |
| Dijkstra | `RoutePlanner.FindShortest`: haritada en kısa rota | O((V + E) log V) |
| Merge Sort | `CargoManifest`: yükü değere göre sıralama | O(n log n), kararlı |
| Merge Sort | `TrainUpgrades`: vagonları Otomatik Diz | O(n log n), kararlı |
| Insertion Sort | `WorkshopScreen`: yükseltmeleri maliyete göre sıralama | O(n²), küçük listede hızlı |
| Hibrit Quick Sort | `ScoreBoard`: skor tablosu (küçük parçalarda Insertion Sort) | ortalama O(n log n) |
| Heap ile kısmi sıralama | `CargoManifest.MostValuable`: en değerli beş kasa | O(n log k) |

## Proje yapısı

```
Assets/_ProjectMain_/Scripts/
  Core/       Unity'den bağımsız oyun mantığı ve veri yapıları
  Gameplay/   Tren, raylar, güçlendirmeler, kayıt
  UI/         UI Toolkit ekranları
  Tests/      EditMode testleri
```

Testler: Unity'de **Window > General > Test Runner > EditMode**.

## Çalıştırma

- **Editörde:** Unity 6000.7.0f1 ile açın, `Assets/_ProjectMain_/Scenes/MainMenu.unity` sahnesinde Play'e basın.
- **Windows:** Derlenmiş klasördeki `BuildYourTrain.exe` dosyasını çalıştırın.

Tasarım ayrıntıları: [Assets/BuildYourTrain_GDD.md](Assets/BuildYourTrain_GDD.md)

## Yapay zekâ kullanımı

- 3D modeller Claude Code ile üretildi. 
- Arayüz elemanları Claude Code ile üretildi. 
- Test scriptleri Claude Code ile tasarlandı.
- Readme ve GDD tasarımları Claude Code ile tasarlandı.
- UI scriptleri Claude Code ile üretildi.
