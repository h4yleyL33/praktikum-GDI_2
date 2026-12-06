using System;
using System.Collections.Generic;
using System.Drawing;

namespace prak2
{
    internal struct ParameterLingkaran
    {
        public int PusatX;
        public int PusatY;
        public int Radius;
        public int RadiusMaksimum;
    }

    internal static class Algoritma
    {
        internal static int Bulatkan(double nilai)
        {
            return (int)Math.Round(nilai, MidpointRounding.AwayFromZero);
        }

        internal static int ClampKoordinat(int nilai, int ukuranKanvas)
        {
            if (ukuranKanvas <= 0)
                throw new ArgumentOutOfRangeException("ukuranKanvas", "Ukuran kanvas harus positif.");
            return Math.Max(0, Math.Min(ukuranKanvas - 1, nilai));
        }

        internal static int MaxRadiusDalamKanvas(int xc, int yc, int ukuranKanvas)
        {
            int x = ClampKoordinat(xc, ukuranKanvas);
            int y = ClampKoordinat(yc, ukuranKanvas);
            int maks = ukuranKanvas - 1;
            return Math.Max(0, Math.Min(Math.Min(x, maks - x), Math.Min(y, maks - y)));
        }

        internal static bool LingkaranMuat(int xc, int yc, int r, int ukuranKanvas)
        {
            return ukuranKanvas > 0 && r >= 0
                && xc - r >= 0 && yc - r >= 0
                && xc + r < ukuranKanvas && yc + r < ukuranKanvas;
        }

        internal static ParameterLingkaran ValidasiLingkaran(int xc, int yc, int r, int ukuranKanvas)
        {
            int x = ClampKoordinat(xc, ukuranKanvas);
            int y = ClampKoordinat(yc, ukuranKanvas);
            int maxR = MaxRadiusDalamKanvas(x, y, ukuranKanvas);
            int radiusAman = Math.Max(0, Math.Min(r, maxR));
            return new ParameterLingkaran
            {
                PusatX = x,
                PusatY = y,
                Radius = radiusAman,
                RadiusMaksimum = maxR
            };
        }

        internal static List<Point> GarisDasar(int x1, int y1, int x2, int y2)
        {
            var titik = new List<Point>();
            int dx = x2 - x1, dy = y2 - y1;
            // Sumbu dominan mencegah celah pada garis curam.
            if (Math.Abs(dx) >= Math.Abs(dy))
            {
                int arah = dx >= 0 ? 1 : -1;
                double m = dx == 0 ? 0 : (double)dy / dx;
                for (int i = 0; i <= Math.Abs(dx); i++)
                {
                    int x = x1 + i * arah;
                    titik.Add(new Point(x, Bulatkan(y1 + m * (x - x1))));
                }
            }
            else
            {
                int arah = dy >= 0 ? 1 : -1;
                double mBalik = (double)dx / dy;
                for (int i = 0; i <= Math.Abs(dy); i++)
                {
                    int y = y1 + i * arah;
                    titik.Add(new Point(Bulatkan(x1 + mBalik * (y - y1)), y));
                }
            }
            return titik;
        }

        internal static List<Point> GarisDda(int x1, int y1, int x2, int y2)
        {
            var titik = new List<Point>();
            int dx = x2 - x1, dy = y2 - y1;
            int langkah = Math.Max(Math.Abs(dx), Math.Abs(dy));
            if (langkah == 0)
            {
                titik.Add(new Point(x1, y1));
                return titik;
            }
            double tambahX = (double)dx / langkah, tambahY = (double)dy / langkah;
            double x = x1, y = y1;
            for (int i = 0; i <= langkah; i++)
            {
                titik.Add(new Point(Bulatkan(x), Bulatkan(y)));
                x += tambahX;
                y += tambahY;
            }
            // Hindari pergeseran titik akhir akibat pembulatan.
            titik[titik.Count - 1] = new Point(x2, y2);
            return titik;
        }

        internal static List<Point> GarisBresenham(int x1, int y1, int x2, int y2)
        {
            var titik = new List<Point>();
            int dx = Math.Abs(x2 - x1), dy = -Math.Abs(y2 - y1);
            int arahX = x1 < x2 ? 1 : -1, arahY = y1 < y2 ? 1 : -1;
            int galat = dx + dy;
            while (true)
            {
                titik.Add(new Point(x1, y1));
                if (x1 == x2 && y1 == y2)
                    break;
                int duaGalat = 2 * galat;
                if (duaGalat >= dy)
                {
                    galat += dy;
                    x1 += arahX;
                }
                if (duaGalat <= dx)
                {
                    galat += dx;
                    y1 += arahY;
                }
            }
            return titik;
        }

        internal static List<Point> LingkaranDasar(int xc, int yc, int r)
        {
            PeriksaRadius(r);
            var titik = new List<Point>();
            for (int x = -r; x <= r; x++)
            {
                int y = Bulatkan(Math.Sqrt((double)r * r - (double)x * x));
                titik.Add(new Point(xc + x, yc + y));
                titik.Add(new Point(xc + x, yc - y));
            }
            return titik;
        }

        internal static List<Point> LingkaranPolar(int xc, int yc, int r)
        {
            PeriksaRadius(r);
            var titik = new List<Point>();
            if (r == 0)
            {
                titik.Add(new Point(xc, yc));
                return titik;
            }

            // Hitung satu kuadran, lalu cerminkan ke kuadran lain.
            int langkah = (int)Math.Ceiling(Math.PI * r);
            for (int i = 0; i <= langkah; i++)
            {
                double theta = (Math.PI / 2) * i / langkah;
                int x = Bulatkan(r * Math.Cos(theta));
                int y = Bulatkan(r * Math.Sin(theta));
                titik.Add(new Point(xc + x, yc + y));
                titik.Add(new Point(xc - x, yc + y));
                titik.Add(new Point(xc + x, yc - y));
                titik.Add(new Point(xc - x, yc - y));
            }
            return titik;
        }

        internal static List<Point> LingkaranBresenham(int xc, int yc, int r)
        {
            PeriksaRadius(r);
            var titik = new List<Point>();
            int x = 0, y = r, d = 3 - 2 * r;
            while (x <= y)
            {
                TambahDelapanTitik(titik, xc, yc, x, y);
                if (d < 0)
                {
                    d += 4 * x + 6;
                }
                else
                {
                    d += 4 * (x - y) + 10;
                    y--;
                }
                x++;
            }
            return titik;
        }

        private static void TambahDelapanTitik(List<Point> titik, int xc, int yc, int x, int y)
        {
            titik.Add(new Point(xc + x, yc + y));
            titik.Add(new Point(xc - x, yc + y));
            titik.Add(new Point(xc + x, yc - y));
            titik.Add(new Point(xc - x, yc - y));
            titik.Add(new Point(xc + y, yc + x));
            titik.Add(new Point(xc - y, yc + x));
            titik.Add(new Point(xc + y, yc - x));
            titik.Add(new Point(xc - y, yc - x));
        }

        private static void PeriksaRadius(int r)
        {
            if (r < 0)
                throw new ArgumentOutOfRangeException("r", "Radius tidak boleh negatif.");
        }
    }
}
