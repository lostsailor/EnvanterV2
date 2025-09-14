using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Envanter
{
    public partial class urunduzenle : Form
    {
        public urunduzenle()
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
                textBox2.Text = oku["urunadi"].ToString();
                textBox5.Text = oku["serino"].ToString();
                textBox3.Text = oku["yeri"].ToString();
                textBox4.Text = oku["adet"].ToString();
                comboBox1.Text = oku["kategori"].ToString();
                comboBox2.Text = oku["marka"].ToString();
                comboBox3.Text = oku["model"].ToString();
                dateTimePicker1.Text = oku["gtarih"].ToString();
                pictureBox1.ImageLocation = oku["resim"].ToString();



            }
            baglanti.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            OleDbCommand komut = new OleDbCommand("update urun set  barkodno='" + textBox1.Text + "', kategori='" + comboBox1.Text + "', marka='" + comboBox2.Text + "' , model='" + comboBox3.Text + "', urunadi='" + textBox2.Text + "', serino='" + textBox5.Text + "', yeri='" + textBox3.Text + "', adet='" + textBox4.Text + "', gtarih='" + dateTimePicker1.Text + "', resim='" + pictureBox1.ImageLocation + "' where barkodno='" + textBox1.Text + "'", baglanti);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("ÜRÜN BİLGİLERİ DEĞİŞTİRİLMİŞTİR", "!!! DİKKAT !!!");
            //  label9.Text = textBox1.Text + " nolu urun düzenlenmiştir";
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            comboBox1.SelectedItem = null;
            comboBox2.SelectedItem = null;
            comboBox3.SelectedItem = null;

        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog dosya = new OpenFileDialog();
            dosya.Filter = "Resim Dosyası |*.jpg;*.nef;*.png| Video|*.avi| Tüm Dosyalar |*.*";
            dosya.Title = "Resim Seçiniz";
            dosya.ShowDialog();
            string DosyaYolu = dosya.FileName;
            pictureBox1.ImageLocation = DosyaYolu;
        }
    }
}
