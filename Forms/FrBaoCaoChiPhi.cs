using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    /// <summary>
    /// Form Báo Cáo Chi Phí - Báo cáo giá vốn hàng bán
    /// Hiển thị: STT, Mã hàng, Tên hàng, Số lượng bán, Giá vốn/ĐVT, Tổng giá vốn, Ghi chú
    /// Số lượng bán = Bán - Trả (từ CHITIETBILL)
    /// Giá vốn/ĐVT: Lấy từ TK 156 khi nhập kho
    /// </summary>
    public partial class FrBaoCaoChiPhi : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;

        public FrBaoCaoChiPhi()
        {
            InitializeComponent();
        }

        private void FrBaoCaoChiPhi_Load(object sender, EventArgs e)
        {
            // Mặc định là tháng hiện tại
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;
            
            // Ẩn ComboBox loại chi phí vì báo cáo này chỉ về giá vốn hàng bán
            cboLoaiChiPhi.Visible = false;
            label5.Visible = false;
            
            LoadChiPhi();
        }

        private void LoadChiPhi()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Query lấy dữ liệu sản phẩm từ CHITIETBILL (bán và trả)
                    // Tính số lượng bán ròng = Bán - Trả
                    // Lấy giá vốn từ cột DONGIAVON trong bảng SANPHAM
                    string query = @"
                        SELECT 
                            ROW_NUMBER() OVER (ORDER BY C.MASP) AS STT,
                            C.MASP AS MaHang,
                            S.TENSP AS TenHang,
                            SUM(C.SOLUONG) AS SoLuongBan,
                            S.DVTINH AS DVT,
                            -- Giá vốn: lấy từ DONGIAVON trong SANPHAM, nếu NULL thì dùng 70% giá bán
                            ISNULL(S.DONGIAVON, S.DONGIABAN * 0.7) AS GiaVonDonVi,
                            SUM(C.SOLUONG) * ISNULL(S.DONGIAVON, S.DONGIABAN * 0.7) AS TongGiaVon,
                            CASE 
                                WHEN SUM(CASE WHEN C.SOLUONG < 0 THEN ABS(C.SOLUONG) ELSE 0 END) > 0 
                                THEN N'Có trả hàng (' + CAST(SUM(CASE WHEN C.SOLUONG < 0 THEN ABS(C.SOLUONG) ELSE 0 END) AS VARCHAR(20)) + ' ' + S.DVTINH + ')'
                                ELSE N''
                            END AS GhiChu
                        FROM CHITIETBILL C
                        INNER JOIN SANPHAM S ON C.MASP = S.MASP
                        INNER JOIN DMBILL B ON C.MASOBILL = B.MASOBILL
                        WHERE B.NGAYLAPBILL BETWEEN @TuNgay AND @DenNgay
                        GROUP BY C.MASP, S.TENSP, S.DVTINH, S.DONGIABAN, S.DONGIAVON
                        HAVING SUM(C.SOLUONG) != 0
                        ORDER BY C.MASP";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                    cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1));

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvChiPhi.DataSource = dt;

                    // Format columns
                    FormatDataGridView();

                    // Tính tổng giá vốn và thống kê
                    CalculateStatistics(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message + "\n\nChi tiết: " + ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void FormatDataGridView()
        {
            if (dgvChiPhi.Columns.Contains("STT"))
            {
                dgvChiPhi.Columns["STT"].HeaderText = "STT";
                dgvChiPhi.Columns["STT"].Width = 50;
                dgvChiPhi.Columns["STT"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvChiPhi.Columns.Contains("MaHang"))
            {
                dgvChiPhi.Columns["MaHang"].HeaderText = "Mã hàng";
                dgvChiPhi.Columns["MaHang"].Width = 100;
            }
            if (dgvChiPhi.Columns.Contains("TenHang"))
            {
                dgvChiPhi.Columns["TenHang"].HeaderText = "Tên hàng";
                dgvChiPhi.Columns["TenHang"].Width = 200;
            }
            if (dgvChiPhi.Columns.Contains("SoLuongBan"))
            {
                dgvChiPhi.Columns["SoLuongBan"].HeaderText = "Số lượng bán";
                dgvChiPhi.Columns["SoLuongBan"].DefaultCellStyle.Format = "N2";
                dgvChiPhi.Columns["SoLuongBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvChiPhi.Columns["SoLuongBan"].Width = 120;
            }
            if (dgvChiPhi.Columns.Contains("DVT"))
            {
                dgvChiPhi.Columns["DVT"].HeaderText = "ĐVT";
                dgvChiPhi.Columns["DVT"].Width = 60;
            }
            if (dgvChiPhi.Columns.Contains("GiaVonDonVi"))
            {
                dgvChiPhi.Columns["GiaVonDonVi"].HeaderText = "Giá vốn/ĐVT";
                dgvChiPhi.Columns["GiaVonDonVi"].DefaultCellStyle.Format = "N0";
                dgvChiPhi.Columns["GiaVonDonVi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvChiPhi.Columns["GiaVonDonVi"].Width = 120;
            }
            if (dgvChiPhi.Columns.Contains("TongGiaVon"))
            {
                dgvChiPhi.Columns["TongGiaVon"].HeaderText = "Tổng giá vốn";
                dgvChiPhi.Columns["TongGiaVon"].DefaultCellStyle.Format = "N0";
                dgvChiPhi.Columns["TongGiaVon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvChiPhi.Columns["TongGiaVon"].Width = 150;
            }
            if (dgvChiPhi.Columns.Contains("GhiChu"))
            {
                dgvChiPhi.Columns["GhiChu"].HeaderText = "Ghi chú";
                dgvChiPhi.Columns["GhiChu"].Width = 200;
            }
        }

        private void CalculateStatistics(DataTable dt)
        {
            decimal tongGiaVon = 0;
            decimal tongSoLuongBan = 0;
            int soSanPham = dt.Rows.Count;

            foreach (DataRow row in dt.Rows)
            {
                if (row["TongGiaVon"] != DBNull.Value)
                {
                    decimal tongGiaVonSP = Convert.ToDecimal(row["TongGiaVon"]);
                    tongGiaVon += tongGiaVonSP;
                }
                
                if (row["SoLuongBan"] != DBNull.Value)
                {
                    decimal soLuong = Convert.ToDecimal(row["SoLuongBan"]);
                    tongSoLuongBan += soLuong;
                }
            }

            txtTongChiPhi.Text = tongGiaVon.ToString("N0");
            txtGiaVon.Text = tongGiaVon.ToString("N0");
            txtChiPhiBanHang.Text = tongSoLuongBan.ToString("N2");
            txtChiPhiQuanLy.Text = soSanPham.ToString();
            lblSoLuong.Text = $"Tổng số: {soSanPham} sản phẩm";
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadChiPhi();
        }


        private void btnThongKeTheoThang_Click(object sender, EventArgs e)
        {
            // Chức năng thống kê theo tháng - có thể giữ lại hoặc ẩn đi
            LoadChiPhi();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadChiPhi();
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvChiPhi.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tạo danh sách chi tiết
                var chiTietList = new System.Collections.Generic.List<BaoCaoChiTiet>();
                
                foreach (DataGridViewRow row in dgvChiPhi.Rows)
                {
                    if (row.IsNewRow) continue;

                    chiTietList.Add(new BaoCaoChiTiet
                    {
                        NgayChungTu = dtpTuNgay.Value, // Dùng ngày từ filter
                        SoChungTu = row.Cells["MaHang"].Value?.ToString() ?? "",
                        NoiDung = row.Cells["TenHang"].Value?.ToString() ?? "",
                        LoaiChiPhi = row.Cells["GhiChu"].Value?.ToString() ?? "",
                        SoTien = row.Cells["TongGiaVon"].Value != DBNull.Value ? Convert.ToDecimal(row.Cells["TongGiaVon"].Value) : 0
                    });
                }

                // Parse số liệu
                decimal tongGiaVon = 0;
                decimal.TryParse(txtTongChiPhi.Text.Replace(",", ""), out tongGiaVon);

                // Tạo dữ liệu in
                PhieuData data = new PhieuData
                {
                    TuNgay = dtpTuNgay.Value,
                    DenNgay = dtpDenNgay.Value,
                    SoButToan = chiTietList.Count,
                    SoTien = tongGiaVon,
                    ChiTietBaoCao = chiTietList.ToArray()
                };

                PhieuInHelper printHelper = new PhieuInHelper("BCCP", data);
                printHelper.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in báo cáo: " + ex.Message + "\n\nChi tiết: " + ex.ToString(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
