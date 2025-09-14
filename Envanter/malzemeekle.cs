using System;
using System.Data.OleDb;
using System.Windows.Forms;


namespace Envanter
{
    public partial class malzemeekle : Form
    {
        public malzemeekle()
        {
            InitializeComponent();
        }
        OleDbConnection baglanti = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0; Data Source=" + Application.StartupPath + "\\Envanter.accdb;Jet OLEDB:Database Password=2020040022;");

        public Random rnd = new Random();

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text = rnd.Next().ToString();
        }

        private void btn_kyt_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                OleDbCommand komut = new OleDbCommand("insert into malzeme(barkodno,kategori,marka,model,urunadi,serino,yeri,adet,gtarih,resim,firma) values ('" + textBox1.Text + "','" + comboBox1.Text + "','" + comboBox2.Text + "','" + comboBox3.Text + "','" + textBox2.Text + "','" + textBox5.Text + "','" + textBox3.Text + "','" + textBox4.Text + "','" + dateTimePicker1.Text + "','" + pictureBox1.ImageLocation + "','" + textBox6.Text + "')", baglanti);
                komut.ExecuteNonQuery();

                MessageBox.Show("MALZEME BAŞARIYLA KAYDEDİLDİ", "BAŞARILI", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                baglanti.Close();
            }
            catch (Exception)
            {

                MessageBox.Show(textBox1.Text + " BARKOD ZATEN KAYITLI ", "DİKKAT", MessageBoxButtons.OK, MessageBoxIcon.Error);
                baglanti.Close();
                textBox1.Clear();

            }

        }

        private void btn_upd_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            OleDbCommand komut = new OleDbCommand("update malzeme set  barkodno='" + textBox1.Text + "', kategori='" + comboBox1.Text + "', marka='" + comboBox2.Text + "' , model='" + comboBox3.Text + "', urunadi='" + textBox2.Text + "', serino='" + textBox5.Text + "', yeri='" + textBox3.Text + "', adet='" + textBox4.Text + "', gtarih='" + dateTimePicker1.Text + "', resim='" + pictureBox1.ImageLocation + "' , firma='" + textBox6.Text + "' where barkodno='" + textBox1.Text + "'", baglanti);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("ÜRÜN BİLGİLERİ DEĞİŞTİRİLMİŞTİR", "!!! DİKKAT !!!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //  label9.Text = textBox1.Text + " nolu urun düzenlenmiştir";
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            comboBox1.SelectedItem = null;
            comboBox2.SelectedItem = null;
            comboBox3.SelectedItem = null;
            pictureBox1.Image = null;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            baglanti.Open();
            OleDbCommand komut = new OleDbCommand("select * from malzeme where barkodno='" + textBox1.Text + "'", baglanti);
            OleDbDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {


                comboBox1.Text = oku["kategori"].ToString();
                comboBox2.Text = oku["marka"].ToString();
                comboBox3.Text = oku["model"].ToString();
                textBox2.Text = oku["urunadi"].ToString();
                textBox5.Text = oku["serino"].ToString();
                textBox3.Text = oku["yeri"].ToString();
                textBox4.Text = oku["adet"].ToString();
                pictureBox1.ImageLocation = oku["resim"].ToString();
                dateTimePicker1.Text = oku["gtarih"].ToString();
                textBox6.Text = oku["firma"].ToString();

            }

            baglanti.Close();
        }

        private void btn_tmz_Click(object sender, EventArgs e)
        {

        }

        private void btn_sil_Click(object sender, EventArgs e)
        {

        }
    }
}
