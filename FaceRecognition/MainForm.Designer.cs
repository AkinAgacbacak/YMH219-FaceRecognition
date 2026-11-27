namespace FaceRecognition;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        picView = new PictureBox();
        btnStartCamera = new Button();
        btnStopCamera = new Button();
        btnOpenImage = new Button();
        lblCamera = new Label();
        lblStatus = new Label();
        grpResults = new GroupBox();
        lstResults = new ListBox();
        chkSaveFaces = new CheckBox();
        grpTrain = new GroupBox();
        lblLabel = new Label();
        txtLabel = new TextBox();
        btnAddSample = new Button();
        lstLabels = new ListBox();
        btnDeleteLabel = new Button();
        btnTrain = new Button();
        lblModel = new Label();
        ((System.ComponentModel.ISupportInitialize)picView).BeginInit();
        grpResults.SuspendLayout();
        grpTrain.SuspendLayout();
        SuspendLayout();
        //
        // picView
        //
        picView.BackColor = Color.FromArgb(30, 30, 30);
        picView.BorderStyle = BorderStyle.FixedSingle;
        picView.Location = new Point(12, 12);
        picView.Size = new Size(640, 480);
        picView.SizeMode = PictureBoxSizeMode.Zoom;
        //
        // btnStartCamera
        //
        btnStartCamera.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnStartCamera.Location = new Point(12, 502);
        btnStartCamera.Size = new Size(150, 40);
        btnStartCamera.Text = "Kamera Başlat";
        btnStartCamera.UseVisualStyleBackColor = true;
        btnStartCamera.Click += BtnStartCamera_Click;
        //
        // btnStopCamera
        //
        btnStopCamera.Font = new Font("Segoe UI", 10F);
        btnStopCamera.Location = new Point(170, 502);
        btnStopCamera.Size = new Size(150, 40);
        btnStopCamera.Text = "Kamera Durdur";
        btnStopCamera.UseVisualStyleBackColor = true;
        btnStopCamera.Click += BtnStopCamera_Click;
        //
        // btnOpenImage
        //
        btnOpenImage.Font = new Font("Segoe UI", 10F);
        btnOpenImage.Location = new Point(328, 502);
        btnOpenImage.Size = new Size(150, 40);
        btnOpenImage.Text = "Görüntü Seç...";
        btnOpenImage.UseVisualStyleBackColor = true;
        btnOpenImage.Click += BtnOpenImage_Click;
        //
        // lblCamera
        //
        lblCamera.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCamera.ForeColor = Color.Gray;
        lblCamera.Location = new Point(490, 510);
        lblCamera.Size = new Size(162, 24);
        lblCamera.Text = "● Kamera kapalı";
        lblCamera.TextAlign = ContentAlignment.MiddleRight;
        //
        // lblStatus
        //
        lblStatus.ForeColor = Color.DimGray;
        lblStatus.Location = new Point(12, 550);
        lblStatus.Size = new Size(640, 24);
        lblStatus.Text = "Kamerayı başlatın veya bir görüntü seçin.";
        //
        // grpResults
        //
        grpResults.Controls.Add(lstResults);
        grpResults.Controls.Add(chkSaveFaces);
        grpResults.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpResults.Location = new Point(666, 8);
        grpResults.Size = new Size(322, 200);
        grpResults.Text = "Algılama / Tanıma Sonucu";
        //
        // lstResults
        //
        lstResults.Font = new Font("Segoe UI", 9.5F);
        lstResults.HorizontalScrollbar = true;
        lstResults.IntegralHeight = false;
        lstResults.Location = new Point(12, 28);
        lstResults.Size = new Size(298, 130);
        //
        // chkSaveFaces
        //
        chkSaveFaces.Font = new Font("Segoe UI", 9F);
        chkSaveFaces.Location = new Point(12, 164);
        chkSaveFaces.Size = new Size(298, 26);
        chkSaveFaces.Text = "Algılanan yüzleri klasöre kaydet";
        //
        // grpTrain
        //
        grpTrain.Controls.Add(lblLabel);
        grpTrain.Controls.Add(txtLabel);
        grpTrain.Controls.Add(btnAddSample);
        grpTrain.Controls.Add(lstLabels);
        grpTrain.Controls.Add(btnDeleteLabel);
        grpTrain.Controls.Add(btnTrain);
        grpTrain.Controls.Add(lblModel);
        grpTrain.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpTrain.Location = new Point(666, 216);
        grpTrain.Size = new Size(322, 360);
        grpTrain.Text = "Örnek Ekle / Eğitim";
        //
        // lblLabel
        //
        lblLabel.Font = new Font("Segoe UI", 9.5F);
        lblLabel.Location = new Point(12, 32);
        lblLabel.Size = new Size(110, 24);
        lblLabel.Text = "Etiket (kişi):";
        //
        // txtLabel
        //
        txtLabel.Font = new Font("Segoe UI", 10F);
        txtLabel.Location = new Point(122, 28);
        txtLabel.Size = new Size(188, 30);
        //
        // btnAddSample
        //
        btnAddSample.Font = new Font("Segoe UI", 9.5F);
        btnAddSample.Location = new Point(12, 66);
        btnAddSample.Size = new Size(298, 36);
        btnAddSample.Text = "Görüntüdeki yüzü örnek olarak ekle";
        btnAddSample.UseVisualStyleBackColor = true;
        btnAddSample.Click += BtnAddSample_Click;
        //
        // lstLabels
        //
        lstLabels.Font = new Font("Segoe UI", 9.5F);
        lstLabels.IntegralHeight = false;
        lstLabels.Location = new Point(12, 110);
        lstLabels.Size = new Size(298, 110);
        //
        // btnDeleteLabel
        //
        btnDeleteLabel.Font = new Font("Segoe UI", 9.5F);
        btnDeleteLabel.Location = new Point(12, 226);
        btnDeleteLabel.Size = new Size(120, 34);
        btnDeleteLabel.Text = "Etiketi Sil";
        btnDeleteLabel.UseVisualStyleBackColor = true;
        btnDeleteLabel.Click += BtnDeleteLabel_Click;
        //
        // btnTrain
        //
        btnTrain.BackColor = Color.FromArgb(220, 240, 220);
        btnTrain.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnTrain.Location = new Point(140, 226);
        btnTrain.Size = new Size(170, 34);
        btnTrain.Text = "Modeli Eğit";
        btnTrain.UseVisualStyleBackColor = false;
        btnTrain.Click += BtnTrain_Click;
        //
        // lblModel
        //
        lblModel.Font = new Font("Segoe UI", 9F);
        lblModel.ForeColor = Color.DimGray;
        lblModel.Location = new Point(12, 270);
        lblModel.Size = new Size(298, 80);
        lblModel.Text = "Model durumu";
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1000, 585);
        Controls.Add(picView);
        Controls.Add(btnStartCamera);
        Controls.Add(btnStopCamera);
        Controls.Add(btnOpenImage);
        Controls.Add(lblCamera);
        Controls.Add(lblStatus);
        Controls.Add(grpResults);
        Controls.Add(grpTrain);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - OpenCV Yüz Algılama ve Tanıma";
        FormClosing += MainForm_FormClosing;
        ((System.ComponentModel.ISupportInitialize)picView).EndInit();
        grpResults.ResumeLayout(false);
        grpTrain.ResumeLayout(false);
        grpTrain.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private PictureBox picView;
    private Button btnStartCamera;
    private Button btnStopCamera;
    private Button btnOpenImage;
    private Label lblCamera;
    private Label lblStatus;
    private GroupBox grpResults;
    private ListBox lstResults;
    private CheckBox chkSaveFaces;
    private GroupBox grpTrain;
    private Label lblLabel;
    private TextBox txtLabel;
    private Button btnAddSample;
    private ListBox lstLabels;
    private Button btnDeleteLabel;
    private Button btnTrain;
    private Label lblModel;
}
