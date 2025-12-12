namespace THNNSALEAEON
{
    partial class FrSoCai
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.btnIn = new System.Windows.Forms.Button();
            this.btnXem = new System.Windows.Forms.Button();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.cboTaiKhoan = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.grpTongHop = new System.Windows.Forms.GroupBox();
            this.lblDuCuoiKy = new System.Windows.Forms.Label();
            this.txtDuCuoiKy = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtTongPSCo = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtTongPSNo = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.lblDuDauKy = new System.Windows.Forms.Label();
            this.txtDuDauKy = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvSoCai = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.grpFilter.SuspendLayout();
            this.grpTongHop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSoCai)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(117)))), ((int)(((byte)(214)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1400, 80);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(310, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "SỔ CÁI TÀI KHOẢN";
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.btnIn);
            this.grpFilter.Controls.Add(this.btnXem);
            this.grpFilter.Controls.Add(this.dtpDenNgay);
            this.grpFilter.Controls.Add(this.label4);
            this.grpFilter.Controls.Add(this.dtpTuNgay);
            this.grpFilter.Controls.Add(this.label3);
            this.grpFilter.Controls.Add(this.cboTaiKhoan);
            this.grpFilter.Controls.Add(this.label2);
            this.grpFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpFilter.Location = new System.Drawing.Point(20, 100);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(1360, 100);
            this.grpFilter.TabIndex = 1;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Bộ lọc";
            // 
            // btnIn
            // 
            this.btnIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(117)))), ((int)(((byte)(214)))));
            this.btnIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnIn.ForeColor = System.Drawing.Color.White;
            this.btnIn.Location = new System.Drawing.Point(1220, 35);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(120, 40);
            this.btnIn.TabIndex = 7;
            this.btnIn.Text = "In";
            this.btnIn.UseVisualStyleBackColor = false;
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            // 
            // btnXem
            // 
            this.btnXem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnXem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnXem.ForeColor = System.Drawing.Color.White;
            this.btnXem.Location = new System.Drawing.Point(1080, 35);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(120, 40);
            this.btnXem.TabIndex = 6;
            this.btnXem.Text = "Xem";
            this.btnXem.UseVisualStyleBackColor = false;
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(860, 43);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(180, 23);
            this.dtpDenNgay.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(780, 46);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 15);
            this.label4.TabIndex = 4;
            this.label4.Text = "Đến ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(570, 43);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(180, 23);
            this.dtpTuNgay.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(500, 46);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 15);
            this.label3.TabIndex = 2;
            this.label3.Text = "Từ ngày:";
            // 
            // cboTaiKhoan
            // 
            this.cboTaiKhoan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTaiKhoan.FormattingEnabled = true;
            this.cboTaiKhoan.Location = new System.Drawing.Point(130, 43);
            this.cboTaiKhoan.Name = "cboTaiKhoan";
            this.cboTaiKhoan.Size = new System.Drawing.Size(340, 23);
            this.cboTaiKhoan.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 15);
            this.label2.TabIndex = 0;
            this.label2.Text = "Tài khoản:";
            // 
            // grpTongHop
            // 
            this.grpTongHop.Controls.Add(this.lblDuCuoiKy);
            this.grpTongHop.Controls.Add(this.txtDuCuoiKy);
            this.grpTongHop.Controls.Add(this.label8);
            this.grpTongHop.Controls.Add(this.txtTongPSCo);
            this.grpTongHop.Controls.Add(this.label7);
            this.grpTongHop.Controls.Add(this.txtTongPSNo);
            this.grpTongHop.Controls.Add(this.label6);
            this.grpTongHop.Controls.Add(this.lblDuDauKy);
            this.grpTongHop.Controls.Add(this.txtDuDauKy);
            this.grpTongHop.Controls.Add(this.label5);
            this.grpTongHop.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpTongHop.Location = new System.Drawing.Point(20, 730);
            this.grpTongHop.Name = "grpTongHop";
            this.grpTongHop.Size = new System.Drawing.Size(1360, 100);
            this.grpTongHop.TabIndex = 3;
            this.grpTongHop.TabStop = false;
            this.grpTongHop.Text = "Tổng hợp";
            // 
            // lblDuCuoiKy
            // 
            this.lblDuCuoiKy.AutoSize = true;
            this.lblDuCuoiKy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblDuCuoiKy.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.lblDuCuoiKy.Location = new System.Drawing.Point(1260, 50);
            this.lblDuCuoiKy.Name = "lblDuCuoiKy";
            this.lblDuCuoiKy.Size = new System.Drawing.Size(59, 15);
            this.lblDuCuoiKy.TabIndex = 9;
            this.lblDuCuoiKy.Text = "(Dư Nợ)";
            // 
            // txtDuCuoiKy
            // 
            this.txtDuCuoiKy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.txtDuCuoiKy.Location = new System.Drawing.Point(1090, 45);
            this.txtDuCuoiKy.Name = "txtDuCuoiKy";
            this.txtDuCuoiKy.ReadOnly = true;
            this.txtDuCuoiKy.Size = new System.Drawing.Size(160, 23);
            this.txtDuCuoiKy.TabIndex = 8;
            this.txtDuCuoiKy.Text = "0";
            this.txtDuCuoiKy.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(990, 48);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(80, 15);
            this.label8.TabIndex = 7;
            this.label8.Text = "Dư cuối kỳ:";
            // 
            // txtTongPSCo
            // 
            this.txtTongPSCo.Location = new System.Drawing.Point(780, 45);
            this.txtTongPSCo.Name = "txtTongPSCo";
            this.txtTongPSCo.ReadOnly = true;
            this.txtTongPSCo.Size = new System.Drawing.Size(160, 23);
            this.txtTongPSCo.TabIndex = 6;
            this.txtTongPSCo.Text = "0";
            this.txtTongPSCo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(690, 48);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(77, 15);
            this.label7.TabIndex = 5;
            this.label7.Text = "Tổng PS Có:";
            // 
            // txtTongPSNo
            // 
            this.txtTongPSNo.Location = new System.Drawing.Point(500, 45);
            this.txtTongPSNo.Name = "txtTongPSNo";
            this.txtTongPSNo.ReadOnly = true;
            this.txtTongPSNo.Size = new System.Drawing.Size(160, 23);
            this.txtTongPSNo.TabIndex = 4;
            this.txtTongPSNo.Text = "0";
            this.txtTongPSNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(410, 48);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(75, 15);
            this.label6.TabIndex = 3;
            this.label6.Text = "Tổng PS Nợ:";
            // 
            // lblDuDauKy
            // 
            this.lblDuDauKy.AutoSize = true;
            this.lblDuDauKy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblDuDauKy.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.lblDuDauKy.Location = new System.Drawing.Point(290, 50);
            this.lblDuDauKy.Name = "lblDuDauKy";
            this.lblDuDauKy.Size = new System.Drawing.Size(59, 15);
            this.lblDuDauKy.TabIndex = 2;
            this.lblDuDauKy.Text = "(Dư Nợ)";
            // 
            // txtDuDauKy
            // 
            this.txtDuDauKy.Location = new System.Drawing.Point(130, 45);
            this.txtDuDauKy.Name = "txtDuDauKy";
            this.txtDuDauKy.ReadOnly = true;
            this.txtDuDauKy.Size = new System.Drawing.Size(150, 23);
            this.txtDuDauKy.TabIndex = 1;
            this.txtDuDauKy.Text = "0";
            this.txtDuDauKy.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(30, 48);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(73, 15);
            this.label5.TabIndex = 0;
            this.label5.Text = "Dư đầu kỳ:";
            // 
            // dgvSoCai
            // 
            this.dgvSoCai.AllowUserToAddRows = false;
            this.dgvSoCai.AllowUserToDeleteRows = false;
            this.dgvSoCai.BackgroundColor = System.Drawing.Color.White;
            this.dgvSoCai.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSoCai.Location = new System.Drawing.Point(20, 220);
            this.dgvSoCai.Name = "dgvSoCai";
            this.dgvSoCai.ReadOnly = true;
            this.dgvSoCai.RowHeadersWidth = 51;
            this.dgvSoCai.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSoCai.Size = new System.Drawing.Size(1360, 490);
            this.dgvSoCai.TabIndex = 2;
            // 
            // FrSoCai
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1400, 850);
            this.Controls.Add(this.grpTongHop);
            this.Controls.Add(this.dgvSoCai);
            this.Controls.Add(this.grpFilter);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrSoCai";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sổ Cái Tài Khoản";
            this.Load += new System.EventHandler(this.FrSoCai_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.grpTongHop.ResumeLayout(false);
            this.grpTongHop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSoCai)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpFilter;
        private System.Windows.Forms.ComboBox cboTaiKhoan;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.DataGridView dgvSoCai;
        private System.Windows.Forms.GroupBox grpTongHop;
        private System.Windows.Forms.TextBox txtDuDauKy;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblDuDauKy;
        private System.Windows.Forms.TextBox txtTongPSNo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtTongPSCo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtDuCuoiKy;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblDuCuoiKy;
    }
}
