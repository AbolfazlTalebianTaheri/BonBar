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
    public partial class FrmMenu : Form
    {
        public FrmMenu() => InitializeComponent(); // Constractor
        private void btnExit_Click(object sender, EventArgs e) => Close();
        private void btnPanelUser_Click(object sender, EventArgs e)
        {
            Hide();
            if (new FrmLoginUser().ShowDialog() == DialogResult.OK)
                Show();
        }

        private void btnPanelAdmin_Click(object sender, EventArgs e)
        {
            Hide();
            if (new FrmLoginAdmin().ShowDialog() == DialogResult.OK)
                Show();
        }

        private void imgCloseFrmAdmin_Click(object sender, EventArgs e) => Close();
    }
}
