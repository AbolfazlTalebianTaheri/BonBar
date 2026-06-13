namespace BonBar
{
    partial class FrmLoginUser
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
            this.grbStyleFrmLogin = new Guna.UI2.WinForms.Guna2GroupBox();
            this.btnLogin = new Guna.UI2.WinForms.Guna2GradientButton();
            this.LodingStyle = new Guna.UI2.WinForms.Guna2WinProgressIndicator();
            this.cmbWhoIesale = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblWhoIesale = new System.Windows.Forms.Label();
            this.lblShowCode = new System.Windows.Forms.Label();
            this.chbShowCode = new Guna.UI2.WinForms.Guna2CustomCheckBox();
            this.lblDuplicateCode = new System.Windows.Forms.Label();
            this.picExitApp = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.picRed = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.picYellow = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.lblEnterCode = new System.Windows.Forms.Label();
            this.lblPhoneNumber = new System.Windows.Forms.Label();
            this.txtCode = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtPhoneNumber = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnExit = new Guna.UI2.WinForms.Guna2CircleButton();
            this.FrmLoginStyler = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.grbStyleFrmLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picExitApp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picYellow)).BeginInit();
            this.SuspendLayout();
            // 
            // grbStyleFrmLogin
            // 
            this.grbStyleFrmLogin.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.grbStyleFrmLogin.BorderRadius = 15;
            this.grbStyleFrmLogin.Controls.Add(this.LodingStyle);
            this.grbStyleFrmLogin.Controls.Add(this.btnLogin);
            this.grbStyleFrmLogin.Controls.Add(this.cmbWhoIesale);
            this.grbStyleFrmLogin.Controls.Add(this.lblWhoIesale);
            this.grbStyleFrmLogin.Controls.Add(this.lblShowCode);
            this.grbStyleFrmLogin.Controls.Add(this.chbShowCode);
            this.grbStyleFrmLogin.Controls.Add(this.lblDuplicateCode);
            this.grbStyleFrmLogin.Controls.Add(this.picExitApp);
            this.grbStyleFrmLogin.Controls.Add(this.picRed);
            this.grbStyleFrmLogin.Controls.Add(this.picYellow);
            this.grbStyleFrmLogin.Controls.Add(this.lblEnterCode);
            this.grbStyleFrmLogin.Controls.Add(this.lblPhoneNumber);
            this.grbStyleFrmLogin.Controls.Add(this.txtCode);
            this.grbStyleFrmLogin.Controls.Add(this.txtPhoneNumber);
            this.grbStyleFrmLogin.Controls.Add(this.btnExit);
            this.grbStyleFrmLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grbStyleFrmLogin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grbStyleFrmLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.grbStyleFrmLogin.Location = new System.Drawing.Point(0, 0);
            this.grbStyleFrmLogin.Name = "grbStyleFrmLogin";
            this.grbStyleFrmLogin.Size = new System.Drawing.Size(398, 466);
            this.grbStyleFrmLogin.TabIndex = 0;
            // 
            // btnLogin
            // 
            this.btnLogin.Animated = true;
            this.btnLogin.BorderRadius = 18;
            this.btnLogin.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnLogin.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnLogin.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLogin.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLogin.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnLogin.FillColor = System.Drawing.Color.MediumSpringGreen;
            this.btnLogin.FillColor2 = System.Drawing.Color.MediumSpringGreen;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(97, 348);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(203, 45);
            this.btnLogin.TabIndex = 15;
            this.btnLogin.Text = "ورود";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // LodingStyle
            // 
            this.LodingStyle.Location = new System.Drawing.Point(149, 181);
            this.LodingStyle.Name = "LodingStyle";
            this.LodingStyle.Size = new System.Drawing.Size(90, 90);
            this.LodingStyle.TabIndex = 13;
            this.LodingStyle.Visible = false;
            // 
            // cmbWhoIesale
            // 
            this.cmbWhoIesale.BackColor = System.Drawing.Color.Transparent;
            this.cmbWhoIesale.BorderRadius = 17;
            this.cmbWhoIesale.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbWhoIesale.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWhoIesale.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbWhoIesale.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbWhoIesale.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbWhoIesale.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbWhoIesale.ItemHeight = 30;
            this.cmbWhoIesale.Location = new System.Drawing.Point(83, 181);
            this.cmbWhoIesale.Name = "cmbWhoIesale";
            this.cmbWhoIesale.Size = new System.Drawing.Size(234, 36);
            this.cmbWhoIesale.TabIndex = 11;
            // 
            // lblWhoIesale
            // 
            this.lblWhoIesale.AutoSize = true;
            this.lblWhoIesale.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWhoIesale.Location = new System.Drawing.Point(244, 154);
            this.lblWhoIesale.Name = "lblWhoIesale";
            this.lblWhoIesale.Size = new System.Drawing.Size(87, 20);
            this.lblWhoIesale.TabIndex = 12;
            this.lblWhoIesale.Text = "نام بارفروشی";
            // 
            // lblShowCode
            // 
            this.lblShowCode.AutoSize = true;
            this.lblShowCode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShowCode.Location = new System.Drawing.Point(157, 317);
            this.lblShowCode.Name = "lblShowCode";
            this.lblShowCode.Size = new System.Drawing.Size(118, 20);
            this.lblShowCode.TabIndex = 5;
            this.lblShowCode.Text = "نمایش کد پیامکی";
            // 
            // chbShowCode
            // 
            this.chbShowCode.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.chbShowCode.CheckedState.BorderRadius = 2;
            this.chbShowCode.CheckedState.BorderThickness = 0;
            this.chbShowCode.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.chbShowCode.Location = new System.Drawing.Point(128, 317);
            this.chbShowCode.Name = "chbShowCode";
            this.chbShowCode.Size = new System.Drawing.Size(20, 20);
            this.chbShowCode.TabIndex = 2;
            this.chbShowCode.Text = "guna2CustomCheckBox1";
            this.chbShowCode.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.chbShowCode.UncheckedState.BorderRadius = 2;
            this.chbShowCode.UncheckedState.BorderThickness = 0;
            this.chbShowCode.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.chbShowCode.Click += new System.EventHandler(this.chbShowPassWord_Click);
            // 
            // lblDuplicateCode
            // 
            this.lblDuplicateCode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDuplicateCode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDuplicateCode.Location = new System.Drawing.Point(120, 404);
            this.lblDuplicateCode.Name = "lblDuplicateCode";
            this.lblDuplicateCode.Size = new System.Drawing.Size(180, 20);
            this.lblDuplicateCode.TabIndex = 4;
            this.lblDuplicateCode.Text = "ارسال دوباره کد";
            this.lblDuplicateCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDuplicateCode.MouseLeave += new System.EventHandler(this.label2_MouseLeave);
            this.lblDuplicateCode.MouseHover += new System.EventHandler(this.label2_MouseHover);
            // 
            // picExitApp
            // 
            this.picExitApp.BackColor = System.Drawing.Color.Gainsboro;
            this.picExitApp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picExitApp.FillColor = System.Drawing.Color.Red;
            this.picExitApp.Image = global::BonBar.Properties.Resources.CloseImage;
            this.picExitApp.ImageRotate = 0F;
            this.picExitApp.Location = new System.Drawing.Point(359, 6);
            this.picExitApp.Name = "picExitApp";
            this.picExitApp.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.picExitApp.Size = new System.Drawing.Size(28, 28);
            this.picExitApp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picExitApp.TabIndex = 4;
            this.picExitApp.TabStop = false;
            this.picExitApp.Click += new System.EventHandler(this.picExitApp_Click);
            // 
            // picRed
            // 
            this.picRed.BackColor = System.Drawing.Color.Gainsboro;
            this.picRed.FillColor = System.Drawing.Color.Red;
            this.picRed.ImageRotate = 0F;
            this.picRed.Location = new System.Drawing.Point(4, 6);
            this.picRed.Name = "picRed";
            this.picRed.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.picRed.Size = new System.Drawing.Size(28, 27);
            this.picRed.TabIndex = 4;
            this.picRed.TabStop = false;
            // 
            // picYellow
            // 
            this.picYellow.BackColor = System.Drawing.Color.Gainsboro;
            this.picYellow.FillColor = System.Drawing.Color.Yellow;
            this.picYellow.ImageRotate = 0F;
            this.picYellow.Location = new System.Drawing.Point(38, 6);
            this.picYellow.Name = "picYellow";
            this.picYellow.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.picYellow.Size = new System.Drawing.Size(26, 27);
            this.picYellow.TabIndex = 3;
            this.picYellow.TabStop = false;
            // 
            // lblEnterCode
            // 
            this.lblEnterCode.AutoSize = true;
            this.lblEnterCode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEnterCode.Location = new System.Drawing.Point(176, 230);
            this.lblEnterCode.Name = "lblEnterCode";
            this.lblEnterCode.Size = new System.Drawing.Size(155, 20);
            this.lblEnterCode.TabIndex = 6;
            this.lblEnterCode.Text = "کد پیامکی را وارد نمایید";
            // 
            // lblPhoneNumber
            // 
            this.lblPhoneNumber.AutoSize = true;
            this.lblPhoneNumber.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhoneNumber.Location = new System.Drawing.Point(132, 69);
            this.lblPhoneNumber.Name = "lblPhoneNumber";
            this.lblPhoneNumber.Size = new System.Drawing.Size(194, 20);
            this.lblPhoneNumber.TabIndex = 7;
            this.lblPhoneNumber.Text = "شماره موبایل خود را وارد کنید";
            // 
            // txtCode
            // 
            this.txtCode.BorderRadius = 18;
            this.txtCode.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCode.DefaultText = "";
            this.txtCode.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtCode.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtCode.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCode.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCode.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtCode.Font = new System.Drawing.Font("B Nazanin", 10.2F);
            this.txtCode.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtCode.Location = new System.Drawing.Point(83, 258);
            this.txtCode.Margin = new System.Windows.Forms.Padding(4);
            this.txtCode.Name = "txtCode";
            this.txtCode.PasswordChar = '*';
            this.txtCode.PlaceholderText = "کد پیامکی ";
            this.txtCode.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtCode.SelectedText = "";
            this.txtCode.Size = new System.Drawing.Size(234, 47);
            this.txtCode.TabIndex = 1;
            this.txtCode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCode_KeyPress);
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
            this.txtPhoneNumber.Font = new System.Drawing.Font("B Nazanin", 10.2F);
            this.txtPhoneNumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPhoneNumber.Location = new System.Drawing.Point(83, 93);
            this.txtPhoneNumber.Margin = new System.Windows.Forms.Padding(4);
            this.txtPhoneNumber.Name = "txtPhoneNumber";
            this.txtPhoneNumber.PlaceholderText = "شماره تلفن";
            this.txtPhoneNumber.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtPhoneNumber.SelectedText = "";
            this.txtPhoneNumber.Size = new System.Drawing.Size(234, 47);
            this.txtPhoneNumber.TabIndex = 0;
            // 
            // btnExit
            // 
            this.btnExit.Animated = true;
            this.btnExit.AnimatedGIF = true;
            this.btnExit.BackColor = System.Drawing.Color.Transparent;
            this.btnExit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnExit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnExit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnExit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(359, 7);
            this.btnExit.Name = "btnExit";
            this.btnExit.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.btnExit.Size = new System.Drawing.Size(28, 27);
            this.btnExit.TabIndex = 8;
            this.btnExit.Text = "guna2CircleButton1";
            // 
            // FrmLoginStyler
            // 
            this.FrmLoginStyler.BorderRadius = 15;
            this.FrmLoginStyler.ContainerControl = this;
            this.FrmLoginStyler.DockIndicatorTransparencyValue = 0.6D;
            this.FrmLoginStyler.TransparentWhileDrag = true;
            // 
            // FrmLoginUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(398, 466);
            this.Controls.Add(this.grbStyleFrmLogin);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmLoginUser";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "بن بار";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmLoginUser_FormClosing);
            this.Load += new System.EventHandler(this.FrmLoginUser_Load);
            this.grbStyleFrmLogin.ResumeLayout(false);
            this.grbStyleFrmLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picExitApp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picYellow)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2GroupBox grbStyleFrmLogin;
        private Guna.UI2.WinForms.Guna2TextBox txtPhoneNumber;
        private System.Windows.Forms.Label lblPhoneNumber;
        private Guna.UI2.WinForms.Guna2CirclePictureBox picYellow;
        private Guna.UI2.WinForms.Guna2CirclePictureBox picRed;
        private Guna.UI2.WinForms.Guna2TextBox txtCode;
        private System.Windows.Forms.Label lblEnterCode;
        private System.Windows.Forms.Label lblDuplicateCode;
        private Guna.UI2.WinForms.Guna2CustomCheckBox chbShowCode;
        private System.Windows.Forms.Label lblShowCode;
        private Guna.UI2.WinForms.Guna2CirclePictureBox picExitApp;
        private Guna.UI2.WinForms.Guna2CircleButton btnExit;
        private Guna.UI2.WinForms.Guna2BorderlessForm FrmLoginStyler;
        private Guna.UI2.WinForms.Guna2WinProgressIndicator LodingStyle;
        private Guna.UI2.WinForms.Guna2ComboBox cmbWhoIesale;
        private System.Windows.Forms.Label lblWhoIesale;
        private Guna.UI2.WinForms.Guna2GradientButton btnLogin;
    }
}

