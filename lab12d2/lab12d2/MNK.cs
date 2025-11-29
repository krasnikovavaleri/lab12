using System;

namespace lab12d2
{
    class MNK
    {
        private double[] Solve(double[,] A, double[] B, int m)
        {
            for (int k = 0; k < m; k++)
            {
                double max = Math.Abs(A[k, k]);
                int index = k;
                for (int i = k + 1; i < m; i++)
                    if (Math.Abs(A[i, k]) > max) { max = Math.Abs(A[i, k]); index = i; }

                if (index != k)
                {
                    for (int j = 0; j < m; j++)
                    {
                        double tmp = A[k, j]; A[k, j] = A[index, j]; A[index, j] = tmp;
                    }
                    double tmpB = B[k]; B[k] = B[index]; B[index] = tmpB;
                }

                for (int i = k; i < m; i++)
                {
                    double tmp = A[i, k];
                    for (int j = 0; j < m; j++) A[i, j] /= tmp;
                    B[i] /= tmp;
                }

                for (int i = k + 1; i < m; i++)
                {
                    double tmp = A[i, k];
                    for (int j = 0; j < m; j++) A[i, j] -= A[k, j] * tmp;
                    B[i] -= B[k] * tmp;
                }
            }

            double[] a = new double[m];
            for (int i = m - 1; i >= 0; i--)
            {
                a[i] = B[i];
                for (int j = i + 1; j < m; j++) a[i] -= A[i, j] * a[j];
            }
            return a;
        }

        public double[] PolynomialFit(double[] x, double[] y, int n, int m)
        {
            double[,] A = new double[m, m];
            double[] B = new double[m];

            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    double s = 0;
                    for (int k = 0; k < n; k++) s += Math.Pow(x[k], i + j);
                    A[i, j] = s;
                }

                double s2 = 0;
                for (int k = 0; k < n; k++) s2 += y[k] * Math.Pow(x[k], i);
                B[i] = s2;
            }

            return Solve(A, B, m);
        }

        public double PolyValue(double[] a, int m, double x)
        {
            double s = 0;
            for (int i = 0; i < m; i++) s += a[i] * Math.Pow(x, i);
            return s;
        }
    }
}
