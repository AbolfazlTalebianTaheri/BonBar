namespace BonBar
{
    partial class FrmLogin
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
            Guna.UI2.WinForms.Guna2GradientButton btnLogin;
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            this.lblPassWord = new Guna.UI2.WinForms.Guna2GroupBox();
            this.lblShowCode = new System.Windows.Forms.Label();
            this.chbShowCode = new Guna.UI2.WinForms.Guna2CustomCheckBox();
            this.lblDuplicateCode = new System.Windows.Forms.Label();
            this.picExitApp = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.picRed = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.picYellow = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.lblEnterCode = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.txtCode = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtUserName = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnExit = new Guna.UI2.WinForms.Guna2CircleButton();
            this.TimerLodingFrmProductInvoice = new System.Windows.Forms.Timer(this.components);
            this.FrmLoginStyler = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            btnLogin = new Guna.UI2.WinForms.Guna2GradientButton();
            this.lblPassWord.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picExitApp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picYellow)).BeginInit();
            this.SuspendLayout();
            // 
            // btnLogin
            // 
            btnLogin.Animated = true;
            btnLogin.AnimatedGIF = true;
            btnLogin.BorderRadius = 20;
            btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            btnLogin.CustomizableEdges = customizableEdges1;
            btnLogin.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            btnLogin.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            btnLogin.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            btnLogin.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            btnLogin.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            btnLogin.FillColor = System.Drawing.Color.MediumSpringGreen;
            btnLogin.FillColor2 = System.Drawing.Color.MediumSpringGreen;
            btnLogin.FocusedColor = System.Drawing.Color.Lime;
            btnLogin.Font = new System.Drawing.Font("Segoe UI Black", 13.8F, System.Drawing.FontStyle.Bold);
            btnLogin.ForeColor = System.Drawing.Color.White;
            btnLogin.Location = new System.Drawing.Point(97, 253);
            btnLogin.Name = "btnLogin";
            btnLogin.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnLogin.Size = new System.Drawing.Size(203, 45);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "ورود";
            btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // lblPassWord
            // 
            this.lblPassWord.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblPassWord.BorderRadius = 15;
            this.lblPassWord.Controls.Add(this.lblShowCode);
            this.lblPassWord.Controls.Add(this.chbShowCode);
            this.lblPassWord.Controls.Add(btnLogin);
            this.lblPassWord.Controls.Add(this.lblDuplicateCode);
            this.lblPassWord.Controls.Add(this.picExitApp);
            this.lblPassWord.Controls.Add(this.picRed);
            this.lblPassWord.Controls.Add(this.picYellow);
            this.lblPassWord.Controls.Add(this.lblEnterCode);
            this.lblPassWord.Controls.Add(this.lblUserName);
            this.lblPassWord.Controls.Add(this.txtCode);
            this.lblPassWord.Controls.Add(this.txtUserName);
            this.lblPassWord.Controls.Add(this.btnExit);
            this.lblPassWord.CustomizableEdges = customizableEdges13;
            this.lblPassWord.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPassWord.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.lblPassWord.Location = new System.Drawing.Point(-1, 3);
            this.lblPassWord.Name = "lblPassWord";
            this.lblPassWord.ShadowDecoration.CustomizableEdges = customizableEdges14;
            this.lblPassWord.Size = new System.Drawing.Size(400, 364);
            this.lblPassWord.TabIndex = 0;
            this.lblPassWord.Click += new System.EventHandler(this.lblPassWord_Click);
            // 
            // lblShowCode
            // 
            this.lblShowCode.AutoSize = true;
            this.lblShowCode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShowCode.Location = new System.Drawing.Point(157, 228);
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
            this.chbShowCode.CustomizableEdges = customizableEdges3;
            this.chbShowCode.Location = new System.Drawing.Point(128, 228);
            this.chbShowCode.Name = "chbShowCode";
            this.chbShowCode.ShadowDecoration.CustomizableEdges = customizableEdges4;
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
            this.lblDuplicateCode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDuplicateCode.Location = new System.Drawing.Point(120, 315);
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
            this.picExitApp.FillColor = System.Drawing.Color.Red;
            this.picExitApp.Image = global::BonBar.Properties.Resources.CloseImage;
            this.picExitApp.ImageRotate = 0F;
            this.picExitApp.Location = new System.Drawing.Point(359, 6);
            this.picExitApp.Name = "picExitApp";
            this.picExitApp.ShadowDecoration.CustomizableEdges = customizableEdges5;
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
            this.picRed.ShadowDecoration.CustomizableEdges = customizableEdges6;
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
            this.picYellow.ShadowDecoration.CustomizableEdges = customizableEdges7;
            this.picYellow.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.picYellow.Size = new System.Drawing.Size(26, 27);
            this.picYellow.TabIndex = 3;
            this.picYellow.TabStop = false;
            // 
            // lblEnterCode
            // 
            this.lblEnterCode.AutoSize = true;
            this.lblEnterCode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEnterCode.Location = new System.Drawing.Point(169, 141);
            this.lblEnterCode.Name = "lblEnterCode";
            this.lblEnterCode.Size = new System.Drawing.Size(155, 20);
            this.lblEnterCode.TabIndex = 6;
            this.lblEnterCode.Text = "کد پیامکی را وارد نمایید";
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName.Location = new System.Drawing.Point(121, 62);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(210, 20);
            this.lblUserName.TabIndex = 7;
            this.lblUserName.Text = "اطلاعات کاربری خود  را وارد کنید";
            // 
            // txtCode
            // 
            this.txtCode.BorderRadius = 18;
            this.txtCode.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCode.CustomizableEdges = customizableEdges8;
            this.txtCode.DefaultText = "";
            this.txtCode.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtCode.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtCode.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCode.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCode.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtCode.Font = new System.Drawing.Font("B Nazanin", 10.2F);
            this.txtCode.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtCode.Location = new System.Drawing.Point(83, 169);
            this.txtCode.Margin = new System.Windows.Forms.Padding(4);
            this.txtCode.Name = "txtCode";
            this.txtCode.PasswordChar = '*';
            this.txtCode.PlaceholderText = "کد پیامکی ";
            this.txtCode.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtCode.SelectedText = "";
            this.txtCode.ShadowDecoration.CustomizableEdges = customizableEdges9;
            this.txtCode.Size = new System.Drawing.Size(234, 47);
            this.txtCode.TabIndex = 1;
            this.txtCode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCode_KeyPress);
            // 
            // txtUserName
            // 
            this.txtUserName.BorderRadius = 18;
            this.txtUserName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUserName.CustomizableEdges = customizableEdges10;
            this.txtUserName.DefaultText = "";
            this.txtUserName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtUserName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtUserName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUserName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUserName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtUserName.Font = new System.Drawing.Font("B Nazanin", 10.2F);
            this.txtUserName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtUserName.Location = new System.Drawing.Point(83, 87);
            this.txtUserName.Margin = new System.Windows.Forms.Padding(4);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.PlaceholderText = "نام کاربری";
            this.txtUserName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtUserName.SelectedText = "";
            this.txtUserName.ShadowDecoration.CustomizableEdges = customizableEdges11;
            this.txtUserName.Size = new System.Drawing.Size(234, 47);
            this.txtUserName.TabIndex = 0;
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
            this.btnExit.ShadowDecoration.CustomizableEdges = customizableEdges12;
            this.btnExit.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.btnExit.Size = new System.Drawing.Size(28, 27);
            this.btnExit.TabIndex = 8;
            this.btnExit.Text = "guna2CircleButton1";
            // 
            // TimerLodingFrmProductInvoice
            // 
            this.TimerLodingFrmProductInvoice.Tick += new System.EventHandler(this.TimerLodingFrmProductInvoice_Tick);
            // 
            // FrmLoginStyler
            // 
            this.FrmLoginStyler.BorderRadius = 15;
            this.FrmLoginStyler.ContainerControl = this;
            this.FrmLoginStyler.DockIndicatorTransparencyValue = 0.6D;
            this.FrmLoginStyler.TransparentWhileDrag = true;
            // 
            // FrmLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(398, 367);
            this.Controls.Add(this.lblPassWord);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "بن بار";
            this.lblPassWord.ResumeLayout(false);
            this.lblPassWord.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picExitApp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picYellow)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2GroupBox lblPassWord;
        private Guna.UI2.WinForms.Guna2TextBox txtUserName;
        private System.Windows.Forms.Label lblUserName;
        private Guna.UI2.WinForms.Guna2CirclePictureBox picYellow;
        private Guna.UI2.WinForms.Guna2CirclePictureBox picRed;
        private Guna.UI2.WinForms.Guna2TextBox txtCode;
        private System.Windows.Forms.Label lblEnterCode;
        private System.Windows.Forms.Label lblDuplicateCode;
        private Guna.UI2.WinForms.Guna2CustomCheckBox chbShowCode;
        private System.Windows.Forms.Label lblShowCode;
        private Guna.UI2.WinForms.Guna2CirclePictureBox picExitApp;
        private Guna.UI2.WinForms.Guna2CircleButton btnExit;
        private System.Windows.Forms.Timer TimerLodingFrmProductInvoice;
        private Guna.UI2.WinForms.Guna2BorderlessForm FrmLoginStyler;
    }
}

