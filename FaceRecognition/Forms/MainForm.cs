using FaceRecognition.Models;
using FaceRecognition.Services;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace FaceRecognition.Forms;

/// <summary>
/// Ana pencere: kamera/görüntü kaynağını yönetir, yüzleri işaretler ve sonuçları gösterir.
/// Görüntü işleme Services klasöründeki sınıflardadır.
/// </summary>
public partial class MainForm : Form
{
    private readonly CameraService _camera = new();
    private readonly FaceDatasetService _dataset = new();
    private readonly FaceRecognizerService _recognizer = new();
    private FaceDetector? _detector;

    // Son işlenen kare ve içindeki yüzler (örnek eklerken kullanılır)
    private Mat? _lastFrame;
    private Rect[] _lastFaces = Array.Empty<Rect>();

    public MainForm()
    {
        InitializeComponent();
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        try
        {
            _detector = new FaceDetector(FaceDetector.DefaultCascadePath);
            tsslStatus.Text = "Hazır. Kamerayı başlatın veya bir görüntü seçin.";
        }
        catch (Exception ex) when (ex is FileNotFoundException or InvalidDataException)
        {
            ShowError($"{ex.Message}\n\nBeklenen konum:\n{FaceDetector.DefaultCascadePath}\n\n" +
                      "Projeyi yeniden derleyin veya Assets klasöründeki model dosyasını kontrol edin.");
            tsslStatus.Text = "Yüz algılama modeli yüklenemedi.";
        }
        catch (Exception ex) when (ex is TypeInitializationException or DllNotFoundException or BadImageFormatException)
        {
            // OpenCV'nin yerel (native) kütüphanesi yüklenemezse buraya düşer.
            ShowError("OpenCV kütüphanesi yüklenemedi. Uygulamanın x64 olarak derlendiğinden ve " +
                      $"Visual C++ Redistributable (x64) kurulu olduğundan emin olun.\n\nAyrıntı: {ex.Message}");
            tsslStatus.Text = "OpenCV yüklenemedi.";
        }

        RefreshDatasetInfo();

        // Daha önce eklenmiş örnekler varsa model açılışta otomatik eğitilir.
        if (_detector != null && _dataset.GetLabels().Count > 0)
        {
            TrainModel(showMessages: false);
        }

        UpdateButtons();
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        StopCamera();
        _camera.Dispose();
        _detector?.Dispose();
        _recognizer.Dispose();
        _lastFrame?.Dispose();
    }

    #region Kamera ve görüntü kaynağı

