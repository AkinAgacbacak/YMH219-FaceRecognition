using OpenCvSharp;
using Size = OpenCvSharp.Size;

namespace FaceRecognition;

/// <summary>
/// Yerel örnek kümesi. Her etiket (kişi) için bir klasör tutulur:
///   Dataset/Ali/001.png, Dataset/Ali/002.png ...
/// </summary>
public class FaceDataset
{
    public string RootFolder { get; }

    public FaceDataset(string rootFolder)
    {
        RootFolder = rootFolder;
        Directory.CreateDirectory(RootFolder);
    }

    /// <summary>Kesilmiş yüzü etiket klasörüne kaydeder. Ayna görüntüsünü de ekler (basit veri artırma).</summary>
    public int AddSample(string label, Mat face)
    {
        string folder = Path.Combine(RootFolder, label);
        Directory.CreateDirectory(folder);

        string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
        Cv2.ImWrite(Path.Combine(folder, stamp + ".png"), face);

        using var flipped = new Mat();
        Cv2.Flip(face, flipped, FlipMode.Y);
        Cv2.ImWrite(Path.Combine(folder, stamp + "_flip.png"), flipped);

        return CountSamples(label);
    }

    public IReadOnlyList<string> GetLabels() =>
        Directory.GetDirectories(RootFolder)
                 .Select(Path.GetFileName)
                 .Where(n => n != null && Directory.GetFiles(Path.Combine(RootFolder, n)!, "*.png").Length > 0)
                 .Select(n => n!)
                 .OrderBy(n => n)
                 .ToList();

    public int CountSamples(string label)
    {
        string folder = Path.Combine(RootFolder, label);
        return Directory.Exists(folder) ? Directory.GetFiles(folder, "*.png").Length : 0;
    }

    /// <summary>Eğitim için tüm resimleri ve sayısal etiketleri yükler.</summary>
    public (List<Mat> Images, List<int> Labels, List<string> Names) LoadAll()
    {
        var images = new List<Mat>();
        var labels = new List<int>();
        var names = GetLabels().ToList();

        for (int id = 0; id < names.Count; id++)
        {
            foreach (var file in Directory.GetFiles(Path.Combine(RootFolder, names[id]), "*.png"))
            {
                var img = Cv2.ImRead(file, ImreadModes.Grayscale);
                if (img.Empty()) continue;
                if (img.Width != FaceDetector.FaceSize || img.Height != FaceDetector.FaceSize)
                    Cv2.Resize(img, img, new Size(FaceDetector.FaceSize, FaceDetector.FaceSize));
                images.Add(img);
                labels.Add(id);
            }
        }
        return (images, labels, names);
    }

    public void DeleteLabel(string label)
    {
        string folder = Path.Combine(RootFolder, label);
        if (Directory.Exists(folder)) Directory.Delete(folder, recursive: true);
    }
}
