using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace prak2
{
    internal static class Program
    {
        internal const int UkuranKanvas = 201;
        internal const int BatasMaksKoordinat = UkuranKanvas - 1;
        private const int MarginKiri = 32;
        private const int MarginAtas = 22;
        private const int MarginKanan = 12;
        private const int MarginBawah = 10;
        private const int LebarBitmap = MarginKiri + UkuranKanvas + MarginKanan;
        private const int TinggiBitmap = MarginAtas + UkuranKanvas + MarginBawah;

        [STAThread]
        internal static int Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (Form form = BuatForm())
                Application.Run(form);
            return 0;
        }

        internal static Form BuatForm()
        {
            var form = new Form
            {
                Text = "Algoritma Penggambaran Objek Primitif",
                ClientSize = new Size(1016, 608),
                Font = new Font("Segoe UI", 9F),
                FormBorderStyle = FormBorderStyle.FixedSingle,
                MaximizeBox = false,
                StartPosition = FormStartPosition.CenterScreen,
                AutoScaleMode = AutoScaleMode.None,
                BackColor = Color.FromArgb(245, 247, 250),
                ForeColor = Color.FromArgb(30, 41, 59)
            };

            var kanvasGaris = new PictureBox[3];
            var kanvasLingkaran = new PictureBox[3];
            var sliderGaris = new TrackBar[4];
            var nilaiGaris = new Label[4];
            var sliderLingkaran = new TrackBar[3];
            var nilaiLingkaran = new Label[3];

            GroupBox bagianGaris = BuatBagian(form, "PENGGAMBARAN GARIS", 12);
            GroupBox bagianLingkaran = BuatBagian(form, "PENGGAMBARAN LINGKARAN", 308);

            BuatKanvas(bagianGaris, new[] { "DASAR", "DDA", "Bresenham" }, kanvasGaris);
            BuatKanvas(bagianLingkaran, new[] { "DASAR", "Polar", "Bresenham" }, kanvasLingkaran);

            bool sedangSinkron = false;

            Action renderGaris = delegate
            {
                int x1 = sliderGaris[0].Value;
                int y1 = sliderGaris[1].Value;
                int x2 = sliderGaris[2].Value;
                int y2 = sliderGaris[3].Value;
                Color warna = Color.FromArgb(29, 78, 216);
                Tampilkan(kanvasGaris[0], Algoritma.GarisDasar(x1, y1, x2, y2), warna, null);
                Tampilkan(kanvasGaris[1], Algoritma.GarisDda(x1, y1, x2, y2), warna, null);
                Tampilkan(kanvasGaris[2], Algoritma.GarisBresenham(x1, y1, x2, y2), warna, null);
            };

            Action renderLingkaran = delegate
            {
                ParameterLingkaran p = Algoritma.ValidasiLingkaran(
                    sliderLingkaran[0].Value,
                    sliderLingkaran[1].Value,
                    sliderLingkaran[2].Value,
                    UkuranKanvas);

                sedangSinkron = true;
                try
                {
                    if (sliderLingkaran[2].Value > p.RadiusMaksimum)
                        sliderLingkaran[2].Value = p.RadiusMaksimum;
                    if (sliderLingkaran[2].Maximum != p.RadiusMaksimum)
                        sliderLingkaran[2].Maximum = p.RadiusMaksimum;
                    nilaiLingkaran[0].Text = p.PusatX.ToString();
                    nilaiLingkaran[1].Text = p.PusatY.ToString();
                    nilaiLingkaran[2].Text = p.Radius.ToString();
                }
                finally
                {
                    sedangSinkron = false;
                }

                Color warna = Color.FromArgb(15, 118, 110);
                Point pusat = new Point(p.PusatX, p.PusatY);
                Tampilkan(kanvasLingkaran[0], Algoritma.LingkaranDasar(p.PusatX, p.PusatY, p.Radius), warna, pusat);
                Tampilkan(kanvasLingkaran[1], Algoritma.LingkaranPolar(p.PusatX, p.PusatY, p.Radius), warna, pusat);
                Tampilkan(kanvasLingkaran[2], Algoritma.LingkaranBresenham(p.PusatX, p.PusatY, p.Radius), warna, pusat);
            };

            string[] namaGaris = { "X1", "Y1", "X2", "Y2" };
            int[] awalGaris = { 20, 35, 180, 165 };
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                int y = 24 + i * 54;
                TambahLabel(bagianGaris, namaGaris[i], 14, y, 100, 18, true, 8.5F);
                nilaiGaris[i] = TambahLabel(bagianGaris, awalGaris[i].ToString(), 144, y, 56, 18, true, 8.5F, Color.FromArgb(29, 78, 216));
                nilaiGaris[i].TextAlign = ContentAlignment.MiddleRight;
                sliderGaris[i] = BuatSlider(bagianGaris, namaGaris[i], 10, y + 18, 0, BatasMaksKoordinat, awalGaris[i]);
                sliderGaris[i].ValueChanged += delegate
                {
                    nilaiGaris[idx].Text = sliderGaris[idx].Value.ToString();
                    if (!sedangSinkron)
                        renderGaris();
                };
            }
            TambahTombol(bagianGaris, "Reset", 14, 244, delegate
            {
                sedangSinkron = true;
                for (int i = 0; i < 4; i++)
                {
                    sliderGaris[i].Value = awalGaris[i];
                    nilaiGaris[i].Text = awalGaris[i].ToString();
                }
                sedangSinkron = false;
                renderGaris();
            });

            string[] namaLingkaran = { "PusatX", "PusatY", "Radius" };
            string[] labelLingkaran = { "X", "Y", "Radius" };
            int[] awalLingkaran = { 100, 100, 75 };
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                int y = 36 + i * 64;
                TambahLabel(bagianLingkaran, labelLingkaran[i], 14, y, 100, 18, true, 8.5F);
                nilaiLingkaran[i] = TambahLabel(bagianLingkaran, awalLingkaran[i].ToString(), 144, y, 56, 18, true, 8.5F, Color.FromArgb(15, 118, 110));
                nilaiLingkaran[i].TextAlign = ContentAlignment.MiddleRight;
                int maksAwal = i == 2 ? Algoritma.MaxRadiusDalamKanvas(awalLingkaran[0], awalLingkaran[1], UkuranKanvas) : BatasMaksKoordinat;
                sliderLingkaran[i] = BuatSlider(bagianLingkaran, namaLingkaran[i], 10, y + 19, 0, maksAwal, awalLingkaran[i]);
                sliderLingkaran[i].ValueChanged += delegate
                {
                    nilaiLingkaran[idx].Text = sliderLingkaran[idx].Value.ToString();
                    if (!sedangSinkron)
                        renderLingkaran();
                };
            }
            TambahTombol(bagianLingkaran, "Reset", 14, 244, delegate
            {
                sedangSinkron = true;
                sliderLingkaran[0].Value = awalLingkaran[0];
                sliderLingkaran[1].Value = awalLingkaran[1];
                sliderLingkaran[2].Maximum = Algoritma.MaxRadiusDalamKanvas(awalLingkaran[0], awalLingkaran[1], UkuranKanvas);
                sliderLingkaran[2].Value = awalLingkaran[2];
                sedangSinkron = false;
                renderLingkaran();
            });

            renderGaris();
            renderLingkaran();

            form.FormClosed += delegate
            {
                LepaskanGambar(kanvasGaris);
                LepaskanGambar(kanvasLingkaran);
            };
            return form;
        }

        private static GroupBox BuatBagian(Form form, string judul, int y)
        {
            var bagian = new GroupBox
            {
                Text = judul,
                Location = new Point(14, y),
                Size = new Size(988, 286),
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59)
            };
            form.Controls.Add(bagian);
            return bagian;
        }

        private static Label TambahLabel(Control induk, string teks, int x, int y,
            int lebar, int tinggi, bool tebal = false, float ukuran = 9F, Color? warna = null)
        {
            var label = new Label
            {
                Text = teks,
                Location = new Point(x, y),
                Size = new Size(lebar, tinggi),
                AutoSize = false,
                Font = new Font("Segoe UI", ukuran, tebal ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = warna ?? Color.FromArgb(30, 41, 59),
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false
            };
            induk.Controls.Add(label);
            return label;
        }

        private static TrackBar BuatSlider(Control induk, string nama, int x, int y, int min, int max, int nilai)
        {
            var slider = new TrackBar
            {
                Name = nama,
                Minimum = min,
                Maximum = max,
                Value = Math.Max(min, Math.Min(max, nilai)),
                SmallChange = 1,
                LargeChange = 10,
                TickStyle = TickStyle.None,
                AutoSize = false,
                Location = new Point(x, y),
                Size = new Size(194, 28),
                BackColor = Color.White
            };
            induk.Controls.Add(slider);
            return slider;
        }

        private static void TambahTombol(Control induk, string teks, int x, int y, EventHandler aksi)
        {
            var tombol = new Button
            {
                Text = teks,
                Location = new Point(x, y),
                Size = new Size(188, 28),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                UseVisualStyleBackColor = true
            };
            tombol.Click += aksi;
            induk.Controls.Add(tombol);
        }

        private static void BuatKanvas(Control bagian, string[] nama, PictureBox[] daftar)
        {
            for (int i = 0; i < 3; i++)
            {
                int x = 220 + i * 254;
                Label judul = TambahLabel(bagian, nama[i], x, 18, LebarBitmap + 2, 18, true, 9F);
                judul.TextAlign = ContentAlignment.MiddleCenter;
                daftar[i] = new PictureBox
                {
                    Name = "Kanvas_" + bagian.Text + "_" + nama[i],
                    Location = new Point(x, 38),
                    Size = new Size(LebarBitmap + 2, TinggiBitmap + 2),
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = Color.White,
                    SizeMode = PictureBoxSizeMode.Normal
                };
                bagian.Controls.Add(daftar[i]);
            }
        }

        private static Bitmap RasterkanDenganSumbu(List<Point> titik, Color warna, Point? pusat)
        {
            var gambar = new Bitmap(LebarBitmap, TinggiBitmap);
            using (Graphics g = Graphics.FromImage(gambar))
            {
                g.Clear(Color.FromArgb(248, 250, 252));
                var areaKanvas = new Rectangle(MarginKiri, MarginAtas, UkuranKanvas, UkuranKanvas);
                g.FillRectangle(Brushes.White, areaKanvas);

                using (var penaGrid = new Pen(Color.FromArgb(232, 238, 245), 1F))
                using (var penaTick = new Pen(Color.FromArgb(148, 163, 184), 1F))
                using (var fontSumbu = new Font("Segoe UI", 7F))
                using (var kuasTeks = new SolidBrush(Color.FromArgb(71, 85, 105)))
                using (var tengah = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Far })
                using (var kanan = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
                {
                    penaGrid.DashStyle = DashStyle.Dot;
                    for (int nilai = 0; nilai <= BatasMaksKoordinat; nilai += 50)
                    {
                        int px = MarginKiri + nilai;
                        int py = MarginAtas + nilai;
                        if (nilai > 0 && nilai < BatasMaksKoordinat)
                        {
                            g.DrawLine(penaGrid, px, MarginAtas, px, MarginAtas + BatasMaksKoordinat);
                            g.DrawLine(penaGrid, MarginKiri, py, MarginKiri + BatasMaksKoordinat, py);
                        }
                        g.DrawLine(penaTick, px, MarginAtas - 4, px, MarginAtas);
                        g.DrawString(nilai.ToString(), fontSumbu, kuasTeks, new PointF(px, MarginAtas - 4), tengah);
                        g.DrawLine(penaTick, MarginKiri - 4, py, MarginKiri, py);
                        g.DrawString(nilai.ToString(), fontSumbu, kuasTeks, new PointF(MarginKiri - 5, py), kanan);
                    }
                    g.DrawRectangle(penaTick, MarginKiri, MarginAtas, BatasMaksKoordinat, BatasMaksKoordinat);
                }

                if (pusat.HasValue)
                {
                    int cx = MarginKiri + pusat.Value.X;
                    int cy = MarginAtas + pusat.Value.Y;
                    using (var penaPusat = new Pen(Color.FromArgb(180, 15, 118, 110), 1F))
                    {
                        g.DrawLine(penaPusat, cx - 3, cy, cx + 3, cy);
                        g.DrawLine(penaPusat, cx, cy - 3, cx, cy + 3);
                    }
                }
            }

            foreach (Point p in titik)
            {
                if (p.X >= 0 && p.X < UkuranKanvas && p.Y >= 0 && p.Y < UkuranKanvas)
                    gambar.SetPixel(MarginKiri + p.X, MarginAtas + p.Y, warna);
            }
            return gambar;
        }

        private static void Tampilkan(PictureBox panel, List<Point> titik, Color warna, Point? pusat)
        {
            Image lama = panel.Image;
            panel.Image = RasterkanDenganSumbu(titik, warna, pusat);
            if (lama != null) lama.Dispose();
        }

        private static void LepaskanGambar(PictureBox[] daftar)
        {
            foreach (PictureBox panel in daftar)
            {
                if (panel.Image == null)
                    continue;
                panel.Image.Dispose();
                panel.Image = null;
            }
        }
    }
}
