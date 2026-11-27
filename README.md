# Key Event Logger

Yalnızca kendi aktif Windows Forms penceresinde oluşan klavye olaylarını gösteren eğitsel uygulama.

**Ders:** YMH 219 - Nesne Tabanlı Programlama  
**Öğrenci:** Efecan Önal  
**Öğrenci numarası:** 250541093

## Teknolojiler

C# · .NET 10 · Windows Forms · Windows x64

Harici NuGet paketi gerektirmez.

## Kurulum ve çalıştırma

Windows 10/11 x64 ve .NET 10 SDK gerekir. Visual Studio kullanacaksan .NET 10 destekleyen bir sürümde **.NET masaüstü geliştirme** iş yükü kurulu olmalı.

```powershell
git clone https://github.com/efecan10/YMH219-KeyEventLogger.git
cd YMH219-KeyEventLogger
dotnet restore
dotnet build -c Release
dotnet run --project src/KeyEventLogger/KeyEventLogger.csproj -c Release
```

Visual Studio'da `YMH219-KeyEventLogger.sln` dosyasını aç; `KeyEventLogger` projesini başlangıç projesi seç ve F5 ile çalıştır. NuGet sürümleri `packages.lock.json` içinde sabitlenmiştir. `bin/`, `obj/` ve `.vs/` depoya dahil edilmez.

## Temel özellikler

- KeyDown ve KeyUp olaylarının tuş adı ve milisaniyeli zamanla listelenmesi
- Başlat, Durdur ve Temizle işlevleri
- Açık/kapanmış kayıt göstergesi
- Kullanıcı seçimiyle UTF-8 TXT dışa aktarımı
- Olay sayısı ve tuş basış sayısı
- Bellek kullanımını sınırlayan son 10.000 olay sınırı

## Kullanım

1. Başlat düğmesine bas ve deneme alanına yaz.
2. Durdur düğmesiyle yeni kayıt almayı kes.
3. TXT kaydet ile dosya konumunu seç; Temizle ile ekrandaki geçmişi sil.

## Nesne tabanlı tasarım

| Sınıf | Sorumluluk |
|---|---|
| `KeyEntry` | Zaman, tuş ve olay türünü taşıyan değişmez kayıt. |
| `KeyLogService` | Kayıt durumu, odak denetimi, bellek sınırı ve dosya aktarımı. |
| `MainForm` | Form olaylarını servisle birleştirir ve durum göstergesini günceller. |
| `StudioForm / Ui` | Ortak görünüm, durum bildirimi ve arayüz yardımcıları. |
| `SelfTests` | Donanıma bağlı olmayan temel davranışların doğrulanması. |

## Ekran görüntüleri

Gerçek Windows Forms arayüzünden uygulamanın ekran görüntüsü modu ile alınmıştır.

![Ana ekran](docs/screen-1.png)

![İkinci durum](docs/screen-2.png)

## Doğrulama

```powershell
powershell -ExecutionPolicy Bypass -File scripts/verify.ps1
```

Betik Release derlemesini ve `--self-test` kontrollerini çalıştırır. Sonuç `test-results.txt` dosyasına yazılır; başarısızlıkta sıfırdan farklı çıkış kodu döner. Doğrulama kapsamı ve ortamı [test raporunda](docs/TEST-REPORT.md) açıklanmıştır.

### Elle kontrol listesi

- [ ] Kayıt kapalıyken yaz; olay oluşmamalı.
- [ ] Başlat ve A tuşuna bas; KeyDown ve KeyUp görünmeli.
- [ ] Başka uygulamaya geçip yaz; bu uygulamaya kayıt eklenmemeli.
- [ ] Durdur sonrası yeni kayıt oluşmamalı.
- [ ] Temizle ve TXT kaydet işlemlerini dene.

## Bilinen sınırlamalar / geliştirme notları

Global keyboard hook, gizli/arka plan kaydı, otomatik başlangıç, başka uygulamadan veri toplama veya ağ aktarımı yoktur. Odak denetimi hem formda hem kayıt servisinde yapılır. TXT dosyasını kullanıcı seçer. İkinci ekran görüntüsü açıkça etiketlenmiş örnek olay verisi içerir.

Kaynak kodda yorum satırı kullanılmamıştır. İşleyiş açıklamaları bu README ve [kod anlatım notlarında](docs/CODE-WALKTHROUGH.md) yer alır.

## Geliştirme geçmişi

Commitler çözüm iskeleti, temel işlevler, düzeltmeler ve teslim belgeleri aşamalarında oluşturulmuştur. Commit zamanları gerçek geliştirme zamanlarıdır.
