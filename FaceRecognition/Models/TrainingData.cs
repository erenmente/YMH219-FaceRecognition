using OpenCvSharp;

namespace FaceRecognition.Models;

/// <summary>Veri setindeki bir kişi (etiket) ve örnek sayısı.</summary>
public record LabelInfo(string Name, int SampleCount)
{
    public override string ToString() => $"{Name} ({SampleCount} örnek)";
}

/// <summary>
/// Modeli eğitmek için diskten yüklenen veriler: yüz görüntüleri, her görüntünün sayısal etiketi
/// ve sayısal etiketlerin kişi adları. Mat nesneleri yerel bellek kullandığı için IDisposable'dır.
/// </summary>
public class TrainingData : IDisposable
{
    public List<Mat> Images { get; } = new();
    public List<int> Labels { get; } = new();
    public Dictionary<int, string> LabelNames { get; } = new();

    public int SampleCount => Images.Count;
    public int PersonCount => LabelNames.Count;

    public void Dispose()
    {
        foreach (Mat image in Images)
        {
            image.Dispose();
        }
        Images.Clear();
    }
}
