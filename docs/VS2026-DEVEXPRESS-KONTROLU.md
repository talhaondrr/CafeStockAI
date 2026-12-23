# Visual Studio 2026 ve DevExpress kontrolü — 21 Aralık 2026

## Doğrulanan ortam

vswhere çıktısı Visual Studio Community 2026, 18.13.2 (18.13.12514.329) kurulumunu doğruladı. Çözüm bu kurulumda açıldı ve altı proje Çözüm Gezgini'nde yüklendi.

Kurulum yolu Program Files/Microsoft Visual Studio/18/Community. Bu kurulumun MSBuild/Current/Bin/MSBuild.exe aracıyla çözüm derlendi. CLI üzerinden yalnız dotnet build yapılmış olması VS doğrulaması sayılmadı.

Çözüm dosyasının eski 17.14 sürüm başlığına dokunulmadı. Kullanılan IDE, kurulum envanteri ve açık Visual Studio oturumuyla belirlendi.

## Designer

- Giris.cs tasarım görünümü açıldı. XtraForm, giriş alanları, kahve çizimi ve gerçek DevExpress SimpleButton görüntülendi.
- FrmStockCount.cs başlangıçta tasarım görünümüne geçmiyordu. Dosyadaki ilk sınıf CountDraft veri modeliydi. Bu sınıf davranışı korunarak CountDraft.cs dosyasına taşındı.
- Form SubType tanımları izlenen csproj dosyasına eklendi. Başka bilgisayarda yalnız Git dışında kalan csproj.user dosyasına bağımlı olunmaz.
- Düzeltmeden sonra FrmStockCount tasarım görünümü VS 2026 içinde açıldı.
- Sayım Designer kaydı sırasında yerel değişken ve object initializer ile oluşturulan kontrollerin özelliklerinin kaybolabildiği görüldü. Oluşan aday kaynak bin/vs2026-check/designer-backup altında korundu; contentHost, sheet ve viewButton için açık alan/özellik atamaları kullanıldı.
- 23–24 Aralık'ta 12 formun tamamı gerçek VS 2026 Designer içinde açılıp düzenlenerek kaydedildi: Dashboard, Products, StockMovements, StockCount, Employees, Analysis, Reports, Operations, Settings, Warehouses, Giris ve DatabaseSetup.
- Kaydetme sırasında kaybolan veri sütunları çalışma zamanı kurulumuna taşındı; otomatik sütun üretimi kapatıldı. Operations ve DatabaseSetup kontrol kurulumları Designer'ın okuyup yazabildiği açık özellik atamalarına dönüştürüldü. Giriş formunun ölçek tabanı 7,17 olarak korundu.
- Son kaynakla `--check-features` davranış testi geçti. Sütun bağları, gizli kimliklerin korunması, personel görevleri, üç rapor türü ve liste/çizelge geçişinde 7.5 sayım değerinin korunması denetlendi. Test gerçek veri yerine ayrı örnek kayıtlar kullandı. Kanıt: `CafeStockAI.Desktop/bin/designer-check-23/features-complete/result.txt`; sonuç: `TÜM KONTROLLER GEÇTİ`.
- Son çözüm derlemesi sıfır hatayla tamamlandı; DevExpress DX1000 değerlendirme lisansı uyarısı sürüyor. Designer'ın açılması geçerli teslim lisansı anlamına gelmez.

## Gerçek DevExpress bileşenleri ve paketler

Desktop projesinde DevExpress.Win.Grid 26.1.5 paket referansı var. StockSheet gerçek GridControl/GridView kullanıyor. Formlar XtraForm; girişte SimpleButton var. Diğer listelerde standart WinForms bileşenleri de kullanılıyor.

Yerel DevExpress 26.1 kurulumu altında Components/System/Components/packages klasörü mevcut. Başka bilgisayarda NuGet kaynaklarına yetkili yerel paket klasörü veya kullanıcıya ait DevExpress beslemesi eklenmeli. Besleme anahtarı kaynak koda veya repoya yazılmaz.

