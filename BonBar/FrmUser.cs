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
    public partial class FrmUser : Form
    {
        public FrmUser()
        {
            InitializeComponent();
        }

        private void FrmUser_Load(object sender, EventArgs e)
        {

        }
        private bool IsValidInput(string userName, string passWord)
        {
            // فعلا برای تست
            return true;
        }
        private void btnRegisterUser_Click(object sender, EventArgs e)
        {
            if (IsValidInput(txtUserName.Text, txtPhoneNumber.Text))
            {
                lblUserName.Visible = false;
                lblPhoneNumber.Visible = false;
                txtUserName.Visible = false;
                txtPhoneNumber.Visible = false;
                btnRegisterUser.Visible = false;
                txtNameProduct.Focus();
                PanelContainerAllAddMahsol.Enabled = true;
                PanelContainerAllAddMahsol.Top = 40;
                panelShowMahsol.Top = 95;
                this.Height -= 95;
            }
        }
        private void ClearTextBoxThis()
        {
            txtNameProduct.Clear();
            txtNumberProduct.Clear();
            txt_KG_Products.Clear();
            txtFii.Clear();
            txtNameProduct.Focus();
        }
        private void InsertInformation()
        {
            Information information = new Information()
            {
                NameProduct = txtNameProduct.Text,
                NumberProducts= txtNumberProduct.Text,
                KG_Products = txt_KG_Products.Text,
                Fii = txtFii.Text
            };
            information.Dock = DockStyle.Top;
            panelShowMahsol.Controls.Add(information);

        }
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtNameProduct.Text) && !string.IsNullOrEmpty(txtNumberProduct.Text)
                && !string.IsNullOrEmpty(txt_KG_Products.Text) && !string.IsNullOrEmpty(txtFii.Text))
            {
                InsertInformation();
                ClearTextBoxThis();
            }
            else
                MessageBox.Show("لطفا اطلاعات را کامل وارد کنید");
        }

        private void txtNumberMahsol_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;
            if (!char.IsNumber(e.KeyChar))
            {
                MessageBox.Show("لطفا اطلاعات را درست وارد کنید");
                e.Handled = true;
            }

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtPhoneNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void NumericUpDownProducts_ValueChanged(object sender, EventArgs e)
        {

        }

        private void panelShowMahsol_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void txtNumberMahsol_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
