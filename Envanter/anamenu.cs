using System;
using System.Windows.Forms;

namespace Envanter
{
    public partial class anamenu : Form
    {
        public anamenu()
        {
            InitializeComponent();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void anamenu_Load(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            //label1.Text = DateTime.Now.ToString();
            label1.Text = DateTime.Now.ToLongDateString();
        }

        private void ürünEkleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form urunekle = new urunekle();
            urunekle.MdiParent = this;
            urunekle.Show();
        }

        private void kategoriOluşturToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form ktgr = new kategori();
            ktgr.MdiParent = this;
            ktgr.Show();
        }

        private void markaOluşturToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form mrk = new marka();
            mrk.MdiParent = this;
            mrk.Show();
        }

        private void modelOluşturToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form mdl = new model();
            mdl.MdiParent = this;
            mdl.Show();
        }

        private void kullanıcıEkleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form user = new kullaniciekle();
            user.MdiParent = this;
            user.Show();
        }

        private void müşteriEkleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form prsnl = new personel();
            prsnl.MdiParent = this;
            prsnl.Show();
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            Form ara = new aramayap();
            ara.MdiParent = this;
            ara.Show();
        }

        
        private void ürünSilToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form sil = new urunsil();
            sil.MdiParent = this;
            sil.Show();
        }

        private void ürünDüzenleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form duz = new urunduzenle();
            duz.MdiParent = this;
            duz.Show();
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            DialogResult durum;
            durum = MessageBox.Show("PROGRAMDAN ÇIKMAK İSTİYORMUSUNUZ?", "!!! DİKKAT !!!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (durum == DialogResult.Yes)
            {
                Application.Exit();

            }

        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            //Form yardim = new yardim();
            //yardim.MdiParent = this;
            //yardim.Show();
            Form yar = new yardim();
            yar.MdiParent = this;
            yar.Show();
        }

        private void satışRaporuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form rap = new raporzimmet();
            rap.MdiParent = this;
            rap.Show();
        }

        private void zİMMETYAPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form zim = new zimmet();
            zim.MdiParent = this;
            zim.Show();
        }

        private void zİMMETSİLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form zimsil = new zimmetsil();
            zimsil.MdiParent = this;
            zimsil.Show();
        }

        private void ürünGörToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form urung = new urungor();
            urung.MdiParent = this;
            urung.Show();
        }

        private void yedeklemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //  Form yed = new yedek();
            //  yed.Show();
        }

       
        private void teslimTutanağıToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form tut = new btn_prw();
            tut.MdiParent = this;
            tut.Show();
        }

        private void mALZEMERAPORUToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form mal = new rapormalzeme();
            mal.MdiParent = this;
            mal.Show();
        }

        private void malzemeEkleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form mal = new malzemeekle();
            mal.MdiParent = this;
            mal.Show();

        }

        private void malzemeKullanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form malkul = new malzemekullan();
            malkul.MdiParent = this;
            malkul.Show();
        }

        private void aYARLARToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form ayar = new ayarlar();
            ayar.MdiParent = this;
            ayar.Show();
        }

        

        //private void label1_Click(object sender, EventArgs e)
        //{
        //    label1.Text = DateTime.Now.ToLongDateString();
        //}
    }
}
