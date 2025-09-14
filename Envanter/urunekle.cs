using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Envanter
{
    public partial class urunekle : Form
    {
        public urunekle()
        {
            InitializeComponent();
        }
        OleDbConnection baglanti = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0; Data Source=" + Application.StartupPath + "\\Envanter.accdb;Jet OLEDB:Database Password=2020040022;");



        private void urunekle_Load(object sender, EventArgs e)

        {
            //kategori
            baglanti.Open();
            OleDbCommand komut = new OleDbCommand("select kategori from kategori", baglanti);
            OleDbDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                comboBox1.Items.Add(oku["kategori"].ToString());

            }
            baglanti.Close();

            

            baglanti.Open();
            DataTable dt = new DataTable();
            OleDbDataAdapter da = new OleDbDataAdapter("select * from marka ORDER BY marka ASC  ", baglanti);
            da.Fill(dt);
            comboBox2.ValueMember = "id";
            comboBox2.DisplayMember = "marka";
            comboBox2.DataSource = dt;
            baglanti.Close();

            comboBox2.SelectedItem = null;
            comboBox3.SelectedItem = null;


        }

        private void button1_Click(object sender, EventArgs e)
        {

            

            try
            {
                baglanti.Open();
                OleDbCommand komut = new OleDbCommand("insert into urun(barkodno,kategori,marka,model,urunadi,serino,yeri,adet,gtarih,resim,firma) values ('" + textBox1.Text + "','" + comboBox1.Text + "','" + comboBox2.Text + "','" + comboBox3.Text + "','" + textBox2.Text + "','" + textBox5.Text + "','" + textBox3.Text + "','" + textBox4.Text + "','" + dateTimePicker1.Text + "','" + pictureBox1.ImageLocation + "','" + textBox6.Text + "')", baglanti);
                komut.ExecuteNonQuery();

                MessageBox.Show("ÜRÜN BAŞARIYLA KAYDEDİLDİ", "BAŞARILI", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                baglanti.Close();
            }
            catch (Exception)
            {

                MessageBox.Show(textBox1.Text + " BARKOD ZATEN KAYITLI ", "DİKKAT", MessageBoxButtons.OK, MessageBoxIcon.Error);
                baglanti.Close();
                textBox1.Clear();

            }

        }

        private void temizle()
        {
            comboBox1.SelectedItem = null;
            comboBox2.SelectedItem = null;
            comboBox3.SelectedItem = null;
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox1.Clear();
            textBox6.Clear();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            temizle();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           
            baglanti.Open();
            OleDbCommand komut = new OleDbCommand("select * from urun where barkodno='" + textBox1.Text + "'", baglanti);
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

        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog dosya = new OpenFileDialog();
            dosya.Filter = "Resim Dosyası |*.jpg;*.nef;*.png| Video|*.avi| Tüm Dosyalar |*.*";
            dosya.Title = "Resim Seçiniz";
            dosya.ShowDialog();
            string DosyaYolu = dosya.FileName;
            pictureBox1.ImageLocation = DosyaYolu;

        }


        public Random rnd = new Random();
        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text = rnd.Next().ToString();
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            DialogResult durum;
            durum = MessageBox.Show("ÜRÜNÜ SİLMEK İSTEDİĞİNİZDEN EMİNMİSİNİZ?", "!!!DİKKAT!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (durum == DialogResult.Yes)
            {
                baglanti.Open();
                OleDbCommand komut = new OleDbCommand("delete from urun where barkodno='" + textBox1.Text + "'", baglanti);
                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("ÜRÜN KALDIRILDI", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.SelectedItem = null;
                comboBox2.SelectedItem = null;
                comboBox3.SelectedItem = null;
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();
                textBox1.Clear();
                textBox6.Clear();

            }
        }

        private void btn_upd_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            OleDbCommand komut = new OleDbCommand("update urun set  barkodno='" + textBox1.Text + "', kategori='" + comboBox1.Text + "', marka='" + comboBox2.Text + "' , model='" + comboBox3.Text + "', urunadi='" + textBox2.Text + "', serino='" + textBox5.Text + "', yeri='" + textBox3.Text + "', adet='" + textBox4.Text + "', gtarih='" + dateTimePicker1.Text + "', resim='" + pictureBox1.ImageLocation + "' , firma='" + textBox6.Text + "' where barkodno='" + textBox1.Text + "'", baglanti);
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

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex != -1)
            {
                DataTable dt = new DataTable();
                OleDbDataAdapter da = new OleDbDataAdapter("select * from model where modelid  = " + comboBox2.SelectedValue, baglanti);
                da.Fill(dt);
                comboBox3.ValueMember = "id";
                comboBox3.DisplayMember = "model";
                comboBox3.DataSource = dt;

            }

        }


        private void button5_Click(object sender, EventArgs e)
        {
            pictureBox1.ImageLocation = "";
        }


    }
}
