namespace THNNSALEAEON
{
    partial class FrBaoCaoNhapXuatTon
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.grpTimKiem = new System.Windows.Forms.GroupBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.grpBaoCao = new System.Windows.Forms.GroupBox();
            this.dgvBaoCao = new System.Windows.Forms.DataGridView();
            this.grpTongHop = new System.Windows.Forms.GroupBox();
            this.txtTongTonCuoiKyTien = new System.Windows.Forms.TextBox();
            this.txtTongTonCuoiKySL = new System.Windows.Forms.TextBox();
            this.txtTongXuatTien = new System.Windows.Forms.TextBox();
            this.txtTongXuatSL = new System.Windows.Forms.TextBox();
            this.txtTongNhapTien = new System.Windows.Forms.TextBox();
            this.txtTongNhapSL = new System.Windows.Forms.TextBox();
            this.txtTongTonDauKyTien = new System.Windows.Forms.TextBox();
            this.txtTongTonDauKySL = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnDong = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.grpTimKiem.SuspendLayout();
            this.grpBaoCao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCao)).BeginInit();
            this.grpTongHop.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(117)))), ((int)(((byte)(214)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(2100, 123);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(30, 31);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(595, 54);
            this.label1.TabIndex = 0;
            this.label1.Text = "BÁO CÁO NHẬP - XUẤT - TỒN";
            // 
            // grpTimKiem
            // 
            this.grpTimKiem.Controls.Add(this.btnTimKiem);
            this.grpTimKiem.Controls.Add(this.dtpDenNgay);
            this.grpTimKiem.Controls.Add(this.dtpTuNgay);
            this.grpTimKiem.Controls.Add(this.label2);
            this.grpTimKiem.Controls.Add(this.label3);
            this.grpTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpTimKiem.Location = new System.Drawing.Point(30, 154);
            this.grpTimKiem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpTimKiem.Size = new System.Drawing.Size(2040, 123);
            this.grpTimKiem.TabIndex = 1;
            this.grpTimKiem.TabStop = false;
            this.grpTimKiem.Text = "Kỳ báo cáo";
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnTimKiem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.Location = new System.Drawing.Point(750, 46);
            this.btnTimKiem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(180, 54);
            this.btnTimKiem.TabIndex = 3;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(480, 54);
            this.dtpDenNgay.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(223, 31);
            this.dtpDenNgay.TabIndex = 2;
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(150, 54);
            this.dtpTuNgay.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(223, 31);
            this.dtpTuNgay.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(390, 58);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Đến ngày:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(45, 58);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 25);
            this.label3.TabIndex = 0;
            this.label3.Text = "Từ ngày:";
            // 
            // grpBaoCao
            // 
            this.grpBaoCao.Controls.Add(this.dgvBaoCao);
            this.grpBaoCao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpBaoCao.Location = new System.Drawing.Point(30, 292);
            this.grpBaoCao.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpBaoCao.Name = "grpBaoCao";
            this.grpBaoCao.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpBaoCao.Size = new System.Drawing.Size(2040, 615);
            this.grpBaoCao.TabIndex = 2;
            this.grpBaoCao.TabStop = false;
            this.grpBaoCao.Text = "Chi tiết báo cáo";
            // 
            // dgvBaoCao
            // 
            this.dgvBaoCao.AllowUserToAddRows = false;
            this.dgvBaoCao.AllowUserToDeleteRows = false;
            this.dgvBaoCao.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBaoCao.BackgroundColor = System.Drawing.Color.White;
            this.dgvBaoCao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBaoCao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBaoCao.Location = new System.Drawing.Point(4, 29);
            this.dgvBaoCao.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvBaoCao.Name = "dgvBaoCao";
            this.dgvBaoCao.ReadOnly = true;
            this.dgvBaoCao.RowHeadersWidth = 51;
            this.dgvBaoCao.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBaoCao.Size = new System.Drawing.Size(2032, 581);
            this.dgvBaoCao.TabIndex = 0;
            // 
            // grpTongHop
            // 
            this.grpTongHop.Controls.Add(this.txtTongTonCuoiKyTien);
            this.grpTongHop.Controls.Add(this.txtTongTonCuoiKySL);
            this.grpTongHop.Controls.Add(this.txtTongXuatTien);
            this.grpTongHop.Controls.Add(this.txtTongXuatSL);
            this.grpTongHop.Controls.Add(this.txtTongNhapTien);
            this.grpTongHop.Controls.Add(this.txtTongNhapSL);
            this.grpTongHop.Controls.Add(this.txtTongTonDauKyTien);
            this.grpTongHop.Controls.Add(this.txtTongTonDauKySL);
            this.grpTongHop.Controls.Add(this.label11);
            this.grpTongHop.Controls.Add(this.label10);
            this.grpTongHop.Controls.Add(this.label9);
            this.grpTongHop.Controls.Add(this.label8);
            this.grpTongHop.Controls.Add(this.label7);
            this.grpTongHop.Controls.Add(this.label6);
            this.grpTongHop.Controls.Add(this.label5);
            this.grpTongHop.Controls.Add(this.label4);
            this.grpTongHop.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpTongHop.Location = new System.Drawing.Point(30, 923);
            this.grpTongHop.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpTongHop.Name = "grpTongHop";
            this.grpTongHop.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpTongHop.Size = new System.Drawing.Size(2040, 231);
            this.grpTongHop.TabIndex = 3;
            this.grpTongHop.TabStop = false;
            this.grpTongHop.Text = "Tổng hợp";
            // 
            // txtTongTonCuoiKyTien
            // 
            this.txtTongTonCuoiKyTien.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.txtTongTonCuoiKyTien.Location = new System.Drawing.Point(1800, 154);
            this.txtTongTonCuoiKyTien.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTongTonCuoiKyTien.Name = "txtTongTonCuoiKyTien";
            this.txtTongTonCuoiKyTien.ReadOnly = true;
            this.txtTongTonCuoiKyTien.Size = new System.Drawing.Size(223, 31);
            this.txtTongTonCuoiKyTien.TabIndex = 15;
            this.txtTongTonCuoiKyTien.Text = "0";
            this.txtTongTonCuoiKyTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtTongTonCuoiKySL
            // 
            this.txtTongTonCuoiKySL.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.txtTongTonCuoiKySL.Location = new System.Drawing.Point(1560, 154);
            this.txtTongTonCuoiKySL.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTongTonCuoiKySL.Name = "txtTongTonCuoiKySL";
            this.txtTongTonCuoiKySL.ReadOnly = true;
            this.txtTongTonCuoiKySL.Size = new System.Drawing.Size(223, 31);
            this.txtTongTonCuoiKySL.TabIndex = 14;
            this.txtTongTonCuoiKySL.Text = "0";
            this.txtTongTonCuoiKySL.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtTongXuatTien
            // 
            this.txtTongXuatTien.Location = new System.Drawing.Point(1800, 108);
            this.txtTongXuatTien.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTongXuatTien.Name = "txtTongXuatTien";
            this.txtTongXuatTien.ReadOnly = true;
            this.txtTongXuatTien.Size = new System.Drawing.Size(223, 31);
            this.txtTongXuatTien.TabIndex = 13;
            this.txtTongXuatTien.Text = "0";
            this.txtTongXuatTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtTongXuatSL
            // 
            this.txtTongXuatSL.Location = new System.Drawing.Point(1560, 108);
            this.txtTongXuatSL.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTongXuatSL.Name = "txtTongXuatSL";
            this.txtTongXuatSL.ReadOnly = true;
            this.txtTongXuatSL.Size = new System.Drawing.Size(223, 31);
            this.txtTongXuatSL.TabIndex = 12;
            this.txtTongXuatSL.Text = "0";
            this.txtTongXuatSL.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtTongNhapTien
            // 
            this.txtTongNhapTien.Location = new System.Drawing.Point(1800, 62);
            this.txtTongNhapTien.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTongNhapTien.Name = "txtTongNhapTien";
            this.txtTongNhapTien.ReadOnly = true;
            this.txtTongNhapTien.Size = new System.Drawing.Size(223, 31);
            this.txtTongNhapTien.TabIndex = 11;
            this.txtTongNhapTien.Text = "0";
            this.txtTongNhapTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtTongNhapSL
            // 
            this.txtTongNhapSL.Location = new System.Drawing.Point(1560, 62);
            this.txtTongNhapSL.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTongNhapSL.Name = "txtTongNhapSL";
            this.txtTongNhapSL.ReadOnly = true;
            this.txtTongNhapSL.Size = new System.Drawing.Size(223, 31);
            this.txtTongNhapSL.TabIndex = 10;
            this.txtTongNhapSL.Text = "0";
            this.txtTongNhapSL.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtTongTonDauKyTien
            // 
            this.txtTongTonDauKyTien.Location = new System.Drawing.Point(1800, 15);
            this.txtTongTonDauKyTien.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTongTonDauKyTien.Name = "txtTongTonDauKyTien";
            this.txtTongTonDauKyTien.ReadOnly = true;
            this.txtTongTonDauKyTien.Size = new System.Drawing.Size(223, 31);
            this.txtTongTonDauKyTien.TabIndex = 9;
            this.txtTongTonDauKyTien.Text = "0";
            this.txtTongTonDauKyTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtTongTonDauKySL
            // 
            this.txtTongTonDauKySL.Location = new System.Drawing.Point(1560, 15);
            this.txtTongTonDauKySL.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTongTonDauKySL.Name = "txtTongTonDauKySL";
            this.txtTongTonDauKySL.ReadOnly = true;
            this.txtTongTonDauKySL.Size = new System.Drawing.Size(223, 31);
            this.txtTongTonDauKySL.TabIndex = 8;
            this.txtTongTonDauKySL.Text = "0";
            this.txtTongTonDauKySL.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label11.Location = new System.Drawing.Point(45, 158);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(161, 25);
            this.label11.TabIndex = 7;
            this.label11.Text = "Tổng tồn cuối kỳ:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(45, 112);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(167, 25);
            this.label10.TabIndex = 6;
            this.label10.Text = "Tổng xuất trong kỳ:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(45, 66);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(174, 25);
            this.label9.TabIndex = 5;
            this.label9.Text = "Tổng nhập trong kỳ:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(45, 20);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(147, 25);
            this.label8.TabIndex = 4;
            this.label8.Text = "Tổng tồn đầu kỳ:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(1350, 158);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(54, 25);
            this.label7.TabIndex = 3;
            this.label7.Text = "(Tiền)";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(1350, 112);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(54, 25);
            this.label6.TabIndex = 2;
            this.label6.Text = "(Tiền)";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(1350, 66);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 25);
            this.label5.TabIndex = 1;
            this.label5.Text = "(Tiền)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(1350, 20);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 25);
            this.label4.TabIndex = 0;
            this.label4.Text = "(Tiền)";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnDong);
            this.panel2.Location = new System.Drawing.Point(30, 1169);
            this.panel2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(2040, 77);
            this.panel2.TabIndex = 4;
            // 
            // btnDong
            // 
            this.btnDong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(117)))), ((int)(((byte)(214)))));
            this.btnDong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDong.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDong.ForeColor = System.Drawing.Color.White;
            this.btnDong.Location = new System.Drawing.Point(12, 18);
            this.btnDong.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(180, 54);
            this.btnDong.TabIndex = 1;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = false;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // FrBaoCaoNhapXuatTon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(2100, 1262);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.grpTongHop);
            this.Controls.Add(this.grpBaoCao);
            this.Controls.Add(this.grpTimKiem);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.Name = "FrBaoCaoNhapXuatTon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo Nhập - Xuất - Tồn";
            this.Load += new System.EventHandler(this.FrBaoCaoNhapXuatTon_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            this.grpBaoCao.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCao)).EndInit();
            this.grpTongHop.ResumeLayout(false);
            this.grpTongHop.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox grpBaoCao;
        private System.Windows.Forms.DataGridView dgvBaoCao;
        private System.Windows.Forms.GroupBox grpTongHop;
        private System.Windows.Forms.TextBox txtTongTonDauKySL;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTongTonDauKyTien;
        private System.Windows.Forms.TextBox txtTongNhapSL;
        private System.Windows.Forms.TextBox txtTongNhapTien;
        private System.Windows.Forms.TextBox txtTongXuatSL;
        private System.Windows.Forms.TextBox txtTongXuatTien;
        private System.Windows.Forms.TextBox txtTongTonCuoiKySL;
        private System.Windows.Forms.TextBox txtTongTonCuoiKyTien;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnDong;
    }
}