    private void btnStartCamera_Click(object? sender, EventArgs e)
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            _camera.Open();
            tmrCamera.Start();
            tsslStatus.Text = "Kamera çalışıyor.";
        }
        catch (InvalidOperationException ex)
        {
            ShowError(ex.Message);
            tsslStatus.Text = "Kamera açılamadı.";
        }
        finally
        {
            Cursor = Cursors.Default;
            UpdateButtons();
        }
    }

    private void btnStopCamera_Click(object? sender, EventArgs e)
    {
        StopCamera();
        tsslStatus.Text = "Kamera durduruldu.";
    }

    private void StopCamera()
    {
        tmrCamera.Stop();
        _camera.Close();
        UpdateButtons();
    }

    /// <summary>Timer her tetiklendiğinde kameradan bir kare okunur ve işlenir.</summary>
    private void tmrCamera_Tick(object? sender, EventArgs e)
    {
        Mat? frame = _camera.ReadFrame();
        if (frame == null)
        {
            StopCamera();
            ShowError("Kameradan görüntü alınamadı. Kamera bağlantısı kesilmiş olabilir.");
            return;
        }

        ProcessFrame(frame);
    }

    private void btnSelectImage_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Yüz içeren bir görüntü seçin",
            Filter = "Görüntü dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        StopCamera();

        try
        {
            // Cv2.ImRead Türkçe karakterli (Unicode) yollarda sorun çıkarabildiği için
            // dosya önce byte dizisi olarak okunur, sonra OpenCV ile çözülür.
            byte[] bytes = File.ReadAllBytes(dialog.FileName);
            Mat image = Cv2.ImDecode(bytes, ImreadModes.Color);

            if (image.Empty())
            {
                image.Dispose();
                ShowError("Görüntü okunamadı. Dosya bozuk veya desteklenmeyen bir biçimde olabilir.");
                return;
            }

            ProcessFrame(image);
            tsslStatus.Text = $"Görüntü: {Path.GetFileName(dialog.FileName)}";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowError($"Dosya açılamadı.\n\nAyrıntı: {ex.Message}");
        }
    }

    #endregion

    #region Görüntü işleme ve çizim

    /// <summary>
    /// Bir kareyi işler: yüzleri bulur, her yüzü tanımaya çalışır, sonucu çizip gösterir.
    /// Kare nesnesinin sahipliği bu metoda geçer (sonraki kareye kadar saklanır).
    /// </summary>
    private void ProcessFrame(Mat frame)
    {
        if (_detector == null)
        {
            frame.Dispose();
            return;
        }

        Rect[] faces = _detector.DetectFaces(frame);
        List<FaceResult> results = faces.Select(face => RecognizeFace(frame, face)).ToList();

        _lastFrame?.Dispose();
        _lastFrame = frame;
        _lastFaces = faces;

        Bitmap bitmap = frame.ToBitmap();
        DrawResults(bitmap, results);
        ShowBitmap(bitmap);
        UpdateResultLabels(results);
    }

    /// <summary>Yüzü standart biçime getirip eğitilmiş modelle tanımaya çalışır.</summary>
    private FaceResult RecognizeFace(Mat frame, Rect face)
    {
        if (!_recognizer.IsTrained)
        {
            return FaceResult.DetectedOnly(face);
        }

        using Mat standardFace = FaceDetector.ExtractFace(frame, face);
        return _recognizer.Recognize(standardFace, face);
    }

    /// <summary>
    /// Yüzleri dikdörtgenle işaretler ve etiketlerini yazar.
    /// (GDI+ ile çizilir; OpenCV'nin PutText metodu Türkçe karakterleri gösteremez.)
    /// </summary>
    private static void DrawResults(Bitmap bitmap, List<FaceResult> results)
    {
        using Graphics g = Graphics.FromImage(bitmap);
        using var font = new Font("Segoe UI", 12, FontStyle.Bold);

        foreach (FaceResult result in results)
        {
            Color color = result.IsKnown ? Color.LimeGreen : Color.Orange;
            var rect = new Rectangle(result.Bounds.X, result.Bounds.Y, result.Bounds.Width, result.Bounds.Height);

            using var pen = new Pen(color, 3);
            g.DrawRectangle(pen, rect);

            string text = result.DisplayText;
            SizeF textSize = g.MeasureString(text, font);
            float textY = Math.Max(0, rect.Y - textSize.Height);

            using var background = new SolidBrush(color);
            g.FillRectangle(background, rect.X, textY, textSize.Width, textSize.Height);
            g.DrawString(text, font, Brushes.Black, rect.X, textY);
        }
    }

    /// <summary>PictureBox'taki eski resmi bellekten silerek yenisini gösterir.</summary>
    private void ShowBitmap(Bitmap bitmap)
    {
        Image? oldImage = picView.Image;
        picView.Image = bitmap;
        oldImage?.Dispose();
    }

    private void UpdateResultLabels(List<FaceResult> results)
    {
        lblFaceCount.Text = $"Algılanan yüz: {results.Count}";

        if (results.Count == 0)
        {
            lblPrediction.Text = "Tahmin: -";
            lblPrediction.ForeColor = SystemColors.ControlText;
            lblConfidence.Text = "Güven skoru: -";
            return;
        }

        // Birden fazla yüz varsa en büyük (kameraya en yakın) yüzün sonucu gösterilir.
        FaceResult main = results.OrderByDescending(r => r.Area).First();

        lblPrediction.Text = $"Tahmin: {main.Label}";
        lblPrediction.ForeColor = main.IsKnown ? Color.Green : Color.DarkOrange;
        lblConfidence.Text = main.Distance is null
            ? "Güven skoru: - (model henüz eğitilmedi)"
            : $"Güven skoru: %{main.ConfidencePercent}  (LBPH mesafe: {main.Distance:0.0})";
    }

    #endregion

    #region Eğitim verisi

    /// <summary>
    /// Son karedeki (kamera veya seçilen resim) en büyük yüzü, yazılan etiketle veri setine ekler.
    /// </summary>
    private void btnAddSample_Click(object? sender, EventArgs e)
    {
        string label = txtLabel.Text.Trim();
        if (label.Length == 0)
        {
            ShowWarning("Önce kişi adını / etiketini yazın (ör. Eren).");
            txtLabel.Focus();
            return;
        }

        if (_lastFrame == null || _lastFaces.Length == 0)
        {
            ShowWarning("Görüntüde yüz algılanmadı. Kamerayı başlatıp yüzünüzün dikdörtgen içine alındığından emin olun.");
            return;
        }

        Rect largestFace = _lastFaces.OrderByDescending(r => r.Width * r.Height).First();

        try
        {
            using Mat face = FaceDetector.ExtractFace(_lastFrame, largestFace);
            _dataset.AddSample(label, face);
            RefreshDatasetInfo();

            int count = _dataset.GetLabels().FirstOrDefault(l => l.Name == label)?.SampleCount ?? 0;
            tsslStatus.Text = $"Örnek eklendi: {label} ({count} örnek). Farklı açılardan birkaç örnek daha ekleyin.";
        }
        catch (ArgumentException ex)
        {
            ShowWarning(ex.Message);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowError($"Örnek kaydedilemedi.\n\nAyrıntı: {ex.Message}");
        }
    }

    private void btnTrain_Click(object? sender, EventArgs e)
    {
        TrainModel(showMessages: true);
    }

    /// <summary>Veri setindeki tüm örneklerle LBPH modelini eğitir.</summary>
    private void TrainModel(bool showMessages)
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            using TrainingData data = _dataset.LoadTrainingData();

            if (data.SampleCount == 0)
            {
                if (showMessages)
                {
                    ShowWarning("Veri setinde örnek yok. Önce bir etiket yazıp \"Örnek Ekle\" ile yüz örnekleri ekleyin.");
                }
                return;
            }

            _recognizer.Train(data);
            tsslStatus.Text = $"Model eğitildi: {data.PersonCount} kişi, {data.SampleCount} örnek.";

            if (showMessages && data.PersonCount < 2)
            {
                ShowWarning("Model tek kişiyle eğitildi. Daha anlamlı bir tanıma için en az iki farklı kişi (etiket) " +
                            "ekleyin. Tek kişiyle de, bu kişiye benzemeyen yüzler \"Bilinmiyor\" olarak gösterilir.");
            }
        }
        catch (Exception ex) when (ex is OpenCVException or InvalidOperationException or IOException)
        {
            ShowError($"Model eğitilemedi.\n\nAyrıntı: {ex.Message}");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void lstLabels_SelectedIndexChanged(object? sender, EventArgs e)
    {
        // Listeden bir kişi seçilince adı etiket kutusuna yazılır (aynı kişiye örnek eklemek kolaylaşır).
        if (lstLabels.SelectedItem is LabelInfo info)
        {
            txtLabel.Text = info.Name;
        }
    }

    private void btnOpenFolder_Click(object? sender, EventArgs e)
    {
        try
        {
            System.Diagnostics.Process.Start("explorer.exe", _dataset.RootFolder);
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            ShowError($"Klasör açılamadı: {_dataset.RootFolder}\n\nAyrıntı: {ex.Message}");
        }
    }

    private void RefreshDatasetInfo()
    {
        List<LabelInfo> labels = _dataset.GetLabels();

        lstLabels.BeginUpdate();
        lstLabels.Items.Clear();
        foreach (LabelInfo label in labels)
        {
            lstLabels.Items.Add(label);
        }
        lstLabels.EndUpdate();

        lblDataset.Text = $"Veri seti: {labels.Count} kişi, {labels.Sum(l => l.SampleCount)} örnek";
    }

    #endregion

    private void UpdateButtons()
    {
        bool ready = _detector != null;
        bool cameraOn = _camera.IsOpen;

        btnStartCamera.Enabled = ready && !cameraOn;
        btnStopCamera.Enabled = cameraOn;
        btnSelectImage.Enabled = ready;
        btnAddSample.Enabled = ready;
        btnTrain.Enabled = ready;
    }

    private void ShowError(string message)
    {
        MessageBox.Show(message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void ShowWarning(string message)
    {
        MessageBox.Show(message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
