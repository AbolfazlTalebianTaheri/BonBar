using BonBar.Service;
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
    public partial class FrmLoginUser : Form
    {
        LoginUser loginUser;
        WhoIesaleService whoIesaleService;
        public FrmLoginUser()
        {
            InitializeComponent();
            loginUser = new LoginUser();
            whoIesaleService = new WhoIesaleService();
        }
        bool showPasWord = false;
        private void label2_MouseHover(object sender, EventArgs e) => lblDuplicateCode.ForeColor = Color.Blue;
        private void label2_MouseLeave(object sender, EventArgs e) => 
            lblDuplicateCode.ForeColor = Color.FromArgb(125, 137, 149);
        private void chbShowPassWord_Click(object sender, EventArgs e)
        {
            if (chbShowCode.Checked)
                txtCode.PasswordChar = '\0';
            else txtCode.PasswordChar = '*';
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            btnLogin.Enabled = false;
            string whoIesaleName = cmbWhoIesale.Text;
            string phoneNumber = txtPhoneNumber.Text;
            ShowLoding();
            await Task.Run(new Action(async () =>
            {
                var isSuccessInfoUser = loginUser.IsLoginUser(txtPhoneNumber.Text, whoIesaleName);
                var result = await isSuccessInfoUser;
                Invoke(new Action(() =>
                {
                    ShowLoding();
                }));
                if (result.IsSuccess)
                {
                    Invoke(new Action(() =>
                    {
                        LoginUserService.Id = result.Data;
                        LoginUserService.PhoneNumber = phoneNumber;
                        LoginUserService.WhoIesale = whoIesaleName;
                        Hide();
                        if (new FrmProductInvoice().ShowDialog() == DialogResult.OK)
                            Show();
                    }));
                }
                else
                    Invoke(new Action(() =>
                    {
                        MessageBox.Show(result.Message);
                    }));
                Invoke(new Action(() =>
                {
                    btnLogin.Enabled = true;
                }));
            }));
        }

        private void ShowLoding()
        {
            LodingStyle.Visible = !LodingStyle.Visible;
            LodingStyle.AutoStart = !LodingStyle.AutoStart;
        }
        private void Exit() => DialogResult = DialogResult.OK;
        private void picExitApp_Click(object sender, EventArgs e) => Exit();
        private void txtCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;
            if (!char.IsNumber(e.KeyChar))
                e.Handled = true;
        }
        private void FrmLoginUser_FormClosing(object sender, FormClosingEventArgs e) => Exit();
        private async void FrmLoginUser_Load(object sender, EventArgs e)
        {
            Invoke(new Action(() =>
            {
                ShowLoding();
            }));
            await Task.Run(new Action(async () =>
            {
                var result = await whoIesaleService.GetWhoIesalesAsync();
                var nameWhoIesale = result.Select(x => x.NameWhoIesale).ToList();
                Invoke(new Action(() =>
                {
                    ShowLoding();
                    cmbWhoIesale.Items.Clear();
                    foreach (var item in nameWhoIesale)
                        cmbWhoIesale.Items.Add(item);
                }));
            }));
        }
    }
}
