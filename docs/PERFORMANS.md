# Performans çalışması — 20 Aralık 2026

## Ölçüm

Ayrı bellek içi örnek veri kullanıldı. Gerçek hesap, personel, stok veya SQL verisine yazılmadı.

- 99 ürün, tek Elazığ/Bar alanı, 60 günlük geçmiş, 237.600 çıkış hareketi.
- Eski uygulama kaynağı 474a92a commit'indeki DemandModel.
- Release derlemesi, her yöntem için bir ısınma ve yedi süre ölçümü, ortanca değer.
- Önce 267.8833 ms, sonra 22.9879 ms. Hesaplama yaklaşık 11.65 kat hızlandı.
- Ölçüm, tüm ürünlerin tahmin hesabını kapsar. SQL bağlantısı, ekran çizimi, disk/görsel yükleme ve kullanıcı etkileşimi süreleri dahil değildir.
- Gerçek/örnek/karma veri seçimlerinde 99 ürünün SevenDays, Daily, Error, Anomaly, Samples alanları ve bütün grafik noktaları önceki sürümle birebir karşılaştırıldı. Sonuçlar eşit.
- Olmayan ürün ve başka şube için veri yetersizliği davranışı da kontrol edildi.
- Donanım, veri dağılımı ve arka plan yükü sonucu değiştirir. Sayılar bu oturumdaki tek ölçüm koşusuna aittir.

Tekrar çalıştırma, depo kökünde PowerShell ile yapılır.

    ./tests/forecast_performance_checks.ps1

Bu kontrol eski kaynağı Git'ten alır, geçici karşılaştırma projesini Git dışında tutulan Application/bin/performance-harness altında oluşturur. Model eşitliği bozulursa hata verir. Hız katsayısı değişken olduğu için bir başarı eşiği olarak kullanılmaz.

## Düzeltilen yükler

Analiz için hareketler ürün başına tekrar taranıyordu. TrainAll, seçilen şubenin hareketlerini bir defa ürüne göre gruplar. Her ürünün günlük tüketimi de tarih bazında tek defa toplanır. Masaüstü ve mobil analiz aynı yöntemi kullanır. Tek ürün için mevcut Train girişi korunur.

SQL okumasında her personel için bütün şube atamaları ve her sayım için bütün sayım satırları tekrar taranıyordu. EmployeeId ve CountId lookup tabloları sayesinde kayıtlar bir defa gruplanır. Transaction, SQL sorgularının kapsamı ve rowversion kontrolleri korunur.

Ürün aramasında her tuşta kategori çizelgeleri yeniden oluşturuluyordu. Arama artık son tuştan 250 ms sonra çalışır. Doğrudan arama komutu, kategori değişimi ve sayfa yenileme filtreyi beklemeden uygular. Timer form kapanınca dispose edilir.

Güncel stok raporu, daha önce Genel Bakış için eklenen tek geçişli bakiye indeksini kullanır.

## Doğrulama sınırı

Canlı masaüstü açılış süreleri ve Designer bu çalışmada ölçülmedi. Kullanıcının bildirdiği tüm donmaların giderildiği sonucu çıkarılamaz. SQL halen tam hareket/sayım geçmişini yükler ve bazı ekran işleri UI thread'inde çalışır. Çok büyük veride veritabanı sorgu süresi ve DevExpress kategori çizelgelerinin yeniden kurulması ayrıca incelenmelidir. Görseller zaten küçük thumbnail önbelleği kullanır; görsel yüklemesinde bu turda ölçülmüş bir hızlanma iddia edilmez.

İlgili derleme ve regresyon kontrollerinin sonuçları çalışma sonunda bu dosyaya eklenir.

## Kontrol sonuçları

- Çözümün tamamı (Desktop, Mobile, DatabaseTool ve bağımlılıkları) derlendi. Sıfır hata, mevcut DevExpress değerlendirme lisansı uyarısı.
- Ayrı SQLite ilişkisel test sağlayıcısında aktarım, personel/hesap, sayım satırları, bakiye, rollback, eski sürüm, Bar/Depo bağımsız onay ve geri yükleme kontrolleri geçti.
- Node sayım iş akışı testi ve mobil JavaScript sözdizimi kontrolü geçti.
- SQLite sonuçları canlı SQL Server testi olarak değerlendirilmez.
- DevExpress etkileşimli test süreci başlatılmadı; arama gecikmesinin ve ekran çiziminin canlı kullanıcı deneyimi ayrıca doğrulanmalıdır.

Tekrar çalıştırılabilir PowerShell komutunun ikinci doğrulama koşusunda eski ortanca süre 297.2242 ms, yeni süre 25.3970 ms oldu (11.70 kat). Çıktı eşitliği tekrar geçti.
