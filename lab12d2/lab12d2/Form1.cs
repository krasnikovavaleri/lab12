using System;
using System.Globalization;
using System.Windows.Forms;

namespace lab12d2
{
    public partial class Form1 : Form
    {
        double[] x = new double[1000];
        double[] y = new double[1000];

        public Form1()
        {
            InitializeComponent();

            // Колонки DataGridView
            if (dataGridView1.ColumnCount == 0)
            {
                dataGridView1.ColumnCount = 2;
                dataGridView1.Columns[0].HeaderText = "Xe";
                dataGridView1.Columns[1].HeaderText = "Ye";
            }

            dataGridView1.AllowUserToAddRows = false; // Забороняємо додавати рядки вручну
            dataGridView1.RowHeadersVisible = false;

            // Порожня таблиця на початку
            dataGridView1.Rows.Clear();
            textBox3.Text = "";
        }

        // --- Створити порожню таблицю ---
        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text.Trim(), out int ne) || ne <= 0 || ne > 1000)
            {
                MessageBox.Show("Введіть кількість точок (1..1000).");
                return;
            }

            dataGridView1.Rows.Clear();

            // Додаємо порожні рядки
            dataGridView1.RowCount = ne;
            for (int i = 0; i < ne; i++)
            {
                dataGridView1.Rows[i].Cells[0].Value = ""; // Xe
                dataGridView1.Rows[i].Cells[1].Value = ""; // Ye
            }
        }

        // --- Апроксимація МНК ---
        private void buttonApprox_Click(object sender, EventArgs e)
        {
            int n = dataGridView1.Rows.Count;
            if (n == 0) { MessageBox.Show("Створіть або введіть дані."); return; }

            int valid = 0;
            for (int i = 0; i < n; i++)
            {
                string sx = dataGridView1.Rows[i].Cells[0].Value?.ToString().Trim() ?? "";
                string sy = dataGridView1.Rows[i].Cells[1].Value?.ToString().Trim() ?? "";

                if (string.IsNullOrWhiteSpace(sx) || string.IsNullOrWhiteSpace(sy))
                {
                    MessageBox.Show($"Рядок {i + 1} порожній.");
                    return;
                }

                bool okX = double.TryParse(sx.Replace(',', '.'), System.Globalization.NumberStyles.Float, CultureInfo.InvariantCulture, out double xi);
                bool okY = double.TryParse(sy.Replace(',', '.'), System.Globalization.NumberStyles.Float, CultureInfo.InvariantCulture, out double yi);

                if (!okX) { MessageBox.Show($"Помилка у Xe, рядок {i + 1}"); return; }
                if (!okY) { MessageBox.Show($"Помилка у Ye, рядок {i + 1}"); return; }

                x[i] = xi;
                y[i] = yi;
                valid++;
            }

            if (valid <= 1) { MessageBox.Show("Недостатньо даних."); return; }

            if (!int.TryParse(textBox3.Text.Trim(), out int degree) || degree < 2 || degree > 5)
            {
                MessageBox.Show("Введіть степінь полінома m = 2..5");
                return;
            }

            int m = degree + 1;

            MNK mnk = new MNK();
            double[] a;
            try { a = mnk.PolynomialFit(x, y, valid, m); }
            catch (Exception ex) { MessageBox.Show("Помилка МНК: " + ex.Message); return; }

            double minX = double.MaxValue, maxX = double.MinValue;
            double minY = double.MaxValue, maxY = double.MinValue;
            for (int i = 0; i < valid; i++)
            {
                minX = Math.Min(minX, x[i]); maxX = Math.Max(maxX, x[i]);
                minY = Math.Min(minY, y[i]); maxY = Math.Max(maxY, y[i]);
            }

            double dx = maxX - minX; if (dx == 0) dx = 1;
            double dy = maxY - minY; if (dy == 0) dy = 1;
            minX -= dx * 0.1; maxX += dx * 0.1;
            minY -= dy * 0.15; maxY += dy * 0.15;

            Draw dr = new Draw();
            dr.PrepareGrid(minX, maxX, minY, maxY, pictureBox1);
            dr.DrawPoints(x, y, valid, pictureBox1);
            dr.DrawCurve(t => mnk.PolyValue(a, m, t), minX, maxX, 500, pictureBox1);

            string msg = "Коефіцієнти полінома:\n";
            for (int i = 0; i < m; i++) msg += $"a[{i}] = {a[i]:G6}\n";
            MessageBox.Show(msg, "Результат МНК");
        }
    }
}
