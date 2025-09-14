using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Envanter
{
    public partial class urunsil : Form
    {
        public urunsil()
        {
            InitializeComponent();
        }
        OleDbConnection baglanti = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0; Data Source=" + Application.StartupPath + "\\Envanter.accdb;Jet OLEDB:Database Password=2020040022;");
        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult durum;
            durum = MessageBox.Show("ÜRÜNÜ SİLMEK İSTEDİĞİNİZDEN EMİNMİSİNİZ?", "!!!DİKKAT!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (durum == DialogResult.Yes)
            {
                baglanti.Open();
                OleDbCommand komut = new OleDbCommand("delete from urun where barkodno='" + textBox1.Text + "'", baglanti);
                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("ÜRÜN KALDIRILDI");
                // label4.Text = textBox1.Text + "nolu ürün sistemden kaldırıldı";
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();
                textBox6.Clear();
                textBox7.Clear();
                textBox8.Clear();

            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            baglanti.Open();
            OleDbCommand komut = new OleDbCommand("select * from urun where barkodno='" + textBox1.Text + "'", baglanti);
            OleDbDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {


                textBox2.Text = oku["kategori"].ToString();
                textBox3.Text = oku["marka"].ToString();
                textBox4.Text = oku["model"].ToString();
                textBox5.Text = oku["urunadi"].ToString();
                textBox6.Text = oku["serino"].ToString();
                textBox7.Text = oku["yeri"].ToString();
                textBox8.Text = oku["adet"].ToString();

            }
            baglanti.Close();
        }

        private void urunsil_Load(object sender, EventArgs e)
        {

        }
    }
}
