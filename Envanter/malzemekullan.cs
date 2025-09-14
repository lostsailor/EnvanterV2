using System;
using System.Data.OleDb;
using System.Windows.Forms;


namespace Envanter
{
    public partial class malzemekullan : Form
    {
        public malzemekullan()
        {
            InitializeComponent();
        }
        OleDbConnection baglanti = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0; Data Source=" + Application.StartupPath + "\\Envanter.accdb;Jet OLEDB:Database Password=2020040022;");
        int a, b, c;

        void temizle()

        {
            comboBox1.SelectedItem = -1;
            comboBox2.SelectedItem = null;
            comboBox3.SelectedItem = null;
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox1.Clear();

        }

        private void btn_sil_Click(object sender, EventArgs e)
        {

            a = Convert.ToInt32(textBox3.Text);

            baglanti.Open();
            OleDbCommand komut2 = new OleDbCommand("select * from MALZEME where barkodno='" + textBox1.Text + "'", baglanti);
            OleDbDataReader oku2 = komut2.ExecuteReader();
            while (oku2.Read())
            {
                b = Convert.ToInt32(oku2["adet"].ToString());
                c = b - a;

            }
            baglanti.Close();

            baglanti.Open();
            OleDbCommand komut3 = new OleDbCommand("update MALZEME set adet= '" + c + "' where barkodno='" + textBox1.Text + "'", baglanti);
            komut3.ExecuteNonQuery();
            MessageBox.Show("MALZEME KULLANILDI");

            baglanti.Close();
            temizle();

            //baglanti.Open();
            //OleDbCommand komut4 = new OleDbCommand("insert into malzeme(barkodno,kategori,marka,model.urunadi,serino) values('" + textBox1.Text + "','" + comboBox1.Text + "','" + comboBox2.Text + "','" + comboBox3.Text + "','" + textBox2.Text + "','" + textBox5.Text + "')", baglanti);
            //komut4.ExecuteNonQuery();
            //MessageBox.Show("MALZEME KULLANILDI");
            //// label13.Text = " satış yapıldı";
            //baglanti.Close();




            //DialogResult durum;
            //durum = MessageBox.Show("MALZEMEYİ KULLANMAK İSTEDİĞİNİZDEN EMİNMİSİNİZ?", "!!!DİKKAT!!!", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            //if (durum == DialogResult.Yes)
            //{
            //    baglanti.Open();
            //    OleDbCommand komut = new OleDbCommand("update malzeme set  barkodno='" + textBox1.Text + "', kategori='" + comboBox1.Text + "', marka='" + comboBox2.Text + "' , model='" + comboBox3.Text + "', urunadi='" + textBox2.Text + "', serino='" + textBox5.Text + "', adet='" + textBox4.Text + "' where barkodno='" + textBox1.Text + "'", baglanti);
            //    komut.ExecuteNonQuery();
            //    baglanti.Close();
            //    MessageBox.Show("MALZEME KULLANILDI", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    comboBox1.SelectedItem = null;
            //    comboBox2.SelectedItem = null;
            //    comboBox3.SelectedItem = null;
            //    textBox2.Clear();
            //    textBox3.Clear();
            //    textBox4.Clear();
            //    textBox5.Clear();
            //    textBox1.Clear();

            //}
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
                //textBox3.Text = oku["yeri"].ToString();
                textBox4.Text = oku["adet"].ToString();

            }
            baglanti.Close();
        }

        private void btn_tmz_Click(object sender, EventArgs e)
        {
            temizle();

        }

        private void malzemekullan_Load(object sender, EventArgs e)
        {

        }
    }
}
