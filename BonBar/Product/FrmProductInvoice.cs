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
    public partial class FrmProductInvoice : Form
    {
        GetProductsUserService getProductsUserService;
        IsValidInputDate isValidInputDate;
        public FrmProductInvoice()
        {
            getProductsUserService = new GetProductsUserService();
            isValidInputDate = new IsValidInputDate();
            InitializeComponent();
        }
        private void FillDgv()
        {
            string date = cmbYear.Text + "/" + (cmbMonth.SelectedIndex + 1) + "/" + cmbDay.Text;
            var products = getProductsUserService
                .GetInfoProductsInDate(new UserInfoDto()
                {
                    PhoneNumber = LoginUserService.PhoneNumber,
                    WhoIesale = LoginUserService.WhoIesale,
                    Date = date
                }).Select(x => new
                {
                    Name = x.Name,
                    Quantity = x.Quantity,
                    Salary = x.Fare,
                    KG = x.KG,
                    Fii = x.Fii
                });
            dgvShowProducts.DataSource = products.ToList();
            float fii = 0;
            double salary = 0;
            float kg = 0;
            int quantity = 0;
            foreach (var product in products)
            {
                fii += product.Fii;
                try // درست کن اینو
                {
                    salary += int.Parse(product.Salary.ToString());
                }
                catch { }
                kg += product.KG;
                quantity += product.Quantity;
            }
            lblFii.Text = fii.ToString();
            lblFare.Text = salary.ToString();
            lblKg.Text = kg.ToString();
            lblQuantity.Text = quantity.ToString();
        }
        private void picUser_Click(object sender, EventArgs e) =>
            new FrmSettings(Properties.Resources.user1).ShowDialog();
        private void FrmProductInvoice_Load(object sender, EventArgs e)
        {

        }

        private void imgCloseFrmAdmin_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }
        private void Exit() => DialogResult = DialogResult.OK;
        private void FrmProductInvoice_FormClosing(object sender, FormClosingEventArgs e) => Exit();
        private void btnShowProductsForInData_Click(object sender, EventArgs e)
        {
            var isSuccessDateInput = isValidInputDate.IsValidDate(cmbYear.Text, cmbMonth.Text, cmbDay.Text);
            if (!isSuccessDateInput.IsSuccess)
            {
                MessageBox.Show(isSuccessDateInput.Message);
                return;
            }
            FillDgv();
        }


    }
}
