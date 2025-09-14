using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Envanter
{
    public partial class kullaniciekle : Form
    {
        public kullaniciekle()
        {
            InitializeComponent();
        }
        OleDbConnection baglanti = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0; Data Source=" + Application.StartupPath + "\\Envanter.accdb;Jet OLEDB:Database Password=2020040022;");
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                OleDbCommand komut = new OleDbCommand("insert into kullanicibilgi(adi,soyadi,gorevi,kullaniciadi,sifre) values ('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "','" + textBox5.Text + "')", baglanti);
                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show(textBox4.Text + " KULLANICI ADI OLUŞTURULDU");
                // label5.Text = textBox1.Text + " " + textBox2.Text + " kullanıcısı oluşturuldu";
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();
            }
            catch (Exception)
            {

                MessageBox.Show(textBox4.Text + " KULLANICI ADI ZATEN KAYITLI ");
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();
                baglanti.Close();
            }


        }
    }
}
