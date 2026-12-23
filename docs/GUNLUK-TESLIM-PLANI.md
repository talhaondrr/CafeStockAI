# CafeStockAI günlük teslim planı

Hedef bitiş 31 Aralık 2026. Final haftası başlangıcı 4 Ocak 2027.
Hatırlatma saati Europe/Istanbul 19.00 olarak seçildi.
Her gün aşağıdaki ortak talimat ile o günün görevini birlikte Codex'e gönder.

## Her gün kullanılacak ortak talimat

CafeStockAI projesinde AGENTS.md ve docs/PROJE-SARTNAMESI.md kurallarını oku. Önce git durumunu ve bugünkü görevle ilgili kodu incele. Mevcut değişiklikleri koruyarak bugünkü işi uygula. Gerçek personel ve stok verilerini değiştiren testleri ayrı test verisinde yap. DevExpress değerlendirme pencerelerini tekrar tekrar açma. İlgili kontrolleri çalıştır ve sonucu somut kanıtıyla bildir. Yapılan işe uygun anlamlı bir commit oluştur, ardından https://github.com/talhaondrr/CafeStockAI.git deposuna mevcut dal üzerinden normal push yap. Uzak değişiklik veya çatışma varsa incele, force push yapma. Yalnız gerçek değişiklikleri kaydet, boş commit ve geçmiş tarih üretme. İş kullanıcı erişimi gerektiriyorsa kalan teknik veya belge çalışmasını ilerlet ve hangi adımın beklediğini açıkça yaz. Sonuçta yapılanları, testleri, eksikleri ve commit kimliğini bildir.

## 20 Aralık — Performans ve başlangıç ölçümü

Bugün donma sorununu ele al. Genel Bakış, Ürünler, Stok Hareketleri, Sayım ve Stok Analizi açılışlarını incele. Veri okuma, model eğitimi, görsel yükleme ve tablo çizimini ölç. Önce mevcut performans düzeltmelerini doğrula, sonra ölçülen en büyük darboğazı düzelt. SQL veya gerçek oturum erişimi yoksa ayrı örnek veriyle ölç ve bu sınırı raporla. Arayüz yanıtını ve veri doğruluğunu koru. docs/PERFORMANS.md içinde veri büyüklüğüyle birlikte önce/sonra sonuçlarını kaydet.

## 21 Aralık — Görsel doğrulama

Seçilen birinci kahve tasarımına göre masaüstü ekranlarını tek tek denetle. Genel Bakış, Ürünler, Hareketler, Sayım, Personel, Analiz, Raporlar, Yönetim ve Ayarlar için 1366x768 ve 1920x1080 boyutları ile ölçekleme kaynaklı taşmaları kontrol et. Örtüşen alanları ve kesilen düğmeleri düzelt. Gerçek ekran görüntüsü alınabildiyse kanıtını kaydet; yalnız derlenen bir ekranı görsel olarak doğrulanmış sayma.

## 22 Aralık — Visual Studio ve DevExpress

Visual Studio 2026 kurulumunu, çözüm açılışını ve Designer uyumunu doğrula. Gerçek DevExpress 26.1.5 bileşenlerinin kullanımını ve yetkili paket kaynağı gereksinimini kontrol et. Lisansın teslim için geçerliliğini kullanıcı hesabıyla doğrulanması gereken adım olarak açıkça kaydet. Lisans uyarısını bastırma. Kurulum rehberindeki eski ifadeleri gerçek doğrulama sonucuyla güncelle.

## 23 Aralık — SQL aktarımı ve veri bütünlüğü

SQL Server Express bağlantısı ve cafestock şeması aktarımını incele. Önce yedekleme akışını doğrula. Ayrı test veritabanında kimlikler, ilişkiler, ürün/personel adetleri ve Bar/Depo bakiyelerinin aktarım öncesi/sonrası eşitliğini test et. Eski dbo tablolarını koru. Canlı SQL erişimi varsa ayrı test DB üzerinden kanıtla; SQLite testini SQL Server testi olarak sunma. Erişim yoksa tekrar uygulanabilir kontrol adımları ve bekleyenleri yaz.

## 24 Aralık — CRUD ve geçmiş kayıtlar

Ayrı test kayıtlarında ürün, personel ve hesap ekleme/düzenleme/kaldırma işlemlerini masaüstü ve mobilin normal giriş noktalarından kontrol et. Yeniden açılışta kalıcılığı, geçmiş kayıtların korunmasını, son yöneticinin ve kişinin kendi hesabının korunmasını doğrula. Personelin mevcut görevlerini veya gerçek veriyi test amacıyla değiştirme. Bulunan somut hataları düzelt.

## 25 Aralık — Sayım ve eşzamanlılık

Bar/Depo ayrı sayım akışlarını doğrula. Boş alanın sıfır sayılmadığını, onay öncesi stoğun değişmediğini, yalnız sayılan alanın onayda değiştiğini, eski sayımın reddedildiğini, tekrar gönderimin tek kayıt oluşturduğunu ve transaction hatasında kısmi stok değişmediğini ayrı veride test et. Kategori ve görünüm değişiminde taslak korunmasını da kontrol et.

## 26 Aralık — Yetkiler ve mobil akış

Personel, depo sorumlusu, müdür ve işletme sahibi rollerini ekran ve servis katmanlarında denetle. Hesap kapanması ve parola değişiminden sonra eski mobil oturumun reddedildiğini doğrula. CSRF ve giriş hız sınırı kontrollerini çalıştır. Mobil sayım, onay ve yönetim akışını yalnız localhost demo ortamında denetle. Günlük görevlerle yönetim menüsünün erişilebilirliğini düzelt.

