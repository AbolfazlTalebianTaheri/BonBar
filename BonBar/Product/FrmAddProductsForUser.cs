using BonBar.Domain;
using BonBar.Service;
using BonBar.Service.DTO;
using Guna.UI2.WinForms;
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
    public partial class FrmAddProductsForUser : Form
    {
        private UserDto UserDto;
        ManageProductsService manageProductsService;
        ProductsUserService productsUserService;
        IsValidInputDate isValidInputDate;
        IsValidInputInfoProduct isValidInputInfoProduct;
        int _idProduct = 0;
        bool _isEdite =false;
        public FrmAddProductsForUser(UserDto userDto)
        {
            InitializeComponent();
            manageProductsService = new ManageProductsService();
            productsUserService = new ProductsUserService();
            isValidInputDate = new IsValidInputDate();
            isValidInputInfoProduct = new IsValidInputInfoProduct();
            lblNameUser.Text = userDto.UserName;
            UserDto = userDto;
        }
        private void FillDgv(string date = null)
        {
            if (date != null)
            {
                dgvProductsUser.DataSource = productsUserService.GetProductsUser(UserDto.PhoneNumber, UserDto.WhoIesale,date)
                .Select(x => new
                {
                    Id = x.Id,
                    Name = x.Name,
                    Quantity = x.Quantity,
                    Salary = x.Fare,
                    KG = x.KG,
                    Fii = x.Fii,
                    CreationDate = x.CreationDate
                })
                .ToList();
                return;
            }
            dgvProductsUser.DataSource = productsUserService.GetProductsUser(UserDto.PhoneNumber, UserDto.WhoIesale)
                .Select(x => new
                {
                    Id = x.Id,
                    Name = x.Name,
                    Quantity = x.Quantity,
                    Salary = x.Fare,
                    KG = x.KG,
                    Fii = x.Fii,
                    CreationDate = x.CreationDate
                })
                .ToList();
        }
        private void Exit() => DialogResult = DialogResult.OK;
        private void imgCloseFrmAdmin_Click(object sender, EventArgs e) => Exit();
        private void FrmAddProductsForuser_FormClosing(object sender, FormClosingEventArgs e) => Exit();
        private void FrmAddProductsForUser_Load(object sender, EventArgs e)
        {
            cmbYear.SelectedIndex = cmbYear.Items.Count - 1;
            FillDgv();
            var result = manageProductsService.GetProducts(LoginAdminService.WhoIesale).Select(x => x.Name);
            foreach (string item in result)
                cmbProductName.Items.Add(item);
        }
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            int tempQuantity;
            float tempKG;
            float tempFii;
            var isSuccessInfoProsuct = isValidInputInfoProduct.IsValidInputProductInfo(new ProductsUserDto()
            {
                Name = cmbProductName.Text,
                Quantity = int.TryParse(txtQuantity.Text, out tempQuantity) ? tempQuantity : 0, 
                KG = float.TryParse(txt_KG_Products.Text, out tempKG) ? tempKG : 0,
                Fii = float.TryParse(txtFii.Text, out tempFii) ? tempFii : 0
            });
            if (!isSuccessInfoProsuct.IsSuccess)
            {
                MessageBox.Show(isSuccessInfoProsuct.Message);
                return;
            }
            var productId = manageProductsService.GetNumberProduct(cmbProductName.Text);
            var fare = manageProductsService.GetProduct(productId); // کرایه محصول
            if (fare.Fare == null)
            {
                MessageBox.Show("کرایه برای محصول ثبت نشده");
                return;
            }
            var isSuccessDate = isValidInputDate.IsValidDate(cmbYear.Text, cmbMonth.Text, cmbDay.Text);
            if (!isSuccessDate.IsSuccess)
            {
                MessageBox.Show(isSuccessDate.Message);
                return;
            }
            string date = cmbYear.Text + "/" + (cmbMonth.SelectedIndex + 1) + "/" + cmbDay.Text;
            if (_isEdite)
            {
                productsUserService.Update(new ProductsUserDto
                {
                    Name = cmbProductName.Text,
                    Quantity = int.Parse(txtQuantity.Text),
                    KG = float.Parse(txtQuantity.Text),
                    Fii = float.Parse(txtFii.Text),
                    Fare = fare.Fare,
                    CreationBy = LoginAdminService.Id,
                    CreationDate = date,
                    ProductId = productId
                }, _idProduct, UserDto.Id);
                FillDgv(date);
                return;
            }
            productsUserService.AddProductForUser(new ProductsUserDto
            {
                Name = cmbProductName.Text,
                Quantity = int.Parse(txtQuantity.Text),
                KG = float.Parse(txtQuantity.Text),
                Fii = float.Parse(txtFii.Text),
                Fare = fare.Fare,
                CreationBy = LoginAdminService.Id,
                CreationDate = date,
                ProductId = productId
            }, UserDto.PhoneNumber, UserDto.WhoIesale);
            FillDgv(date);
        }
        private void txtFii_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;
            if (!char.IsNumber(e.KeyChar))
            {
                MessageBox.Show("لطفا اطلاعات را درست وارد کنید");
                e.Handled = true;
            }
        }

        private void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            //int id = int.Parse(dgvUsers.Rows[e.RowIndex].Cells["Id"].Value.ToString());
            if (e.ColumnIndex == dgvProductsUser.Columns[ColDelete.Name].Index)
            {
                int idProduct = int.Parse(dgvProductsUser.Rows[e.RowIndex].Cells[ColNumberProduct.Name].Value.ToString());
                productsUserService.DeleteProductUser(UserDto.Id,idProduct);
                FillDgv();
            }
            else if (e.ColumnIndex == dgvProductsUser.Columns[ColEdite.Name].Index)
            {
                _idProduct = int.Parse(dgvProductsUser.Rows[e.RowIndex].Cells[ColNumberProduct.Name].Value.ToString());
                cmbProductName.Text = dgvProductsUser.Rows[e.RowIndex].Cells[ColNameProduct.Name].Value.ToString();
                txtQuantity.Text = dgvProductsUser.Rows[e.RowIndex].Cells[ColQuantity.Name].Value.ToString();
                txt_KG_Products.Text = dgvProductsUser.Rows[e.RowIndex].Cells[ColKG.Name].Value.ToString();
                txtFii.Text = dgvProductsUser.Rows[e.RowIndex].Cells[ColFii.Name].Value.ToString();
                _isEdite = true;
            }

        }

        private void btnShowProductsInTime_Click(object sender, EventArgs e)
        {
            var isSuccessDateInput = isValidInputDate.IsValidDate(cmbYear.Text, cmbMonth.Text, cmbDay.Text);
            if (!isSuccessDateInput.IsSuccess)
            {
                MessageBox.Show(isSuccessDateInput.Message);
                return;
            }
            string date = cmbYear.Text + "/" + (cmbMonth.SelectedIndex + 1) + "/" + cmbDay.Text;
            FillDgv(date);
        }

        private void btnShowAllProduct_Click(object sender, EventArgs e)
        {
            FillDgv();
        }
    }
}
