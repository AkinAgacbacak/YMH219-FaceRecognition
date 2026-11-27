using OpenCvSharp;
using Size = OpenCvSharp.Size;

namespace FaceRecognition;

/// <summary>
/// Haar Cascade ile görüntüdeki yüz bölgelerini bulur.
/// </summary>
public sealed class FaceDetector : IDisposable
{
    public const int FaceSize = 100; // tanıma için yüzler bu boyuta getirilir

    private readonly CascadeClassifier _cascade;

    public FaceDetector(string cascadePath)
    {
        if (!File.Exists(cascadePath))
            throw new FileNotFoundException("Yüz algılama model dosyası bulunamadı.", cascadePath);

        _cascade = new CascadeClassifier(cascadePath);
        if (_cascade.Empty())
            throw new InvalidDataException("Haar cascade dosyası okunamadı: " + cascadePath);
    }

    /// <summary>Görüntüdeki tüm yüzlerin dikdörtgenlerini döndürür.</summary>
    public Rect[] Detect(Mat bgr)
    {
        using var gray = ToGray(bgr);
        Cv2.EqualizeHist(gray, gray);
        return _cascade.DetectMultiScale(gray, scaleFactor: 1.1, minNeighbors: 5,
            flags: HaarDetectionTypes.ScaleImage, minSize: new Size(60, 60));
    }

    /// <summary>Yüz bölgesini kesip gri ve sabit boyutlu hale getirir (tanıma girdisi).</summary>
    public static Mat CropFace(Mat bgr, Rect face)
    {
        using var gray = ToGray(bgr);
        using var roi = new Mat(gray, face);
        var resized = new Mat();
        Cv2.Resize(roi, resized, new Size(FaceSize, FaceSize));
        Cv2.EqualizeHist(resized, resized);
        return resized;
    }

    private static Mat ToGray(Mat bgr)
    {
        var gray = new Mat();
        if (bgr.Channels() == 1) bgr.CopyTo(gray);
        else Cv2.CvtColor(bgr, gray, ColorConversionCodes.BGR2GRAY);
        return gray;
    }

    public void Dispose() => _cascade.Dispose();
}
