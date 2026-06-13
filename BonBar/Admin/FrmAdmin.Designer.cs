namespace BonBar
{
    partial class FrmAdmin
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.grbContainerFrmStyle = new Guna.UI2.WinForms.Guna2GroupBox();
            this.LodingStyle = new Guna.UI2.WinForms.Guna2WinProgressIndicator();
            this.btnFare = new Guna.UI2.WinForms.Guna2Button();
            this.btnMangeProducts = new Guna.UI2.WinForms.Guna2Button();
            this.btnMangeUser = new Guna.UI2.WinForms.Guna2Button();
            this.btnShowUses = new Guna.UI2.WinForms.Guna2Button();
            this.panelMenu = new Guna.UI2.WinForms.Guna2Panel();
            this.imgCloseFrmAdmin = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.picIconeFrmAdmin = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.lblTitelFrmAdmin = new System.Windows.Forms.Label();
            this.panelUsers = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.panelShowUser = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.dgvUsers = new Guna.UI2.WinForms.Guna2DataGridView();
            this.ColNumberUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColUseNmae = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColphoneNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColEdit = new System.Windows.Forms.DataGridViewButtonColumn();
            this.ColDelete = new System.Windows.Forms.DataGridViewButtonColumn();
            this.ColEditBarnomr = new System.Windows.Forms.DataGridViewButtonColumn();
            this.txtSerchUser = new Guna.UI2.WinForms.Guna2TextBox();
            this.StylerFrmManageUser = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.grbContainerFrmStyle.SuspendLayout();
            this.panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgCloseFrmAdmin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIconeFrmAdmin)).BeginInit();
            this.panelUsers.SuspendLayout();
            this.panelShowUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.SuspendLayout();
            // 
            // grbContainerFrmStyle
            // 
            this.grbContainerFrmStyle.Controls.Add(this.LodingStyle);
            this.grbContainerFrmStyle.Controls.Add(this.panelMenu);
            this.grbContainerFrmStyle.Controls.Add(this.imgCloseFrmAdmin);
            this.grbContainerFrmStyle.Controls.Add(this.picIconeFrmAdmin);
            this.grbContainerFrmStyle.Controls.Add(this.lblTitelFrmAdmin);
            this.grbContainerFrmStyle.Controls.Add(this.panelUsers);
            this.grbContainerFrmStyle.CustomBorderThickness = new System.Windows.Forms.Padding(0, 50, 0, 0);
            this.grbContainerFrmStyle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grbContainerFrmStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grbContainerFrmStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.grbContainerFrmStyle.Location = new System.Drawing.Point(0, 0);
            this.grbContainerFrmStyle.Name = "grbContainerFrmStyle";
            this.grbContainerFrmStyle.Size = new System.Drawing.Size(749, 589);
            this.grbContainerFrmStyle.TabIndex = 1;
            // 
            // LodingStyle
            // 
            this.LodingStyle.BackColor = System.Drawing.Color.Transparent;
            this.LodingStyle.Location = new System.Drawing.Point(335, 252);
            this.LodingStyle.Name = "LodingStyle";
            this.LodingStyle.Size = new System.Drawing.Size(93, 93);
            this.LodingStyle.TabIndex = 11;
            this.LodingStyle.Visible = false;
            // 
            // btnFare
            // 
            this.btnFare.Animated = true;
            this.btnFare.BackColor = System.Drawing.Color.Transparent;
            this.btnFare.BorderRadius = 16;
            this.btnFare.BorderThickness = 1;
            this.btnFare.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFare.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnFare.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnFare.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnFare.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnFare.FillColor = System.Drawing.Color.Transparent;
            this.btnFare.Font = new System.Drawing.Font("Segoe UI", 9.6F);
            this.btnFare.ForeColor = System.Drawing.Color.DimGray;
            this.btnFare.Location = new System.Drawing.Point(225, 139);
            this.btnFare.Name = "btnFare";
            this.btnFare.Size = new System.Drawing.Size(188, 48);
            this.btnFare.TabIndex = 2;
            this.btnFare.Text = "نرخ کرایه";
            this.btnFare.Click += new System.EventHandler(this.btnFare_Click);
            // 
            // btnMangeProducts
            // 
            this.btnMangeProducts.Animated = true;
            this.btnMangeProducts.BackColor = System.Drawing.Color.Transparent;
            this.btnMangeProducts.BorderRadius = 16;
            this.btnMangeProducts.BorderThickness = 1;
            this.btnMangeProducts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMangeProducts.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnMangeProducts.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnMangeProducts.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnMangeProducts.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnMangeProducts.FillColor = System.Drawing.Color.Transparent;
            this.btnMangeProducts.Font = new System.Drawing.Font("Segoe UI", 9.6F);
            this.btnMangeProducts.ForeColor = System.Drawing.Color.DimGray;
            this.btnMangeProducts.Location = new System.Drawing.Point(225, 76);
            this.btnMangeProducts.Name = "btnMangeProducts";
            this.btnMangeProducts.Size = new System.Drawing.Size(188, 48);
            this.btnMangeProducts.TabIndex = 1;
            this.btnMangeProducts.Text = "مدیریت محصولات";
            this.btnMangeProducts.Click += new System.EventHandler(this.btnAddProducts_Click);
            // 
            // btnMangeUser
            // 
            this.btnMangeUser.Animated = true;
            this.btnMangeUser.BackColor = System.Drawing.Color.Transparent;
            this.btnMangeUser.BorderRadius = 16;
            this.btnMangeUser.BorderThickness = 1;
            this.btnMangeUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMangeUser.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnMangeUser.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnMangeUser.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnMangeUser.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnMangeUser.FillColor = System.Drawing.Color.Transparent;
            this.btnMangeUser.Font = new System.Drawing.Font("Segoe UI", 9.6F);
            this.btnMangeUser.ForeColor = System.Drawing.Color.DimGray;
            this.btnMangeUser.Location = new System.Drawing.Point(225, 13);
            this.btnMangeUser.Name = "btnMangeUser";
            this.btnMangeUser.Size = new System.Drawing.Size(188, 48);
            this.btnMangeUser.TabIndex = 0;
            this.btnMangeUser.Text = "مدیریت کاربران";
            this.btnMangeUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // btnShowUses
            // 
            this.btnShowUses.Animated = true;
            this.btnShowUses.BackColor = System.Drawing.Color.Transparent;
            this.btnShowUses.BorderRadius = 16;
            this.btnShowUses.BorderThickness = 1;
            this.btnShowUses.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowUses.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnShowUses.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnShowUses.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnShowUses.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnShowUses.FillColor = System.Drawing.Color.Transparent;
            this.btnShowUses.Font = new System.Drawing.Font("Segoe UI", 9.6F);
            this.btnShowUses.ForeColor = System.Drawing.Color.DimGray;
            this.btnShowUses.Location = new System.Drawing.Point(16, 139);
            this.btnShowUses.Name = "btnShowUses";
            this.btnShowUses.Size = new System.Drawing.Size(188, 48);
            this.btnShowUses.TabIndex = 2;
            this.btnShowUses.Text = "نمایش کاربران";
            this.btnShowUses.Click += new System.EventHandler(this.btnShowUses_Click);
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.Transparent;
            this.panelMenu.Controls.Add(this.btnFare);
            this.panelMenu.Controls.Add(this.btnShowUses);
            this.panelMenu.Controls.Add(this.btnMangeProducts);
            this.panelMenu.Controls.Add(this.btnMangeUser);
            this.panelMenu.Location = new System.Drawing.Point(324, 59);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(425, 197);
            this.panelMenu.TabIndex = 9;
            // 
            // imgCloseFrmAdmin
            // 
            this.imgCloseFrmAdmin.BackColor = System.Drawing.Color.Transparent;
            this.imgCloseFrmAdmin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.imgCloseFrmAdmin.Image = global::BonBar.Properties.Resources.CloseImage;
            this.imgCloseFrmAdmin.ImageRotate = 0F;
            this.imgCloseFrmAdmin.Location = new System.Drawing.Point(681, 4);
            this.imgCloseFrmAdmin.Name = "imgCloseFrmAdmin";
            this.imgCloseFrmAdmin.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.imgCloseFrmAdmin.Size = new System.Drawing.Size(52, 49);
            this.imgCloseFrmAdmin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgCloseFrmAdmin.TabIndex = 8;
            this.imgCloseFrmAdmin.TabStop = false;
            this.imgCloseFrmAdmin.Click += new System.EventHandler(this.imgCloseFrmAdmin_Click);
            // 
            // picIconeFrmAdmin
            // 
            this.picIconeFrmAdmin.BackColor = System.Drawing.Color.Transparent;
            this.picIconeFrmAdmin.FillColor = System.Drawing.Color.Gray;
            this.picIconeFrmAdmin.ImageRotate = 0F;
            this.picIconeFrmAdmin.Location = new System.Drawing.Point(11, 3);
            this.picIconeFrmAdmin.Name = "picIconeFrmAdmin";
            this.picIconeFrmAdmin.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.picIconeFrmAdmin.Size = new System.Drawing.Size(52, 49);
            this.picIconeFrmAdmin.TabIndex = 8;
            this.picIconeFrmAdmin.TabStop = false;
            // 
            // lblTitelFrmAdmin
            // 
            this.lblTitelFrmAdmin.AutoSize = true;
            this.lblTitelFrmAdmin.BackColor = System.Drawing.Color.Transparent;
            this.lblTitelFrmAdmin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitelFrmAdmin.ForeColor = System.Drawing.Color.Black;
            this.lblTitelFrmAdmin.Location = new System.Drawing.Point(332, 18);
            this.lblTitelFrmAdmin.Name = "lblTitelFrmAdmin";
            this.lblTitelFrmAdmin.Size = new System.Drawing.Size(92, 28);
            this.lblTitelFrmAdmin.TabIndex = 7;
            this.lblTitelFrmAdmin.Text = "پنل ادمین";
            // 
            // panelUsers
            // 
            this.panelUsers.BackColor = System.Drawing.Color.Transparent;
            this.panelUsers.BorderRadius = 25;
            this.panelUsers.Controls.Add(this.panelShowUser);
            this.panelUsers.Controls.Add(this.txtSerchUser);
            this.panelUsers.FillColor = System.Drawing.Color.Gainsboro;
            this.panelUsers.FillColor2 = System.Drawing.Color.Gainsboro;
            this.panelUsers.FillColor3 = System.Drawing.Color.Gainsboro;
            this.panelUsers.FillColor4 = System.Drawing.Color.Gainsboro;
            this.panelUsers.Location = new System.Drawing.Point(12, 271);
            this.panelUsers.Name = "panelUsers";
            this.panelUsers.Size = new System.Drawing.Size(725, 310);
            this.panelUsers.TabIndex = 4;
            // 
            // panelShowUser
            // 
            this.panelShowUser.BorderRadius = 20;
            this.panelShowUser.Controls.Add(this.dgvUsers);
            this.panelShowUser.Location = new System.Drawing.Point(42, 108);
            this.panelShowUser.Name = "panelShowUser";
            this.panelShowUser.Size = new System.Drawing.Size(646, 172);
            this.panelShowUser.TabIndex = 9;
            // 
            // dgvUsers
            // 
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvUsers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvUsers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvUsers.ColumnHeadersHeight = 22;
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColNumberUser,
            this.ColUseNmae,
            this.ColphoneNumber,
            this.ColEdit,
            this.ColDelete,
            this.ColEditBarnomr});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvUsers.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUsers.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvUsers.Location = new System.Drawing.Point(0, 0);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.RowHeadersWidth = 51;
            this.dgvUsers.RowTemplate.Height = 24;
            this.dgvUsers.Size = new System.Drawing.Size(646, 172);
            this.dgvUsers.TabIndex = 0;
            this.dgvUsers.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvUsers.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvUsers.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvUsers.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvUsers.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvUsers.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvUsers.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvUsers.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvUsers.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvUsers.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvUsers.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvUsers.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvUsers.ThemeStyle.HeaderStyle.Height = 22;
            this.dgvUsers.ThemeStyle.ReadOnly = true;
            this.dgvUsers.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvUsers.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvUsers.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvUsers.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvUsers.ThemeStyle.RowsStyle.Height = 24;
            this.dgvUsers.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvUsers.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvUsers.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsers_CellContentClick);
            // 
            // ColNumberUser
            // 
            this.ColNumberUser.DataPropertyName = "Id";
            this.ColNumberUser.FillWeight = 22F;
            this.ColNumberUser.HeaderText = "شماره ردیف";
            this.ColNumberUser.MinimumWidth = 6;
            this.ColNumberUser.Name = "ColNumberUser";
            this.ColNumberUser.ReadOnly = true;
            // 
            // ColUseNmae
            // 
            this.ColUseNmae.DataPropertyName = "UserName";
            this.ColUseNmae.FillWeight = 31F;
            this.ColUseNmae.HeaderText = "نام کاربری";
            this.ColUseNmae.MinimumWidth = 6;
            this.ColUseNmae.Name = "ColUseNmae";
            this.ColUseNmae.ReadOnly = true;
            // 
            // ColphoneNumber
            // 
            this.ColphoneNumber.DataPropertyName = "PhoneNumber";
            this.ColphoneNumber.FillWeight = 25F;
            this.ColphoneNumber.HeaderText = "شماره تلفن";
            this.ColphoneNumber.MinimumWidth = 6;
            this.ColphoneNumber.Name = "ColphoneNumber";
            this.ColphoneNumber.ReadOnly = true;
            // 
            // ColEdit
            // 
            this.ColEdit.FillWeight = 16.16404F;
            this.ColEdit.HeaderText = "ویرایش";
            this.ColEdit.MinimumWidth = 6;
            this.ColEdit.Name = "ColEdit";
            this.ColEdit.ReadOnly = true;
            this.ColEdit.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColEdit.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // ColDelete
            // 
            this.ColDelete.FillWeight = 16.16404F;
            this.ColDelete.HeaderText = "خذف";
            this.ColDelete.MinimumWidth = 6;
            this.ColDelete.Name = "ColDelete";
            this.ColDelete.ReadOnly = true;
            this.ColDelete.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColDelete.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // ColEditBarnomr
            // 
            this.ColEditBarnomr.FillWeight = 20.20506F;
            this.ColEditBarnomr.HeaderText = "بارنومه";
            this.ColEditBarnomr.MinimumWidth = 6;
            this.ColEditBarnomr.Name = "ColEditBarnomr";
            this.ColEditBarnomr.ReadOnly = true;
            // 
            // txtSerchUser
            // 
            this.txtSerchUser.BackColor = System.Drawing.Color.Transparent;
            this.txtSerchUser.BorderRadius = 17;
            this.txtSerchUser.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSerchUser.DefaultText = "";
            this.txtSerchUser.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSerchUser.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSerchUser.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSerchUser.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSerchUser.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSerchUser.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSerchUser.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSerchUser.IconLeft = global::BonBar.Properties.Resources.SercheIcone;
            this.txtSerchUser.Location = new System.Drawing.Point(42, 16);
            this.txtSerchUser.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSerchUser.Name = "txtSerchUser";
            this.txtSerchUser.PlaceholderText = "نام کاربری را وارد نمایید";
            this.txtSerchUser.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtSerchUser.SelectedText = "";
            this.txtSerchUser.Size = new System.Drawing.Size(646, 53);
            this.txtSerchUser.TabIndex = 0;
            this.txtSerchUser.TextChanged += new System.EventHandler(this.txtSerchUser_TextChanged);
            // 
            // StylerFrmManageUser
            // 
            this.StylerFrmManageUser.BorderRadius = 25;
            this.StylerFrmManageUser.ContainerControl = this;
            this.StylerFrmManageUser.DockIndicatorTransparencyValue = 0.6D;
            this.StylerFrmManageUser.TransparentWhileDrag = true;
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 15;
            this.guna2Elipse1.TargetControl = this.panelShowUser;
            // 
            // FrmAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(749, 589);
            this.Controls.Add(this.grbContainerFrmStyle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmAdmin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmManageUser";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmManageUser_FormClosing);
            this.Load += new System.EventHandler(this.FrmAdmin_Load);
            this.grbContainerFrmStyle.ResumeLayout(false);
            this.grbContainerFrmStyle.PerformLayout();
            this.panelMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.imgCloseFrmAdmin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIconeFrmAdmin)).EndInit();
            this.panelUsers.ResumeLayout(false);
            this.panelShowUser.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2GroupBox grbContainerFrmStyle;
        private Guna.UI2.WinForms.Guna2CirclePictureBox imgCloseFrmAdmin;
        private Guna.UI2.WinForms.Guna2CirclePictureBox picIconeFrmAdmin;
        private System.Windows.Forms.Label lblTitelFrmAdmin;
        private Guna.UI2.WinForms.Guna2Button btnFare;
        private Guna.UI2.WinForms.Guna2Button btnMangeProducts;
        private Guna.UI2.WinForms.Guna2Button btnMangeUser;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel panelUsers;
        private Guna.UI2.WinForms.Guna2TextBox txtSerchUser;
        private Guna.UI2.WinForms.Guna2BorderlessForm StylerFrmManageUser;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel panelShowUser;
        private Guna.UI2.WinForms.Guna2DataGridView dgvUsers;
        private Guna.UI2.WinForms.Guna2Button btnShowUses;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColNumberUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColUseNmae;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColphoneNumber;
        private System.Windows.Forms.DataGridViewButtonColumn ColEdit;
        private System.Windows.Forms.DataGridViewButtonColumn ColDelete;
        private System.Windows.Forms.DataGridViewButtonColumn ColEditBarnomr;
        private Guna.UI2.WinForms.Guna2Panel panelMenu;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2WinProgressIndicator LodingStyle;
    }
}