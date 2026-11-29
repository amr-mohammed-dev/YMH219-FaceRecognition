using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace YMH219_FaceRecognition
{
    public partial class Form1 : Form
    {
        private VideoCapture _capture;
        private CascadeClassifier _faceCascade;
        private CancellationTokenSource _cts;
        private Mat _currentFrame;
        private Rect? _lastDetectedFace;

        private readonly string _cascadePath = "haarcascade_frontalface_default.xml";
        private readonly string _facesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Faces");
        private List<(string Label, Mat GrayFace)> _knownFaces = new List<(string, Mat)>();

        public Form1()
        {
            InitializeComponent();
            InitializeFaceDetector();
            LoadKnownFaces();
        }

        private void InitializeFaceDetector()
        {
            try
            {
                if (!File.Exists(_cascadePath))
                {
                    MessageBox.Show($"Model dosyası bulunamadı: {_cascadePath}\nLütfen dosyanın proje dizininde olduğundan emin olun.",
                        "Model Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    lblStatus.Text = "Durum: Model dosyası eksik!";
                    return;
                }

                _faceCascade = new CascadeClassifier(_cascadePath);
                if (!Directory.Exists(_facesDir))
                    Directory.CreateDirectory(_facesDir);

                lblStatus.Text = "Durum: Haar Cascade modeli başarıyla yüklendi.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Model yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadKnownFaces()
        {
            foreach (var item in _knownFaces)
                item.GrayFace.Dispose();
            _knownFaces.Clear();

            if (!Directory.Exists(_facesDir)) return;

            foreach (var file in Directory.GetFiles(_facesDir, "*.png"))
            {
                string fileName = Path.GetFileNameWithoutExtension(file);
                string label = fileName.Contains("_") ? fileName.Split('_')[0] : fileName;

                Mat img = Cv2.ImRead(file, ImreadModes.Grayscale);
                if (!img.Empty())
                {
                    Cv2.Resize(img, img, new OpenCvSharp.Size(100, 100));
                    Cv2.EqualizeHist(img, img);
                    _knownFaces.Add((label, img));
                }
            }
        }

        private void btnStartCam_Click(object sender, EventArgs e)
        {
            if (_faceCascade == null)
            {
                MessageBox.Show("Yüz algılama modeli yüklü değil!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _capture = new VideoCapture(0);
                if (!_capture.IsOpened())
                {
                    MessageBox.Show("Kameraya erişilemedi! Lütfen kamera bağlantısını kontrol edin.",
                        "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    lblStatus.Text = "Durum: Kamera bulunamadı.";
                    return;
                }

                btnStartCam.Enabled = false;
                btnStopCam.Enabled = true;
                btnSelectImage.Enabled = false;
                lblStatus.Text = "Durum: Kamera aktif, yüz algılama çalışıyor...";

                _cts = new CancellationTokenSource();
                Task.Run(() => CaptureLoop(_cts.Token));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kamera başlatılırken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CaptureLoop(CancellationToken token)
        {
            using (Mat frame = new Mat())
            {
                while (!token.IsCancellationRequested)
                {
                    if (_capture == null || !_capture.Read(frame) || frame.Empty())
                        continue;

                    ProcessAndDisplayFrame(frame);
                    Thread.Sleep(30);
                }
            }
        }

        private void btnStopCam_Click(object sender, EventArgs e)
        {
            StopCamera();
            lblStatus.Text = "Durum: Kamera durduruldu.";
        }

        private void StopCamera()
        {
            _cts?.Cancel();
            Thread.Sleep(100);
            _capture?.Release();
            _capture?.Dispose();
            _capture = null;

            btnStartCam.Enabled = true;
            btnStopCam.Enabled = false;
            btnSelectImage.Enabled = true;
        }

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            if (_faceCascade == null) return;

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                ofd.Title = "Yüz Algılama İçin Görüntü Seçin";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (Mat img = Cv2.ImRead(ofd.FileName))
                        {
                            if (img.Empty())
                            {
                                MessageBox.Show("Görüntü okunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            ProcessAndDisplayFrame(img);
                            lblStatus.Text = $"Durum: Dosyadan görüntü işlendi ({Path.GetFileName(ofd.FileName)}).";
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Görüntü işlenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ProcessAndDisplayFrame(Mat inputFrame)
        {
            _currentFrame?.Dispose();
            _currentFrame = inputFrame.Clone();

            using (Mat displayMat = inputFrame.Clone())
            using (Mat gray = new Mat())
            {
                Cv2.CvtColor(displayMat, gray, ColorConversionCodes.BGR2GRAY);
                Cv2.EqualizeHist(gray, gray);

                Rect[] faces = _faceCascade.DetectMultiScale(
                    image: gray,
                    scaleFactor: 1.1,
                    minNeighbors: 5,
                    flags: HaarDetectionTypes.ScaleImage,
                    minSize: new OpenCvSharp.Size(60, 60)
                );

                string statusText = "Tahmin: Yüz bulunamadı\nGüven Skoru: -";
                _lastDetectedFace = null;

                if (faces.Length > 0)
                {
                    _lastDetectedFace = faces[0];

                    foreach (var rect in faces)
                    {
                        using (Mat faceROI = new Mat(gray, rect))
                        {
                            var (label, confidence) = RecognizeFace(faceROI);
                            Scalar boxColor = label == "Bilinmeyen" ? Scalar.OrangeRed : Scalar.LimeGreen;

                            Cv2.Rectangle(displayMat, rect, boxColor, 3);
                            string tag = $"{label} (%{confidence:F1})";
                            Cv2.PutText(displayMat, tag, new OpenCvSharp.Point(rect.X, Math.Max(rect.Y - 10, 20)),
                                HersheyFonts.HersheySimplex, 0.7, boxColor, 2);

                            if (rect == faces[0])
                            {
                                statusText = $"Tahmin: {label}\nGüven Skoru: %{confidence:F1}";
                            }
                        }
                    }
                }

                Bitmap bmp = BitmapConverter.ToBitmap(displayMat);

                if (picBox.InvokeRequired)
                {
                    picBox.Invoke(new Action(() =>
                    {
                        var old = picBox.Image;
                        picBox.Image = bmp;
                        old?.Dispose();
                        lblResult.Text = statusText;
                    }));
                }
                else
                {
                    var old = picBox.Image;
                    picBox.Image = bmp;
                    old?.Dispose();
                    lblResult.Text = statusText;
                }
            }
        }

        private (string Label, double Confidence) RecognizeFace(Mat detectedGrayFace)
        {
            if (_knownFaces.Count == 0)
                return ("Tanımsız (Örnek Yok)", 0);

            using (Mat resized = new Mat())
            {
                Cv2.Resize(detectedGrayFace, resized, new OpenCvSharp.Size(100, 100));
                Cv2.EqualizeHist(resized, resized);

                double bestScore = -1;
                string bestLabel = "Bilinmeyen";

                foreach (var known in _knownFaces)
                {
                    using (Mat result = new Mat())
                    {
                        Cv2.MatchTemplate(resized, known.GrayFace, result, TemplateMatchModes.CCoeffNormed);
                        Cv2.MinMaxLoc(result, out _, out double maxVal);

                        if (maxVal > bestScore)
                        {
                            bestScore = maxVal;
                            bestLabel = known.Label;
                        }
                    }
                }

                double confidencePercent = Math.Max(0, Math.Min(100, bestScore * 100));
                if (confidencePercent < 55.0)
                    return ("Bilinmeyen", confidencePercent);

                return (bestLabel, confidencePercent);
            }
        }

        private void btnSaveFace_Click(object sender, EventArgs e)
        {
            string personName = txtPersonName.Text.Trim();
            if (string.IsNullOrEmpty(personName))
            {
                MessageBox.Show("Lütfen önce kişi adını / etiketini girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_currentFrame == null || _currentFrame.Empty() || !_lastDetectedFace.HasValue)
            {
                MessageBox.Show("Kaydedilecek algılanmış bir yüz bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (Mat faceCrop = new Mat(_currentFrame, _lastDetectedFace.Value))
                {
                    string fileName = $"{personName}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                    string savePath = Path.Combine(_facesDir, fileName);
                    Cv2.ImWrite(savePath, faceCrop);
                }

                LoadKnownFaces();
                txtPersonName.Clear();
                MessageBox.Show($"'{personName}' etiketiyle yüz örneği kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yüz kaydedilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopCamera();
        }
    }
}