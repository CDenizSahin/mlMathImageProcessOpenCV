using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Data;
using System.Text.RegularExpressions;
using Emgu.CV;
using Emgu.CV.Structure;
using Emgu.CV.CvEnum;
using Emgu.CV.Util;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using Tesseract;

namespace MathExpressionRecognizer.App
{
    public partial class Form1 : Form
    {
        private string currentImagePath = string.Empty;
        private Image? originalImage = null;

        public Form1()
        {
            InitializeComponent();
            InitializeApp();
        }

        private void InitializeApp()
        {
            // Set up any initial configurations
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            btnRecognize.Enabled = false;
            
            // Check for OpenCV dlls
            try
            {
                // Check if OpenCV is available
                var versionInfo = CvInvoke.BuildInformation;
                txtResult.Text = $"OpenCV yüklemesi başarılı.\n{versionInfo}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"OpenCV yüklenirken hata oluştu: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            try
            {
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    currentImagePath = openFileDialog1.FileName;
                    
                    // Load and display the selected image
                    using (var image = Image.FromFile(currentImagePath))
                    {
                        originalImage = new Bitmap(image);
                        pictureBoxInput.Image = new Bitmap(originalImage);
                    }
                    
                    txtResult.Text = "Resim yüklendi. İşlemler menüsünden işlem seçebilirsiniz.";
                    btnRecognize.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Resim yüklenirken hata oluştu: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRecognize_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentImagePath) || !File.Exists(currentImagePath))
            {
                MessageBox.Show("Lütfen önce geçerli bir resim yükleyin.", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                txtResult.Text = "İşleniyor, lütfen bekleyin...";
                Application.DoEvents();

                // Use Tesseract OCR to recognize text (you'll need to install Tesseract)
                string recognizedText = RecognizeText(currentImagePath);
                
                // Process the recognized text as a mathematical expression
                string result = ProcessMathematicalExpression(recognizedText);
                
                // Display the result
                txtResult.Text = $"Tanınan İfade: {recognizedText}\n\nSonuç: {result}";
            }
            catch (Exception ex)
            {
                txtResult.Text = $"İşlem sırasında bir hata oluştu:\n{ex.Message}";
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private string RecognizeText(string imagePath)
        {
            try
            {
                string? tessdataPath = FindTessdataPath();
                if (tessdataPath == null)
                {
                    return "OCR için tessdata klasörü bulunamadı. Lütfen exe yanında 'tessdata/eng.traineddata' bulundurun.";
                }

                using var mat = CvInvoke.Imread(imagePath, ImreadModes.Grayscale);
                if (mat.IsEmpty)
                    throw new Exception("Görüntü okunamadı.");

                using var bmp = mat.ToBitmap();
                using var ms = new MemoryStream();
                bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
                ms.Position = 0;

                using var engine = new TesseractEngine(tessdataPath, "eng", EngineMode.Default);
                using var pix = Pix.LoadFromMemory(ms.ToArray());
                using var page = engine.Process(pix);
                var text = page.GetText()?.Replace("\r", " ").Replace("\n", " ").Trim();
                return text ?? string.Empty;
            }
            catch (Exception ex)
            {
                throw new Exception($"Metin tanıma işlemi başarısız oldu: {ex.Message}");
            }
        }

        private string ProcessMathematicalExpression(string expression)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(expression))
                    return "Tanınan ifade bulunamadı.";

                // OCR çıktısından matematiksel parçayı çek
                var match = Regex.Match(expression, @"[0-9+\-*/().]+");
                var cleaned = match.Success ? match.Value : Regex.Replace(expression, @"[^0-9+\-*/().]", "");
                if (string.IsNullOrWhiteSpace(cleaned))
                    return "Tanınan ifade bulunamadı.";

                // Parantezleri dengeli hale getir (fazla kapamaları at)
                int balance = 0;
                var sb = new System.Text.StringBuilder();
                foreach (var ch in cleaned)
                {
                    if (ch == '(')
                    {
                        balance++;
                        sb.Append(ch);
                    }
                    else if (ch == ')')
                    {
                        if (balance > 0)
                        {
                            balance--;
                            sb.Append(ch);
                        }
                        // fazla kapama varsa atla
                    }
                    else
                    {
                        sb.Append(ch);
                    }
                }
                // açık kalan parantezleri kapa
                while (balance-- > 0 && balance > -10) sb.Append(')');

                var expr = sb.ToString();
                if (expr.Length > 128)
                    expr = expr.Substring(0, 128);

                object result;
                using (var dt = new DataTable())
                {
                    result = dt.Compute(expr, "");
                }

                return result?.ToString() ?? "İfade değerlendirilemedi.";
            }
            catch (Exception ex)
            {
                return $"İfade işlenirken hata: {ex.Message}";
            }
        }


        #region Image Processing Methods

        private void griTonlamaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pictureBoxInput.Image == null) return;
            
