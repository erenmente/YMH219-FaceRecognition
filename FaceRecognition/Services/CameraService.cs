using OpenCvSharp;

namespace FaceRecognition.Services;

/// <summary>
/// Bilgisayar kamerasından OpenCV VideoCapture ile kare (frame) okur.
/// </summary>
public class CameraService : IDisposable
{
    private VideoCapture? _capture;

    public bool IsOpen => _capture != null && _capture.IsOpened();

    /// <summary>
    /// Kamerayı açar. Açılamazsa kullanıcıya gösterilebilecek mesajla InvalidOperationException fırlatır.
    /// </summary>
    public void Open(int cameraIndex = 0)
    {
        Close();

        // Windows'ta DirectShow (DSHOW) kamerayı genellikle daha hızlı açar; olmazsa varsayılan altyapı denenir.
        VideoCapture? capture = TryOpen(cameraIndex, VideoCaptureAPIs.DSHOW)
                                ?? TryOpen(cameraIndex, VideoCaptureAPIs.ANY);

        if (capture == null)
        {
            throw new InvalidOperationException(
                "Kamera açılamadı.\n\n" +
                "• Bilgisayara bağlı bir kamera olduğundan,\n" +
                "• Başka bir uygulamanın kamerayı kullanmadığından,\n" +
                "• Windows Ayarlar > Gizlilik > Kamera bölümünde masaüstü uygulamalarına izin verildiğinden emin olun.");
        }

        capture.Set(VideoCaptureProperties.FrameWidth, 640);
        capture.Set(VideoCaptureProperties.FrameHeight, 480);
        _capture = capture;
    }

    /// <summary>Bir kare okur. Kamera kapalıysa veya kare alınamazsa null döner.</summary>
    public Mat? ReadFrame()
    {
        if (_capture == null)
        {
            return null;
        }

        var frame = new Mat();
        if (!_capture.Read(frame) || frame.Empty())
        {
            frame.Dispose();
            return null;
        }

        // Ayna görüntüsü: kullanıcı sağa gidince görüntüde de sağa gider (daha doğal).
        Cv2.Flip(frame, frame, FlipMode.Y);
        return frame;
    }

    public void Close()
    {
        if (_capture == null)
        {
            return;
        }

        _capture.Release();
        _capture.Dispose();
        _capture = null;
    }

    public void Dispose()
    {
        Close();
    }

    private static VideoCapture? TryOpen(int index, VideoCaptureAPIs api)
    {
        var capture = new VideoCapture(index, api);
        if (capture.IsOpened())
        {
            return capture;
        }

        capture.Dispose();
        return null;
    }
}
