using BonBar.Domain;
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
    public partial class FrmAdmin : Form
    {
        UserService userService;
        public FrmAdmin()
        {
            InitializeComponent();
            userService = new UserService();
        }
        private void ShowLoding(bool visible, bool autoStart)
        {
            LodingStyle.Visible = visible;
            LodingStyle.AutoStart = autoStart;
        }
        private async Task FillDgv(string search = "")
        {
            //var frm = new FrmLoding();
            ShowLoding(true, true);
            //frm.Show();
            await Task.Run(new Action(async () =>
            {
                var result = userService
                .GetUsersForSerche(LoginAdminService.WhoIesale, txtSerchUser.Text)
                .Select(x => new
                {
                    Id = x.Id,
                    UserName = x.UserName,
                    PhoneNumber = x.PhoneNumber
                })
                .ToList();
                Invoke(new Action(() =>
                {
                    dgvUsers.DataSource = result.ToList();
                    //frm.Close();
                    ShowLoding(false, false);
                }));
            }));
        }
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            Hide();
            if (new FrmMangeUser().ShowDialog() == DialogResult.OK)
            {
                Show();
                FillDgv();
            }
        }
        private void Exit() => DialogResult = DialogResult.OK;
        private void imgCloseFrmAdmin_Click(object sender, EventArgs e) => Exit();
        private void btnAddProducts_Click(object sender, EventArgs e)
        {
            new FrmAddProduct().ShowDialog();
        }

        private void FrmManageUser_FormClosing(object sender, FormClosingEventArgs e)
        {
            Exit();
        }
        private void btnFare_Click(object sender, EventArgs e)
        {
            //Hide();
            //if (new FrmManagmentFare().ShowDialog() == DialogResult.OK)
            //    Show();
            new FrmManagmentFare().ShowDialog();
        }

        private void txtSerchUser_TextChanged(object sender, EventArgs e) => FillDgv(txtSerchUser.Text);
        private void FrmAdmin_Load(object sender, EventArgs e)
        {
        }

        private async void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex == dgvUsers.Columns[ColDelete.Name].Index)
            {
                var id = (int)dgvUsers.Rows[e.RowIndex]
                    .Cells[ColNumberUser.Name].Value;
                var result = userService.Delete(id);
                if (result.IsSuccess)
                {
                    FillDgv();
                    MessageBox.Show(result.Message);
                }
            }
            else if (e.ColumnIndex == dgvUsers.Columns[ColEditBarnomr.Name].Index)
            {
                var userName = (string)dgvUsers.Rows[e.RowIndex]
                    .Cells[ColUseNmae.Name].Value;
                var phoneNumber = (string)dgvUsers.Rows[e.RowIndex]
                   .Cells[ColphoneNumber.Name].Value;
                var idUser = (int)dgvUsers.Rows[e.RowIndex]
                    .Cells[ColNumberUser.Name].Value;
                new FrmAddProductsForUser(new Service.DTO.UserDto()
                {
                    Id = idUser,
                    UserName = userName,
                    WhoIesale = LoginAdminService.WhoIesale,
                    PhoneNumber = phoneNumber,
                }).ShowDialog();
            }
        }

        private async void btnShowUses_Click(object sender, EventArgs e)
        {
            panelMenu.Enabled = false;
            await FillDgv();
            panelMenu.Enabled = true;
        }
    }
}
