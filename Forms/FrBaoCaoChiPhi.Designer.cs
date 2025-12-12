namespace THNNSALEAEON
{
    partial class FrBaoCaoChiPhi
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
            this.cboLoaiChiPhi = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnThongKeTheoThang = new System.Windows.Forms.Button();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grpChiPhi = new System.Windows.Forms.GroupBox();
            this.dgvChiPhi = new System.Windows.Forms.DataGridView();
            this.grpThongKe = new System.Windows.Forms.GroupBox();
            this.txtChiPhiQuanLy = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtChiPhiBanHang = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtGiaVon = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTongChiPhi = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.grpTimKiem.SuspendLayout();
            this.grpChiPhi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiPhi)).BeginInit();
            this.grpThongKe.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpTimKiem
            // 
            this.grpTimKiem.Controls.Add(this.cboLoaiChiPhi);
            this.grpTimKiem.Controls.Add(this.label5);
            this.grpTimKiem.Controls.Add(this.btnThongKeTheoThang);
            this.grpTimKiem.Controls.Add(this.btnTimKiem);
            this.grpTimKiem.Controls.Add(this.dtpDenNgay);
            this.grpTimKiem.Controls.Add(this.dtpTuNgay);
            this.grpTimKiem.Controls.Add(this.label2);
            this.grpTimKiem.Controls.Add(this.label1);
            this.grpTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpTimKiem.Location = new System.Drawing.Point(12, 60);
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Size = new System.Drawing.Size(1060, 110);
            this.grpTimKiem.TabIndex = 0;
            this.grpTimKiem.TabStop = false;
            this.grpTimKiem.Text = "Tìm kiếm";
            // 
            // cboLoaiChiPhi
            // 
            this.cboLoaiChiPhi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiChiPhi.FormattingEnabled = true;
            this.cboLoaiChiPhi.Location = new System.Drawing.Point(120, 65);
            this.cboLoaiChiPhi.Name = "cboLoaiChiPhi";
            this.cboLoaiChiPhi.Size = new System.Drawing.Size(250, 23);
            this.cboLoaiChiPhi.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 68);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 15);
            this.label5.TabIndex = 6;
            this.label5.Text = "Loại chi phí:";
            // 
            // btnThongKeTheoThang
            // 
            this.btnThongKeTheoThang.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnThongKeTheoThang.Location = new System.Drawing.Point(620, 30);
            this.btnThongKeTheoThang.Name = "btnThongKeTheoThang";
            this.btnThongKeTheoThang.Size = new System.Drawing.Size(180, 30);
            this.btnThongKeTheoThang.TabIndex = 5;
            this.btnThongKeTheoThang.Text = "Thống kê theo tháng";
            this.btnThongKeTheoThang.UseVisualStyleBackColor = true;
            this.btnThongKeTheoThang.Click += new System.EventHandler(this.btnThongKeTheoThang_Click);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTimKiem.Location = new System.Drawing.Point(500, 30);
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
            // grpChiPhi
            // 
            this.grpChiPhi.Controls.Add(this.dgvChiPhi);
            this.grpChiPhi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpChiPhi.Location = new System.Drawing.Point(12, 176);
            this.grpChiPhi.Name = "grpChiPhi";
            this.grpChiPhi.Size = new System.Drawing.Size(1060, 400);
            this.grpChiPhi.TabIndex = 1;
            this.grpChiPhi.TabStop = false;
            this.grpChiPhi.Text = "Chi tiết giá vốn hàng bán";
            // 
            // dgvChiPhi
            // 
            this.dgvChiPhi.AllowUserToAddRows = false;
            this.dgvChiPhi.AllowUserToDeleteRows = false;
            this.dgvChiPhi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiPhi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiPhi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiPhi.Location = new System.Drawing.Point(3, 19);
            this.dgvChiPhi.Name = "dgvChiPhi";
            this.dgvChiPhi.ReadOnly = true;
            this.dgvChiPhi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiPhi.Size = new System.Drawing.Size(1054, 378);
            this.dgvChiPhi.TabIndex = 0;
            // 
            // grpThongKe
            // 
            this.grpThongKe.Controls.Add(this.txtChiPhiQuanLy);
            this.grpThongKe.Controls.Add(this.label7);
            this.grpThongKe.Controls.Add(this.txtChiPhiBanHang);
            this.grpThongKe.Controls.Add(this.label6);
            this.grpThongKe.Controls.Add(this.txtGiaVon);
            this.grpThongKe.Controls.Add(this.label4);
            this.grpThongKe.Controls.Add(this.txtTongChiPhi);
            this.grpThongKe.Controls.Add(this.label3);
            this.grpThongKe.Controls.Add(this.lblSoLuong);
            this.grpThongKe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpThongKe.Location = new System.Drawing.Point(12, 582);
            this.grpThongKe.Name = "grpThongKe";
            this.grpThongKe.Size = new System.Drawing.Size(1060, 110);
            this.grpThongKe.TabIndex = 2;
            this.grpThongKe.TabStop = false;
            this.grpThongKe.Text = "Thống kê";
            // 
            // txtChiPhiQuanLy
            // 
            this.txtChiPhiQuanLy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtChiPhiQuanLy.Location = new System.Drawing.Point(840, 70);
            this.txtChiPhiQuanLy.Name = "txtChiPhiQuanLy";
            this.txtChiPhiQuanLy.ReadOnly = true;
            this.txtChiPhiQuanLy.Size = new System.Drawing.Size(160, 23);
            this.txtChiPhiQuanLy.TabIndex = 8;
            this.txtChiPhiQuanLy.Text = "0";
            this.txtChiPhiQuanLy.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(720, 73);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(86, 15);
            this.label7.TabIndex = 7;
            this.label7.Text = "Số sản phẩm:";
            // 
            // txtChiPhiBanHang
            // 
            this.txtChiPhiBanHang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtChiPhiBanHang.Location = new System.Drawing.Point(530, 70);
            this.txtChiPhiBanHang.Name = "txtChiPhiBanHang";
            this.txtChiPhiBanHang.ReadOnly = true;
            this.txtChiPhiBanHang.Size = new System.Drawing.Size(160, 23);
            this.txtChiPhiBanHang.TabIndex = 6;
            this.txtChiPhiBanHang.Text = "0";
            this.txtChiPhiBanHang.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(410, 73);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(92, 15);
            this.label6.TabIndex = 5;
            this.label6.Text = "Tổng SL bán:";
            // 
            // txtGiaVon
            // 
            this.txtGiaVon.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtGiaVon.Location = new System.Drawing.Point(200, 70);
            this.txtGiaVon.Name = "txtGiaVon";
            this.txtGiaVon.ReadOnly = true;
            this.txtGiaVon.Size = new System.Drawing.Size(160, 23);
            this.txtGiaVon.TabIndex = 4;
            this.txtGiaVon.Text = "0";
            this.txtGiaVon.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 73);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(111, 15);
            this.label4.TabIndex = 3;
            this.label4.Text = "Tổng giá vốn:";
            // 
            // txtTongChiPhi
            // 
            this.txtTongChiPhi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.txtTongChiPhi.ForeColor = System.Drawing.Color.FromArgb(0, 51, 102);
            this.txtTongChiPhi.Location = new System.Drawing.Point(800, 25);
            this.txtTongChiPhi.Name = "txtTongChiPhi";
            this.txtTongChiPhi.ReadOnly = true;
            this.txtTongChiPhi.Size = new System.Drawing.Size(200, 27);
            this.txtTongChiPhi.TabIndex = 2;
            this.txtTongChiPhi.Text = "0";
            this.txtTongChiPhi.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(670, 29);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(112, 19);
            this.label3.TabIndex = 1;
            this.label3.Text = "Tổng giá vốn:";
            // 
            // lblSoLuong
            // 
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSoLuong.Location = new System.Drawing.Point(20, 31);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new System.Drawing.Size(103, 15);
            this.lblSoLuong.TabIndex = 0;
            this.lblSoLuong.Text = "Tổng số: 0 sản phẩm";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnXuatExcel);
            this.panel1.Controls.Add(this.btnLamMoi);
            this.panel1.Location = new System.Drawing.Point(12, 698);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1060, 50);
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
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.Blue;
            this.label8.Location = new System.Drawing.Point(350, 15);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(360, 32);
            this.label8.TabIndex = 4;
            this.label8.Text = "BÁO CÁO GIÁ VỐN HÀNG BÁN";
            // 
            // FrBaoCaoChiPhi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 760);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.grpThongKe);
            this.Controls.Add(this.grpChiPhi);
            this.Controls.Add(this.grpTimKiem);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrBaoCaoChiPhi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo Giá Vốn Hàng Bán";
            this.Load += new System.EventHandler(this.FrBaoCaoChiPhi_Load);
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            this.grpChiPhi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiPhi)).EndInit();
            this.grpThongKe.ResumeLayout(false);
            this.grpThongKe.PerformLayout();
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
        private System.Windows.Forms.GroupBox grpChiPhi;
        private System.Windows.Forms.DataGridView dgvChiPhi;
        private System.Windows.Forms.GroupBox grpThongKe;
        private System.Windows.Forms.TextBox txtTongChiPhi;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnThongKeTheoThang;
        private System.Windows.Forms.ComboBox cboLoaiChiPhi;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtGiaVon;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtChiPhiBanHang;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtChiPhiQuanLy;
        private System.Windows.Forms.Label label7;
    }
}
