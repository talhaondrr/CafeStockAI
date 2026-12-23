# SQL Server aktarım doğrulaması — 23–24 Aralık 2026

Gerçek SQL Server Express üzerinde yalnız yeni oluşturulan `CafeStockAI_Test_` önekli ayrı veritabanları kullanıldı. Normal CafeStockAI veritabanına, gerçek JSON kayıtlarına ve masaüstünün bağlantı ayarlarına yazılmadı. Test verileri sentetiktir; gerçek personel/stok aktarımı yapılmış sayılmaz.

## Sonuç

- Windows kimlik doğrulamasıyla yerel SQL bağlantısı başarılı.
- Gerçek migration çalıştırıldı. SQL Server sistem tablolarından **17 cafestock tablosu ve 24 dış anahtar** ayrıca sorgulandı.
- Migration öncesinde test DB'sinde oluşturulan `dbo.CafeStockTestLegacy` tablosu ve `7319` işaretli kaydı migration, aktarım ve geri yükleme sonrasında korundu.
- Ayrı örnek kaynak yedeği dosyaya yazılıp tekrar okunarak karşılaştırıldı. Personel/ürün kimlikleri ve alanları, roller/şube atamaları, hesap hash/salt değerleri, eski alan eşlemeleri ve stok bakiyeleri aktarım öncesi/sonrası doğrulandı.
- Aynı aktarımın tekrarı hareketleri çoğaltmadı. Eski sürümün yeni veriyi ezmesi engellendi; yabancı anahtar hatasında kısmi değişiklik geri alındı.
- Bekleyen sayım stoğu değiştirmedi; onay/fark hareketi birlikte kaydedildi. SQL yedeğinden geri yükleme ve uyumsuz yedekte rollback geçti.
- Mobil veri servislerinde tekrar gönderim, Bar/Depo bağımsız onayı, boş alanların null kalması, hesap/personel transaction'ı ve pasifleştirmede geçmişin korunması kontrolleri gerçek SQL üzerinde geçti. Bunlar HTTP/telefon tarayıcısı testi değildir.
- Aynı ortak kontroller ayrı SQLite sağlayıcısında da geçti; sağlayıcılar sonuç dosyasında açıkça ayrılır.

Son SQL koşusu: `CafeStockAI.DatabaseTool/bin/check-23/sqlserver-final-verified/result.txt`. Test veritabanının adı aynı klasördeki `test-database.txt` dosyasında tutulur; inceleme için bırakıldı, otomatik silinmedi. Önceki deneme test DB'si de inceleme için kalabilir. SQLite sonucu `CafeStockAI.DatabaseTool/bin/check-23/sqlite/result.txt` dosyasındadır. Bu klasörler, örnek kaynak yedekleri ve veritabanı dosyaları Git dışında kalır.

İlk bağlantı denemelerinde komut aktarımı SQL örnek adındaki ters eğik çizgiyi kaybettiği için yanlış adrese gidildi. Doğru örnek adı korunarak bağlantı tekrarlandı ve başarılı oldu. Bu nedenle önceki “ajan SQL'e erişemiyor” sonucu güncel değildir. Sunucu hizmeti, güvenlik duvarı ve ağ protokolleri değiştirilmedi.

## Tekrar çalıştırma

1. Çözümü derleyin. Yerel SQL Server için Windows kimlik doğrulaması kullanan bağlantıyı yalnız oturumun `CAFESTOCK_SQL_CONNECTION` ortam değişkeninde tutun; bağlantı dizisini kaynak koda veya Git'e yazmayın.
2. Yeni ve boş bir sonuç klasörü seçerek DatabaseTool'u çalıştırın:

```text
CafeStockAI.DatabaseTool.exe --check-sql <yeni-sonuc-klasoru>
```

Komut, bağlantıdaki mevcut veritabanını hedef almaz. Önce master'a bağlanır, benzersiz test adının kullanılmadığını kontrol eder, yeni test DB'sini oluşturur ve yalnız orada migration/örnek veri kontrollerini çalıştırır. Yerel sunucu ve Windows kimlik doğrulaması dışındaki girişler reddedilir. Başarıda çıkış kodu 0; başarısızlıkta 1 döner. Sonuç dosyası bağlantı dizisi veya parola içermez.

SQLite karşılaştırması için:

```text
CafeStockAI.DatabaseTool.exe --check-persistence <baska-sonuc-klasoru>
```

Gerçek kullanıcı kayıtlarının SQL'e aktarımı ayrıca yedekleme, kimlik/ilişki/bakiye karşılaştırması ve normal uygulama üzerinden kabul kontrolü gerektirir. Bu çalışma o işlemi otomatik başlatmaz.
