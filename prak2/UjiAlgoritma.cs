using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace prak2
{
    internal static class UjiAlgoritma
    {
        private static int kasus;

        private static void Pastikan(bool benar, string pesan)
        {
            if (!benar)
                throw new Exception(pesan);
        }

        private static IEnumerable<Control> SemuaKontrol(Control induk)
        {
            foreach (Control c in induk.Controls)
            {
                yield return c;
                foreach (Control anak in SemuaKontrol(c))
                    yield return anak;
            }
        }

        private static void UjiGaris(Func<int, int, int, int, List<Point>> fungsi, string nama)
        {
            int[,] tujuan = { {30, 20}, {20, 30}, {0, 30}, {-10, 20}, {-10, 0},
                {0, -10}, {20, -10}, {30, 0}, {10, 30}, {10, -10},
                {30, 10}, {-10, 10}, {10, 10} };
            for (int i = 0; i < tujuan.GetLength(0); i++)
            {
                int x2 = tujuan[i, 0], y2 = tujuan[i, 1];
                PeriksaGaris(fungsi, nama, 10, 10, x2, y2);
                PeriksaGaris(fungsi, nama, x2, y2, 10, 10);
            }
            Random acak = new Random(2026);
            for (int i = 0; i < 250; i++)
                PeriksaGaris(fungsi, nama, acak.Next(-250, 251), acak.Next(-250, 251),
                    acak.Next(-250, 251), acak.Next(-250, 251));
        }

        private static void PeriksaGaris(Func<int, int, int, int, List<Point>> fungsi,
            string nama, int x1, int y1, int x2, int y2)
        {
            List<Point> titik = fungsi(x1, y1, x2, y2);
            int dx = x2 - x1, dy = y2 - y1;
            Pastikan(titik.Count == Math.Max(Math.Abs(dx), Math.Abs(dy)) + 1, nama + ": jumlah piksel");
            Pastikan(titik[0] == new Point(x1, y1), nama + ": titik awal");
            Pastikan(titik[titik.Count - 1] == new Point(x2, y2), nama + ": titik akhir");
            foreach (Point p in titik)
            {
                Pastikan(p.X >= Math.Min(x1, x2) && p.X <= Math.Max(x1, x2)
                    && p.Y >= Math.Min(y1, y2) && p.Y <= Math.Max(y1, y2), nama + ": bounding box");
                double penyebut = Math.Sqrt((double)dx * dx + (double)dy * dy);
                if (penyebut > 0)
                    Pastikan(Math.Abs((double)dy * (p.X - x1) - (double)dx * (p.Y - y1)) / penyebut <= 0.71,
                        nama + ": galat garis ideal");
            }
            for (int i = 1; i < titik.Count; i++)
            {
                int langkahX = Math.Abs(titik[i].X - titik[i - 1].X);
                int langkahY = Math.Abs(titik[i].Y - titik[i - 1].Y);
                Pastikan(Math.Max(langkahX, langkahY) == 1, nama + ": keterhubungan piksel");
            }
            kasus++;
        }

        private static void UjiLingkaran(Func<int, int, int, List<Point>> fungsi, string nama)
        {
            int[] radius = { 0, 1, 2, 3, 10, 35, 85, 100 };
            foreach (int r in radius)
            {
                const int xc = 100, yc = 100;
                HashSet<Point> titik = new HashSet<Point>(fungsi(xc, yc, r));
                Pastikan(titik.Count > 0, nama + ": hasil kosong");
                Pastikan(titik.Contains(new Point(xc + r, yc)) && titik.Contains(new Point(xc - r, yc))
                    && titik.Contains(new Point(xc, yc + r)) && titik.Contains(new Point(xc, yc - r)),
                    nama + ": empat titik kardinal");
                foreach (Point p in titik)
                {
                    int dx = p.X - xc, dy = p.Y - yc;
                    double jarak = Math.Sqrt((double)dx * dx + (double)dy * dy);
                    Pastikan(Math.Abs(jarak - r) <= 0.75, nama + ": galat radial");
                    Pastikan(titik.Contains(new Point(xc - dx, yc + dy))
                        && titik.Contains(new Point(xc + dx, yc - dy))
                        && titik.Contains(new Point(xc - dx, yc - dy)), nama + ": simetri empat arah");
                }
                if (r == 0)
                    Pastikan(titik.Count == 1, nama + ": radius nol");
                kasus++;
            }
            bool ditolak = false;
            try
            {
                fungsi(0, 0, -1);
            }
            catch (ArgumentOutOfRangeException)
            {
                ditolak = true;
            }
            Pastikan(ditolak, nama + ": radius negatif harus ditolak");
            kasus++;
        }

        private static void UjiBatasKanvas()
        {
            const int ukuran = 201; // koordinat 0..200 inklusif
            Pastikan(Algoritma.ClampKoordinat(-50, ukuran) == 0, "Clamp bawah");
            Pastikan(Algoritma.ClampKoordinat(500, ukuran) == 200, "Clamp atas");
            Pastikan(Algoritma.ClampKoordinat(100, ukuran) == 100, "Clamp tengah");

            Pastikan(Algoritma.MaxRadiusDalamKanvas(100, 100, ukuran) == 100, "Max radius di pusat");
            Pastikan(Algoritma.MaxRadiusDalamKanvas(0, 100, ukuran) == 0, "Max radius di tepi kiri");
            Pastikan(Algoritma.MaxRadiusDalamKanvas(200, 200, ukuran) == 0, "Max radius di sudut kanan bawah");
            Pastikan(Algoritma.MaxRadiusDalamKanvas(25, 160, ukuran) == 25, "Max radius dibatasi tepi terdekat");
            Pastikan(Algoritma.MaxRadiusDalamKanvas(180, 190, ukuran) == 10, "Max radius dekat sudut");

            ParameterLingkaran valid = Algoritma.ValidasiLingkaran(15, 20, 90, ukuran);
            Pastikan(valid.PusatX == 15 && valid.PusatY == 20 && valid.Radius == 15 && valid.RadiusMaksimum == 15,
                "ValidasiLingkaran harus mengecilkan radius ke batas aman");
            Pastikan(Algoritma.LingkaranMuat(valid.PusatX, valid.PusatY, valid.Radius, ukuran),
                "Hasil ValidasiLingkaran wajib muat di kanvas");

            // Uji ekstrem acak: semua piksel lingkaran hasil validasi wajib berada di [0..200].
            var acak = new Random(2026);
            for (int i = 0; i < 200; i++)
            {
                var p = Algoritma.ValidasiLingkaran(acak.Next(-50, 260), acak.Next(-50, 260), acak.Next(-20, 150), ukuran);
                foreach (Point pt in Algoritma.LingkaranBresenham(p.PusatX, p.PusatY, p.Radius))
                    Pastikan(pt.X >= 0 && pt.X < ukuran && pt.Y >= 0 && pt.Y < ukuran, "Piksel lingkaran keluar batas");
                kasus++;
            }
        }

        private static void SimpanForm(Form form, string path)
        {
            Application.DoEvents();
            using (var gambar = new Bitmap(form.Width, form.Height))
            {
                form.DrawToBitmap(gambar, new Rectangle(Point.Empty, form.Size));
                gambar.Save(path, ImageFormat.Png);
            }
        }

        private static void UjiGuiDanDokumentasi(string folder)
        {
            Directory.CreateDirectory(folder);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (Form form = Program.BuatForm())
            {
                form.Show();
                Application.DoEvents();

                // Pastikan seluruh kontrol muat di dalam induknya.
                foreach (Control c in SemuaKontrol(form))
                {
                    if (c is GroupBox) continue;
                    Pastikan(c.Left >= 0 && c.Top >= 0
                        && c.Right <= c.Parent.ClientSize.Width + 1
                        && c.Bottom <= c.Parent.ClientSize.Height + 1,
                        "Kontrol keluar batas induk: " + c.Name + " (" + c.Text + ")");
                }

                // Semua parameter garis & lingkaran wajib berupa Slider (TrackBar) bounded 0..200.
                TrackBar[] sliders = SemuaKontrol(form).OfType<TrackBar>().ToArray();
                Pastikan(sliders.Length == 7, "Harus ada tepat 7 slider (4 garis + 3 lingkaran).");
                foreach (TrackBar s in sliders)
                    Pastikan(s.Minimum == 0 && s.Maximum <= Program.BatasMaksKoordinat,
                        "Slider keluar batas kanvas: " + s.Name);

                // Pastikan ke-6 kanvas tersedia dan sudah tergambar langsung (real-time awal).
                PictureBox[] kanvas = SemuaKontrol(form).OfType<PictureBox>().ToArray();
                Pastikan(kanvas.Length == 6, "Harus ada 6 kanvas algoritma.");
                foreach (PictureBox p in kanvas)
                    Pastikan(p.Image is Bitmap, "Kanvas belum dirender: " + p.Name);

                SimpanForm(form, Path.Combine(folder, "01-tampilan-awal-enam-algoritma.png"));

                // Uji garis curam / vertikal real-time via slider.
                TrackBar sx1 = sliders.Single(s => s.Name == "X1");
                TrackBar sy1 = sliders.Single(s => s.Name == "Y1");
                TrackBar sx2 = sliders.Single(s => s.Name == "X2");
                TrackBar sy2 = sliders.Single(s => s.Name == "Y2");
                sx1.Value = 60; sy1.Value = 185; sx2.Value = 60; sy2.Value = 15;
                SimpanForm(form, Path.Combine(folder, "02-slider-garis-vertikal.png"));

                // Uji ekstrem slider garis (sudut ke sudut).
                sx1.Value = 0; sy1.Value = 0; sx2.Value = 200; sy2.Value = 200;
                sx1.Value = 200; sy1.Value = 0; sx2.Value = 0; sy2.Value = 200;

                // Uji ekstrem slider lingkaran: dorong pusat ke tepi saat radius besar -> radius wajib auto-clamp & tidak crash.
                TrackBar scx = sliders.Single(s => s.Name == "PusatX");
                TrackBar scy = sliders.Single(s => s.Name == "PusatY");
                TrackBar sr = sliders.Single(s => s.Name == "Radius");
                scx.Value = 100; scy.Value = 100; sr.Value = 90;
                SimpanForm(form, Path.Combine(folder, "03-slider-lingkaran-besar.png"));

                scx.Value = 25; scy.Value = 30;
                Pastikan(sr.Maximum == 25 && sr.Value == 25,
                    "Radius slider wajib auto-clamp saat pusat mendekati tepi kanvas.");
                SimpanForm(form, Path.Combine(folder, "04-validasi-batas-lingkaran.png"));

                // Uji sudut paling ekstrem (0, 0) dan (200, 200) -> tidak boleh crash!
                scx.Value = 0; scy.Value = 0;
                Pastikan(sr.Maximum == 0 && sr.Value == 0, "Sudut (0,0) wajib membatasi radius ke 0.");
                scx.Value = 200; scy.Value = 200;
                Pastikan(sr.Maximum == 0 && sr.Value == 0, "Sudut (200,200) wajib membatasi radius ke 0.");

                // Kembalikan ke tampilan representatif.
                sx1.Value = 20; sy1.Value = 35; sx2.Value = 180; sy2.Value = 165;
                scx.Value = 100; scy.Value = 100; sr.Value = 75;
                SimpanForm(form, Path.Combine(folder, "05-tampilan-lengkap.png"));

                kasus += 15;
                form.Close();
            }
        }

        [STAThread]
        private static int Main(string[] args)
        {
            string folder = args.Length == 1
                ? args[0]
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Dokumentasi");
            Directory.CreateDirectory(folder);
            using (var penulis = new StreamWriter(Path.Combine(folder, "hasil-uji.txt")))
            {
                Console.SetOut(penulis);
                try
                {
                    UjiGaris(Algoritma.GarisDasar, "Garis Dasar");
                    UjiGaris(Algoritma.GarisDda, "Garis DDA");
                    UjiGaris(Algoritma.GarisBresenham, "Garis Bresenham");
                    UjiLingkaran(Algoritma.LingkaranDasar, "Lingkaran Dasar");
                    UjiLingkaran(Algoritma.LingkaranPolar, "Lingkaran Polar");
                    UjiLingkaran(Algoritma.LingkaranBresenham, "Lingkaran Bresenham");
                    UjiBatasKanvas();
                    UjiGuiDanDokumentasi(folder);
                    Console.WriteLine("LULUS: " + kasus + " kasus uji algoritma, validasi batas kanvas, slider ekstrem, dan 5 screenshot GUI.");
                    return 0;
                }
                catch (Exception e)
                {
                    Console.WriteLine("GAGAL: " + e);
                    return 1;
                }
            }
        }
    }
}
