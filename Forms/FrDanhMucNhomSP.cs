using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    public partial class FrDanhMucNhomSP : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;
        
        public FrDanhMucNhomSP()
        {
            InitializeComponent();
        }

        private void FrDanhMucNhomSP_Load(object sender, EventArgs e)
        {
            LoadData();
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT MANHOM, TENNHOM, MOTA FROM NHOMSP ORDER BY MANHOM";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                    
                    dataGridView1.Columns["MANHOM"].HeaderText = "Mã nhóm";
                    dataGridView1.Columns["TENNHOM"].HeaderText = "Tên nhóm sản phẩm";
                    dataGridView1.Columns["MOTA"].HeaderText = "Mô tả";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtMaNhom.Clear();
            txtTenNhom.Clear();
            txtMoTa.Clear();
            txtMaNhom.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNhom.Text) || string.IsNullOrWhiteSpace(txtTenNhom.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ mã và tên nhóm sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    string checkQuery = "SELECT COUNT(*) FROM NHOMSP WHERE MANHOM = @MaNhom";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@MaNhom", txtMaNhom.Text.Trim());
                    int count = (int)checkCmd.ExecuteScalar();
                    
                    if (count > 0)
                    {
                        MessageBox.Show("Mã nhóm sản phẩm đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string query = "INSERT INTO NHOMSP (MANHOM, TENNHOM, MOTA) VALUES (@MaNhom, @TenNhom, @MoTa)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaNhom", txtMaNhom.Text.Trim());
                    cmd.Parameters.AddWithValue("@TenNhom", txtTenNhom.Text.Trim());
                    cmd.Parameters.AddWithValue("@MoTa", txtMoTa.Text.Trim());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm nhóm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearInputs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNhom.Text))
            {
                MessageBox.Show("Vui lòng chọn nhóm sản phẩm cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE NHOMSP SET TENNHOM = @TenNhom, MOTA = @MoTa WHERE MANHOM = @MaNhom";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaNhom", txtMaNhom.Text.Trim());
                    cmd.Parameters.AddWithValue("@TenNhom", txtTenNhom.Text.Trim());
                    cmd.Parameters.AddWithValue("@MoTa", txtMoTa.Text.Trim());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật nhóm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearInputs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNhom.Text))
            {
                MessageBox.Show("Vui lòng chọn nhóm sản phẩm cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhóm sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM NHOMSP WHERE MANHOM = @MaNhom";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@MaNhom", txtMaNhom.Text.Trim());

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Xóa nhóm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                        ClearInputs();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa dữ liệu: " + ex.Message + "\nNhóm sản phẩm có thể đang được sử dụng cho các sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT MANHOM, TENNHOM, MOTA FROM NHOMSP 
                                    WHERE MANHOM LIKE @TimKiem OR TENNHOM LIKE @TimKiem OR MOTA LIKE @TimKiem
                                    ORDER BY MANHOM";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TimKiem", "%" + txtTimKiem.Text.Trim() + "%");
                    
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearInputs();
            txtTimKiem.Clear();
            LoadData();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtMaNhom.Text = row.Cells["MANHOM"].Value.ToString();
                txtTenNhom.Text = row.Cells["TENNHOM"].Value.ToString();
                txtMoTa.Text = row.Cells["MOTA"].Value?.ToString();

                txtMaNhom.Enabled = false;
                btnThem.Enabled = false;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
