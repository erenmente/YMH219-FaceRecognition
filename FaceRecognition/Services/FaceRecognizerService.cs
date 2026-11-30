using FaceRecognition.Models;
using OpenCvSharp;
using OpenCvSharp.Face;

namespace FaceRecognition.Services;

/// <summary>
/// OpenCV'nin LBPH (Local Binary Patterns Histograms) yüz tanıyıcısını kullanır.
/// LBPH her yüzün doku desenlerinden bir histogram çıkarır; tahmin sırasında en yakın histogramın
/// etiketini ve aradaki mesafeyi verir (mesafe küçükse benzerlik yüksektir).
/// </summary>
public class FaceRecognizerService : IDisposable
{
    /// <summary>Bu mesafenin üzerindeki tahminler "Bilinmiyor" kabul edilir.</summary>
    public const double UnknownThreshold = 80;

    private LBPHFaceRecognizer? _model;
    private Dictionary<int, string> _labelNames = new();

    public bool IsTrained => _model != null;
    public int PersonCount => _labelNames.Count;

    /// <summary>Modeli verilen örneklerle (yeniden) eğitir.</summary>
    public void Train(TrainingData data)
    {
        if (data.SampleCount == 0)
        {
            throw new InvalidOperationException("Eğitim için en az bir yüz örneği gerekli.");
        }

        LBPHFaceRecognizer model = LBPHFaceRecognizer.Create();
        model.Train(data.Images, data.Labels);

        _model?.Dispose();
        _model = model;
        _labelNames = new Dictionary<int, string>(data.LabelNames);
    }

    /// <summary>
    /// Standart biçimdeki (100x100 gri) yüzün kime ait olduğunu tahmin eder.
    /// Model eğitilmemişse yalnızca "algılandı" sonucu döner.
    /// </summary>
    public FaceResult Recognize(Mat face, Rect bounds)
    {
        if (_model == null)
        {
            return FaceResult.DetectedOnly(bounds);
        }

        _model.Predict(face, out int label, out double distance);

        if (label < 0 || distance > UnknownThreshold || !_labelNames.TryGetValue(label, out string? name))
        {
            return FaceResult.Unknown(bounds, distance);
        }

        return FaceResult.Known(bounds, name, distance);
    }

    public void Dispose()
    {
        _model?.Dispose();
        _model = null;
    }
}
