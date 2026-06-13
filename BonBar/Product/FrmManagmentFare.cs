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
    public partial class FrmManagmentFare : Form
    {
        ManageProductsService manageProduct;
        public FrmManagmentFare()
        {
            manageProduct = new ManageProductsService();
            InitializeComponent();
        }
        private void Exit() => DialogResult = DialogResult.OK;
        private void imgCloseFrmAdmin_Click(object sender, EventArgs e) => Exit();
        private void FillDgv() => 
            dgvShowProductsAndFare.DataSource = manageProduct.GetProducts(LoginAdminService.WhoIesale)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Fare
                }).ToList();
        private void FrmManagmentFare_Load(object sender, EventArgs e) => FillDgv();
        private void txtFareForProduct_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;
            if (!char.IsDigit(e.KeyChar))
                e.Handled = true;
        }
        private void DisableTxt()
        {
            txtFareForProduct.Enabled = false;
            btnSubmit.Enabled = false;
            txtFareForProduct.Clear();
        }
        private void EnableTxt()
        {
            txtFareForProduct.Enabled = true;
            btnSubmit.Enabled = true;
            txtFareForProduct.Clear();
        }
        int idProduct;
        private void dgvShowProductsAndFare_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex == dgvShowProductsAndFare.Columns[ColEdit.Name].Index)
            {
                var id = (int)dgvShowProductsAndFare.Rows[e.RowIndex]
                    .Cells[ColNumberProduct.Name].Value;
                var product = manageProduct.GetProduct(id);
                idProduct = id;
                EnableTxt();
                txtFareForProduct.Text = product.Fare != null ? product.Fare.ToString() : "";
                lblNameProduct.Tag = lblNameProduct.Text;
                lblNameProduct.Text = product.Name;
                txtFareForProduct.Focus();
            }
        }
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtFareForProduct.Text))
            {
                manageProduct.Update(new Domain.Product
                {
                    Name = lblNameProduct.Text,
                    Id = idProduct,
                    Fare = float.Parse(txtFareForProduct.Text)
                });
                lblNameProduct.Text = "";
                FillDgv();
            }
            DisableTxt();
        }

        private void picHelpButton_Click(object sender, EventArgs e) => new FrmHelpFare().ShowDialog();
    }
}
