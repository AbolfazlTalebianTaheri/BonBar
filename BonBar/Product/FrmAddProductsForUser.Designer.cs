namespace BonBar
{
    partial class FrmAddProductsForUser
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.StyleFrmAddProductsForUser = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.lblProductName = new System.Windows.Forms.Label();
            this.cmbProductName = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.dgvProductsUser = new Guna.UI2.WinForms.Guna2DataGridView();
            this.ColNumberProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColNameProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColSalary = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColKG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColFii = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColData = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDelete = new System.Windows.Forms.DataGridViewButtonColumn();
            this.ColEdite = new System.Windows.Forms.DataGridViewButtonColumn();
            this.imgCloseFrmAdmin = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.txtQuantity = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_KG_Products = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtFii = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnSubmit = new Guna.UI2.WinForms.Guna2Button();
            this.cmbDay = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbMonth = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbYear = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblNameUser = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnShowProductsInTime = new Guna.UI2.WinForms.Guna2Button();
            this.btnShowAllProduct = new Guna.UI2.WinForms.Guna2Button();
            this.guna2CustomGradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductsUser)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgCloseFrmAdmin)).BeginInit();
            this.SuspendLayout();
            // 
            // StyleFrmAddProductsForUser
            // 
            this.StyleFrmAddProductsForUser.BorderRadius = 45;
            this.StyleFrmAddProductsForUser.ContainerControl = this;
            this.StyleFrmAddProductsForUser.DockIndicatorTransparencyValue = 0.6D;
            this.StyleFrmAddProductsForUser.TransparentWhileDrag = true;
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Font = new System.Drawing.Font("Verdana", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductName.Location = new System.Drawing.Point(361, 85);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(146, 34);
            this.lblProductName.TabIndex = 0;
            this.lblProductName.Text = "اسم محصول";
            // 
            // cmbProductName
            // 
            this.cmbProductName.BackColor = System.Drawing.Color.Transparent;
            this.cmbProductName.BorderRadius = 17;
            this.cmbProductName.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbProductName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProductName.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbProductName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbProductName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbProductName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbProductName.ItemHeight = 30;
            this.cmbProductName.Location = new System.Drawing.Point(22, 80);
            this.cmbProductName.Name = "cmbProductName";
            this.cmbProductName.Size = new System.Drawing.Size(192, 36);
            this.cmbProductName.TabIndex = 1;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Verdana", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuantity.Location = new System.Drawing.Point(433, 143);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(65, 34);
            this.lblQuantity.TabIndex = 0;
            this.lblQuantity.Text = "تعداد";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Verdana", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(453, 265);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 34);
            this.label2.TabIndex = 0;
            this.label2.Text = "فی";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(437, 203);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 34);
            this.label3.TabIndex = 0;
            this.label3.Text = "وزن";
            // 
            // guna2CustomGradientPanel1
            // 
            this.guna2CustomGradientPanel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2CustomGradientPanel1.BorderRadius = 25;
            this.guna2CustomGradientPanel1.Controls.Add(this.dgvProductsUser);
            this.guna2CustomGradientPanel1.FillColor = System.Drawing.Color.Silver;
            this.guna2CustomGradientPanel1.FillColor4 = System.Drawing.Color.Silver;
            this.guna2CustomGradientPanel1.Location = new System.Drawing.Point(22, 447);
            this.guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            this.guna2CustomGradientPanel1.Size = new System.Drawing.Size(472, 157);
            this.guna2CustomGradientPanel1.TabIndex = 2;
            // 
            // dgvProductsUser
            // 
            this.dgvProductsUser.AllowUserToAddRows = false;
            this.dgvProductsUser.AllowUserToDeleteRows = false;
            this.dgvProductsUser.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("B Nazanin", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvProductsUser.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("B Nazanin", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvProductsUser.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvProductsUser.ColumnHeadersHeight = 34;
            this.dgvProductsUser.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvProductsUser.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColNumberProduct,
            this.ColNameProduct,
            this.ColQuantity,
            this.ColSalary,
            this.ColKG,
            this.ColFii,
            this.ColData,
            this.ColDelete,
            this.ColEdite});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("B Nazanin", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvProductsUser.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvProductsUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProductsUser.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvProductsUser.Location = new System.Drawing.Point(0, 0);
            this.dgvProductsUser.Name = "dgvProductsUser";
            this.dgvProductsUser.ReadOnly = true;
            this.dgvProductsUser.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvProductsUser.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvProductsUser.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvProductsUser.RowHeadersVisible = false;
            this.dgvProductsUser.RowHeadersWidth = 51;
            this.dgvProductsUser.RowTemplate.Height = 24;
            this.dgvProductsUser.Size = new System.Drawing.Size(472, 157);
            this.dgvProductsUser.TabIndex = 0;
            this.dgvProductsUser.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvProductsUser.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvProductsUser.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvProductsUser.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvProductsUser.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvProductsUser.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvProductsUser.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvProductsUser.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvProductsUser.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvProductsUser.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvProductsUser.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvProductsUser.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvProductsUser.ThemeStyle.HeaderStyle.Height = 34;
            this.dgvProductsUser.ThemeStyle.ReadOnly = true;
            this.dgvProductsUser.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvProductsUser.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvProductsUser.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvProductsUser.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvProductsUser.ThemeStyle.RowsStyle.Height = 24;
            this.dgvProductsUser.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvProductsUser.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvProductsUser.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsers_CellContentClick);
            // 
            // ColNumberProduct
            // 
            this.ColNumberProduct.DataPropertyName = "Id";
            this.ColNumberProduct.HeaderText = "شماره محصول";
            this.ColNumberProduct.MinimumWidth = 6;
            this.ColNumberProduct.Name = "ColNumberProduct";
            this.ColNumberProduct.ReadOnly = true;
            // 
            // ColNameProduct
            // 
            this.ColNameProduct.DataPropertyName = "Name";
            this.ColNameProduct.HeaderText = "اسم محصول";
            this.ColNameProduct.MinimumWidth = 6;
            this.ColNameProduct.Name = "ColNameProduct";
            this.ColNameProduct.ReadOnly = true;
            // 
            // ColQuantity
            // 
            this.ColQuantity.DataPropertyName = "Quantity";
            this.ColQuantity.HeaderText = "تعداد";
            this.ColQuantity.MinimumWidth = 6;
            this.ColQuantity.Name = "ColQuantity";
            this.ColQuantity.ReadOnly = true;
            // 
            // ColSalary
            // 
            this.ColSalary.DataPropertyName = "Salary";
            this.ColSalary.HeaderText = "کرایه";
            this.ColSalary.MinimumWidth = 6;
            this.ColSalary.Name = "ColSalary";
            this.ColSalary.ReadOnly = true;
            // 
            // ColKG
            // 
            this.ColKG.DataPropertyName = "KG";
            this.ColKG.HeaderText = "وزن";
            this.ColKG.MinimumWidth = 6;
            this.ColKG.Name = "ColKG";
            this.ColKG.ReadOnly = true;
            // 
            // ColFii
            // 
            this.ColFii.DataPropertyName = "Fii";
            this.ColFii.HeaderText = "فی";
            this.ColFii.MinimumWidth = 6;
            this.ColFii.Name = "ColFii";
            this.ColFii.ReadOnly = true;
            // 
            // ColData
            // 
            this.ColData.DataPropertyName = "CreationDate";
            this.ColData.HeaderText = "تاریخ";
            this.ColData.MinimumWidth = 6;
            this.ColData.Name = "ColData";
            this.ColData.ReadOnly = true;
            // 
            // ColDelete
            // 
            this.ColDelete.HeaderText = "حذف";
            this.ColDelete.MinimumWidth = 6;
            this.ColDelete.Name = "ColDelete";
            this.ColDelete.ReadOnly = true;
            this.ColDelete.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColDelete.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // ColEdite
            // 
            this.ColEdite.HeaderText = "ویرایش";
            this.ColEdite.MinimumWidth = 6;
            this.ColEdite.Name = "ColEdite";
            this.ColEdite.ReadOnly = true;
            this.ColEdite.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColEdite.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // imgCloseFrmAdmin
            // 
            this.imgCloseFrmAdmin.BackColor = System.Drawing.Color.Transparent;
            this.imgCloseFrmAdmin.Image = global::BonBar.Properties.Resources.CloseImage;
            this.imgCloseFrmAdmin.ImageRotate = 0F;
            this.imgCloseFrmAdmin.Location = new System.Drawing.Point(448, 7);
            this.imgCloseFrmAdmin.Name = "imgCloseFrmAdmin";
            this.imgCloseFrmAdmin.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.imgCloseFrmAdmin.Size = new System.Drawing.Size(44, 41);
            this.imgCloseFrmAdmin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgCloseFrmAdmin.TabIndex = 9;
            this.imgCloseFrmAdmin.TabStop = false;
            this.imgCloseFrmAdmin.Click += new System.EventHandler(this.imgCloseFrmAdmin_Click);
            // 
            // txtQuantity
            // 
            this.txtQuantity.BorderRadius = 17;
            this.txtQuantity.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtQuantity.DefaultText = "";
            this.txtQuantity.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtQuantity.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtQuantity.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtQuantity.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtQuantity.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtQuantity.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtQuantity.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtQuantity.Location = new System.Drawing.Point(22, 137);
            this.txtQuantity.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.PlaceholderText = "";
            this.txtQuantity.SelectedText = "";
            this.txtQuantity.Size = new System.Drawing.Size(192, 37);
            this.txtQuantity.TabIndex = 10;
            this.txtQuantity.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFii_KeyPress);
            // 
            // txt_KG_Products
            // 
            this.txt_KG_Products.BorderRadius = 17;
            this.txt_KG_Products.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_KG_Products.DefaultText = "";
            this.txt_KG_Products.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_KG_Products.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_KG_Products.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_KG_Products.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_KG_Products.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_KG_Products.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_KG_Products.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_KG_Products.Location = new System.Drawing.Point(22, 197);
            this.txt_KG_Products.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_KG_Products.Name = "txt_KG_Products";
            this.txt_KG_Products.PlaceholderText = "";
            this.txt_KG_Products.SelectedText = "";
            this.txt_KG_Products.Size = new System.Drawing.Size(192, 37);
            this.txt_KG_Products.TabIndex = 10;
            this.txt_KG_Products.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFii_KeyPress);
            // 
            // txtFii
            // 
            this.txtFii.BorderRadius = 17;
            this.txtFii.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFii.DefaultText = "";
            this.txtFii.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtFii.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtFii.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFii.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFii.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFii.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFii.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFii.Location = new System.Drawing.Point(22, 259);
            this.txtFii.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtFii.Name = "txtFii";
            this.txtFii.PlaceholderText = "";
            this.txtFii.SelectedText = "";
            this.txtFii.Size = new System.Drawing.Size(192, 37);
            this.txtFii.TabIndex = 10;
            this.txtFii.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFii_KeyPress);
            // 
            // btnSubmit
            // 
            this.btnSubmit.Animated = true;
            this.btnSubmit.BackColor = System.Drawing.Color.Transparent;
            this.btnSubmit.BorderRadius = 17;
            this.btnSubmit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSubmit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSubmit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSubmit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSubmit.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(168)))), ((int)(((byte)(107)))));
            this.btnSubmit.Font = new System.Drawing.Font("B Nazanin", 13.8F, System.Drawing.FontStyle.Bold);
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Location = new System.Drawing.Point(336, 370);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnSubmit.Size = new System.Drawing.Size(156, 62);
            this.btnSubmit.TabIndex = 11;
            this.btnSubmit.Text = "اضافه کردن";
            this.btnSubmit.UseTransparentBackground = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // cmbDay
            // 
            this.cmbDay.BackColor = System.Drawing.Color.Transparent;
            this.cmbDay.BorderRadius = 18;
            this.cmbDay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbDay.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbDay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDay.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbDay.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbDay.Font = new System.Drawing.Font("B Nazanin", 10.2F);
            this.cmbDay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbDay.ItemHeight = 30;
            this.cmbDay.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23",
            "24",
            "25",
            "26",
            "27",
            "28",
            "29",
            "30",
            "31"});
            this.cmbDay.Location = new System.Drawing.Point(353, 314);
            this.cmbDay.Name = "cmbDay";
            this.cmbDay.Size = new System.Drawing.Size(139, 36);
            this.cmbDay.TabIndex = 17;
            // 
            // cmbMonth
            // 
            this.cmbMonth.BackColor = System.Drawing.Color.Transparent;
            this.cmbMonth.BorderRadius = 18;
            this.cmbMonth.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbMonth.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMonth.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbMonth.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbMonth.Font = new System.Drawing.Font("B Nazanin", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.cmbMonth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbMonth.ItemHeight = 30;
            this.cmbMonth.Items.AddRange(new object[] {
            "فروردین",
            "اردیبهشت",
            "خرداد",
            "تیر",
            "مرداد",
            "شهریور",
            "مهر",
            "آذر",
            "آبان",
            "دی",
            "بهمن",
            "اسفند"});
            this.cmbMonth.Location = new System.Drawing.Point(171, 314);
            this.cmbMonth.Name = "cmbMonth";
            this.cmbMonth.Size = new System.Drawing.Size(159, 36);
            this.cmbMonth.TabIndex = 18;
            // 
            // cmbYear
            // 
            this.cmbYear.BackColor = System.Drawing.Color.Transparent;
            this.cmbYear.BorderRadius = 18;
            this.cmbYear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbYear.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYear.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbYear.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbYear.Font = new System.Drawing.Font("B Nazanin", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.cmbYear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbYear.ItemHeight = 30;
            this.cmbYear.Items.AddRange(new object[] {
            "1405",
            "1404",
            "1403",
            "1402",
            "1401",
            "1400",
            "1399",
            "1398",
            "1397",
            "1396",
            "1395",
            "1394",
            "1393",
            "1392",
            "1391",
            "1390"});
            this.cmbYear.Location = new System.Drawing.Point(18, 314);
            this.cmbYear.Name = "cmbYear";
            this.cmbYear.Size = new System.Drawing.Size(129, 36);
            this.cmbYear.TabIndex = 19;
            // 
            // lblNameUser
            // 
            this.lblNameUser.AutoSize = true;
            this.lblNameUser.Font = new System.Drawing.Font("B Nazanin", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.lblNameUser.Location = new System.Drawing.Point(74, 14);
            this.lblNameUser.Name = "lblNameUser";
            this.lblNameUser.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblNameUser.Size = new System.Drawing.Size(79, 34);
            this.lblNameUser.TabIndex = 21;
            this.lblNameUser.Text = "label2";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("B Nazanin", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label1.Location = new System.Drawing.Point(236, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(138, 37);
            this.label1.TabIndex = 20;
            this.label1.Text = "ویرایش بارنومه ";
            // 
            // btnShowProductsInTime
            // 
            this.btnShowProductsInTime.Animated = true;
            this.btnShowProductsInTime.BackColor = System.Drawing.Color.Transparent;
            this.btnShowProductsInTime.BorderRadius = 17;
            this.btnShowProductsInTime.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnShowProductsInTime.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnShowProductsInTime.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnShowProductsInTime.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnShowProductsInTime.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(168)))), ((int)(((byte)(107)))));
            this.btnShowProductsInTime.Font = new System.Drawing.Font("B Nazanin", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.btnShowProductsInTime.ForeColor = System.Drawing.Color.White;
            this.btnShowProductsInTime.Location = new System.Drawing.Point(190, 370);
            this.btnShowProductsInTime.Name = "btnShowProductsInTime";
            this.btnShowProductsInTime.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnShowProductsInTime.Size = new System.Drawing.Size(140, 62);
            this.btnShowProductsInTime.TabIndex = 11;
            this.btnShowProductsInTime.Text = "نمایش محصولات در این زمان";
            this.btnShowProductsInTime.UseTransparentBackground = true;
            this.btnShowProductsInTime.Click += new System.EventHandler(this.btnShowProductsInTime_Click);
            // 
            // btnShowAllProduct
            // 
            this.btnShowAllProduct.Animated = true;
            this.btnShowAllProduct.BackColor = System.Drawing.Color.Transparent;
            this.btnShowAllProduct.BorderRadius = 17;
            this.btnShowAllProduct.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnShowAllProduct.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnShowAllProduct.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnShowAllProduct.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnShowAllProduct.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(168)))), ((int)(((byte)(107)))));
            this.btnShowAllProduct.Font = new System.Drawing.Font("B Nazanin", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.btnShowAllProduct.ForeColor = System.Drawing.Color.White;
            this.btnShowAllProduct.Location = new System.Drawing.Point(22, 370);
            this.btnShowAllProduct.Name = "btnShowAllProduct";
            this.btnShowAllProduct.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnShowAllProduct.Size = new System.Drawing.Size(162, 62);
            this.btnShowAllProduct.TabIndex = 11;
            this.btnShowAllProduct.Text = "نمایش تمام محصولات";
            this.btnShowAllProduct.UseTransparentBackground = true;
            this.btnShowAllProduct.Click += new System.EventHandler(this.btnShowAllProduct_Click);
            // 
            // FrmAddProductsForUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(511, 616);
            this.Controls.Add(this.lblNameUser);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbDay);
            this.Controls.Add(this.cmbMonth);
            this.Controls.Add(this.cmbYear);
            this.Controls.Add(this.btnShowAllProduct);
            this.Controls.Add(this.btnShowProductsInTime);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.txtFii);
            this.Controls.Add(this.txt_KG_Products);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.imgCloseFrmAdmin);
            this.Controls.Add(this.guna2CustomGradientPanel1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbProductName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblProductName);
            this.Controls.Add(this.lblQuantity);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximumSize = new System.Drawing.Size(511, 616);
            this.MinimumSize = new System.Drawing.Size(511, 616);
            this.Name = "FrmAddProductsForUser";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmAddProducts";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmAddProductsForuser_FormClosing);
            this.Load += new System.EventHandler(this.FrmAddProductsForUser_Load);
            this.guna2CustomGradientPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductsUser)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgCloseFrmAdmin)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm StyleFrmAddProductsForUser;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2ComboBox cmbProductName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblQuantity;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private Guna.UI2.WinForms.Guna2CirclePictureBox imgCloseFrmAdmin;
        private Guna.UI2.WinForms.Guna2TextBox txtFii;
        private Guna.UI2.WinForms.Guna2TextBox txt_KG_Products;
        private Guna.UI2.WinForms.Guna2TextBox txtQuantity;
        private Guna.UI2.WinForms.Guna2Button btnSubmit;
        private Guna.UI2.WinForms.Guna2ComboBox cmbDay;
        private Guna.UI2.WinForms.Guna2ComboBox cmbMonth;
        private Guna.UI2.WinForms.Guna2ComboBox cmbYear;
        private System.Windows.Forms.Label lblNameUser;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2DataGridView dgvProductsUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColNumberProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColNameProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColSalary;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColKG;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColFii;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColData;
        private System.Windows.Forms.DataGridViewButtonColumn ColDelete;
        private System.Windows.Forms.DataGridViewButtonColumn ColEdite;
        private Guna.UI2.WinForms.Guna2Button btnShowAllProduct;
        private Guna.UI2.WinForms.Guna2Button btnShowProductsInTime;
    }
}