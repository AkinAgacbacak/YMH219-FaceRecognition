using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace FaceRecognition;

public partial class MainForm : Form
{
    private readonly string _baseDir = AppContext.BaseDirectory;
    private FaceDetector? _detector;
    private readonly FaceDataset _dataset;
    private readonly FaceRecognizerService _recognizer;
    private readonly CameraService _camera = new();

    // Son işlenen kare ve içindeki yüzler ("Örnek Ekle" için gerekli)
    private readonly object _frameLock = new();
    private Mat? _lastFrame;
    private Rect[] _lastFaces = Array.Empty<Rect>();
    private DateTime _lastFaceSave = DateTime.MinValue;

    public MainForm()
    {
        InitializeComponent();

        _dataset = new FaceDataset(Path.Combine(_baseDir, "Dataset"));
        _recognizer = new FaceRecognizerService(Path.Combine(_baseDir, "TrainedModel"));
        _camera.FrameCaptured += Camera_FrameCaptured;

        LoadModels();
        RefreshLabelList();
        UpdateButtons();
    }

    // ---------------- Başlangıç ----------------

    private void LoadModels()
    {
        string cascadePath = Path.Combine(_baseDir, "Models", "haarcascade_frontalface_default.xml");
        try
        {
            _detector = new FaceDetector(cascadePath);
        }
        catch (Exception ex) when (ex is FileNotFoundException or InvalidDataException or OpenCVException)
        {
            MessageBox.Show(ex.Message + "\n\nYüz algılama çalışmayacak.", "Model Dosyası Hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        try
        {
            lblModel.Text = _recognizer.TryLoad()
                ? $"Model yüklendi: {string.Join(", ", _recognizer.Names)}"
                : "Eğitilmiş model yok. Örnek ekleyip 'Modeli Eğit'e basın.";
        }
        catch (OpenCVException ex)
        {
            lblModel.Text = "Model dosyası okunamadı: " + ex.Message;
        }
    }

    // ---------------- Kamera ----------------

    private void BtnStartCamera_Click(object? sender, EventArgs e)
    {
        try
        {
            _camera.Start();
            SetStatus("Kamera açık.");
        }
        catch (Exception ex) when (ex is InvalidOperationException or OpenCVException)
        {
            MessageBox.Show(ex.Message, "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        UpdateButtons();
    }

    private void BtnStopCamera_Click(object? sender, EventArgs e)
    {
        _camera.Stop();
        SetStatus("Kamera durduruldu.");
        UpdateButtons();
    }

    /// <summary>Kamera iş parçacığında çalışır; sonucu UI thread'ine aktarır.</summary>
    private void Camera_FrameCaptured(Mat frame)
    {
        var (bitmap, results) = ProcessFrame(frame, saveFaces: chkSaveFaces.Checked);
        if (IsDisposed || !IsHandleCreated)
        {
            bitmap.Dispose();
            return;
        }
        BeginInvoke(() => ShowResult(bitmap, results));
    }

    // ---------------- Resim dosyası ----------------

    private void BtnOpenImage_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        if (_camera.IsRunning)
        {
            _camera.Stop();
            UpdateButtons();
        }
        OpenImage(dialog.FileName);
    }

    private void OpenImage(string path)
    {
        var image = Cv2.ImRead(path, ImreadModes.Color);
        if (image.Empty())
        {
            MessageBox.Show("Resim okunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var (bitmap, results) = ProcessFrame(image, saveFaces: chkSaveFaces.Checked);
        ShowResult(bitmap, results);
        SetStatus($"Resim: {Path.GetFileName(path)}  ({image.Width}x{image.Height})");
    }

    // ---------------- Algılama + tanıma ----------------

    /// <summary>
    /// Kareyi işler: yüzleri bulur, model varsa tanır, çerçeveleri çizer.
    /// Kare (frame) bu metot içinde saklanır, dışarıda dispose edilmemeli.
    /// </summary>
    private (Bitmap Bitmap, List<string> Results) ProcessFrame(Mat frame, bool saveFaces)
    {
        var results = new List<string>();
        Rect[] faces = _detector?.Detect(frame) ?? Array.Empty<Rect>();
        var labels = new List<(Rect Rect, string Text, bool Known)>();

        for (int i = 0; i < faces.Length; i++)
        {
            using var face = FaceDetector.CropFace(frame, faces[i]);
            string text = $"Yüz {i + 1}";
            bool known = false;

            if (_recognizer.IsTrained)
            {
                var p = _recognizer.Predict(face);
                known = p.IsKnown;
                text = $"{p.Label} %{p.Confidence:0}";
                results.Add($"Yüz {i + 1}: {p.Label}  (güven %{p.Confidence:0}, mesafe {p.Distance:0.0})");
            }
            else
            {
                results.Add($"Yüz {i + 1}: algılandı (model eğitilmedi)");
            }
            labels.Add((faces[i], text, known));

            if (saveFaces) SaveDetectedFace(face);
        }

        lock (_frameLock)
        {
            _lastFrame?.Dispose();
            _lastFrame = frame;
            _lastFaces = faces;
        }

        var bitmap = BitmapConverter.ToBitmap(frame);
        DrawLabels(bitmap, labels);
        return (bitmap, results);
    }

    /// <summary>Türkçe karakterler bozulmasın diye yazıları GDI+ ile çiziyoruz.</summary>
    private static void DrawLabels(Bitmap bitmap, List<(Rect Rect, string Text, bool Known)> labels)
    {
        using var g = Graphics.FromImage(bitmap);
        float scale = Math.Max(1f, bitmap.Width / 640f);
        using var font = new Font("Segoe UI", 12 * scale, FontStyle.Bold, GraphicsUnit.Pixel);

        foreach (var (r, text, known) in labels)
        {
            var color = known ? Color.LimeGreen : Color.Orange;
            using var pen = new Pen(color, 3 * scale);
            g.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height);

            var size = g.MeasureString(text, font);
            float y = Math.Max(0, r.Y - size.Height - 2);
            using var bg = new SolidBrush(color);
            g.FillRectangle(bg, r.X, y, size.Width + 4, size.Height);
            g.DrawString(text, font, Brushes.Black, r.X + 2, y);
        }
    }

    private void SaveDetectedFace(Mat face)
    {
        // Kamerada her karede kaydetmesin, saniyede en fazla bir kez.
        if ((DateTime.Now - _lastFaceSave).TotalSeconds < 1) return;
        _lastFaceSave = DateTime.Now;

        string folder = Path.Combine(_baseDir, "DetectedFaces");
        Directory.CreateDirectory(folder);
        Cv2.ImWrite(Path.Combine(folder, $"yuz_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png"), face);
    }

    private void ShowResult(Bitmap bitmap, List<string> results)
    {
        var old = picView.Image;
        picView.Image = bitmap;
        old?.Dispose();

        lstResults.BeginUpdate();
        lstResults.Items.Clear();
        if (results.Count == 0) lstResults.Items.Add("Yüz algılanmadı.");
        foreach (var r in results) lstResults.Items.Add(r);
        lstResults.EndUpdate();
    }

    // ---------------- Örnek ekleme ve eğitim ----------------

    private void BtnAddSample_Click(object? sender, EventArgs e)
    {
        string label = txtLabel.Text.Trim();
        if (label.Length == 0 || label.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            MessageBox.Show("Geçerli bir etiket (kişi adı) yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Mat? face = null;
        lock (_frameLock)
        {
            if (_lastFrame != null && _lastFaces.Length > 0)
            {
                // Birden fazla yüz varsa en büyüğünü örnek olarak al.
                var biggest = _lastFaces.OrderByDescending(f => f.Width * f.Height).First();
                face = FaceDetector.CropFace(_lastFrame, biggest);
            }
        }

        if (face == null)
        {
            MessageBox.Show("Görüntüde yüz yok. Önce kamerayı açın veya bir resim seçin.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using (face)
        {
            int count = _dataset.AddSample(label, face);
            SetStatus($"'{label}' için örnek eklendi (toplam {count} resim).");
        }
        RefreshLabelList();
    }

    private void BtnTrain_Click(object? sender, EventArgs e)
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            _recognizer.Train(_dataset);
            lblModel.Text = $"Model eğitildi: {string.Join(", ", _recognizer.Names)}";
            SetStatus("Eğitim tamamlandı.");
        }
        catch (Exception ex) when (ex is InvalidOperationException or OpenCVException)
        {
            MessageBox.Show(ex.Message, "Eğitim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void BtnDeleteLabel_Click(object? sender, EventArgs e)
    {
        if (lstLabels.SelectedItem is not string item) return;
        string label = item[..item.LastIndexOf(" (")];
        if (MessageBox.Show($"'{label}' etiketinin tüm örnekleri silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        _dataset.DeleteLabel(label);
        RefreshLabelList();
        SetStatus($"'{label}' silindi. Modeli yeniden eğitin.");
    }

    private void RefreshLabelList()
    {
        lstLabels.Items.Clear();
        foreach (var label in _dataset.GetLabels())
        {
            lstLabels.Items.Add($"{label} ({_dataset.CountSamples(label)} resim)");
        }
    }

    // ---------------- Yardımcılar ----------------

    private void UpdateButtons()
    {
        btnStartCamera.Enabled = !_camera.IsRunning;
        btnStopCamera.Enabled = _camera.IsRunning;
        lblCamera.Text = _camera.IsRunning ? "● Kamera açık" : "● Kamera kapalı";
        lblCamera.ForeColor = _camera.IsRunning ? Color.ForestGreen : Color.Gray;
    }

    private void SetStatus(string text) => lblStatus.Text = text;

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _camera.FrameCaptured -= Camera_FrameCaptured;
        _camera.Dispose();
        _recognizer.Dispose();
        _detector?.Dispose();
        lock (_frameLock) _lastFrame?.Dispose();
    }
}
