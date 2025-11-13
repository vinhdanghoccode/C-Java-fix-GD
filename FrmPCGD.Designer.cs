namespace WindowsFormsApp1
{
    partial class FrmPCGD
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btQlgv = new System.Windows.Forms.Button();
            this.btQlhk = new System.Windows.Forms.Button();
            this.btQlmh = new System.Windows.Forms.Button();
            this.btQltk = new System.Windows.Forms.Button();
            this.btPcgd = new System.Windows.Forms.Button();
            this.btTctt = new System.Windows.Forms.Button();
            this.bttk_xbc = new System.Windows.Forms.Button();
            this.btktlh = new System.Windows.Forms.Button();
            this.btDangxuat = new System.Windows.Forms.Button();
            this.btSua = new System.Windows.Forms.Button();
            this.btXoa = new System.Windows.Forms.Button();
            this.pnlThongtin = new System.Windows.Forms.Panel();
            this.btTimkiem = new System.Windows.Forms.Button();
            this.lstvGv = new System.Windows.Forms.ListView();
            this.clmMpc = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmHk = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmMh = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmTbd = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmTkt = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmNd = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.txttimkiem = new System.Windows.Forms.TextBox();
            this.lbltieude3 = new System.Windows.Forms.Label();
            this.lbltonggv = new System.Windows.Forms.Label();
            this.btThem = new System.Windows.Forms.Button();
            this.lbltieude2 = new System.Windows.Forms.Label();
            this.lbltieude1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.pnlThongtin.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(2);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.BackColor = System.Drawing.Color.White;
            this.splitContainer1.Panel1.Controls.Add(this.flowLayoutPanel1);
            this.splitContainer1.Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer1_Panel1_Paint);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.splitContainer1.Panel2.Controls.Add(this.btSua);
            this.splitContainer1.Panel2.Controls.Add(this.btXoa);
            this.splitContainer1.Panel2.Controls.Add(this.pnlThongtin);
            this.splitContainer1.Panel2.Controls.Add(this.btThem);
            this.splitContainer1.Panel2.Controls.Add(this.lbltieude2);
            this.splitContainer1.Panel2.Controls.Add(this.lbltieude1);
            this.splitContainer1.Panel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.splitContainer1.Panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer1_Panel2_Paint);
            this.splitContainer1.Size = new System.Drawing.Size(1062, 509);
            this.splitContainer1.SplitterDistance = 228;
            this.splitContainer1.SplitterWidth = 3;
            this.splitContainer1.TabIndex = 0;
            this.splitContainer1.SplitterMoved += new System.Windows.Forms.SplitterEventHandler(this.splitContainer1_SplitterMoved);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.btQlgv);
            this.flowLayoutPanel1.Controls.Add(this.btQlhk);
            this.flowLayoutPanel1.Controls.Add(this.btQlmh);
            this.flowLayoutPanel1.Controls.Add(this.btQltk);
            this.flowLayoutPanel1.Controls.Add(this.btPcgd);
            this.flowLayoutPanel1.Controls.Add(this.btTctt);
            this.flowLayoutPanel1.Controls.Add(this.bttk_xbc);
            this.flowLayoutPanel1.Controls.Add(this.btktlh);
            this.flowLayoutPanel1.Controls.Add(this.btDangxuat);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(228, 509);
            this.flowLayoutPanel1.TabIndex = 0;
            this.flowLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.flowLayoutPanel1_Paint);
            // 
            // btQlgv
            // 
            this.btQlgv.BackColor = System.Drawing.Color.Transparent;
            this.btQlgv.FlatAppearance.BorderSize = 0;
            this.btQlgv.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btQlgv.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btQlgv.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btQlgv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btQlgv.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btQlgv.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btQlgv.Location = new System.Drawing.Point(0, 0);
            this.btQlgv.Margin = new System.Windows.Forms.Padding(0);
            this.btQlgv.Name = "btQlgv";
            this.btQlgv.Size = new System.Drawing.Size(225, 43);
            this.btQlgv.TabIndex = 0;
            this.btQlgv.Text = "Quản Lý Giảng Viên";
            this.btQlgv.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btQlgv.UseVisualStyleBackColor = false;
            this.btQlgv.Click += new System.EventHandler(this.btQlgv_Click);
            // 
            // btQlhk
            // 
            this.btQlhk.BackColor = System.Drawing.Color.Transparent;
            this.btQlhk.FlatAppearance.BorderSize = 0;
            this.btQlhk.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btQlhk.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btQlhk.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btQlhk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btQlhk.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btQlhk.Location = new System.Drawing.Point(0, 43);
            this.btQlhk.Margin = new System.Windows.Forms.Padding(0);
            this.btQlhk.Name = "btQlhk";
            this.btQlhk.Size = new System.Drawing.Size(225, 43);
            this.btQlhk.TabIndex = 1;
            this.btQlhk.Text = "Quản Lý Học Kỳ";
            this.btQlhk.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btQlhk.UseVisualStyleBackColor = false;
            this.btQlhk.Click += new System.EventHandler(this.btQlhk_Click);
            // 
            // btQlmh
            // 
            this.btQlmh.BackColor = System.Drawing.Color.Transparent;
            this.btQlmh.FlatAppearance.BorderSize = 0;
            this.btQlmh.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btQlmh.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btQlmh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btQlmh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btQlmh.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btQlmh.Location = new System.Drawing.Point(0, 86);
            this.btQlmh.Margin = new System.Windows.Forms.Padding(0);
            this.btQlmh.Name = "btQlmh";
            this.btQlmh.Size = new System.Drawing.Size(225, 43);
            this.btQlmh.TabIndex = 2;
            this.btQlmh.Text = "Quản Lý Môn Học";
            this.btQlmh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btQlmh.UseVisualStyleBackColor = false;
            this.btQlmh.Click += new System.EventHandler(this.btQlmh_Click);
            // 
            // btQltk
            // 
            this.btQltk.BackColor = System.Drawing.Color.Transparent;
            this.btQltk.FlatAppearance.BorderSize = 0;
            this.btQltk.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btQltk.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btQltk.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btQltk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btQltk.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btQltk.Location = new System.Drawing.Point(0, 129);
            this.btQltk.Margin = new System.Windows.Forms.Padding(0);
            this.btQltk.Name = "btQltk";
            this.btQltk.Size = new System.Drawing.Size(225, 43);
            this.btQltk.TabIndex = 3;
            this.btQltk.Text = "Quản Lý Tài Khoản";
            this.btQltk.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btQltk.UseVisualStyleBackColor = false;
            this.btQltk.Click += new System.EventHandler(this.btQltk_Click);
            // 
            // btPcgd
            // 
            this.btPcgd.BackColor = System.Drawing.SystemColors.GrayText;
            this.btPcgd.FlatAppearance.BorderSize = 0;
            this.btPcgd.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btPcgd.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btPcgd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btPcgd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btPcgd.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btPcgd.ForeColor = System.Drawing.Color.Transparent;
            this.btPcgd.Location = new System.Drawing.Point(0, 172);
            this.btPcgd.Margin = new System.Windows.Forms.Padding(0);
            this.btPcgd.Name = "btPcgd";
            this.btPcgd.Size = new System.Drawing.Size(225, 43);
            this.btPcgd.TabIndex = 4;
            this.btPcgd.Text = "Phân Công Giảng Dạy";
            this.btPcgd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btPcgd.UseVisualStyleBackColor = false;
            this.btPcgd.Click += new System.EventHandler(this.btPcgd_Click);
            // 
            // btTctt
            // 
            this.btTctt.BackColor = System.Drawing.Color.Transparent;
            this.btTctt.FlatAppearance.BorderSize = 0;
            this.btTctt.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btTctt.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btTctt.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btTctt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btTctt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btTctt.Location = new System.Drawing.Point(0, 215);
            this.btTctt.Margin = new System.Windows.Forms.Padding(0);
            this.btTctt.Name = "btTctt";
            this.btTctt.Size = new System.Drawing.Size(225, 43);
            this.btTctt.TabIndex = 5;
            this.btTctt.Text = "Tra Cứu Thông Tin";
            this.btTctt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btTctt.UseVisualStyleBackColor = false;
            this.btTctt.Click += new System.EventHandler(this.btTctt_Click);
            // 
            // bttk_xbc
            // 
            this.bttk_xbc.BackColor = System.Drawing.Color.Transparent;
            this.bttk_xbc.FlatAppearance.BorderSize = 0;
            this.bttk_xbc.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.bttk_xbc.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.bttk_xbc.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.bttk_xbc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bttk_xbc.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bttk_xbc.Location = new System.Drawing.Point(0, 258);
            this.bttk_xbc.Margin = new System.Windows.Forms.Padding(0);
            this.bttk_xbc.Name = "bttk_xbc";
            this.bttk_xbc.Size = new System.Drawing.Size(225, 43);
            this.bttk_xbc.TabIndex = 6;
            this.bttk_xbc.Text = "Thống Kê - Xuất Báo Cáo";
            this.bttk_xbc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bttk_xbc.UseVisualStyleBackColor = false;
            this.bttk_xbc.Click += new System.EventHandler(this.bttk_xbc_Click);
            // 
            // btktlh
            // 
            this.btktlh.BackColor = System.Drawing.Color.Transparent;
            this.btktlh.FlatAppearance.BorderSize = 0;
            this.btktlh.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btktlh.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btktlh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btktlh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btktlh.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btktlh.Location = new System.Drawing.Point(0, 301);
            this.btktlh.Margin = new System.Windows.Forms.Padding(0);
            this.btktlh.Name = "btktlh";
            this.btktlh.Size = new System.Drawing.Size(225, 43);
            this.btktlh.TabIndex = 7;
            this.btktlh.Text = "Kiểm Tra Lịch Giảng Dạy";
            this.btktlh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btktlh.UseVisualStyleBackColor = false;
            this.btktlh.Click += new System.EventHandler(this.btktlh_Click);
            // 
            // btDangxuat
            // 
            this.btDangxuat.BackColor = System.Drawing.Color.Transparent;
            this.btDangxuat.FlatAppearance.BorderSize = 0;
            this.btDangxuat.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btDangxuat.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btDangxuat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btDangxuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btDangxuat.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDangxuat.Location = new System.Drawing.Point(0, 344);
            this.btDangxuat.Margin = new System.Windows.Forms.Padding(0);
            this.btDangxuat.Name = "btDangxuat";
            this.btDangxuat.Size = new System.Drawing.Size(225, 43);
            this.btDangxuat.TabIndex = 8;
            this.btDangxuat.Text = "Đăng Xuất";
            this.btDangxuat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btDangxuat.UseVisualStyleBackColor = false;
            this.btDangxuat.Click += new System.EventHandler(this.btDangxuat_Click);
            // 
            // btSua
            // 
            this.btSua.BackColor = System.Drawing.Color.Black;
            this.btSua.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSua.ForeColor = System.Drawing.Color.Transparent;
            this.btSua.Location = new System.Drawing.Point(580, 26);
            this.btSua.Margin = new System.Windows.Forms.Padding(0);
            this.btSua.Name = "btSua";
            this.btSua.Size = new System.Drawing.Size(83, 40);
            this.btSua.TabIndex = 14;
            this.btSua.Text = "Sửa";
            this.btSua.UseVisualStyleBackColor = false;
            this.btSua.Click += new System.EventHandler(this.btSua_Click);
            // 
            // btXoa
            // 
            this.btXoa.BackColor = System.Drawing.Color.Black;
            this.btXoa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btXoa.ForeColor = System.Drawing.Color.Transparent;
            this.btXoa.Location = new System.Drawing.Point(441, 26);
            this.btXoa.Margin = new System.Windows.Forms.Padding(0);
            this.btXoa.Name = "btXoa";
            this.btXoa.Size = new System.Drawing.Size(83, 40);
            this.btXoa.TabIndex = 13;
            this.btXoa.Text = "Xoá";
            this.btXoa.UseVisualStyleBackColor = false;
            this.btXoa.Click += new System.EventHandler(this.btXoa_Click);
            // 
            // pnlThongtin
            // 
            this.pnlThongtin.BackColor = System.Drawing.Color.White;
            this.pnlThongtin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlThongtin.Controls.Add(this.btTimkiem);
            this.pnlThongtin.Controls.Add(this.lstvGv);
            this.pnlThongtin.Controls.Add(this.txttimkiem);
            this.pnlThongtin.Controls.Add(this.lbltieude3);
            this.pnlThongtin.Controls.Add(this.lbltonggv);
            this.pnlThongtin.Location = new System.Drawing.Point(17, 83);
            this.pnlThongtin.Margin = new System.Windows.Forms.Padding(2);
            this.pnlThongtin.Name = "pnlThongtin";
            this.pnlThongtin.Size = new System.Drawing.Size(800, 415);
            this.pnlThongtin.TabIndex = 4;
            this.pnlThongtin.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlThongtin_Paint);
            // 
            // btTimkiem
            // 
            this.btTimkiem.BackColor = System.Drawing.Color.Black;
            this.btTimkiem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btTimkiem.ForeColor = System.Drawing.Color.White;
            this.btTimkiem.Location = new System.Drawing.Point(701, 26);
            this.btTimkiem.Margin = new System.Windows.Forms.Padding(0);
            this.btTimkiem.Name = "btTimkiem";
            this.btTimkiem.Size = new System.Drawing.Size(83, 40);
            this.btTimkiem.TabIndex = 8;
            this.btTimkiem.Text = "Tìm kiếm";
            this.btTimkiem.UseVisualStyleBackColor = false;
            this.btTimkiem.Click += new System.EventHandler(this.btTimkiem_Click);
            // 
            // lstvGv
            // 
            this.lstvGv.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstvGv.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.clmMpc,
            this.clmHk,
            this.clmMh,
            this.clmTbd,
            this.clmTkt,
            this.clmNd});
            this.lstvGv.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstvGv.GridLines = true;
            this.lstvGv.HideSelection = false;
            this.lstvGv.Location = new System.Drawing.Point(19, 87);
            this.lstvGv.Name = "lstvGv";
            this.lstvGv.Size = new System.Drawing.Size(765, 312);
            this.lstvGv.TabIndex = 7;
            this.lstvGv.UseCompatibleStateImageBehavior = false;
            this.lstvGv.View = System.Windows.Forms.View.Details;
            this.lstvGv.SelectedIndexChanged += new System.EventHandler(this.lstvGv_SelectedIndexChanged);
            // 
            // clmMpc
            // 
            this.clmMpc.Text = "Mã phân công";
            this.clmMpc.Width = 100;
            // 
            // clmHk
            // 
            this.clmHk.Text = "Mã học kỳ";
            this.clmHk.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.clmHk.Width = 100;
            // 
            // clmMh
            // 
            this.clmMh.Text = "Mã môn học";
            this.clmMh.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.clmMh.Width = 100;
            // 
            // clmTbd
            // 
            this.clmTbd.Text = "Tiết bắt đầu";
            this.clmTbd.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.clmTbd.Width = 100;
            // 
            // clmTkt
            // 
            this.clmTkt.Text = "Tiết kết thúc";
            this.clmTkt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.clmTkt.Width = 100;
            // 
            // clmNd
            // 
            this.clmNd.Text = "Ngày dạy";
            this.clmNd.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.clmNd.Width = 100;
            // 
            // txttimkiem
            // 
            this.txttimkiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttimkiem.Location = new System.Drawing.Point(19, 56);
            this.txttimkiem.Margin = new System.Windows.Forms.Padding(2);
            this.txttimkiem.Name = "txttimkiem";
            this.txttimkiem.Size = new System.Drawing.Size(229, 23);
            this.txttimkiem.TabIndex = 6;
            this.txttimkiem.TextChanged += new System.EventHandler(this.textBox1_TextChanged_1);
            // 
            // lbltieude3
            // 
            this.lbltieude3.AutoSize = true;
            this.lbltieude3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltieude3.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lbltieude3.Location = new System.Drawing.Point(16, 34);
            this.lbltieude3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbltieude3.Name = "lbltieude3";
            this.lbltieude3.Size = new System.Drawing.Size(190, 17);
            this.lbltieude3.TabIndex = 5;
            this.lbltieude3.Text = "Số phân công trong hệ thống";
            this.lbltieude3.Click += new System.EventHandler(this.label3_Click_1);
            // 
            // lbltonggv
            // 
            this.lbltonggv.AutoSize = true;
            this.lbltonggv.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltonggv.Location = new System.Drawing.Point(14, 4);
            this.lbltonggv.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbltonggv.Name = "lbltonggv";
            this.lbltonggv.Size = new System.Drawing.Size(263, 30);
            this.lbltonggv.TabIndex = 4;
            this.lbltonggv.Text = "Danh Sách Đã Phân Công";
            this.lbltonggv.Click += new System.EventHandler(this.label4_Click);
            // 
            // btThem
            // 
            this.btThem.BackColor = System.Drawing.Color.Black;
            this.btThem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btThem.ForeColor = System.Drawing.Color.Transparent;
            this.btThem.Location = new System.Drawing.Point(719, 26);
            this.btThem.Margin = new System.Windows.Forms.Padding(0);
            this.btThem.Name = "btThem";
            this.btThem.Size = new System.Drawing.Size(100, 40);
            this.btThem.TabIndex = 0;
            this.btThem.Text = "Phân công mới";
            this.btThem.UseVisualStyleBackColor = false;
            this.btThem.Click += new System.EventHandler(this.btThem_Click);
            // 
            // lbltieude2
            // 
            this.lbltieude2.AutoSize = true;
            this.lbltieude2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltieude2.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lbltieude2.Location = new System.Drawing.Point(34, 46);
            this.lbltieude2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbltieude2.Name = "lbltieude2";
            this.lbltieude2.Size = new System.Drawing.Size(350, 17);
            this.lbltieude2.TabIndex = 3;
            this.lbltieude2.Text = "Phân công giảng viên đảm nhiệm môn học theo học kỳ\r\n";
            // 
            // lbltieude1
            // 
            this.lbltieude1.AutoSize = true;
            this.lbltieude1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltieude1.Location = new System.Drawing.Point(32, 16);
            this.lbltieude1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbltieude1.Name = "lbltieude1";
            this.lbltieude1.Size = new System.Drawing.Size(228, 30);
            this.lbltieude1.TabIndex = 2;
            this.lbltieude1.Text = "Phân Công Giảng Dạy";
            this.lbltieude1.Click += new System.EventHandler(this.label1_Click);
            // 
            // FrmPCGD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1062, 509);
            this.Controls.Add(this.splitContainer1);
            this.IsMdiContainer = true;
            this.MaximizeBox = false;
            this.Name = "FrmPCGD";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Giảng Viên";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.pnlThongtin.ResumeLayout(false);
            this.pnlThongtin.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Label lbltieude1;
        private System.Windows.Forms.Label lbltieude2;
        private System.Windows.Forms.Button btThem;
        private System.Windows.Forms.Panel pnlThongtin;
        private System.Windows.Forms.Label lbltieude3;
        private System.Windows.Forms.Label lbltonggv;
        private System.Windows.Forms.TextBox txttimkiem;
        private System.Windows.Forms.ListView lstvGv;
        private System.Windows.Forms.ColumnHeader clmMpc;
        private System.Windows.Forms.ColumnHeader clmHk;
        private System.Windows.Forms.ColumnHeader clmMh;
        private System.Windows.Forms.ColumnHeader clmTbd;
        private System.Windows.Forms.ColumnHeader clmTkt;
        private System.Windows.Forms.ColumnHeader clmNd;
        private System.Windows.Forms.Button btTimkiem;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btQlgv;
        private System.Windows.Forms.Button btQlhk;
        private System.Windows.Forms.Button btQlmh;
        private System.Windows.Forms.Button btQltk;
        private System.Windows.Forms.Button btPcgd;
        private System.Windows.Forms.Button btTctt;
        private System.Windows.Forms.Button bttk_xbc;
        private System.Windows.Forms.Button btktlh;
        private System.Windows.Forms.Button btDangxuat;
        private System.Windows.Forms.Button btSua;
        private System.Windows.Forms.Button btXoa;
    }
}

