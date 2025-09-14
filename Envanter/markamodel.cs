using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;


namespace Envanter
{
    public partial class markamodel : Form
    {
        public markamodel()
        {
            InitializeComponent();
        }
        OleDbConnection baglanti = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0; Data Source=" + Application.StartupPath + "\\Envanter.accdb;Jet OLEDB:Database Password=2020040022;");


        private void markamodel_Load(object sender, EventArgs e)
        {
            baglanti.Open();
            DataTable dt = new DataTable();
            OleDbDataAdapter da = new OleDbDataAdapter("select * from marka ORDER BY MARKA ASC  ", baglanti);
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
                OleDbDataAdapter da = new OleDbDataAdapter("select * from model where modelid  = " + comboBox1.SelectedValue, baglanti);
                da.Fill(dt);
                comboBox2.ValueMember = "id";
                comboBox2.DisplayMember = "model";
                comboBox2.DataSource = dt;

            }
        }
    }
}
