using BonBar.Service;
using BonBar.Service.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BonBar
{
    public partial class FrmAddProduct : Form
    {
        ManageProductsService productsService;
        ManageProductsService manageProductsService;
        public FrmAddProduct()
        {
            InitializeComponent();
            productsService = new ManageProductsService();
            manageProductsService = new ManageProductsService();
        }
        bool _isEdit = false;
        int _id = 0;
        private void Exit() => DialogResult = DialogResult.OK;
        private void imgCloseFrmAdmin_Click(object sender, EventArgs e) => Exit();
        private void FillDgv() =>
            //var products = productsService.GetProducts(LoginAdminService.WhoIesale); // باید رف رنس میدادی برای دامین
            dgvProducts.DataSource = productsService.GetProducts(LoginAdminService.WhoIesale)
            .Select(p => new
            {
                p.Id,
                p.Name
            }).ToList();
        private void FrmAddProduct_Load(object sender, EventArgs e) => FillDgv();
        private void FrmAddProduct_FormClosing(object sender, FormClosingEventArgs e) => Exit();
        private void btnAddNewProduct_Click(object sender, EventArgs e)
        {
            if (_isEdit)
            {
                productsService.Update(new Domain.Product()
                {
                    Id = _id,
                    Name = txtNameProduct.Text,
                    Fare = -1
                });
                FillDgv();
                _isEdit = false;
                return;
            }
            var result = productsService.Add(new ProductDto()
            {
                Name = txtNameProduct.Text,
                WhoIesale = LoginAdminService.WhoIesale,
                CreationBy = LoginAdminService.Id
            });
            MessageBox.Show(result.Message);  
            if (result.IsSuccess)
            {
                FillDgv();
                txtNameProduct.Clear();
                txtNameProduct.Focus();
            }
        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex == dgvProducts.Columns[ColEdit.Name].Index)
            {
                var id = (int)dgvProducts.Rows[e.RowIndex] // به نظر از اینکه بری داخل دیتا بیس بگردی سریع تر هست
                   .Cells[ColNumberProduct.Name].Value;
                _id = id;
                string nameProduct = (string)dgvProducts.Rows[e.RowIndex]
                    .Cells[ColNameProducts.Name].Value;
                txtNameProduct.Text = nameProduct;
                _isEdit = true;
            }
            else if (e.ColumnIndex == dgvProducts.Columns[ColDelete.Name].Index)
            {
                var id = (int)dgvProducts.Rows[e.RowIndex]
                   .Cells[ColNumberProduct.Name].Value;
                var isSuccessDelete = productsService.Delete(id);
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
