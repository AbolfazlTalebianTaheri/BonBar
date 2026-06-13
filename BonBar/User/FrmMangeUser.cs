using BonBar.Service;
using BonBar.Service.DTO;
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
    public partial class FrmMangeUser : Form
    {
        UserService userService;
        public FrmMangeUser()
        {
            userService = new UserService();
            InitializeComponent();
        }
        bool _isEdit = false;
        int _id = 0;
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (_isEdit)
            {
                var isSuccessUdate =userService.Update(new Service.DTO.UserDto()
                {
                    Id = _id,
                    PhoneNumber = txtPhoneNumber.Text,
                    UserName = txtUserName.Text
                });
                if(!isSuccessUdate.IsSuccess)
                {
                    MessageBox.Show(isSuccessUdate.Message);
                    return;
                }
                ClearInput();
                FillDgv();
                _isEdit = false;
                return;
            }
            var result = userService.Add(new Service.DTO.UserDto()
            {
                UserName = txtUserName.Text,
                PhoneNumber = txtPhoneNumber.Text,
                // برای مشحص کردن کدام بار فروشی از خود ادمین استفاده میکنم که ماله کدام بار فروشی هست
                WhoIesale = LoginAdminService.WhoIesale,
                CreationBy = LoginAdminService.Id
            });
            if (result.IsSuccess)
            {
                FillDgv();
                ClearInput();
            }
            MessageBox.Show(result.Message);
        }
        private void ClearInput()
        {
            txtPhoneNumber.Clear();
            txtUserName.Clear();
            txtUserName.Focus();
        }

        private void imgCloseFrmAdmin_Click(object sender, EventArgs e) =>
            DialogResult = DialogResult.OK;
        private void FillDgv() =>
            dgvUsers.DataSource = userService.GetUsers(LoginAdminService.WhoIesale)
                .Select(x => new
                {
                    x.Id,
                    x.UserName,
                    x.PhoneNumber
                })
                .ToList();
        private void FrmMangeUser_FormClosing(object sender, FormClosingEventArgs e) =>
            DialogResult = DialogResult.OK;

        private void FrmMangeUser_Load(object sender, EventArgs e) => FillDgv();
        private void txtPhoneNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;
            if (!char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex == dgvUsers.Columns[ColEdit.Name].Index)
            {
                var id = (int)dgvUsers.Rows[e.RowIndex] // به نظر از اینکه بری داخل دیتا بیس بگردی سریع تر هست
                   .Cells[ColNumberUser.Name].Value;
                _id = id;
                string userName = (string)dgvUsers.Rows[e.RowIndex]
                    .Cells[ColUserName.Name].Value;
                string phoneNumber = (string)dgvUsers.Rows[e.RowIndex]
                    .Cells[ColPhoneNumber.Name].Value;
                txtUserName.Text = userName;
                txtPhoneNumber.Text = phoneNumber;
                _isEdit = true;
            }
            else if (e.ColumnIndex == dgvUsers.Columns[ColDelete.Name].Index)
            {
                var id = (int)dgvUsers.Rows[e.RowIndex]
                   .Cells[ColNumberUser.Name].Value;
                var isSuccessDelete = userService.Delete(id);
                if (!isSuccessDelete.IsSuccess)
                {
                    MessageBox.Show(isSuccessDelete.Message);
                    return;
                }
                FillDgv();
            }
        }
    }
}
