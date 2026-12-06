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
                throw new ArgumentOutOfRangeException("ukuranKanvas");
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
            return new ParameterLingkaran
            {
                PusatX = x,
                PusatY = y,
                Radius = Math.Max(0, Math.Min(r, maxR)),
                RadiusMaksimum = maxR
            };
        }

        internal static List<Point> GarisDasar(int x1, int y1, int x2, int y2)
        {
            var titik = new List<Point>();
            int dx = x2 - x1;
            int dy = y2 - y1;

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
                double invM = (double)dx / dy;
                for (int i = 0; i <= Math.Abs(dy); i++)
                {
                    int y = y1 + i * arah;
                    titik.Add(new Point(Bulatkan(x1 + invM * (y - y1)), y));
                }
            }
            return titik;
        }

        internal static List<Point> GarisDda(int x1, int y1, int x2, int y2)
        {
            var titik = new List<Point>();
            int dx = x2 - x1;
            int dy = y2 - y1;
            int langkah = Math.Max(Math.Abs(dx), Math.Abs(dy));
            if (langkah == 0)
            {
                titik.Add(new Point(x1, y1));
                return titik;
            }

            double stepX = (double)dx / langkah;
            double stepY = (double)dy / langkah;
            double x = x1;
            double y = y1;
            for (int i = 0; i <= langkah; i++)
            {
                titik.Add(new Point(Bulatkan(x), Bulatkan(y)));
                x += stepX;
                y += stepY;
            }
            titik[titik.Count - 1] = new Point(x2, y2);
            return titik;
        }

        internal static List<Point> GarisBresenham(int x1, int y1, int x2, int y2)
        {
            var titik = new List<Point>();
            int dx = Math.Abs(x2 - x1);
            int dy = -Math.Abs(y2 - y1);
            int sx = x1 < x2 ? 1 : -1;
            int sy = y1 < y2 ? 1 : -1;
            int err = dx + dy;

            while (true)
            {
                titik.Add(new Point(x1, y1));
                if (x1 == x2 && y1 == y2)
                    break;
                int e2 = 2 * err;
                if (e2 >= dy)
                {
                    err += dy;
                    x1 += sx;
                }
                if (e2 <= dx)
                {
                    err += dx;
                    y1 += sy;
                }
            }
            return titik;
        }

        internal static List<Point> LingkaranDasar(int xc, int yc, int r)
        {
            CekRadius(r);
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
            CekRadius(r);
            var titik = new List<Point>();
            if (r == 0)
            {
                titik.Add(new Point(xc, yc));
                return titik;
            }

            int langkah = (int)Math.Ceiling(Math.PI * r);
            for (int i = 0; i <= langkah; i++)
            {
                double sudut = (Math.PI / 2) * i / langkah;
                int x = Bulatkan(r * Math.Cos(sudut));
                int y = Bulatkan(r * Math.Sin(sudut));
                titik.Add(new Point(xc + x, yc + y));
                titik.Add(new Point(xc - x, yc + y));
                titik.Add(new Point(xc + x, yc - y));
                titik.Add(new Point(xc - x, yc - y));
            }
            return titik;
        }

        internal static List<Point> LingkaranBresenham(int xc, int yc, int r)
        {
            CekRadius(r);
            var titik = new List<Point>();
            int x = 0;
            int y = r;
            int d = 3 - 2 * r;
            while (x <= y)
            {
                PlotSimetri(titik, xc, yc, x, y);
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

        private static void PlotSimetri(List<Point> titik, int xc, int yc, int x, int y)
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

        private static void CekRadius(int r)
        {
            if (r < 0)
                throw new ArgumentOutOfRangeException("r");
        }
    }
}
