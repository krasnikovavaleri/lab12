using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace lab12d2
{
    class Draw
    {
        double kx, ky;
        double zx, zy;
        double minx, maxx, miny, maxy;
        int margin = 50;

        public void PrepareGrid(double minX, double maxX, double minY, double maxY, PictureBox pb)
        {
            minx = minX; maxx = maxX;
            miny = minY; maxy = maxY;

            Graphics g = pb.CreateGraphics();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            int W = pb.Width;
            int H = pb.Height;

            kx = (W - 2 * margin) / (maxx - minx);
            ky = (H - 2 * margin) / (maxy - miny);

            zx = margin - kx * minx;
            zy = margin + ky * maxy;

            Pen grid = new Pen(Color.LightGray) { DashStyle = DashStyle.Dot };

            int steps = 10;
            for (int i = 0; i <= steps; i++)
            {
                // Горизонтальні лінії
                double yVal = miny + i * (maxy - miny) / steps;
                g.DrawLine(grid, margin, Yscr(yVal), W - margin, Yscr(yVal));
                // Вертикальні лінії
                double xVal = minx + i * (maxx - minx) / steps;
                g.DrawLine(grid, Xscr(xVal), margin, Xscr(xVal), H - margin);
            }

            // Ось X
            Pen axis = new Pen(Color.Black, 2);
            g.DrawLine(axis, margin, Yscr(0), W - margin, Yscr(0));
            // Ось Y
            g.DrawLine(axis, Xscr(0), margin, Xscr(0), H - margin);

            // Мітки на осях
            Font f = new Font("Arial", 8);
            Brush b = Brushes.Black;

            for (int i = 0; i <= steps; i++)
            {
                double xVal = minx + i * (maxx - minx) / steps;
                double yVal = miny + i * (maxy - miny) / steps;

                g.DrawString(xVal.ToString("0.##"), f, b, Xscr(xVal) - 10, Yscr(0) + 5);
                g.DrawString(yVal.ToString("0.##"), f, b, Xscr(0) - 35, Yscr(yVal) - 7);
            }
        }

        private int Xscr(double x) => (int)(kx * x + zx);
        private int Yscr(double y) => (int)(-ky * y + zy); // інвертовано Y

        public void DrawPoints(double[] x, double[] y, int n, PictureBox pb)
        {
            Graphics g = pb.CreateGraphics();
            Pen p = new Pen(Color.Red, 2);
            for (int i = 0; i < n; i++)
                g.DrawRectangle(p, Xscr(x[i]) - 3, Yscr(y[i]) - 3, 6, 6);
        }

        public void DrawCurve(Func<double, double> f, double a, double b, int N, PictureBox pb)
        {
            Graphics g = pb.CreateGraphics();
            Pen p = new Pen(Color.Blue, 2);

            double h = (b - a) / N;
            double prevX = Xscr(a);
            double prevY = Yscr(f(a));

            for (double t = a; t <= b; t += h)
            {
                double xx = Xscr(t);
                double yy = Yscr(f(t));

                g.DrawLine(p, (float)prevX, (float)prevY, (float)xx, (float)yy);

                prevX = xx;
                prevY = yy;
            }
        }
    }
}

