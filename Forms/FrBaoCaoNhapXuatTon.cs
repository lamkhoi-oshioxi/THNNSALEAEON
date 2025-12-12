using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    /// <summary>
    /// Form Báo Cáo Nhập - Xuất - Tồn theo kỳ
    /// </summary>
    public partial class FrBaoCaoNhapXuatTon : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;

        public FrBaoCaoNhapXuatTon()
        {
            InitializeComponent();
        }

        private void FrBaoCaoNhapXuatTon_Load(object sender, EventArgs e)
        {
            // Mặc định là tháng hiện tại
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;
            LoadBaoCao();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadBaoCao();
        }

        private void LoadBaoCao()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    DateTime tuNgay = dtpTuNgay.Value.Date;
                    DateTime denNgay = dtpDenNgay.Value.Date;

                    // Query lấy báo cáo nhập - xuất - tồn
                    string query = @"
                        WITH 
                        -- Tồn hiện tại: Lấy từ TONHANG (tổng hợp tất cả các kho)
                        TonHienTai AS (
                            SELECT 
                                T.MASP,
                                ISNULL(SUM(CAST(T.SLTON AS FLOAT)), 0) AS SLTonHienTai
                            FROM TONHANG T
                            GROUP BY T.MASP
                        ),
                        -- Nhập trong kỳ: Từ BUTTOAN có TKNO01 = '156' hoặc '155' (nhập kho)
                        -- Match sản phẩm qua NOIDUNG chứa tên sản phẩm
                        NhapTrongKy AS (
                            SELECT 
                                S.MASP,
                                ISNULL(SUM(ABS(BT.SOLUONG)), 0) AS SLNhap,
                                ISNULL(SUM(ABS(BT.SOTIEN)), 0) AS TienNhap
                            FROM BUTTOAN BT
                            INNER JOIN CHUNGTU CT ON BT.MACT = CT.MACT
                            CROSS APPLY (
                                SELECT TOP 1 MASP, TENSP
                                FROM SANPHAM 
                                WHERE BT.NOIDUNG LIKE '%' + TENSP + '%'
                                ORDER BY LEN(TENSP) DESC
                            ) S
                            WHERE BT.TKNO01 IN ('156', '155') 
                                AND CT.NGAYCT BETWEEN @TuNgay AND @DenNgay
                                AND BT.SOLUONG > 0
                            GROUP BY S.MASP
                        ),
                        -- Xuất trong kỳ: Từ CHITIETBILL (bán hàng) - chỉ lấy số dương
                        XuatTrongKy AS (
                            SELECT 
                                CB.MASP,
                                ISNULL(SUM(ABS(CB.SOLUONG)), 0) AS SLXuat,
                                -- Tính tiền xuất: Số lượng * Giá bán * (1 - % giảm giá)
                                ISNULL(SUM(ABS(CB.SOLUONG) * SP.DONGIABAN * 
                                    (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0)), 0) AS TienXuat
                            FROM CHITIETBILL CB
                            INNER JOIN DMBILL B ON CB.MASOBILL = B.MASOBILL
                            INNER JOIN SANPHAM SP ON CB.MASP = SP.MASP
                            LEFT JOIN GIAMGIA G ON CB.MAGG = G.MAGG
                            WHERE B.NGAYLAPBILL BETWEEN @TuNgay AND @DenNgay
                                AND CB.SOLUONG > 0 -- Chỉ lấy bán hàng (số dương)
                            GROUP BY CB.MASP
                        ),
                        -- Giá vốn: Ưu tiên từ BUTTOAN nhập kho, nếu không có thì lấy từ SANPHAM.DONGIAVON, nếu không có thì 70% giá bán
                        GiaVonData AS (
                            SELECT 
                                S.MASP,
                                -- Ưu tiên: Giá vốn từ BUTTOAN nhập kho (trước kỳ và trong kỳ)
                                CASE 
                                    WHEN EXISTS (
                                        SELECT 1 FROM BUTTOAN BT2
                                        INNER JOIN CHUNGTU CT2 ON BT2.MACT = CT2.MACT
                                        WHERE BT2.TKNO01 IN ('156', '155')
                                            AND BT2.SOLUONG > 0
                                            AND BT2.NOIDUNG LIKE '%' + S.TENSP + '%'
                                            AND CT2.NGAYCT <= @DenNgay
                                    ) THEN (
                                        SELECT AVG(CASE WHEN BT2.SOLUONG > 0 THEN BT2.SOTIEN / BT2.SOLUONG ELSE 0 END)
                                        FROM BUTTOAN BT2
                                        INNER JOIN CHUNGTU CT2 ON BT2.MACT = CT2.MACT
                                        WHERE BT2.TKNO01 IN ('156', '155')
                                            AND BT2.SOLUONG > 0
                                            AND BT2.NOIDUNG LIKE '%' + S.TENSP + '%'
                                            AND CT2.NGAYCT <= @DenNgay
                                    )
                                    -- Nếu không có, lấy từ SANPHAM.DONGIAVON
                                    WHEN ISNULL(S.DONGIAVON, 0) > 0 THEN S.DONGIAVON
                                    -- Nếu vẫn không có, dùng 70% giá bán
                                    ELSE S.DONGIABAN * 0.7
                                END AS GiaVon
                            FROM SANPHAM S
                        )
                        SELECT 
                            ROW_NUMBER() OVER (ORDER BY SP.MASP) AS STT,
                            SP.MASP AS MaHang,
                            SP.TENSP AS TenHang,
                            -- Tồn đầu kỳ = Tồn hiện tại - Nhập trong kỳ + Xuất trong kỳ
                            (ISNULL(THT.SLTonHienTai, 0) - ISNULL(N.SLNhap, 0) + ISNULL(X.SLXuat, 0)) AS TonDauKySL,
                            -- Tính tiền tồn đầu kỳ: Số lượng * Giá vốn
                            ((ISNULL(THT.SLTonHienTai, 0) - ISNULL(N.SLNhap, 0) + ISNULL(X.SLXuat, 0)) * ISNULL(GV.GiaVon, SP.DONGIABAN * 0.7)) AS TonDauKyTien,
                            ISNULL(N.SLNhap, 0) AS NhapTrongKySL,
                            ISNULL(N.TienNhap, 0) AS NhapTrongKyTien,
                            ISNULL(X.SLXuat, 0) AS XuatTrongKySL,
                            ISNULL(X.TienXuat, 0) AS XuatTrongKyTien,
                            -- Tồn cuối kỳ = Tồn hiện tại (hoặc = Tồn đầu kỳ + Nhập - Xuất)
                            ISNULL(THT.SLTonHienTai, 0) AS TonCuoiKySL,
                            -- Tính tiền tồn cuối kỳ: Số lượng * Giá vốn (bình quân gia quyền nếu có nhập trong kỳ)
                            (ISNULL(THT.SLTonHienTai, 0) * 
                             CASE 
                                -- Nếu có nhập trong kỳ, tính giá vốn trung bình (bình quân gia quyền)
                                WHEN ISNULL(N.SLNhap, 0) > 0 AND (ISNULL(THT.SLTonHienTai, 0) - ISNULL(N.SLNhap, 0) + ISNULL(X.SLXuat, 0)) > 0
                                THEN (ISNULL(N.TienNhap, 0) + ((ISNULL(THT.SLTonHienTai, 0) - ISNULL(N.SLNhap, 0) + ISNULL(X.SLXuat, 0)) * ISNULL(GV.GiaVon, SP.DONGIABAN * 0.7)))
                                     / (ISNULL(N.SLNhap, 0) + (ISNULL(THT.SLTonHienTai, 0) - ISNULL(N.SLNhap, 0) + ISNULL(X.SLXuat, 0)))
                                -- Nếu chỉ có nhập trong kỳ (không có tồn đầu kỳ)
                                WHEN ISNULL(N.SLNhap, 0) > 0 AND (ISNULL(THT.SLTonHienTai, 0) - ISNULL(N.SLNhap, 0) + ISNULL(X.SLXuat, 0)) <= 0
                                THEN ISNULL(N.TienNhap, 0) / NULLIF(N.SLNhap, 0)
                                -- Nếu không có nhập trong kỳ, dùng giá vốn từ GiaVonData
                                ELSE ISNULL(GV.GiaVon, SP.DONGIABAN * 0.7)
                             END) AS TonCuoiKyTien
                        FROM SANPHAM SP
                        LEFT JOIN TonHienTai THT ON SP.MASP = THT.MASP
                        LEFT JOIN NhapTrongKy N ON SP.MASP = N.MASP
                        LEFT JOIN XuatTrongKy X ON SP.MASP = X.MASP
                        LEFT JOIN GiaVonData GV ON SP.MASP = GV.MASP
                        WHERE (ISNULL(THT.SLTonHienTai, 0) > 0 
                            OR ISNULL(N.SLNhap, 0) > 0 
                            OR ISNULL(X.SLXuat, 0) > 0)
                        ORDER BY SP.MASP";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                    cmd.Parameters.AddWithValue("@DenNgay", denNgay);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvBaoCao.DataSource = dt;

                    // Format columns
                    FormatColumns();

                    // Tính tổng
                    CalculateTotals(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatColumns()
        {
            if (dgvBaoCao.Columns.Count == 0) return;

            // STT
            if (dgvBaoCao.Columns.Contains("STT"))
            {
                dgvBaoCao.Columns["STT"].HeaderText = "STT";
                dgvBaoCao.Columns["STT"].Width = 50;
            }

            // Mã hàng
            if (dgvBaoCao.Columns.Contains("MaHang"))
            {
                dgvBaoCao.Columns["MaHang"].HeaderText = "Mã hàng";
                dgvBaoCao.Columns["MaHang"].Width = 100;
            }

            // Tên hàng
            if (dgvBaoCao.Columns.Contains("TenHang"))
            {
                dgvBaoCao.Columns["TenHang"].HeaderText = "Tên hàng";
                dgvBaoCao.Columns["TenHang"].Width = 250;
            }

            // Tồn đầu kỳ (SL)
            if (dgvBaoCao.Columns.Contains("TonDauKySL"))
            {
                dgvBaoCao.Columns["TonDauKySL"].HeaderText = "Tồn đầu kỳ (SL)";
                dgvBaoCao.Columns["TonDauKySL"].DefaultCellStyle.Format = "N2";
                dgvBaoCao.Columns["TonDauKySL"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvBaoCao.Columns["TonDauKySL"].Width = 120;
            }

            // Tồn đầu kỳ (Tiền)
            if (dgvBaoCao.Columns.Contains("TonDauKyTien"))
            {
                dgvBaoCao.Columns["TonDauKyTien"].HeaderText = "Tồn đầu kỳ (Tiền)";
                dgvBaoCao.Columns["TonDauKyTien"].DefaultCellStyle.Format = "N0";
                dgvBaoCao.Columns["TonDauKyTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvBaoCao.Columns["TonDauKyTien"].Width = 150;
            }

            // Nhập trong kỳ (SL)
            if (dgvBaoCao.Columns.Contains("NhapTrongKySL"))
            {
                dgvBaoCao.Columns["NhapTrongKySL"].HeaderText = "Nhập trong kỳ (SL)";
                dgvBaoCao.Columns["NhapTrongKySL"].DefaultCellStyle.Format = "N2";
                dgvBaoCao.Columns["NhapTrongKySL"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvBaoCao.Columns["NhapTrongKySL"].Width = 120;
            }

            // Nhập trong kỳ (Tiền)
            if (dgvBaoCao.Columns.Contains("NhapTrongKyTien"))
            {
                dgvBaoCao.Columns["NhapTrongKyTien"].HeaderText = "Nhập trong kỳ (Tiền)";
                dgvBaoCao.Columns["NhapTrongKyTien"].DefaultCellStyle.Format = "N0";
                dgvBaoCao.Columns["NhapTrongKyTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvBaoCao.Columns["NhapTrongKyTien"].Width = 150;
            }

            // Xuất trong kỳ (SL)
            if (dgvBaoCao.Columns.Contains("XuatTrongKySL"))
            {
                dgvBaoCao.Columns["XuatTrongKySL"].HeaderText = "Xuất trong kỳ (SL)";
                dgvBaoCao.Columns["XuatTrongKySL"].DefaultCellStyle.Format = "N2";
                dgvBaoCao.Columns["XuatTrongKySL"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvBaoCao.Columns["XuatTrongKySL"].Width = 120;
            }

            // Xuất trong kỳ (Tiền)
            if (dgvBaoCao.Columns.Contains("XuatTrongKyTien"))
            {
                dgvBaoCao.Columns["XuatTrongKyTien"].HeaderText = "Xuất trong kỳ (Tiền)";
                dgvBaoCao.Columns["XuatTrongKyTien"].DefaultCellStyle.Format = "N0";
                dgvBaoCao.Columns["XuatTrongKyTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvBaoCao.Columns["XuatTrongKyTien"].Width = 150;
            }

            // Tồn cuối kỳ (SL)
            if (dgvBaoCao.Columns.Contains("TonCuoiKySL"))
            {
                dgvBaoCao.Columns["TonCuoiKySL"].HeaderText = "Tồn cuối kỳ (SL)";
                dgvBaoCao.Columns["TonCuoiKySL"].DefaultCellStyle.Format = "N2";
                dgvBaoCao.Columns["TonCuoiKySL"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvBaoCao.Columns["TonCuoiKySL"].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
                dgvBaoCao.Columns["TonCuoiKySL"].Width = 120;
            }

            // Tồn cuối kỳ (Tiền)
            if (dgvBaoCao.Columns.Contains("TonCuoiKyTien"))
            {
                dgvBaoCao.Columns["TonCuoiKyTien"].HeaderText = "Tồn cuối kỳ (Tiền)";
                dgvBaoCao.Columns["TonCuoiKyTien"].DefaultCellStyle.Format = "N0";
                dgvBaoCao.Columns["TonCuoiKyTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvBaoCao.Columns["TonCuoiKyTien"].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
                dgvBaoCao.Columns["TonCuoiKyTien"].Width = 150;
            }
        }

        private void CalculateTotals(DataTable dt)
        {
            decimal tongTonDauKySL = 0, tongTonDauKyTien = 0;
            decimal tongNhapSL = 0, tongNhapTien = 0;
            decimal tongXuatSL = 0, tongXuatTien = 0;
            decimal tongTonCuoiKySL = 0, tongTonCuoiKyTien = 0;

            foreach (DataRow row in dt.Rows)
            {
                tongTonDauKySL += Convert.ToDecimal(row["TonDauKySL"]);
                tongTonDauKyTien += Convert.ToDecimal(row["TonDauKyTien"]);
                tongNhapSL += Convert.ToDecimal(row["NhapTrongKySL"]);
                tongNhapTien += Convert.ToDecimal(row["NhapTrongKyTien"]);
                tongXuatSL += Convert.ToDecimal(row["XuatTrongKySL"]);
                tongXuatTien += Convert.ToDecimal(row["XuatTrongKyTien"]);
                tongTonCuoiKySL += Convert.ToDecimal(row["TonCuoiKySL"]);
                tongTonCuoiKyTien += Convert.ToDecimal(row["TonCuoiKyTien"]);
            }

            txtTongTonDauKySL.Text = tongTonDauKySL.ToString("N2");
            txtTongTonDauKyTien.Text = tongTonDauKyTien.ToString("N0");
            txtTongNhapSL.Text = tongNhapSL.ToString("N2");
            txtTongNhapTien.Text = tongNhapTien.ToString("N0");
            txtTongXuatSL.Text = tongXuatSL.ToString("N2");
            txtTongXuatTien.Text = tongXuatTien.ToString("N0");
            txtTongTonCuoiKySL.Text = tongTonCuoiKySL.ToString("N2");
            txtTongTonCuoiKyTien.Text = tongTonCuoiKyTien.ToString("N0");
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBaoCao.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // TODO: Implement Excel export
                MessageBox.Show("Chức năng xuất Excel đang được phát triển!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

