# 🙂 YMH219 - OpenCV ile Yüz Algılama ve Tanıma

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET%2010-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![WinForms](https://img.shields.io/badge/Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![OpenCV](https://img.shields.io/badge/OpenCvSharp4-5C3EE8?style=for-the-badge&logo=opencv&logoColor=white)

OpenCvSharp4 kütüphanesi ile kameradan veya resim dosyasından alınan görüntüde yüzleri bulan (**Haar Cascade**)
ve küçük yerel bir örnek kümesiyle eğitilen **LBPH** modeliyle yüzleri etiketleyen Windows Forms uygulaması.

<p align="center">
  <img src="screenshots/02_yuz_tanima.png" width="720" alt="Yüz tanıma">
</p>

## 📸 Ekran Görüntüleri

| 1) Yüz algılama (model eğitilmeden) | 2) Eğitimden sonra tanıma + güven skoru |
|:---:|:---:|
| ![Algılama](screenshots/01_yuz_algilama.png) | ![Tanıma](screenshots/02_yuz_tanima.png) |

> Ekran görüntülerinde bilgisayarlı görü alanında yaygın kullanılan hazır test resimleri kullanılmıştır
> (scikit-image `astronaut` - NASA, OpenCV örnek resmi `messi5.jpg`). Bu resimler depoya eklenmemiştir.

## ✨ Özellikler

- **Kamera Başlat / Durdur** ile canlı görüntü (`VideoCapture`, arka plan `Task`)
- **Görüntü Seç** ile jpg/png/bmp resim açma
- Yüzlerin **dikdörtgen ile işaretlenmesi**, aynı karede **birden fazla yüz**
- Etiket yazıp **"Görüntüdeki yüzü örnek olarak ekle"** → `Dataset/<etiket>/` klasörüne kaydedilir (ayna görüntüsüyle birlikte)
- **Modeli Eğit** → LBPH modeli eğitilir ve `TrainedModel/` klasörüne kaydedilir, açılışta otomatik yüklenir
- Tahmin edilen **etiket + güven yüzdesi + mesafe** görüntü üzerinde ve listede gösterilir
- Eşik değerin üstündeki yüzler **"Bilinmiyor"** olarak işaretlenir
- İsteğe bağlı: **algılanan yüzleri `DetectedFaces/` klasörüne kaydetme**
- Kamera açılamazsa, cascade model dosyası yoksa veya model eğitilmemişse kullanıcıya **hata/uyarı mesajı**

## 🧱 Sınıf Tasarımı

| Sınıf | Görevi |
|---|---|
| `FaceDetector` | Haar Cascade'i yükler, `Detect()` ile yüz dikdörtgenlerini bulur, `CropFace()` ile 100x100 gri yüz çıkarır |
| `FaceDataset` | Yerel örnek kümesi: etiket klasörleri, örnek ekleme/silme, eğitim verisini yükleme |
| `FaceRecognizerService` | `LBPHFaceRecognizer` eğitimi, dosyaya kaydetme/yükleme, `Predict()` → `Prediction` |
| `CameraService` | Kameradan arka planda kare okur, `FrameCaptured` olayı ile bildirir |
| `MainForm` | `PictureBox`, butonlar, sonuç listesi; çerçeve ve yazıları GDI+ ile çizer (Türkçe karakter desteği) |

**Akış:** Görüntü → `FaceDetector.Detect` → her yüz için `CropFace` → (model varsa) `Predict` → çerçeve + etiket çizimi → `PictureBox`

## 🛠️ Kullanılan Teknolojiler / NuGet Paketleri

- C# / .NET 10 (`net10.0-windows`), Windows Forms
- **`OpenCvSharp4.Windows`** (OpenCV + yerel Windows DLL'leri, `face` modülü dahil)
- **`OpenCvSharp4.Extensions`** (`Mat` → `Bitmap` dönüşümü)
- `haarcascade_frontalface_default.xml` (OpenCV'nin hazır yüz algılama modeli, `Models/` klasöründe)

## ▶️ Kurulum ve Çalıştırma

1. `git clone https://github.com/AkinAgacbacak/YMH219-FaceRecognition.git`
2. `FaceRecognition.slnx`'i Visual Studio ile açın, NuGet paketleri otomatik yüklenir, `F5`.

veya:
```bash
dotnet run --project FaceRecognition
```

**Tanıma denemesi için:**
1. Kamerayı açın (veya bir resim seçin), *Etiket* kutusuna bir isim yazıp **örnek ekle**'ye birkaç kez basın
   (farklı açılardan 5-10 örnek iyi sonuç verir).
2. İkinci kişi (veya kendi yüzünüzün farklı bir etiketi) için aynısını yapın. **En az 2 etiket gereklidir.**
3. **Modeli Eğit**'e basın. Artık algılanan yüzlerin üzerinde tahmin ve güven yüzdesi görünür.

## 🔒 Kapsam ve Güvenlik Sınırı

Bu çalışma sadece ders kapsamında, **yerel ve gönüllü örneklerle** kullanılmak içindir.
İzinsiz kimlik takibi, gizli görüntü toplama veya kişileri uzaktan izleme amacıyla kullanılmamalıdır.
`Dataset/`, `TrainedModel/` ve `DetectedFaces/` klasörleri yalnızca bilgisayarda (çıktı klasöründe) tutulur, depoya yüklenmez.

## ⚠️ Bilinen Sınırlamalar / Geliştirme Notları

- LBPH basit bir yöntemdir; ışık, açı ve mesafe değişince güven düşer. Çok az örnekle yanlış tahmin yapabilir.
- "Güven %" değeri, LBPH mesafesinden (`100 - mesafe`) hesaplanan yaklaşık bir değerdir.
- Haar Cascade sadece önden (frontal) yüzleri iyi bulur.

## 👤 Öğrenci

- **Ad Soyad:** Akın Ağaçbacak
- **Öğrenci No:** 250542018
- **Ders:** YMH 219 - Nesne Tabanlı Programlama
