# YMH219-KeyEventLogger

Eğitsel klavye olay kaydedici. Uygulama **yalnızca kendi penceresi odaktayken** `KeyDown`, `KeyUp` ve `KeyPress` olaylarını listeler. Sistem genelinde hook, gizli çalışma veya ağ gönderimi **yoktur**.

**Öğrenci:** Sıla Ağgül  
**Öğrenci No:** 250541020  
**Ders:** Nesne Tabanlı Programlama (YMH 219)

## Kullanılan teknolojiler

- C# / .NET 8
- Windows Forms
- Dosya işlemleri (`StreamWriter`)

Harici NuGet paketi yoktur.

## Temel özellikler

- Başlat / Durdur ile kayıt durumu
- Ekranda yeşil/kırmızı durum göstergesi
- ListBox’ta tuş adı + zaman damgası
- Temizle
- İsteğe bağlı `.txt` kaydı
- Toplam tuş ve en sık tuş istatistiği
- Saat aralığına göre filtre

## Kurulum ve çalıştırma

1. Visual Studio 2022 ile `YMH219-KeyEventLogger.sln` dosyasını açın.
2. F5 ile çalıştırın.
3. **Başlat**’a basın, pencereye tıklayıp odaklayın, tuşlara basın.
4. İsterseniz **TXT Kaydet** ile dosyaya yazın.

```powershell
dotnet run --project KeyEventLogger
```

## Kapsam ve güvenlik

Föydeki sınırlara uyulmuştur:

- Global keyboard hook yok
- Arka planda / başlangıçta gizlice çalışma yok
- Parola veya başka uygulamalardan veri toplama yok
- Kayıtlar ağa gönderilmez; yalnızca yerel liste ve isteğe bağlı yerel dosya

## Ekran görüntüleri

### Kayıt açık

![Kayıt açık](screenshots/01-kayit-acik.png)

### Durdurulmuş kayıt / dosya

![Durdur ve kaydet](screenshots/02-durdur-kaydet.png)

## Bilinen sınırlamalar

- Odak başka penceredeyken tuşlar yakalanmaz (bilinçli tasarım).
- Windows Forms `KeyPreview` olaylarına bağlıdır.
