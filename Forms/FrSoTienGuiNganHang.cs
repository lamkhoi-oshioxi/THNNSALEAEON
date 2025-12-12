using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    /// <summary>
    /// Form Sổ Tiền Gửi Ngân Hàng (TK 112)
    /// Hiển thị các nghiệp vụ thu/chi qua ngân hàng
    /// </summary>
    public partial class FrSoTienGuiNganHang : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;

        public FrSoTienGuiNganHang()
        {
            InitializeComponent();
        }

        private void FrSoTienGuiNganHang_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;
            LoadSoTienGui();
        }

        private void LoadSoTienGui()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    decimal soDuDauKy = GetSoDuDauKy(conn, dtpTuNgay.Value);
                    txtSoDuDauKy.Text = soDuDauKy.ToString("N0");

                    string query = @"
                        SELECT 
                            B.MABT,
                            C.NGAYCT AS NgayChungTu,
                            C.SOCT AS SoChungTu,
                            B.NOIDUNG,
                            CASE 
                                WHEN B.TKNO01 = '112' OR B.TKNO02 = '112' OR B.TKNO03 = '112' THEN B.SOTIEN
                                ELSE 0
                            END AS ThuTien,
                            CASE 
                                WHEN B.TKCO01 = '112' OR B.TKCO02 = '112' OR B.TKCO03 = '112' THEN B.SOTIEN
                                ELSE 0
                            END AS ChiTien,
                            B.TKNO01,
                            B.TKCO01
                        FROM BUTTOAN B
                        INNER JOIN CHUNGTU C ON B.MACT = C.MACT
                        WHERE (B.TKNO01 = '112' OR B.TKNO02 = '112' OR B.TKNO03 = '112'
                            OR B.TKCO01 = '112' OR B.TKCO02 = '112' OR B.TKCO03 = '112')
                        AND C.NGAYCT BETWEEN @TuNgay AND @DenNgay
                        ORDER BY C.NGAYCT, B.MABT";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                    cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1));

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    decimal soDuLuyKe = soDuDauKy;
                    decimal tongThu = 0;
                    decimal tongChi = 0;

                    dt.Columns.Add("SoDu", typeof(decimal));

                    foreach (DataRow row in dt.Rows)
                    {
                        decimal thuTien = Convert.ToDecimal(row["ThuTien"]);
                        decimal chiTien = Convert.ToDecimal(row["ChiTien"]);

                        soDuLuyKe += thuTien - chiTien;
                        row["SoDu"] = soDuLuyKe;

                        tongThu += thuTien;
                        tongChi += chiTien;
                    }

                    dgvSoTienGui.DataSource = dt;

                    if (dgvSoTienGui.Columns.Contains("MABT"))
                    {
                        dgvSoTienGui.Columns["MABT"].HeaderText = "Mã BT";
                        dgvSoTienGui.Columns["MABT"].Width = 80;
                    }
                    if (dgvSoTienGui.Columns.Contains("NgayChungTu"))
                    {
                        dgvSoTienGui.Columns["NgayChungTu"].HeaderText = "Ngày";
                        dgvSoTienGui.Columns["NgayChungTu"].DefaultCellStyle.Format = "dd/MM/yyyy";
                        dgvSoTienGui.Columns["NgayChungTu"].Width = 100;
                    }
                    if (dgvSoTienGui.Columns.Contains("SoChungTu"))
                    {
                        dgvSoTienGui.Columns["SoChungTu"].HeaderText = "Số CT";
                        dgvSoTienGui.Columns["SoChungTu"].Width = 100;
                    }
                    if (dgvSoTienGui.Columns.Contains("NOIDUNG"))
                    {
                        dgvSoTienGui.Columns["NOIDUNG"].HeaderText = "Nội dung";
                        dgvSoTienGui.Columns["NOIDUNG"].Width = 250;
                    }
                    if (dgvSoTienGui.Columns.Contains("ThuTien"))
                    {
                        dgvSoTienGui.Columns["ThuTien"].HeaderText = "Nợ (Thu)";
                        dgvSoTienGui.Columns["ThuTien"].DefaultCellStyle.Format = "N0";
                        dgvSoTienGui.Columns["ThuTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        dgvSoTienGui.Columns["ThuTien"].Width = 120;
                    }
                    if (dgvSoTienGui.Columns.Contains("ChiTien"))
                    {
                        dgvSoTienGui.Columns["ChiTien"].HeaderText = "Có (Chi)";
                        dgvSoTienGui.Columns["ChiTien"].DefaultCellStyle.Format = "N0";
                        dgvSoTienGui.Columns["ChiTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        dgvSoTienGui.Columns["ChiTien"].Width = 120;
                    }
                    if (dgvSoTienGui.Columns.Contains("SoDu"))
                    {
                        dgvSoTienGui.Columns["SoDu"].HeaderText = "Số dư";
                        dgvSoTienGui.Columns["SoDu"].DefaultCellStyle.Format = "N0";
                        dgvSoTienGui.Columns["SoDu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        dgvSoTienGui.Columns["SoDu"].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
                        dgvSoTienGui.Columns["SoDu"].Width = 150;
                    }
                    if (dgvSoTienGui.Columns.Contains("TKNO01"))
                    {
                        dgvSoTienGui.Columns["TKNO01"].HeaderText = "TK Nợ";
                        dgvSoTienGui.Columns["TKNO01"].Width = 70;
                    }
                    if (dgvSoTienGui.Columns.Contains("TKCO01"))
                    {
                        dgvSoTienGui.Columns["TKCO01"].HeaderText = "TK Có";
                        dgvSoTienGui.Columns["TKCO01"].Width = 70;
                    }

                    txtTongThu.Text = tongThu.ToString("N0");
                    txtTongChi.Text = tongChi.ToString("N0");
                    txtSoDuCuoiKy.Text = soDuLuyKe.ToString("N0");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải sổ tiền gửi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal GetSoDuDauKy(SqlConnection conn, DateTime tuNgay)
        {
            try
            {
                string query = @"SELECT TOP 1 SOTIENNO - SOTIENCOLU AS SoDu 
                                FROM SODUDK 
                                WHERE NGAYDK < @TuNgay AND MATK = '112'
                                ORDER BY NGAYDK DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToDecimal(result);
                }

                string queryBT = @"
                    SELECT 
                        SUM(CASE WHEN B.TKNO01 = '112' OR B.TKNO02 = '112' OR B.TKNO03 = '112' THEN B.SOTIEN ELSE 0 END) -
                        SUM(CASE WHEN B.TKCO01 = '112' OR B.TKCO02 = '112' OR B.TKCO03 = '112' THEN B.SOTIEN ELSE 0 END) AS SoDu
                    FROM BUTTOAN B
                    INNER JOIN CHUNGTU C ON B.MACT = C.MACT
                    WHERE (B.TKNO01 = '112' OR B.TKNO02 = '112' OR B.TKNO03 = '112'
                        OR B.TKCO01 = '112' OR B.TKCO02 = '112' OR B.TKCO03 = '112')
                    AND C.NGAYCT < @TuNgay";

                SqlCommand cmdBT = new SqlCommand(queryBT, conn);
                cmdBT.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                object resultBT = cmdBT.ExecuteScalar();

                return (resultBT != null && resultBT != DBNull.Value) ? Convert.ToDecimal(resultBT) : 0;
            }
            catch
            {
                return 0;
            }
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            LoadSoTienGui();
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvSoTienGui.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tạo danh sách chi tiết
                var chiTietList = new System.Collections.Generic.List<SoQuyChiTiet>();
                
                foreach (DataGridViewRow row in dgvSoTienGui.Rows)
                {
                    if (row.IsNewRow) continue;

                    chiTietList.Add(new SoQuyChiTiet
                    {
                        NgayChungTu = Convert.ToDateTime(row.Cells["NgayChungTu"].Value),
                        SoChungTu = row.Cells["SoChungTu"].Value?.ToString() ?? "",
                        NoiDung = row.Cells["NOIDUNG"].Value?.ToString() ?? "",
                        ThuTien = Convert.ToDecimal(row.Cells["ThuTien"].Value),
                        ChiTien = Convert.ToDecimal(row.Cells["ChiTien"].Value),
                        SoDu = Convert.ToDecimal(row.Cells["SoDu"].Value)
                    });
                }

                // Parse số liệu
                decimal soDuDauKy = 0, soDuCuoiKy = 0, tongThu = 0, tongChi = 0;
                decimal.TryParse(txtSoDuDauKy.Text.Replace(",", ""), out soDuDauKy);
                decimal.TryParse(txtSoDuCuoiKy.Text.Replace(",", ""), out soDuCuoiKy);
                decimal.TryParse(txtTongThu.Text.Replace(",", ""), out tongThu);
                decimal.TryParse(txtTongChi.Text.Replace(",", ""), out tongChi);

                // Tạo dữ liệu in
                PhieuData data = new PhieuData
                {
                    TuNgay = dtpTuNgay.Value,
                    DenNgay = dtpDenNgay.Value,
                    SoDuDauKy = soDuDauKy,
                    SoDuCuoiKy = soDuCuoiKy,
                    TongThu = tongThu,
                    TongChi = tongChi,
                    ChiTietSoQuy = chiTietList.ToArray()
                };

                PhieuInHelper printHelper = new PhieuInHelper("STG", data);
                printHelper.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in sổ: " + ex.Message + "\n\nChi tiết: " + ex.ToString(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
