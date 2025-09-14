using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Envanter
{
    public partial class zimmetsil : Form
    {
        public zimmetsil()
        {
            InitializeComponent();
        }
        OleDbConnection baglanti = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0; Data Source=" + Application.StartupPath + "\\Envanter.accdb;Jet OLEDB:Database Password=2020040022;");


        private void zimmetsil_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            baglanti.Open();
            OleDbCommand komut = new OleDbCommand("select * from zimmet where barkodno='" + textBox1.Text + "'", baglanti);
            OleDbDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {

                textBox2.Text = oku["adi"].ToString();
                textBox3.Text = oku["soyadi"].ToString();
                textBox4.Text = oku["marka"].ToString();
                textBox5.Text = oku["model"].ToString();
                textBox6.Text = oku["serino"].ToString();
                textBox7.Text = oku["adet"].ToString();
                //textBox8.Text = oku["adet"].ToString();

            }
            baglanti.Close();
        }
        int a, b, c;
        private void button1_Click(object sender, EventArgs e)
        {

            a = Convert.ToInt32(textBox7.Text);



            baglanti.Open();
            OleDbCommand komut2 = new OleDbCommand("select * from urun where barkodno='" + textBox1.Text + "'", baglanti);
            OleDbDataReader oku2 = komut2.ExecuteReader();
            while (oku2.Read())
            {
                b = Convert.ToInt32(oku2["adet"].ToString());
                c = b + a;

            }
            baglanti.Close();

            baglanti.Open();
            OleDbCommand komut3 = new OleDbCommand("update urun set adet= '" + c + "' where barkodno='" + textBox1.Text + "'", baglanti);
            komut3.ExecuteNonQuery();
            baglanti.Close();
            DialogResult durum;
            durum = MessageBox.Show("ZİMMETİ KALDIRMAK İSTEDİĞİNİZDEN EMİNMİSİNİZ?", "!!!DİKKAT!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (durum == DialogResult.Yes)
            {
                baglanti.Open();
                OleDbCommand komut = new OleDbCommand("delete from zimmet where barkodno='" + textBox1.Text + "'", baglanti);
                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("ZİMMET KALDIRILDI");
                // label4.Text = textBox1.Text + "nolu ürün sistemden kaldırıldı";
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();
                textBox6.Clear();
                textBox7.Clear();
                //textBox8.Clear();
            }
        }
    }
}