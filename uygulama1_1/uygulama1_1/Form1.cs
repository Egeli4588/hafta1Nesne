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

        private void Button2_Click(object sender, EventArgs e)
        {

            pictureBox2.Show();
            label2.Text = "REsim yüklendi";
        }

        private void CheckBox2_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox2.Hide();
        }



        private void Button3_Click_1(object sender, EventArgs e)
        {
            myList.Items.Add(mesajTxt.Text);
            mesajTxt.Text = "";

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Program başlatılıyor");
        }


    }
}