## 27 Aralık — AI doğrulaması

Yerel tüketim modelinin eğitim/test ayrımını ve MAE hesabını doğrula. Aynı test günlerinde basit geçmiş ortalaması yöntemiyle karşılaştır ve sonuçları ayrı örnek veri üzerinde tekrarlanabilir hale getir. Örnek tüketim ile gerçek verinin ayrımını koru. Sipariş hesabı, iki günlük teslim varsayımı, tam birime yuvarlama ve yetersiz veri davranışını kontrol et. Ham model çıktısını gösterim için değiştirme. Sonuçları docs/AI-DOGRULAMA.md dosyasına yaz.

## 28 Aralık — Yedekleme ve hata dayanıklılığı

Ayrı test ortamında yedek alma/geri yükleme, bozuk yedek reddi, veri tutarlılığı ve oturum yenilemesini doğrula. SQL kesildiğinde JSON'a sessiz geçilmediğini kontrol et. Mobil bağlantı kesilmesinde taslağın korunduğunu ve tekrar gönderimin güvenli olduğunu denetle. Bulunan sorunları düzelt ve kurtarma adımlarını belgele.

## 29 Aralık — ER ve OOP

Gerçek EF modelinden ER şemasını çıkar ve ilişkileri kodla karşılaştır. Katman/sınıf şemasını oluştur. Kapsülleme, arayüz, kalıtım/çok biçimlilik, koleksiyon/generic ve istisna yönetimini projedeki gerçek sınıf/metot örnekleriyle açıkla. Tasarımda bulunmayan desen veya kullanılmayan teknolojileri rapora ekleme. Öğrencinin anlatabileceği kısa teknik açıklamalar hazırla.

## 30 Aralık — Rapor, README ve demo

Teslim raporunu amaç, gerçek teknolojiler, ER ve OOP açıklamaları, ekran görüntüleri, AI ölçümleri, sorun/çözüm ve GitHub adresiyle tamamla. AI ile kod yardımı kullanımını belirt. README ve eski durum belgelerindeki çelişkileri gider. Kişisel öğrenci bilgisi eksikse açık doldurma alanı bırak. Yetkili/yetkisiz girişten sayım onayı ve AI tahminine uzanan 8–10 dakikalık demo senaryosunu hazırla.

## 31 Aralık — Teslim provası

Masaüstü, mobil ve DatabaseTool için gerekli derleme ve ilgili regresyon kontrollerini çalıştır. Gerçek SQL/VS/Designer doğrulamalarının kanıtlarını ve açık kalan maddeleri denetle. Rapor, şemalar, ekran görüntüleri ve demo senaryosunu teslim listesiyle karşılaştır. GitHub'a veritabanı, hesap, yedek, bağlantı bilgisi veya değerlendirme DLL'si girmediğini kontrol et. Güvenilir ortamda kurulum/demoyu prova et. Yalnız doğrulanan sonuçları tamamlandı olarak bildir.

## Takip ilkesi

Bir günün işi bitmediyse sonraki gün önce kalan işi ve takvime etkisini değerlendir. Tamamlanmış işi tekrar yapmak yerine planın en yakın eksik teslim maddesini ilerlet. Kullanıcı bu komutları gönderdiğinde günlük çalışma başlar; hatırlatma kendi başına kod değiştirmez.

## Tamamlanma takibi

- 23–24 Aralık güncellemesi: Kalan 12 Designer açma/kaydetme kontrolü ve son davranış testi tamamlandı. %125/%150 kontrolleri önceki başarılı koşularla belgeli. DevExpress lisansı kullanıcı hesabıyla doğrulanmayı bekliyor.
- 23 Aralık SQL görevi: Gerçek SQL Express üzerinde yeni ve ayrı test veritabanında migration, sentetik aktarım, 17 tablo/24 FK, bakiyeler, dbo koruması ve geri yükleme doğrulandı. SQLite kontrolleri de geçti. Gerçek işletme kayıtlarının kabul aktarımı ayrı adımdır. Ayrıntılar: SQL-DOGRULAMA.md. Bu sonuçlar 24 Aralık ekran/CRUD görevinin tamamlandığı anlamına gelmez.

- 20 Aralık performans çalışması tamamlandı. Tekrarlanabilir ölçüm, tahmin eşitliği ve ilişkisel test sonuçları docs/PERFORMANS.md dosyasında; commit 0ff45ff.
- 21 Aralık masaüstü görünüm işi 20 Aralık'ta erkenden yapıldı. 12 form, iki pencere boyutu, yönetim sekmeleri ve rapor türleri incelendi. Sonuçlar docs/EKRAN-KONTROLU.md dosyasında. Farklı DPI ve VS Designer kontrolü 22 Aralık göreviyle birlikte ilerletilecek.
- Sonraki günlük hatırlatma, tamamlanan bu iki işi tekrar etmek yerine 22 Aralık görevini önerebilir.

- 22 Aralık görevinin ortam/Designer kontrolüne 21 Aralık'ta başlandı. VS Community 2026 18.13.2 ve çözüm açılışı doğrulandı. Giriş ve Sayım Designer görünümleri açıldı. Gerçek %125/%150 DPI kontrolleri, ek görünüm düzeltmeleri ve iki ölçekte sayım değeri koruma testi tamamlandı; sonuçlar docs/DPI-KONTROLU.md dosyasında. DevExpress deneme lisansı dolmuş; kullanıcı hesabıyla lisans doğrulaması ve kalan Designer kaydetme kontrolleri açık. Ayrıntılar docs/VS2026-DEVEXPRESS-KONTROLU.md dosyasında.
