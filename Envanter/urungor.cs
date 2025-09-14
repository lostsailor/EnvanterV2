using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Envanter
{
    public partial class urungor : Form
    {
        public urungor()
        {
            InitializeComponent();
        }
        OleDbConnection baglanti = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0; Data Source=" + Application.StartupPath + "\\Envanter.accdb;Jet OLEDB:Database Password=2020040022;");
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            baglanti.Open();
            OleDbCommand komut = new OleDbCommand("select * from urun where barkodno='" + textBox1.Text + "'", baglanti);
            OleDbDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {

                pictureBox1.ImageLocation = oku["resim"].ToString();
                //textBox2.Text = oku["kategori"].ToString();
                //textBox3.Text = oku["marka"].ToString();
                //textBox3.Text = oku["model"].ToString();
                textBox3.Text = oku["urunadi"].ToString();
                //textBox6.Text = oku["serino"].ToString();
                //textBox7.Text = oku["yeri"].ToString();
                textBox2.Text = oku["adet"].ToString();

            }
            baglanti.Close();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
