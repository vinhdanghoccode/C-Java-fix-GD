namespace WindowsFormsApp1
{
    partial class FrmThemHK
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
            this.lblMhk = new System.Windows.Forms.Label();
            this.lblThk = new System.Windows.Forms.Label();
            this.lblNbd = new System.Windows.Forms.Label();
            this.txtMhk = new System.Windows.Forms.TextBox();
            this.txtThk = new System.Windows.Forms.TextBox();
            this.dtpNbd = new System.Windows.Forms.DateTimePicker();
            this.btThem = new System.Windows.Forms.Button();
            this.dtpNkt = new System.Windows.Forms.DateTimePicker();
            this.lblNkt = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblMhk
            // 
            this.lblMhk.AutoSize = true;
            this.lblMhk.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMhk.Location = new System.Drawing.Point(24, 39);
            this.lblMhk.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMhk.Name = "lblMhk";
            this.lblMhk.Size = new System.Drawing.Size(92, 23);
            this.lblMhk.TabIndex = 0;
            this.lblMhk.Text = "Mã học kỳ";
            this.lblMhk.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblThk
            // 
            this.lblThk.AutoSize = true;
            this.lblThk.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThk.Location = new System.Drawing.Point(24, 94);
            this.lblThk.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblThk.Name = "lblThk";
            this.lblThk.Size = new System.Drawing.Size(94, 23);
            this.lblThk.TabIndex = 1;
            this.lblThk.Text = "Tên học kỳ";
            this.lblThk.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblNbd
            // 
            this.lblNbd.AutoSize = true;
            this.lblNbd.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNbd.Location = new System.Drawing.Point(24, 150);
            this.lblNbd.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNbd.Name = "lblNbd";
            this.lblNbd.Size = new System.Drawing.Size(119, 23);
            this.lblNbd.TabIndex = 2;
            this.lblNbd.Text = "Ngày bắt đầu";
            this.lblNbd.Click += new System.EventHandler(this.label4_Click);
            // 
            // txtMhk
            // 
            this.txtMhk.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMhk.Location = new System.Drawing.Point(122, 39);
            this.txtMhk.Name = "txtMhk";
            this.txtMhk.Size = new System.Drawing.Size(235, 29);
            this.txtMhk.TabIndex = 6;
            this.txtMhk.TextChanged += new System.EventHandler(this.txtMgv_TextChanged);
            // 
            // txtThk
            // 
            this.txtThk.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtThk.Location = new System.Drawing.Point(122, 94);
            this.txtThk.Name = "txtThk";
            this.txtThk.Size = new System.Drawing.Size(235, 29);
            this.txtThk.TabIndex = 7;
            this.txtThk.TextChanged += new System.EventHandler(this.txtHvt_TextChanged);
            // 
            // dtpNbd
            // 
            this.dtpNbd.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpNbd.Location = new System.Drawing.Point(122, 149);
            this.dtpNbd.Name = "dtpNbd";
            this.dtpNbd.Size = new System.Drawing.Size(235, 29);
            this.dtpNbd.TabIndex = 8;
            this.dtpNbd.ValueChanged += new System.EventHandler(this.dtpNs_ValueChanged);
            // 
            // btThem
            // 
            this.btThem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btThem.Location = new System.Drawing.Point(140, 266);
            this.btThem.Name = "btThem";
            this.btThem.Size = new System.Drawing.Size(84, 35);
            this.btThem.TabIndex = 13;
            this.btThem.Text = "Thêm";
            this.btThem.UseVisualStyleBackColor = true;
            this.btThem.Click += new System.EventHandler(this.btThem_Click);
            // 
            // dtpNkt
            // 
            this.dtpNkt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpNkt.Location = new System.Drawing.Point(121, 202);
            this.dtpNkt.Name = "dtpNkt";
            this.dtpNkt.Size = new System.Drawing.Size(235, 29);
            this.dtpNkt.TabIndex = 15;
            // 
            // lblNkt
            // 
            this.lblNkt.AutoSize = true;
            this.lblNkt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNkt.Location = new System.Drawing.Point(23, 203);
            this.lblNkt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNkt.Name = "lblNkt";
            this.lblNkt.Size = new System.Drawing.Size(123, 23);
            this.lblNkt.TabIndex = 14;
            this.lblNkt.Text = "Ngày kết thúc";
            // 
            // FrmThemHK
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(378, 337);
            this.Controls.Add(this.dtpNkt);
            this.Controls.Add(this.lblNkt);
            this.Controls.Add(this.btThem);
            this.Controls.Add(this.dtpNbd);
            this.Controls.Add(this.txtThk);
            this.Controls.Add(this.txtMhk);
            this.Controls.Add(this.lblNbd);
            this.Controls.Add(this.lblThk);
            this.Controls.Add(this.lblMhk);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmThemHK";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thêm Học Kỳ";
            this.Load += new System.EventHandler(this.FrmThem_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMhk;
        private System.Windows.Forms.Label lblThk;
        private System.Windows.Forms.Label lblNbd;
        private System.Windows.Forms.TextBox txtMhk;
        private System.Windows.Forms.TextBox txtThk;
        private System.Windows.Forms.DateTimePicker dtpNbd;
        private System.Windows.Forms.Button btThem;
        private System.Windows.Forms.DateTimePicker dtpNkt;
        private System.Windows.Forms.Label lblNkt;
    }
}