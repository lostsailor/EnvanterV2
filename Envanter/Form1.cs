using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Envanter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        OleDbConnection baglanti = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0; Data Source=" + Application.StartupPath + "\\Envanter.accdb;Jet OLEDB:Database Password=2020040022;");
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ID = textBox1.Text;
            string Şifre = textBox2.Text;

            if (textBox1.Text == "" && textBox2.Text == "")
            {
                MessageBox.Show("lütfen boş alanları doldurun");
            }
            else if (textBox1.Text == "")
            {
                MessageBox.Show("lütfen ıd boş bırakma");
            }
            else if (textBox2.Text == "")
            {
                MessageBox.Show("lütfen şifreyi boş bırakma");
            }
            else
            {
                baglanti.Open();
                OleDbCommand komut = new OleDbCommand("select * from kullanicibilgi where kullaniciadi='" + textBox1.Text + "'", baglanti);
                OleDbDataReader okuyucu = komut.ExecuteReader();
                if (okuyucu.Read() == true)
                {
                    if (textBox1.Text == okuyucu["kullaniciadi"].ToString() && textBox2.Text == okuyucu["sifre"].ToString())
                    {
                        MessageBox.Show("HOŞGELDİN  " + okuyucu["adi"].ToString() + " " + okuyucu["soyadi"].ToString());
                        Form frm1 = new anamenu();
                        frm1.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("LÜTFEN GİRİŞ BİLGİLERİNİ KONTROL EDİNİZ");
                    }
                }
                else
                {
                    MessageBox.Show("LÜTFEN GİRİŞ BİLGİLERİNİ KONTROL EDİNİZ");
                }

                textBox1.Clear();
                textBox2.Clear();
                textBox1.Focus();
                baglanti.Close();
            }
        }
    }
}
