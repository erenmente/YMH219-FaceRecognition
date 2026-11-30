# YMH219 – OpenCV ile Yüz Algılama ve Tanıma

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.

**OpenCvSharp4** (OpenCV'nin C# sarmalayıcısı) kullanan bir Windows Forms uygulaması. Kameradan veya seçilen
bir resimden görüntü alır, **yüzleri algılayıp dikdörtgenle işaretler** ve öğrencinin oluşturduğu küçük,
yerel bir örnek kümesiyle eğitilen **LBPH** modeliyle yüzün kime ait olduğunu tahmin eder.

> **Kapsam ve gizlilik:** Uygulama yalnızca ders kapsamında, **gönüllü kişilerin yerel örnekleriyle**
> kullanılmak içindir. Görüntüler bilgisayardan dışarı gönderilmez; örnekler yalnızca
> `%LOCALAPPDATA%\YMH219-FaceRecognition\faces` klasöründe saklanır ve istenildiği zaman silinebilir.

## Kullanılan Teknolojiler

| Teknoloji / NuGet paketi | Açıklama |
|--------------------------|----------|
| C# / .NET 8 (`net8.0-windows`, x64) | Uygulama dili ve çalışma ortamı |
| Windows Forms | Arayüz (PictureBox, Timer, butonlar) |
| **OpenCvSharp4.Windows** 4.11.0.20250507 | OpenCV 4.11 + Windows yerel kütüphaneleri |
| **OpenCvSharp4.Extensions** 4.11.0.20250507 | `Mat` → `Bitmap` dönüşümü |
| Haar Cascade (`haarcascade_frontalface_default.xml`) | Yüz algılama modeli (OpenCV deposundan) |
| LBPH Face Recognizer (`OpenCvSharp.Face`) | Yüz tanıma |

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11 (x64 veya ARM64), Visual Studio 2022 veya 2026 (".NET masaüstü geliştirme"
iş yükü) ya da .NET 8 (veya daha yeni) SDK, isteğe bağlı olarak web kamerası.

**Visual Studio ile:**
1. Depoyu klonlayın: `git clone https://github.com/erenmente/YMH219-FaceRecognition.git`
2. `YMH219-FaceRecognition.sln` dosyasını açın (NuGet paketleri otomatik yüklenir).
3. `F5` ile çalıştırın.

**Komut satırı ile:**
```bash
git clone https://github.com/erenmente/YMH219-FaceRecognition.git
cd YMH219-FaceRecognition
dotnet run --project FaceRecognition
```

> Proje **x64 ve self-contained** derlenir: OpenCvSharp'ın Windows yerel kütüphaneleri yalnızca x64/x86 için
> yayınlandığından, Windows on ARM bilgisayarlarda da uygulama x64 emülasyonu ile ek kurulum gerekmeden çalışır.

## Kullanım

1. **Kamerayı Başlat**'a basın (veya **Görüntü Seç...** ile bir resim açın). Algılanan yüzler turuncu
   dikdörtgenle işaretlenir.
2. **Kişi adı / etiket** kutusuna adınızı yazın, yüzünüz işaretliyken **Örnek Ekle**'ye farklı açılardan
   5-10 kez basın.
3. İkinci bir gönüllü kişi (veya kendi yüzünüzün farklı örnekleri) için 2. adımı tekrarlayın.
4. **Modeli Eğit**'e basın. Artık tanınan yüzler yeşil dikdörtgenle, adı ve güven skoruyla gösterilir;
   benzemeyen yüzler "Bilinmiyor" olarak işaretlenir.

## Temel Özellikler

- **Kamera Başlat / Durdur** ve **Görüntü Seç** (jpg, png, bmp; Türkçe karakterli dosya yolları desteklenir)
- Haar Cascade ile yüz algılama; **aynı karede birden fazla yüz** işaretlenir
- **Basit eğitim ekranı:** etiket yazıp örnek ekleme, kişi/örnek sayısı listesi, veri klasörünü açma
- Algılanan yüzlerin kişi bazında **ayrı klasörlere kaydedilmesi**
- LBPH ile tanıma; tahmin edilen **etiket ve güven skoru** hem görüntü üzerinde hem de sonuç panelinde
- **Hata yönetimi:** kamera açılamazsa, model dosyası bulunamazsa/bozuksa, OpenCV yüklenemezse veya resim
  okunamazsa uygulama kapanmadan anlaşılır mesaj gösterilir

## Sınıf Tasarımı

```
FaceRecognition/
├── Program.cs
├── Assets/
│   └── haarcascade_frontalface_default.xml   # OpenCV yüz algılama modeli
├── Forms/
│   ├── MainForm.cs                 # Arayüz olayları, çizim, sonuç gösterimi
│   └── MainForm.Designer.cs
├── Models/
│   ├── FaceResult.cs               # Yüz konumu, etiket, LBPH mesafesi, güven yüzdesi
│   └── TrainingData.cs             # Eğitim görüntüleri + etiketler (IDisposable), LabelInfo
└── Services/
    ├── CameraService.cs            # VideoCapture ile kamera (IDisposable)
    ├── FaceDetector.cs             # CascadeClassifier ile yüz algılama, yüzü standart biçime getirme
    ├── FaceDatasetService.cs       # Örnekleri klasörlere kaydetme ve yükleme
    └── FaceRecognizerService.cs    # LBPHFaceRecognizer ile eğitim ve tahmin
```

**Güven skoru:** LBPH bir *mesafe* değeri döndürür (küçük = daha benzer). Arayüzde gösterilen yüzde,
yaklaşık olarak `100 − mesafe` şeklinde hesaplanır. Mesafe 80'in üzerindeyse yüz "Bilinmiyor" sayılır.

## Ekran Görüntüleri

| Yüz algılama | Yüz tanıma (etiket ve güven skoru) |
|--------------|------------------------------------|
| ![Yüz algılama](docs/screenshots/01-algilama.png) | ![Yüz tanıma](docs/screenshots/02-tanima.png) |

## Bilinen Sınırlamalar / Geliştirme Notları

- Haar Cascade önden bakan yüzlerde iyi çalışır; profil, kötü ışık veya gözlük/maske başarıyı düşürür.
- LBPH az örnekle çalışabilen basit bir yöntemdir; doğruluk örnek sayısı ve ışık koşullarına bağlıdır.
- Güven yüzdesi bilimsel bir olasılık değil, LBPH mesafesinden türetilmiş yaklaşık bir göstergedir.
- Olası geliştirme: DNN tabanlı yüz algılama (YuNet) ve eğitilmiş modelin dosyaya kaydedilmesi.

**Model dosyası lisansı:** `haarcascade_frontalface_default.xml`, OpenCV projesine aittir ve dosyanın
başındaki Intel License Agreement (BSD benzeri) koşullarıyla dağıtılır.

## Öğrenci Bilgileri

- **Ad Soyad:** Muhammet Eren Mente
- **Öğrenci No:** 250542026
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
