namespace WindowsFormsApp1
{
    partial class FrmDN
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
            this.plDn = new System.Windows.Forms.Panel();
            this.btDn = new System.Windows.Forms.Button();
            this.txtMk = new System.Windows.Forms.TextBox();
            this.txtTk = new System.Windows.Forms.TextBox();
            this.lblMk = new System.Windows.Forms.Label();
            this.lblTk = new System.Windows.Forms.Label();
            this.lblDN = new System.Windows.Forms.Label();
            this.plDn.SuspendLayout();
            this.SuspendLayout();
            // 
            // plDn
            // 
            this.plDn.BackColor = System.Drawing.Color.White;
            this.plDn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.plDn.Controls.Add(this.btDn);
            this.plDn.Controls.Add(this.txtMk);
            this.plDn.Controls.Add(this.txtTk);
            this.plDn.Controls.Add(this.lblMk);
            this.plDn.Controls.Add(this.lblTk);
            this.plDn.Controls.Add(this.lblDN);
            this.plDn.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.plDn.Location = new System.Drawing.Point(42, 21);
            this.plDn.Name = "plDn";
            this.plDn.Size = new System.Drawing.Size(327, 405);
            this.plDn.TabIndex = 0;
            // 
            // btDn
            // 
            this.btDn.Location = new System.Drawing.Point(122, 303);
            this.btDn.Name = "btDn";
            this.btDn.Size = new System.Drawing.Size(95, 37);
            this.btDn.TabIndex = 6;
            this.btDn.Text = "Đăng Nhập";
            this.btDn.UseVisualStyleBackColor = true;
            this.btDn.Click += new System.EventHandler(this.btDn_Click);
            // 
            // txtMk
            // 
            this.txtMk.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMk.Location = new System.Drawing.Point(109, 221);
            this.txtMk.Name = "txtMk";
            this.txtMk.PasswordChar = '*';
            this.txtMk.Size = new System.Drawing.Size(173, 25);
            this.txtMk.TabIndex = 5;
            this.txtMk.UseSystemPasswordChar = true;
            // 
            // txtTk
            // 
            this.txtTk.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTk.Location = new System.Drawing.Point(109, 158);
            this.txtTk.Name = "txtTk";
            this.txtTk.Size = new System.Drawing.Size(173, 25);
            this.txtTk.TabIndex = 4;
            // 
            // lblMk
            // 
            this.lblMk.AutoSize = true;
            this.lblMk.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMk.Location = new System.Drawing.Point(35, 221);
            this.lblMk.Name = "lblMk";
            this.lblMk.Size = new System.Drawing.Size(66, 17);
            this.lblMk.TabIndex = 3;
            this.lblMk.Text = "Mật khẩu";
            this.lblMk.Click += new System.EventHandler(this.lblMk_Click);
            // 
            // lblTk
            // 
            this.lblTk.AutoSize = true;
            this.lblTk.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTk.Location = new System.Drawing.Point(35, 158);
            this.lblTk.Name = "lblTk";
            this.lblTk.Size = new System.Drawing.Size(68, 17);
            this.lblTk.TabIndex = 2;
            this.lblTk.Text = "Tài khoản";
            // 
            // lblDN
            // 
            this.lblDN.AutoSize = true;
            this.lblDN.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDN.Location = new System.Drawing.Point(83, 70);
            this.lblDN.Name = "lblDN";
            this.lblDN.Size = new System.Drawing.Size(161, 37);
            this.lblDN.TabIndex = 1;
            this.lblDN.Text = "Đăng Nhập";
            // 
            // FrmDN
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DimGray;
            this.ClientSize = new System.Drawing.Size(414, 450);
            this.Controls.Add(this.plDn);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmDN";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng Nhập";
            this.Load += new System.EventHandler(this.FrmDN_Load);
            this.plDn.ResumeLayout(false);
            this.plDn.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel plDn;
        private System.Windows.Forms.TextBox txtMk;
        private System.Windows.Forms.TextBox txtTk;
        private System.Windows.Forms.Label lblMk;
        private System.Windows.Forms.Label lblTk;
        private System.Windows.Forms.Label lblDN;
        private System.Windows.Forms.Button btDn;
    }
}