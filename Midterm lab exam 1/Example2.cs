using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Midterm_lab_exam_1
{
    public partial class Example2 : Form
    {
        public Example2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double price, computed_discount;
            const double discount = 0.20D;
            try
            {
                price = Convert.ToDouble(priceTxtbox.Text);
                if (price >= 2500)
                {
                    computed_discount = price * discount;
                    discountTxtbox.Text = computed_discount.ToString("c");
                }
            }
            catch
            {
                MessageBox.Show("Input data for price is invalid!");
                priceTxtbox.Clear();
                priceTxtbox.Focus();
            }

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            priceTxtbox.Clear();
            discountTxtbox.Clear();
            priceTxtbox.Focus();
        }

        private void priceTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
