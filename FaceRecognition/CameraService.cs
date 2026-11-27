using OpenCvSharp;

namespace FaceRecognition;

/// <summary>
/// Kameradan arka planda kare okur ve her kareyi olay ile bildirir.
/// </summary>
public sealed class CameraService : IDisposable
{
    private VideoCapture? _capture;
    private CancellationTokenSource? _cts;
    private Task? _loop;

    public bool IsRunning { get; private set; }

    /// <summary>Yeni kare geldiğinde tetiklenir. Mat'i dinleyen taraf dispose eder.</summary>
    public event Action<Mat>? FrameCaptured;

    public void Start(int cameraIndex = 0)
    {
        if (IsRunning) return;

        _capture = new VideoCapture(cameraIndex, VideoCaptureAPIs.DSHOW);
        if (!_capture.IsOpened())
        {
            _capture.Dispose();
            _capture = null;
            throw new InvalidOperationException("Kamera açılamadı. Kamera bağlı mı veya başka bir uygulama kullanıyor mu?");
        }

        _cts = new CancellationTokenSource();
        IsRunning = true;
        _loop = Task.Run(() => ReadLoop(_cts.Token));
    }

    private void ReadLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            var frame = new Mat();
            if (!_capture!.Read(frame) || frame.Empty())
            {
                frame.Dispose();
                Thread.Sleep(30);
                continue;
            }
            FrameCaptured?.Invoke(frame);
            Thread.Sleep(30); // ~30 fps sınırı
        }
    }

    public void Stop()
    {
        if (!IsRunning) return;
        IsRunning = false;
        _cts?.Cancel();
        try { _loop?.Wait(1000); } catch (AggregateException) { }
        _capture?.Release();
        _capture?.Dispose();
        _capture = null;
    }

    public void Dispose() => Stop();
}
