namespace WindowsFormsApp1
{
    partial class FrmThemMH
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
            this.lblMmh = new System.Windows.Forms.Label();
            this.lblTm = new System.Windows.Forms.Label();
            this.lblStin = new System.Windows.Forms.Label();
            this.lblSt = new System.Windows.Forms.Label();
            this.txtMgv = new System.Windows.Forms.TextBox();
            this.txtHvt = new System.Windows.Forms.TextBox();
            this.txtQq = new System.Windows.Forms.TextBox();
            this.txtSdt = new System.Windows.Forms.TextBox();
            this.btThem = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblMmh
            // 
            this.lblMmh.AutoSize = true;
            this.lblMmh.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMmh.Location = new System.Drawing.Point(24, 39);
            this.lblMmh.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMmh.Name = "lblMmh";
            this.lblMmh.Size = new System.Drawing.Size(85, 17);
            this.lblMmh.TabIndex = 0;
            this.lblMmh.Text = "Mã môn học";
            this.lblMmh.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblTm
            // 
            this.lblTm.AutoSize = true;
            this.lblTm.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTm.Location = new System.Drawing.Point(24, 94);
            this.lblTm.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTm.Name = "lblTm";
            this.lblTm.Size = new System.Drawing.Size(62, 17);
            this.lblTm.TabIndex = 1;
            this.lblTm.Text = "Tên môn";
            this.lblTm.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblStin
            // 
            this.lblStin.AutoSize = true;
            this.lblStin.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStin.Location = new System.Drawing.Point(24, 211);
            this.lblStin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStin.Name = "lblStin";
            this.lblStin.Size = new System.Drawing.Size(44, 17);
            this.lblStin.TabIndex = 5;
            this.lblStin.Text = "Số tín";
            this.lblStin.Click += new System.EventHandler(this.label5_Click);
            // 
            // lblSt
            // 
            this.lblSt.AutoSize = true;
            this.lblSt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSt.Location = new System.Drawing.Point(24, 155);
            this.lblSt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSt.Name = "lblSt";
            this.lblSt.Size = new System.Drawing.Size(48, 17);
            this.lblSt.TabIndex = 4;
            this.lblSt.Text = "Số tiết";
            this.lblSt.Click += new System.EventHandler(this.label6_Click);
            // 
            // txtMgv
            // 
            this.txtMgv.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMgv.Location = new System.Drawing.Point(122, 36);
            this.txtMgv.Name = "txtMgv";
            this.txtMgv.Size = new System.Drawing.Size(235, 25);
            this.txtMgv.TabIndex = 6;
            this.txtMgv.TextChanged += new System.EventHandler(this.txtMgv_TextChanged);
            // 
            // txtHvt
            // 
            this.txtHvt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHvt.Location = new System.Drawing.Point(122, 91);
            this.txtHvt.Name = "txtHvt";
            this.txtHvt.Size = new System.Drawing.Size(235, 25);
            this.txtHvt.TabIndex = 7;
            this.txtHvt.TextChanged += new System.EventHandler(this.txtHvt_TextChanged);
            // 
            // txtQq
            // 
            this.txtQq.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQq.Location = new System.Drawing.Point(122, 152);
            this.txtQq.Name = "txtQq";
            this.txtQq.Size = new System.Drawing.Size(235, 25);
            this.txtQq.TabIndex = 9;
            this.txtQq.TextChanged += new System.EventHandler(this.txtQq_TextChanged);
            // 
            // txtSdt
            // 
            this.txtSdt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSdt.Location = new System.Drawing.Point(122, 207);
            this.txtSdt.Name = "txtSdt";
            this.txtSdt.Size = new System.Drawing.Size(235, 25);
            this.txtSdt.TabIndex = 10;
            this.txtSdt.TextChanged += new System.EventHandler(this.txtSdt_TextChanged);
            // 
            // btThem
            // 
            this.btThem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btThem.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btThem.Location = new System.Drawing.Point(136, 267);
            this.btThem.Name = "btThem";
            this.btThem.Size = new System.Drawing.Size(84, 35);
            this.btThem.TabIndex = 13;
            this.btThem.Text = "Thêm";
            this.btThem.UseVisualStyleBackColor = true;
            this.btThem.Click += new System.EventHandler(this.btThem_Click);
            // 
            // FrmThemMH
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(378, 326);
            this.Controls.Add(this.btThem);
            this.Controls.Add(this.txtSdt);
            this.Controls.Add(this.txtQq);
            this.Controls.Add(this.txtHvt);
            this.Controls.Add(this.txtMgv);
            this.Controls.Add(this.lblStin);
            this.Controls.Add(this.lblSt);
            this.Controls.Add(this.lblTm);
            this.Controls.Add(this.lblMmh);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmThemMH";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thêm Môn Học";
            this.Load += new System.EventHandler(this.FrmThem_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMmh;
        private System.Windows.Forms.Label lblTm;
        private System.Windows.Forms.Label lblStin;
        private System.Windows.Forms.Label lblSt;
        private System.Windows.Forms.TextBox txtMgv;
        private System.Windows.Forms.TextBox txtHvt;
        private System.Windows.Forms.TextBox txtQq;
        private System.Windows.Forms.TextBox txtSdt;
        private System.Windows.Forms.Button btThem;
    }
}