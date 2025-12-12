using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    public partial class FrTaiKhoanC2 : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;

        public FrTaiKhoanC2()
        {
            InitializeComponent();
            LoadComboBox();
            LoadData();
        }

        private void LoadComboBox()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT MATKC1, TENTKC1 FROM TAIKHOANC1 ORDER BY MATKC1";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cboMaTKC1.DataSource = dt;
                    cboMaTKC1.DisplayMember = "TENTKC1";
                    cboMaTKC1.ValueMember = "MATKC1";
                    cboMaTKC1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách TK C1: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT C2.MATKC2, C2.MATKC1, C1.TENTKC1, C2.TENTKC2 
                                   FROM TAIKHOANC2 C2
                                   LEFT JOIN TAIKHOANC1 C1 ON C2.MATKC1 = C1.MATKC1
                                   ORDER BY C2.MATKC2";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;

                    // Đặt tên cột
                    dataGridView1.Columns["MATKC2"].HeaderText = "Mã TK C2";
                    dataGridView1.Columns["MATKC1"].HeaderText = "Mã TK C1";
                    dataGridView1.Columns["TENTKC1"].HeaderText = "Tên TK C1";
                    dataGridView1.Columns["TENTKC2"].HeaderText = "Tên TK C2";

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
            txtMaTKC2.Clear();
            txtTenTKC2.Clear();
            cboMaTKC1.SelectedIndex = -1;
            txtMaTKC2.Enabled = true;
            txtMaTKC2.Focus();
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaTKC2.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã TK C2!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaTKC2.Focus();
                return;
            }

            if (cboMaTKC1.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn Mã TK C1!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMaTKC1.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenTKC2.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên TK C2!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenTKC2.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Kiểm tra trùng mã
                    string checkQuery = "SELECT COUNT(*) FROM TAIKHOANC2 WHERE MATKC2 = @MATKC2";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@MATKC2", txtMaTKC2.Text.Trim());
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Mã TK C2 đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMaTKC2.Focus();
                        return;
                    }

                    // Thêm mới
                    string insertQuery = "INSERT INTO TAIKHOANC2 (MATKC2, MATKC1, TENTKC2) VALUES (@MATKC2, @MATKC1, @TENTKC2)";
                    SqlCommand cmd = new SqlCommand(insertQuery, conn);
                    cmd.Parameters.AddWithValue("@MATKC2", txtMaTKC2.Text.Trim());
                    cmd.Parameters.AddWithValue("@MATKC1", cboMaTKC1.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@TENTKC2", txtTenTKC2.Text.Trim());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm tài khoản C2 thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (string.IsNullOrWhiteSpace(txtMaTKC2.Text))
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

            if (string.IsNullOrWhiteSpace(txtTenTKC2.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên TK C2!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenTKC2.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string updateQuery = "UPDATE TAIKHOANC2 SET MATKC1 = @MATKC1, TENTKC2 = @TENTKC2 WHERE MATKC2 = @MATKC2";
                    SqlCommand cmd = new SqlCommand(updateQuery, conn);
                    cmd.Parameters.AddWithValue("@MATKC2", txtMaTKC2.Text.Trim());
                    cmd.Parameters.AddWithValue("@MATKC1", cboMaTKC1.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@TENTKC2", txtTenTKC2.Text.Trim());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật tài khoản C2 thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (string.IsNullOrWhiteSpace(txtMaTKC2.Text))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản C2 này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string deleteQuery = "DELETE FROM TAIKHOANC2 WHERE MATKC2 = @MATKC2";
                        SqlCommand cmd = new SqlCommand(deleteQuery, conn);
                        cmd.Parameters.AddWithValue("@MATKC2", txtMaTKC2.Text.Trim());

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Xóa tài khoản C2 thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                        ClearInputs();
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 547) // Foreign key constraint error
                    {
                        MessageBox.Show("Không thể xóa vì tài khoản C2 này đang được sử dụng trong dữ liệu khác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                txtMaTKC2.Text = row.Cells["MATKC2"].Value?.ToString() ?? "";
                cboMaTKC1.SelectedValue = row.Cells["MATKC1"].Value?.ToString() ?? "";
                txtTenTKC2.Text = row.Cells["TENTKC2"].Value?.ToString() ?? "";
                txtMaTKC2.Enabled = false;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
        }
    }
}
