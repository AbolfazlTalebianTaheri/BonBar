namespace BonBar
{
    partial class FrmUser
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtUserName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblUserName = new System.Windows.Forms.Label();
            this.txtPhoneNumber = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPhoneNumber = new System.Windows.Forms.Label();
            this.txtNameProduct = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtNumberProduct = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_KG_Products = new Guna.UI2.WinForms.Guna2TextBox();
            this.PanelContainerAllAddMahsol = new Guna.UI2.WinForms.Guna2Panel();
            this.btnSubmit = new Guna.UI2.WinForms.Guna2Button();
            this.txtFii = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnRegisterUser = new Guna.UI2.WinForms.Guna2Button();
            this.panelShowMahsol = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.StyleFrmAddUser = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.grbContainerFrmAddUser = new Guna.UI2.WinForms.Guna2GroupBox();
            this.guna2ImageButton1 = new Guna.UI2.WinForms.Guna2ImageButton();
            this.lbltitelFrmAddUser = new System.Windows.Forms.Label();
            this.PanelContainerAllAddMahsol.SuspendLayout();
            this.grbContainerFrmAddUser.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtUserName
            // 
            this.txtUserName.BorderRadius = 18;
            this.txtUserName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUserName.DefaultText = "";
            this.txtUserName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtUserName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtUserName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUserName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUserName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtUserName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtUserName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtUserName.Location = new System.Drawing.Point(642, 57);
            this.txtUserName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.PlaceholderText = "نام کاربری راوارد نمایید";
            this.txtUserName.SelectedText = "";
            this.txtUserName.Size = new System.Drawing.Size(163, 44);
            this.txtUserName.TabIndex = 0;
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Location = new System.Drawing.Point(811, 70);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(63, 16);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.Text = "نام کاربری";
            // 
            // txtPhoneNumber
            // 
            this.txtPhoneNumber.BorderRadius = 18;
            this.txtPhoneNumber.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPhoneNumber.DefaultText = "";
            this.txtPhoneNumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPhoneNumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPhoneNumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPhoneNumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPhoneNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPhoneNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPhoneNumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPhoneNumber.Location = new System.Drawing.Point(642, 105);
            this.txtPhoneNumber.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPhoneNumber.Name = "txtPhoneNumber";
            this.txtPhoneNumber.PlaceholderText = "شماره  تلفن همراه را وارد کنید";
            this.txtPhoneNumber.SelectedText = "";
            this.txtPhoneNumber.Size = new System.Drawing.Size(163, 44);
            this.txtPhoneNumber.TabIndex = 1;
            this.txtPhoneNumber.TextChanged += new System.EventHandler(this.txtPhoneNumber_TextChanged);
            // 
            // lblPhoneNumber
            // 
            this.lblPhoneNumber.AutoSize = true;
            this.lblPhoneNumber.Location = new System.Drawing.Point(811, 118);
            this.lblPhoneNumber.Name = "lblPhoneNumber";
            this.lblPhoneNumber.Size = new System.Drawing.Size(61, 16);
            this.lblPhoneNumber.TabIndex = 1;
            this.lblPhoneNumber.Text = "شماره تلفن";
            // 
            // txtNameProduct
            // 
            this.txtNameProduct.BorderRadius = 18;
            this.txtNameProduct.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNameProduct.DefaultText = "";
            this.txtNameProduct.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtNameProduct.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtNameProduct.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNameProduct.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNameProduct.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNameProduct.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNameProduct.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNameProduct.Location = new System.Drawing.Point(666, 12);
            this.txtNameProduct.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtNameProduct.MaxLength = 50;
            this.txtNameProduct.Name = "txtNameProduct";
            this.txtNameProduct.PlaceholderText = "اسم محصول را وارد کنید";
            this.txtNameProduct.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtNameProduct.SelectedText = "";
            this.txtNameProduct.Size = new System.Drawing.Size(197, 44);
            this.txtNameProduct.TabIndex = 0;
            // 
            // txtNumberProduct
            // 
            this.txtNumberProduct.BorderRadius = 18;
            this.txtNumberProduct.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNumberProduct.DefaultText = "";
            this.txtNumberProduct.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtNumberProduct.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtNumberProduct.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNumberProduct.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNumberProduct.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNumberProduct.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNumberProduct.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNumberProduct.Location = new System.Drawing.Point(519, 12);
            this.txtNumberProduct.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtNumberProduct.Name = "txtNumberProduct";
            this.txtNumberProduct.PlaceholderText = "تعداد را وارد کنید";
            this.txtNumberProduct.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtNumberProduct.SelectedText = "";
            this.txtNumberProduct.Size = new System.Drawing.Size(141, 44);
            this.txtNumberProduct.TabIndex = 1;
            this.txtNumberProduct.TextChanged += new System.EventHandler(this.txtNumberMahsol_TextChanged);
            this.txtNumberProduct.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumberMahsol_KeyPress);
            // 
            // txt_KG_Products
            // 
            this.txt_KG_Products.BorderRadius = 18;
            this.txt_KG_Products.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_KG_Products.DefaultText = "";
            this.txt_KG_Products.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_KG_Products.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_KG_Products.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_KG_Products.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_KG_Products.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_KG_Products.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_KG_Products.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_KG_Products.Location = new System.Drawing.Point(368, 12);
            this.txt_KG_Products.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_KG_Products.Name = "txt_KG_Products";
            this.txt_KG_Products.PlaceholderText = "وزن را وارد کنید";
            this.txt_KG_Products.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txt_KG_Products.SelectedText = "";
            this.txt_KG_Products.Size = new System.Drawing.Size(145, 44);
            this.txt_KG_Products.TabIndex = 2;
            this.txt_KG_Products.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumberMahsol_KeyPress);
            // 
            // PanelContainerAllAddMahsol
            // 
            this.PanelContainerAllAddMahsol.Controls.Add(this.btnSubmit);
            this.PanelContainerAllAddMahsol.Controls.Add(this.txtNameProduct);
            this.PanelContainerAllAddMahsol.Controls.Add(this.txtNumberProduct);
            this.PanelContainerAllAddMahsol.Controls.Add(this.txtFii);
            this.PanelContainerAllAddMahsol.Controls.Add(this.txt_KG_Products);
            this.PanelContainerAllAddMahsol.Enabled = false;
            this.PanelContainerAllAddMahsol.Location = new System.Drawing.Point(12, 158);
            this.PanelContainerAllAddMahsol.Name = "PanelContainerAllAddMahsol";
            this.PanelContainerAllAddMahsol.Size = new System.Drawing.Size(880, 285);
            this.PanelContainerAllAddMahsol.TabIndex = 3;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Animated = true;
            this.btnSubmit.BorderRadius = 18;
            this.btnSubmit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubmit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSubmit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSubmit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSubmit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSubmit.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(133)))), ((int)(((byte)(244)))), ((int)(((byte)(85)))));
            this.btnSubmit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Location = new System.Drawing.Point(16, 12);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(148, 44);
            this.btnSubmit.TabIndex = 4;
            this.btnSubmit.Text = "ثبت";
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // txtFii
            // 
            this.txtFii.BorderRadius = 18;
            this.txtFii.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFii.DefaultText = "";
            this.txtFii.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtFii.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtFii.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFii.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFii.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFii.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFii.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFii.Location = new System.Drawing.Point(218, 12);
            this.txtFii.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtFii.Name = "txtFii";
            this.txtFii.PlaceholderText = "فی را وارد کنید";
            this.txtFii.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFii.SelectedText = "";
            this.txtFii.Size = new System.Drawing.Size(144, 44);
            this.txtFii.TabIndex = 3;
            this.txtFii.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumberMahsol_KeyPress);
            // 
            // btnRegisterUser
            // 
            this.btnRegisterUser.Animated = true;
            this.btnRegisterUser.BorderRadius = 18;
            this.btnRegisterUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegisterUser.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnRegisterUser.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnRegisterUser.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnRegisterUser.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnRegisterUser.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(230)))), ((int)(((byte)(80)))));
            this.btnRegisterUser.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRegisterUser.ForeColor = System.Drawing.Color.White;
            this.btnRegisterUser.Location = new System.Drawing.Point(477, 85);
            this.btnRegisterUser.Name = "btnRegisterUser";
            this.btnRegisterUser.Size = new System.Drawing.Size(148, 44);
            this.btnRegisterUser.TabIndex = 4;
            this.btnRegisterUser.Text = "ثبت نام";
            this.btnRegisterUser.Click += new System.EventHandler(this.btnRegisterUser_Click);
            // 
            // panelShowMahsol
            // 
            this.panelShowMahsol.AutoScroll = true;
            this.panelShowMahsol.Location = new System.Drawing.Point(28, 233);
            this.panelShowMahsol.Name = "panelShowMahsol";
            this.panelShowMahsol.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.panelShowMahsol.Size = new System.Drawing.Size(847, 205);
            this.panelShowMahsol.TabIndex = 2;
            // 
            // StyleFrmAddUser
            // 
            this.StyleFrmAddUser.BorderRadius = 16;
            this.StyleFrmAddUser.ContainerControl = this;
            this.StyleFrmAddUser.DockIndicatorTransparencyValue = 0.6D;
            this.StyleFrmAddUser.TransparentWhileDrag = true;
            // 
            // grbContainerFrmAddUser
            // 
            this.grbContainerFrmAddUser.Controls.Add(this.guna2ImageButton1);
            this.grbContainerFrmAddUser.Controls.Add(this.lbltitelFrmAddUser);
            this.grbContainerFrmAddUser.Controls.Add(this.btnRegisterUser);
            this.grbContainerFrmAddUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grbContainerFrmAddUser.FillColor = System.Drawing.SystemColors.Control;
            this.grbContainerFrmAddUser.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grbContainerFrmAddUser.ForeColor = System.Drawing.Color.Transparent;
            this.grbContainerFrmAddUser.Location = new System.Drawing.Point(0, 0);
            this.grbContainerFrmAddUser.Name = "grbContainerFrmAddUser";
            this.grbContainerFrmAddUser.Size = new System.Drawing.Size(897, 450);
            this.grbContainerFrmAddUser.TabIndex = 8;
            // 
            // guna2ImageButton1
            // 
            this.guna2ImageButton1.BackColor = System.Drawing.Color.Transparent;
            this.guna2ImageButton1.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton1.HoverState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton1.Image = global::BonBar.Properties.Resources.CloseImage;
            this.guna2ImageButton1.ImageOffset = new System.Drawing.Point(0, 0);
            this.guna2ImageButton1.ImageRotate = 0F;
            this.guna2ImageButton1.Location = new System.Drawing.Point(845, 4);
            this.guna2ImageButton1.Name = "guna2ImageButton1";
            this.guna2ImageButton1.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton1.Size = new System.Drawing.Size(32, 32);
            this.guna2ImageButton1.TabIndex = 9;
            this.guna2ImageButton1.Click += new System.EventHandler(this.guna2ImageButton1_Click);
            // 
            // lbltitelFrmAddUser
            // 
            this.lbltitelFrmAddUser.AutoSize = true;
            this.lbltitelFrmAddUser.BackColor = System.Drawing.Color.Transparent;
            this.lbltitelFrmAddUser.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lbltitelFrmAddUser.ForeColor = System.Drawing.Color.Black;
            this.lbltitelFrmAddUser.Location = new System.Drawing.Point(354, 9);
            this.lbltitelFrmAddUser.Name = "lbltitelFrmAddUser";
            this.lbltitelFrmAddUser.Size = new System.Drawing.Size(189, 25);
            this.lbltitelFrmAddUser.TabIndex = 8;
            this.lbltitelFrmAddUser.Text = "اضافه کردن کاربر جدید";
            // 
            // FrmUser
            // 
            this.AcceptButton = this.btnSubmit;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(897, 450);
            this.Controls.Add(this.panelShowMahsol);
            this.Controls.Add(this.lblPhoneNumber);
            this.Controls.Add(this.lblUserName);
            this.Controls.Add(this.txtPhoneNumber);
            this.Controls.Add(this.txtUserName);
            this.Controls.Add(this.PanelContainerAllAddMahsol);
            this.Controls.Add(this.grbContainerFrmAddUser);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.Name = "FrmUser";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmUser";
            this.Load += new System.EventHandler(this.FrmUser_Load);
            this.PanelContainerAllAddMahsol.ResumeLayout(false);
            this.grbContainerFrmAddUser.ResumeLayout(false);
            this.grbContainerFrmAddUser.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2TextBox txtUserName;
        private System.Windows.Forms.Label lblUserName;
        private Guna.UI2.WinForms.Guna2TextBox txtPhoneNumber;
        private System.Windows.Forms.Label lblPhoneNumber;
        private Guna.UI2.WinForms.Guna2TextBox txtNameProduct;
        private Guna.UI2.WinForms.Guna2TextBox txtNumberProduct;
        private Guna.UI2.WinForms.Guna2TextBox txt_KG_Products;
        private Guna.UI2.WinForms.Guna2Panel PanelContainerAllAddMahsol;
        private Guna.UI2.WinForms.Guna2Button btnSubmit;
        private Guna.UI2.WinForms.Guna2TextBox txtFii;
        private Guna.UI2.WinForms.Guna2Button btnRegisterUser;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel panelShowMahsol;
        private Guna.UI2.WinForms.Guna2BorderlessForm StyleFrmAddUser;
        private Guna.UI2.WinForms.Guna2GroupBox grbContainerFrmAddUser;
        private System.Windows.Forms.Label lbltitelFrmAddUser;
        private Guna.UI2.WinForms.Guna2ImageButton guna2ImageButton1;
    }
}