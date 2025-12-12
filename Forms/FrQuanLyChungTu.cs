using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    /// <summary>
    /// Form Quản Lý Chứng Từ - Hiển thị và quản lý tất cả chứng từ
    /// Sử dụng bảng CHUNGTU
    /// </summary>
    public partial class FrQuanLyChungTu : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;

        public FrQuanLyChungTu()
        {
            InitializeComponent();
        }

        private void FrQuanLyChungTu_Load(object sender, EventArgs e)
        {
            // Mặc định là tháng hiện tại
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;
            
            // Load loại chứng từ vào ComboBox
            cboLoaiChungTu.Items.Clear();
            cboLoaiChungTu.Items.Add("Tất cả");
            cboLoaiChungTu.Items.Add("BH - Bán hàng (Bill)");
            cboLoaiChungTu.Items.Add("TH - Trả hàng");
            cboLoaiChungTu.Items.Add("NK - Nhập kho");
            cboLoaiChungTu.Items.Add("PT - Phiếu thu");
            cboLoaiChungTu.Items.Add("PC - Phiếu chi");
            cboLoaiChungTu.Items.Add("BC - Báo có");
            cboLoaiChungTu.SelectedIndex = 0;
            
            LoadChungTu();
        }

        private void LoadChungTu()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Xây dựng điều kiện WHERE
                    string whereClause = BuildWhereClause();

                    // Query lấy chứng từ
                    string query = $@"
                        SELECT 
                            C.MACT AS MaChungTu,
                            C.NGAYCT AS NgayChungTu,
                            C.SOCT AS SoChungTu,
                            C.MALOAICT AS MaLoaiCT,
                            CASE C.MALOAICT
                                WHEN 'BH' THEN N'Bán hàng (Bill)'
                                WHEN 'TH' THEN N'Trả hàng'
                                WHEN 'NK' THEN N'Nhập kho'
                                WHEN 'PT' THEN N'Phiếu thu'
                                WHEN 'PC' THEN N'Phiếu chi'
                                WHEN 'BC' THEN N'Báo có'
                                ELSE N'Khác'
                            END AS LoaiChungTu,
                            C.DIENGIAI AS DienGiai,
                            (SELECT COUNT(*) FROM BUTTOAN WHERE MACT = C.MACT) AS SoButToan,
                            (SELECT SUM(SOTIEN) FROM BUTTOAN WHERE MACT = C.MACT) AS TongTien
                        FROM CHUNGTU C
                        WHERE {whereClause}
                            AND C.NGAYCT BETWEEN @TuNgay AND @DenNgay
                        ORDER BY C.NGAYCT DESC, C.SOCT DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                    cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date);

                    // Thêm tham số tìm kiếm nếu có
                    if (!string.IsNullOrEmpty(txtTimKiem.Text))
                    {
                        cmd.Parameters.AddWithValue("@TimKiem", "%" + txtTimKiem.Text.Trim() + "%");
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvChungTu.DataSource = dt;

                    // Format columns
                    FormatDataGridView();

                    // Thống kê
                    lblSoLuong.Text = $"Tổng số: {dt.Rows.Count} chứng từ";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chứng từ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string BuildWhereClause()
        {
            string selected = cboLoaiChungTu.SelectedItem?.ToString() ?? "Tất cả";
            string whereClause = "1=1"; // Base condition

            // Lọc theo loại chứng từ
            if (selected.StartsWith("BH"))
                whereClause += " AND C.MALOAICT = 'BH'";
            else if (selected.StartsWith("TH"))
                whereClause += " AND C.MALOAICT = 'TH'";
            else if (selected.StartsWith("NK"))
                whereClause += " AND C.MALOAICT = 'NK'";
            else if (selected.StartsWith("PT"))
                whereClause += " AND C.MALOAICT = 'PT'";
            else if (selected.StartsWith("PC"))
                whereClause += " AND C.MALOAICT = 'PC'";
            else if (selected.StartsWith("BC"))
                whereClause += " AND C.MALOAICT = 'BC'";

            // Thêm điều kiện tìm kiếm
            if (!string.IsNullOrEmpty(txtTimKiem.Text))
            {
                whereClause += " AND (C.SOCT LIKE @TimKiem OR C.DIENGIAI LIKE @TimKiem OR C.MACT LIKE @TimKiem)";
            }

            return whereClause;
        }

        private void FormatDataGridView()
        {
            if (dgvChungTu.Columns.Contains("MaChungTu"))
            {
                dgvChungTu.Columns["MaChungTu"].HeaderText = "Mã CT";
                dgvChungTu.Columns["MaChungTu"].Width = 80;
            }
            if (dgvChungTu.Columns.Contains("NgayChungTu"))
            {
                dgvChungTu.Columns["NgayChungTu"].HeaderText = "Ngày CT";
                dgvChungTu.Columns["NgayChungTu"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvChungTu.Columns["NgayChungTu"].Width = 100;
            }
            if (dgvChungTu.Columns.Contains("SoChungTu"))
            {
                dgvChungTu.Columns["SoChungTu"].HeaderText = "Số CT";
                dgvChungTu.Columns["SoChungTu"].Width = 100;
            }
            if (dgvChungTu.Columns.Contains("MaLoaiCT"))
            {
                dgvChungTu.Columns["MaLoaiCT"].HeaderText = "Mã loại";
                dgvChungTu.Columns["MaLoaiCT"].Width = 70;
            }
            if (dgvChungTu.Columns.Contains("LoaiChungTu"))
            {
                dgvChungTu.Columns["LoaiChungTu"].HeaderText = "Loại chứng từ";
                dgvChungTu.Columns["LoaiChungTu"].Width = 150;
            }
            if (dgvChungTu.Columns.Contains("DienGiai"))
            {
                dgvChungTu.Columns["DienGiai"].HeaderText = "Diễn giải";
                dgvChungTu.Columns["DienGiai"].Width = 350;
            }
            if (dgvChungTu.Columns.Contains("SoButToan"))
            {
                dgvChungTu.Columns["SoButToan"].HeaderText = "Số BT";
                dgvChungTu.Columns["SoButToan"].Width = 70;
            }
            if (dgvChungTu.Columns.Contains("TongTien"))
            {
                dgvChungTu.Columns["TongTien"].HeaderText = "Tổng tiền";
                dgvChungTu.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                dgvChungTu.Columns["TongTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvChungTu.Columns["TongTien"].Width = 130;
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadChungTu();
        }

        private void cboLoaiChungTu_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChungTu();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            cboLoaiChungTu.SelectedIndex = 0;
            LoadChungTu();
        }

        private void dgvChungTu_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    string maCT = dgvChungTu.Rows[e.RowIndex].Cells["MaChungTu"].Value.ToString();
                    LoadChiTietButToan(maCT);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xem chi tiết: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadChiTietButToan(string maCT)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            B.MABT AS MaBT,
                            B.NOIDUNG AS NoiDung,
                            COALESCE(B.TKNO01, '') + COALESCE(B.TKNO02, '') + COALESCE(B.TKNO03, '') AS TKNo,
                            COALESCE(B.TKCO01, '') + COALESCE(B.TKCO02, '') + COALESCE(B.TKCO03, '') AS TKCo,
                            B.SOLUONG AS SoLuong,
                            B.SOTIEN AS SoTien,
                            B.MATKCT AS MaTKCT
                        FROM BUTTOAN B
                        WHERE B.MACT = @MaCT
                        ORDER BY B.MABT";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaCT", maCT);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvChiTietButToan.DataSource = dt;

                    // Format columns
                    if (dgvChiTietButToan.Columns.Contains("MaBT"))
                    {
                        dgvChiTietButToan.Columns["MaBT"].HeaderText = "Mã BT";
                        dgvChiTietButToan.Columns["MaBT"].Width = 80;
                    }
                    if (dgvChiTietButToan.Columns.Contains("NoiDung"))
                    {
                        dgvChiTietButToan.Columns["NoiDung"].HeaderText = "Nội dung";
                        dgvChiTietButToan.Columns["NoiDung"].Width = 250;
                    }
                    if (dgvChiTietButToan.Columns.Contains("TKNo"))
                    {
                        dgvChiTietButToan.Columns["TKNo"].HeaderText = "TK Nợ";
                        dgvChiTietButToan.Columns["TKNo"].Width = 80;
                    }
                    if (dgvChiTietButToan.Columns.Contains("TKCo"))
                    {
                        dgvChiTietButToan.Columns["TKCo"].HeaderText = "TK Có";
                        dgvChiTietButToan.Columns["TKCo"].Width = 80;
                    }
                    if (dgvChiTietButToan.Columns.Contains("SoLuong"))
                    {
                        dgvChiTietButToan.Columns["SoLuong"].HeaderText = "Số lượng";
                        dgvChiTietButToan.Columns["SoLuong"].DefaultCellStyle.Format = "N2";
                        dgvChiTietButToan.Columns["SoLuong"].Width = 100;
                    }
                    if (dgvChiTietButToan.Columns.Contains("SoTien"))
                    {
                        dgvChiTietButToan.Columns["SoTien"].HeaderText = "Số tiền";
                        dgvChiTietButToan.Columns["SoTien"].DefaultCellStyle.Format = "N0";
                        dgvChiTietButToan.Columns["SoTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        dgvChiTietButToan.Columns["SoTien"].Width = 130;
                    }
                    if (dgvChiTietButToan.Columns.Contains("MaTKCT"))
                    {
                        dgvChiTietButToan.Columns["MaTKCT"].HeaderText = "Mã TKCT";
                        dgvChiTietButToan.Columns["MaTKCT"].Width = 100;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết bút toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Thống kê theo loại chứng từ
                    string query = @"
                        SELECT 
                            C.MALOAICT AS MaLoai,
                            CASE C.MALOAICT
                                WHEN 'BH' THEN N'Bán hàng (Bill)'
                                WHEN 'TH' THEN N'Trả hàng'
                                WHEN 'NK' THEN N'Nhập kho'
                                WHEN 'PT' THEN N'Phiếu thu'
                                WHEN 'PC' THEN N'Phiếu chi'
                                WHEN 'BC' THEN N'Báo có'
                                ELSE N'Khác'
                            END AS LoaiChungTu,
                            COUNT(*) AS SoLuong,
                            SUM((SELECT COUNT(*) FROM BUTTOAN WHERE MACT = C.MACT)) AS TongSoButToan,
                            SUM((SELECT SUM(SOTIEN) FROM BUTTOAN WHERE MACT = C.MACT)) AS TongTien
                        FROM CHUNGTU C
                        WHERE C.NGAYCT BETWEEN @TuNgay AND @DenNgay
                        GROUP BY C.MALOAICT
                        ORDER BY SoLuong DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                    cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvChungTu.DataSource = dt;

                    // Format columns
                    if (dgvChungTu.Columns.Contains("MaLoai"))
                        dgvChungTu.Columns["MaLoai"].HeaderText = "Mã loại";
                    if (dgvChungTu.Columns.Contains("LoaiChungTu"))
                        dgvChungTu.Columns["LoaiChungTu"].HeaderText = "Loại chứng từ";
                    if (dgvChungTu.Columns.Contains("SoLuong"))
                        dgvChungTu.Columns["SoLuong"].HeaderText = "Số lượng CT";
                    if (dgvChungTu.Columns.Contains("TongSoButToan"))
                        dgvChungTu.Columns["TongSoButToan"].HeaderText = "Tổng số bút toán";
                    if (dgvChungTu.Columns.Contains("TongTien"))
                    {
                        dgvChungTu.Columns["TongTien"].HeaderText = "Tổng tiền";
                        dgvChungTu.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                        dgvChungTu.Columns["TongTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvChungTu.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tạo danh sách chi tiết
                var chiTietList = new System.Collections.Generic.List<ChungTuChiTiet>();
                decimal tongTien = 0;
                
                foreach (DataGridViewRow row in dgvChungTu.Rows)
                {
                    if (row.IsNewRow) continue;

                    decimal tienCT = row.Cells["TongTien"].Value != DBNull.Value ? Convert.ToDecimal(row.Cells["TongTien"].Value) : 0;
                    tongTien += tienCT;

                    chiTietList.Add(new ChungTuChiTiet
                    {
                        NgayChungTu = Convert.ToDateTime(row.Cells["NgayChungTu"].Value),
                        SoChungTu = row.Cells["SoChungTu"].Value?.ToString() ?? "",
                        MaLoaiCT = row.Cells["MaLoaiCT"].Value?.ToString() ?? "",
                        LoaiChungTu = row.Cells["LoaiChungTu"].Value?.ToString() ?? "",
                        DienGiai = row.Cells["DienGiai"].Value?.ToString() ?? "",
                        TongTien = tienCT
                    });
                }

                // Tạo dữ liệu in
                PhieuData data = new PhieuData
                {
                    TuNgay = dtpTuNgay.Value,
                    DenNgay = dtpDenNgay.Value,
                    SoButToan = chiTietList.Count,
                    SoTien = tongTien,
                    ChiTietChungTu = chiTietList.ToArray()
                };

                PhieuInHelper printHelper = new PhieuInHelper("QLCT", data);
                printHelper.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in danh sách chứng từ: " + ex.Message + "\n\nChi tiết: " + ex.ToString(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
