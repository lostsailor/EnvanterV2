using System;
using System.Drawing;
using System.Windows.Forms;

namespace Envanter
{
    public partial class rapormalzeme : Form
    {
        public rapormalzeme()
        {
            InitializeComponent();
        }

        private void rapormalzeme_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'envanterDataSet2.malzeme' table. You can move, or remove it, as needed.
            this.malzemeTableAdapter1.Fill(this.envanterDataSet2.malzeme);

            // TODO: This line of code loads data into the 'envanterDataSet1.malzeme' table. You can move, or remove it, as needed.
            this.malzemeTableAdapter.Fill(this.envanterDataSet1.malzeme);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    Application.DoEvents();

                    DataGridViewCellStyle rowColor = new DataGridViewCellStyle();

                    if (Convert.ToInt32(dataGridView1.Rows[i].Cells[7].Value) > 1)
                    {
                        //rowColor.BackColor = Color.OrangeRed;
                        //rowColor.ForeColor = Color.White;
                    }
                    else if (Convert.ToInt32(dataGridView1.Rows[i].Cells[7].Value) == 0)
                    {
                        rowColor.BackColor = Color.Red;
                        rowColor.ForeColor = Color.Black;
                    }

                    dataGridView1.Rows[i].DefaultCellStyle = rowColor;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex);
            }
        }

        private void malzemeBindingSource_CurrentChanged(object sender, EventArgs e)
        {

        }
    }
}

