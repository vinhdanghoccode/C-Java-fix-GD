namespace WindowsFormsApp1
{
    partial class FrmThemTK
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
            this.lblTk = new System.Windows.Forms.Label();
            this.lblMk = new System.Windows.Forms.Label();
            this.txtMgv = new System.Windows.Forms.TextBox();
            this.txtHvt = new System.Windows.Forms.TextBox();
            this.btThem = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTk
            // 
            this.lblTk.AutoSize = true;
            this.lblTk.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTk.Location = new System.Drawing.Point(24, 39);
            this.lblTk.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTk.Name = "lblTk";
            this.lblTk.Size = new System.Drawing.Size(68, 17);
            this.lblTk.TabIndex = 0;
            this.lblTk.Text = "Tài khoản";
            this.lblTk.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblMk
            // 
            this.lblMk.AutoSize = true;
            this.lblMk.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMk.Location = new System.Drawing.Point(24, 94);
            this.lblMk.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMk.Name = "lblMk";
            this.lblMk.Size = new System.Drawing.Size(66, 17);
            this.lblMk.TabIndex = 1;
            this.lblMk.Text = "Mật khẩu";
            this.lblMk.Click += new System.EventHandler(this.label2_Click);
            // 
            // txtMgv
            // 
            this.txtMgv.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMgv.Location = new System.Drawing.Point(122, 39);
            this.txtMgv.Name = "txtMgv";
            this.txtMgv.Size = new System.Drawing.Size(235, 25);
            this.txtMgv.TabIndex = 6;
            this.txtMgv.TextChanged += new System.EventHandler(this.txtMgv_TextChanged);
            // 
            // txtHvt
            // 
            this.txtHvt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHvt.Location = new System.Drawing.Point(122, 94);
            this.txtHvt.Name = "txtHvt";
            this.txtHvt.Size = new System.Drawing.Size(235, 25);
            this.txtHvt.TabIndex = 7;
            this.txtHvt.TextChanged += new System.EventHandler(this.txtHvt_TextChanged);
            // 
            // btThem
            // 
            this.btThem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btThem.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btThem.Location = new System.Drawing.Point(136, 159);
            this.btThem.Name = "btThem";
            this.btThem.Size = new System.Drawing.Size(84, 35);
            this.btThem.TabIndex = 13;
            this.btThem.Text = "Thêm";
            this.btThem.UseVisualStyleBackColor = true;
            // 
            // FrmThemTK
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(378, 223);
            this.Controls.Add(this.btThem);
            this.Controls.Add(this.txtHvt);
            this.Controls.Add(this.txtMgv);
            this.Controls.Add(this.lblMk);
            this.Controls.Add(this.lblTk);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmThemTK";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thêm Tài Khoản";
            this.Load += new System.EventHandler(this.FrmThem_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTk;
        private System.Windows.Forms.Label lblMk;
        private System.Windows.Forms.TextBox txtMgv;
        private System.Windows.Forms.TextBox txtHvt;
        private System.Windows.Forms.Button btThem;
    }
}