using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace lab12
{
    class Draw
    {
        double kx, ky, zx, zy; // масштабування
        double minx = -1, maxx = 1;
        double miny = -1, maxy = 1;

        // ---------------- ПОЛЯРНА ТРОЯНДА r = cos(kφ) ----------------
        private void PolarRose(double phi, double k, out double x, out double y)
        {
            double r = Math.Cos(k * phi);
            x = r * Math.Cos(phi);
            y = r * Math.Sin(phi);
        }

        // ---------------- ГОЛОВНИЙ МЕТОД ----------------
        public void Build(double al, double bl, int ne, double k, PictureBox pb)
        {
            Graphics g = pb.CreateGraphics();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            int W = pb.Width;
            int H = pb.Height;
            int L = 40; // відступ, як у викладача

            // ---------------- Масштабування ----------------
            kx = (W - 2 * L) / (maxx - minx);
            ky = (H - 2 * L) / (miny - maxy);
            zx = (W * minx - L * (minx + maxx)) / (minx - maxx);
            zy = (H * maxy - L * (miny + maxy)) / (maxy - miny);

            // ---------------- Малюємо сітку ----------------
            Pen grid = new Pen(Color.Green);
            grid.DashStyle = DashStyle.Dot;

            int krokX = (W - 2 * L) / 10;
            int krokY = (H - 2 * L) / 10;

            for (int i = 0; i <= 10; i++)
            {
                // горизонтальні
                int y = L + i * krokY;
                g.DrawLine(grid, L, y, W - L, y);

                // вертикальні
                int x = L + i * krokX;
                g.DrawLine(grid, x, L, x, H - L);
            }

            // ---------------- Осі ----------------
            Pen axis = new Pen(Color.Red, 2);

            int x0 = (int)Math.Round(kx * 0 + zx);
            int y0 = (int)Math.Round(ky * 0 + zy);

            g.DrawLine(axis, L, y0, W - L, y0); // X
            g.DrawLine(axis, x0, L, x0, H - L); // Y

            // ---------------- Підписи ----------------
            Font f = new Font("Arial", 8);

            for (int i = 0; i <= 10; i++)
            {
                double xv = minx + i * (maxx - minx) / 10;
                double yv = maxy - i * (maxy - miny) / 10;

                int xx = L + i * krokX;
                int yy = L + i * krokY;

                g.DrawString(xv.ToString("0.0"), f, Brushes.Black, xx - 10, y0 + 5);
                g.DrawString(yv.ToString("0.0"), f, Brushes.Black, x0 + 5, yy - 5);
            }

            // ---------------- Малюємо троянду ----------------
            Pen rose = new Pen(Color.Blue, 2);

            double h = (bl - al) / ne;

            double prevX = 0, prevY = 0;
            bool first = true;

            for (int i = 0; i <= ne; i++)
            {
                double phi = al + h * i;

                PolarRose(phi, k, out double xx, out double yy);

                // Перехід до екранних координат
                int xp = (int)Math.Round(kx * xx + zx);
                int yp = (int)Math.Round(ky * yy + zy);

                if (!first)
                {
                    g.DrawLine(rose, (float)prevX, (float)prevY, xp, yp);
                }

                prevX = xp;
                prevY = yp;
                first = false;

                Thread.Sleep(5); // плавне малювання, як у викладача
            }
        }
    }
}