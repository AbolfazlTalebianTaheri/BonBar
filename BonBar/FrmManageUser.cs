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
    public partial class FrmManageUser : Form
    {
        public FrmManageUser()
        {
            InitializeComponent();
        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            new FrmUser().ShowDialog();
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {

        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            new FrmUser().ShowDialog();
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panelResultForSerch_Paint()
        {

        }

        private void guna2TextBox1_Click(object sender, EventArgs e)
        {
            new FrmUser().ShowDialog();

        }

        private void btnimgCloseFrm_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void imgCloseFrmAdmin_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void btnAddUser_Click_1(object sender, EventArgs e)
        {
            new FrmUser().ShowDialog();
        }
    }
}
