using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace uygulama1_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            pictureBox1.Show();
            label1.Text = "linux görseli açıldı";
        }

        private void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Hide();
        }
    }
}
