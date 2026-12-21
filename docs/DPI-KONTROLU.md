# Masaüstü %125 ve %150 ölçek kontrolü

Windows ölçeği kullanıcı tarafından değiştirildi. Son kaynakların her formunda DeviceDpi doğrulandı; yalnız pencereyi büyütmek veya klasöre ölçek adı vermek yeterli kabul edilmedi.

| Koşu | Gerçek DPI | Form | Görüntü | Sonuç |
| --- | --- | --- | --- | --- |
| CafeStockAI.Desktop/bin/dpi-final/complete-125 | 120 | 12 | 32 | Başarılı |
| CafeStockAI.Desktop/bin/dpi-final/complete-150 | 144 | 12 | 32 | Başarılı |

Yollar depo kökündeki CafeStockAI.Desktop/bin/dpi-final klasörünün altındadır. Her koşuda result.txt, dpi.txt, scroll.txt ve draft-resize.txt üretildi; error.txt oluşmadı. Çıktılar ve ayrı örnek veriler Git dışında tutulur.

## Kapsam ve düzeltmeler

- Genel Bakış, Ürünler, Hareketler, Sayım, Personel, Analiz, Raporlar, Yönetim, Ayarlar, Şubeler, Giriş ve SQL bağlantı formu açıldı. Pencere boyutları 1100×700 ve 1600×900; bunlar monitör çözünürlüğü değildir.
- Yönetim sekmeleri ve üç rapor türü görüntülendi. Çalışan formlardan DrawToBitmap görüntüleri alındı; küçük/büyük görünüm örnekleri görsel olarak incelendi.
- Sabit satır yükseklikleri DPI ile ölçeklendi. Ürün, hareket ve rapor düğmeleri yazıya göre boyutlandırıldı. Rapor eylem satırı ve giriş ekranının marka/metin alanları düzeltildi; tablo başlıkları otomatik yükseklik kullanır.
- Dar pencerede kök içerik minimum boyutunu korur; taşan içeriğe yatay/dikey kaydırmayla erişilir. Test taşan eksenlerde kaydırma konumunun gerçekten değiştiğini doğrular.
- Sayımda gerçek GridView hücresine 7.5 girildi. 800/1600/1100 genişlik geçişlerinde 99 ürün ve girilen değer korundu; bu kontrol iki DPI koşusunda da geçti.
- Uygulama DPI modu PerMonitorV2 olarak açıkça ayarlandı. Bu çalışma, açık uygulamayı iki monitör arasında taşıyarak yapılan canlı DPI geçiş testi değildir.

Tekrar için Windows ölçeğini önce ilgili değere ayarlayıp ayrı, yeni bir sonuç klasörü kullanın:

```text
CafeStockAI.Desktop.exe --check-layout <yeni-sonuc-klasoru> 120
CafeStockAI.Desktop.exe --check-layout <baska-yeni-sonuc-klasoru> 144
```

Son kaynakların masaüstü derlemesi geçti; çözümün altı projesi de VS 2026 MSBuild ile derlendi. DevExpress değerlendirme uyarısı sürüyor; lisans uyarısını gizleyen değişiklik yapılmadı. Gerçek stok/personel kayıtları ve canlı SQL bu testte değiştirilmedi. Kullanıcı test sonunda ölçeği %100'e döndürdüğünü bildirdi.