            try
            {
                Cursor = Cursors.WaitCursor;
                using (var bitmap = new Bitmap(pictureBoxInput.Image))
                using (var mat = bitmap.ToMat())
                using (var image = mat.ToImage<Bgr, byte>())
                using (var grayImage = image.Convert<Gray, byte>())
                {
                    pictureBoxInput.Image = grayImage.ToBitmap();
                    txtResult.Text = "Gri tonlama işlemi tamamlandı.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gri tonlama sırasında hata: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void bulanıklaştırToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pictureBoxInput.Image == null) return;
            
            try
            {
                Cursor = Cursors.WaitCursor;
                using (var bitmap = new Bitmap(pictureBoxInput.Image))
                using (var mat = bitmap.ToMat())
                using (var image = mat.ToImage<Bgr, byte>())
                using (var blurred = image.SmoothGaussian(9))
                {
                    pictureBoxInput.Image = blurred.ToBitmap();
                    txtResult.Text = "Bulanıklaştırma işlemi tamamlandı.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bulanıklaştırma sırasında hata: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void kenarTespitiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pictureBoxInput.Image == null) return;
            
            try
            {
                Cursor = Cursors.WaitCursor;
                using (var bitmap = new Bitmap(pictureBoxInput.Image))
                using (var mat = bitmap.ToMat())
                using (var image = mat.ToImage<Bgr, byte>())
                using (var gray = image.Convert<Gray, byte>())
                using (var edges = gray.Canny(100, 60))
                {
                    pictureBoxInput.Image = edges.ToBitmap();
                    txtResult.Text = "Kenar tespit işlemi tamamlandı.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kenar tespiti sırasında hata: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void yüzTanımaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pictureBoxInput.Image == null) return;
            
            try
            {
                Cursor = Cursors.WaitCursor;
                txtResult.Text = "Yüz tanıma işlemi yapılıyor...";
                Application.DoEvents();

                // Yüz tanıma için kullanılacak cascade dosyasını yükle
                string cascadePath = Path.Combine(Application.StartupPath, "haarcascade_frontalface_default.xml");
                
                if (!File.Exists(cascadePath))
                {
                    // Try to find the file in the solution directory
                    string solutionPath = Path.Combine(Application.StartupPath, "..", "..", "..", "haarcascade_frontalface_default.xml");
                    if (File.Exists(solutionPath))
                    {
                        cascadePath = solutionPath;
                    }
                    else
                    {
                        MessageBox.Show("Yüz tanıma için gerekli dosya bulunamadı. Lütfen 'haarcascade_frontalface_default.xml' dosyasını uygulama dizinine ekleyin.", 
                            "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                using (var bitmap = new Bitmap(pictureBoxInput.Image))
                using (var mat = bitmap.ToMat())
                using (var image = mat.ToImage<Bgr, byte>())
                using (var face = new CascadeClassifier(cascadePath))
                using (var gray = image.Convert<Gray, byte>())
                {
                    var faces = face.DetectMultiScale(gray, 1.1, 4);
                    
                    foreach (var rect in faces)
                    {
                        image.Draw(rect, new Bgr(Color.Red), 2);
                    }
                    
                    pictureBoxInput.Image = image.ToBitmap();
                    txtResult.Text = $"{faces.Length} adet yüz tespit edildi.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Yüz tanıma sırasında hata: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void orijinalGösterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                pictureBoxInput.Image = new Bitmap(originalImage);
                txtResult.Text = "Orijinal görüntü gösteriliyor.";
            }
        }

        private void kaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pictureBoxInput.Image == null) return;
            
            try
            {
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    string extension = Path.GetExtension(saveFileDialog1.FileName).ToLower();
                    System.Drawing.Imaging.ImageFormat format = System.Drawing.Imaging.ImageFormat.Jpeg;
                    
                    if (extension == ".png")
                        format = System.Drawing.Imaging.ImageFormat.Png;
                    else if (extension == ".bmp")
                        format = System.Drawing.Imaging.ImageFormat.Bmp;
                    
                    pictureBoxInput.Image.Save(saveFileDialog1.FileName, format);
                    txtResult.Text = $"Resim başarıyla kaydedildi: {Path.GetFileName(saveFileDialog1.FileName)}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Resim kaydedilirken hata oluştu: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clear the form
            pictureBoxInput.Image = null;
            originalImage = null;
            txtResult.Text = string.Empty;
            currentImagePath = string.Empty;
            btnRecognize.Enabled = false;
        }

        private static string? FindTessdataPath()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;

            string[] candidates =
            {
                Path.Combine(baseDir, "tessdata"),
                Path.Combine(baseDir, "tessdata", "tessdata_best-4.1.0"),
                Path.Combine(Application.StartupPath, "tessdata"),
                Path.Combine(Application.StartupPath, "tessdata", "tessdata_best-4.1.0"),
                Path.Combine(baseDir, "runtimes", "win", "native", "tessdata")
            };

            foreach (var c in candidates)
            {
                if (Directory.Exists(c) && Directory.GetFiles(c, "*.traineddata").Length > 0)
                    return c;
            }

            if (Directory.Exists(baseDir))
            {
                foreach (var dir in Directory.GetDirectories(baseDir, "*", SearchOption.AllDirectories))
                {
                    if (Directory.GetFiles(dir, "*.traineddata").Length > 0)
                        return dir;
                }
            }

            return null;
        }

        #endregion
    }
}

