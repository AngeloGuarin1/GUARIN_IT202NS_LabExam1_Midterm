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
    public partial class Example4 : Form
    {
        public Example4()
        {
            InitializeComponent();
        }

        private void Example4_Load(object sender, EventArgs e)
        {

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
                else
                {
                    computed_discount = (price * 0.12);
                    discountTxtbox.Text = computed_discount.ToString("c");
                }
            }
            catch(Exception) 
            {
                MessageBox.Show("Input data for price is invalid!");
                priceTxtbox.Clear();
                priceTxtbox.Focus();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            priceTxtbox.Clear();
            discountTxtbox.Clear();
            priceTxtbox.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
