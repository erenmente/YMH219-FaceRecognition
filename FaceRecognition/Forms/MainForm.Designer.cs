namespace FaceRecognition.Forms;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.picView = new System.Windows.Forms.PictureBox();
        this.grpSource = new System.Windows.Forms.GroupBox();
        this.btnStartCamera = new System.Windows.Forms.Button();
        this.btnStopCamera = new System.Windows.Forms.Button();
        this.btnSelectImage = new System.Windows.Forms.Button();
        this.grpResult = new System.Windows.Forms.GroupBox();
        this.lblFaceCount = new System.Windows.Forms.Label();
        this.lblPrediction = new System.Windows.Forms.Label();
        this.lblConfidence = new System.Windows.Forms.Label();
        this.grpTraining = new System.Windows.Forms.GroupBox();
        this.lblLabel = new System.Windows.Forms.Label();
        this.txtLabel = new System.Windows.Forms.TextBox();
        this.btnAddSample = new System.Windows.Forms.Button();
        this.btnTrain = new System.Windows.Forms.Button();
        this.lblDataset = new System.Windows.Forms.Label();
        this.lstLabels = new System.Windows.Forms.ListBox();
        this.btnOpenFolder = new System.Windows.Forms.Button();
        this.lblInfo = new System.Windows.Forms.Label();
        this.statusStrip = new System.Windows.Forms.StatusStrip();
        this.tsslStatus = new System.Windows.Forms.ToolStripStatusLabel();
        this.tmrCamera = new System.Windows.Forms.Timer(this.components);
        ((System.ComponentModel.ISupportInitialize)(this.picView)).BeginInit();
        this.grpSource.SuspendLayout();
        this.grpResult.SuspendLayout();
        this.grpTraining.SuspendLayout();
        this.statusStrip.SuspendLayout();
        this.SuspendLayout();
        //
        // picView
        //
        this.picView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
        | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.picView.BackColor = System.Drawing.Color.Black;
        this.picView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.picView.Location = new System.Drawing.Point(12, 12);
        this.picView.Name = "picView";
        this.picView.Size = new System.Drawing.Size(640, 480);
        this.picView.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picView.TabIndex = 0;
        this.picView.TabStop = false;
        //
        // grpSource
        //
        this.grpSource.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.grpSource.Controls.Add(this.btnStartCamera);
        this.grpSource.Controls.Add(this.btnStopCamera);
        this.grpSource.Controls.Add(this.btnSelectImage);
        this.grpSource.Location = new System.Drawing.Point(664, 12);
        this.grpSource.Name = "grpSource";
        this.grpSource.Size = new System.Drawing.Size(324, 104);
        this.grpSource.TabIndex = 1;
        this.grpSource.TabStop = false;
        this.grpSource.Text = "Görüntü Kaynağı";
        //
        // btnStartCamera
        //
        this.btnStartCamera.Location = new System.Drawing.Point(12, 24);
        this.btnStartCamera.Name = "btnStartCamera";
        this.btnStartCamera.Size = new System.Drawing.Size(148, 32);
        this.btnStartCamera.TabIndex = 0;
        this.btnStartCamera.Text = "▶ Kamerayı Başlat";
        this.btnStartCamera.UseVisualStyleBackColor = true;
        this.btnStartCamera.Click += new System.EventHandler(this.btnStartCamera_Click);
        //
        // btnStopCamera
        //
        this.btnStopCamera.Location = new System.Drawing.Point(164, 24);
        this.btnStopCamera.Name = "btnStopCamera";
        this.btnStopCamera.Size = new System.Drawing.Size(148, 32);
        this.btnStopCamera.TabIndex = 1;
        this.btnStopCamera.Text = "■ Kamerayı Durdur";
        this.btnStopCamera.UseVisualStyleBackColor = true;
        this.btnStopCamera.Click += new System.EventHandler(this.btnStopCamera_Click);
        //
        // btnSelectImage
        //
        this.btnSelectImage.Location = new System.Drawing.Point(12, 62);
        this.btnSelectImage.Name = "btnSelectImage";
        this.btnSelectImage.Size = new System.Drawing.Size(300, 30);
        this.btnSelectImage.TabIndex = 2;
        this.btnSelectImage.Text = "Görüntü Seç...";
        this.btnSelectImage.UseVisualStyleBackColor = true;
        this.btnSelectImage.Click += new System.EventHandler(this.btnSelectImage_Click);
        //
        // grpResult
        //
        this.grpResult.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.grpResult.Controls.Add(this.lblFaceCount);
        this.grpResult.Controls.Add(this.lblPrediction);
        this.grpResult.Controls.Add(this.lblConfidence);
        this.grpResult.Location = new System.Drawing.Point(664, 124);
        this.grpResult.Name = "grpResult";
        this.grpResult.Size = new System.Drawing.Size(324, 120);
        this.grpResult.TabIndex = 2;
        this.grpResult.TabStop = false;
        this.grpResult.Text = "Sonuç";
        //
        // lblFaceCount
        //
        this.lblFaceCount.AutoSize = true;
        this.lblFaceCount.Location = new System.Drawing.Point(12, 26);
        this.lblFaceCount.Name = "lblFaceCount";
        this.lblFaceCount.Size = new System.Drawing.Size(100, 15);
        this.lblFaceCount.TabIndex = 0;
        this.lblFaceCount.Text = "Algılanan yüz: 0";
        //
        // lblPrediction
        //
        this.lblPrediction.AutoSize = true;
        this.lblPrediction.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.lblPrediction.Location = new System.Drawing.Point(12, 50);
        this.lblPrediction.Name = "lblPrediction";
        this.lblPrediction.Size = new System.Drawing.Size(80, 21);
        this.lblPrediction.TabIndex = 1;
        this.lblPrediction.Text = "Tahmin: -";
        //
        // lblConfidence
        //
        this.lblConfidence.AutoSize = true;
        this.lblConfidence.Location = new System.Drawing.Point(12, 84);
        this.lblConfidence.Name = "lblConfidence";
        this.lblConfidence.Size = new System.Drawing.Size(90, 15);
        this.lblConfidence.TabIndex = 2;
        this.lblConfidence.Text = "Güven skoru: -";
        //
        // grpTraining
        //
        this.grpTraining.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.grpTraining.Controls.Add(this.lblLabel);
        this.grpTraining.Controls.Add(this.txtLabel);
        this.grpTraining.Controls.Add(this.btnAddSample);
        this.grpTraining.Controls.Add(this.btnTrain);
        this.grpTraining.Controls.Add(this.lblDataset);
        this.grpTraining.Controls.Add(this.lstLabels);
        this.grpTraining.Controls.Add(this.btnOpenFolder);
        this.grpTraining.Location = new System.Drawing.Point(664, 252);
        this.grpTraining.Name = "grpTraining";
        this.grpTraining.Size = new System.Drawing.Size(324, 330);
        this.grpTraining.TabIndex = 3;
        this.grpTraining.TabStop = false;
        this.grpTraining.Text = "Eğitim Verisi";
        //
        // lblLabel
        //
        this.lblLabel.AutoSize = true;
        this.lblLabel.Location = new System.Drawing.Point(12, 28);
        this.lblLabel.Name = "lblLabel";
        this.lblLabel.Size = new System.Drawing.Size(100, 15);
        this.lblLabel.TabIndex = 0;
        this.lblLabel.Text = "Kişi adı / etiket:";
        //
        // txtLabel
        //
        this.txtLabel.Location = new System.Drawing.Point(12, 48);
        this.txtLabel.MaxLength = 30;
        this.txtLabel.Name = "txtLabel";
        this.txtLabel.PlaceholderText = "ör. Eren";
        this.txtLabel.Size = new System.Drawing.Size(300, 23);
        this.txtLabel.TabIndex = 1;
        //
        // btnAddSample
        //
        this.btnAddSample.Location = new System.Drawing.Point(12, 78);
        this.btnAddSample.Name = "btnAddSample";
        this.btnAddSample.Size = new System.Drawing.Size(300, 32);
        this.btnAddSample.TabIndex = 2;
        this.btnAddSample.Text = "Örnek Ekle (görüntüdeki yüz)";
        this.btnAddSample.UseVisualStyleBackColor = true;
        this.btnAddSample.Click += new System.EventHandler(this.btnAddSample_Click);
        //
        // btnTrain
        //
        this.btnTrain.Location = new System.Drawing.Point(12, 116);
        this.btnTrain.Name = "btnTrain";
        this.btnTrain.Size = new System.Drawing.Size(300, 32);
        this.btnTrain.TabIndex = 3;
        this.btnTrain.Text = "Modeli Eğit";
        this.btnTrain.UseVisualStyleBackColor = true;
        this.btnTrain.Click += new System.EventHandler(this.btnTrain_Click);
        //
        // lblDataset
        //
        this.lblDataset.AutoSize = true;
        this.lblDataset.Location = new System.Drawing.Point(12, 156);
        this.lblDataset.Name = "lblDataset";
        this.lblDataset.Size = new System.Drawing.Size(150, 15);
        this.lblDataset.TabIndex = 4;
        this.lblDataset.Text = "Veri seti: 0 kişi, 0 örnek";
        //
        // lstLabels
        //
        this.lstLabels.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
        | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.lstLabels.FormattingEnabled = true;
        this.lstLabels.IntegralHeight = false;
        this.lstLabels.ItemHeight = 15;
        this.lstLabels.Location = new System.Drawing.Point(12, 178);
        this.lstLabels.Name = "lstLabels";
        this.lstLabels.Size = new System.Drawing.Size(300, 104);
        this.lstLabels.TabIndex = 5;
        this.lstLabels.SelectedIndexChanged += new System.EventHandler(this.lstLabels_SelectedIndexChanged);
        //
        // btnOpenFolder
        //
        this.btnOpenFolder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.btnOpenFolder.Location = new System.Drawing.Point(12, 288);
        this.btnOpenFolder.Name = "btnOpenFolder";
        this.btnOpenFolder.Size = new System.Drawing.Size(300, 30);
        this.btnOpenFolder.TabIndex = 6;
        this.btnOpenFolder.Text = "Veri Klasörünü Aç";
        this.btnOpenFolder.UseVisualStyleBackColor = true;
        this.btnOpenFolder.Click += new System.EventHandler(this.btnOpenFolder_Click);
        //
        // lblInfo
        //
        this.lblInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.lblInfo.AutoSize = true;
        this.lblInfo.ForeColor = System.Drawing.SystemColors.GrayText;
        this.lblInfo.Location = new System.Drawing.Point(12, 502);
        this.lblInfo.Name = "lblInfo";
        this.lblInfo.Size = new System.Drawing.Size(560, 15);
        this.lblInfo.TabIndex = 4;
        this.lblInfo.Text = "Bilgi: Yalnızca gönüllü kişilerin yerel örnekleriyle kullanın. Görüntüler bu bilgisayardan dışarı gönderilmez.";
        //
        // statusStrip
        //
        this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.tsslStatus});
        this.statusStrip.Location = new System.Drawing.Point(0, 598);
        this.statusStrip.Name = "statusStrip";
        this.statusStrip.Size = new System.Drawing.Size(1000, 22);
        this.statusStrip.TabIndex = 5;
        //
        // tsslStatus
        //
        this.tsslStatus.Name = "tsslStatus";
        this.tsslStatus.Size = new System.Drawing.Size(36, 17);
        this.tsslStatus.Text = "Hazır";
        //
        // tmrCamera
        //
        this.tmrCamera.Interval = 50;
        this.tmrCamera.Tick += new System.EventHandler(this.tmrCamera_Tick);
        //
        // MainForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1000, 620);
        this.Controls.Add(this.picView);
        this.Controls.Add(this.grpSource);
        this.Controls.Add(this.grpResult);
        this.Controls.Add(this.grpTraining);
        this.Controls.Add(this.lblInfo);
        this.Controls.Add(this.statusStrip);
        this.MinimumSize = new System.Drawing.Size(900, 600);
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "OpenCV ile Yüz Algılama ve Tanıma - YMH219";
        this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
        this.Load += new System.EventHandler(this.MainForm_Load);
        ((System.ComponentModel.ISupportInitialize)(this.picView)).EndInit();
        this.grpSource.ResumeLayout(false);
        this.grpResult.ResumeLayout(false);
        this.grpResult.PerformLayout();
        this.grpTraining.ResumeLayout(false);
        this.grpTraining.PerformLayout();
        this.statusStrip.ResumeLayout(false);
        this.statusStrip.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.PictureBox picView;
    private System.Windows.Forms.GroupBox grpSource;
    private System.Windows.Forms.Button btnStartCamera;
    private System.Windows.Forms.Button btnStopCamera;
    private System.Windows.Forms.Button btnSelectImage;
    private System.Windows.Forms.GroupBox grpResult;
    private System.Windows.Forms.Label lblFaceCount;
    private System.Windows.Forms.Label lblPrediction;
    private System.Windows.Forms.Label lblConfidence;
    private System.Windows.Forms.GroupBox grpTraining;
    private System.Windows.Forms.Label lblLabel;
    private System.Windows.Forms.TextBox txtLabel;
    private System.Windows.Forms.Button btnAddSample;
    private System.Windows.Forms.Button btnTrain;
    private System.Windows.Forms.Label lblDataset;
    private System.Windows.Forms.ListBox lstLabels;
    private System.Windows.Forms.Button btnOpenFolder;
    private System.Windows.Forms.Label lblInfo;
    private System.Windows.Forms.StatusStrip statusStrip;
    private System.Windows.Forms.ToolStripStatusLabel tsslStatus;
    private System.Windows.Forms.Timer tmrCamera;
}
