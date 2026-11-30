using OpenCvSharp;

namespace FaceRecognition.Services;

/// <summary>
/// OpenCV'nin Haar Cascade sınıflandırıcısı ile görüntüdeki yüzleri bulur.
/// </summary>
public class FaceDetector : IDisposable
{
    /// <summary>Tanıma için tüm yüzlerin getirildiği standart boyut (piksel).</summary>
    public const int FaceSize = 100;

    private readonly CascadeClassifier _cascade;

    /// <summary>Uygulama klasöründeki varsayılan model dosyasının yolu.</summary>
    public static string DefaultCascadePath =>
        Path.Combine(AppContext.BaseDirectory, "Assets", "haarcascade_frontalface_default.xml");

    /// <summary>
    /// Model dosyasını yükler. Dosya yoksa FileNotFoundException, okunamıyorsa InvalidDataException fırlatır.
    /// </summary>
    public FaceDetector(string cascadePath)
    {
        if (!File.Exists(cascadePath))
        {
            throw new FileNotFoundException("Yüz algılama model dosyası bulunamadı.", cascadePath);
        }

        _cascade = new CascadeClassifier(cascadePath);
        if (_cascade.Empty())
        {
            _cascade.Dispose();
            throw new InvalidDataException($"Yüz algılama model dosyası okunamadı veya bozuk: {cascadePath}");
        }
    }

    /// <summary>Renkli (BGR) görüntüdeki tüm yüzlerin dikdörtgenlerini döndürür.</summary>
    public Rect[] DetectFaces(Mat frame)
    {
        using var gray = new Mat();
        Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);
        Cv2.EqualizeHist(gray, gray);   // ışık farklılıklarının etkisini azaltır

        return _cascade.DetectMultiScale(
            gray,
            scaleFactor: 1.1,
            minNeighbors: 5,
            flags: HaarDetectionTypes.ScaleImage,
            minSize: new OpenCvSharp.Size(60, 60));
    }

    /// <summary>
    /// Yüz bölgesini kesip tanıma için standart hâle getirir:
    /// gri tonlama, 100x100 boyut ve histogram eşitleme. Dönen Mat'i çağıran taraf Dispose etmelidir.
    /// </summary>
    public static Mat ExtractFace(Mat frame, Rect faceRect)
    {
        Rect safeRect = faceRect.Intersect(new Rect(0, 0, frame.Width, frame.Height));

        using var crop = new Mat(frame, safeRect);
        var face = new Mat();

        if (crop.Channels() == 3)
        {
            Cv2.CvtColor(crop, face, ColorConversionCodes.BGR2GRAY);
        }
        else
        {
            crop.CopyTo(face);
        }

        Cv2.Resize(face, face, new OpenCvSharp.Size(FaceSize, FaceSize));
        Cv2.EqualizeHist(face, face);
        return face;
    }

    public void Dispose()
    {
        _cascade.Dispose();
    }
}
