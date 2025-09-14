using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Envanter
{
    public partial class zimmet : Form
    {
        public zimmet()
        {
            InitializeComponent();
        }
        OleDbConnection baglanti = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0; Data Source=" + Application.StartupPath + "\\Envanter.accdb;Jet OLEDB:Database Password=2020040022;");
        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {
            baglanti.Open();
            OleDbCommand komut = new OleDbCommand("select * from personel where ad='" + textBox8.Text + "'", baglanti);
            OleDbDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                textBox7.Text = oku["soyad"].ToString();
                textBox6.Text = oku["departman"].ToString();
                textBox4.Text = oku["tel"].ToString();
                textBox5.Text = oku["eposta"].ToString();



            }
            baglanti.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            baglanti.Open();
            OleDbCommand komut2 = new OleDbCommand("select * from urun where barkodno='" + textBox1.Text + "'", baglanti);
            OleDbDataReader oku2 = komut2.ExecuteReader();
            while (oku2.Read())
            {
                comboBox1.Text = oku2["kategori"].ToString();
                comboBox2.Text = oku2["marka"].ToString();
                comboBox3.Text = oku2["model"].ToString();
                textBox2.Text = oku2["urunadi"].ToString();
                textBox3.Text = oku2["serino"].ToString();
                textBox9.Text = oku2["adet"].ToString();
                //textBox5.Text = oku["eposta"].ToString();



            }
            baglanti.Close();
        }
        int a, b, c;

        private void zimmet_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            a = Convert.ToInt32(textBox9.Text);



            baglanti.Open();
            OleDbCommand komut2 = new OleDbCommand("select * from urun where barkodno='" + textBox1.Text + "'", baglanti);
            OleDbDataReader oku2 = komut2.ExecuteReader();
            while (oku2.Read())
            {
                b = Convert.ToInt32(oku2["adet"].ToString());
                c = b - a;

            }
            baglanti.Close();

            baglanti.Open();
            OleDbCommand komut3 = new OleDbCommand("update urun set adet= '" + c + "' where barkodno='" + textBox1.Text + "'", baglanti);
            komut3.ExecuteNonQuery();
            baglanti.Close();


            baglanti.Open();
            OleDbCommand komut = new OleDbCommand("insert into zimmet(adi,soyadi,departman,tel,eposta,barkodno,kategori,marka,model,urunadi,serino,adet) values('" + textBox8.Text + "','" + textBox7.Text + "','" + textBox6.Text + "','" + textBox4.Text + "','" + textBox5.Text + "','" + textBox1.Text + "','" + comboBox1.Text + "','" + comboBox2.Text + "','" + comboBox3.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox9.Text + "')", baglanti);
            komut.ExecuteNonQuery();
            MessageBox.Show("ZİMMET YAPILDI");
            // label13.Text = " satış yapıldı";
            baglanti.Close();
        }
    }
}
