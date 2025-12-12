namespace THNNSALEAEON
{
    partial class FrBaoCaoCuoiCa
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
            this.label1 = new System.Windows.Forms.Label();
            this.grpTimKiem = new System.Windows.Forms.GroupBox();
            this.btnXemBaoCao = new System.Windows.Forms.Button();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.grpTongQuan = new System.Windows.Forms.GroupBox();
            this.txtTongSoLuong = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtTongDoanhThu = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtTienVAT = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtTongTruocVAT = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtSoBill = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.grpChiTiet = new System.Windows.Forms.GroupBox();
            this.dgvChiTietBill = new System.Windows.Forms.DataGridView();
            this.grpThongKe = new System.Windows.Forms.GroupBox();
            this.dgvTheoPTTT = new System.Windows.Forms.DataGridView();
            this.label11 = new System.Windows.Forms.Label();
            this.dgvTheoLoaiBill = new System.Windows.Forms.DataGridView();
            this.label10 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnLapPhieuThuCuoiCa = new System.Windows.Forms.Button();
            this.btnIn = new System.Windows.Forms.Button();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.grpTimKiem.SuspendLayout();
            this.grpTongQuan.SuspendLayout();
            this.grpChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietBill)).BeginInit();
            this.grpThongKe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoPTTT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoLoaiBill)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1782, 80);
            this.label1.TabIndex = 0;
            this.label1.Text = "BÁO CÁO BÁN HÀNG CUỐI CA";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpTimKiem
            // 
            this.grpTimKiem.Controls.Add(this.btnXemBaoCao);
            this.grpTimKiem.Controls.Add(this.dtpDenNgay);
            this.grpTimKiem.Controls.Add(this.label4);
            this.grpTimKiem.Controls.Add(this.dtpTuNgay);
            this.grpTimKiem.Controls.Add(this.label3);
            this.grpTimKiem.Controls.Add(this.cboNhanVien);
            this.grpTimKiem.Controls.Add(this.label2);
            this.grpTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpTimKiem.Location = new System.Drawing.Point(18, 95);
            this.grpTimKiem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpTimKiem.Size = new System.Drawing.Size(1764, 123);
            this.grpTimKiem.TabIndex = 1;
            this.grpTimKiem.TabStop = false;
            this.grpTimKiem.Text = "Tìm kiếm";
            // 
            // btnXemBaoCao
            // 
            this.btnXemBaoCao.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXemBaoCao.Location = new System.Drawing.Point(1560, 42);
            this.btnXemBaoCao.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnXemBaoCao.Name = "btnXemBaoCao";
            this.btnXemBaoCao.Size = new System.Drawing.Size(180, 54);
            this.btnXemBaoCao.TabIndex = 6;
            this.btnXemBaoCao.Text = "Xem báo cáo";
            this.btnXemBaoCao.UseVisualStyleBackColor = true;
            this.btnXemBaoCao.Click += new System.EventHandler(this.btnXemBaoCao_Click);
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(1230, 51);
            this.dtpDenNgay.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(298, 31);
            this.dtpDenNgay.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(1110, 57);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 25);
            this.label4.TabIndex = 4;
            this.label4.Text = "Đến ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(780, 51);
            this.dtpTuNgay.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(298, 31);
            this.dtpTuNgay.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(680, 57);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Từ ngày:";
            // 
            // cboNhanVien
            // 
            this.cboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVien.FormattingEnabled = true;
            this.cboNhanVien.Location = new System.Drawing.Point(180, 51);
            this.cboNhanVien.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Size = new System.Drawing.Size(448, 33);
            this.cboNhanVien.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 57);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Nhân viên:";
            // 
            // grpTongQuan
            // 
            this.grpTongQuan.Controls.Add(this.txtTongSoLuong);
            this.grpTongQuan.Controls.Add(this.label9);
            this.grpTongQuan.Controls.Add(this.txtTongDoanhThu);
            this.grpTongQuan.Controls.Add(this.label8);
            this.grpTongQuan.Controls.Add(this.txtTienVAT);
            this.grpTongQuan.Controls.Add(this.label7);
            this.grpTongQuan.Controls.Add(this.txtTongTruocVAT);
            this.grpTongQuan.Controls.Add(this.label6);
            this.grpTongQuan.Controls.Add(this.txtSoBill);
            this.grpTongQuan.Controls.Add(this.label5);
            this.grpTongQuan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpTongQuan.Location = new System.Drawing.Point(18, 228);
            this.grpTongQuan.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpTongQuan.Name = "grpTongQuan";
            this.grpTongQuan.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpTongQuan.Size = new System.Drawing.Size(1764, 169);
            this.grpTongQuan.TabIndex = 2;
            this.grpTongQuan.TabStop = false;
            this.grpTongQuan.Text = "Thống kê tổng quan";
            // 
            // txtTongSoLuong
            // 
            this.txtTongSoLuong.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTongSoLuong.Location = new System.Drawing.Point(1410, 97);
            this.txtTongSoLuong.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTongSoLuong.Name = "txtTongSoLuong";
            this.txtTongSoLuong.ReadOnly = true;
            this.txtTongSoLuong.Size = new System.Drawing.Size(328, 37);
            this.txtTongSoLuong.TabIndex = 9;
            this.txtTongSoLuong.Text = "0";
            this.txtTongSoLuong.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(1200, 103);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(140, 25);
            this.label9.TabIndex = 8;
            this.label9.Text = "Tổng số lượng:";
            // 
            // txtTongDoanhThu
            // 
            this.txtTongDoanhThu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTongDoanhThu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.txtTongDoanhThu.Location = new System.Drawing.Point(1410, 42);
            this.txtTongDoanhThu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTongDoanhThu.Name = "txtTongDoanhThu";
            this.txtTongDoanhThu.ReadOnly = true;
            this.txtTongDoanhThu.Size = new System.Drawing.Size(328, 37);
            this.txtTongDoanhThu.TabIndex = 7;
            this.txtTongDoanhThu.Text = "0";
            this.txtTongDoanhThu.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(1200, 49);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(154, 25);
            this.label8.TabIndex = 6;
            this.label8.Text = "Tổng doanh thu:";
            // 
            // txtTienVAT
            // 
            this.txtTienVAT.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTienVAT.Location = new System.Drawing.Point(840, 97);
            this.txtTienVAT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTienVAT.Name = "txtTienVAT";
            this.txtTienVAT.ReadOnly = true;
            this.txtTienVAT.Size = new System.Drawing.Size(328, 37);
            this.txtTienVAT.TabIndex = 5;
            this.txtTienVAT.Text = "0";
            this.txtTienVAT.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(720, 103);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(93, 25);
            this.label7.TabIndex = 4;
            this.label7.Text = "Tiền VAT:";
            // 
            // txtTongTruocVAT
            // 
            this.txtTongTruocVAT.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTongTruocVAT.Location = new System.Drawing.Point(840, 42);
            this.txtTongTruocVAT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTongTruocVAT.Name = "txtTongTruocVAT";
            this.txtTongTruocVAT.ReadOnly = true;
            this.txtTongTruocVAT.Size = new System.Drawing.Size(328, 37);
            this.txtTongTruocVAT.TabIndex = 3;
            this.txtTongTruocVAT.Text = "0";
            this.txtTongTruocVAT.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(720, 49);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(151, 25);
            this.label6.TabIndex = 2;
            this.label6.Text = "Tổng trước VAT:";
            // 
            // txtSoBill
            // 
            this.txtSoBill.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSoBill.Location = new System.Drawing.Point(180, 42);
            this.txtSoBill.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSoBill.Name = "txtSoBill";
            this.txtSoBill.ReadOnly = true;
            this.txtSoBill.Size = new System.Drawing.Size(328, 37);
            this.txtSoBill.TabIndex = 1;
            this.txtSoBill.Text = "0";
            this.txtSoBill.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(30, 49);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 25);
            this.label5.TabIndex = 0;
            this.label5.Text = "Số bill:";
            // 
            // grpChiTiet
            // 
            this.grpChiTiet.Controls.Add(this.dgvChiTietBill);
            this.grpChiTiet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpChiTiet.Location = new System.Drawing.Point(18, 406);
            this.grpChiTiet.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpChiTiet.Size = new System.Drawing.Size(1764, 300);
            this.grpChiTiet.TabIndex = 3;
            this.grpChiTiet.TabStop = false;
            this.grpChiTiet.Text = "Chi tiết các bill đã ghi sổ";
            // 
            // dgvChiTietBill
            // 
            this.dgvChiTietBill.AllowUserToAddRows = false;
            this.dgvChiTietBill.AllowUserToDeleteRows = false;
            this.dgvChiTietBill.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTietBill.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiTietBill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTietBill.Location = new System.Drawing.Point(4, 29);
            this.dgvChiTietBill.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvChiTietBill.Name = "dgvChiTietBill";
            this.dgvChiTietBill.ReadOnly = true;
            this.dgvChiTietBill.RowHeadersWidth = 62;
            this.dgvChiTietBill.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiTietBill.Size = new System.Drawing.Size(1756, 266);
            this.dgvChiTietBill.TabIndex = 0;
            // 
            // grpThongKe
            // 
            this.grpThongKe.Controls.Add(this.dgvTheoPTTT);
            this.grpThongKe.Controls.Add(this.label11);
            this.grpThongKe.Controls.Add(this.dgvTheoLoaiBill);
            this.grpThongKe.Controls.Add(this.label10);
            this.grpThongKe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpThongKe.Location = new System.Drawing.Point(18, 715);
            this.grpThongKe.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpThongKe.Name = "grpThongKe";
            this.grpThongKe.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpThongKe.Size = new System.Drawing.Size(1764, 438);
            this.grpThongKe.TabIndex = 4;
            this.grpThongKe.TabStop = false;
            this.grpThongKe.Text = "Thống kê chi tiết hàng hóa";
            // 
            // dgvTheoPTTT
            // 
            this.dgvTheoPTTT.AllowUserToAddRows = false;
            this.dgvTheoPTTT.AllowUserToDeleteRows = false;
            this.dgvTheoPTTT.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTheoPTTT.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTheoPTTT.Location = new System.Drawing.Point(30, 74);
            this.dgvTheoPTTT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvTheoPTTT.Name = "dgvTheoPTTT";
            this.dgvTheoPTTT.ReadOnly = true;
            this.dgvTheoPTTT.RowHeadersWidth = 62;
            this.dgvTheoPTTT.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTheoPTTT.Size = new System.Drawing.Size(1710, 340);
            this.dgvTheoPTTT.TabIndex = 3;
            this.dgvTheoPTTT.Visible = false;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(24, 40);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(279, 25);
            this.label11.TabIndex = 2;
            this.label11.Text = "Chi tiết hàng hóa theo từng bill";
            this.label11.Visible = false;
            // 
            // dgvTheoLoaiBill
            // 
            this.dgvTheoLoaiBill.AllowUserToAddRows = false;
            this.dgvTheoLoaiBill.AllowUserToDeleteRows = false;
            this.dgvTheoLoaiBill.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTheoLoaiBill.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTheoLoaiBill.Location = new System.Drawing.Point(30, 74);
            this.dgvTheoLoaiBill.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvTheoLoaiBill.Name = "dgvTheoLoaiBill";
            this.dgvTheoLoaiBill.ReadOnly = true;
            this.dgvTheoLoaiBill.RowHeadersWidth = 62;
            this.dgvTheoLoaiBill.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTheoLoaiBill.Size = new System.Drawing.Size(1710, 340);
            this.dgvTheoLoaiBill.TabIndex = 1;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(24, 40);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(279, 25);
            this.label10.TabIndex = 0;
            this.label10.Text = "Chi tiết hàng hóa theo từng bill";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnLapPhieuThuCuoiCa);
            this.panel1.Controls.Add(this.btnIn);
            this.panel1.Controls.Add(this.btnXuatExcel);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 1153);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1782, 77);
            this.panel1.TabIndex = 5;
            // 
            // btnLapPhieuThuCuoiCa
            // 
            this.btnLapPhieuThuCuoiCa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnLapPhieuThuCuoiCa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLapPhieuThuCuoiCa.ForeColor = System.Drawing.Color.White;
            this.btnLapPhieuThuCuoiCa.Location = new System.Drawing.Point(422, 12);
            this.btnLapPhieuThuCuoiCa.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnLapPhieuThuCuoiCa.Name = "btnLapPhieuThuCuoiCa";
            this.btnLapPhieuThuCuoiCa.Size = new System.Drawing.Size(250, 54);
            this.btnLapPhieuThuCuoiCa.TabIndex = 2;
            this.btnLapPhieuThuCuoiCa.Text = "Lập Phiếu Thu Cuối Ca";
            this.btnLapPhieuThuCuoiCa.UseVisualStyleBackColor = false;
            this.btnLapPhieuThuCuoiCa.Click += new System.EventHandler(this.btnLapPhieuThuCuoiCa_Click);
            // 
            // btnIn
            // 
            this.btnIn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIn.Location = new System.Drawing.Point(220, 12);
            this.btnIn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(180, 54);
            this.btnIn.TabIndex = 1;
            this.btnIn.Text = "In báo cáo";
            this.btnIn.UseVisualStyleBackColor = true;
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            // 
            // btnXuatExcel
            // 
            this.btnXuatExcel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXuatExcel.Location = new System.Drawing.Point(18, 12);
            this.btnXuatExcel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new System.Drawing.Size(180, 54);
            this.btnXuatExcel.TabIndex = 0;
            this.btnXuatExcel.Text = "Xuất Excel";
            this.btnXuatExcel.UseVisualStyleBackColor = true;
            this.btnXuatExcel.Click += new System.EventHandler(this.btnXuatExcel_Click);
            // 
            // FrBaoCaoCuoiCa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1800, 900);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.grpThongKe);
            this.Controls.Add(this.grpChiTiet);
            this.Controls.Add(this.grpTongQuan);
            this.Controls.Add(this.grpTimKiem);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FrBaoCaoCuoiCa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo bán hàng cuối ca";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrBaoCaoCuoiCa_Load);
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            this.grpTongQuan.ResumeLayout(false);
            this.grpTongQuan.PerformLayout();
            this.grpChiTiet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietBill)).EndInit();
            this.grpThongKe.ResumeLayout(false);
            this.grpThongKe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoPTTT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoLoaiBill)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnXemBaoCao;
        private System.Windows.Forms.GroupBox grpTongQuan;
        private System.Windows.Forms.TextBox txtSoBill;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTongTruocVAT;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtTongDoanhThu;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtTienVAT;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox grpChiTiet;
        private System.Windows.Forms.DataGridView dgvChiTietBill;
        private System.Windows.Forms.GroupBox grpThongKe;
        private System.Windows.Forms.DataGridView dgvTheoLoaiBill;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DataGridView dgvTheoPTTT;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.TextBox txtTongSoLuong;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnLapPhieuThuCuoiCa;
    }
}
