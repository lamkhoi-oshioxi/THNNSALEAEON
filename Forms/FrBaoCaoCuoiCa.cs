using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    /// <summary>
    /// Form Báo cáo bán hàng cuối ca - Thống kê doanh thu theo nhân viên và ca làm việc
    /// </summary>
    public partial class FrBaoCaoCuoiCa : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;

        public FrBaoCaoCuoiCa()
        {
            InitializeComponent();
        }

        private void FrBaoCaoCuoiCa_Load(object sender, EventArgs e)
        {
            LoadNhanVien();
            dtpTuNgay.Value = DateTime.Now.Date;
            dtpDenNgay.Value = DateTime.Now.Date.AddHours(23).AddMinutes(59);
            dgvChiTietBill.CellDoubleClick += dgvChiTietBill_CellDoubleClick;
        }

        private void LoadNhanVien()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT MANV, TENNV FROM NHANVIEN_ ORDER BY TENNV";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    DataRow allRow = dt.NewRow();
                    allRow["MANV"] = "ALL";
                    allRow["TENNV"] = "-- Tất cả nhân viên --";
                    dt.Rows.InsertAt(allRow, 0);

                    cboNhanVien.DataSource = dt;
                    cboNhanVien.DisplayMember = "TENNV";
                    cboNhanVien.ValueMember = "MANV";
                    cboNhanVien.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Lấy thông tin lọc
                    string maNV = cboNhanVien.SelectedValue.ToString();
                    DateTime tuNgay = dtpTuNgay.Value.Date;
                    DateTime denNgay = dtpDenNgay.Value.Date.AddHours(23).AddMinutes(59).AddSeconds(59);

                    // 1. Thống kê tổng quan
                    LoadThongKeTongQuan(conn, maNV, tuNgay, denNgay);

                    // 2. Chi tiết các bill
                    LoadChiTietBill(conn, maNV, tuNgay, denNgay);

                    // 3. Thống kê theo phương thức thanh toán
                    LoadThongKeTheoPTTT(conn, maNV, tuNgay, denNgay);

                    // 4. Thống kê theo loại bill
                    LoadThongKeTheoLoaiBill(conn, maNV, tuNgay, denNgay);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadThongKeTongQuan(SqlConnection conn, string maNV, DateTime tuNgay, DateTime denNgay)
        {
            string whereClause = maNV == "ALL" ? "" : " AND B.MANV = @MaNV";
            
            string query = $@"
                SELECT 
                    COUNT(DISTINCT B.MASOBILL) AS SOBILL,
                    ISNULL(SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) * ISNULL(S.DONGIABAN, 0) * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0)), 0) AS TONGTRUOCVAT,
                    ISNULL(SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) * ISNULL(S.DONGIABAN, 0) * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0) * (1 + ISNULL(B.THUESUAT, 0) / 100.0)), 0) AS TONGDOANHTHU,
                    ISNULL(SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0)), 0) AS TONGSOLUONG
                FROM DMBILL B
                LEFT JOIN CHITIETBILL C ON B.MASOBILL = C.MASOBILL
                LEFT JOIN SANPHAM S ON C.MASP = S.MASP
                LEFT JOIN GIAMGIA G ON C.MAGG = G.MAGG
                WHERE B.NGAYLAPBILL >= @TuNgay AND B.NGAYLAPBILL <= @DenNgay
                {whereClause}";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
            cmd.Parameters.AddWithValue("@DenNgay", denNgay);
            if (maNV != "ALL")
                cmd.Parameters.AddWithValue("@MaNV", maNV);

            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                txtSoBill.Text = reader["SOBILL"].ToString();
                txtTongTruocVAT.Text = Convert.ToDecimal(reader["TONGTRUOCVAT"]).ToString("N0");
                decimal tongDoanhThu = Convert.ToDecimal(reader["TONGDOANHTHU"]);
                decimal tongTruocVAT = Convert.ToDecimal(reader["TONGTRUOCVAT"]);
                decimal tienVAT = tongDoanhThu - tongTruocVAT;
                txtTienVAT.Text = tienVAT.ToString("N0");
                txtTongDoanhThu.Text = tongDoanhThu.ToString("N0");
                txtTongSoLuong.Text = Convert.ToDecimal(reader["TONGSOLUONG"]).ToString("N0");
            }
            reader.Close();
        }

        private void LoadChiTietBill(SqlConnection conn, string maNV, DateTime tuNgay, DateTime denNgay)
        {
            string whereClause = maNV == "ALL" ? "" : " AND B.MANV = @MaNV";

            string query = $@"
                SELECT 
                    B.NGAYLAPBILL AS NGAYLAPHD,
                    B.MASOBILL AS SOHOADON,
                    B.MAKH AS MAKH,
                    K.TENKH AS TENKHACHHANG,
                    B.MANV AS MANV,
                    ISNULL(TKC.TENTKCT, N'') AS GHICHU,
                    P.TENPTTT AS PHUONGTHUCTHANHTOAN,
                    ISNULL(SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) * ISNULL(S.DONGIABAN, 0) * 
                        (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0) * 
                        (1 + ISNULL(B.THUESUAT, 0) / 100.0)), 0) AS TONGTIEN,
                    ISNULL(SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0)), 0) AS SOLUONG
                FROM DMBILL B
                LEFT JOIN NHANVIEN_ N ON B.MANV = N.MANV
                LEFT JOIN KHACHHANG K ON B.MAKH = K.MAKH
                LEFT JOIN PTTHANHTOAN P ON B.MAPTTT = P.MAPTTT
                LEFT JOIN TAIKHOANCT TKC ON K.MAKH = TKC.MAKH
                LEFT JOIN CHITIETBILL C ON B.MASOBILL = C.MASOBILL
                LEFT JOIN SANPHAM S ON C.MASP = S.MASP
                LEFT JOIN GIAMGIA G ON C.MAGG = G.MAGG
                WHERE B.NGAYLAPBILL >= @TuNgay AND B.NGAYLAPBILL <= @DenNgay
                {whereClause}
                GROUP BY B.NGAYLAPBILL, B.MASOBILL, B.MAKH, K.TENKH, B.MANV, TKC.TENTKCT, P.TENPTTT
                ORDER BY B.NGAYLAPBILL DESC, B.MASOBILL DESC";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
            cmd.Parameters.AddWithValue("@DenNgay", denNgay);
            if (maNV != "ALL")
                cmd.Parameters.AddWithValue("@MaNV", maNV);

            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvChiTietBill.DataSource = dt;

            if (dgvChiTietBill.Columns.Count > 0)
            {
                dgvChiTietBill.Columns["NGAYLAPHD"].HeaderText = "Ngày lập HĐ";
                dgvChiTietBill.Columns["SOHOADON"].HeaderText = "Số hóa đơn";
                dgvChiTietBill.Columns["MAKH"].HeaderText = "Mã KH";
                dgvChiTietBill.Columns["TENKHACHHANG"].HeaderText = "Tên khách hàng";
                dgvChiTietBill.Columns["MANV"].HeaderText = "Mã NV";
                dgvChiTietBill.Columns["GHICHU"].HeaderText = "Ghi chú";
                dgvChiTietBill.Columns["PHUONGTHUCTHANHTOAN"].HeaderText = "PT thanh toán";
                dgvChiTietBill.Columns["TONGTIEN"].HeaderText = "Tổng tiền";
                dgvChiTietBill.Columns["TONGTIEN"].DefaultCellStyle.Format = "N0";
                dgvChiTietBill.Columns["SOLUONG"].HeaderText = "Số lượng";
                dgvChiTietBill.Columns["SOLUONG"].DefaultCellStyle.Format = "N2";
            }
        }

        private void LoadThongKeTheoLoaiBill(SqlConnection conn, string maNV, DateTime tuNgay, DateTime denNgay)
        {
            string whereClause = maNV == "ALL" ? "" : " AND B.MANV = @MaNV";

            string query = $@"
                SELECT 
                    B.MASOBILL,
                    C.MASP AS MAHANGHOA,
                    S.TENSP AS TENHANGHOA,
                    S.DVTINH AS DONVITINH,
                    ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) AS SOLUONG,
                    ISNULL(S.DONGIABAN, 0) AS DONGIA,
                    ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) * ISNULL(S.DONGIABAN, 0) * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0) AS THANHTIEN,
                    ISNULL((
                        SELECT TOP 1 BT.TKNO01
                        FROM BUTTOAN BT
                        INNER JOIN CHUNGTU CT ON BT.MACT = CT.MACT
                        WHERE CT.SOCT = B.MASOBILL
                    ), '') AS TKNO,
                    ISNULL((
                        SELECT TOP 1 BT.TKCO01
                        FROM BUTTOAN BT
                        INNER JOIN CHUNGTU CT ON BT.MACT = CT.MACT
                        WHERE CT.SOCT = B.MASOBILL
                    ), '') AS TKCO,
                    B.LOAIBILL,
                    P.TENPTTT AS PTTHANHTOAN,
                    C.MAGG AS MAGIAMGIA,
                    ISNULL(G.PHANTRAMGIAM, 0) AS PHANTRAMGIAM,
                    ISNULL(S.DONGIABAN, 0) * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0) AS GIATHUCBAN,
                    N.TENNV AS NHANVIEN
                FROM DMBILL B
                INNER JOIN CHITIETBILL C ON B.MASOBILL = C.MASOBILL
                LEFT JOIN SANPHAM S ON C.MASP = S.MASP
                LEFT JOIN GIAMGIA G ON C.MAGG = G.MAGG
                LEFT JOIN PTTHANHTOAN P ON B.MAPTTT = P.MAPTTT
                LEFT JOIN NHANVIEN_ N ON B.MANV = N.MANV
                WHERE B.NGAYLAPBILL >= @TuNgay AND B.NGAYLAPBILL <= @DenNgay
                {whereClause}
                ORDER BY B.NGAYLAPBILL DESC, B.MASOBILL, C.MASP";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
            cmd.Parameters.AddWithValue("@DenNgay", denNgay);
            if (maNV != "ALL")
                cmd.Parameters.AddWithValue("@MaNV", maNV);

            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvTheoLoaiBill.DataSource = dt;

            if (dgvTheoLoaiBill.Columns.Count > 0)
            {
                dgvTheoLoaiBill.Columns["MASOBILL"].HeaderText = "Số HĐ";
                dgvTheoLoaiBill.Columns["MAHANGHOA"].HeaderText = "Mã HH";
                dgvTheoLoaiBill.Columns["TENHANGHOA"].HeaderText = "Tên hàng hóa";
                dgvTheoLoaiBill.Columns["DONVITINH"].HeaderText = "ĐVT";
                dgvTheoLoaiBill.Columns["SOLUONG"].HeaderText = "SL";
                dgvTheoLoaiBill.Columns["SOLUONG"].DefaultCellStyle.Format = "N2";
                dgvTheoLoaiBill.Columns["DONGIA"].HeaderText = "Đơn giá";
                dgvTheoLoaiBill.Columns["DONGIA"].DefaultCellStyle.Format = "N0";
                dgvTheoLoaiBill.Columns["THANHTIEN"].HeaderText = "Thành tiền";
                dgvTheoLoaiBill.Columns["THANHTIEN"].DefaultCellStyle.Format = "N0";
                dgvTheoLoaiBill.Columns["TKNO"].HeaderText = "TK Nợ";
                dgvTheoLoaiBill.Columns["TKCO"].HeaderText = "TK Có";
                dgvTheoLoaiBill.Columns["LOAIBILL"].HeaderText = "Loại";
                dgvTheoLoaiBill.Columns["PTTHANHTOAN"].HeaderText = "PTTT";
                dgvTheoLoaiBill.Columns["MAGIAMGIA"].HeaderText = "Mã GG";
                dgvTheoLoaiBill.Columns["PHANTRAMGIAM"].HeaderText = "% GG";
                dgvTheoLoaiBill.Columns["GIATHUCBAN"].HeaderText = "Giá bán";
                dgvTheoLoaiBill.Columns["GIATHUCBAN"].DefaultCellStyle.Format = "N0";
                dgvTheoLoaiBill.Columns["NHANVIEN"].HeaderText = "NV";
            }
        }

        private void LoadThongKeTheoPTTT(SqlConnection conn, string maNV, DateTime tuNgay, DateTime denNgay)
        {
            string whereClause = maNV == "ALL" ? "" : " AND B.MANV = @MaNV";

            string query = $@"
                SELECT 
                    ISNULL(P.TENPTTT, N'Chưa xác định') AS PHUONGTHUC,
                    COUNT(DISTINCT B.MASOBILL) AS SOBILL,
                    ISNULL(SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) * ISNULL(S.DONGIABAN, 0) * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0) * (1 + ISNULL(B.THUESUAT, 0) / 100.0)), 0) AS DOANHTHU
                FROM DMBILL B
                LEFT JOIN PTTHANHTOAN P ON B.MAPTTT = P.MAPTTT
                LEFT JOIN CHITIETBILL C ON B.MASOBILL = C.MASOBILL
                LEFT JOIN SANPHAM S ON C.MASP = S.MASP
                LEFT JOIN GIAMGIA G ON C.MAGG = G.MAGG
                WHERE B.NGAYLAPBILL >= @TuNgay AND B.NGAYLAPBILL <= @DenNgay
                {whereClause}
                GROUP BY P.TENPTTT
                ORDER BY DOANHTHU DESC";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
            cmd.Parameters.AddWithValue("@DenNgay", denNgay);
            if (maNV != "ALL")
                cmd.Parameters.AddWithValue("@MaNV", maNV);

            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvTheoPTTT.DataSource = dt;

            if (dgvTheoPTTT.Columns.Count > 0)
            {
                dgvTheoPTTT.Columns["PHUONGTHUC"].HeaderText = "Phương thức TT";
                dgvTheoPTTT.Columns["SOBILL"].HeaderText = "Số bill";
                dgvTheoPTTT.Columns["DOANHTHU"].HeaderText = "Doanh thu";
                dgvTheoPTTT.Columns["DOANHTHU"].DefaultCellStyle.Format = "N0";
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng xuất Excel đang được phát triển!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng in báo cáo đang được phát triển!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvChiTietBill_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    string maSoBill = dgvChiTietBill.Rows[e.RowIndex].Cells["SOHOADON"].Value.ToString();
                    LoadChiTietHoaDonTheoMaBill(maSoBill);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải chi tiết hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadChiTietHoaDonTheoMaBill(string maSoBill)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = $@"
                        SELECT 
                            B.MASOBILL,
                            C.MASP AS MAHANGHOA,
                            S.TENSP AS TENHANGHOA,
                            S.DVTINH AS DONVITINH,
                            ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) AS SOLUONG,
                            ISNULL(S.DONGIABAN, 0) AS DONGIA,
                            ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) * ISNULL(S.DONGIABAN, 0) * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0) AS THANHTIEN,
                            ISNULL((
                                SELECT TOP 1 BT.TKNO01
                                FROM BUTTOAN BT
                                INNER JOIN CHUNGTU CT ON BT.MACT = CT.MACT
                                WHERE CT.SOCT = B.MASOBILL
                            ), '') AS TKNO,
                            ISNULL((
                                SELECT TOP 1 BT.TKCO01
                                FROM BUTTOAN BT
                                INNER JOIN CHUNGTU CT ON BT.MACT = CT.MACT
                                WHERE CT.SOCT = B.MASOBILL
                            ), '') AS TKCO,
                            B.LOAIBILL,
                            P.TENPTTT AS PTTHANHTOAN,
                            C.MAGG AS MAGIAMGIA,
                            ISNULL(G.PHANTRAMGIAM, 0) AS PHANTRAMGIAM,
                            ISNULL(S.DONGIABAN, 0) * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0) AS GIATHUCBAN,
                            N.TENNV AS NHANVIEN
                        FROM DMBILL B
                        INNER JOIN CHITIETBILL C ON B.MASOBILL = C.MASOBILL
                        LEFT JOIN SANPHAM S ON C.MASP = S.MASP
                        LEFT JOIN GIAMGIA G ON C.MAGG = G.MAGG
                        LEFT JOIN PTTHANHTOAN P ON B.MAPTTT = P.MAPTTT
                        LEFT JOIN NHANVIEN_ N ON B.MANV = N.MANV
                        WHERE B.MASOBILL = @MaSoBill
                        ORDER BY C.MASP";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaSoBill", maSoBill);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvTheoLoaiBill.DataSource = dt;

                    if (dgvTheoLoaiBill.Columns.Count > 0)
                    {
                        dgvTheoLoaiBill.Columns["MASOBILL"].HeaderText = "Số HĐ";
                        dgvTheoLoaiBill.Columns["MAHANGHOA"].HeaderText = "Mã HH";
                        dgvTheoLoaiBill.Columns["TENHANGHOA"].HeaderText = "Tên hàng hóa";
                        dgvTheoLoaiBill.Columns["DONVITINH"].HeaderText = "ĐVT";
                        dgvTheoLoaiBill.Columns["SOLUONG"].HeaderText = "SL";
                        dgvTheoLoaiBill.Columns["SOLUONG"].DefaultCellStyle.Format = "N2";
                        dgvTheoLoaiBill.Columns["DONGIA"].HeaderText = "Đơn giá";
                        dgvTheoLoaiBill.Columns["DONGIA"].DefaultCellStyle.Format = "N0";
                        dgvTheoLoaiBill.Columns["THANHTIEN"].HeaderText = "Thành tiền";
                        dgvTheoLoaiBill.Columns["THANHTIEN"].DefaultCellStyle.Format = "N0";
                        dgvTheoLoaiBill.Columns["TKNO"].HeaderText = "TK Nợ";
                        dgvTheoLoaiBill.Columns["TKCO"].HeaderText = "TK Có";
                        dgvTheoLoaiBill.Columns["LOAIBILL"].HeaderText = "Loại";
                        dgvTheoLoaiBill.Columns["PTTHANHTOAN"].HeaderText = "PTTT";
                        dgvTheoLoaiBill.Columns["MAGIAMGIA"].HeaderText = "Mã GG";
                        dgvTheoLoaiBill.Columns["PHANTRAMGIAM"].HeaderText = "% GG";
                        dgvTheoLoaiBill.Columns["GIATHUCBAN"].HeaderText = "Giá bán";
                        dgvTheoLoaiBill.Columns["GIATHUCBAN"].DefaultCellStyle.Format = "N0";
                        dgvTheoLoaiBill.Columns["NHANVIEN"].HeaderText = "NV";
                    }

                    // Cập nhật label để hiển thị đang xem chi tiết bill nào
                    label10.Text = $"Chi tiết hóa đơn: {maSoBill}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải chi tiết hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Lập Phiếu Thu Cuối Ca - Tổng hợp bill tiền mặt và hạch toán
        /// </summary>
        private void btnLapPhieuThuCuoiCa_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime ngayCa = dtpTuNgay.Value.Date;
                DateTime denNgay = dtpDenNgay.Value.Date.AddHours(23).AddMinutes(59).AddSeconds(59);

                // Xác nhận trước khi lập phiếu thu
                if (MessageBox.Show(
                    $"Bạn có chắc muốn lập Phiếu Thu cuối ca cho ngày {ngayCa:dd/MM/yyyy}?\n\n" +
                    "Hệ thống sẽ:\n" +
                    "1. Tổng hợp tất cả bill tiền mặt chưa khóa sổ trong ca\n" +
                    "2. Tạo Phiếu Thu tự động\n" +
                    "3. Hạch toán Nợ 1111 / Có 1113 (hoặc 138)\n" +
                    "4. Khóa sổ các bill đã xử lý",
                    "Xác nhận lập Phiếu Thu cuối ca",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlTransaction trans = conn.BeginTransaction();

                    try
                    {
                        // Bước 1: Lọc bill tiền mặt trong ca (chưa khóa sổ)
                        // Lọc theo MAPTTT hoặc TENPTTT chứa "tiền mặt"
                        string queryBill = @"
                            SELECT DISTINCT B.MASOBILL
                            FROM DMBILL B
                            LEFT JOIN PTTHANHTOAN P ON B.MAPTTT = P.MAPTTT
                            WHERE B.NGAYLAPBILL >= @TuNgay 
                              AND B.NGAYLAPBILL <= @DenNgay
                              AND (
                                  P.TENPTTT LIKE N'%Tiền mặt%' 
                                  OR P.TENPTTT LIKE N'%tiền mặt%' 
                                  OR P.TENPTTT LIKE N'%Tien mat%'
                                  OR P.MAPTTT LIKE 'TM%'
                                  OR (P.TENPTTT IS NULL AND B.MAPTTT IS NULL)
                              )
                              AND (B.KHOASO = 0 OR B.KHOASO IS NULL)";

                        SqlCommand cmdBill = new SqlCommand(queryBill, conn, trans);
                        cmdBill.Parameters.AddWithValue("@TuNgay", ngayCa);
                        cmdBill.Parameters.AddWithValue("@DenNgay", denNgay);

                        SqlDataAdapter adapterBill = new SqlDataAdapter(cmdBill);
                        DataTable dtBill = new DataTable();
                        adapterBill.Fill(dtBill);

                        if (dtBill.Rows.Count == 0)
                        {
                            MessageBox.Show("Không có bill tiền mặt nào chưa khóa sổ trong ca này!", 
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            trans.Rollback();
                            return;
                        }

                        // Bước 2: Tính tổng tiền mặt (bao gồm VAT) - Sử dụng THUESUAT từ DMBILL
                        string queryTongTien = @"
                            SELECT 
                                ISNULL(SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) * ISNULL(S.DONGIABAN, 0) * 
                                    (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0) * 
                                    (1 + ISNULL(B.THUESUAT, 0) / 100.0)), 0) AS TONGTIEN
                            FROM DMBILL B
                            LEFT JOIN PTTHANHTOAN P ON B.MAPTTT = P.MAPTTT
                            INNER JOIN CHITIETBILL C ON B.MASOBILL = C.MASOBILL
                            INNER JOIN SANPHAM S ON C.MASP = S.MASP
                            LEFT JOIN GIAMGIA G ON C.MAGG = G.MAGG
                            WHERE B.NGAYLAPBILL >= @TuNgay 
                              AND B.NGAYLAPBILL <= @DenNgay
                              AND (
                                  P.TENPTTT LIKE N'%Tiền mặt%' 
                                  OR P.TENPTTT LIKE N'%tiền mặt%' 
                                  OR P.TENPTTT LIKE N'%Tien mat%'
                                  OR P.MAPTTT LIKE 'TM%'
                                  OR (P.TENPTTT IS NULL AND B.MAPTTT IS NULL)
                              )
                              AND (B.KHOASO = 0 OR B.KHOASO IS NULL)";

                        SqlCommand cmdTongTien = new SqlCommand(queryTongTien, conn, trans);
                        cmdTongTien.Parameters.AddWithValue("@TuNgay", ngayCa);
                        cmdTongTien.Parameters.AddWithValue("@DenNgay", denNgay);

                        object resultTongTien = cmdTongTien.ExecuteScalar();
                        decimal tongTien = resultTongTien != null && resultTongTien != DBNull.Value 
                            ? Convert.ToDecimal(resultTongTien) 
                            : 0;

                        if (tongTien <= 0)
                        {
                            MessageBox.Show("Tổng tiền mặt trong ca = 0! Không thể lập phiếu thu.", 
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            trans.Rollback();
                            return;
                        }

                        // Tính tổng số lượng sản phẩm
                        string queryTongSoLuong = @"
                            SELECT 
                                ISNULL(SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0)), 0) AS TONGSOLUONG
                            FROM DMBILL B
                            LEFT JOIN PTTHANHTOAN P ON B.MAPTTT = P.MAPTTT
                            INNER JOIN CHITIETBILL C ON B.MASOBILL = C.MASOBILL
                            WHERE B.NGAYLAPBILL >= @TuNgay 
                              AND B.NGAYLAPBILL <= @DenNgay
                              AND (
                                  P.TENPTTT LIKE N'%Tiền mặt%' 
                                  OR P.TENPTTT LIKE N'%tiền mặt%' 
                                  OR P.TENPTTT LIKE N'%Tien mat%'
                                  OR P.MAPTTT LIKE 'TM%'
                                  OR (P.TENPTTT IS NULL AND B.MAPTTT IS NULL)
                              )
                              AND (B.KHOASO = 0 OR B.KHOASO IS NULL)";

                        SqlCommand cmdTongSoLuong = new SqlCommand(queryTongSoLuong, conn, trans);
                        cmdTongSoLuong.Parameters.AddWithValue("@TuNgay", ngayCa);
                        cmdTongSoLuong.Parameters.AddWithValue("@DenNgay", denNgay);
                        object resultTongSoLuong = cmdTongSoLuong.ExecuteScalar();
                        decimal tongSoLuong = resultTongSoLuong != null && resultTongSoLuong != DBNull.Value 
                            ? Convert.ToDecimal(resultTongSoLuong) 
                            : 0;

                        // Bước 3: Tạo mã Phiếu Thu
                        string maPT = ChungTuHelper.SinhMaChungTu("PT", ngayCa);

                        // Bước 4: Tạo CHUNGTU (Phiếu Thu)
                        string queryCT = @"
                            INSERT INTO CHUNGTU (MACT, MALOAICT, SOCT, NGAYCT, DIENGIAI)
                            VALUES (@MaCT, 'PT', @SoCT, @NgayCT, @DienGiai)";

                        SqlCommand cmdCT = new SqlCommand(queryCT, conn, trans);
                        cmdCT.Parameters.AddWithValue("@MaCT", maPT);
                        cmdCT.Parameters.AddWithValue("@SoCT", "CUOICA-" + ngayCa.ToString("yyyyMMdd"));
                        cmdCT.Parameters.AddWithValue("@NgayCT", ngayCa);
                        cmdCT.Parameters.AddWithValue("@DienGiai", 
                            $"Phiếu thu cuối ca - Ngày {ngayCa:dd/MM/yyyy} - Tổng hợp {dtBill.Rows.Count} bill tiền mặt");
                        cmdCT.ExecuteNonQuery();

                        // Bước 5: Tìm mã tài khoản thực tế cho 1111 và 1113/138
                        // Tìm mã tài khoản 1111 (Quỹ tiền mặt) trong TAIKHOANC1
                        string queryTK1111 = @"
                            SELECT TOP 1 MATKC1 
                            FROM TAIKHOANC1 
                            WHERE MATKC1 = '1111' OR MATKC1 LIKE '1111%'
                            ORDER BY MATKC1";

                        SqlCommand cmdTK1111 = new SqlCommand(queryTK1111, conn, trans);
                        object resultTK1111 = cmdTK1111.ExecuteScalar();
                        string tkNo = resultTK1111?.ToString() ?? "1111"; // Mặc định 1111

                        // Tìm mã tài khoản 1113 hoặc 138 (Thu ngân tạm giữ) trong TAIKHOANC1
                        string queryTK1113 = @"
                            SELECT TOP 1 MATKC1 
                            FROM TAIKHOANC1 
                            WHERE (MATKC1 = '1113' OR MATKC1 LIKE '1113%' OR MATKC1 = '138' OR MATKC1 LIKE '138%')
                            ORDER BY CASE WHEN MATKC1 = '1113' THEN 1 WHEN MATKC1 LIKE '1113%' THEN 2 WHEN MATKC1 = '138' THEN 3 ELSE 4 END";

                        SqlCommand cmdTK1113 = new SqlCommand(queryTK1113, conn, trans);
                        object resultTK1113 = cmdTK1113.ExecuteScalar();
                        string tkCo = resultTK1113?.ToString() ?? "1113"; // Mặc định 1113, ưu tiên hơn 138

                        // Tìm MATKCT cho MATKCT field trong BUTTOAN (có thể null)
                        string queryTKCT = @"
                            SELECT TOP 1 MATKCT 
                            FROM TAIKHOANCT 
                            WHERE MATKC1 = @MATKC1
                            ORDER BY MATKCT";

                        SqlCommand cmdTKCT = new SqlCommand(queryTKCT, conn, trans);
                        cmdTKCT.Parameters.AddWithValue("@MATKC1", tkNo);
                        object resultTKCT = cmdTKCT.ExecuteScalar();
                        string maTKCT = resultTKCT?.ToString() ?? "";

                        // Bước 6: Tạo mã BUTTOAN
                        string maBT = GenerateNewMaBT(conn, trans);

                        // Bước 7: Ghi bút toán Nợ 1111 / Có 1113 (hoặc 138)
                        string queryBT = @"
                            INSERT INTO BUTTOAN (MABT, MACT, MATKCT, NOIDUNG, TKNO01, TKCO01, SOLUONG, SOTIEN)
                            VALUES (@MaBT, @MaCT, @MaTKCT, @NoiDung, @TKNo, @TKCo, @SoLuong, @SoTien)";

                        SqlCommand cmdBT = new SqlCommand(queryBT, conn, trans);
                        cmdBT.Parameters.AddWithValue("@MaBT", maBT);
                        cmdBT.Parameters.AddWithValue("@MaCT", maPT);
                        cmdBT.Parameters.AddWithValue("@MaTKCT", string.IsNullOrEmpty(maTKCT) ? (object)DBNull.Value : maTKCT);
                        cmdBT.Parameters.AddWithValue("@NoiDung", $"Nộp tiền cuối ca - {ngayCa:dd/MM/yyyy}");
                        cmdBT.Parameters.AddWithValue("@TKNo", tkNo); // Quỹ tiền mặt (1111 hoặc tương đương)
                        cmdBT.Parameters.AddWithValue("@TKCo", tkCo); // Thu ngân tạm giữ (1113 hoặc 138)
                        cmdBT.Parameters.AddWithValue("@SoLuong", tongSoLuong); // Tổng số lượng sản phẩm
                        cmdBT.Parameters.AddWithValue("@SoTien", tongTien);
                        cmdBT.ExecuteNonQuery();

                        // Bước 8: Khóa sổ các bill đã xử lý
                        string queryKhoaSo = @"
                            UPDATE DMBILL
                            SET KHOASO = 1
                            WHERE MASOBILL IN (
                                SELECT MASOBILL 
                                FROM DMBILL B
                                LEFT JOIN PTTHANHTOAN P ON B.MAPTTT = P.MAPTTT
                                WHERE B.NGAYLAPBILL >= @TuNgay 
                                  AND B.NGAYLAPBILL <= @DenNgay
                                  AND (
                                      P.TENPTTT LIKE N'%Tiền mặt%' 
                                      OR P.TENPTTT LIKE N'%tiền mặt%' 
                                      OR P.TENPTTT LIKE N'%Tien mat%'
                                      OR P.MAPTTT LIKE 'TM%'
                                      OR (P.TENPTTT IS NULL AND B.MAPTTT IS NULL)
                                  )
                                  AND (B.KHOASO = 0 OR B.KHOASO IS NULL)
                            )";

                        SqlCommand cmdKhoaSo = new SqlCommand(queryKhoaSo, conn, trans);
                        cmdKhoaSo.Parameters.AddWithValue("@TuNgay", ngayCa);
                        cmdKhoaSo.Parameters.AddWithValue("@DenNgay", denNgay);
                        int soBillKhoaSo = cmdKhoaSo.ExecuteNonQuery();

                        trans.Commit();

                        MessageBox.Show(
                            $"Lập Phiếu Thu cuối ca thành công!\n\n" +
                            $"Mã Phiếu Thu: {maPT}\n" +
                            $"Ngày: {ngayCa:dd/MM/yyyy}\n" +
                            $"Số bill đã xử lý: {soBillKhoaSo}\n" +
                            $"Tổng tiền: {tongTien:N0} VNĐ\n\n" +
                            $"Bút toán: Nợ {tkNo} / Có {tkCo}",
                            "Thành công",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        // Refresh báo cáo
                        btnXemBaoCao_Click(null, null);
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        throw ex;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lập Phiếu Thu cuối ca: " + ex.Message + "\n\n" + ex.StackTrace, 
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Sinh mã BUTTOAN mới
        /// </summary>
        private string GenerateNewMaBT(SqlConnection conn, SqlTransaction trans)
        {
            int maxRetries = 100;
            int retryCount = 0;

            try
            {
                string newMaBT = "";
                bool isUnique = false;

                while (!isUnique && retryCount < maxRetries)
                {
                    string query = @"SELECT MAX(TRY_CAST(SUBSTRING(MABT, 3, LEN(MABT)) AS BIGINT)) 
                                    FROM BUTTOAN 
                                    WHERE MABT LIKE 'BT%' 
                                      AND ISNUMERIC(SUBSTRING(MABT, 3, LEN(MABT))) = 1";
                    SqlCommand cmd = new SqlCommand(query, conn, trans);
                    object result = cmd.ExecuteScalar();
                    long nextNumber = (result != DBNull.Value && result != null) ? Convert.ToInt64(result) + 1 : 1;
                    newMaBT = "BT" + nextNumber.ToString();

                    // Kiểm tra mã có trùng không
                    string checkQuery = "SELECT COUNT(*) FROM BUTTOAN WHERE MABT = @MaBT";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn, trans);
                    checkCmd.Parameters.AddWithValue("@MaBT", newMaBT);
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count == 0)
                    {
                        isUnique = true;
                    }
                    else
                    {
                        nextNumber++;
                        retryCount++;
                    }
                }

                if (!isUnique)
                {
                    newMaBT = "BT" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                }

                return newMaBT;
            }
            catch
            {
                return "BT" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
            }
        }
    }
}