## Lisans sonucu

Giriş formunun Designer görünümünde “Your 30-day trial has expired. Redistribution prohibited” bildirimi görüldü. Önceki uygulama bildirimi 9 Kasım 2026 bitişini göstermişti.

Geçerli DevExpress lisans hakkı bu ortamda doğrulanamadı. Kullanıcı, kendi DevExpress hesabındaki lisans durumunu kontrol edip yetkili kurulum/aktivasyon sağlamalı. Bu adım tamamlanmadan final haftasında lisanslı teslim yapıldığı söylenemez.

## DPI ve sınırlar

StockSheet sütun seçimi ve minimum genişliği artık LogicalToDeviceUnits üzerinden hesaplanıyor. Önceki sabit 320 piksel eşik yüksek DPI ekranlarda yeterli fiziksel alan ayırmıyordu.

Windows ölçeği %125 yapılarak ilk koşu tamamlandı. bin/dpi-check/125/dpi.txt dosyasında 12 formun DeviceDpi değeri 120 olarak kaydedildi; 32 görüntü ve sayım taslağının 99 ürün/7.5 miktarını koruduğu kontrol sonucu üretildi. Görsel incelemede bazı sabit yüksekliklerin yüksek DPI altında kesilmeye yol açtığı görüldü.

Çalışma zamanında atanan satır/kontrol yükseklikleri LogicalToDeviceUnits ile ölçeklendi. Dar ekranlar için kaydırma ve minimum içerik boyutu eklendi; ilgili formların yazı tipi ölçek tabanı düzeltildi. Uygulamanın DPI modu açıkça PerMonitorV2 yapıldı. Bu değişiklikler VS 2026 MSBuild ile başarıyla derlendi.

Son kaynaklarla gerçek %125 ve %150 koşuları tamamlandı. Her koşuda 12 formun DeviceDpi değeri sırasıyla 120 ve 144 olarak doğrulandı. İki pencere boyutu, rapor türleri ve yönetim sekmeleri için toplam 64 form görüntüsü üretildi. Kaydırarak taşan içeriğe erişim ve 99 ürün/7.5 sayım değerinin korunması kontrolleri geçti. Ayrıntılar [DPI-KONTROLU.md](DPI-KONTROLU.md) dosyasında. Kullanıcı testlerin ardından Windows ölçeğini %100'e döndürdüğünü bildirdi; bu dönüş ayrıca bir DPI koşusuyla doğrulanmadı.

## Yeniden kontrol

VS 2026'da çözümü açıp Sayım formunda Shift+F7 ile tasarım görünümüne geçilebilir. Designer'ın ürettiği kod her kayıttan sonra Git diff ile incelenmeli. Gerçek stok verisini okumak/yazmak için F5 başlatılması bu tasarım kontrolünün parçası değildir.

## Son doğrulama durumu

VS 2026 kurulumunun MSBuild aracıyla son kaynak değişiklikleri dahil altı proje başarıyla derlendi. DevExpress değerlendirme uyarısı var.

İlk tekrarlar lisans bildirimi/ürün formunun kapanması nedeniyle kesildi; bunlar başarılı koşu sayılmadı. Klasör adı %125 olmasına rağmen DeviceDpi=96 ölçülen eski koşu da DPI kanıtı olarak kullanılmadı. Son complete-125 ve complete-150 koşularında bütün başarı dosyaları oluştu ve hata dosyası oluşmadı.

Ölçek kontrolü isteğe bağlı beklenen DPI parametresi alır: --check-layout <ayrı-klasör> 120 (%125) veya 144 (%150). Her formda gerçek DeviceDpi karşılaştırılır; uyuşmazlıkta hata dosyası ve başarısız çıkış kodu üretilir. Gerçek kayıtlar yerine ayrı örnek veriler kullanılır. Lisans bildirimi bastırılmadı; geçerli teslim lisansı kullanıcı hesabından ayrıca doğrulanmalıdır. Diğer formların Designer düzenleme/kaydetme turu hâlâ ayrı kontroldür.
