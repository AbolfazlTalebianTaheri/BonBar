using BonBar.Service;
using BonBar.Shared;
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
    public partial class FrmLoginAdmin : Form
    {
        AdminService adminService;
        WhoIesaleService whoIesaleService;
        public FrmLoginAdmin()
        {
            InitializeComponent();
            adminService = new AdminService();
            whoIesaleService = new WhoIesaleService();
        }
        bool showPasWord = false;
        private void label2_MouseHover(object sender, EventArgs e) => lblDuplicateCode.ForeColor = Color.Blue;
        private void label2_MouseLeave(object sender, EventArgs e) =>
            lblDuplicateCode.ForeColor = Color.FromArgb(125, 137, 149);
        private void chbShowPassWord_Click(object sender, EventArgs e)
        {
            showPasWord = !showPasWord;
            if (showPasWord)
                txtCode.PasswordChar = '\0';
            else txtCode.PasswordChar = '*';
        }
        private void Exit() => DialogResult = DialogResult.OK;
        private void picExitApp_Click(object sender, EventArgs e) => Exit();
        private void FrmLoginAdmin_FormClosing(object sender, FormClosingEventArgs e) => Exit();
        private async void FrmLoginAdmin_Load(object sender, EventArgs e)
        {
            Invoke(new Action(() =>
            {
                ShowLoding(true, true);
            }));
            await Task.Run(new Action(async () =>
            {
                var result = await whoIesaleService.GetWhoIesalesAsync();
                var nameWhoIesale = result.Select(x => x.NameWhoIesale).ToList();
                Invoke(new Action(() =>
                {
                    ShowLoding(false, false);
                    cmbWhoIesale.Items.Clear();
                    foreach (var item in nameWhoIesale)
                        cmbWhoIesale.Items.Add(item);
                }));
            }));
        }
        private void ShowLoding(bool visible, bool autoStart)
        {
            LodingStyle.Visible = visible;
            LodingStyle.AutoStart = autoStart;
        }
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            btnLogin.Enabled = false;
            string whoIesaleName = cmbWhoIesale.Text;
            string phoneNumber = txtPhoneNumber.Text;
            ShowLoding(true, true);
            await Task.Run(new Action(async () =>
            {
                var isSuccessInfoAdmin = adminService.IsvalidLoginAdminAsync(whoIesaleName, phoneNumber);
                bool result = await isSuccessInfoAdmin;
                Invoke(new Action(() =>
                {
                    ShowLoding(false, false);
                }));
                if (result)
                {
                    LoginAdminService.WhoIesale = whoIesaleName;
                    Invoke(new Action(() =>
                    {
                        Hide();
                        if (new FrmAdmin().ShowDialog() == DialogResult.OK)
                            Show();
                    }));
                }
                else
                    Invoke(new Action(() =>
                    {
                        MessageBox.Show(Mesages.NotFoundAdmin);
                    }));
                Invoke(new Action(() =>
                {
                    btnLogin.Enabled = true;
                }));
            }));
        }
    }
}
