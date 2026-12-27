# Adım 1: Hareket, makas ve kamera

**Durum:** Onaylandı (27 Aralık 2026)
**Kaynak:** GDD bölüm 4 ve Sprint 1; hocanın sunumu (Iron Caravan, s. 7, 10, 19, 22)

## Amaç

Telefonda denenebilen en küçük yolculuk: lokomotif kendiliğinden ilerler, oyuncu makasa dokunarak onu çevirir, kamera takip eder. Bu adım "makas çevirmek eğlenceli ve okunaklı mı?" sorusunu yanıtlar.

## Kapsam

**Var:** `Stack` ve `Queue` testleri, otomatik hareket, çatal dizisi, makas seçimi ve kilidi, yön oku ve kol, dokunma girdisi, takip kamerası, dikey ekran ayarı.

**Yok:** vagonlar, kaynaklar, engeller, yakıt, istasyon, HUD bağlantısı, ses, özel makaslar. Yol bu adımda sonsuz tekrar eder.

## Yaklaşımlar

1. **Formülle yol (seçilen).** Ray modelleri `x = ±2 · smoothstep(z / 8)` eğrisiyle üretilmiş. Yolun konumu ve yönü aynı formülle hesaplanır. Tren raya tam oturur; vagonlar da aynı formülü kendi mesafeleriyle kullanır.
2. **Unity Splines.** Serbest eğri çizmeye izin verir, ancak yeni paket ister ve modeller zaten sabit eğrili.
3. **Lokomotifin izini kaydetmek.** Her yola uyar, ancak örnekleme ve ara değer hesabı gerektirir. Formül varken gereksiz.

Yaklaşım 1, yol 1 onayının ardından yapılan teknik öneridir; bu dokümanla onaya sunulur.

## Davranış

- **Çatal birimi 24 m:** ayrılma 8, iki kolda düz ray 4, birleşme 8, ortak düz ray 4.
- **Hız 8 m/sn:** makaslar arası yaklaşık 3 saniye. Hız Inspector'dan ayarlanır. Hız z ekseninde sabittir; kollardaki yol en çok birkaç yüzde uzun olduğundan fark görünmez.
- **Dokunma:** makasın koluna veya yön okuna dokununca o makas diğer yöne döner. Kilitli makas tepki vermez. (İlk denemeden sonra kaydırmanın yerini aldı.)
- **Kilit:** lokomotif makasa 4 m kala makas kilitlenir. Kilitli makasa dokunmak bir şey yapmaz.
- **Başlangıç yönü:** her makas sırayla sol ve sağ başlar. Bölüm verisi gelince oradan okunur.
- **Gösterim:** yön oku ve makas kolu seçili yöne hemen döner. Kilitlenen makasın oku küçülür. Kilitte ayrı renk, malzeme gerektirdiği için sonraya bırakıldı.
- **Kamera:** yalnızca ileri yönde takip eder, sağa sola kaymaz. En az iki makas ilerisi görünür. Açı ve mesafe sahnede ayarlanır.

## Yapı

| Parça | Tür | Görev |
|---|---|---|
| `Core/Track/TrackGeometry` | Saf C# | Çatal içindeki mesafe ve yönden x konumu; trenin açısı ön ve arka dingil noktalarından çıkar |
| `Core/Track/SwitchState` | Saf C# | Seçili yön ve kilit |
| `Core/DataStructures/Stack` | Mevcut | Düğüm tabanlı yığın; bu adımda test edilir, atölyede kullanılacak |
| `Core/DataStructures/Queue` | Mevcut | Düğüm tabanlı kuyruk; çatal birimlerini geri dönüştürür |
| `Gameplay/Track/TrackSegment` | MonoBehaviour | Bir çatal birimi: ok ve kol gösterimi |
| `Gameplay/Track/TrackStreamer` | MonoBehaviour | Geride kalan birimi öne taşır, sıradaki makası bulur |
| `Gameplay/Train/TrainMovement` | MonoBehaviour | Lokomotifi yol üzerinde ilerletir |
| `Gameplay/Input/TapInput` | MonoBehaviour | `.inputactions` üzerinden dokunma olayı ve ekran konumu |
| `Gameplay/Camera/FollowCamera` | MonoBehaviour | Takip |

- Geride kalan bir birim, en uzun tren (yaklaşık 15 m) geçene kadar yerinde kalır. Böylece adım 2'de vagonlar kendi makas seçimlerini okuyabilir.
- Çalışma anında nesne oluşturulmaz; çatal birimleri sahneye önceden prefab olarak yerleştirilir.
- Sahne: yeni `Scenes/Journey.unity`. `SampleScene` içinde yalnızca eski test nesnesi kaldırılır.
- Mobil ayar: ekran yönü Portrait.

## Testler ve assembly sınırları

Sunum bunları zorunlu tutuyor: "Every collection PR ships with unit tests and a Big-O note" ve "Collections and Simulation live in assemblies with no Unity dependency".

- `com.unity.test-framework` paketi eklenir.
- `Scripts/Core` için `.asmdef` (`noEngineReferences: true`), `Scripts/Gameplay` ve `Scripts/Tests/EditMode` için birer `.asmdef`.
- EditMode testleri: `Stack` (sıra, boşken çekme), `Queue` (sıra, boşalıp yeniden dolma, boşken çekme), `TrackGeometry` (uçlarda x = 0, kolda x = ±2, parça geçişlerinde sıçrama yok), `SwitchState` (kilitli makas yön değiştirmez).
- Her veri yapısı için zaman karmaşıklığı commit açıklamasına yazılır.

Mevcut kodda bunun gerektirdiği değişiklikler:

- `Stack`, `Queue` ve `RingBuffer` içindeki `PrintAllValues` ve `using UnityEngine` kaldırılır.
- `DataStructureTest.cs` silinir; `SampleScene` içinde onu taşıyan test nesnesi de kaldırılır.
- `Stack`, `Queue` ve `RingBuffer` sınıflarının kendisi kalır. Oyunda düğüm tabanlı `Stack` ve `Queue` kullanılır; dizi tabanlı sürümler yazılmaz.

## Bitti sayılması için

- EditMode testleri geçer, Console'da bu işten kaynaklanan hata yoktur.
- Editörde 20 çatal boyunca tren raydan ayrılmaz ve her zaman seçilen kola girer.
- Android cihaz denemesi kullanıcıyla birlikte yapılır; hız, eşik ve kilit mesafesi buna göre ayarlanır.
