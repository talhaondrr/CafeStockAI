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
- Bu kontrol, bütün formların Designer üzerinden düzenleme/kaydetme turunun geçtiği anlamına gelmez. Diğer formlar ve sayımın son kaynak biçiminin tekrar kaydetme turu ayrıca denetlenmelidir.

## Gerçek DevExpress bileşenleri ve paketler

Desktop projesinde DevExpress.Win.Grid 26.1.5 paket referansı var. StockSheet gerçek GridControl/GridView kullanıyor. Formlar XtraForm; girişte SimpleButton var. Diğer listelerde standart WinForms bileşenleri de kullanılıyor.

Yerel DevExpress 26.1 kurulumu altında Components/System/Components/packages klasörü mevcut. Başka bilgisayarda NuGet kaynaklarına yetkili yerel paket klasörü veya kullanıcıya ait DevExpress beslemesi eklenmeli. Besleme anahtarı kaynak koda veya repoya yazılmaz.

## Lisans sonucu

Giriş formunun Designer görünümünde “Your 30-day trial has expired. Redistribution prohibited” bildirimi görüldü. Önceki uygulama bildirimi 9 Kasım 2026 bitişini göstermişti.

Geçerli DevExpress lisans hakkı bu ortamda doğrulanamadı. Kullanıcı, kendi DevExpress hesabındaki lisans durumunu kontrol edip yetkili kurulum/aktivasyon sağlamalı. Bu adım tamamlanmadan final haftasında lisanslı teslim yapıldığı söylenemez.

## DPI ve sınırlar

StockSheet sütun seçimi ve minimum genişliği artık LogicalToDeviceUnits üzerinden hesaplanıyor. Önceki sabit 320 piksel eşik yüksek DPI ekranlarda yeterli fiziksel alan ayırmıyordu.

Windows ekran ölçeği bu çalışmada değiştirilmedi. Gerçek 125/150 yüzde monitör ölçekleme kontrolü tamamlanmadı. Önceki görünüm testi 1100x700 ve 1600x900 pencere boyutları ile 800/1600/1100 genişlikte sayım değeri korunmasını kapsar; bu sonuç farklı DPI doğrulaması sayılmaz.

## Yeniden kontrol

VS 2026'da çözümü açıp Sayım formunda Shift+F7 ile tasarım görünümüne geçilebilir. Designer'ın ürettiği kod her kayıttan sonra Git diff ile incelenmeli. Gerçek stok verisini okumak/yazmak için F5 başlatılması bu tasarım kontrolünün parçası değildir.

## Son doğrulama durumu

VS 2026 kurulumunun MSBuild aracıyla son kaynak değişiklikleri dahil altı proje başarıyla derlendi. DevExpress değerlendirme uyarısı var.

Son çalışma zamanı kontrolü ürünler formundaki DevExpress “About” bildiriminin önünde bekledi. Otomatik onay incelemesi bildirimin Close düğmesine basılmasını lisans uyarısını bastırma kuralı gerekçesiyle reddetti. Bu kontrolün result.txt/draft-resize.txt başarı çıktıları oluşmadı; son değişikliklerden sonraki çalışma zamanı koşusu tamamlandı sayılmadı.

Kullanıcı açık lisans bildirimini kapatıp haber verdiğinde bekleyen kontrol devam edebilir. Geçerli lisans kaydı ayrıca kullanıcı hesabından sağlanmalıdır.
