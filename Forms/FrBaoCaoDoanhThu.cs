using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Linq;

namespace THNNSALEAEON
{
    /// <summary>
    /// Form Báo Cáo Doanh Thu - Hiển thị doanh thu chi tiết theo hàng hóa, khách hàng, nhân viên
    /// </summary>
    public partial class FrBaoCaoDoanhThu : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;
        private string currentViewMode = "ChiTiet"; // ChiTiet, TheoKhachHang, TheoNhanVien, TheoHangHoa, TheoThang

        public FrBaoCaoDoanhThu()
        {
            InitializeComponent();
        }

        private void FrBaoCaoDoanhThu_Load(object sender, EventArgs e)
        {
            // Mặc định là tháng hiện tại
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;
            LoadComboBoxes();
            LoadDoanhThu();
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Load Khách hàng
                    string queryKH = "SELECT MAKH, TENKH FROM KHACHHANG ORDER BY TENKH";
                    SqlDataAdapter adapterKH = new SqlDataAdapter(queryKH, conn);
                    DataTable dtKH = new DataTable();
                    adapterKH.Fill(dtKH);
                    DataRow emptyRowKH = dtKH.NewRow();
                    emptyRowKH["MAKH"] = "";
                    emptyRowKH["TENKH"] = "-- Tất cả --";
                    dtKH.Rows.InsertAt(emptyRowKH, 0);
                    cboKhachHang.DataSource = dtKH;
                    cboKhachHang.DisplayMember = "TENKH";
                    cboKhachHang.ValueMember = "MAKH";
                    cboKhachHang.SelectedIndex = 0;

                    // Load Nhân viên
                    string queryNV = "SELECT MANV, TENNV FROM NHANVIEN_ ORDER BY TENNV";
                    SqlDataAdapter adapterNV = new SqlDataAdapter(queryNV, conn);
                    DataTable dtNV = new DataTable();
                    adapterNV.Fill(dtNV);
                    DataRow emptyRowNV = dtNV.NewRow();
                    emptyRowNV["MANV"] = "";
                    emptyRowNV["TENNV"] = "-- Tất cả --";
                    dtNV.Rows.InsertAt(emptyRowNV, 0);
                    cboNhanVien.DataSource = dtNV;
                    cboNhanVien.DisplayMember = "TENNV";
                    cboNhanVien.ValueMember = "MANV";
                    cboNhanVien.SelectedIndex = 0;

                    // Load Hàng hóa
                    string querySP = "SELECT MASP, TENSP FROM SANPHAM ORDER BY TENSP";
                    SqlDataAdapter adapterSP = new SqlDataAdapter(querySP, conn);
                    DataTable dtSP = new DataTable();
                    adapterSP.Fill(dtSP);
                    DataRow emptyRowSP = dtSP.NewRow();
                    emptyRowSP["MASP"] = "";
                    emptyRowSP["TENSP"] = "-- Tất cả --";
                    dtSP.Rows.InsertAt(emptyRowSP, 0);
                    cboHangHoa.DataSource = dtSP;
                    cboHangHoa.DisplayMember = "TENSP";
                    cboHangHoa.ValueMember = "MASP";
                    cboHangHoa.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDoanhThu()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Query lấy doanh thu chi tiết từ CHITIETBILL
                    string query = @"
                        SELECT 
                            ROW_NUMBER() OVER (ORDER BY B.NGAYLAPBILL DESC, C.MASP) AS STT,
                            C.MASP AS MaHang,
                            S.TENSP AS TenHang,
                            ISNULL(K.TENKH, N'Khách lẻ') AS TenKhachHang,
                            ISNULL(N.TENNV, N'') AS TenNhanVien,
                            S.DONGIABAN AS DonGia,
                            ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) AS SoLuong,
                            ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) * ISNULL(S.DONGIABAN, 0) AS ThanhTien,
                            ISNULL(G.PHANTRAMGIAM, 0) AS GiamGia,
                            ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) * ISNULL(S.DONGIABAN, 0) * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0) AS TongThu,
                            B.NGAYLAPBILL AS NgayLapBill,
                            B.MASOBILL AS MaSoBill
                        FROM CHITIETBILL C
                        INNER JOIN DMBILL B ON C.MASOBILL = B.MASOBILL
                        INNER JOIN SANPHAM S ON C.MASP = S.MASP
                        LEFT JOIN KHACHHANG K ON B.MAKH = K.MAKH
                        LEFT JOIN NHANVIEN_ N ON B.MANV = N.MANV
                        LEFT JOIN GIAMGIA G ON C.MAGG = G.MAGG
                        WHERE B.NGAYLAPBILL BETWEEN @TuNgay AND @DenNgay
                            AND B.MASOBILL LIKE 'BH%'";

                    // Thêm điều kiện filter
                    if (cboKhachHang.SelectedIndex > 0 && cboKhachHang.SelectedValue != null)
                    {
                        query += " AND B.MAKH = @MaKH";
                    }

                    if (cboNhanVien.SelectedIndex > 0 && cboNhanVien.SelectedValue != null)
                    {
                        query += " AND B.MANV = @MaNV";
                    }

                    if (cboHangHoa.SelectedIndex > 0 && cboHangHoa.SelectedValue != null)
                    {
                        query += " AND C.MASP = @MaSP";
                    }

                    query += " ORDER BY B.NGAYLAPBILL DESC, C.MASP";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                    cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1));

                    if (cboKhachHang.SelectedIndex > 0 && cboKhachHang.SelectedValue != null)
                    {
                        cmd.Parameters.AddWithValue("@MaKH", cboKhachHang.SelectedValue);
                    }

                    if (cboNhanVien.SelectedIndex > 0 && cboNhanVien.SelectedValue != null)
                    {
                        cmd.Parameters.AddWithValue("@MaNV", cboNhanVien.SelectedValue);
                    }

                    if (cboHangHoa.SelectedIndex > 0 && cboHangHoa.SelectedValue != null)
                    {
                        cmd.Parameters.AddWithValue("@MaSP", cboHangHoa.SelectedValue);
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvDoanhThu.DataSource = dt;

                    // Format columns
                    FormatColumns();

                    // Tính tổng doanh thu
                    decimal tongDoanhThu = 0;
                    decimal tongSoLuong = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        tongDoanhThu += Convert.ToDecimal(row["TongThu"]);
                        tongSoLuong += Convert.ToDecimal(row["SoLuong"]);
                    }
                    txtTongDoanhThu.Text = tongDoanhThu.ToString("N0");
                    lblSoLuong.Text = $"Tổng số: {dt.Rows.Count} dòng | Tổng SL: {tongSoLuong:N0}";

                    // Load chart data
                    LoadChartData(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải doanh thu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatColumns()
        {
            if (dgvDoanhThu.Columns.Contains("STT"))
            {
                dgvDoanhThu.Columns["STT"].HeaderText = "STT";
                dgvDoanhThu.Columns["STT"].Width = 50;
                dgvDoanhThu.Columns["STT"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvDoanhThu.Columns.Contains("MaHang"))
            {
                dgvDoanhThu.Columns["MaHang"].HeaderText = "Mã hàng";
                dgvDoanhThu.Columns["MaHang"].Width = 100;
            }
            if (dgvDoanhThu.Columns.Contains("TenHang"))
            {
                dgvDoanhThu.Columns["TenHang"].HeaderText = "Tên hàng";
                dgvDoanhThu.Columns["TenHang"].Width = 150;
            }
            if (dgvDoanhThu.Columns.Contains("TenKhachHang"))
            {
                dgvDoanhThu.Columns["TenKhachHang"].HeaderText = "Tên khách hàng";
                dgvDoanhThu.Columns["TenKhachHang"].Width = 150;
            }
            if (dgvDoanhThu.Columns.Contains("TenNhanVien"))
            {
                dgvDoanhThu.Columns["TenNhanVien"].HeaderText = "Nhân viên";
                dgvDoanhThu.Columns["TenNhanVien"].Width = 120;
            }
            if (dgvDoanhThu.Columns.Contains("DonGia"))
            {
                dgvDoanhThu.Columns["DonGia"].HeaderText = "Đơn giá";
                dgvDoanhThu.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                dgvDoanhThu.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDoanhThu.Columns["DonGia"].Width = 120;
            }
            if (dgvDoanhThu.Columns.Contains("SoLuong"))
            {
                dgvDoanhThu.Columns["SoLuong"].HeaderText = "Số lượng";
                dgvDoanhThu.Columns["SoLuong"].DefaultCellStyle.Format = "N0";
                dgvDoanhThu.Columns["SoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDoanhThu.Columns["SoLuong"].Width = 100;
            }
            if (dgvDoanhThu.Columns.Contains("ThanhTien"))
            {
                dgvDoanhThu.Columns["ThanhTien"].HeaderText = "Thành tiền";
                dgvDoanhThu.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                dgvDoanhThu.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDoanhThu.Columns["ThanhTien"].Width = 120;
            }
            if (dgvDoanhThu.Columns.Contains("GiamGia"))
            {
                dgvDoanhThu.Columns["GiamGia"].HeaderText = "Giảm giá (%)";
                dgvDoanhThu.Columns["GiamGia"].DefaultCellStyle.Format = "N0";
                dgvDoanhThu.Columns["GiamGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDoanhThu.Columns["GiamGia"].Width = 100;
            }
            if (dgvDoanhThu.Columns.Contains("TongThu"))
            {
                dgvDoanhThu.Columns["TongThu"].HeaderText = "Tổng thu";
                dgvDoanhThu.Columns["TongThu"].DefaultCellStyle.Format = "N0";
                dgvDoanhThu.Columns["TongThu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDoanhThu.Columns["TongThu"].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
                dgvDoanhThu.Columns["TongThu"].Width = 130;
            }
            if (dgvDoanhThu.Columns.Contains("NgayLapBill"))
            {
                dgvDoanhThu.Columns["NgayLapBill"].HeaderText = "Ngày";
                dgvDoanhThu.Columns["NgayLapBill"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvDoanhThu.Columns["NgayLapBill"].Width = 100;
            }
            if (dgvDoanhThu.Columns.Contains("MaSoBill"))
            {
                dgvDoanhThu.Columns["MaSoBill"].HeaderText = "Mã Bill";
                dgvDoanhThu.Columns["MaSoBill"].Width = 100;
            }
        }

        private void LoadChartData(DataTable dt)
        {
            try
            {
                // Ẩn chart nếu không có reference
                if (grpChart != null)
                {
                    grpChart.Visible = false;
                }
                
                // TODO: Thêm reference System.Windows.Forms.DataVisualization để sử dụng Chart control
                // Hoặc cài đặt NuGet package: Install-Package System.Windows.Forms.DataVisualization
            }
            catch (Exception ex)
            {
                // Nếu không có Chart control, ẩn group box chart
                if (grpChart != null)
                {
                    grpChart.Visible = false;
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDoanhThu();
        }

        private void btnThongKeTheoKhachHang_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            ISNULL(K.TENKH, N'Khách lẻ') AS TenKhachHang,
                            COUNT(DISTINCT B.MASOBILL) AS SoDonHang,
                            SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0)) AS TongSoLuong,
                            SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) * ISNULL(S.DONGIABAN, 0) * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0)) AS TongDoanhThu
                        FROM CHITIETBILL C
                        INNER JOIN DMBILL B ON C.MASOBILL = B.MASOBILL
                        INNER JOIN SANPHAM S ON C.MASP = S.MASP
                        LEFT JOIN KHACHHANG K ON B.MAKH = K.MAKH
                        LEFT JOIN GIAMGIA G ON C.MAGG = G.MAGG
                        WHERE B.NGAYLAPBILL BETWEEN @TuNgay AND @DenNgay
                            AND B.MASOBILL LIKE 'BH%'";

                    if (cboNhanVien.SelectedIndex > 0 && cboNhanVien.SelectedValue != null)
                    {
                        query += " AND B.MANV = @MaNV";
                    }

                    query += @"
                        GROUP BY ISNULL(K.TENKH, N'Khách lẻ')
                        ORDER BY TongDoanhThu DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                    cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1));

                    if (cboNhanVien.SelectedIndex > 0 && cboNhanVien.SelectedValue != null)
                    {
                        cmd.Parameters.AddWithValue("@MaNV", cboNhanVien.SelectedValue);
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvDoanhThu.DataSource = dt;
                    FormatColumnsThongKe("KhachHang");

                    decimal tongDoanhThu = dt.AsEnumerable().Sum(r => Convert.ToDecimal(r["TongDoanhThu"]));
                    txtTongDoanhThu.Text = tongDoanhThu.ToString("N0");
                    lblSoLuong.Text = $"Tổng số: {dt.Rows.Count} khách hàng";

                    LoadChartDataThongKe(dt, "TenKhachHang", "TongDoanhThu");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThongKeTheoNhanVien_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            ISNULL(N.TENNV, N'Chưa xác định') AS TenNhanVien,
                            COUNT(DISTINCT B.MASOBILL) AS SoDonHang,
                            SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0)) AS TongSoLuong,
                            SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) * ISNULL(S.DONGIABAN, 0) * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0)) AS TongDoanhThu
                        FROM CHITIETBILL C
                        INNER JOIN DMBILL B ON C.MASOBILL = B.MASOBILL
                        INNER JOIN SANPHAM S ON C.MASP = S.MASP
                        LEFT JOIN NHANVIEN_ N ON B.MANV = N.MANV
                        LEFT JOIN GIAMGIA G ON C.MAGG = G.MAGG
                        WHERE B.NGAYLAPBILL BETWEEN @TuNgay AND @DenNgay
                            AND B.MASOBILL LIKE 'BH%'";

                    if (cboKhachHang.SelectedIndex > 0 && cboKhachHang.SelectedValue != null)
                    {
                        query += " AND B.MAKH = @MaKH";
                    }

                    query += @"
                        GROUP BY ISNULL(N.TENNV, N'Chưa xác định')
                        ORDER BY TongDoanhThu DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                    cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1));

                    if (cboKhachHang.SelectedIndex > 0 && cboKhachHang.SelectedValue != null)
                    {
                        cmd.Parameters.AddWithValue("@MaKH", cboKhachHang.SelectedValue);
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvDoanhThu.DataSource = dt;
                    FormatColumnsThongKe("NhanVien");

                    decimal tongDoanhThu = dt.AsEnumerable().Sum(r => Convert.ToDecimal(r["TongDoanhThu"]));
                    txtTongDoanhThu.Text = tongDoanhThu.ToString("N0");
                    lblSoLuong.Text = $"Tổng số: {dt.Rows.Count} nhân viên";

                    LoadChartDataThongKe(dt, "TenNhanVien", "TongDoanhThu");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThongKeTheoHangHoa_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            C.MASP AS MaHang,
                            S.TENSP AS TenHang,
                            COUNT(DISTINCT B.MASOBILL) AS SoDonHang,
                            SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0)) AS TongSoLuong,
                            SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) * ISNULL(S.DONGIABAN, 0) * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0)) AS TongDoanhThu
                        FROM CHITIETBILL C
                        INNER JOIN DMBILL B ON C.MASOBILL = B.MASOBILL
                        INNER JOIN SANPHAM S ON C.MASP = S.MASP
                        LEFT JOIN GIAMGIA G ON C.MAGG = G.MAGG
                        WHERE B.NGAYLAPBILL BETWEEN @TuNgay AND @DenNgay
                            AND B.MASOBILL LIKE 'BH%'";

                    if (cboKhachHang.SelectedIndex > 0 && cboKhachHang.SelectedValue != null)
                    {
                        query += " AND B.MAKH = @MaKH";
                    }

                    if (cboNhanVien.SelectedIndex > 0 && cboNhanVien.SelectedValue != null)
                    {
                        query += " AND B.MANV = @MaNV";
                    }

                    query += @"
                        GROUP BY C.MASP, S.TENSP
                        ORDER BY TongDoanhThu DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                    cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1));

                    if (cboKhachHang.SelectedIndex > 0 && cboKhachHang.SelectedValue != null)
                    {
                        cmd.Parameters.AddWithValue("@MaKH", cboKhachHang.SelectedValue);
                    }

                    if (cboNhanVien.SelectedIndex > 0 && cboNhanVien.SelectedValue != null)
                    {
                        cmd.Parameters.AddWithValue("@MaNV", cboNhanVien.SelectedValue);
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvDoanhThu.DataSource = dt;
                    FormatColumnsThongKe("HangHoa");

                    decimal tongDoanhThu = dt.AsEnumerable().Sum(r => Convert.ToDecimal(r["TongDoanhThu"]));
                    txtTongDoanhThu.Text = tongDoanhThu.ToString("N0");
                    lblSoLuong.Text = $"Tổng số: {dt.Rows.Count} mặt hàng";

                    LoadChartDataThongKe(dt, "TenHang", "TongDoanhThu");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThongKeTheoThang_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            YEAR(B.NGAYLAPBILL) AS Nam,
                            MONTH(B.NGAYLAPBILL) AS Thang,
                            COUNT(DISTINCT B.MASOBILL) AS SoDonHang,
                            SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0)) AS TongSoLuong,
                            SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) * ISNULL(S.DONGIABAN, 0) * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0)) AS TongDoanhThu
                        FROM CHITIETBILL C
                        INNER JOIN DMBILL B ON C.MASOBILL = B.MASOBILL
                        INNER JOIN SANPHAM S ON C.MASP = S.MASP
                        LEFT JOIN GIAMGIA G ON C.MAGG = G.MAGG
                        WHERE B.NGAYLAPBILL BETWEEN @TuNgay AND @DenNgay
                            AND B.MASOBILL LIKE 'BH%'";

                    if (cboKhachHang.SelectedIndex > 0 && cboKhachHang.SelectedValue != null)
                    {
                        query += " AND B.MAKH = @MaKH";
                    }

                    if (cboNhanVien.SelectedIndex > 0 && cboNhanVien.SelectedValue != null)
                    {
                        query += " AND B.MANV = @MaNV";
                    }

                    query += @"
                        GROUP BY YEAR(B.NGAYLAPBILL), MONTH(B.NGAYLAPBILL)
                        ORDER BY Nam DESC, Thang DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                    cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1));

                    if (cboKhachHang.SelectedIndex > 0 && cboKhachHang.SelectedValue != null)
                    {
                        cmd.Parameters.AddWithValue("@MaKH", cboKhachHang.SelectedValue);
                    }

                    if (cboNhanVien.SelectedIndex > 0 && cboNhanVien.SelectedValue != null)
                    {
                        cmd.Parameters.AddWithValue("@MaNV", cboNhanVien.SelectedValue);
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Thêm cột hiển thị tháng/năm
                    dt.Columns.Add("ThangNam", typeof(string));
                    foreach (DataRow row in dt.Rows)
                    {
                        row["ThangNam"] = $"{row["Thang"]}/{row["Nam"]}";
                    }

                    dgvDoanhThu.DataSource = dt;
                    FormatColumnsThongKe("Thang");

                    decimal tongDoanhThu = dt.AsEnumerable().Sum(r => Convert.ToDecimal(r["TongDoanhThu"]));
                    txtTongDoanhThu.Text = tongDoanhThu.ToString("N0");
                    lblSoLuong.Text = $"Tổng số: {dt.Rows.Count} tháng";

                    LoadChartDataThongKe(dt, "ThangNam", "TongDoanhThu");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatColumnsThongKe(string mode)
        {
            dgvDoanhThu.Columns.Clear();

            switch (mode)
            {
                case "KhachHang":
                    if (dgvDoanhThu.DataSource != null)
                    {
                        var dt = (DataTable)dgvDoanhThu.DataSource;
                        foreach (DataColumn col in dt.Columns)
                        {
                            var dgvCol = new DataGridViewTextBoxColumn
                            {
                                Name = col.ColumnName,
                                HeaderText = col.ColumnName,
                                DataPropertyName = col.ColumnName
                            };

                            if (col.ColumnName == "TongDoanhThu" || col.ColumnName == "TongSoLuong" || col.ColumnName == "SoDonHang")
                            {
                                dgvCol.DefaultCellStyle.Format = "N0";
                                dgvCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            }

                            if (col.ColumnName == "TenKhachHang")
                            {
                                dgvCol.HeaderText = "Khách hàng";
                                dgvCol.Width = 200;
                            }
                            else if (col.ColumnName == "SoDonHang")
                            {
                                dgvCol.HeaderText = "Số đơn hàng";
                                dgvCol.Width = 100;
                            }
                            else if (col.ColumnName == "TongSoLuong")
                            {
                                dgvCol.HeaderText = "Tổng số lượng";
                                dgvCol.Width = 120;
                            }
                            else if (col.ColumnName == "TongDoanhThu")
                            {
                                dgvCol.HeaderText = "Tổng doanh thu";
                                dgvCol.Width = 150;
                                dgvCol.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
                            }

                            dgvDoanhThu.Columns.Add(dgvCol);
                        }
                    }
                    break;

                case "NhanVien":
                    if (dgvDoanhThu.DataSource != null)
                    {
                        var dt = (DataTable)dgvDoanhThu.DataSource;
                        foreach (DataColumn col in dt.Columns)
                        {
                            var dgvCol = new DataGridViewTextBoxColumn
                            {
                                Name = col.ColumnName,
                                HeaderText = col.ColumnName,
                                DataPropertyName = col.ColumnName
                            };

                            if (col.ColumnName == "TongDoanhThu" || col.ColumnName == "TongSoLuong" || col.ColumnName == "SoDonHang")
                            {
                                dgvCol.DefaultCellStyle.Format = "N0";
                                dgvCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            }

                            if (col.ColumnName == "TenNhanVien")
                            {
                                dgvCol.HeaderText = "Nhân viên";
                                dgvCol.Width = 200;
                            }
                            else if (col.ColumnName == "SoDonHang")
                            {
                                dgvCol.HeaderText = "Số đơn hàng";
                                dgvCol.Width = 100;
                            }
                            else if (col.ColumnName == "TongSoLuong")
                            {
                                dgvCol.HeaderText = "Tổng số lượng";
                                dgvCol.Width = 120;
                            }
                            else if (col.ColumnName == "TongDoanhThu")
                            {
                                dgvCol.HeaderText = "Tổng doanh thu";
                                dgvCol.Width = 150;
                                dgvCol.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
                            }

                            dgvDoanhThu.Columns.Add(dgvCol);
                        }
                    }
                    break;

                case "HangHoa":
                    if (dgvDoanhThu.DataSource != null)
                    {
                        var dt = (DataTable)dgvDoanhThu.DataSource;
                        foreach (DataColumn col in dt.Columns)
                        {
                            var dgvCol = new DataGridViewTextBoxColumn
                            {
                                Name = col.ColumnName,
                                HeaderText = col.ColumnName,
                                DataPropertyName = col.ColumnName
                            };

                            if (col.ColumnName == "TongDoanhThu" || col.ColumnName == "TongSoLuong" || col.ColumnName == "SoDonHang")
                            {
                                dgvCol.DefaultCellStyle.Format = "N0";
                                dgvCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            }

                            if (col.ColumnName == "MaHang")
                            {
                                dgvCol.HeaderText = "Mã hàng";
                                dgvCol.Width = 100;
                            }
                            else if (col.ColumnName == "TenHang")
                            {
                                dgvCol.HeaderText = "Tên hàng";
                                dgvCol.Width = 200;
                            }
                            else if (col.ColumnName == "SoDonHang")
                            {
                                dgvCol.HeaderText = "Số đơn hàng";
                                dgvCol.Width = 100;
                            }
                            else if (col.ColumnName == "TongSoLuong")
                            {
                                dgvCol.HeaderText = "Tổng số lượng";
                                dgvCol.Width = 120;
                            }
                            else if (col.ColumnName == "TongDoanhThu")
                            {
                                dgvCol.HeaderText = "Tổng doanh thu";
                                dgvCol.Width = 150;
                                dgvCol.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
                            }

                            dgvDoanhThu.Columns.Add(dgvCol);
                        }
                    }
                    break;

                case "Thang":
                    if (dgvDoanhThu.DataSource != null)
                    {
                        var dt = (DataTable)dgvDoanhThu.DataSource;
                        foreach (DataColumn col in dt.Columns)
                        {
                            if (col.ColumnName == "Nam" || col.ColumnName == "Thang") continue;

                            var dgvCol = new DataGridViewTextBoxColumn
                            {
                                Name = col.ColumnName,
                                HeaderText = col.ColumnName,
                                DataPropertyName = col.ColumnName
                            };

                            if (col.ColumnName == "TongDoanhThu" || col.ColumnName == "TongSoLuong" || col.ColumnName == "SoDonHang")
                            {
                                dgvCol.DefaultCellStyle.Format = "N0";
                                dgvCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            }

                            if (col.ColumnName == "ThangNam")
                            {
                                dgvCol.HeaderText = "Tháng/Năm";
                                dgvCol.Width = 100;
                            }
                            else if (col.ColumnName == "SoDonHang")
                            {
                                dgvCol.HeaderText = "Số đơn hàng";
                                dgvCol.Width = 100;
                            }
                            else if (col.ColumnName == "TongSoLuong")
                            {
                                dgvCol.HeaderText = "Tổng số lượng";
                                dgvCol.Width = 120;
                            }
                            else if (col.ColumnName == "TongDoanhThu")
                            {
                                dgvCol.HeaderText = "Tổng doanh thu";
                                dgvCol.Width = 150;
                                dgvCol.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
                            }

                            dgvDoanhThu.Columns.Add(dgvCol);
                        }
                    }
                    break;
            }
        }

        private void LoadChartDataThongKe(DataTable dt, string labelColumn, string valueColumn)
        {
            try
            {
                // Ẩn chart nếu không có reference
                if (grpChart != null)
                {
                    grpChart.Visible = false;
                }
                
                // TODO: Thêm reference System.Windows.Forms.DataVisualization để sử dụng Chart control
                // Hoặc cài đặt NuGet package: Install-Package System.Windows.Forms.DataVisualization
            }
            catch (Exception ex)
            {
                // Nếu không có Chart control, bỏ qua
                if (grpChart != null)
                {
                    grpChart.Visible = false;
                }
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDoanhThu.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tạo danh sách chi tiết
                var chiTietList = new System.Collections.Generic.List<BaoCaoChiTiet>();
                
                foreach (DataGridViewRow row in dgvDoanhThu.Rows)
                {
                    if (row.IsNewRow) continue;

                    DateTime ngayCT = DateTime.Now;
                    if (row.Cells["NgayLapBill"] != null && row.Cells["NgayLapBill"].Value != null)
                    {
                        DateTime.TryParse(row.Cells["NgayLapBill"].Value.ToString(), out ngayCT);
                    }

                    string soCT = row.Cells["MaSoBill"]?.Value?.ToString() ?? "";
                    string noiDung = "";
                    if (row.Cells["TenHang"] != null) noiDung += row.Cells["TenHang"].Value?.ToString() ?? "";
                    if (row.Cells["TenKhachHang"] != null) noiDung += " - " + (row.Cells["TenKhachHang"].Value?.ToString() ?? "");

                    decimal soTien = 0;
                    if (row.Cells["TongThu"] != null && row.Cells["TongThu"].Value != null)
                    {
                        decimal.TryParse(row.Cells["TongThu"].Value.ToString(), out soTien);
                    }
                    else if (row.Cells["TongDoanhThu"] != null && row.Cells["TongDoanhThu"].Value != null)
                    {
                        decimal.TryParse(row.Cells["TongDoanhThu"].Value.ToString(), out soTien);
                    }

                    chiTietList.Add(new BaoCaoChiTiet
                    {
                        NgayChungTu = ngayCT,
                        SoChungTu = soCT,
                        NoiDung = noiDung,
                        SoTien = soTien
                    });
                }

                // Parse số liệu
                decimal tongDoanhThu = 0;
                decimal.TryParse(txtTongDoanhThu.Text.Replace(",", ""), out tongDoanhThu);

                // Tạo dữ liệu in
                PhieuData data = new PhieuData
                {
                    TuNgay = dtpTuNgay.Value,
                    DenNgay = dtpDenNgay.Value,
                    SoButToan = chiTietList.Count,
                    SoTien = tongDoanhThu,
                    ChiTietBaoCao = chiTietList.ToArray()
                };

                PhieuInHelper printHelper = new PhieuInHelper("BCDT", data);
                printHelper.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in báo cáo: " + ex.Message + "\n\nChi tiết: " + ex.ToString(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            cboKhachHang.SelectedIndex = 0;
            cboNhanVien.SelectedIndex = 0;
            cboHangHoa.SelectedIndex = 0;
            LoadDoanhThu();
        }
    }
}
