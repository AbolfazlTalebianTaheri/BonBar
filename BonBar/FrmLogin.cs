using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BonBar
{
    public partial class FrmLogin : Form
    {
        byte time = 0;
        Form frm;
        public FrmLogin()
        {
            time = 0;
            InitializeComponent();
        }
        bool showPasWord = false;
        private void label2_MouseHover(object sender, EventArgs e)
        {
            lblDuplicateCode.ForeColor = Color.Blue;
        }

        private void label2_MouseLeave(object sender, EventArgs e)
        {
            lblDuplicateCode.ForeColor = Color.FromArgb(125, 137, 149);
        }
        private void chbShowPassWord_Click(object sender, EventArgs e)
        {
            showPasWord = !showPasWord;
            if (showPasWord)
                txtCode.PasswordChar = '\0';
            else txtCode.PasswordChar = '*';
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            TimerLodingFrmProductInvoice.Enabled = true;
        }
        private void ShowFrmProductInvoice()
        {
            if (!string.IsNullOrEmpty(txtUserName.Text))
                new FrmManageUser().ShowDialog();
            else
                new FrmProductInvoice().ShowDialog();
        }
        private void picExitApp_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void TimerLodingFrmProductInvoice_Tick(object sender, EventArgs e)
        {
            if (time == 0)
            {
                time++;
                frm = new FrmLoding();
                frm.Show();
            }
            time++;
            if (time > 10)
            {
                time = 0;
                frm.Close();
                TimerLodingFrmProductInvoice.Enabled = false;
                ShowFrmProductInvoice();
            }
        }

        private void txtCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;
            if (!char.IsNumber(e.KeyChar))
                e.Handled = true;
        }

        private void lblPassWord_Click(object sender, EventArgs e)
        {

        }
    }
}
