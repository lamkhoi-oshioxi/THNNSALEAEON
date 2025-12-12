using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    public partial class FrTaiKhoanC1 : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;

        public FrTaiKhoanC1()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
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
                    dataGridView1.DataSource = dt;

                    // Đặt tên cột
                    dataGridView1.Columns["MATKC1"].HeaderText = "Mã TK C1";
                    dataGridView1.Columns["TENTKC1"].HeaderText = "Tên TK C1";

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
            txtMaTKC1.Clear();
            txtTenTKC1.Clear();
            txtMaTKC1.Enabled = true;
            txtMaTKC1.Focus();
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaTKC1.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã TK C1!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaTKC1.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenTKC1.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên TK C1!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenTKC1.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Kiểm tra trùng mã
                    string checkQuery = "SELECT COUNT(*) FROM TAIKHOANC1 WHERE MATKC1 = @MATKC1";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@MATKC1", txtMaTKC1.Text.Trim());
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Mã TK C1 đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMaTKC1.Focus();
                        return;
                    }

                    // Thêm mới
                    string insertQuery = "INSERT INTO TAIKHOANC1 (MATKC1, TENTKC1) VALUES (@MATKC1, @TENTKC1)";
                    SqlCommand cmd = new SqlCommand(insertQuery, conn);
                    cmd.Parameters.AddWithValue("@MATKC1", txtMaTKC1.Text.Trim());
                    cmd.Parameters.AddWithValue("@TENTKC1", txtTenTKC1.Text.Trim());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm tài khoản C1 thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (string.IsNullOrWhiteSpace(txtMaTKC1.Text))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenTKC1.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên TK C1!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenTKC1.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string updateQuery = "UPDATE TAIKHOANC1 SET TENTKC1 = @TENTKC1 WHERE MATKC1 = @MATKC1";
                    SqlCommand cmd = new SqlCommand(updateQuery, conn);
                    cmd.Parameters.AddWithValue("@MATKC1", txtMaTKC1.Text.Trim());
                    cmd.Parameters.AddWithValue("@TENTKC1", txtTenTKC1.Text.Trim());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật tài khoản C1 thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (string.IsNullOrWhiteSpace(txtMaTKC1.Text))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản C1 này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string deleteQuery = "DELETE FROM TAIKHOANC1 WHERE MATKC1 = @MATKC1";
                        SqlCommand cmd = new SqlCommand(deleteQuery, conn);
                        cmd.Parameters.AddWithValue("@MATKC1", txtMaTKC1.Text.Trim());

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Xóa tài khoản C1 thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                        ClearInputs();
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 547) // Foreign key constraint error
                    {
                        MessageBox.Show("Không thể xóa vì tài khoản C1 này đang được sử dụng trong dữ liệu khác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                txtMaTKC1.Text = row.Cells["MATKC1"].Value?.ToString() ?? "";
                txtTenTKC1.Text = row.Cells["TENTKC1"].Value?.ToString() ?? "";
                txtMaTKC1.Enabled = false;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
        }
    }
}
