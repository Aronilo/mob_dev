using ImageMagick;
using MetadataExtractor;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.Control;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        string mainFilePath;

        public Form1()
        {
            InitializeComponent();

        }

        private void button6_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Open Image";


                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    FileInfo info = new FileInfo(dlg.FileName);
                    using (MagickImage image1 = new MagickImage(info.FullName))
                    {
                        image1.Write($@"{dlg.FileName}.jpg");
                    }
                    pictureBox1.Image = new Bitmap($@"{dlg.FileName}.jpg");
                    mainFilePath = $@"{dlg.FileName}.jpg";
                    GetImageData(dlg.FileName);
                    pictureBox2.Image = CalculateBarChart(System.Drawing.Image.FromFile(mainFilePath));
                }
            }
        }

        public System.Drawing.Image CalculateBarChart(System.Drawing.Image image)
        {
            Bitmap barChart = null;
            if (image != null)
            {
                // определяем размеры гистограммы. В идеале, ширина должны быть кратна 768 - 
                // по пикселю на каждый столбик каждого из каналов
                int width = 768, height = 600;
                // получаем битмап из изображения
                Bitmap bmp = new Bitmap(image);
                // создаем саму гистограмму
                barChart = new Bitmap(width, height);
                // создаем массивы, в котором будут содержаться количества повторений для каждого из значений каналов.
                // индекс соответствует значению канала
                int[] R = new int[256];
                int[] G = new int[256];
                int[] B = new int[256];
                int i, j;
                Color color;
                // собираем статистику для изображения
                for (i = 0; i < bmp.Width; ++i)
                    for (j = 0; j < bmp.Height; ++j)
                    {
                        color = bmp.GetPixel(i, j);
                        ++R[color.R];
                        ++G[color.G];
                        ++B[color.B];
                    }
                // находим самый высокий столбец, чтобы корректно масштабировать гистограмму по высоте
                int max = 0;
                for (i = 0; i < 256; ++i)
                {
                    if (R[i] > max)
                        max = R[i];
                    if (G[i] > max)
                        max = G[i];
                    if (B[i] > max)
                        max = B[i];
                }
                // определяем коэффициент масштабирования по высоте
                double point = (double)max / height;
                // отрисовываем столбец за столбцом нашу гистограмму с учетом масштаба
                for (i = 0; i < width - 3; ++i)
                {
                    for (j = height - 1; j > height - R[i / 3] / point; --j)
                    {
                        barChart.SetPixel(i, j, Color.Red);
                    }
                    ++i;
                    for (j = height - 1; j > height - G[i / 3] / point; --j)
                    {
                        barChart.SetPixel(i, j, Color.Green);
                    }
                    ++i;
                    for (j = height - 1; j > height - B[i / 3] / point; --j)
                    {
                        barChart.SetPixel(i, j, Color.Blue);
                    }
                }
            }
            else
                barChart = new Bitmap(1, 1);
            return barChart;
        }

        private void GetImageData(string fileName)
        {
            StringBuilder HEIC = new StringBuilder();
            StringBuilder ICC = new StringBuilder();
            StringBuilder Exif = new StringBuilder();
            StringBuilder Apple = new StringBuilder();
            StringBuilder GPS = new StringBuilder();
            StringBuilder MainData = new StringBuilder();


            var directories = ImageMetadataReader.ReadMetadata(fileName);
            foreach (var directory in directories)
            {
                foreach (var tag in directory.Tags)
                {
                    if (directory.Name.Contains("HEIC"))
                    {
                        HEIC.AppendLine($"{directory.Name} - {tag.Name} = {tag.Description}");
                    }
                    else
                    if (directory.Name.Contains("ICC Profile"))
                    {
                        ICC.AppendLine($"{directory.Name} - {tag.Name} = {tag.Description}");
                    }
                    else

                    if (directory.Name.Contains("Exif"))
                    {
                        Exif.AppendLine($"{directory.Name} - {tag.Name} = {tag.Description}");
                    }
                    else

                    if (directory.Name.Contains("Apple Makernote"))
                    {
                        Apple.AppendLine($"{directory.Name} - {tag.Name} = {tag.Description}");
                    }
                    else

                    if (directory.Name.Contains("GPS"))
                    {
                        GPS.AppendLine($"{directory.Name} - {tag.Name} = {tag.Description}");
                    }
                    else
                    {
                        MainData.AppendLine($"{directory.Name} - {tag.Name} = {tag.Description}");
                    }


                }
            }
            textBox1.Text = MainData.ToString();
            textBox2.Text = HEIC.ToString();
            textBox3.Text = ICC.ToString();
            textBox4.Text = Exif.ToString();
            textBox5.Text = Apple.ToString();
            textBox6.Text = GPS.ToString();



            System.Drawing.Image image = System.Drawing.Image.FromFile(mainFilePath);
            Bitmap bitmap = new Bitmap(image);

            // Count the occurrence of each color
            Dictionary<Color, int> colorCounts = new Dictionary<Color, int>();
            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    Color color = bitmap.GetPixel(x, y);
                    if (colorCounts.ContainsKey(color))
                    {
                        colorCounts[color]++;
                    }
                    else
                    {
                        colorCounts[color] = 1;
                    }
                }
            }

            // Determine the majority color
            Color color1 = colorCounts.OrderByDescending(c => c.Value).ElementAt(1).Key;
            Color color2 = colorCounts.OrderByDescending(c => c.Value).ElementAt((int)colorCounts.Count / 5).Key;
            Color color3 = colorCounts.OrderByDescending(c => c.Value).ElementAt((int)colorCounts.Count / 4).Key;
            Color color4 = colorCounts.OrderByDescending(c => c.Value).ElementAt((int)colorCounts.Count / 3).Key;
            Color color5 = colorCounts.OrderByDescending(c => c.Value).ElementAt((int)colorCounts.Count / 2).Key;

            button1.BackColor = color1;
            button2.BackColor = color2;
            button3.BackColor = color3;
            button4.BackColor = color4;
            button5.BackColor = color5;

        }
    }
}