namespace BonBar
{
    partial class FrmHelpFare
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
            this.StyleFrmHelpFare = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.lblTXTHelp = new System.Windows.Forms.Label();
            this.imgCloseFrmAdmin = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.imgCloseFrmAdmin)).BeginInit();
            this.SuspendLayout();
            // 
            // StyleFrmHelpFare
            // 
            this.StyleFrmHelpFare.BorderRadius = 25;
            this.StyleFrmHelpFare.ContainerControl = this;
            this.StyleFrmHelpFare.DockIndicatorTransparencyValue = 0.6D;
            this.StyleFrmHelpFare.TransparentWhileDrag = true;
            // 
            // lblTXTHelp
            // 
            this.lblTXTHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTXTHelp.Location = new System.Drawing.Point(2, 56);
            this.lblTXTHelp.Name = "lblTXTHelp";
            this.lblTXTHelp.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTXTHelp.Size = new System.Drawing.Size(213, 294);
            this.lblTXTHelp.TabIndex = 0;
            this.lblTXTHelp.Text = "برای ویرایش اطلاعات به روی دکه ویرایش کلیک کنید";
            // 
            // imgCloseFrmAdmin
            // 
            this.imgCloseFrmAdmin.BackColor = System.Drawing.Color.Transparent;
            this.imgCloseFrmAdmin.Image = global::BonBar.Properties.Resources.CloseImage;
            this.imgCloseFrmAdmin.ImageRotate = 0F;
            this.imgCloseFrmAdmin.Location = new System.Drawing.Point(171, 12);
            this.imgCloseFrmAdmin.Name = "imgCloseFrmAdmin";
            this.imgCloseFrmAdmin.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.imgCloseFrmAdmin.Size = new System.Drawing.Size(44, 41);
            this.imgCloseFrmAdmin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgCloseFrmAdmin.TabIndex = 11;
            this.imgCloseFrmAdmin.TabStop = false;
            this.imgCloseFrmAdmin.Click += new System.EventHandler(this.imgCloseFrmAdmin_Click);
            // 
            // FrmHelpFare
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(232, 359);
            this.Controls.Add(this.imgCloseFrmAdmin);
            this.Controls.Add(this.lblTXTHelp);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmHelpFare";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmHelpFare";
            ((System.ComponentModel.ISupportInitialize)(this.imgCloseFrmAdmin)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm StyleFrmHelpFare;
        private System.Windows.Forms.Label lblTXTHelp;
        private Guna.UI2.WinForms.Guna2CirclePictureBox imgCloseFrmAdmin;
    }
}