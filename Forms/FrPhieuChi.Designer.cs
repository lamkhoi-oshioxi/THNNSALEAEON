namespace THNNSALEAEON
{
    partial class FrPhieuChi
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpTimKiem = new System.Windows.Forms.GroupBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.txtMaBill = new System.Windows.Forms.TextBox();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.cboTKCo = new System.Windows.Forms.ComboBox();
            this.cboTKNo = new System.Windows.Forms.ComboBox();
            this.txtNoiDung = new System.Windows.Forms.TextBox();
            this.txtSoTien = new System.Windows.Forms.TextBox();
            this.txtKhachHang = new System.Windows.Forms.TextBox();
            this.dtpNgay = new System.Windows.Forms.DateTimePicker();
            this.txtMaPC = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.grpTaiKhoanCT = new System.Windows.Forms.GroupBox();
            this.txtTenTKCT = new System.Windows.Forms.TextBox();
            this.cboMaTKC2 = new System.Windows.Forms.ComboBox();
            this.cboNhaCungCap = new System.Windows.Forms.ComboBox();
            this.cboKhachHangTKCT = new System.Windows.Forms.ComboBox();
            this.cboMaTKC1 = new System.Windows.Forms.ComboBox();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.txtMaTKCT = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.grpDSBill = new System.Windows.Forms.GroupBox();
            this.dgvBills = new System.Windows.Forms.DataGridView();
            this.grpDSPhieuChi = new System.Windows.Forms.GroupBox();
            this.dgvPhieuChi = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnIn = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnGhiSo = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.grpTimKiem.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            this.grpDSBill.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBills)).BeginInit();
            this.grpDSPhieuChi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuChi)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpTimKiem
            // 
            this.grpTimKiem.Controls.Add(this.btnTimKiem);
            this.grpTimKiem.Controls.Add(this.txtMaBill);
            this.grpTimKiem.Controls.Add(this.dtpDenNgay);
            this.grpTimKiem.Controls.Add(this.dtpTuNgay);
            this.grpTimKiem.Controls.Add(this.label2);
            this.grpTimKiem.Controls.Add(this.label1);
            this.grpTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpTimKiem.Location = new System.Drawing.Point(12, 50);
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Size = new System.Drawing.Size(1160, 80);
            this.grpTimKiem.TabIndex = 0;
            this.grpTimKiem.TabStop = false;
            this.grpTimKiem.Text = "Tìm kiếm Bill";
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTimKiem.Location = new System.Drawing.Point(1000, 25);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(140, 40);
            this.btnTimKiem.TabIndex = 7;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // txtMaBill
            // 
            this.txtMaBill.Location = new System.Drawing.Point(520, 35);
            this.txtMaBill.Name = "txtMaBill";
            this.txtMaBill.Size = new System.Drawing.Size(180, 21);
            this.txtMaBill.TabIndex = 5;
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(300, 35);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(120, 21);
            this.dtpDenNgay.TabIndex = 4;
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(90, 35);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(120, 21);
            this.dtpTuNgay.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(440, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "Mã Bill:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Từ ngày - ";
            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.cboTKCo);
            this.grpThongTin.Controls.Add(this.cboTKNo);
            this.grpThongTin.Controls.Add(this.txtNoiDung);
            this.grpThongTin.Controls.Add(this.txtSoTien);
            this.grpThongTin.Controls.Add(this.txtKhachHang);
            this.grpThongTin.Controls.Add(this.dtpNgay);
            this.grpThongTin.Controls.Add(this.txtMaPC);
            this.grpThongTin.Controls.Add(this.label9);
            this.grpThongTin.Controls.Add(this.label8);
            this.grpThongTin.Controls.Add(this.label7);
            this.grpThongTin.Controls.Add(this.label6);
            this.grpThongTin.Controls.Add(this.label5);
            this.grpThongTin.Controls.Add(this.label4);
            this.grpThongTin.Controls.Add(this.label3);
            this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpThongTin.Location = new System.Drawing.Point(12, 350);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(1160, 150);
            this.grpThongTin.TabIndex = 1;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin Phiếu Chi";
            // 
            // grpTaiKhoanCT
            // 
            this.grpTaiKhoanCT.Controls.Add(this.txtTenTKCT);
            this.grpTaiKhoanCT.Controls.Add(this.cboMaTKC2);
            this.grpTaiKhoanCT.Controls.Add(this.cboNhaCungCap);
            this.grpTaiKhoanCT.Controls.Add(this.cboKhachHangTKCT);
            this.grpTaiKhoanCT.Controls.Add(this.cboMaTKC1);
            this.grpTaiKhoanCT.Controls.Add(this.cboNhanVien);
            this.grpTaiKhoanCT.Controls.Add(this.txtMaTKCT);
            this.grpTaiKhoanCT.Controls.Add(this.label16);
            this.grpTaiKhoanCT.Controls.Add(this.label15);
            this.grpTaiKhoanCT.Controls.Add(this.label14);
            this.grpTaiKhoanCT.Controls.Add(this.label13);
            this.grpTaiKhoanCT.Controls.Add(this.label12);
            this.grpTaiKhoanCT.Controls.Add(this.label10);
            this.grpTaiKhoanCT.Controls.Add(this.label17);
            this.grpTaiKhoanCT.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpTaiKhoanCT.Location = new System.Drawing.Point(12, 510);
            this.grpTaiKhoanCT.Name = "grpTaiKhoanCT";
            this.grpTaiKhoanCT.Size = new System.Drawing.Size(1160, 120);
            this.grpTaiKhoanCT.TabIndex = 6;
            this.grpTaiKhoanCT.TabStop = false;
            this.grpTaiKhoanCT.Text = "Thông tin Tài khoản chi tiết";
            // 
            // txtTenTKCT
            // 
            this.txtTenTKCT.Location = new System.Drawing.Point(720, 80);
            this.txtTenTKCT.Name = "txtTenTKCT";
            this.txtTenTKCT.Size = new System.Drawing.Size(400, 23);
            this.txtTenTKCT.TabIndex = 13;
            // 
            // cboMaTKC2
            // 
            this.cboMaTKC2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMaTKC2.FormattingEnabled = true;
            this.cboMaTKC2.Location = new System.Drawing.Point(720, 50);
            this.cboMaTKC2.Name = "cboMaTKC2";
            this.cboMaTKC2.Size = new System.Drawing.Size(200, 23);
            this.cboMaTKC2.TabIndex = 12;
            // 
            // cboNhaCungCap
            // 
            this.cboNhaCungCap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhaCungCap.FormattingEnabled = true;
            this.cboNhaCungCap.Location = new System.Drawing.Point(400, 80);
            this.cboNhaCungCap.Name = "cboNhaCungCap";
            this.cboNhaCungCap.Size = new System.Drawing.Size(200, 23);
            this.cboNhaCungCap.TabIndex = 11;
            // 
            // cboKhachHangTKCT
            // 
            this.cboKhachHangTKCT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhachHangTKCT.FormattingEnabled = true;
            this.cboKhachHangTKCT.Location = new System.Drawing.Point(400, 50);
            this.cboKhachHangTKCT.Name = "cboKhachHangTKCT";
            this.cboKhachHangTKCT.Size = new System.Drawing.Size(200, 23);
            this.cboKhachHangTKCT.TabIndex = 10;
            // 
            // cboMaTKC1
            // 
            this.cboMaTKC1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMaTKC1.FormattingEnabled = true;
            this.cboMaTKC1.Location = new System.Drawing.Point(120, 80);
            this.cboMaTKC1.Name = "cboMaTKC1";
            this.cboMaTKC1.Size = new System.Drawing.Size(200, 23);
            this.cboMaTKC1.TabIndex = 9;
            // 
            // cboNhanVien
            // 
            this.cboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVien.FormattingEnabled = true;
            this.cboNhanVien.Location = new System.Drawing.Point(120, 50);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Size = new System.Drawing.Size(200, 23);
            this.cboNhanVien.TabIndex = 8;
            // 
            // txtMaTKCT
            // 
            this.txtMaTKCT.Location = new System.Drawing.Point(120, 20);
            this.txtMaTKCT.Name = "txtMaTKCT";
            this.txtMaTKCT.ReadOnly = true;
            this.txtMaTKCT.Size = new System.Drawing.Size(200, 23);
            this.txtMaTKCT.TabIndex = 7;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(640, 83);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(70, 15);
            this.label16.TabIndex = 6;
            this.label16.Text = "Tên TKCT:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(640, 53);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(62, 15);
            this.label15.TabIndex = 5;
            this.label15.Text = "Mã TK C2:";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(320, 83);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(74, 15);
            this.label14.TabIndex = 4;
            this.label14.Text = "Nhà cung cấp:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(320, 53);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(74, 15);
            this.label13.TabIndex = 3;
            this.label13.Text = "Khách hàng:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(20, 83);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(62, 15);
            this.label12.TabIndex = 2;
            this.label12.Text = "Mã TK C1:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(20, 53);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(70, 15);
            this.label10.TabIndex = 1;
            this.label10.Text = "Nhân viên:";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(20, 23);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(70, 15);
            this.label17.TabIndex = 0;
            this.label17.Text = "Mã TKCT:";
            // 
            // cboTKCo
            // 
            this.cboTKCo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTKCo.FormattingEnabled = true;
            this.cboTKCo.Location = new System.Drawing.Point(720, 85);
            this.cboTKCo.Name = "cboTKCo";
            this.cboTKCo.Size = new System.Drawing.Size(200, 23);
            this.cboTKCo.TabIndex = 15;
            // 
            // cboTKNo
            // 
            this.cboTKNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTKNo.FormattingEnabled = true;
            this.cboTKNo.Location = new System.Drawing.Point(720, 52);
            this.cboTKNo.Name = "cboTKNo";
            this.cboTKNo.Size = new System.Drawing.Size(200, 23);
            this.cboTKNo.TabIndex = 14;
            // 
            // txtNoiDung
            // 
            this.txtNoiDung.Location = new System.Drawing.Point(120, 115);
            this.txtNoiDung.Name = "txtNoiDung";
            this.txtNoiDung.Size = new System.Drawing.Size(500, 21);
            this.txtNoiDung.TabIndex = 13;
            // 
            // txtSoTien
            // 
            this.txtSoTien.Location = new System.Drawing.Point(400, 85);
            this.txtSoTien.Name = "txtSoTien";
            this.txtSoTien.Size = new System.Drawing.Size(200, 21);
            this.txtSoTien.TabIndex = 12;
            this.txtSoTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtSoTien.Enter += new System.EventHandler(this.txtSoTien_Enter);
            this.txtSoTien.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSoTien_KeyPress);
            this.txtSoTien.Leave += new System.EventHandler(this.txtSoTien_Leave);
            // 
            // txtKhachHang
            // 
            this.txtKhachHang.Location = new System.Drawing.Point(400, 52);
            this.txtKhachHang.Name = "txtKhachHang";
            this.txtKhachHang.ReadOnly = true;
            this.txtKhachHang.Size = new System.Drawing.Size(200, 21);
            this.txtKhachHang.TabIndex = 11;
            // 
            // dtpNgay
            // 
            this.dtpNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgay.Location = new System.Drawing.Point(120, 55);
            this.dtpNgay.Name = "dtpNgay";
            this.dtpNgay.Size = new System.Drawing.Size(150, 21);
            this.dtpNgay.TabIndex = 10;
            // 
            // txtMaPC
            // 
            this.txtMaPC.Location = new System.Drawing.Point(120, 25);
            this.txtMaPC.Name = "txtMaPC";
            this.txtMaPC.ReadOnly = true;
            this.txtMaPC.Size = new System.Drawing.Size(150, 21);
            this.txtMaPC.TabIndex = 9;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(640, 88);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(48, 15);
            this.label9.TabIndex = 6;
            this.label9.Text = "TK Có:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(640, 55);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(48, 15);
            this.label8.TabIndex = 5;
            this.label8.Text = "TK Nợ:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(20, 118);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(63, 15);
            this.label7.TabIndex = 4;
            this.label7.Text = "Diễn giải:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(300, 88);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(52, 15);
            this.label6.TabIndex = 3;
            this.label6.Text = "Số tiền:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(300, 55);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 15);
            this.label5.TabIndex = 2;
            this.label5.Text = "Khách hàng:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 58);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 15);
            this.label4.TabIndex = 1;
            this.label4.Text = "Ngày chi:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 28);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 15);
            this.label3.TabIndex = 0;
            this.label3.Text = "Mã phiếu chi:";
            // 
            // grpDSBill
            // 
            this.grpDSBill.Controls.Add(this.dgvBills);
            this.grpDSBill.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpDSBill.Location = new System.Drawing.Point(12, 140);
            this.grpDSBill.Name = "grpDSBill";
            this.grpDSBill.Size = new System.Drawing.Size(1160, 200);
            this.grpDSBill.TabIndex = 2;
            this.grpDSBill.TabStop = false;
            this.grpDSBill.Text = "Danh sách Bill";
            // 
            // dgvBills
            // 
            this.dgvBills.AllowUserToAddRows = false;
            this.dgvBills.AllowUserToDeleteRows = false;
            this.dgvBills.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBills.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBills.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBills.Location = new System.Drawing.Point(3, 17);
            this.dgvBills.Name = "dgvBills";
            this.dgvBills.ReadOnly = true;
            this.dgvBills.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBills.Size = new System.Drawing.Size(1154, 180);
            this.dgvBills.TabIndex = 0;
            this.dgvBills.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBills_CellClick);
            // 
            // grpDSPhieuChi
            // 
            this.grpDSPhieuChi.Controls.Add(this.dgvPhieuChi);
            this.grpDSPhieuChi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpDSPhieuChi.Location = new System.Drawing.Point(12, 640);
            this.grpDSPhieuChi.Name = "grpDSPhieuChi";
            this.grpDSPhieuChi.Size = new System.Drawing.Size(1160, 180);
            this.grpDSPhieuChi.TabIndex = 3;
            this.grpDSPhieuChi.TabStop = false;
            this.grpDSPhieuChi.Text = "Danh sách Phiếu Chi";
            // 
            // dgvPhieuChi
            // 
            this.dgvPhieuChi.AllowUserToAddRows = false;
            this.dgvPhieuChi.AllowUserToDeleteRows = false;
            this.dgvPhieuChi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPhieuChi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPhieuChi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPhieuChi.Location = new System.Drawing.Point(3, 17);
            this.dgvPhieuChi.Name = "dgvPhieuChi";
            this.dgvPhieuChi.ReadOnly = true;
            this.dgvPhieuChi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPhieuChi.Size = new System.Drawing.Size(1154, 160);
            this.dgvPhieuChi.TabIndex = 0;
            this.dgvPhieuChi.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPhieuChi_CellClick);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnIn);
            this.panel1.Controls.Add(this.btnHuy);
            this.panel1.Controls.Add(this.btnGhiSo);
            this.panel1.Controls.Add(this.btnXoa);
            this.panel1.Controls.Add(this.btnSua);
            this.panel1.Controls.Add(this.btnLuu);
            this.panel1.Controls.Add(this.btnThem);
            this.panel1.Location = new System.Drawing.Point(12, 830);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1160, 60);
            this.panel1.TabIndex = 4;
            // 
            // btnIn
            // 
            this.btnIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnIn.Location = new System.Drawing.Point(1000, 10);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(140, 40);
            this.btnIn.TabIndex = 6;
            this.btnIn.Text = "In phiếu";
            this.btnIn.UseVisualStyleBackColor = true;
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnHuy.Location = new System.Drawing.Point(840, 10);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(140, 40);
            this.btnHuy.TabIndex = 5;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnGhiSo
            // 
            this.btnGhiSo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGhiSo.Location = new System.Drawing.Point(680, 10);
            this.btnGhiSo.Name = "btnGhiSo";
            this.btnGhiSo.Size = new System.Drawing.Size(140, 40);
            this.btnGhiSo.TabIndex = 4;
            this.btnGhiSo.Text = "Ghi sổ";
            this.btnGhiSo.UseVisualStyleBackColor = true;
            this.btnGhiSo.Click += new System.EventHandler(this.btnGhiSo_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnXoa.Location = new System.Drawing.Point(520, 10);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(140, 40);
            this.btnXoa.TabIndex = 3;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSua.Location = new System.Drawing.Point(360, 10);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(140, 40);
            this.btnSua.TabIndex = 2;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLuu.Location = new System.Drawing.Point(200, 10);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(140, 40);
            this.btnLuu.TabIndex = 1;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnThem
            // 
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnThem.Location = new System.Drawing.Point(40, 10);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(140, 40);
            this.btnThem.TabIndex = 0;
            this.btnThem.Text = "Thêm mới";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.Blue;
            this.label11.Location = new System.Drawing.Point(400, 10);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(380, 26);
            this.label11.TabIndex = 5;
            this.label11.Text = "PHIẾU CHI";
            // 
            // FrPhieuChi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 901);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.grpDSPhieuChi);
            this.Controls.Add(this.grpTaiKhoanCT);
            this.Controls.Add(this.grpDSBill);
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.grpTimKiem);
            this.Name = "FrPhieuChi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Phiếu Chi";
            this.Load += new System.EventHandler(this.FrPhieuChi_Load);
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.grpDSBill.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBills)).EndInit();
            this.grpTaiKhoanCT.ResumeLayout(false);
            this.grpTaiKhoanCT.PerformLayout();
            this.grpDSPhieuChi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuChi)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.GroupBox grpDSBill;
        private System.Windows.Forms.GroupBox grpDSPhieuChi;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.TextBox txtMaBill;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboTKCo;
        private System.Windows.Forms.ComboBox cboTKNo;
        private System.Windows.Forms.TextBox txtNoiDung;
        private System.Windows.Forms.TextBox txtSoTien;
        private System.Windows.Forms.TextBox txtKhachHang;
        private System.Windows.Forms.DateTimePicker dtpNgay;
        private System.Windows.Forms.TextBox txtMaPC;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvBills;
        private System.Windows.Forms.DataGridView dgvPhieuChi;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnGhiSo;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.GroupBox grpTaiKhoanCT;
        private System.Windows.Forms.TextBox txtTenTKCT;
        private System.Windows.Forms.ComboBox cboMaTKC2;
        private System.Windows.Forms.ComboBox cboNhaCungCap;
        private System.Windows.Forms.ComboBox cboKhachHangTKCT;
        private System.Windows.Forms.ComboBox cboMaTKC1;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.TextBox txtMaTKCT;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label17;
    }
}
