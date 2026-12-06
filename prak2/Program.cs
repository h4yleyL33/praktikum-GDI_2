using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace prak2
{
    internal static class Program
    {
        internal const int UkuranKanvas = 201; // Koordinat piksel 0..200 inklusif.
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
                Text = "Algoritma Penggambaran Objek Primitif — Praktikum 2",
                ClientSize = new Size(1062, 704),
                Font = new Font("Segoe UI", 9F),
                FormBorderStyle = FormBorderStyle.FixedSingle,
                MaximizeBox = false,
                StartPosition = FormStartPosition.CenterScreen,
                AutoScaleMode = AutoScaleMode.None,
                BackColor = Color.FromArgb(245, 247, 250),
                ForeColor = Color.FromArgb(30, 41, 59)
            };

            TambahLabel(form, "PENGGAMBARAN OBJEK PRIMITIF", 18, 10, 900, 28, true, 15F);
            TambahLabel(form, "Praktikum 2  ·  Enam algoritma garis & lingkaran real-time dengan slider tervalidasi dan sumbu koordinat (0–200)",
                20, 38, 980, 20, false, 8.5F, Color.FromArgb(100, 116, 139));

            var kanvasGaris = new PictureBox[3];
            var jumlahGaris = new Label[3];
            var kanvasLingkaran = new PictureBox[3];
            var jumlahLingkaran = new Label[3];
            var sliderGaris = new TrackBar[4];
            var nilaiGaris = new Label[4];
            var sliderLingkaran = new TrackBar[3];
            var nilaiLingkaran = new Label[3];

            GroupBox bagianGaris = BuatBagian(form, "PENGGAMBARAN GARIS", 64);
            GroupBox bagianLingkaran = BuatBagian(form, "PENGGAMBARAN LINGKARAN", 384);

            BuatKanvas(bagianGaris, new[] { "DASAR", "DDA", "Bresenham" }, kanvasGaris, jumlahGaris);
            BuatKanvas(bagianLingkaran, new[] { "DASAR", "Polar", "Bresenham" }, kanvasLingkaran, jumlahLingkaran);

            bool sedangSinkron = false;
            Label infoLingkaran = null;

            Action renderGaris = delegate
            {
                int x1 = sliderGaris[0].Value, y1 = sliderGaris[1].Value;
                int x2 = sliderGaris[2].Value, y2 = sliderGaris[3].Value;
                Color warna = Color.FromArgb(29, 78, 216);
                Tampilkan(kanvasGaris[0], jumlahGaris[0], Algoritma.GarisDasar(x1, y1, x2, y2), warna, null);
                Tampilkan(kanvasGaris[1], jumlahGaris[1], Algoritma.GarisDda(x1, y1, x2, y2), warna, null);
                Tampilkan(kanvasGaris[2], jumlahGaris[2], Algoritma.GarisBresenham(x1, y1, x2, y2), warna, null);
            };

            Action renderLingkaran = delegate
            {
                ParameterLingkaran p = Algoritma.ValidasiLingkaran(
                    sliderLingkaran[0].Value,
                    sliderLingkaran[1].Value,
                    sliderLingkaran[2].Value,
                    UkuranKanvas);

                // Clamp nilai terlebih dahulu sebelum memperkecil Maximum agar TrackBar tidak pernah crash.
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
                    if (infoLingkaran != null)
                        infoLingkaran.Text = string.Format("Maks R aman: {0} px\nPusat ({1}, {2}) terjaga di kanvas 0–200.",
                            p.RadiusMaksimum, p.PusatX, p.PusatY);
                }
                finally
                {
                    sedangSinkron = false;
                }

                Color warna = Color.FromArgb(15, 118, 110);
                Point pusat = new Point(p.PusatX, p.PusatY);
                Tampilkan(kanvasLingkaran[0], jumlahLingkaran[0], Algoritma.LingkaranDasar(p.PusatX, p.PusatY, p.Radius), warna, pusat);
                Tampilkan(kanvasLingkaran[1], jumlahLingkaran[1], Algoritma.LingkaranPolar(p.PusatX, p.PusatY, p.Radius), warna, pusat);
                Tampilkan(kanvasLingkaran[2], jumlahLingkaran[2], Algoritma.LingkaranBresenham(p.PusatX, p.PusatY, p.Radius), warna, pusat);
            };

            // Kontrol Garis: 4 Slider tervalidasi (X1, Y1, X2, Y2) real-time.
            string[] namaGaris = { "X1", "Y1", "X2", "Y2" };
            string[] labelGaris = { "Titik 1 — X", "Titik 1 — Y", "Titik 2 — X", "Titik 2 — Y" };
            int[] awalGaris = { 20, 35, 180, 165 };
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                int y = 24 + i * 54;
                TambahLabel(bagianGaris, labelGaris[i], 16, y, 130, 18, true, 8.5F);
                nilaiGaris[i] = TambahLabel(bagianGaris, awalGaris[i].ToString(), 164, y, 60, 18, true, 8.5F, Color.FromArgb(29, 78, 216));
                nilaiGaris[i].TextAlign = ContentAlignment.MiddleRight;
                sliderGaris[i] = BuatSlider(bagianGaris, namaGaris[i], 12, y + 18, 0, BatasMaksKoordinat, awalGaris[i]);
                sliderGaris[i].ValueChanged += delegate
                {
                    nilaiGaris[idx].Text = sliderGaris[idx].Value.ToString();
                    if (!sedangSinkron)
                        renderGaris();
                };
            }
            TambahLabel(bagianGaris, "Rentang slider: 0 – 200 px (real-time)", 16, 240, 212, 18, false, 8F, Color.FromArgb(100, 116, 139));
            TambahTombol(bagianGaris, "Reset Garis", 16, 264, delegate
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

            // Kontrol Lingkaran: 3 Slider tervalidasi (PusatX, PusatY, Radius) real-time.
            string[] namaLingkaran = { "PusatX", "PusatY", "Radius" };
            string[] labelLingkaran = { "Pusat X", "Pusat Y", "Radius (R)" };
            int[] awalLingkaran = { 100, 100, 75 };
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                int y = 26 + i * 60;
                TambahLabel(bagianLingkaran, labelLingkaran[i], 16, y, 130, 18, true, 8.5F);
                nilaiLingkaran[i] = TambahLabel(bagianLingkaran, awalLingkaran[i].ToString(), 164, y, 60, 18, true, 8.5F, Color.FromArgb(15, 118, 110));
                nilaiLingkaran[i].TextAlign = ContentAlignment.MiddleRight;
                int maksAwal = i == 2 ? Algoritma.MaxRadiusDalamKanvas(awalLingkaran[0], awalLingkaran[1], UkuranKanvas) : BatasMaksKoordinat;
                sliderLingkaran[i] = BuatSlider(bagianLingkaran, namaLingkaran[i], 12, y + 19, 0, maksAwal, awalLingkaran[i]);
                sliderLingkaran[i].ValueChanged += delegate
                {
                    nilaiLingkaran[idx].Text = sliderLingkaran[idx].Value.ToString();
                    if (!sedangSinkron)
                        renderLingkaran();
                };
            }
            infoLingkaran = TambahLabel(bagianLingkaran, "", 16, 208, 212, 46, false, 8F, Color.FromArgb(71, 85, 105));
            TambahTombol(bagianLingkaran, "Reset Lingkaran", 16, 264, delegate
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
                Location = new Point(18, y),
                Size = new Size(1026, 308),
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
                AccessibleName = nama,
                Minimum = min,
                Maximum = max,
                Value = Math.Max(min, Math.Min(max, nilai)),
                SmallChange = 1,
                LargeChange = 10,
                TickStyle = TickStyle.None,
                AutoSize = false,
                Location = new Point(x, y),
                Size = new Size(216, 28),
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
                Size = new Size(208, 28),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                UseVisualStyleBackColor = true
            };
            tombol.Click += aksi;
            induk.Controls.Add(tombol);
        }

        private static void BuatKanvas(Control bagian, string[] nama, PictureBox[] daftar, Label[] jumlah)
        {
            for (int i = 0; i < 3; i++)
            {
                int x = 244 + i * 259;
                Label judul = TambahLabel(bagian, nama[i], x, 20, LebarBitmap + 2, 20, true, 9F);
                judul.TextAlign = ContentAlignment.MiddleCenter;
                daftar[i] = new PictureBox
                {
                    Name = "Kanvas_" + bagian.Text + "_" + nama[i],
                    AccessibleName = "Kanvas " + bagian.Text + " " + nama[i],
                    Location = new Point(x, 42),
                    Size = new Size(LebarBitmap + 2, TinggiBitmap + 2),
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = Color.White,
                    SizeMode = PictureBoxSizeMode.Normal
                };
                bagian.Controls.Add(daftar[i]);
                jumlah[i] = TambahLabel(bagian, "", x, 280, LebarBitmap + 2, 18, false, 8F, Color.FromArgb(100, 116, 139));
                jumlah[i].TextAlign = ContentAlignment.MiddleCenter;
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

                // Gambar garis grid 50px & penanda sumbu koordinat 0, 50, 100, 150, 200.
                using (var penaGrid = new Pen(Color.FromArgb(232, 238, 245), 1F))
                using (var penaTick = new Pen(Color.FromArgb(148, 163, 184), 1F))
                using (var penaBingkai = new Pen(Color.FromArgb(148, 163, 184), 1F))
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
                        // Tick dan angka sumbu X (atas).
                        g.DrawLine(penaTick, px, MarginAtas - 4, px, MarginAtas);
                        g.DrawString(nilai.ToString(), fontSumbu, kuasTeks, new PointF(px, MarginAtas - 4), tengah);
                        // Tick dan angka sumbu Y (kiri).
                        g.DrawLine(penaTick, MarginKiri - 4, py, MarginKiri, py);
                        g.DrawString(nilai.ToString(), fontSumbu, kuasTeks, new PointF(MarginKiri - 5, py), kanan);
                    }
                    g.DrawRectangle(penaBingkai, MarginKiri, MarginAtas, BatasMaksKoordinat, BatasMaksKoordinat);
                }

                // Tanda silang tipis untuk titik pusat lingkaran agar koordinat terbaca jelas.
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

            // Plot piksel algoritma tepat di offset (MarginKiri, MarginAtas).
            foreach (Point p in titik)
            {
                if (p.X >= 0 && p.X < UkuranKanvas && p.Y >= 0 && p.Y < UkuranKanvas)
                    gambar.SetPixel(MarginKiri + p.X, MarginAtas + p.Y, warna);
            }
            return gambar;
        }

        private static void Tampilkan(PictureBox panel, Label jumlah, List<Point> titik, Color warna, Point? pusat)
        {
            Image lama = panel.Image;
            panel.Image = RasterkanDenganSumbu(titik, warna, pusat);
            if (lama != null) lama.Dispose();
            jumlah.Text = new HashSet<Point>(titik).Count + " piksel unik";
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
