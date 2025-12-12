using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    public partial class FrTaiKhoan : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;
        
        public FrTaiKhoan()
        {
            InitializeComponent();
        }

        private void FrTaiKhoan_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadComboBoxes();
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    // Load Nhân viên
                    string queryNV = "SELECT MANV, TENNV FROM NHANVIEN_ ORDER BY TENNV";
                    SqlDataAdapter adapterNV = new SqlDataAdapter(queryNV, conn);
                    DataTable dtNV = new DataTable();
                    adapterNV.Fill(dtNV);
                    
                    cboNhanVien.DataSource = dtNV;
                    cboNhanVien.DisplayMember = "TENNV";
                    cboNhanVien.ValueMember = "MANV";
                    cboNhanVien.SelectedIndex = -1;
                    
                    // Load Khách hàng (optional)
                    string queryKH = "SELECT MAKH, TENKH FROM KHACHHANG ORDER BY TENKH";
                    SqlDataAdapter adapterKH = new SqlDataAdapter(queryKH, conn);
                    DataTable dtKH = new DataTable();
                    adapterKH.Fill(dtKH);
                    
                    // Add empty row
                    DataRow emptyRow = dtKH.NewRow();
                    emptyRow["MAKH"] = "";
                    emptyRow["TENKH"] = "(Không chọn)";
                    dtKH.Rows.InsertAt(emptyRow, 0);
                    
                    cboKhachHang.DataSource = dtKH;
                    cboKhachHang.DisplayMember = "TENKH";
                    cboKhachHang.ValueMember = "MAKH";
                    cboKhachHang.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải combobox: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT T.MATK, T.MANV, N.TENNV, T.TENTK_, T.MATKHAU, T.MAKH, K.TENKH
                                    FROM TAIKHOAN T
                                    INNER JOIN NHANVIEN_ N ON T.MANV = N.MANV
                                    LEFT JOIN KHACHHANG K ON T.MAKH = K.MAKH
                                    ORDER BY T.MATK";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                    
                    // Đặt tên cột
                    dataGridView1.Columns["MATK"].HeaderText = "Mã TK";
                    dataGridView1.Columns["MANV"].HeaderText = "Mã NV";
                    dataGridView1.Columns["TENNV"].HeaderText = "Tên nhân viên";
                    dataGridView1.Columns["TENTK_"].HeaderText = "Tên tài khoản";
                    dataGridView1.Columns["MATKHAU"].HeaderText = "Mật khẩu";
                    dataGridView1.Columns["MAKH"].HeaderText = "Mã KH";
                    dataGridView1.Columns["TENKH"].HeaderText = "Tên khách hàng";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaTK.Text) || cboNhanVien.SelectedIndex == -1 || 
                string.IsNullOrWhiteSpace(txtTenTK.Text) || string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã TK, Nhân viên, Tên TK và Mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    // Kiểm tra trùng mã
                    string checkQuery = "SELECT COUNT(*) FROM TAIKHOAN WHERE MATK = @MaTK";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@MaTK", txtMaTK.Text.Trim());
                    int count = (int)checkCmd.ExecuteScalar();
                    
                    if (count > 0)
                    {
                        MessageBox.Show("Mã tài khoản đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    
                    string query = "INSERT INTO TAIKHOAN (MATK, MANV, TENTK_, MATKHAU, MAKH) VALUES (@MaTK, @MaNV, @TenTK, @MatKhau, @MaKH)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaTK", txtMaTK.Text.Trim());
                    cmd.Parameters.AddWithValue("@MaNV", cboNhanVien.SelectedValue);
                    cmd.Parameters.AddWithValue("@TenTK", txtTenTK.Text.Trim());
                    cmd.Parameters.AddWithValue("@MatKhau", txtMatKhau.Text.Trim());
                    cmd.Parameters.AddWithValue("@MaKH", string.IsNullOrEmpty(cboKhachHang.SelectedValue?.ToString()) ? (object)DBNull.Value : cboKhachHang.SelectedValue);
                    
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaTK.Text) || cboNhanVien.SelectedIndex == -1 || 
                string.IsNullOrWhiteSpace(txtTenTK.Text) || string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE TAIKHOAN SET MANV = @MaNV, TENTK_ = @TenTK, MATKHAU = @MatKhau, MAKH = @MaKH WHERE MATK = @MaTK";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaTK", txtMaTK.Text.Trim());
                    cmd.Parameters.AddWithValue("@MaNV", cboNhanVien.SelectedValue);
                    cmd.Parameters.AddWithValue("@TenTK", txtTenTK.Text.Trim());
                    cmd.Parameters.AddWithValue("@MatKhau", txtMatKhau.Text.Trim());
                    cmd.Parameters.AddWithValue("@MaKH", string.IsNullOrEmpty(cboKhachHang.SelectedValue?.ToString()) ? (object)DBNull.Value : cboKhachHang.SelectedValue);
                    
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                        ClearForm();
                        btnSua.Enabled = false;
                        btnXoa.Enabled = false;
                        btnThem.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy tài khoản để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaTK.Text))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM TAIKHOAN WHERE MATK = @MaTK";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@MaTK", txtMaTK.Text.Trim());
                        
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                            ClearForm();
                            btnSua.Enabled = false;
                            btnXoa.Enabled = false;
                            btnThem.Enabled = true;
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy tài khoản để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 547)
                    {
                        MessageBox.Show("Không thể xóa tài khoản này vì đang được sử dụng trong hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("Lỗi xóa tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtMaTK.Text = row.Cells["MATK"].Value?.ToString() ?? "";
                cboNhanVien.SelectedValue = row.Cells["MANV"].Value?.ToString() ?? "";
                txtTenTK.Text = row.Cells["TENTK_"].Value?.ToString() ?? "";
                txtMatKhau.Text = row.Cells["MATKHAU"].Value?.ToString() ?? "";
                
                string maKH = row.Cells["MAKH"].Value?.ToString() ?? "";
                if (string.IsNullOrEmpty(maKH))
                {
                    cboKhachHang.SelectedIndex = 0;
                }
                else
                {
                    cboKhachHang.SelectedValue = maKH;
                }
                
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
                btnThem.Enabled = false;
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearForm();
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearForm()
        {
            txtMaTK.Clear();
            cboNhanVien.SelectedIndex = -1;
            txtTenTK.Clear();
            txtMatKhau.Clear();
            cboKhachHang.SelectedIndex = 0;
        }
    }
}
