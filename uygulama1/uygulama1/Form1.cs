using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace uygulama1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            lblMesaj.Text = "Ben şimdi sana koddan eriştim";
           
        }

        private void BtnGizle_Click(object sender, EventArgs e)
        {
            btnGiris.Hide();
            lblMesaj.Hide();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Pizza");
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Hamburger");
        }
    }
}
