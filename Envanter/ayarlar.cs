using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace Envanter
{
    public partial class ayarlar : Form
    {
        public ayarlar()
        {
            InitializeComponent();
        }
        OleDbConnection baglanti = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0; Data Source=" + Application.StartupPath + "\\Envanter.accdb;Jet OLEDB:Database Password=2020040022;");

        private void load_Click(object sender, EventArgs e)
        {
            comboBox1.Refresh();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                OleDbCommand komut = new OleDbCommand("insert into marka(marka) values ('" + textBox1.Text + "')", baglanti);
                komut.ExecuteNonQuery();
                //comboBox1.Refresh();
                this.Refresh();
                Application.DoEvents();
                loadlist();
                baglanti.Close();

                MessageBox.Show(textBox1.Text + " MARKASI OLUŞTURULDU");
                // label2.Text = textBox1.Text + " markası oluşturuldu";
                textBox1.Clear();
            }
            catch (Exception)
            {

                MessageBox.Show(textBox1.Text + " MARKASI ZATEN KAYITLI ");

                textBox1.Clear();
                baglanti.Close();
            }





        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                OleDbCommand komut = new OleDbCommand("insert into kategori(kategori) values ('" + textBox13.Text + "')", baglanti);
                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show(textBox13.Text + " KATEGORİSİ OLUŞTURULDU");
                //label2.Text = textBox1.Text + " kategorisi oluşturuldu";
                textBox13.Clear();
            }
            catch (Exception)
            {

                MessageBox.Show(textBox13.Text + " KATEGORİSİ ZATEN KAYITLI ");
                textBox13.Clear();
                baglanti.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                OleDbCommand komut = new OleDbCommand("insert into model(model,modelid) values ('" + textBox2.Text + "','" + comboBox2.Text + "')", baglanti);
                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show(textBox2.Text + " MODELİ KAYDEDİLDİ");
                //label2.Text = textBox1.Text + " modeli oluşturuldu";
                textBox2.Clear();
            }
            catch (Exception)
            {

                MessageBox.Show(textBox2.Text + " MODELİ ZATEN KAYITLI ");
                textBox2.Clear();
                baglanti.Close();
            }
        }

        private void ayarlar_Load(object sender, EventArgs e)
        {
            baglanti.Open();
            loadlist();
            baglanti.Close();
        }

        private void loadlist()
        {
            DataTable dt = new DataTable();
            OleDbDataAdapter da = new OleDbDataAdapter("select * from marka ORDER BY marka ASC  ", baglanti);
            da.Fill(dt);
            comboBox1.ValueMember = "id";
            comboBox1.DisplayMember = "marka";
            comboBox1.DataSource = dt;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex != -1)
            {
                DataTable dt = new DataTable();
                OleDbDataAdapter da = new OleDbDataAdapter("select * from marka where id = " + comboBox1.SelectedValue, baglanti);
                da.Fill(dt);
                comboBox2.ValueMember = "id";
                comboBox2.DisplayMember = "id";
                comboBox2.DataSource = dt;

            }
        }


        private void button6_Click(object sender, EventArgs e)
        {
            DialogResult dialog = MessageBox.Show("Veritabanı Yedeklenecek Devam Edilsin mi ?", "UYARI", MessageBoxButtons.YesNo);
            if (dialog == DialogResult.Yes)
            {
                FolderBrowserDialog Klasor = new FolderBrowserDialog();
                Klasor.ShowDialog();
                string KlasorYolu;
                KlasorYolu = Klasor.SelectedPath;

                File.Copy(Application.StartupPath + "\\Envanter.accdb", KlasorYolu + "\\" + txtYedek.Text + ".accdb");
                MessageBox.Show("Yedekleme Başarılı");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            OleDbCommand komut = new OleDbCommand("insert into personel(ad,soyad,departman,tel,eposta) values ('" + textBox7.Text + "','" + textBox6.Text + "','" + textBox3.Text + "','" + textBox4.Text + "','" + textBox5.Text + "')", baglanti);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show(textBox7.Text + " ADLI PERSONEL KAYDEDİLDİ");
            //label6.Text = textBox1.Text + " personeli oluşturuldu";
            textBox7.Clear();
            textBox6.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox5.Clear();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                OleDbCommand komut = new OleDbCommand("insert into kullanicibilgi(adi,soyadi,gorevi,kullaniciadi,sifre) values ('" + textBox9.Text + "','" + textBox10.Text + "','" + textBox11.Text + "','" + textBox12.Text + "','" + textBox8.Text + "')", baglanti);
                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show(textBox12.Text + " KULLANICI ADI OLUŞTURULDU");
                // label5.Text = textBox1.Text + " " + textBox2.Text + " kullanıcısı oluşturuldu";
                textBox9.Clear();
                textBox10.Clear();
                textBox11.Clear();
                textBox12.Clear();
                textBox8.Clear();
            }
            catch (Exception)
            {

                MessageBox.Show(textBox12.Text + " KULLANICI ADI ZATEN KAYITLI ");
                textBox9.Clear();
                textBox10.Clear();
                textBox11.Clear();
                textBox12.Clear();
                textBox8.Clear();
                baglanti.Close();
            }
        }
    }
}
