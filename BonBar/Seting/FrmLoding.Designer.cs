namespace BonBar
{
    partial class FrmLoding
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
            this.ForLodingFrmNext = new Guna.UI2.WinForms.Guna2WinProgressIndicator();
            this.SuspendLayout();
            // 
            // ForLodingFrmNext
            // 
            this.ForLodingFrmNext.AutoStart = true;
            this.ForLodingFrmNext.BackColor = System.Drawing.Color.Transparent;
            this.ForLodingFrmNext.Location = new System.Drawing.Point(-1, 0);
            this.ForLodingFrmNext.Name = "ForLodingFrmNext";
            this.ForLodingFrmNext.Size = new System.Drawing.Size(109, 99);
            this.ForLodingFrmNext.TabIndex = 10;
            // 
            // FrmLoding
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(101, 100);
            this.ControlBox = false;
            this.Controls.Add(this.ForLodingFrmNext);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmLoding";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2WinProgressIndicator ForLodingFrmNext;
    }
}