namespace BonBar
{
    partial class FrmManagmentFare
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
            this.StyleFrmFare = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.dgvShowProductsAndFare = new Guna.UI2.WinForms.Guna2DataGridView();
            this.ColNumberProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColNameProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColFare = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColEdit = new System.Windows.Forms.DataGridViewButtonColumn();
            this.txtFareForProduct = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblTitel = new System.Windows.Forms.Label();
            this.lblNameProduct = new System.Windows.Forms.Label();
            this.btnSubmit = new Guna.UI2.WinForms.Guna2Button();
            this.picHelpButton = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.imgCloseFrmAdmin = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.panelShowProdcut = new Guna.UI2.WinForms.Guna2Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShowProductsAndFare)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picHelpButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgCloseFrmAdmin)).BeginInit();
            this.panelShowProdcut.SuspendLayout();
            this.SuspendLayout();
            // 
            // StyleFrmFare
            // 
            this.StyleFrmFare.BorderRadius = 40;
            this.StyleFrmFare.ContainerControl = this;
            this.StyleFrmFare.DockIndicatorTransparencyValue = 0.6D;
            this.StyleFrmFare.TransparentWhileDrag = true;
            // 
            // dgvShowProductsAndFare
            // 
            this.dgvShowProductsAndFare.AllowUserToAddRows = false;
            this.dgvShowProductsAndFare.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvShowProductsAndFare.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvShowProductsAndFare.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvShowProductsAndFare.ColumnHeadersHeight = 28;
            this.dgvShowProductsAndFare.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvShowProductsAndFare.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColNumberProduct,
            this.ColNameProduct,
            this.ColFare,
            this.ColEdit});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvShowProductsAndFare.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvShowProductsAndFare.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvShowProductsAndFare.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvShowProductsAndFare.Location = new System.Drawing.Point(0, 0);
            this.dgvShowProductsAndFare.Name = "dgvShowProductsAndFare";
            this.dgvShowProductsAndFare.ReadOnly = true;
            this.dgvShowProductsAndFare.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvShowProductsAndFare.RowHeadersVisible = false;
            this.dgvShowProductsAndFare.RowHeadersWidth = 51;
            this.dgvShowProductsAndFare.RowTemplate.Height = 24;
            this.dgvShowProductsAndFare.Size = new System.Drawing.Size(407, 183);
            this.dgvShowProductsAndFare.TabIndex = 1;
            this.dgvShowProductsAndFare.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvShowProductsAndFare.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvShowProductsAndFare.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvShowProductsAndFare.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvShowProductsAndFare.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvShowProductsAndFare.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvShowProductsAndFare.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvShowProductsAndFare.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvShowProductsAndFare.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvShowProductsAndFare.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvShowProductsAndFare.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvShowProductsAndFare.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvShowProductsAndFare.ThemeStyle.HeaderStyle.Height = 28;
            this.dgvShowProductsAndFare.ThemeStyle.ReadOnly = true;
            this.dgvShowProductsAndFare.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvShowProductsAndFare.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvShowProductsAndFare.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvShowProductsAndFare.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvShowProductsAndFare.ThemeStyle.RowsStyle.Height = 24;
            this.dgvShowProductsAndFare.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvShowProductsAndFare.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvShowProductsAndFare.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvShowProductsAndFare_CellContentClick);
            // 
            // ColNumberProduct
            // 
            this.ColNumberProduct.DataPropertyName = "Id";
            this.ColNumberProduct.FillWeight = 55.51984F;
            this.ColNumberProduct.HeaderText = "شماره محصول";
            this.ColNumberProduct.MinimumWidth = 6;
            this.ColNumberProduct.Name = "ColNumberProduct";
            this.ColNumberProduct.ReadOnly = true;
            // 
            // ColNameProduct
            // 
            this.ColNameProduct.DataPropertyName = "Name";
            this.ColNameProduct.FillWeight = 56.85656F;
            this.ColNameProduct.HeaderText = "اسم محصول";
            this.ColNameProduct.MinimumWidth = 6;
            this.ColNameProduct.Name = "ColNameProduct";
            this.ColNameProduct.ReadOnly = true;
            // 
            // ColFare
            // 
            this.ColFare.DataPropertyName = "Fare";
            this.ColFare.FillWeight = 48.53432F;
            this.ColFare.HeaderText = "کرایه";
            this.ColFare.MinimumWidth = 6;
            this.ColFare.Name = "ColFare";
            this.ColFare.ReadOnly = true;
            // 
            // ColEdit
            // 
            this.ColEdit.FillWeight = 46.73348F;
            this.ColEdit.HeaderText = "ویرایش";
            this.ColEdit.MinimumWidth = 6;
            this.ColEdit.Name = "ColEdit";
            this.ColEdit.ReadOnly = true;
            // 
            // txtFareForProduct
            // 
            this.txtFareForProduct.BorderRadius = 12;
            this.txtFareForProduct.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFareForProduct.DefaultText = "";
            this.txtFareForProduct.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtFareForProduct.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtFareForProduct.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFareForProduct.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFareForProduct.Enabled = false;
            this.txtFareForProduct.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFareForProduct.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFareForProduct.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFareForProduct.Location = new System.Drawing.Point(13, 147);
            this.txtFareForProduct.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtFareForProduct.Name = "txtFareForProduct";
            this.txtFareForProduct.PlaceholderText = "";
            this.txtFareForProduct.SelectedText = "";
            this.txtFareForProduct.Size = new System.Drawing.Size(167, 48);
            this.txtFareForProduct.TabIndex = 10;
            this.txtFareForProduct.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFareForProduct_KeyPress);
            // 
            // lblTitel
            // 
            this.lblTitel.AutoSize = true;
            this.lblTitel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitel.Location = new System.Drawing.Point(270, 9);
            this.lblTitel.Name = "lblTitel";
            this.lblTitel.Size = new System.Drawing.Size(93, 26);
            this.lblTitel.TabIndex = 11;
            this.lblTitel.Text = "نرخ کرایه";
            // 
            // lblNameProduct
            // 
            this.lblNameProduct.AutoSize = true;
            this.lblNameProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNameProduct.Location = new System.Drawing.Point(61, 114);
            this.lblNameProduct.Name = "lblNameProduct";
            this.lblNameProduct.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblNameProduct.Size = new System.Drawing.Size(0, 25);
            this.lblNameProduct.TabIndex = 12;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Animated = true;
            this.btnSubmit.BackColor = System.Drawing.Color.Transparent;
            this.btnSubmit.BorderRadius = 15;
            this.btnSubmit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSubmit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSubmit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSubmit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSubmit.Enabled = false;
            this.btnSubmit.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(168)))), ((int)(((byte)(107)))));
            this.btnSubmit.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Location = new System.Drawing.Point(35, 212);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(128, 48);
            this.btnSubmit.TabIndex = 13;
            this.btnSubmit.Text = "ثبت";
            this.btnSubmit.UseTransparentBackground = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // picHelpButton
            // 
            this.picHelpButton.Image = global::BonBar.Properties.Resources.HeloImage;
            this.picHelpButton.ImageRotate = 0F;
            this.picHelpButton.Location = new System.Drawing.Point(505, 3);
            this.picHelpButton.Name = "picHelpButton";
            this.picHelpButton.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.picHelpButton.Size = new System.Drawing.Size(52, 49);
            this.picHelpButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picHelpButton.TabIndex = 14;
            this.picHelpButton.TabStop = false;
            this.picHelpButton.Click += new System.EventHandler(this.picHelpButton_Click);
            // 
            // imgCloseFrmAdmin
            // 
            this.imgCloseFrmAdmin.BackColor = System.Drawing.Color.Transparent;
            this.imgCloseFrmAdmin.Image = global::BonBar.Properties.Resources.CloseImage;
            this.imgCloseFrmAdmin.ImageRotate = 0F;
            this.imgCloseFrmAdmin.Location = new System.Drawing.Point(563, 3);
            this.imgCloseFrmAdmin.Name = "imgCloseFrmAdmin";
            this.imgCloseFrmAdmin.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.imgCloseFrmAdmin.Size = new System.Drawing.Size(52, 49);
            this.imgCloseFrmAdmin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgCloseFrmAdmin.TabIndex = 9;
            this.imgCloseFrmAdmin.TabStop = false;
            this.imgCloseFrmAdmin.Click += new System.EventHandler(this.imgCloseFrmAdmin_Click);
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 18;
            this.guna2Elipse1.TargetControl = this.panelShowProdcut;
            // 
            // panelShowProdcut
            // 
            this.panelShowProdcut.Controls.Add(this.dgvShowProductsAndFare);
            this.panelShowProdcut.Location = new System.Drawing.Point(208, 90);
            this.panelShowProdcut.Name = "panelShowProdcut";
            this.panelShowProdcut.Size = new System.Drawing.Size(407, 183);
            this.panelShowProdcut.TabIndex = 15;
            // 
            // FrmManagmentFare
            // 
            this.AcceptButton = this.btnSubmit;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(631, 285);
            this.Controls.Add(this.panelShowProdcut);
            this.Controls.Add(this.picHelpButton);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.lblNameProduct);
            this.Controls.Add(this.lblTitel);
            this.Controls.Add(this.txtFareForProduct);
            this.Controls.Add(this.imgCloseFrmAdmin);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmManagmentFare";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmManagmentFare";
            this.Load += new System.EventHandler(this.FrmManagmentFare_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvShowProductsAndFare)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picHelpButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgCloseFrmAdmin)).EndInit();
            this.panelShowProdcut.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm StyleFrmFare;
        private Guna.UI2.WinForms.Guna2DataGridView dgvShowProductsAndFare;
        private Guna.UI2.WinForms.Guna2CirclePictureBox imgCloseFrmAdmin;
        private Guna.UI2.WinForms.Guna2TextBox txtFareForProduct;
        private System.Windows.Forms.Label lblTitel;
        private System.Windows.Forms.Label lblNameProduct;
        private Guna.UI2.WinForms.Guna2Button btnSubmit;
        private Guna.UI2.WinForms.Guna2CirclePictureBox picHelpButton;
        private Guna.UI2.WinForms.Guna2Panel panelShowProdcut;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColNumberProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColNameProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColFare;
        private System.Windows.Forms.DataGridViewButtonColumn ColEdit;
    }
}