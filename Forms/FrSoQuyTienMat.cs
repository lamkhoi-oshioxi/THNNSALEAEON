using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    /// <summary>
    /// Form Sổ Quỹ Tiền Mặt (TK 111)
    /// Hiển thị các nghiệp vụ thu/chi tiền mặt
    /// </summary>
    public partial class FrSoQuyTienMat : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;

        public FrSoQuyTienMat()
        {
            InitializeComponent();
        }

        private void FrSoQuyTienMat_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;

            // Set titles and labels as per Circular 200
            this.Text = "SỔ QUỸ TIỀN MẶT";
            // TODO: Add lblTieuDe and lblTaiKhoan to the form designer
            // lblTieuDe.Text = "SỔ QUỸ TIỀN MẶT";
            // lblTaiKhoan.Text = "Tài khoản: 1111";

            LoadSoQuy();
            this.dgvSoQuy.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvSoQuy_CellFormatting);

        }

        private void LoadSoQuy()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Lấy số dư đầu kỳ
                    decimal soDuDauKy = GetSoDuDauKy(conn, dtpTuNgay.Value);
                    txtSoDuDauKy.Text = soDuDauKy.ToString("N0");

                    // Lấy chi tiết các nghiệp vụ theo chuẩn TT200 cho TK 1111
                    string query = @"
                        SELECT
                            ROW_NUMBER() OVER (ORDER BY C.NGAYCT, C.MACT) AS STT,
                            C.NGAYCT AS NgayGhiSo,
                            C.MACT AS SoHieuCT,
                            C.DIENGIAI,
                            CASE
                                WHEN B.TKNO01 = '1111' THEN B.TKCO01
                                WHEN B.TKCO01 = '1111' THEN B.TKNO01
                                ELSE ''
                            END AS TKDoiUng,
                            CASE WHEN B.TKNO01 = '1111' THEN B.SOTIEN ELSE 0 END AS Thu,
                            CASE WHEN B.TKCO01 = '1111' THEN B.SOTIEN ELSE 0 END AS Chi
                        FROM BUTTOAN B
                        INNER JOIN CHUNGTU C ON B.MACT = C.MACT
                        WHERE (B.TKNO01 = '1111' OR B.TKCO01 = '1111')
                        AND C.NGAYCT BETWEEN @TuNgay AND @DenNgay
                        ORDER BY C.NGAYCT, C.MACT";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                    cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1));

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Thêm một hàng trống ở đầu cho dòng ký hiệu cột (A, B, C...)
                    DataRow headerRow = dt.NewRow();
                    dt.Rows.InsertAt(headerRow, 0);

                    // Tính số dư lũy kế (cột Tồn) và tổng phát sinh
                    dt.Columns.Add("Ton", typeof(decimal));
                    decimal soDuLuyKe = soDuDauKy;
                    decimal tongThu = 0;
                    decimal tongChi = 0;

                    for (int i = 1; i < dt.Rows.Count; i++) // Bắt đầu từ 1 để bỏ qua hàng ký hiệu
                    {
                        DataRow row = dt.Rows[i];
                        decimal thu = Convert.ToDecimal(row["Thu"]);
                        decimal chi = Convert.ToDecimal(row["Chi"]);
                        soDuLuyKe += thu - chi;
                        row["Ton"] = soDuLuyKe;
                        tongThu += thu;
                        tongChi += chi;
                    }

                    dgvSoQuy.DataSource = dt;

                    // --- Format columns theo TT200 ---
                    dgvSoQuy.Columns["STT"].HeaderText = "STT";
                    dgvSoQuy.Columns["STT"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dgvSoQuy.Columns["NgayGhiSo"].HeaderText = "Ngày tháng ghi sổ";
                    dgvSoQuy.Columns["NgayGhiSo"].DefaultCellStyle.Format = "dd/MM/yyyy";

                    // Cột "Ngày tháng chứng từ" không có trong query mới, sẽ ẩn đi nếu có
                    // dgvSoQuy.Columns["NgayChungTu"].HeaderText = "Ngày tháng chứng từ";

                    dgvSoQuy.Columns["SoHieuCT"].HeaderText = "Số hiệu CT";
                    dgvSoQuy.Columns["SoHieuCT"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dgvSoQuy.Columns["DIENGIAI"].HeaderText = "Diễn giải";
                    dgvSoQuy.Columns["DIENGIAI"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                    dgvSoQuy.Columns["DIENGIAI"].Width = 250;

                    dgvSoQuy.Columns["TKDoiUng"].HeaderText = "TK đối ứng";
                    dgvSoQuy.Columns["TKDoiUng"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dgvSoQuy.Columns["Thu"].HeaderText = "Thu";
                    dgvSoQuy.Columns["Thu"].DefaultCellStyle.Format = "N0";
                    dgvSoQuy.Columns["Thu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                    dgvSoQuy.Columns["Chi"].HeaderText = "Chi";
                    dgvSoQuy.Columns["Chi"].DefaultCellStyle.Format = "N0";
                    dgvSoQuy.Columns["Chi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                    dgvSoQuy.Columns["Ton"].HeaderText = "Tồn";
                    dgvSoQuy.Columns["Ton"].DefaultCellStyle.Format = "N0";
                    dgvSoQuy.Columns["Ton"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvSoQuy.Columns["Ton"].DefaultCellStyle.Font = new System.Drawing.Font(dgvSoQuy.Font, System.Drawing.FontStyle.Bold);

                    txtTongThu.Text = tongThu.ToString("N0");
                    txtTongChi.Text = tongChi.ToString("N0");
                    txtSoDuCuoiKy.Text = soDuLuyKe.ToString("N0");

                    // Cập nhật label kỳ báo cáo
                    // TODO: Add lblKyBaoCao to the form designer
                    // lblKyBaoCao.Text = $"Từ ngày {dtpTuNgay.Value:dd/MM/yyyy} đến ngày {dtpDenNgay.Value:dd/MM/yyyy}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải sổ quỹ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal GetSoDuDauKy(SqlConnection conn, DateTime tuNgay)
        {
            // Cho phép nhập số dư đầu kỳ để test nếu chưa có dữ liệu thực tế
            decimal soDuDauKyTest = 0;
            if (decimal.TryParse(txtSoDuDauKy.Text, out soDuDauKyTest) && soDuDauKyTest != 0)
            {
                return soDuDauKyTest;
            }

            try
            {
                // Tính số dư từ bút toán trước ngày bắt đầu
                string queryBT = @"
                    SELECT ISNULL(SUM(CASE WHEN TKNO01 = '1111' THEN SOTIEN ELSE 0 END) -
                                  SUM(CASE WHEN TKCO01 = '1111' THEN SOTIEN ELSE 0 END), 0) AS SoDu
                    FROM BUTTOAN B
                    INNER JOIN CHUNGTU C ON B.MACT = C.MACT
                    WHERE (B.TKNO01 = '1111' OR B.TKCO01 = '1111')
                      AND C.NGAYCT < @TuNgay";

                SqlCommand cmdBT = new SqlCommand(queryBT, conn);
                cmdBT.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                object resultBT = cmdBT.ExecuteScalar();

                return (resultBT != null && resultBT != DBNull.Value) ? Convert.ToDecimal(resultBT) : 0;
            }
            catch
            {
                // Trong trường hợp lỗi, trả về 0 để tránh crash
                return 0;
            }
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            LoadSoQuy();
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvSoQuy.Rows.Count <= 1) // chỉ có hàng ký hiệu
                {
                    MessageBox.Show("Không có dữ liệu để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Chuẩn bị model báo cáo
                var model = new SoQuyTienMatReportModel
                {
                    DonVi = "Công ty TNHH Thịnh Nhân Nguyễn Aeon",
                    DiaChi = "30 D. Tân Thắng, Sơn Kỳ, Tân Phú, Hồ Chí Minh",
                    TuNgay = dtpTuNgay.Value.Date,
                    DenNgay = dtpDenNgay.Value.Date,
                    LoaiQuy = "VND",
                    TaiKhoan = "1111",
                    SoDuDauKy = ParseDecimal(txtSoDuDauKy.Text),
                    TongThu = ParseDecimal(txtTongThu.Text),
                    TongChi = ParseDecimal(txtTongChi.Text),
                    SoDuCuoiKy = ParseDecimal(txtSoDuCuoiKy.Text),
                    NgayLapPhieu = DateTime.Now
                };

                // Đổ chi tiết từ lưới (bỏ qua hàng đầu tiên)
                for (int i = 1; i < dgvSoQuy.Rows.Count; i++)
                {
                    var row = dgvSoQuy.Rows[i];
                    if (row.IsNewRow) continue;

                    DateTime ngayGhiSo = SafeToDate(row.Cells["NgayGhiSo"].Value);
                    string soHieuCT = row.Cells["SoHieuCT"].Value?.ToString() ?? string.Empty;
                    string dienGiai = row.Cells["DIENGIAI"].Value?.ToString() ?? string.Empty;
                    string tkDoiUng = row.Cells["TKDoiUng"].Value?.ToString() ?? string.Empty;
                    decimal thu = SafeToDecimal(row.Cells["Thu"].Value);
                    decimal chi = SafeToDecimal(row.Cells["Chi"].Value);
                    decimal ton = SafeToDecimal(row.Cells["Ton"].Value);

                    model.ChiTiet.Add(new SoQuyTienMatChiTiet
                    {
                        NgayGhiSo = ngayGhiSo,
                        NgayChungTu = ngayGhiSo, // nếu không có cột riêng thì dùng cùng ngày
                        SoHieuChungTu = soHieuCT,
                        DienGiai = dienGiai,
                        TKDoiUng = tkDoiUng,
                        Thu = thu,
                        Chi = chi,
                        Ton = ton
                    });
                }

                // Mở form preview
                FrSoQuyTienMatPrint frPreview = new FrSoQuyTienMatPrint(model);
                frPreview.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in sổ quỹ: " + ex.Message + "\n\nChi tiết: " + ex.ToString(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static decimal ParseDecimal(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return 0;
            input = input.Replace(" ", "").Replace(",", "");
            decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out var value);
            return value;
        }

        private static decimal SafeToDecimal(object value)
        {
            if (value == null || value == DBNull.Value) return 0;
            if (value is decimal d) return d;
            if (value is double db) return (decimal)db;
            if (value is float f) return (decimal)f;
            decimal.TryParse(Convert.ToString(value), NumberStyles.Number, CultureInfo.InvariantCulture, out var result);
            return result;
        }

        private static DateTime SafeToDate(object value)
        {
            if (value == null || value == DBNull.Value) return DateTime.MinValue;
            try { return Convert.ToDateTime(value); } catch { return DateTime.MinValue; }
        }

        private void dgvSoQuy_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Check if it is the first row (the header symbol row)
            if (e.RowIndex == 0)
            {
                string columnName = dgvSoQuy.Columns[e.ColumnIndex].Name;
                switch (columnName)
                {
                    case "STT": e.Value = "A"; break;
                    case "NgayGhiSo": e.Value = "B"; break;
                    case "SoHieuCT": e.Value = "C"; break;
                    case "DIENGIAI": e.Value = "E"; break;
                    case "TKDoiUng": e.Value = "G"; break; // Theo yêu cầu mới
                    case "Thu": e.Value = "1"; break;
                    case "Chi": e.Value = "2"; break;
                    case "Ton": e.Value = "3"; break;
                    default: e.Value = ""; break;
                }
                // Center align the symbol headers
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                e.FormattingApplied = true;
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
