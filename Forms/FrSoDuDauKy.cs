using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    public partial class FrSoDuDauKy : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;
        private string currentNgayDK = "";
        
        public FrSoDuDauKy()
        {
            InitializeComponent();
        }

        private void FrSoDuDauKy_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadComboBox();
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void LoadComboBox()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    // Load Tài khoản chi tiết
                    string query = "SELECT MATKCT, TENTKCT FROM TAIKHOANCT ORDER BY MATKCT";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    
                    cboTKCT.DataSource = dt;
                    cboTKCT.DisplayMember = "TENTKCT";
                    cboTKCT.ValueMember = "MATKCT";
                    cboTKCT.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT S.NGAYDK, S.MATKCT, T.TENTKCT, S.DUNO, S.DUCO, S.SLTON
                                    FROM SODUDK S
                                    INNER JOIN TAIKHOANCT T ON S.MATKCT = T.MATKCT
                                    ORDER BY S.NGAYDK DESC, S.MATKCT";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                    
                    // Đặt tên cột
                    dataGridView1.Columns["NGAYDK"].HeaderText = "Ngày ĐK";
                    dataGridView1.Columns["MATKCT"].HeaderText = "Mã TK";
                    dataGridView1.Columns["TENTKCT"].HeaderText = "Tên tài khoản";
                    dataGridView1.Columns["DUNO"].HeaderText = "Dư nợ";
                    dataGridView1.Columns["DUCO"].HeaderText = "Dư có";
                    dataGridView1.Columns["SLTON"].HeaderText = "SL tồn";
                    
                    // Format columns
                    dataGridView1.Columns["NGAYDK"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dataGridView1.Columns["NGAYDK"].Width = 120;
                    
                    if (dataGridView1.Columns.Contains("DUNO"))
                    {
                        dataGridView1.Columns["DUNO"].DefaultCellStyle.Format = "N0";
                        dataGridView1.Columns["DUNO"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        dataGridView1.Columns["DUNO"].Width = 150;
                    }
                    
                    if (dataGridView1.Columns.Contains("DUCO"))
                    {
                        dataGridView1.Columns["DUCO"].DefaultCellStyle.Format = "N0";
                        dataGridView1.Columns["DUCO"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        dataGridView1.Columns["DUCO"].Width = 150;
                    }
                    
                    if (dataGridView1.Columns.Contains("SLTON"))
                    {
                        dataGridView1.Columns["SLTON"].DefaultCellStyle.Format = "N2";
                        dataGridView1.Columns["SLTON"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        dataGridView1.Columns["SLTON"].Width = 150;
                    }
                    
                    if (dataGridView1.Columns.Contains("MATKCT"))
                    {
                        dataGridView1.Columns["MATKCT"].Width = 120;
                    }
                    
                    if (dataGridView1.Columns.Contains("TENTKCT"))
                    {
                        dataGridView1.Columns["TENTKCT"].Width = 300;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cboTKCT.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate số liệu
            if (!ValidateInput())
            {
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    // Kiểm tra trùng
                    string checkQuery = "SELECT COUNT(*) FROM SODUDK WHERE NGAYDK = @NgayDK AND MATKCT = @MaTKCT";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@NgayDK", dtpNgayDK.Value.Date);
                    checkCmd.Parameters.AddWithValue("@MaTKCT", cboTKCT.SelectedValue);
                    int count = (int)checkCmd.ExecuteScalar();
                    
                    if (count > 0)
                    {
                        MessageBox.Show("Số dư đầu kỳ này đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    
                    string query = "INSERT INTO SODUDK (NGAYDK, MATKCT, DUNO, DUCO, SLTON) VALUES (@NgayDK, @MaTKCT, @DuNo, @DuCo, @SLTon)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@NgayDK", dtpNgayDK.Value.Date);
                    cmd.Parameters.AddWithValue("@MaTKCT", cboTKCT.SelectedValue);
                    cmd.Parameters.AddWithValue("@DuNo", ParseDecimal(txtDuNo.Text));
                    cmd.Parameters.AddWithValue("@DuCo", ParseDecimal(txtDuCo.Text));
                    cmd.Parameters.AddWithValue("@SLTon", string.IsNullOrWhiteSpace(txtSLTon.Text) ? (object)DBNull.Value : ParseDecimal(txtSLTon.Text));
                    
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm số dư đầu kỳ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearForm();
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Vui lòng nhập số liệu hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm số dư: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentNgayDK) || cboTKCT.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn dữ liệu cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate số liệu
            if (!ValidateInput())
            {
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE SODUDK SET DUNO = @DuNo, DUCO = @DuCo, SLTON = @SLTon WHERE NGAYDK = @NgayDK AND MATKCT = @MaTKCT";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@NgayDK", DateTime.Parse(currentNgayDK).Date);
                    cmd.Parameters.AddWithValue("@MaTKCT", cboTKCT.SelectedValue);
                    cmd.Parameters.AddWithValue("@DuNo", ParseDecimal(txtDuNo.Text));
                    cmd.Parameters.AddWithValue("@DuCo", ParseDecimal(txtDuCo.Text));
                    cmd.Parameters.AddWithValue("@SLTon", string.IsNullOrWhiteSpace(txtSLTon.Text) ? (object)DBNull.Value : ParseDecimal(txtSLTon.Text));
                    
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Cập nhật số dư thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                        ClearForm();
                        btnSua.Enabled = false;
                        btnXoa.Enabled = false;
                        btnThem.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy dữ liệu cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Vui lòng nhập số liệu hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentNgayDK) || cboTKCT.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn dữ liệu cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa số dư đầu kỳ?\n\nNgày ĐK: {currentNgayDK}\nTài khoản: {cboTKCT.Text}", 
                "Xác nhận xóa", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM SODUDK WHERE NGAYDK = @NgayDK AND MATKCT = @MaTKCT";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@NgayDK", DateTime.Parse(currentNgayDK).Date);
                        cmd.Parameters.AddWithValue("@MaTKCT", cboTKCT.SelectedValue);
                        
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Xóa số dư thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                            ClearForm();
                            btnSua.Enabled = false;
                            btnXoa.Enabled = false;
                            btnThem.Enabled = true;
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy dữ liệu cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                
                try
                {
                    // Lấy ngày ĐK
                    if (row.Cells["NGAYDK"].Value != null)
                    {
                        DateTime ngayDK = Convert.ToDateTime(row.Cells["NGAYDK"].Value);
                        currentNgayDK = ngayDK.ToString("yyyy-MM-dd");
                        dtpNgayDK.Value = ngayDK;
                    }
                    else
                    {
                        currentNgayDK = "";
                    }
                    
                    // Lấy mã tài khoản
                    string maTKCT = row.Cells["MATKCT"].Value?.ToString() ?? "";
                    if (!string.IsNullOrEmpty(maTKCT))
                    {
                        cboTKCT.SelectedValue = maTKCT;
                    }
                    
                    // Lấy số liệu
                    decimal duNo = 0, duCo = 0;
                    if (row.Cells["DUNO"].Value != null && row.Cells["DUNO"].Value != DBNull.Value)
                    {
                        duNo = Convert.ToDecimal(row.Cells["DUNO"].Value);
                    }
                    if (row.Cells["DUCO"].Value != null && row.Cells["DUCO"].Value != DBNull.Value)
                    {
                        duCo = Convert.ToDecimal(row.Cells["DUCO"].Value);
                    }
                    
                    txtDuNo.Text = duNo.ToString("N0");
                    txtDuCo.Text = duCo.ToString("N0");
                    
                    // Lấy số lượng tồn
                    if (row.Cells["SLTON"].Value != null && row.Cells["SLTON"].Value != DBNull.Value)
                    {
                        decimal slTon = Convert.ToDecimal(row.Cells["SLTON"].Value);
                        txtSLTon.Text = slTon.ToString("N2");
                    }
                    else
                    {
                        txtSLTon.Text = "";
                    }
                    
                    btnSua.Enabled = true;
                    btnXoa.Enabled = true;
                    btnThem.Enabled = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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
            currentNgayDK = "";
            dtpNgayDK.Value = DateTime.Now;
            cboTKCT.SelectedIndex = -1;
            txtDuNo.Text = "0";
            txtDuCo.Text = "0";
            txtSLTon.Clear();
        }

        private bool ValidateInput()
        {
            // Validate Dư nợ
            if (!string.IsNullOrWhiteSpace(txtDuNo.Text))
            {
                if (!decimal.TryParse(txtDuNo.Text.Replace(",", ""), out decimal duNo) || duNo < 0)
                {
                    MessageBox.Show("Dư nợ phải là số không âm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtDuNo.Focus();
                    return false;
                }
            }

            // Validate Dư có
            if (!string.IsNullOrWhiteSpace(txtDuCo.Text))
            {
                if (!decimal.TryParse(txtDuCo.Text.Replace(",", ""), out decimal duCo) || duCo < 0)
                {
                    MessageBox.Show("Dư có phải là số không âm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtDuCo.Focus();
                    return false;
                }
            }

            // Validate Số lượng tồn
            if (!string.IsNullOrWhiteSpace(txtSLTon.Text))
            {
                if (!decimal.TryParse(txtSLTon.Text.Replace(",", ""), out decimal slTon) || slTon < 0)
                {
                    MessageBox.Show("Số lượng tồn phải là số không âm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtSLTon.Focus();
                    return false;
                }
            }

            return true;
        }

        private decimal ParseDecimal(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return 0;
            
            // Loại bỏ dấu phẩy và khoảng trắng
            string cleaned = value.Replace(",", "").Replace(" ", "").Trim();
            
            if (decimal.TryParse(cleaned, out decimal result))
                return result;
            
            throw new FormatException($"Không thể chuyển đổi '{value}' thành số.");
        }
    }
}
