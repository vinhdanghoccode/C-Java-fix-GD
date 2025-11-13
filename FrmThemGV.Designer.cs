namespace WindowsFormsApp1
{
    partial class FrmThemGV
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
            this.lblMgv = new System.Windows.Forms.Label();
            this.lblHvt = new System.Windows.Forms.Label();
            this.lblgt = new System.Windows.Forms.Label();
            this.lblNs = new System.Windows.Forms.Label();
            this.lblSdt = new System.Windows.Forms.Label();
            this.lblQq = new System.Windows.Forms.Label();
            this.txtMgv = new System.Windows.Forms.TextBox();
            this.txtHvt = new System.Windows.Forms.TextBox();
            this.dtpNs = new System.Windows.Forms.DateTimePicker();
            this.txtQq = new System.Windows.Forms.TextBox();
            this.txtSdt = new System.Windows.Forms.TextBox();
            this.rbNam = new System.Windows.Forms.RadioButton();
            this.rbNu = new System.Windows.Forms.RadioButton();
            this.btThem = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblMgv
            // 
            this.lblMgv.AutoSize = true;
            this.lblMgv.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMgv.Location = new System.Drawing.Point(24, 39);
            this.lblMgv.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMgv.Name = "lblMgv";
            this.lblMgv.Size = new System.Drawing.Size(124, 23);
            this.lblMgv.TabIndex = 0;
            this.lblMgv.Text = "Mã giảng viên";
            this.lblMgv.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblHvt
            // 
            this.lblHvt.AutoSize = true;
            this.lblHvt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHvt.Location = new System.Drawing.Point(24, 94);
            this.lblHvt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHvt.Name = "lblHvt";
            this.lblHvt.Size = new System.Drawing.Size(87, 23);
            this.lblHvt.TabIndex = 1;
            this.lblHvt.Text = "Họ và tên";
            this.lblHvt.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblgt
            // 
            this.lblgt.AutoSize = true;
            this.lblgt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblgt.Location = new System.Drawing.Point(24, 205);
            this.lblgt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblgt.Name = "lblgt";
            this.lblgt.Size = new System.Drawing.Size(80, 23);
            this.lblgt.TabIndex = 3;
            this.lblgt.Text = "Giới tính";
            this.lblgt.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblNs
            // 
            this.lblNs.AutoSize = true;
            this.lblNs.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNs.Location = new System.Drawing.Point(24, 150);
            this.lblNs.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNs.Name = "lblNs";
            this.lblNs.Size = new System.Drawing.Size(89, 23);
            this.lblNs.TabIndex = 2;
            this.lblNs.Text = "Ngày sinh";
            this.lblNs.Click += new System.EventHandler(this.label4_Click);
            // 
            // lblSdt
            // 
            this.lblSdt.AutoSize = true;
            this.lblSdt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSdt.Location = new System.Drawing.Point(24, 316);
            this.lblSdt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSdt.Name = "lblSdt";
            this.lblSdt.Size = new System.Drawing.Size(116, 23);
            this.lblSdt.TabIndex = 5;
            this.lblSdt.Text = "Số điện thoại";
            this.lblSdt.Click += new System.EventHandler(this.label5_Click);
            // 
            // lblQq
            // 
            this.lblQq.AutoSize = true;
            this.lblQq.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQq.Location = new System.Drawing.Point(24, 260);
            this.lblQq.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblQq.Name = "lblQq";
            this.lblQq.Size = new System.Drawing.Size(87, 23);
            this.lblQq.TabIndex = 4;
            this.lblQq.Text = "Quê quán";
            this.lblQq.Click += new System.EventHandler(this.label6_Click);
            // 
            // txtMgv
            // 
            this.txtMgv.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMgv.Location = new System.Drawing.Point(122, 39);
            this.txtMgv.Name = "txtMgv";
            this.txtMgv.Size = new System.Drawing.Size(235, 29);
            this.txtMgv.TabIndex = 6;
            this.txtMgv.TextChanged += new System.EventHandler(this.txtMgv_TextChanged);
            // 
            // txtHvt
            // 
            this.txtHvt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHvt.Location = new System.Drawing.Point(122, 94);
            this.txtHvt.Name = "txtHvt";
            this.txtHvt.Size = new System.Drawing.Size(235, 29);
            this.txtHvt.TabIndex = 7;
            this.txtHvt.TextChanged += new System.EventHandler(this.txtHvt_TextChanged);
            // 
            // dtpNs
            // 
            this.dtpNs.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpNs.Location = new System.Drawing.Point(122, 149);
            this.dtpNs.Name = "dtpNs";
            this.dtpNs.Size = new System.Drawing.Size(235, 29);
            this.dtpNs.TabIndex = 8;
            this.dtpNs.ValueChanged += new System.EventHandler(this.dtpNs_ValueChanged);
            // 
            // txtQq
            // 
            this.txtQq.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQq.Location = new System.Drawing.Point(122, 257);
            this.txtQq.Name = "txtQq";
            this.txtQq.Size = new System.Drawing.Size(235, 29);
            this.txtQq.TabIndex = 9;
            this.txtQq.TextChanged += new System.EventHandler(this.txtQq_TextChanged);
            // 
            // txtSdt
            // 
            this.txtSdt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSdt.Location = new System.Drawing.Point(122, 312);
            this.txtSdt.Name = "txtSdt";
            this.txtSdt.Size = new System.Drawing.Size(235, 29);
            this.txtSdt.TabIndex = 10;
            this.txtSdt.TextChanged += new System.EventHandler(this.txtSdt_TextChanged);
            // 
            // rbNam
            // 
            this.rbNam.AutoSize = true;
            this.rbNam.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbNam.Location = new System.Drawing.Point(122, 204);
            this.rbNam.Name = "rbNam";
            this.rbNam.Size = new System.Drawing.Size(68, 27);
            this.rbNam.TabIndex = 11;
            this.rbNam.TabStop = true;
            this.rbNam.Text = "Nam";
            this.rbNam.UseVisualStyleBackColor = true;
            this.rbNam.CheckedChanged += new System.EventHandler(this.rbNam_CheckedChanged);
            // 
            // rbNu
            // 
            this.rbNu.AutoSize = true;
            this.rbNu.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbNu.Location = new System.Drawing.Point(256, 204);
            this.rbNu.Name = "rbNu";
            this.rbNu.Size = new System.Drawing.Size(54, 27);
            this.rbNu.TabIndex = 12;
            this.rbNu.TabStop = true;
            this.rbNu.Text = "Nữ";
            this.rbNu.UseVisualStyleBackColor = true;
            this.rbNu.CheckedChanged += new System.EventHandler(this.rbNu_CheckedChanged);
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
            this.btThem.Click += new System.EventHandler(this.btThem_Click_1);
            // 
            // FrmThemGV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(378, 428);
            this.Controls.Add(this.btThem);
            this.Controls.Add(this.rbNu);
            this.Controls.Add(this.rbNam);
            this.Controls.Add(this.txtSdt);
            this.Controls.Add(this.txtQq);
            this.Controls.Add(this.dtpNs);
            this.Controls.Add(this.txtHvt);
            this.Controls.Add(this.txtMgv);
            this.Controls.Add(this.lblSdt);
            this.Controls.Add(this.lblQq);
            this.Controls.Add(this.lblgt);
            this.Controls.Add(this.lblNs);
            this.Controls.Add(this.lblHvt);
            this.Controls.Add(this.lblMgv);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmThemGV";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thêm Giảng Viên";
            this.Load += new System.EventHandler(this.FrmThem_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMgv;
        private System.Windows.Forms.Label lblHvt;
        private System.Windows.Forms.Label lblgt;
        private System.Windows.Forms.Label lblNs;
        private System.Windows.Forms.Label lblSdt;
        private System.Windows.Forms.Label lblQq;
        private System.Windows.Forms.TextBox txtMgv;
        private System.Windows.Forms.TextBox txtHvt;
        private System.Windows.Forms.DateTimePicker dtpNs;
        private System.Windows.Forms.TextBox txtQq;
        private System.Windows.Forms.TextBox txtSdt;
        private System.Windows.Forms.RadioButton rbNam;
        private System.Windows.Forms.RadioButton rbNu;
        private System.Windows.Forms.Button btThem;
    }
}