using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace uygulama2_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_MouseMove(object sender, MouseEventArgs e)
        {

        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {

        }
        private void button1_MouseLeave_1(object sender, EventArgs e)
        {
            MessageBox.Show("Mouse Butonun üzerimde değildir");
        }

        private void button1_MouseHover(object sender, EventArgs e)
        {
            MessageBox.Show("seçili hale geldi");
        }


        /*  private void button1_MouseMove_1(object sender, MouseEventArgs e)
         {
             MessageBox.Show("Mouse Butonun üzerimdedir");
         } */
    }
}
