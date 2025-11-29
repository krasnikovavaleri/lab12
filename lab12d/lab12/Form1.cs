using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab12
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
        // Кнопка "Побудувати"
        private void button1_Click(object sender, EventArgs e)
        {
            double al = double.Parse(textBox1.Text);
            double bl = double.Parse(textBox2.Text);
            int ne = int.Parse(textBox3.Text);
            double k = double.Parse(textBox4.Text);

            Draw d = new Draw();
            d.Build(al, bl, ne, k, pictureBox1);
        }

        // Кнопка "Завершити"
        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Дійсно бажаєте вийти?", "Вихід", MessageBoxButtons.YesNo) == DialogResult.Yes)
                Close();
        }
    }
}
