namespace WindowsFormsApp1
{
    partial class FrmThemPC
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
            this.lblMpc = new System.Windows.Forms.Label();
            this.lblMhk = new System.Windows.Forms.Label();
            this.lblTbd = new System.Windows.Forms.Label();
            this.lblMmh = new System.Windows.Forms.Label();
            this.lblNgayDay = new System.Windows.Forms.Label();
            this.lblTkt = new System.Windows.Forms.Label();
            this.txtMpc = new System.Windows.Forms.TextBox();
            this.txtMhk = new System.Windows.Forms.TextBox();
            this.dtpNday = new System.Windows.Forms.DateTimePicker();
            this.txtMh = new System.Windows.Forms.TextBox();
            this.txtTbd = new System.Windows.Forms.TextBox();
            this.btThem = new System.Windows.Forms.Button();
            this.txtTkt = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblMpc
            // 
            this.lblMpc.AutoSize = true;
            this.lblMpc.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMpc.Location = new System.Drawing.Point(24, 39);
            this.lblMpc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMpc.Name = "lblMpc";
            this.lblMpc.Size = new System.Drawing.Size(96, 17);
            this.lblMpc.TabIndex = 0;
            this.lblMpc.Text = "Mã phân công";
            this.lblMpc.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblMhk
            // 
            this.lblMhk.AutoSize = true;
            this.lblMhk.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMhk.Location = new System.Drawing.Point(24, 94);
            this.lblMhk.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMhk.Name = "lblMhk";
            this.lblMhk.Size = new System.Drawing.Size(71, 17);
            this.lblMhk.TabIndex = 1;
            this.lblMhk.Text = "Mã học kỳ";
            this.lblMhk.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblTbd
            // 
            this.lblTbd.AutoSize = true;
            this.lblTbd.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTbd.Location = new System.Drawing.Point(24, 205);
            this.lblTbd.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTbd.Name = "lblTbd";
            this.lblTbd.Size = new System.Drawing.Size(83, 17);
            this.lblTbd.TabIndex = 3;
            this.lblTbd.Text = "Tiết bắt đầu";
            this.lblTbd.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblMmh
            // 
            this.lblMmh.AutoSize = true;
            this.lblMmh.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMmh.Location = new System.Drawing.Point(24, 150);
            this.lblMmh.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMmh.Name = "lblMmh";
            this.lblMmh.Size = new System.Drawing.Size(85, 17);
            this.lblMmh.TabIndex = 2;
            this.lblMmh.Text = "Mã môn học";
            this.lblMmh.Click += new System.EventHandler(this.label4_Click);
            // 
            // lblNgayDay
            // 
            this.lblNgayDay.AutoSize = true;
            this.lblNgayDay.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNgayDay.Location = new System.Drawing.Point(24, 316);
            this.lblNgayDay.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNgayDay.Name = "lblNgayDay";
            this.lblNgayDay.Size = new System.Drawing.Size(66, 17);
            this.lblNgayDay.TabIndex = 5;
            this.lblNgayDay.Text = "Ngày dạy";
            this.lblNgayDay.Click += new System.EventHandler(this.label5_Click);
            // 
            // lblTkt
            // 
            this.lblTkt.AutoSize = true;
            this.lblTkt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTkt.Location = new System.Drawing.Point(24, 260);
            this.lblTkt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTkt.Name = "lblTkt";
            this.lblTkt.Size = new System.Drawing.Size(86, 17);
            this.lblTkt.TabIndex = 4;
            this.lblTkt.Text = "Tiết kết thúc";
            this.lblTkt.Click += new System.EventHandler(this.label6_Click);
            // 
            // txtMpc
            // 
            this.txtMpc.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMpc.Location = new System.Drawing.Point(122, 35);
            this.txtMpc.Name = "txtMpc";
            this.txtMpc.Size = new System.Drawing.Size(235, 25);
            this.txtMpc.TabIndex = 6;
            this.txtMpc.TextChanged += new System.EventHandler(this.txtMgv_TextChanged);
            // 
            // txtMhk
            // 
            this.txtMhk.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMhk.Location = new System.Drawing.Point(122, 90);
            this.txtMhk.Name = "txtMhk";
            this.txtMhk.Size = new System.Drawing.Size(235, 25);
            this.txtMhk.TabIndex = 7;
            this.txtMhk.TextChanged += new System.EventHandler(this.txtHvt_TextChanged);
            // 
            // dtpNday
            // 
            this.dtpNday.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpNday.Location = new System.Drawing.Point(122, 312);
            this.dtpNday.Name = "dtpNday";
            this.dtpNday.Size = new System.Drawing.Size(235, 25);
            this.dtpNday.TabIndex = 8;
            this.dtpNday.ValueChanged += new System.EventHandler(this.dtpNs_ValueChanged);
            // 
            // txtMh
            // 
            this.txtMh.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMh.Location = new System.Drawing.Point(122, 146);
            this.txtMh.Name = "txtMh";
            this.txtMh.Size = new System.Drawing.Size(235, 25);
            this.txtMh.TabIndex = 9;
            this.txtMh.TextChanged += new System.EventHandler(this.txtQq_TextChanged);
            // 
            // txtTbd
            // 
            this.txtTbd.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTbd.Location = new System.Drawing.Point(122, 201);
            this.txtTbd.Name = "txtTbd";
            this.txtTbd.Size = new System.Drawing.Size(235, 25);
            this.txtTbd.TabIndex = 10;
            this.txtTbd.TextChanged += new System.EventHandler(this.txtSdt_TextChanged);
            // 
            // btThem
            // 
            this.btThem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btThem.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btThem.Location = new System.Drawing.Point(136, 364);
            this.btThem.Name = "btThem";
            this.btThem.Size = new System.Drawing.Size(84, 35);
            this.btThem.TabIndex = 13;
            this.btThem.Text = "Thêm";
            this.btThem.UseVisualStyleBackColor = true;
            this.btThem.Click += new System.EventHandler(this.btThem_Click);
            // 
            // txtTkt
            // 
            this.txtTkt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTkt.Location = new System.Drawing.Point(122, 256);
            this.txtTkt.Name = "txtTkt";
            this.txtTkt.Size = new System.Drawing.Size(235, 25);
            this.txtTkt.TabIndex = 14;
            // 
            // FrmThemPC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(378, 428);
            this.Controls.Add(this.txtTkt);
            this.Controls.Add(this.btThem);
            this.Controls.Add(this.txtTbd);
            this.Controls.Add(this.txtMh);
            this.Controls.Add(this.dtpNday);
            this.Controls.Add(this.txtMhk);
            this.Controls.Add(this.txtMpc);
            this.Controls.Add(this.lblNgayDay);
            this.Controls.Add(this.lblTkt);
            this.Controls.Add(this.lblTbd);
            this.Controls.Add(this.lblMmh);
            this.Controls.Add(this.lblMhk);
            this.Controls.Add(this.lblMpc);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmThemPC";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Phân Công Mới";
            this.Load += new System.EventHandler(this.FrmThem_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMpc;
        private System.Windows.Forms.Label lblMhk;
        private System.Windows.Forms.Label lblTbd;
        private System.Windows.Forms.Label lblMmh;
        private System.Windows.Forms.Label lblNgayDay;
        private System.Windows.Forms.Label lblTkt;
        private System.Windows.Forms.TextBox txtMpc;
        private System.Windows.Forms.TextBox txtMhk;
        private System.Windows.Forms.DateTimePicker dtpNday;
        private System.Windows.Forms.TextBox txtMh;
        private System.Windows.Forms.TextBox txtTbd;
        private System.Windows.Forms.Button btThem;
        private System.Windows.Forms.TextBox txtTkt;
    }
}