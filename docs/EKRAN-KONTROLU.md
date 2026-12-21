# Masaüstü görünüm kontrolü — 20 Aralık 2026

## Kapsam

Gerçek hesap ve stok dosyalarından ayrı örnek veriyle masaüstü formları açıldı. 1100×700 ve 1600×900 pencere boyutlarında 12 form görüntülendi. Yönetim sekmeleri ve üç rapor türü dahil 32 ekran görüntüsü üretildi.

Genel Bakış, Ürünler, Stok Hareketleri, Sayım, Personel, Analiz, Raporlar, Yönetim, Ayarlar, Şubeler, Giriş ve SQL bağlantı ekranları incelendi. Bu çalışma masaüstü kapsamındadır.

## Düzeltmeler

- Genel Bakış özet kartlarında metin başlıkları değer alanının altında kalıyordu. Dock sırası düzeltildi. Grafik ve tablo kartlarının başlıkları da görünür hale getirildi.
- Ürünler, sayım ve stok raporu kategori blokları pencere genişliğine göre 1–4 sütuna dağıtılır. Bloklar kaynak sırasını koruyup en kısa sütuna yerleşir. Pencere büyüdüğünde var olan gridler yeniden kullanılır.
- Ürün kataloğundaki “Listelenen” sayısı bağlı olmayan gizli gridin satır sayısından geliyordu. Görüntülenen ürün listesinden hesaplanır.
- Güncel stok raporunda kesilen bitiş tarihi etiketi giderildi. Tarih gerektirmeyen güncel stok raporunda tarih alanları gizlenir, hareket/sayım raporlarında tekrar görünür.
- Personel formunda gereksiz uzun şube listesi ve açıklama boşlukları azaltıldı. Üstteki tekrar eden özet satırı kaldırıldı; personel sayısı alt durum satırında gösterilir. Kaydet/yeni/sil düğmelerine dar pencerede erişim kolaylaştırıldı.
- Ayarlar formundaki gereksiz yüksek giriş kartı kısaltıldı.
- Analiz detay grafiğinde üst açıklamanın yerleşim sırası güvenceye alındı.

## Kontroller

Sayım çizelgesinde gerçek GridView hücresine 7.5 değeri girildi. 800 → 1600 → 1100 piksel genişlik geçişlerinde 99 ürünün ve girilen değerin korunduğu programatik olarak doğrulandı.

Görsel kontrol komutu ayrı test klasörü alır.

    CafeStockAI.Desktop --check-layout <ayrı-test-klasörü>

Çalışma sonuçları result.txt ve draft-resize.txt dosyalarına yazılır. Görüntüler ve üretilen test verisi bu oturumda Desktop/bin/layout-check altında tutuldu; gerçek veri/yedek olarak repoya eklenmez.

## Sınırlar

Bu ilk koşudaki boyutlar pencere ölçüleridir; o koşuda Windows DPI ayarı değiştirilmedi. Sonradan gerçek %125/%150 ölçek kontrolleri ve ek düzeltmeler tamamlandı: [DPI-KONTROLU.md](DPI-KONTROLU.md). Visual Studio Designer kapsamı ayrıca [VS2026-DEVEXPRESS-KONTROLU.md](VS2026-DEVEXPRESS-KONTROLU.md) dosyasındadır. Mobil web, canlı SQL bağlantısı ve tüm iş akışları bu görsel çalışmanın kapsamına alınmadı.

İlk denemede normal mesaj döngüsü olmadan açılan test formları sırasında kapatılan bir form nedeniyle test kesildi. Test standart Application.Run mesaj döngüsüne taşındı; sonraki koşular bütün formları tamamladı.

DevExpress 26.1.5 deneme bildirimi çalışma sırasında 9 Kasım 2026 bitişini gösterdi. Bildirim uygulama arayüzünden kapatıldı. Teslimde geçerli lisans kullanıcı hesabıyla doğrulanmalıdır.
