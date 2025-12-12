using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    public partial class FrTaiKhoanChiTiet : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;

        public FrTaiKhoanChiTiet()
        {
            InitializeComponent();
            LoadComboBoxes();
            LoadData();
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Load TK C1
                    string query1 = "SELECT MATKC1, TENTKC1 FROM TAIKHOANC1 ORDER BY MATKC1";
                    SqlDataAdapter adapter1 = new SqlDataAdapter(query1, conn);
                    DataTable dt1 = new DataTable();
                    adapter1.Fill(dt1);
                    cboMaTKC1.DataSource = dt1;
                    cboMaTKC1.DisplayMember = "TENTKC1";
                    cboMaTKC1.ValueMember = "MATKC1";
                    cboMaTKC1.SelectedIndex = -1;

                    // Load TK C2
                    string query2 = "SELECT MATKC2, TENTKC2 FROM TAIKHOANC2 ORDER BY MATKC2";
                    SqlDataAdapter adapter2 = new SqlDataAdapter(query2, conn);
                    DataTable dt2 = new DataTable();
                    adapter2.Fill(dt2);
                    cboMaTKC2.DataSource = dt2;
                    cboMaTKC2.DisplayMember = "TENTKC2";
                    cboMaTKC2.ValueMember = "MATKC2";
                    cboMaTKC2.SelectedIndex = -1;

                    // Load Nhân viên
                    string query3 = "SELECT MANV, TENNV FROM NHANVIEN_ ORDER BY MANV";
                    SqlDataAdapter adapter3 = new SqlDataAdapter(query3, conn);
                    DataTable dt3 = new DataTable();
                    adapter3.Fill(dt3);
                    DataRow emptyRow3 = dt3.NewRow();
                    emptyRow3["MANV"] = DBNull.Value;
                    emptyRow3["TENNV"] = "";
                    dt3.Rows.InsertAt(emptyRow3, 0);
                    cboMaNV.DataSource = dt3;
                    cboMaNV.DisplayMember = "TENNV";
                    cboMaNV.ValueMember = "MANV";
                    cboMaNV.SelectedIndex = 0;

                    // Load Khách hàng
                    string query4 = "SELECT MAKH, TENKH FROM KHACHHANG ORDER BY MAKH";
                    SqlDataAdapter adapter4 = new SqlDataAdapter(query4, conn);
                    DataTable dt4 = new DataTable();
                    adapter4.Fill(dt4);
                    DataRow emptyRow4 = dt4.NewRow();
                    emptyRow4["MAKH"] = DBNull.Value;
                    emptyRow4["TENKH"] = "";
                    dt4.Rows.InsertAt(emptyRow4, 0);
                    cboMaKH.DataSource = dt4;
                    cboMaKH.DisplayMember = "TENKH";
                    cboMaKH.ValueMember = "MAKH";
                    cboMaKH.SelectedIndex = 0;

                    // Load NCC
                    string query5 = "SELECT MANCC, TENNCC FROM NCC ORDER BY MANCC";
                    SqlDataAdapter adapter5 = new SqlDataAdapter(query5, conn);
                    DataTable dt5 = new DataTable();
                    adapter5.Fill(dt5);
                    DataRow emptyRow5 = dt5.NewRow();
                    emptyRow5["MANCC"] = DBNull.Value;
                    emptyRow5["TENNCC"] = "";
                    dt5.Rows.InsertAt(emptyRow5, 0);
                    cboMaNCC.DataSource = dt5;
                    cboMaNCC.DisplayMember = "TENNCC";
                    cboMaNCC.ValueMember = "MANCC";
                    cboMaNCC.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT CT.MATKCT, CT.MANV, NV.TENNV, CT.MATKC1, C1.TENTKC1, 
                                   CT.MAKH, KH.TENKH, CT.MANCC, NC.TENNCC, CT.MATKC2, C2.TENTKC2, CT.TENTKCT
                                   FROM TAIKHOANCT CT
                                   LEFT JOIN NHANVIEN_ NV ON CT.MANV = NV.MANV
                                   LEFT JOIN TAIKHOANC1 C1 ON CT.MATKC1 = C1.MATKC1
                                   LEFT JOIN KHACHHANG KH ON CT.MAKH = KH.MAKH
                                   LEFT JOIN NCC NC ON CT.MANCC = NC.MANCC
                                   LEFT JOIN TAIKHOANC2 C2 ON CT.MATKC2 = C2.MATKC2
                                   ORDER BY CT.MATKCT";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;

                    // Đặt tên cột
                    dataGridView1.Columns["MATKCT"].HeaderText = "Mã TKCT";
                    dataGridView1.Columns["MANV"].HeaderText = "Mã NV";
                    dataGridView1.Columns["TENNV"].HeaderText = "Tên NV";
                    dataGridView1.Columns["MATKC1"].HeaderText = "Mã TK C1";
                    dataGridView1.Columns["TENTKC1"].HeaderText = "Tên TK C1";
                    dataGridView1.Columns["MAKH"].HeaderText = "Mã KH";
                    dataGridView1.Columns["TENKH"].HeaderText = "Tên KH";
                    dataGridView1.Columns["MANCC"].HeaderText = "Mã NCC";
                    dataGridView1.Columns["TENNCC"].HeaderText = "Tên NCC";
                    dataGridView1.Columns["MATKC2"].HeaderText = "Mã TK C2";
                    dataGridView1.Columns["TENTKC2"].HeaderText = "Tên TK C2";
                    dataGridView1.Columns["TENTKCT"].HeaderText = "Tên TKCT";

                    // Tự động điều chỉnh độ rộng cột
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtMaTKCT.Clear();
            txtTenTKCT.Clear();
            cboMaNV.SelectedIndex = 0;
            cboMaTKC1.SelectedIndex = -1;
            cboMaKH.SelectedIndex = 0;
            cboMaNCC.SelectedIndex = 0;
            cboMaTKC2.SelectedIndex = -1;
            txtMaTKCT.Enabled = true;
            txtMaTKCT.Focus();
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaTKCT.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã TKCT!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaTKCT.Focus();
                return;
            }

            if (cboMaTKC1.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn Mã TK C1!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMaTKC1.Focus();
                return;
            }

            if (cboMaTKC2.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn Mã TK C2!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMaTKC2.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenTKCT.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên TKCT!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenTKCT.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Kiểm tra trùng mã
                    string checkQuery = "SELECT COUNT(*) FROM TAIKHOANCT WHERE MATKCT = @MATKCT";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@MATKCT", txtMaTKCT.Text.Trim());
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Mã TKCT đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMaTKCT.Focus();
                        return;
                    }

                    // Thêm mới
                    string insertQuery = @"INSERT INTO TAIKHOANCT (MATKCT, MANV, MATKC1, MAKH, MANCC, MATKC2, TENTKCT) 
                                         VALUES (@MATKCT, @MANV, @MATKC1, @MAKH, @MANCC, @MATKC2, @TENTKCT)";
                    SqlCommand cmd = new SqlCommand(insertQuery, conn);
                    cmd.Parameters.AddWithValue("@MATKCT", txtMaTKCT.Text.Trim());
                    cmd.Parameters.AddWithValue("@MANV", cboMaNV.SelectedValue == DBNull.Value ? (object)DBNull.Value : cboMaNV.SelectedValue);
                    cmd.Parameters.AddWithValue("@MATKC1", cboMaTKC1.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@MAKH", cboMaKH.SelectedValue == DBNull.Value ? (object)DBNull.Value : cboMaKH.SelectedValue);
                    cmd.Parameters.AddWithValue("@MANCC", cboMaNCC.SelectedValue == DBNull.Value ? (object)DBNull.Value : cboMaNCC.SelectedValue);
                    cmd.Parameters.AddWithValue("@MATKC2", cboMaTKC2.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@TENTKCT", txtTenTKCT.Text.Trim());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm tài khoản chi tiết thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearInputs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaTKCT.Text))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboMaTKC1.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn Mã TK C1!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMaTKC1.Focus();
                return;
            }

            if (cboMaTKC2.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn Mã TK C2!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMaTKC2.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenTKCT.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên TKCT!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenTKCT.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string updateQuery = @"UPDATE TAIKHOANCT SET MANV = @MANV, MATKC1 = @MATKC1, MAKH = @MAKH, 
                                         MANCC = @MANCC, MATKC2 = @MATKC2, TENTKCT = @TENTKCT 
                                         WHERE MATKCT = @MATKCT";
                    SqlCommand cmd = new SqlCommand(updateQuery, conn);
                    cmd.Parameters.AddWithValue("@MATKCT", txtMaTKCT.Text.Trim());
                    cmd.Parameters.AddWithValue("@MANV", cboMaNV.SelectedValue == DBNull.Value ? (object)DBNull.Value : cboMaNV.SelectedValue);
                    cmd.Parameters.AddWithValue("@MATKC1", cboMaTKC1.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@MAKH", cboMaKH.SelectedValue == DBNull.Value ? (object)DBNull.Value : cboMaKH.SelectedValue);
                    cmd.Parameters.AddWithValue("@MANCC", cboMaNCC.SelectedValue == DBNull.Value ? (object)DBNull.Value : cboMaNCC.SelectedValue);
                    cmd.Parameters.AddWithValue("@MATKC2", cboMaTKC2.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@TENTKCT", txtTenTKCT.Text.Trim());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật tài khoản chi tiết thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearInputs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaTKCT.Text))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản chi tiết này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string deleteQuery = "DELETE FROM TAIKHOANCT WHERE MATKCT = @MATKCT";
                        SqlCommand cmd = new SqlCommand(deleteQuery, conn);
                        cmd.Parameters.AddWithValue("@MATKCT", txtMaTKCT.Text.Trim());

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Xóa tài khoản chi tiết thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                        ClearInputs();
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 547) // Foreign key constraint error
                    {
                        MessageBox.Show("Không thể xóa vì tài khoản chi tiết này đang được sử dụng trong dữ liệu khác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("Lỗi khi xóa dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearInputs();
            LoadData();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtMaTKCT.Text = row.Cells["MATKCT"].Value?.ToString() ?? "";
                cboMaNV.SelectedValue = row.Cells["MANV"].Value == DBNull.Value ? DBNull.Value : row.Cells["MANV"].Value;
                cboMaTKC1.SelectedValue = row.Cells["MATKC1"].Value?.ToString() ?? "";
                cboMaKH.SelectedValue = row.Cells["MAKH"].Value == DBNull.Value ? DBNull.Value : row.Cells["MAKH"].Value;
                cboMaNCC.SelectedValue = row.Cells["MANCC"].Value == DBNull.Value ? DBNull.Value : row.Cells["MANCC"].Value;
                cboMaTKC2.SelectedValue = row.Cells["MATKC2"].Value?.ToString() ?? "";
                txtTenTKCT.Text = row.Cells["TENTKCT"].Value?.ToString() ?? "";
                txtMaTKCT.Enabled = false;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
        }
    }
}
