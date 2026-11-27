using OpenCvSharp;
using OpenCvSharp.Face;

namespace FaceRecognition;

/// <summary>Tek bir yüz için tahmin sonucu.</summary>
public record Prediction(string Label, double Distance, double Confidence, bool IsKnown);

/// <summary>
/// LBPH (Local Binary Patterns Histograms) ile basit yüz tanıma.
/// Model ve etiket isimleri dosyaya kaydedilir, uygulama açılınca yüklenir.
/// </summary>
public sealed class FaceRecognizerService : IDisposable
{
    /// <summary>Bu mesafenin üstü "Bilinmiyor" sayılır (LBPH'de küçük mesafe = daha benzer).</summary>
    public double UnknownThreshold { get; set; } = 85;

    private readonly string _modelPath;
    private readonly string _labelsPath;
    private LBPHFaceRecognizer? _recognizer;
    private List<string> _names = new();

    public bool IsTrained => _recognizer != null;
    public IReadOnlyList<string> Names => _names;

    public FaceRecognizerService(string modelFolder)
    {
        Directory.CreateDirectory(modelFolder);
        _modelPath = Path.Combine(modelFolder, "lbph_model.yml");
        _labelsPath = Path.Combine(modelFolder, "labels.txt");
    }

    /// <summary>Kayıtlı model varsa yükler. Yoksa false döner.</summary>
    public bool TryLoad()
    {
        if (!File.Exists(_modelPath) || !File.Exists(_labelsPath)) return false;

        var recognizer = LBPHFaceRecognizer.Create();
        recognizer.Read(_modelPath);
        _recognizer?.Dispose();
        _recognizer = recognizer;
        _names = File.ReadAllLines(_labelsPath).Where(l => l.Length > 0).ToList();
        return true;
    }

    /// <summary>Örnek kümesinden modeli eğitir ve dosyaya kaydeder.</summary>
    public void Train(FaceDataset dataset)
    {
        var (images, labels, names) = dataset.LoadAll();
        if (names.Count < 2)
            throw new InvalidOperationException("Eğitim için en az 2 farklı etiket (kişi) gerekli.");

        var recognizer = LBPHFaceRecognizer.Create(radius: 1, neighbors: 8, gridX: 8, gridY: 8);
        recognizer.Train(images, labels);
        recognizer.Write(_modelPath);
        File.WriteAllLines(_labelsPath, names);

        foreach (var img in images) img.Dispose();
        _recognizer?.Dispose();
        _recognizer = recognizer;
        _names = names;
    }

    public Prediction Predict(Mat face)
    {
        if (_recognizer == null)
            throw new InvalidOperationException("Model eğitilmedi veya model dosyası bulunamadı.");

        _recognizer.Predict(face, out int label, out double distance);

        // Mesafeyi 0-100 arası kabaca bir güven skoruna çeviriyoruz.
        double confidence = Math.Clamp(100 - distance, 0, 100);
        bool known = label >= 0 && label < _names.Count && distance <= UnknownThreshold;
        string name = known ? _names[label] : "Bilinmiyor";
        return new Prediction(name, distance, confidence, known);
    }

    public void Dispose() => _recognizer?.Dispose();
}
