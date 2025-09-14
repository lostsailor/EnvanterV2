using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Envanter
{
    public partial class model : Form
    {
        public model()
        {
            InitializeComponent();
        }
        OleDbConnection baglanti = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0; Data Source=" + Application.StartupPath + "\\Envanter.accdb;Jet OLEDB:Database Password=2020040022;");
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                OleDbCommand komut = new OleDbCommand("insert into model(model,modelid) values ('" + textBox1.Text + "','" + comboBox2.Text + "')", baglanti);
                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show(textBox1.Text + " MODELİ KAYDEDİLDİ");
                //label2.Text = textBox1.Text + " modeli oluşturuldu";
                textBox1.Clear();
            }
            catch (Exception)
            {

                MessageBox.Show(textBox1.Text + " MODELİ ZATEN KAYITLI ");
                textBox1.Clear();
                baglanti.Close();
            }


        }

        private void model_Load(object sender, EventArgs e)
        {
            baglanti.Open();
            DataTable dt = new DataTable();
            OleDbDataAdapter da = new OleDbDataAdapter("select * from marka ORDER BY marka ASC  ", baglanti);
            da.Fill(dt);
            comboBox1.ValueMember = "id";
            comboBox1.DisplayMember = "marka";
            comboBox1.DataSource = dt;
            baglanti.Close();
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


    }
}
