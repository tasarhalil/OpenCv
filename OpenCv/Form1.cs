using System;
using System.Drawing;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions; // Mat'i Bitmap'e dönüştürmek için gerekli

namespace OpenCv
{
    public partial class Form1 : Form
    {
        private const string CascadeFileName = "haarcascade_frontalface_default.xml";

        private OpenCvSharp.VideoCapture capture;

        public Form1()
        {
            InitializeComponent();

            this.FormClosing += Form1_FormClosing;

            timer1.Interval = 33; // Yaklaşık 30 FPS
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Kullanıcının bir resim dosyası seçmesini sağlayan diyalog penceresi
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // 1. Görüntüyü Yükleme
                        using (Mat image = Cv2.ImRead(ofd.FileName, ImreadModes.Color))
                        {
                            if (image.Empty())
                            {
                                MessageBox.Show("Görüntü yüklenemedi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            // 2. Cascade Sınıflandırıcıyı Yükleme
                            using (CascadeClassifier cascade = new CascadeClassifier(CascadeFileName))
                            {
                                // 3. İşleme Hazırlık (Gri Tonlamaya Çevirme)
                                using (Mat gray = new Mat())
                                {
                                    Cv2.CvtColor(image, gray, ColorConversionCodes.BGR2GRAY);
                                    Cv2.EqualizeHist(gray, gray); // Işık düzeltme

                                    // 4. Nesneleri Tespit Etme
                                    OpenCvSharp.Rect[] faces = cascade.DetectMultiScale(
                                        image: gray,
                                        scaleFactor: 1.1,
                                        minNeighbors: 5,
                                        minSize: new OpenCvSharp.Size(30, 30)
                                    );

                                    // 5. Sonuçları Görüntü Üzerine Çizme
                                    foreach (OpenCvSharp.Rect rect in faces)
                                    {
                                        // Dikdörtgen çizme (Kırmızı renk, 3 kalınlık)
                                        Cv2.Rectangle(image, rect, Scalar.Red, 3);
                                    }

                                    // 6. Sonucu PictureBox'ta Gösterme
                                    // Mat nesnesini Bitmap'e çevirip PictureBox'a atıyoruz.
                                    Bitmap bitmap = BitmapConverter.ToBitmap(image);
                                    pictureBox1.Image = bitmap;

                                    // PictureBox'ın boyutunu resme göre ayarla
                                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        // Bu metot, form kapatılırken çalışacak olay işleyicisidir.
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 1. Timer'ı durdur
            if (timer1 != null)
            {
                timer1.Stop();
            }

            // 2. Kamera nesnesini serbest bırak (Null kontrolü önemli)
            if (capture != null && capture.IsOpened())
            {
                capture.Release();
                capture = null;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Capture null ise veya kapalıysa Başlatma işlemini yap
            if(capture == null || !capture.IsOpened())
            {
                // 0, varsayılan kamera
                capture = new VideoCapture(0);

                if (!capture.IsOpened())
                {
                    MessageBox.Show("Kamera başlatılamadı! " , "Hata");
                }

                // Kamera açıldıysa, zamanlayıcıyı başlat
                timer1.Start();
                button2.Text = "Kamerayı Durdur";

            }
            //capture açıksa Durdurma işlemini yap
            else
            {
                timer1.Stop();
                capture.Release();
                capture = null;
                pictureBox1.Image = null;
                button2.Text = "Kamerayı Başlat";
                    
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            using (Mat frame = new Mat())
            {
                //Kameradan yeni bir kare (frame) yakala
                if (capture != null && capture.IsOpened() && capture.Read(frame))
                {
                    // Mat nesnesini Bitmap'e çevirip PictureBox'a atıyoruz
                    Bitmap bitmap = BitmapConverter.ToBitmap(frame);
                    pictureBox1.Image = bitmap;
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                }

                using (CascadeClassifier cascade = new CascadeClassifier(CascadeFileName))
                using (Mat gray = new Mat())
                {
                    // 2. işleme hazırlık (Gri tonlamaya Çevirme)
                    Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);
                    Cv2.EqualizeHist(gray, gray); // Işık farklılıklarını düzeltmek için


                    // 3. Nesneleri Tespit Etme (Yüzleri Bulma)
                    OpenCvSharp.Rect[] faces = cascade.DetectMultiScale(
                        image: gray,
                        scaleFactor: 1.1,
                        minNeighbors: 5,
                        minSize: new OpenCvSharp.Size(30,30)
                    );

                    //4. Sonuçları Görüntü Üzerine Çizme
                    foreach (OpenCvSharp.Rect rect in faces)
                    {
                        //Tespit edilen her yüzün etrafına kırmızı bir dikdörtgen çiz
                        Cv2.Rectangle(frame, rect, Scalar.Red, 3);
                    }

                    //5. Sonucu PictureBox'ta Gösterme
                    //İşlenmiş 'frame' (Mat) nesnesini Bitmap'e çevirip PictureBox'a atıyoruz
                    Bitmap bitmap = BitmapConverter.ToBitmap(frame);
                    pictureBox1.Image = bitmap;


                }
            }
            
        }
    }
}