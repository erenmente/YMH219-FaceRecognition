using OpenCvSharp;

namespace FaceRecognition.Models;

/// <summary>
/// Görüntüde bulunan bir yüz ve (varsa) tanıma sonucu.
/// </summary>
public class FaceResult
{
    public Rect Bounds { get; }
    public string Label { get; }

    /// <summary>
    /// LBPH mesafesi: küçük değer = daha benzer. Tanıma yapılmadıysa null.
    /// </summary>
    public double? Distance { get; }

    /// <summary>Yüz, eğitilmiş kişilerden birine yeterince benziyor mu?</summary>
    public bool IsKnown { get; }

    private FaceResult(Rect bounds, string label, double? distance, bool isKnown)
    {
        Bounds = bounds;
        Label = label;
        Distance = distance;
        IsKnown = isKnown;
    }

    /// <summary>Yalnızca algılandı, model eğitilmediği için tanıma yapılmadı.</summary>
    public static FaceResult DetectedOnly(Rect bounds) => new(bounds, "Yüz", null, false);

    public static FaceResult Known(Rect bounds, string label, double distance) => new(bounds, label, distance, true);

    public static FaceResult Unknown(Rect bounds, double distance) => new(bounds, "Bilinmiyor", distance, false);

    /// <summary>
    /// Mesafenin kullanıcıya gösterilen yaklaşık güven yüzdesi: 100 - mesafe (0 ile 100 arasına sınırlanır).
    /// </summary>
    public int ConfidencePercent => Distance is null ? 0 : (int)Math.Clamp(100 - Distance.Value, 0, 100);

    /// <summary>Görüntü üzerinde dikdörtgenin üstüne yazılan metin.</summary>
    public string DisplayText => Distance is null ? Label : $"{Label} (%{ConfidencePercent})";

    public int Area => Bounds.Width * Bounds.Height;
}
