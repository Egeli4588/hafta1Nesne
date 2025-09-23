using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace uygulama2_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnMesaj_Click(object sender, EventArgs e)
        {
            txtGiris.Text = "10 NTP Hoşgeldin";
            // txtGiris.Text==> txtGiris nesnenin name ,Textözelliğine atama yapıyoruz ne mesajı yazmışsak onu atıyoruz.
            btnMesaj.Text = "Değiştirdim";
            txtGiris.ForeColor = Color.Red; //Yazı rengini kırmızı yapar.
            txtGiris.Enabled = false; //Nesneyi pasifleştirir. Artık metin girişi yapılamaz.
            txtMetin.Visible = false; //Nesneyi görünmez hâle getirir.
            txtGiris.Font = new Font("Broadway", 16); //Yazı tipi ve boyutu değişir.

        }
    }
}
