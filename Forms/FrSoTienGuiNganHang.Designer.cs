namespace THNNSALEAEON
{
    partial class FrSoTienGuiNganHang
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

        private void InitializeComponent()
        {
            this.grpTimKiem = new System.Windows.Forms.GroupBox();
            this.btnIn = new System.Windows.Forms.Button();
            this.btnXem = new System.Windows.Forms.Button();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.grpSoDu = new System.Windows.Forms.GroupBox();
            this.txtSoDuCuoiKy = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtTongChi = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTongThu = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtSoDuDauKy = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.grpChiTiet = new System.Windows.Forms.GroupBox();
            this.dgvSoTienGui = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.btnDong = new System.Windows.Forms.Button();
            this.grpTimKiem.SuspendLayout();
            this.grpSoDu.SuspendLayout();
            this.grpChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSoTienGui)).BeginInit();
            this.SuspendLayout();
            // 
            // grpTimKiem
            // 
            this.grpTimKiem.Controls.Add(this.btnIn);
            this.grpTimKiem.Controls.Add(this.btnXem);
            this.grpTimKiem.Controls.Add(this.dtpDenNgay);
            this.grpTimKiem.Controls.Add(this.label2);
            this.grpTimKiem.Controls.Add(this.dtpTuNgay);
            this.grpTimKiem.Controls.Add(this.label3);
            this.grpTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpTimKiem.Location = new System.Drawing.Point(12, 50);
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Size = new System.Drawing.Size(1240, 70);
            this.grpTimKiem.TabIndex = 0;
            this.grpTimKiem.TabStop = false;
            this.grpTimKiem.Text = "Lọc dữ liệu";
            // 
            // btnIn
            // 
            this.btnIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnIn.Location = new System.Drawing.Point(870, 23);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(100, 30);
            this.btnIn.TabIndex = 5;
            this.btnIn.Text = "In Sổ";
            this.btnIn.UseVisualStyleBackColor = true;
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            // 
            // btnXem
            // 
            this.btnXem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnXem.Location = new System.Drawing.Point(750, 23);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(100, 30);
            this.btnXem.TabIndex = 4;
            this.btnXem.Text = "Xem";
            this.btnXem.UseVisualStyleBackColor = true;
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(500, 28);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(200, 21);
            this.dtpDenNgay.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(420, 31);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Đến ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(120, 28);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(200, 21);
            this.dtpTuNgay.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 31);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 15);
            this.label3.TabIndex = 0;
            this.label3.Text = "Từ ngày:";
            // 
            // grpSoDu
            // 
            this.grpSoDu.Controls.Add(this.txtSoDuCuoiKy);
            this.grpSoDu.Controls.Add(this.label6);
            this.grpSoDu.Controls.Add(this.txtTongChi);
            this.grpSoDu.Controls.Add(this.label5);
            this.grpSoDu.Controls.Add(this.txtTongThu);
            this.grpSoDu.Controls.Add(this.label4);
            this.grpSoDu.Controls.Add(this.txtSoDuDauKy);
            this.grpSoDu.Controls.Add(this.label7);
            this.grpSoDu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpSoDu.Location = new System.Drawing.Point(12, 645);
            this.grpSoDu.Name = "grpSoDu";
            this.grpSoDu.Size = new System.Drawing.Size(1240, 70);
            this.grpSoDu.TabIndex = 2;
            this.grpSoDu.TabStop = false;
            this.grpSoDu.Text = "Tổng hợp";
            // 
            // txtSoDuCuoiKy
            // 
            this.txtSoDuCuoiKy.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.txtSoDuCuoiKy.ForeColor = System.Drawing.Color.Blue;
            this.txtSoDuCuoiKy.Location = new System.Drawing.Point(1020, 28);
            this.txtSoDuCuoiKy.Name = "txtSoDuCuoiKy";
            this.txtSoDuCuoiKy.ReadOnly = true;
            this.txtSoDuCuoiKy.Size = new System.Drawing.Size(200, 23);
            this.txtSoDuCuoiKy.TabIndex = 7;
            this.txtSoDuCuoiKy.Text = "0";
            this.txtSoDuCuoiKy.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(920, 31);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(91, 15);
            this.label6.TabIndex = 6;
            this.label6.Text = "Số dư cuối kỳ:";
            // 
            // txtTongChi
            // 
            this.txtTongChi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTongChi.Location = new System.Drawing.Point(700, 28);
            this.txtTongChi.Name = "txtTongChi";
            this.txtTongChi.ReadOnly = true;
            this.txtTongChi.Size = new System.Drawing.Size(180, 23);
            this.txtTongChi.TabIndex = 5;
            this.txtTongChi.Text = "0";
            this.txtTongChi.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(620, 31);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 15);
            this.label5.TabIndex = 4;
            this.label5.Text = "Tổng có:";
            // 
            // txtTongThu
            // 
            this.txtTongThu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTongThu.Location = new System.Drawing.Point(410, 28);
            this.txtTongThu.Name = "txtTongThu";
            this.txtTongThu.ReadOnly = true;
            this.txtTongThu.Size = new System.Drawing.Size(180, 23);
            this.txtTongThu.TabIndex = 3;
            this.txtTongThu.Text = "0";
            this.txtTongThu.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(330, 31);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(74, 15);
            this.label4.TabIndex = 2;
            this.label4.Text = "Tổng nợ:";
            // 
            // txtSoDuDauKy
            // 
            this.txtSoDuDauKy.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSoDuDauKy.Location = new System.Drawing.Point(120, 28);
            this.txtSoDuDauKy.Name = "txtSoDuDauKy";
            this.txtSoDuDauKy.ReadOnly = true;
            this.txtSoDuDauKy.Size = new System.Drawing.Size(180, 23);
            this.txtSoDuDauKy.TabIndex = 1;
            this.txtSoDuDauKy.Text = "0";
            this.txtSoDuDauKy.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(20, 31);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(91, 15);
            this.label7.TabIndex = 0;
            this.label7.Text = "Số dư đầu kỳ:";
            // 
            // grpChiTiet
            // 
            this.grpChiTiet.Controls.Add(this.dgvSoTienGui);
            this.grpChiTiet.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpChiTiet.Location = new System.Drawing.Point(12, 126);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Size = new System.Drawing.Size(1240, 513);
            this.grpChiTiet.TabIndex = 1;
            this.grpChiTiet.TabStop = false;
            this.grpChiTiet.Text = "Chi tiết sổ tiền gửi";
            // 
            // dgvSoTienGui
            // 
            this.dgvSoTienGui.AllowUserToAddRows = false;
            this.dgvSoTienGui.AllowUserToDeleteRows = false;
            this.dgvSoTienGui.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSoTienGui.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSoTienGui.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSoTienGui.Location = new System.Drawing.Point(3, 17);
            this.dgvSoTienGui.Name = "dgvSoTienGui";
            this.dgvSoTienGui.ReadOnly = true;
            this.dgvSoTienGui.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSoTienGui.Size = new System.Drawing.Size(1234, 493);
            this.dgvSoTienGui.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(400, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(467, 26);
            this.label1.TabIndex = 3;
            this.label1.Text = "SỔ TIỀN GỬI NGÂN HÀNG (TK 112)";
            // 
            // btnDong
            // 
            this.btnDong.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDong.Location = new System.Drawing.Point(1152, 721);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(100, 35);
            this.btnDong.TabIndex = 4;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // FrSoTienGuiNganHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 761);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.grpChiTiet);
            this.Controls.Add(this.grpSoDu);
            this.Controls.Add(this.grpTimKiem);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrSoTienGuiNganHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sổ Tiền Gửi Ngân Hàng";
            this.Load += new System.EventHandler(this.FrSoTienGuiNganHang_Load);
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            this.grpSoDu.ResumeLayout(false);
            this.grpSoDu.PerformLayout();
            this.grpChiTiet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSoTienGui)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox grpSoDu;
        private System.Windows.Forms.TextBox txtSoDuDauKy;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox grpChiTiet;
        private System.Windows.Forms.DataGridView dgvSoTienGui;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.TextBox txtTongThu;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTongChi;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtSoDuCuoiKy;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnDong;
    }
}
