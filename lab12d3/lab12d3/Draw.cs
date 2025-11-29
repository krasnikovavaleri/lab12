using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace lab12d3
{
    internal class Draw
    {
        // k = [A1, σ1^2, x01, A2, σ2^2, x02]
        double[] k = { 79.0, 0.005, 127.0, 38.0, 0.004, 103.0 };
        int iterCount = 0;

        public void Run(DataGridView dgvExp, int ngr, PictureBox pb, DataGridView dgvRes)
        {
            int n = dgvExp.Rows.Count;
            if (n < 2)
                throw new Exception("Має бути хоча б 2 точки експерименту.");

            double[] Xe = new double[n];
            double[] Ye = new double[n];

            for (int i = 0; i < n; i++)
            {
                object vx = dgvExp.Rows[i].Cells[0].Value;
                object vy = dgvExp.Rows[i].Cells[1].Value;

                if (vx == null || vy == null || vx.ToString() == "" || vy.ToString() == "")
                    throw new Exception("Є порожні клітинки в таблиці експерименту.");

                Xe[i] = Convert.ToDouble(vx);
                Ye[i] = Convert.ToDouble(vy);
            }

            NewtonMethod(Xe, Ye);
            FillResults(dgvRes, Xe, Ye);
            DrawGraph(pb, Xe, Ye, ngr);
        }

        private void FillResults(DataGridView dgvRes, double[] Xe, double[] Ye)
        {
            dgvRes.Rows.Clear();
            dgvRes.Columns.Clear();

            dgvRes.Columns.Add("Param", "Параметр");
            dgvRes.Columns.Add("Val", "Значення");

            dgvRes.Rows.Add("A1", k[0].ToString("F8"));
            dgvRes.Rows.Add("σ1²", k[1].ToString("F8"));
            dgvRes.Rows.Add("x01", k[2].ToString("F8"));
            dgvRes.Rows.Add("A2", k[3].ToString("F8"));
            dgvRes.Rows.Add("σ2²", k[4].ToString("F8"));
            dgvRes.Rows.Add("x02", k[5].ToString("F8"));
            dgvRes.Rows.Add("Z", CalculateZ(Xe, Ye).ToString("F8"));
            dgvRes.Rows.Add("Ітерацій", iterCount.ToString());
        }

        private double Model(double x)
        {
            return k[0] * Math.Exp(-k[1] * (x - k[2]) * (x - k[2])) +
                   k[3] * Math.Exp(-k[4] * (x - k[5]) * (x - k[5]));
        }

        private void NewtonMethod(double[] xe, double[] ye)
        {
            iterCount = 0;
            const int maxIter = 300;
            const double tol = 1e-8;
            const double alpha = 0.7; // демпфуючий коефіцієнт

            for (; iterCount < maxIter; iterCount++)
            {
                double[,] J = new double[6, 6];
                double[] F = new double[6];

                // Формуємо систему J * dk = F
                for (int i = 0; i < xe.Length; i++)
                {
                    double x = xe[i];
                    double diff = Model(x) - ye[i];

                    double e1 = Math.Exp(-k[1] * (x - k[2]) * (x - k[2]));
                    double e2 = Math.Exp(-k[4] * (x - k[5]) * (x - k[5]));

                    double[] d = new double[6];
                    d[0] = e1;
                    d[1] = -(x - k[2]) * (x - k[2]) * e1 * k[0];
                    d[2] = 2 * k[1] * (x - k[2]) * e1 * k[0];
                    d[3] = e2;
                    d[4] = -(x - k[5]) * (x - k[5]) * e2 * k[3];
                    d[5] = 2 * k[4] * (x - k[5]) * e2 * k[3];

                    for (int p = 0; p < 6; p++)
                    {
                        F[p] += diff * d[p];
                        for (int q = 0; q < 6; q++)
                            J[p, q] += d[p] * d[q];
                    }
                }

                double[] dk = new double[6];

                if (!Gauss(J, F, dk))
                    break;

                double s = 0.0;
                for (int i = 0; i < 6; i++)
                {
                    k[i] -= alpha * dk[i]; // демпфування
                    s += dk[i] * dk[i];
                }

                if (Math.Sqrt(s) < tol)
                    break;
            }
        }

        private bool Gauss(double[,] A, double[] B, double[] X)
        {
            int n = X.Length;

            for (int i = 0; i < n; i++)
            {
                int max = i;
                for (int r = i + 1; r < n; r++)
                    if (Math.Abs(A[r, i]) > Math.Abs(A[max, i])) max = r;

                if (Math.Abs(A[max, i]) < 1e-12)
                    return false;

                if (max != i)
                {
                    for (int j = i; j < n; j++)
                    {
                        double t = A[i, j];
                        A[i, j] = A[max, j];
                        A[max, j] = t;
                    }
                    double tb = B[i];
                    B[i] = B[max];
                    B[max] = tb;
                }

                for (int r = i + 1; r < n; r++)
                {
                    double f = A[r, i] / A[i, i];
                    for (int c = i; c < n; c++)
                        A[r, c] -= f * A[i, c];
                    B[r] -= f * B[i];
                }
            }

            for (int i = n - 1; i >= 0; i--)
            {
                double s = B[i];
                for (int c = i + 1; c < n; c++)
                    s -= A[i, c] * X[c];
                X[i] = s / A[i, i];
            }

            return true;
        }

        private double CalculateZ(double[] xe, double[] ye)
        {
            double s = 0;
            for (int i = 0; i < xe.Length; i++)
            {
                double d = Model(xe[i]) - ye[i];
                s += d * d;
            }
            return s;
        }

        // Графік з сіткою та осями "як в методичці"
        private void DrawGraph(PictureBox pb, double[] xe, double[] ye, int ngr)
        {
            int W = pb.Width;
            int H = pb.Height;
            int L = 40; // відступи

            Bitmap bmp = new Bitmap(W, H);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = SmoothingMode.AntiAlias;

                double minx = xe.Min();
                double maxx = xe.Max();

                double miny = ye.Min();
                double maxy = ye.Max();

                // врахуємо також модель, щоб крива не "вилазила" за межі
                int sampleN = Math.Max(ngr, xe.Length);
                double stepS = (maxx - minx) / (sampleN - 1);
                for (int i = 0; i < sampleN; i++)
                {
                    double x = minx + i * stepS;
                    double ym = Model(x);
                    if (ym < miny) miny = ym;
                    if (ym > maxy) maxy = ym;
                }

                if (Math.Abs(maxx - minx) < 1e-12) maxx = minx + 1;
                if (Math.Abs(maxy - miny) < 1e-12)
                {
                    maxy += 1;
                    miny -= 1;
                }

                double kx = (W - 2.0 * L) / (maxx - minx);
                double ky = (H - 2.0 * L) / (miny - maxy); // знак міняє вісь Y

                double zx = (W * minx - L * (minx + maxx)) / (minx - maxx);
                double zy = (H * maxy - L * (miny + maxy)) / (maxy - miny);

                Func<double, int> SX = x => (int)Math.Round(kx * x + zx);
                Func<double, int> SY = y => (int)Math.Round(ky * y + zy);

                // положення осей
                double gx, gy;
                if (minx * maxx <= 0) gx = 0;
                else if (minx > 0) gx = minx;
                else gx = maxx;

                if (miny * maxy <= 0) gy = 0;
                else if (miny > 0) gy = miny;
                else gy = maxy;

                int krokx = (int)((W - 2 * L) / 10.0);
                int kroky = (int)((H - 2 * L) / 10.0);

                int axisYpix = SY(gy);
                int axisXpix = SX(gx);

                // сітка
                using (Pen gridPen = new Pen(Color.LightGray))
                {
                    gridPen.DashStyle = DashStyle.Dot;

                    for (int i = 0; i <= 10; i++)
                    {
                        int y1 = axisYpix - i * kroky;
                        int y2 = axisYpix + i * kroky;
                        g.DrawLine(gridPen, L, y1, W - L, y1);
                        g.DrawLine(gridPen, L, y2, W - L, y2);

                        int x1 = axisXpix + i * krokx;
                        int x2 = axisXpix - i * krokx;
                        g.DrawLine(gridPen, x1, L, x1, H - L);
                        g.DrawLine(gridPen, x2, L, x2, H - L);
                    }
                }

                // осі
                using (Pen axisPen = new Pen(Color.Blue, 2))
                {
                    g.DrawLine(axisPen, L, axisYpix, W - L, axisYpix);      // OX
                    g.DrawLine(axisPen, axisXpix, L, axisXpix, H - L);      // OY
                }

                // підписи
                double krx = (maxx - minx) / 10.0;
                double kry = (maxy - miny) / 10.0;
                double xx = minx;
                double yy2 = maxy;

                using (Font f = new Font("Arial", 8))
                {
                    for (int i = 0; i <= 10; i++)
                    {
                        g.DrawString(Math.Round(xx, 1).ToString(),
                            f, Brushes.Black, L + i * krokx - 10, axisYpix + 4);

                        g.DrawString(Math.Round(yy2, 1).ToString(),
                            f, Brushes.Black, axisXpix + 4, L + i * kroky - 6);

                        xx += krx;
                        yy2 -= kry;
                    }
                }

                // точки експерименту
                for (int i = 0; i < xe.Length; i++)
                {
                    int x = SX(xe[i]);
                    int y = SY(ye[i]);
                    g.DrawRectangle(new Pen(Color.Blue, 2), x - 3, y - 3, 6, 6);


                }

                // крива моделі
                using (Pen curvePen = new Pen(Color.Red, 2))
                {
                    double h = (maxx - minx) / (ngr - 1);
                    double px = minx;
                    double py = Model(px);

                    for (int i = 1; i < ngr; i++)
                    {
                        double cx = minx + i * h;
                        double cy = Model(cx);
                        g.DrawLine(curvePen, SX(px), SY(py), SX(cx), SY(cy));
                        px = cx;
                        py = cy;
                    }
                }
            }

            if (pb.Image != null)
                pb.Image.Dispose();

            pb.Image = bmp;
        }
    }
}


