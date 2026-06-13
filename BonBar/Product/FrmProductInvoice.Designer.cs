namespace BonBar
{
    partial class FrmProductInvoice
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.StyleFrmShowProductsForUser = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.picUser = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.cmbDay = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbMonth = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnShowProductsForInData = new Guna.UI2.WinForms.Guna2Button();
            this.cmbYear = new Guna.UI2.WinForms.Guna2ComboBox();
            this.panelShowProducts = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.dgvShowProducts = new Guna.UI2.WinForms.Guna2DataGridView();
            this.ColProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColTock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.imgCloseFrmAdmin = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.guna2CustomGradientPanel2 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.lblFare = new System.Windows.Forms.Label();
            this.lblFii = new System.Windows.Forms.Label();
            this.lblKg = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.picUser)).BeginInit();
            this.guna2CustomGradientPanel1.SuspendLayout();
            this.panelShowProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShowProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgCloseFrmAdmin)).BeginInit();
            this.guna2CustomGradientPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // StyleFrmShowProductsForUser
            // 
            this.StyleFrmShowProductsForUser.BorderRadius = 25;
            this.StyleFrmShowProductsForUser.ContainerControl = this;
            this.StyleFrmShowProductsForUser.DockIndicatorTransparencyValue = 0.6D;
            this.StyleFrmShowProductsForUser.TransparentWhileDrag = true;
            // 
            // picUser
            // 
            this.picUser.BackColor = System.Drawing.Color.Transparent;
            this.picUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picUser.Image = global::BonBar.Properties.Resources.user1;
            this.picUser.ImageRotate = 0F;
            this.picUser.Location = new System.Drawing.Point(10, 8);
            this.picUser.Name = "picUser";
            this.picUser.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.picUser.Size = new System.Drawing.Size(64, 64);
            this.picUser.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picUser.TabIndex = 4;
            this.picUser.TabStop = false;
            this.picUser.Click += new System.EventHandler(this.picUser_Click);
            // 
            // guna2CustomGradientPanel1
            // 
            this.guna2CustomGradientPanel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2CustomGradientPanel1.BorderRadius = 25;
            this.guna2CustomGradientPanel1.Controls.Add(this.cmbDay);
            this.guna2CustomGradientPanel1.Controls.Add(this.cmbMonth);
            this.guna2CustomGradientPanel1.Controls.Add(this.btnShowProductsForInData);
            this.guna2CustomGradientPanel1.Controls.Add(this.cmbYear);
            this.guna2CustomGradientPanel1.Location = new System.Drawing.Point(27, 82);
            this.guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            this.guna2CustomGradientPanel1.Size = new System.Drawing.Size(611, 165);
            this.guna2CustomGradientPanel1.TabIndex = 5;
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
            this.cmbDay.Font = new System.Drawing.Font("Segoe UI", 10F);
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
            this.cmbDay.Location = new System.Drawing.Point(414, 32);
            this.cmbDay.Name = "cmbDay";
            this.cmbDay.Size = new System.Drawing.Size(160, 36);
            this.cmbDay.TabIndex = 7;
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
            this.cmbMonth.Font = new System.Drawing.Font("Segoe UI", 10F);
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
            this.cmbMonth.Location = new System.Drawing.Point(218, 32);
            this.cmbMonth.Name = "cmbMonth";
            this.cmbMonth.Size = new System.Drawing.Size(160, 36);
            this.cmbMonth.TabIndex = 8;
            // 
            // btnShowProductsForInData
            // 
            this.btnShowProductsForInData.BorderRadius = 17;
            this.btnShowProductsForInData.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowProductsForInData.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnShowProductsForInData.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnShowProductsForInData.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnShowProductsForInData.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnShowProductsForInData.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(168)))), ((int)(((byte)(107)))));
            this.btnShowProductsForInData.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnShowProductsForInData.ForeColor = System.Drawing.Color.White;
            this.btnShowProductsForInData.Location = new System.Drawing.Point(397, 94);
            this.btnShowProductsForInData.Name = "btnShowProductsForInData";
            this.btnShowProductsForInData.Size = new System.Drawing.Size(180, 45);
            this.btnShowProductsForInData.TabIndex = 0;
            this.btnShowProductsForInData.Text = "نمایش";
            this.btnShowProductsForInData.Click += new System.EventHandler(this.btnShowProductsForInData_Click);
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
            this.cmbYear.Font = new System.Drawing.Font("Segoe UI", 10F);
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
            this.cmbYear.Location = new System.Drawing.Point(25, 32);
            this.cmbYear.Name = "cmbYear";
            this.cmbYear.Size = new System.Drawing.Size(160, 36);
            this.cmbYear.TabIndex = 9;
            // 
            // panelShowProducts
            // 
            this.panelShowProducts.BackColor = System.Drawing.Color.Transparent;
            this.panelShowProducts.BorderRadius = 20;
            this.panelShowProducts.Controls.Add(this.dgvShowProducts);
            this.panelShowProducts.Location = new System.Drawing.Point(27, 275);
            this.panelShowProducts.Name = "panelShowProducts";
            this.panelShowProducts.Size = new System.Drawing.Size(611, 165);
            this.panelShowProducts.TabIndex = 5;
            // 
            // dgvShowProducts
            // 
            this.dgvShowProducts.AllowUserToAddRows = false;
            this.dgvShowProducts.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            this.dgvShowProducts.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvShowProducts.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(168)))), ((int)(((byte)(107)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(168)))), ((int)(((byte)(107)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvShowProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvShowProducts.ColumnHeadersHeight = 25;
            this.dgvShowProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvShowProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColProductName,
            this.ColQuantity,
            this.ColPrice,
            this.ColWeight,
            this.ColTock});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvShowProducts.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvShowProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvShowProducts.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvShowProducts.Location = new System.Drawing.Point(0, 0);
            this.dgvShowProducts.Name = "dgvShowProducts";
            this.dgvShowProducts.ReadOnly = true;
            this.dgvShowProducts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvShowProducts.RowHeadersVisible = false;
            this.dgvShowProducts.RowHeadersWidth = 51;
            this.dgvShowProducts.RowTemplate.Height = 24;
            this.dgvShowProducts.Size = new System.Drawing.Size(611, 165);
            this.dgvShowProducts.TabIndex = 0;
            this.dgvShowProducts.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvShowProducts.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvShowProducts.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvShowProducts.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvShowProducts.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvShowProducts.ThemeStyle.BackColor = System.Drawing.Color.WhiteSmoke;
            this.dgvShowProducts.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvShowProducts.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvShowProducts.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvShowProducts.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvShowProducts.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvShowProducts.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvShowProducts.ThemeStyle.HeaderStyle.Height = 25;
            this.dgvShowProducts.ThemeStyle.ReadOnly = true;
            this.dgvShowProducts.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvShowProducts.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvShowProducts.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvShowProducts.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvShowProducts.ThemeStyle.RowsStyle.Height = 24;
            this.dgvShowProducts.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvShowProducts.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // ColProductName
            // 
            this.ColProductName.DataPropertyName = "Name";
            this.ColProductName.HeaderText = "نام محصول";
            this.ColProductName.MinimumWidth = 6;
            this.ColProductName.Name = "ColProductName";
            this.ColProductName.ReadOnly = true;
            // 
            // ColQuantity
            // 
            this.ColQuantity.DataPropertyName = "Quantity";
            this.ColQuantity.HeaderText = "تعداد";
            this.ColQuantity.MinimumWidth = 6;
            this.ColQuantity.Name = "ColQuantity";
            this.ColQuantity.ReadOnly = true;
            // 
            // ColPrice
            // 
            this.ColPrice.DataPropertyName = "Salary";
            this.ColPrice.HeaderText = "کرایه";
            this.ColPrice.MinimumWidth = 6;
            this.ColPrice.Name = "ColPrice";
            this.ColPrice.ReadOnly = true;
            // 
            // ColWeight
            // 
            this.ColWeight.DataPropertyName = "KG";
            this.ColWeight.HeaderText = "وزن(کیلوگرم)";
            this.ColWeight.MinimumWidth = 6;
            this.ColWeight.Name = "ColWeight";
            this.ColWeight.ReadOnly = true;
            // 
            // ColTock
            // 
            this.ColTock.DataPropertyName = "Fii";
            this.ColTock.HeaderText = "فی";
            this.ColTock.MinimumWidth = 6;
            this.ColTock.Name = "ColTock";
            this.ColTock.ReadOnly = true;
            // 
            // imgCloseFrmAdmin
            // 
            this.imgCloseFrmAdmin.BackColor = System.Drawing.Color.Transparent;
            this.imgCloseFrmAdmin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.imgCloseFrmAdmin.Image = global::BonBar.Properties.Resources.CloseImage;
            this.imgCloseFrmAdmin.ImageRotate = 0F;
            this.imgCloseFrmAdmin.Location = new System.Drawing.Point(614, 8);
            this.imgCloseFrmAdmin.Name = "imgCloseFrmAdmin";
            this.imgCloseFrmAdmin.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.imgCloseFrmAdmin.Size = new System.Drawing.Size(44, 41);
            this.imgCloseFrmAdmin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgCloseFrmAdmin.TabIndex = 10;
            this.imgCloseFrmAdmin.TabStop = false;
            this.imgCloseFrmAdmin.Click += new System.EventHandler(this.imgCloseFrmAdmin_Click);
            // 
            // guna2CustomGradientPanel2
            // 
            this.guna2CustomGradientPanel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2CustomGradientPanel2.BorderRadius = 15;
            this.guna2CustomGradientPanel2.Controls.Add(this.lblFare);
            this.guna2CustomGradientPanel2.Controls.Add(this.lblFii);
            this.guna2CustomGradientPanel2.Controls.Add(this.lblKg);
            this.guna2CustomGradientPanel2.Controls.Add(this.lblQuantity);
            this.guna2CustomGradientPanel2.Location = new System.Drawing.Point(27, 463);
            this.guna2CustomGradientPanel2.Name = "guna2CustomGradientPanel2";
            this.guna2CustomGradientPanel2.Size = new System.Drawing.Size(611, 47);
            this.guna2CustomGradientPanel2.TabIndex = 11;
            // 
            // lblFare
            // 
            this.lblFare.AutoSize = true;
            this.lblFare.Location = new System.Drawing.Point(325, 20);
            this.lblFare.Name = "lblFare";
            this.lblFare.Size = new System.Drawing.Size(15, 16);
            this.lblFare.TabIndex = 0;
            this.lblFare.Text = "--";
            // 
            // lblFii
            // 
            this.lblFii.AutoSize = true;
            this.lblFii.Location = new System.Drawing.Point(76, 20);
            this.lblFii.Name = "lblFii";
            this.lblFii.Size = new System.Drawing.Size(15, 16);
            this.lblFii.TabIndex = 0;
            this.lblFii.Text = "--";
            // 
            // lblKg
            // 
            this.lblKg.AutoSize = true;
            this.lblKg.Location = new System.Drawing.Point(177, 20);
            this.lblKg.Name = "lblKg";
            this.lblKg.Size = new System.Drawing.Size(15, 16);
            this.lblKg.TabIndex = 0;
            this.lblKg.Text = "--";
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(454, 20);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(19, 16);
            this.lblQuantity.TabIndex = 0;
            this.lblQuantity.Text = "---";
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 20;
            this.guna2Elipse1.TargetControl = this.dgvShowProducts;
            // 
            // FrmProductInvoice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::BonBar.Properties.Resources.BackgerandFrmShowProducts;
            this.ClientSize = new System.Drawing.Size(670, 536);
            this.Controls.Add(this.guna2CustomGradientPanel2);
            this.Controls.Add(this.imgCloseFrmAdmin);
            this.Controls.Add(this.panelShowProducts);
            this.Controls.Add(this.guna2CustomGradientPanel1);
            this.Controls.Add(this.picUser);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmProductInvoice";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmProductInvoice";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmProductInvoice_FormClosing);
            this.Load += new System.EventHandler(this.FrmProductInvoice_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picUser)).EndInit();
            this.guna2CustomGradientPanel1.ResumeLayout(false);
            this.panelShowProducts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvShowProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgCloseFrmAdmin)).EndInit();
            this.guna2CustomGradientPanel2.ResumeLayout(false);
            this.guna2CustomGradientPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2DataGridViewStyler guna2DataGridViewStyler1;
        private Guna.UI2.WinForms.Guna2BorderlessForm StyleFrmShowProductsForUser;
        private Guna.UI2.WinForms.Guna2CirclePictureBox picUser;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel panelShowProducts;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private Guna.UI2.WinForms.Guna2ComboBox cmbDay;
        private Guna.UI2.WinForms.Guna2ComboBox cmbMonth;
        private Guna.UI2.WinForms.Guna2Button btnShowProductsForInData;
        private Guna.UI2.WinForms.Guna2ComboBox cmbYear;
        private Guna.UI2.WinForms.Guna2DataGridView dgvShowProducts;
        private Guna.UI2.WinForms.Guna2CirclePictureBox imgCloseFrmAdmin;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColWeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTock;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel2;
        private System.Windows.Forms.Label lblFare;
        private System.Windows.Forms.Label lblFii;
        private System.Windows.Forms.Label lblKg;
        private System.Windows.Forms.Label lblQuantity;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
    }
}