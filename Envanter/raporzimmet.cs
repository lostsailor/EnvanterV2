using System;
using System.Windows.Forms;

namespace Envanter
{
    public partial class raporzimmet : Form
    {
        public raporzimmet()
        {
            InitializeComponent();
        }

        private void raporzimmet_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'EnvanterDataSet.zimmet' table. You can move, or remove it, as needed.
            this.zimmetTableAdapter.Fill(this.EnvanterDataSet.zimmet);

            this.reportViewer1.RefreshReport();
        }
    }
}
