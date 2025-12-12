namespace THNNSALEAEON
{
    partial class FrBaoCaoDoanhThu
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
            this.cboHangHoa = new System.Windows.Forms.ComboBox();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.cboKhachHang = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnThongKeTheoThang = new System.Windows.Forms.Button();
            this.btnThongKeTheoHangHoa = new System.Windows.Forms.Button();
            this.btnThongKeTheoNhanVien = new System.Windows.Forms.Button();
            this.btnThongKeTheoKhachHang = new System.Windows.Forms.Button();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grpDoanhThu = new System.Windows.Forms.GroupBox();
            this.dgvDoanhThu = new System.Windows.Forms.DataGridView();
            this.grpThongKe = new System.Windows.Forms.GroupBox();
            this.txtTongDoanhThu = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.grpChart = new System.Windows.Forms.GroupBox();
            this.chartDoanhThu = new System.Windows.Forms.Panel(); // Placeholder - thay bằng Chart control khi có reference
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.grpTimKiem.SuspendLayout();
            this.grpDoanhThu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).BeginInit();
            this.grpThongKe.SuspendLayout();
            this.grpChart.SuspendLayout();
            // ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).BeginInit(); // Uncomment khi có Chart control
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpTimKiem
            // 
            this.grpTimKiem.Controls.Add(this.cboHangHoa);
            this.grpTimKiem.Controls.Add(this.cboNhanVien);
            this.grpTimKiem.Controls.Add(this.cboKhachHang);
            this.grpTimKiem.Controls.Add(this.label7);
            this.grpTimKiem.Controls.Add(this.label6);
            this.grpTimKiem.Controls.Add(this.label5);
            this.grpTimKiem.Controls.Add(this.btnThongKeTheoThang);
            this.grpTimKiem.Controls.Add(this.btnThongKeTheoHangHoa);
            this.grpTimKiem.Controls.Add(this.btnThongKeTheoNhanVien);
            this.grpTimKiem.Controls.Add(this.btnThongKeTheoKhachHang);
            this.grpTimKiem.Controls.Add(this.btnTimKiem);
            this.grpTimKiem.Controls.Add(this.dtpDenNgay);
            this.grpTimKiem.Controls.Add(this.dtpTuNgay);
            this.grpTimKiem.Controls.Add(this.label2);
            this.grpTimKiem.Controls.Add(this.label1);
            this.grpTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpTimKiem.Location = new System.Drawing.Point(12, 60);
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Size = new System.Drawing.Size(1160, 140);
            this.grpTimKiem.TabIndex = 0;
            this.grpTimKiem.TabStop = false;
            this.grpTimKiem.Text = "Tìm kiếm và Lọc";
            // 
            // cboHangHoa
            // 
            this.cboHangHoa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHangHoa.FormattingEnabled = true;
            this.cboHangHoa.Location = new System.Drawing.Point(720, 35);
            this.cboHangHoa.Name = "cboHangHoa";
            this.cboHangHoa.Size = new System.Drawing.Size(200, 23);
            this.cboHangHoa.TabIndex = 14;
            // 
            // cboNhanVien
            // 
            this.cboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVien.FormattingEnabled = true;
            this.cboNhanVien.Location = new System.Drawing.Point(720, 65);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Size = new System.Drawing.Size(200, 23);
            this.cboNhanVien.TabIndex = 13;
            // 
            // cboKhachHang
            // 
            this.cboKhachHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhachHang.FormattingEnabled = true;
            this.cboKhachHang.Location = new System.Drawing.Point(720, 95);
            this.cboKhachHang.Name = "cboKhachHang";
            this.cboKhachHang.Size = new System.Drawing.Size(200, 23);
            this.cboKhachHang.TabIndex = 12;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(640, 98);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(74, 15);
            this.label7.TabIndex = 11;
            this.label7.Text = "Khách hàng:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(640, 68);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(70, 15);
            this.label6.TabIndex = 10;
            this.label6.Text = "Nhân viên:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(640, 38);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 15);
            this.label5.TabIndex = 9;
            this.label5.Text = "Hàng hóa:";
            // 
            // btnThongKeTheoThang
            // 
            this.btnThongKeTheoThang.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnThongKeTheoThang.Location = new System.Drawing.Point(480, 95);
            this.btnThongKeTheoThang.Name = "btnThongKeTheoThang";
            this.btnThongKeTheoThang.Size = new System.Drawing.Size(140, 30);
            this.btnThongKeTheoThang.TabIndex = 8;
            this.btnThongKeTheoThang.Text = "Thống kê theo tháng";
            this.btnThongKeTheoThang.UseVisualStyleBackColor = true;
            this.btnThongKeTheoThang.Click += new System.EventHandler(this.btnThongKeTheoThang_Click);
            // 
            // btnThongKeTheoHangHoa
            // 
            this.btnThongKeTheoHangHoa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnThongKeTheoHangHoa.Location = new System.Drawing.Point(330, 95);
            this.btnThongKeTheoHangHoa.Name = "btnThongKeTheoHangHoa";
            this.btnThongKeTheoHangHoa.Size = new System.Drawing.Size(140, 30);
            this.btnThongKeTheoHangHoa.TabIndex = 7;
            this.btnThongKeTheoHangHoa.Text = "Thống kê theo hàng hóa";
            this.btnThongKeTheoHangHoa.UseVisualStyleBackColor = true;
            this.btnThongKeTheoHangHoa.Click += new System.EventHandler(this.btnThongKeTheoHangHoa_Click);
            // 
            // btnThongKeTheoNhanVien
            // 
            this.btnThongKeTheoNhanVien.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnThongKeTheoNhanVien.Location = new System.Drawing.Point(180, 95);
            this.btnThongKeTheoNhanVien.Name = "btnThongKeTheoNhanVien";
            this.btnThongKeTheoNhanVien.Size = new System.Drawing.Size(140, 30);
            this.btnThongKeTheoNhanVien.TabIndex = 6;
            this.btnThongKeTheoNhanVien.Text = "Thống kê theo nhân viên";
            this.btnThongKeTheoNhanVien.UseVisualStyleBackColor = true;
            this.btnThongKeTheoNhanVien.Click += new System.EventHandler(this.btnThongKeTheoNhanVien_Click);
            // 
            // btnThongKeTheoKhachHang
            // 
            this.btnThongKeTheoKhachHang.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnThongKeTheoKhachHang.Location = new System.Drawing.Point(30, 95);
            this.btnThongKeTheoKhachHang.Name = "btnThongKeTheoKhachHang";
            this.btnThongKeTheoKhachHang.Size = new System.Drawing.Size(140, 30);
            this.btnThongKeTheoKhachHang.TabIndex = 5;
            this.btnThongKeTheoKhachHang.Text = "Thống kê theo khách hàng";
            this.btnThongKeTheoKhachHang.UseVisualStyleBackColor = true;
            this.btnThongKeTheoKhachHang.Click += new System.EventHandler(this.btnThongKeTheoKhachHang_Click);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTimKiem.Location = new System.Drawing.Point(500, 35);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(100, 30);
            this.btnTimKiem.TabIndex = 4;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(330, 35);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(150, 23);
            this.dtpDenNgay.TabIndex = 3;
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(90, 35);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(150, 23);
            this.dtpTuNgay.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(260, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "Đến ngày:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Từ ngày:";
            // 
            // grpDoanhThu
            // 
            this.grpDoanhThu.Controls.Add(this.dgvDoanhThu);
            this.grpDoanhThu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpDoanhThu.Location = new System.Drawing.Point(12, 206);
            this.grpDoanhThu.Name = "grpDoanhThu";
            this.grpDoanhThu.Size = new System.Drawing.Size(1160, 350);
            this.grpDoanhThu.TabIndex = 1;
            this.grpDoanhThu.TabStop = false;
            this.grpDoanhThu.Text = "Chi tiết doanh thu";
            // 
            // dgvDoanhThu
            // 
            this.dgvDoanhThu.AllowUserToAddRows = false;
            this.dgvDoanhThu.AllowUserToDeleteRows = false;
            this.dgvDoanhThu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDoanhThu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDoanhThu.Location = new System.Drawing.Point(3, 19);
            this.dgvDoanhThu.Name = "dgvDoanhThu";
            this.dgvDoanhThu.ReadOnly = true;
            this.dgvDoanhThu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDoanhThu.Size = new System.Drawing.Size(1154, 328);
            this.dgvDoanhThu.TabIndex = 0;
            // 
            // grpThongKe
            // 
            this.grpThongKe.Controls.Add(this.txtTongDoanhThu);
            this.grpThongKe.Controls.Add(this.label3);
            this.grpThongKe.Controls.Add(this.lblSoLuong);
            this.grpThongKe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpThongKe.Location = new System.Drawing.Point(12, 562);
            this.grpThongKe.Name = "grpThongKe";
            this.grpThongKe.Size = new System.Drawing.Size(1160, 70);
            this.grpThongKe.TabIndex = 2;
            this.grpThongKe.TabStop = false;
            this.grpThongKe.Text = "Thống kê";
            // 
            // txtTongDoanhThu
            // 
            this.txtTongDoanhThu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.txtTongDoanhThu.ForeColor = System.Drawing.Color.FromArgb(0, 51, 102);
            this.txtTongDoanhThu.Location = new System.Drawing.Point(800, 25);
            this.txtTongDoanhThu.Name = "txtTongDoanhThu";
            this.txtTongDoanhThu.ReadOnly = true;
            this.txtTongDoanhThu.Size = new System.Drawing.Size(200, 27);
            this.txtTongDoanhThu.TabIndex = 2;
            this.txtTongDoanhThu.Text = "0";
            this.txtTongDoanhThu.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(650, 29);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(136, 19);
            this.label3.TabIndex = 1;
            this.label3.Text = "Tổng doanh thu:";
            // 
            // lblSoLuong
            // 
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSoLuong.Location = new System.Drawing.Point(20, 31);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new System.Drawing.Size(103, 15);
            this.lblSoLuong.TabIndex = 0;
            this.lblSoLuong.Text = "Tổng số: 0 dòng";
            // 
            // grpChart
            // 
            this.grpChart.Controls.Add(this.chartDoanhThu);
            this.grpChart.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpChart.Location = new System.Drawing.Point(12, 638);
            this.grpChart.Name = "grpChart";
            this.grpChart.Size = new System.Drawing.Size(1160, 300);
            this.grpChart.TabIndex = 5;
            this.grpChart.TabStop = false;
            this.grpChart.Text = "Biểu đồ doanh thu";
            // 
            // chartDoanhThu
            // 
            this.chartDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartDoanhThu.Location = new System.Drawing.Point(3, 19);
            this.chartDoanhThu.Name = "chartDoanhThu";
            this.chartDoanhThu.Size = new System.Drawing.Size(1154, 278);
            this.chartDoanhThu.TabIndex = 0;
            // this.chartDoanhThu.Text = "chart1"; // Uncomment khi có Chart control
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnXuatExcel);
            this.panel1.Controls.Add(this.btnLamMoi);
            this.panel1.Location = new System.Drawing.Point(12, 944);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1160, 50);
            this.panel1.TabIndex = 3;
            // 
            // btnXuatExcel
            // 
            this.btnXuatExcel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnXuatExcel.Location = new System.Drawing.Point(120, 10);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new System.Drawing.Size(120, 30);
            this.btnXuatExcel.TabIndex = 1;
            this.btnXuatExcel.Text = "Xuất Excel";
            this.btnXuatExcel.UseVisualStyleBackColor = true;
            this.btnXuatExcel.Click += new System.EventHandler(this.btnXuatExcel_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLamMoi.Location = new System.Drawing.Point(0, 10);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(100, 30);
            this.btnLamMoi.TabIndex = 0;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Blue;
            this.label4.Location = new System.Drawing.Point(380, 15);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(320, 32);
            this.label4.TabIndex = 4;
            this.label4.Text = "BÁO CÁO DOANH THU";
            // 
            // FrBaoCaoDoanhThu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 1006);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.grpChart);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.grpThongKe);
            this.Controls.Add(this.grpDoanhThu);
            this.Controls.Add(this.grpTimKiem);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrBaoCaoDoanhThu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo Doanh Thu";
            this.Load += new System.EventHandler(this.FrBaoCaoDoanhThu_Load);
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            this.grpDoanhThu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).EndInit();
            this.grpThongKe.ResumeLayout(false);
            this.grpThongKe.PerformLayout();
            this.grpChart.ResumeLayout(false);
            // ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).EndInit(); // Uncomment khi có Chart control
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.GroupBox grpDoanhThu;
        private System.Windows.Forms.DataGridView dgvDoanhThu;
        private System.Windows.Forms.GroupBox grpThongKe;
        private System.Windows.Forms.TextBox txtTongDoanhThu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnThongKeTheoThang;
        private System.Windows.Forms.ComboBox cboKhachHang;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.ComboBox cboHangHoa;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnThongKeTheoKhachHang;
        private System.Windows.Forms.Button btnThongKeTheoNhanVien;
        private System.Windows.Forms.Button btnThongKeTheoHangHoa;
        private System.Windows.Forms.GroupBox grpChart;
        private System.Windows.Forms.Panel chartDoanhThu; // Placeholder - thay bằng Chart control khi có reference System.Windows.Forms.DataVisualization
    }
}
