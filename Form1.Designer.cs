namespace YMH219_FaceRecognition
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox picBox;
        private System.Windows.Forms.Button btnStartCam;
        private System.Windows.Forms.Button btnStopCam;
        private System.Windows.Forms.Button btnSelectImage;
        private System.Windows.Forms.Button btnSaveFace;
        private System.Windows.Forms.TextBox txtPersonName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.GroupBox grpTrain;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.picBox = new System.Windows.Forms.PictureBox();
            this.btnStartCam = new System.Windows.Forms.Button();
            this.btnStopCam = new System.Windows.Forms.Button();
            this.btnSelectImage = new System.Windows.Forms.Button();
            this.btnSaveFace = new System.Windows.Forms.Button();
            this.txtPersonName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.grpTrain = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.picBox)).BeginInit();
            this.grpTrain.SuspendLayout();
            this.SuspendLayout();

            // picBox
            this.picBox.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.picBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picBox.Location = new System.Drawing.Point(20, 20);
            this.picBox.Name = "picBox";
            this.picBox.Size = new System.Drawing.Size(640, 480);
            this.picBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBox.TabIndex = 0;
            this.picBox.TabStop = false;

            // btnStartCam
            this.btnStartCam.BackColor = System.Drawing.Color.SeaGreen;
            this.btnStartCam.ForeColor = System.Drawing.Color.White;
            this.btnStartCam.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnStartCam.Location = new System.Drawing.Point(680, 20);
            this.btnStartCam.Name = "btnStartCam";
            this.btnStartCam.Size = new System.Drawing.Size(220, 45);
            this.btnStartCam.Text = "Kamerayı Başlat";
            this.btnStartCam.UseVisualStyleBackColor = false;
            this.btnStartCam.Click += new System.EventHandler(this.btnStartCam_Click);

            // btnStopCam
            this.btnStopCam.BackColor = System.Drawing.Color.IndianRed;
            this.btnStopCam.ForeColor = System.Drawing.Color.White;
            this.btnStopCam.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnStopCam.Location = new System.Drawing.Point(680, 75);
            this.btnStopCam.Name = "btnStopCam";
            this.btnStopCam.Size = new System.Drawing.Size(220, 45);
            this.btnStopCam.Text = "Kamerayı Durdur";
            this.btnStopCam.Enabled = false;
            this.btnStopCam.UseVisualStyleBackColor = false;
            this.btnStopCam.Click += new System.EventHandler(this.btnStopCam_Click);

            // btnSelectImage
            this.btnSelectImage.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSelectImage.ForeColor = System.Drawing.Color.White;
            this.btnSelectImage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSelectImage.Location = new System.Drawing.Point(680, 130);
            this.btnSelectImage.Name = "btnSelectImage";
            this.btnSelectImage.Size = new System.Drawing.Size(220, 45);
            this.btnSelectImage.Text = "Görüntü Seç (Dosyadan)";
            this.btnSelectImage.UseVisualStyleBackColor = false;
            this.btnSelectImage.Click += new System.EventHandler(this.btnSelectImage_Click);

            // grpTrain
            this.grpTrain.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpTrain.Location = new System.Drawing.Point(680, 195);
            this.grpTrain.Name = "grpTrain";
            this.grpTrain.Size = new System.Drawing.Size(220, 145);
            this.grpTrain.TabStop = false;
            this.grpTrain.Text = "Yerel Örnek Ekle (Eğitim)";

            // lblName
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblName.Location = new System.Drawing.Point(12, 30);
            this.lblName.Text = "Kişi Adı / Etiket:";

            // txtPersonName
            this.txtPersonName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPersonName.Location = new System.Drawing.Point(15, 52);
            this.txtPersonName.Size = new System.Drawing.Size(190, 25);

            // btnSaveFace
            this.btnSaveFace.BackColor = System.Drawing.Color.DarkOrange;
            this.btnSaveFace.ForeColor = System.Drawing.Color.White;
            this.btnSaveFace.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSaveFace.Location = new System.Drawing.Point(15, 90);
            this.btnSaveFace.Size = new System.Drawing.Size(190, 40);
            this.btnSaveFace.Text = "Algılanan Yüzü Kaydet";
            this.btnSaveFace.UseVisualStyleBackColor = false;
            this.btnSaveFace.Click += new System.EventHandler(this.btnSaveFace_Click);

            this.grpTrain.Controls.Add(this.lblName);
            this.grpTrain.Controls.Add(this.txtPersonName);
            this.grpTrain.Controls.Add(this.btnSaveFace);

            // lblResult
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblResult.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblResult.Location = new System.Drawing.Point(680, 360);
            this.lblResult.Size = new System.Drawing.Size(220, 75);
            this.lblResult.Text = "Tahmin: Bekleniyor...\nGüven Skoru: -";

            // lblStatus
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatus.Location = new System.Drawing.Point(20, 510);
            this.lblStatus.Size = new System.Drawing.Size(880, 25);
            this.lblStatus.Text = "Durum: Hazır.";

            // Form1
            this.ClientSize = new System.Drawing.Size(920, 545);
            this.Controls.Add(this.picBox);
            this.Controls.Add(this.btnStartCam);
            this.Controls.Add(this.btnStopCam);
            this.Controls.Add(this.btnSelectImage);
            this.Controls.Add(this.grpTrain);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.lblStatus);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH 219 - OpenCV ile Yüz Algılama ve Tanıma";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.picBox)).EndInit();
            this.grpTrain.ResumeLayout(false);
            this.grpTrain.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}