using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    public partial class FrDanhMucSanPham : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;
        
        public FrDanhMucSanPham()
        {
            InitializeComponent();
        }

        private void FrDanhMucSanPham_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadNhomSP();
            LoadNCC();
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
                    string query = @"SELECT SP.MASP, SP.TENSP, NH.TENNHOM, NC.TENNCC, SP.DONGIABAN, SP.DONGIAVON,
                                    SP.DVTINH, SP.NSX, SP.HSD, 
                                    CASE WHEN SP.CONHANG = 1 THEN N'Còn hàng' ELSE N'Hết hàng' END AS TRANGTHAI
                                    FROM SANPHAM SP
                                    LEFT JOIN NHOMSP NH ON SP.MANHOM = NH.MANHOM
                                    LEFT JOIN NCC NC ON SP.MANCC = NC.MANCC
                                    ORDER BY SP.MASP";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                    
                    dataGridView1.Columns["MASP"].HeaderText = "Mã SP";
                    dataGridView1.Columns["TENSP"].HeaderText = "Tên sản phẩm";
                    dataGridView1.Columns["TENNHOM"].HeaderText = "Nhóm SP";
                    dataGridView1.Columns["TENNCC"].HeaderText = "Nhà cung cấp";
                    dataGridView1.Columns["DONGIABAN"].HeaderText = "Đơn giá";
                    dataGridView1.Columns["DONGIAVON"].HeaderText = "Giá vốn";
                    dataGridView1.Columns["DVTINH"].HeaderText = "ĐVT";
                    dataGridView1.Columns["NSX"].HeaderText = "NSX";
                    dataGridView1.Columns["HSD"].HeaderText = "HSD";
                    dataGridView1.Columns["TRANGTHAI"].HeaderText = "Trạng thái";
                    
                    // Format số cho cột giá
                    if (dataGridView1.Columns["DONGIABAN"] != null)
                        dataGridView1.Columns["DONGIABAN"].DefaultCellStyle.Format = "N0";
                    if (dataGridView1.Columns["DONGIAVON"] != null)
                        dataGridView1.Columns["DONGIAVON"].DefaultCellStyle.Format = "N0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadNhomSP()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT MANHOM, TENNHOM FROM NHOMSP ORDER BY TENNHOM";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    
                    cboNhomSP.DataSource = dt;
                    cboNhomSP.DisplayMember = "TENNHOM";
                    cboNhomSP.ValueMember = "MANHOM";
                    cboNhomSP.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải nhóm sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadNCC()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT MANCC, TENNCC FROM NCC ORDER BY TENNCC";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    
                    cboNCC.DataSource = dt;
                    cboNCC.DisplayMember = "TENNCC";
                    cboNCC.ValueMember = "MANCC";
                    cboNCC.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải nhà cung cấp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtMaSP.Clear();
            txtTenSP.Clear();
            txtDonGia.Text = "0";
            txtGiaVon.Text = "0";
            txtDVT.Clear();
            cboNhomSP.SelectedIndex = -1;
            cboNCC.SelectedIndex = -1;
            dtpNSX.Value = DateTime.Now;
            dtpHSD.Value = DateTime.Now.AddMonths(12);
            chkConHang.Checked = true;
            txtMaSP.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSP.Text) || string.IsNullOrWhiteSpace(txtTenSP.Text) ||
                cboNhomSP.SelectedIndex == -1 || cboNCC.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal donGia;
            if (!decimal.TryParse(txtDonGia.Text, out donGia) || donGia < 0)
            {
                MessageBox.Show("Đơn giá không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal giaVon;
            if (!decimal.TryParse(txtGiaVon.Text, out giaVon) || giaVon < 0)
            {
                MessageBox.Show("Giá vốn không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    string checkQuery = "SELECT COUNT(*) FROM SANPHAM WHERE MASP = @MaSP";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text.Trim());
                    int count = (int)checkCmd.ExecuteScalar();
                    
                    if (count > 0)
                    {
                        MessageBox.Show("Mã sản phẩm đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string query = @"INSERT INTO SANPHAM (MASP, MANHOM, MANCC, TENSP, DONGIABAN, DONGIAVON, DVTINH, NSX, HSD, CONHANG) 
                                    VALUES (@MaSP, @MaNhom, @MaNCC, @TenSP, @DonGia, @GiaVon, @DVT, @NSX, @HSD, @ConHang)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text.Trim());
                    cmd.Parameters.AddWithValue("@MaNhom", cboNhomSP.SelectedValue);
                    cmd.Parameters.AddWithValue("@MaNCC", cboNCC.SelectedValue);
                    cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text.Trim());
                    cmd.Parameters.AddWithValue("@DonGia", donGia);
                    cmd.Parameters.AddWithValue("@GiaVon", giaVon);
                    cmd.Parameters.AddWithValue("@DVT", txtDVT.Text.Trim());
                    cmd.Parameters.AddWithValue("@NSX", dtpNSX.Value);
                    cmd.Parameters.AddWithValue("@HSD", dtpHSD.Value);
                    cmd.Parameters.AddWithValue("@ConHang", chkConHang.Checked ? 1 : 0);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (string.IsNullOrWhiteSpace(txtMaSP.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal donGia;
            if (!decimal.TryParse(txtDonGia.Text, out donGia) || donGia < 0)
            {
                MessageBox.Show("Đơn giá không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal giaVon;
            if (!decimal.TryParse(txtGiaVon.Text, out giaVon) || giaVon < 0)
            {
                MessageBox.Show("Giá vốn không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE SANPHAM SET MANHOM = @MaNhom, MANCC = @MaNCC, TENSP = @TenSP, 
                                    DONGIABAN = @DonGia, DONGIAVON = @GiaVon, DVTINH = @DVT, NSX = @NSX, HSD = @HSD, CONHANG = @ConHang 
                                    WHERE MASP = @MaSP";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text.Trim());
                    cmd.Parameters.AddWithValue("@MaNhom", cboNhomSP.SelectedValue);
                    cmd.Parameters.AddWithValue("@MaNCC", cboNCC.SelectedValue);
                    cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text.Trim());
                    cmd.Parameters.AddWithValue("@DonGia", donGia);
                    cmd.Parameters.AddWithValue("@GiaVon", giaVon);
                    cmd.Parameters.AddWithValue("@DVT", txtDVT.Text.Trim());
                    cmd.Parameters.AddWithValue("@NSX", dtpNSX.Value);
                    cmd.Parameters.AddWithValue("@HSD", dtpHSD.Value);
                    cmd.Parameters.AddWithValue("@ConHang", chkConHang.Checked ? 1 : 0);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (string.IsNullOrWhiteSpace(txtMaSP.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM SANPHAM WHERE MASP = @MaSP";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text.Trim());

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                        ClearInputs();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa dữ liệu: " + ex.Message + "\nSản phẩm có thể đang được sử dụng trong bill hoặc tồn kho.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    string query = @"SELECT SP.MASP, SP.TENSP, NH.TENNHOM, NC.TENNCC, SP.DONGIABAN, SP.DONGIAVON,
                                    SP.DVTINH, SP.NSX, SP.HSD, 
                                    CASE WHEN SP.CONHANG = 1 THEN N'Còn hàng' ELSE N'Hết hàng' END AS TRANGTHAI
                                    FROM SANPHAM SP
                                    LEFT JOIN NHOMSP NH ON SP.MANHOM = NH.MANHOM
                                    LEFT JOIN NCC NC ON SP.MANCC = NC.MANCC
                                    WHERE SP.MASP LIKE @TimKiem OR SP.TENSP LIKE @TimKiem OR NH.TENNHOM LIKE @TimKiem OR NC.TENNCC LIKE @TimKiem
                                    ORDER BY SP.MASP";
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
                try
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                    string maSP = row.Cells["MASP"].Value.ToString();
                    
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "SELECT * FROM SANPHAM WHERE MASP = @MaSP";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@MaSP", maSP);
                        SqlDataReader reader = cmd.ExecuteReader();
                        
                        if (reader.Read())
                        {
                            txtMaSP.Text = reader["MASP"].ToString();
                            txtTenSP.Text = reader["TENSP"].ToString();
                            cboNhomSP.SelectedValue = reader["MANHOM"];
                            cboNCC.SelectedValue = reader["MANCC"];
                            txtDonGia.Text = reader["DONGIABAN"].ToString();
                            txtGiaVon.Text = reader["DONGIAVON"] != DBNull.Value ? reader["DONGIAVON"].ToString() : "0";
                            txtDVT.Text = reader["DVTINH"].ToString();
                            dtpNSX.Value = Convert.ToDateTime(reader["NSX"]);
                            dtpHSD.Value = Convert.ToDateTime(reader["HSD"]);
                            chkConHang.Checked = Convert.ToBoolean(reader["CONHANG"]);
                        }
                    }

                    txtMaSP.Enabled = false;
                    btnThem.Enabled = false;
                    btnSua.Enabled = true;
                    btnXoa.Enabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
