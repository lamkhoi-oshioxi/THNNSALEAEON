using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    public partial class FrTonKho : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;
        
        public FrTonKho()
        {
            InitializeComponent();
        }

        private void FrTonKho_Load(object sender, EventArgs e)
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
                    
                    // Load Kho hàng
                    string queryKho = "SELECT MAKHO, TENKHO FROM KHOHANG ORDER BY MAKHO";
                    SqlDataAdapter adapterKho = new SqlDataAdapter(queryKho, conn);
                    DataTable dtKho = new DataTable();
                    adapterKho.Fill(dtKho);
                    
                    cboKho.DataSource = dtKho;
                    cboKho.DisplayMember = "TENKHO";
                    cboKho.ValueMember = "MAKHO";
                    cboKho.SelectedIndex = -1;
                    
                    // Load Sản phẩm
                    string querySP = "SELECT MASP, TENSP FROM SANPHAM ORDER BY TENSP";
                    SqlDataAdapter adapterSP = new SqlDataAdapter(querySP, conn);
                    DataTable dtSP = new DataTable();
                    adapterSP.Fill(dtSP);
                    
                    cboSanPham.DataSource = dtSP;
                    cboSanPham.DisplayMember = "TENSP";
                    cboSanPham.ValueMember = "MASP";
                    cboSanPham.SelectedIndex = -1;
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
                    string query = @"SELECT T.MAKHO, K.TENKHO, T.MASP, S.TENSP, T.SLTON
                                    FROM TONHANG T
                                    INNER JOIN KHOHANG K ON T.MAKHO = K.MAKHO
                                    INNER JOIN SANPHAM S ON T.MASP = S.MASP
                                    ORDER BY T.MAKHO, S.TENSP";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                    
                    // Đặt tên cột
                    dataGridView1.Columns["MAKHO"].HeaderText = "Mã kho";
                    dataGridView1.Columns["TENKHO"].HeaderText = "Tên kho";
                    dataGridView1.Columns["MASP"].HeaderText = "Mã SP";
                    dataGridView1.Columns["TENSP"].HeaderText = "Tên sản phẩm";
                    dataGridView1.Columns["SLTON"].HeaderText = "SL tồn";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cboKho.SelectedIndex == -1 || cboSanPham.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtSLTon.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    // Kiểm tra trùng
                    string checkQuery = "SELECT COUNT(*) FROM TONHANG WHERE MAKHO = @MaKho AND MASP = @MaSP";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@MaKho", cboKho.SelectedValue);
                    checkCmd.Parameters.AddWithValue("@MaSP", cboSanPham.SelectedValue);
                    int count = (int)checkCmd.ExecuteScalar();
                    
                    if (count > 0)
                    {
                        MessageBox.Show("Sản phẩm này đã có trong kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    
                    string query = "INSERT INTO TONHANG (MAKHO, MASP, SLTON) VALUES (@MaKho, @MaSP, @SLTon)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaKho", cboKho.SelectedValue);
                    cmd.Parameters.AddWithValue("@MaSP", cboSanPham.SelectedValue);
                    cmd.Parameters.AddWithValue("@SLTon", txtSLTon.Text.Trim());
                    
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm tồn kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm tồn kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (cboKho.SelectedIndex == -1 || cboSanPham.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtSLTon.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE TONHANG SET SLTON = @SLTon WHERE MAKHO = @MaKho AND MASP = @MaSP";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaKho", cboKho.SelectedValue);
                    cmd.Parameters.AddWithValue("@MaSP", cboSanPham.SelectedValue);
                    cmd.Parameters.AddWithValue("@SLTon", txtSLTon.Text.Trim());
                    
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Cập nhật tồn kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                        ClearForm();
                        btnSua.Enabled = false;
                        btnXoa.Enabled = false;
                        btnThem.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy dữ liệu để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật tồn kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (cboKho.SelectedIndex == -1 || cboSanPham.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn dữ liệu cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa dữ liệu tồn kho này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM TONHANG WHERE MAKHO = @MaKho AND MASP = @MaSP";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@MaKho", cboKho.SelectedValue);
                        cmd.Parameters.AddWithValue("@MaSP", cboSanPham.SelectedValue);
                        
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Xóa tồn kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                            ClearForm();
                            btnSua.Enabled = false;
                            btnXoa.Enabled = false;
                            btnThem.Enabled = true;
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy dữ liệu để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa tồn kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                
                // Set combobox values
                cboKho.SelectedValue = row.Cells["MAKHO"].Value?.ToString() ?? "";
                cboSanPham.SelectedValue = row.Cells["MASP"].Value?.ToString() ?? "";
                txtSLTon.Text = row.Cells["SLTON"].Value?.ToString() ?? "";
                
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
            cboKho.SelectedIndex = -1;
            cboSanPham.SelectedIndex = -1;
            txtSLTon.Clear();
        }
    }
}
