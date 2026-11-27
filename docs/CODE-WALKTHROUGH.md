# Kod anlatım notları

## Başlangıç akışı

`Program.Main` Windows Forms altyapısını başlatır. Normal kullanımda `MainForm` gösterilir. `--self-test` işlev kontrollerini; `--screenshots docs` arayüzün iki durumunu üretir. Ekran görüntüsü modu üretim uygulamasının kendi kontrollerini çizer.

## Sorumluluklar

| Sınıf | Görev |
|---|---|
| `KeyEntry` | Zaman, tuş ve olay türünü taşıyan değişmez kayıt. |
| `KeyLogService` | Kayıt durumu, odak denetimi, bellek sınırı ve dosya aktarımı. |
| `MainForm` | Form olaylarını servisle birleştirir ve durum göstergesini günceller. |

## Açıklayabilmen gereken noktalar

- Formdaki olayların iş mantığına nasıl aktarıldığını göster.
- Durum alanlarını ve bu alanların hangi metotlarda değiştiğini açıkla.
- Hata yakalama ile kullanıcıya durum mesajı verme arasındaki ilişkiyi göster.
- `IDisposable` kaynakların neden kapatıldığını açıkla.
- `SelfTests.Run` içindeki bir kontrolü çalıştır ve hangi bozulmayı yakaladığını anlat.
- Küçük bir özellik değişikliği yapıp derlemeyi ve ilgili testi yeniden çalıştır.

## Gereksinim eşleştirmesi

- KeyDown ve KeyUp olaylarının tuş adı ve milisaniyeli zamanla listelenmesi
- Başlat, Durdur ve Temizle işlevleri
- Açık/kapanmış kayıt göstergesi
- Kullanıcı seçimiyle UTF-8 TXT dışa aktarımı
- Olay sayısı ve tuş basış sayısı
- Bellek kullanımını sınırlayan son 10.000 olay sınırı

Uygulamayı anlatmadan önce README'deki elle kontrol listesini kendi bilgisayarında uygula.
