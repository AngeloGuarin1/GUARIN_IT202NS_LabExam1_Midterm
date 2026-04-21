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
    public partial class Example1 : Form
    {
        public Example1()
        {
            InitializeComponent();
        }

        private void Example1_Load(object sender, EventArgs e)
        {
            usernameTxtbox.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username, password;
            password = "angelo";
            username = "angelo";
            if (username == username && passwordTxtbox.Text == password)
            { 
                MessageBox.Show("Login successful!");
                MainForm adminfrm = new MainForm();
                adminfrm.Show();
                this.Hide();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
