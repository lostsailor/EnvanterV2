using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Envanter
{
    public partial class aramayap : Form
    {
        public aramayap()
        {
            InitializeComponent();
        }
        OleDbConnection baglanti = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0; Data Source=" + Application.StartupPath + "\\Envanter.accdb;Jet OLEDB:Database Password=2020040022;");
        DataTable tablo = new DataTable();
        DataTable tablo2 = new DataTable();
        DataTable tablo3 = new DataTable();


        private void aramayap_Load(object sender, EventArgs e)
        {
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.Text == "ZİMMET")
            {
                baglanti.Open();
                tablo.Clear();
                OleDbDataAdapter adap = new OleDbDataAdapter("select * from zimmet", baglanti);
                adap.Fill(tablo);
                dataGridView1.DataSource = tablo;
                baglanti.Close();

            }
            else if (comboBox1.Text == "ÜRÜN")
            {
                baglanti.Open();
                tablo2.Clear();
                OleDbDataAdapter adap2 = new OleDbDataAdapter("select * from urun", baglanti);
                adap2.Fill(tablo2);
                dataGridView1.DataSource = tablo2;
                baglanti.Close();

            }
            else if (comboBox1.Text == "YER")
            {
                baglanti.Open();
                tablo3.Clear();
                OleDbDataAdapter adap3 = new OleDbDataAdapter("select * from urun", baglanti);
                adap3.Fill(tablo3);
                dataGridView1.DataSource = tablo3;
                baglanti.Close();

            }


        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "ZİMMET")
            {
                baglanti.Open();
                tablo.Clear();
                OleDbDataAdapter adap = new OleDbDataAdapter("select * from zimmet where adi like'" + textBox1.Text + "'", baglanti);
                adap.Fill(tablo);
                dataGridView1.DataSource = tablo;
                baglanti.Close();
            }
            else if (comboBox1.Text == "ÜRÜN")
            {
                baglanti.Open();
                tablo2.Clear();
                OleDbDataAdapter adap2 = new OleDbDataAdapter("select * from urun where urunadi like'%" + textBox1.Text + "%'", baglanti);
                adap2.Fill(tablo2);
                dataGridView1.DataSource = tablo2;
                // dataGridView1.Columns[9].Visible = false;
                //  dataGridView1.RowHeadersVisible = false;
                //datagridview1.Columns[0].Visible = false;

                baglanti.Close();
            }
            else if (comboBox1.Text == "YER")
            {
                baglanti.Open();
                tablo3.Clear();
                OleDbDataAdapter adap3 = new OleDbDataAdapter("select * from urun where yeri like'" + textBox1.Text + "'", baglanti);
                adap3.Fill(tablo3);
                dataGridView1.DataSource = tablo3;
                baglanti.Close();
            }
            int kayitsayisi, b;
            kayitsayisi = dataGridView1.RowCount;
            b = dataGridView1.RowCount;// - 1;
            //  MessageBox.Show(b.ToString () + " ADET ÜRÜN BULUNDU " );
            label4.Text = b.ToString() + " ADET ÜRÜN BULUNDU";

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }


    }

}


