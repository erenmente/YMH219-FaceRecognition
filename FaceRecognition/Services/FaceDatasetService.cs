using FaceRecognition.Models;
using OpenCvSharp;

namespace FaceRecognition.Services;

/// <summary>
/// Yüz örneklerini yerel klasörde saklar. Her kişi için ayrı bir alt klasör vardır:
/// %LOCALAPPDATA%\YMH219-FaceRecognition\faces\Eren\20261130_171512_123.png
/// </summary>
public class FaceDatasetService
{
    public string RootFolder { get; }

    public FaceDatasetService()
    {
        RootFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "YMH219-FaceRecognition", "faces");
        Directory.CreateDirectory(RootFolder);
    }

    /// <summary>
    /// Standart biçimdeki (100x100 gri) yüzü ilgili kişinin klasörüne PNG olarak kaydeder.
    /// </summary>
    /// <returns>Kaydedilen dosyanın yolu.</returns>
    public string AddSample(string label, Mat face)
    {
        string safeLabel = CleanLabel(label);
        if (safeLabel.Length == 0)
        {
            throw new ArgumentException("Geçerli bir kişi adı / etiket girin.", nameof(label));
        }

        string folder = Path.Combine(RootFolder, safeLabel);
        Directory.CreateDirectory(folder);

        string filePath = Path.Combine(folder, $"{DateTime.Now:yyyyMMdd_HHmmss_fff}.png");

        // Cv2.ImWrite Türkçe karakterli yollarda sorun çıkarabildiği için önce belleğe kodlanır.
        Cv2.ImEncode(".png", face, out byte[] bytes);
        File.WriteAllBytes(filePath, bytes);

        return filePath;
    }

    /// <summary>Veri setindeki kişileri ve örnek sayılarını döndürür.</summary>
    public List<LabelInfo> GetLabels()
    {
        return Directory.GetDirectories(RootFolder)
            .Select(dir => new LabelInfo(Path.GetFileName(dir), Directory.GetFiles(dir, "*.png").Length))
            .Where(info => info.SampleCount > 0)
            .OrderBy(info => info.Name)
            .ToList();
    }

    /// <summary>
    /// Tüm örnekleri diskten okuyup eğitim verisi hâline getirir.
    /// Her kişiye 0'dan başlayan bir sayı (etiket) verilir; çünkü LBPH sayısal etiket kullanır.
    /// </summary>
    public TrainingData LoadTrainingData()
    {
        var data = new TrainingData();
        int labelId = 0;

        foreach (LabelInfo person in GetLabels())
        {
            string folder = Path.Combine(RootFolder, person.Name);
            bool added = false;

            foreach (string file in Directory.GetFiles(folder, "*.png"))
            {
                Mat image = Cv2.ImDecode(File.ReadAllBytes(file), ImreadModes.Grayscale);
                if (image.Empty())
                {
                    image.Dispose();   // bozuk dosya atlanır
                    continue;
                }

                if (image.Width != FaceDetector.FaceSize || image.Height != FaceDetector.FaceSize)
                {
                    Cv2.Resize(image, image, new OpenCvSharp.Size(FaceDetector.FaceSize, FaceDetector.FaceSize));
                }

                data.Images.Add(image);
                data.Labels.Add(labelId);
                added = true;
            }

            if (added)
            {
                data.LabelNames[labelId] = person.Name;
                labelId++;
            }
        }

        return data;
    }

    /// <summary>Klasör adı olarak kullanılamayacak karakterleri temizler.</summary>
    private static string CleanLabel(string label)
    {
        char[] invalid = Path.GetInvalidFileNameChars();
        return new string(label.Trim().Where(c => !invalid.Contains(c)).ToArray()).Trim();
    }
}
