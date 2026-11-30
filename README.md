# YMH219-FaceRecognition

OpenCvSharp kullanılarak geliştirilmiş, kameradan veya seçilen bir görüntüden yüz algılayan ve yerel örnek yüzlerle temel tanıma yapan bir Windows Forms uygulamasıdır.

## Kapsam ve Güvenlik Sınırı

Uygulama yalnızca ders kapsamında, yerel ve gönüllü örneklerle kullanılmalıdır. Kamuya açık alanlarda izinsiz kimlik takibi veya gizli görüntü toplama için kullanılmamalıdır. Kaydedilen yüz örnekleri yalnızca yerel bilgisayarda tutulur ve depoya yüklenmez.

## Kullanılan Teknolojiler

- C# / .NET 10
- Windows Forms
- NuGet paketleri: **OpenCvSharp4**, **OpenCvSharp4.Extensions**, **OpenCvSharp4.runtime.win** (4.14.0)
- Haar Cascade yüz algılama modeli (`haarcascade_frontalface_default.xml`)
- Şablon eşleştirme (`MatchTemplate`) ile temel tanıma
- Visual Studio, Git ve GitHub

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/amr-mohammed-dev/YMH219-FaceRecognition.git`
2. `YMH219-FaceRecognition.slnx` dosyasını Visual Studio ile açın (NuGet paketleri otomatik geri yüklenir).
3. **Start (▶)** düğmesine basarak çalıştırın.
4. Kamera kullanmak için Windows ayarlarında masaüstü uygulamalarının kameraya erişimine izin verin.
5. Tanıma için önce bir yüz algılatıp **Kişi Adı / Etiket** alanına ad yazın ve **Algılanan Yüzü Kaydet** düğmesine basın.

## Temel Özellikler

- Kamera görüntüsünün veya seçilen resmin uygulama içinde gösterilmesi
- Yüz algılandığında yüz bölgesinin dikdörtgenle işaretlenmesi
- Kaydedilen yerel örneklerle temel tanıma; tahmin edilen etiketin ve güven skorunun arayüzde gösterilmesi
- Kamera Başlat/Durdur ve Görüntü Seç (Dosyadan) işlevleri
- Kamera veya model dosyası bulunamadığında kullanıcıya hata bildirimi

## Ekran Görüntüleri

![Kamera ile yüz algılama ve tanıma](screenshot1.png)

![Dosyadan görüntü seçme](screenshot2.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Tanıma doğruluğu örnek sayısına ve ışık koşullarına bağlıdır; basit şablon eşleştirme kullanıldığı için güven skoru yaklaşık bir değerdir.
- Birden fazla yüzün aynı karede işaretlenmesi desteklenir, ancak algılanan yüzlerin ayrı klasöre kaydedilmesi yoktur.

## Öğrenci Bilgileri

**Ad Soyad:** Amr Mohammed

**Öğrenci Numarası:** 240541612
