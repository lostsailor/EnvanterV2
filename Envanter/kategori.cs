using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Envanter
{
    public partial class kategori : Form
    {
        public kategori()
        {
            InitializeComponent();
        }
        OleDbConnection baglanti = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0; Data Source=" + Application.StartupPath + "\\Envanter.accdb;Jet OLEDB:Database Password=2020040022;");
        private void button1_Click(object sender, EventArgs e)
        {

            try
            {
                baglanti.Open();
                OleDbCommand komut = new OleDbCommand("insert into kategori(kategori) values ('" + textBox1.Text + "')", baglanti);
                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show(textBox1.Text + " KATEGORİSİ OLUŞTURULDU");
                //label2.Text = textBox1.Text + " kategorisi oluşturuldu";
                textBox1.Clear();
            }
            catch (Exception)
            {

                MessageBox.Show(textBox1.Text + " KATEGORİSİ ZATEN KAYITLI ");
                textBox1.Clear();
                baglanti.Close();
            }

        }

        private void kategori_Load(object sender, EventArgs e)
        {

        }
    }
}
