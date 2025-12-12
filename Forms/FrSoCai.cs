using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using THNNSALEAEON.Forms;

namespace THNNSALEAEON
{
    /// <summary>
    /// Form Sổ Cái Tài Khoản - Mẫu S03b-DN
    /// Theo Thông tư 200/2014/TT-BTC ngày 22/12/2014 của Bộ Tài chính
    /// Hiển thị phát sinh Nợ/Có của bất kỳ tài khoản nào
    /// </summary>
    public partial class FrSoCai : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;
        private decimal duDauNam = 0; // Số dư đầu năm
        private string tinhChatDuDauNam = "(Dư Nợ)"; // Tính chất dư đầu năm

        public FrSoCai()
        {
            InitializeComponent();
        }

        private void FrSoCai_Load(object sender, EventArgs e)
        {
            // Mặc định: Từ đầu tháng đến hôm nay
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;
            LoadTaiKhoan();
        }

        private void LoadTaiKhoan()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Load danh sách tài khoản cấp 1 (111, 112, 156, 511, 3331...)
                    string query = @"SELECT MATKC1, TENTKC1
                                    FROM TAIKHOANC1 
                                    ORDER BY MATKC1";
                    
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Thêm cột hiển thị kết hợp mã + tên
                    dt.Columns.Add("DisplayText", typeof(string), "MATKC1 + ' - ' + TENTKC1");

                    cboTaiKhoan.DataSource = dt;
                    cboTaiKhoan.DisplayMember = "DisplayText";
                    cboTaiKhoan.ValueMember = "MATKC1";
                    
                    if (dt.Rows.Count > 0)
                        cboTaiKhoan.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            if (cboTaiKhoan.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadSoCai();
        }

        private void LoadSoCai()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string maTKC1 = cboTaiKhoan.SelectedValue.ToString(); // Mã tài khoản cấp 1

                    // 1. Tính Số dư đầu năm (01/01/năm hiện tại)
                    DateTime dauNam = new DateTime(DateTime.Now.Year, 1, 1);
                    decimal duNoDauNam = 0, duCoDauNam = 0;
                    string queryDuDauNam = @"
                        SELECT 
                            ISNULL(SUM(DUNO), 0) AS DUNO, 
                            ISNULL(SUM(DUCO), 0) AS DUCO
                        FROM SODUDK SD
                        INNER JOIN TAIKHOANCT TKCT ON SD.MATKCT = TKCT.MATKCT
                        WHERE TKCT.MATKC1 = @MaTKC1";
                    
                    SqlCommand cmdDauNam = new SqlCommand(queryDuDauNam, conn);
                    cmdDauNam.Parameters.AddWithValue("@MaTKC1", maTKC1);
                    SqlDataReader readerDauNam = cmdDauNam.ExecuteReader();
                    if (readerDauNam.Read())
                    {
                        duNoDauNam = Convert.ToDecimal(readerDauNam["DUNO"]);
                        duCoDauNam = Convert.ToDecimal(readerDauNam["DUCO"]);
                    }
                    readerDauNam.Close();

                    duDauNam = duNoDauNam - duCoDauNam;
                    tinhChatDuDauNam = duDauNam >= 0 ? "(Dư Nợ)" : "(Dư Có)";

                    // 2. Tính phát sinh từ đầu năm đến đầu kỳ (để tính dư đầu kỳ)
                    decimal psNoDauKy = 0, psCoDauKy = 0;
                    DateTime tuNgay = dtpTuNgay.Value.Date;
                    
                    if (tuNgay > dauNam)
                    {
                        string queryPSDauKy = @"
                            SELECT 
                                ISNULL(SUM(CASE WHEN (COALESCE(TKNO01.MATKC1, B.TKNO01) = @MaTKC1 OR 
                                                      COALESCE(TKNO02.MATKC1, B.TKNO02) = @MaTKC1 OR 
                                                      COALESCE(TKNO03.MATKC1, B.TKNO03) = @MaTKC1) THEN B.SOTIEN ELSE 0 END), 0) AS PSNo,
                                ISNULL(SUM(CASE WHEN (COALESCE(TKCO01.MATKC1, B.TKCO01) = @MaTKC1 OR 
                                                      COALESCE(TKCO02.MATKC1, B.TKCO02) = @MaTKC1 OR 
                                                      COALESCE(TKCO03.MATKC1, B.TKCO03) = @MaTKC1) THEN B.SOTIEN ELSE 0 END), 0) AS PSCo
                            FROM BUTTOAN B
                            INNER JOIN CHUNGTU C ON B.MACT = C.MACT
                            LEFT JOIN TAIKHOANCT TKNO01 ON B.TKNO01 = TKNO01.MATKCT
                            LEFT JOIN TAIKHOANCT TKNO02 ON B.TKNO02 = TKNO02.MATKCT
                            LEFT JOIN TAIKHOANCT TKNO03 ON B.TKNO03 = TKNO03.MATKCT
                            LEFT JOIN TAIKHOANCT TKCO01 ON B.TKCO01 = TKCO01.MATKCT
                            LEFT JOIN TAIKHOANCT TKCO02 ON B.TKCO02 = TKCO02.MATKCT
                            LEFT JOIN TAIKHOANCT TKCO03 ON B.TKCO03 = TKCO03.MATKCT
                            WHERE (COALESCE(TKNO01.MATKC1, B.TKNO01) = @MaTKC1 OR 
                                   COALESCE(TKNO02.MATKC1, B.TKNO02) = @MaTKC1 OR 
                                   COALESCE(TKNO03.MATKC1, B.TKNO03) = @MaTKC1 OR 
                                   COALESCE(TKCO01.MATKC1, B.TKCO01) = @MaTKC1 OR 
                                   COALESCE(TKCO02.MATKC1, B.TKCO02) = @MaTKC1 OR 
                                   COALESCE(TKCO03.MATKC1, B.TKCO03) = @MaTKC1)
                            AND C.NGAYCT >= @DauNam AND C.NGAYCT < @TuNgay";
                        
                        SqlCommand cmdPSDauKy = new SqlCommand(queryPSDauKy, conn);
                        cmdPSDauKy.Parameters.AddWithValue("@MaTKC1", maTKC1);
                        cmdPSDauKy.Parameters.AddWithValue("@DauNam", dauNam);
                        cmdPSDauKy.Parameters.AddWithValue("@TuNgay", tuNgay);
                        
                        SqlDataReader readerPS = cmdPSDauKy.ExecuteReader();
                        if (readerPS.Read())
                        {
                            psNoDauKy = Convert.ToDecimal(readerPS["PSNo"]);
                            psCoDauKy = Convert.ToDecimal(readerPS["PSCo"]);
                        }
                        readerPS.Close();
                    }

                    // Dư đầu kỳ = Dư đầu năm + PS Nợ - PS Có (từ đầu năm đến đầu kỳ)
                    decimal duDauKy = duDauNam + psNoDauKy - psCoDauKy;
                    txtDuDauKy.Text = Math.Abs(duDauKy).ToString("N0");
                    lblDuDauKy.Text = duDauKy >= 0 ? "(Dư Nợ)" : "(Dư Có)";
                    lblDuDauKy.ForeColor = duDauKy >= 0 ? System.Drawing.Color.FromArgb(0, 102, 204) : System.Drawing.Color.Black;

                    // Tìm tất cả các BUTTOAN có liên quan đến tài khoản cấp 1
                    // TKNO01/TKCO01 có thể là MATKCT (cần JOIN) hoặc MATKC1 trực tiếp
                    // Sử dụng COALESCE để kiểm tra cả hai trường hợp
                    string query = @"
                        SELECT 
                            C.NGAYCT AS NgayCT,
                            C.SOCT AS SoCT,
                            B.NOIDUNG AS DienGiai,
                            -- TK đối ứng: Nếu TK này ở Nợ thì lấy TK Có, và ngược lại
                            CASE 
                                WHEN (COALESCE(TKNO01.MATKC1, B.TKNO01) = @MaTKC1 OR 
                                      COALESCE(TKNO02.MATKC1, B.TKNO02) = @MaTKC1 OR 
                                      COALESCE(TKNO03.MATKC1, B.TKNO03) = @MaTKC1)
                                THEN COALESCE(
                                    CASE WHEN COALESCE(TKCO01.MATKC1, B.TKCO01) != @MaTKC1 THEN B.TKCO01 ELSE NULL END,
                                    CASE WHEN COALESCE(TKCO02.MATKC1, B.TKCO02) != @MaTKC1 THEN B.TKCO02 ELSE NULL END,
                                    CASE WHEN COALESCE(TKCO03.MATKC1, B.TKCO03) != @MaTKC1 THEN B.TKCO03 ELSE NULL END,
                                    ''
                                )
                                ELSE COALESCE(
                                    CASE WHEN COALESCE(TKNO01.MATKC1, B.TKNO01) != @MaTKC1 THEN B.TKNO01 ELSE NULL END,
                                    CASE WHEN COALESCE(TKNO02.MATKC1, B.TKNO02) != @MaTKC1 THEN B.TKNO02 ELSE NULL END,
                                    CASE WHEN COALESCE(TKNO03.MATKC1, B.TKNO03) != @MaTKC1 THEN B.TKNO03 ELSE NULL END,
                                    ''
                                )
                            END AS TKDoiUng,
                            -- Phát sinh Nợ: Khi TK này xuất hiện ở bên Nợ
                            CASE 
                                WHEN (COALESCE(TKNO01.MATKC1, B.TKNO01) = @MaTKC1 OR 
                                      COALESCE(TKNO02.MATKC1, B.TKNO02) = @MaTKC1 OR 
                                      COALESCE(TKNO03.MATKC1, B.TKNO03) = @MaTKC1)
                                THEN B.SOTIEN
                                ELSE 0
                            END AS PhatSinhNo,
                            -- Phát sinh Có: Khi TK này xuất hiện ở bên Có
                            CASE 
                                WHEN (COALESCE(TKCO01.MATKC1, B.TKCO01) = @MaTKC1 OR 
                                      COALESCE(TKCO02.MATKC1, B.TKCO02) = @MaTKC1 OR 
                                      COALESCE(TKCO03.MATKC1, B.TKCO03) = @MaTKC1)
                                THEN B.SOTIEN
                                ELSE 0
                            END AS PhatSinhCo
                        FROM BUTTOAN B
                        INNER JOIN CHUNGTU C ON B.MACT = C.MACT
                        LEFT JOIN TAIKHOANCT TKNO01 ON B.TKNO01 = TKNO01.MATKCT
                        LEFT JOIN TAIKHOANCT TKNO02 ON B.TKNO02 = TKNO02.MATKCT
                        LEFT JOIN TAIKHOANCT TKNO03 ON B.TKNO03 = TKNO03.MATKCT
                        LEFT JOIN TAIKHOANCT TKCO01 ON B.TKCO01 = TKCO01.MATKCT
                        LEFT JOIN TAIKHOANCT TKCO02 ON B.TKCO02 = TKCO02.MATKCT
                        LEFT JOIN TAIKHOANCT TKCO03 ON B.TKCO03 = TKCO03.MATKCT
                        WHERE (COALESCE(TKNO01.MATKC1, B.TKNO01) = @MaTKC1 OR 
                               COALESCE(TKNO02.MATKC1, B.TKNO02) = @MaTKC1 OR 
                               COALESCE(TKNO03.MATKC1, B.TKNO03) = @MaTKC1 OR 
                               COALESCE(TKCO01.MATKC1, B.TKCO01) = @MaTKC1 OR 
                               COALESCE(TKCO02.MATKC1, B.TKCO02) = @MaTKC1 OR 
                               COALESCE(TKCO03.MATKC1, B.TKCO03) = @MaTKC1)
                        AND C.NGAYCT BETWEEN @TuNgay AND @DenNgay
                        ORDER BY C.NGAYCT, B.MABT";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaTKC1", maTKC1);
                    cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                    cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Tính dư cuối sau mỗi dòng
                    decimal duCuoi = duDauKy;
                    decimal tongPSNo = 0, tongPSCo = 0;

                    dt.Columns.Add("STT", typeof(int)); // STT
                    dt.Columns.Add("DuCuoi", typeof(decimal));
                    dt.Columns.Add("TinhChatDu", typeof(string)); // "Nợ" hoặc "Có"

                    int stt = 1;
                    foreach (DataRow row in dt.Rows)
                    {
                        row["STT"] = stt++;
                        
                        decimal psNo = Convert.ToDecimal(row["PhatSinhNo"]);
                        decimal psCo = Convert.ToDecimal(row["PhatSinhCo"]);

                        // Dư = Dư trước + PS Nợ - PS Có
                        duCuoi = duCuoi + psNo - psCo;
                        row["DuCuoi"] = Math.Abs(duCuoi);
                        row["TinhChatDu"] = duCuoi >= 0 ? "Nợ" : "Có";

                        tongPSNo += psNo;
                        tongPSCo += psCo;
                    }

                    dgvSoCai.DataSource = dt;

                    // Format cột theo mẫu S03b-DN
                    // Ẩn một số cột không cần thiết
                    dgvSoCai.Columns["STT"].HeaderText = "STT";
                    dgvSoCai.Columns["STT"].Width = 50;
                    dgvSoCai.Columns["STT"].DisplayIndex = 0;

                    dgvSoCai.Columns["NgayCT"].HeaderText = "Ngày, tháng\nghi sổ (A)";
                    dgvSoCai.Columns["NgayCT"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dgvSoCai.Columns["NgayCT"].Width = 100;
                    dgvSoCai.Columns["NgayCT"].DisplayIndex = 1;

                    dgvSoCai.Columns["SoCT"].HeaderText = "Chứng từ\nSố hiệu (B)";
                    dgvSoCai.Columns["SoCT"].Width = 120;
                    dgvSoCai.Columns["SoCT"].DisplayIndex = 2;

                    dgvSoCai.Columns["DienGiai"].HeaderText = "Diễn giải (C)";
                    dgvSoCai.Columns["DienGiai"].Width = 280;
                    dgvSoCai.Columns["DienGiai"].DisplayIndex = 3;

                    dgvSoCai.Columns["TKDoiUng"].HeaderText = "Số hiệu TK\nđối ứng (E)";
                    dgvSoCai.Columns["TKDoiUng"].Width = 100;
                    dgvSoCai.Columns["TKDoiUng"].DisplayIndex = 4;

                    dgvSoCai.Columns["PhatSinhNo"].HeaderText = "Nợ (1)";
                    dgvSoCai.Columns["PhatSinhNo"].DefaultCellStyle.Format = "N0";
                    dgvSoCai.Columns["PhatSinhNo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvSoCai.Columns["PhatSinhNo"].Width = 120;
                    dgvSoCai.Columns["PhatSinhNo"].DisplayIndex = 5;

                    dgvSoCai.Columns["PhatSinhCo"].HeaderText = "Có (2)";
                    dgvSoCai.Columns["PhatSinhCo"].DefaultCellStyle.Format = "N0";
                    dgvSoCai.Columns["PhatSinhCo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvSoCai.Columns["PhatSinhCo"].Width = 120;
                    dgvSoCai.Columns["PhatSinhCo"].DisplayIndex = 6;

                    dgvSoCai.Columns["DuCuoi"].HeaderText = "Dư cuối";
                    dgvSoCai.Columns["DuCuoi"].DefaultCellStyle.Format = "N0";
                    dgvSoCai.Columns["DuCuoi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvSoCai.Columns["DuCuoi"].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
                    dgvSoCai.Columns["DuCuoi"].Width = 120;
                    dgvSoCai.Columns["DuCuoi"].DisplayIndex = 7;

                    dgvSoCai.Columns["TinhChatDu"].HeaderText = "Tính chất";
                    dgvSoCai.Columns["TinhChatDu"].Width = 70;
                    dgvSoCai.Columns["TinhChatDu"].DisplayIndex = 8;

                    // Hiển thị tổng hợp
                    txtTongPSNo.Text = tongPSNo.ToString("N0");
                    txtTongPSCo.Text = tongPSCo.ToString("N0");
                    txtDuCuoiKy.Text = Math.Abs(duCuoi).ToString("N0");
                    lblDuCuoiKy.Text = duCuoi >= 0 ? "(Dư Nợ)" : "(Dư Có)";
                    lblDuCuoiKy.ForeColor = duCuoi >= 0 ? System.Drawing.Color.FromArgb(0, 102, 204) : System.Drawing.Color.Black;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải sổ cái: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvSoCai.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tạo danh sách chi tiết
                var chiTietList = new System.Collections.Generic.List<SoCaiChiTiet>();
                
                foreach (DataGridViewRow row in dgvSoCai.Rows)
                {
                    if (row.IsNewRow) continue;

                    chiTietList.Add(new SoCaiChiTiet
                    {
                        NgayCT = Convert.ToDateTime(row.Cells["NgayCT"].Value),
                        SoCT = row.Cells["SoCT"].Value?.ToString() ?? "",
                        DienGiai = row.Cells["DienGiai"].Value?.ToString() ?? "",
                        TKDoiUng = row.Cells["TKDoiUng"].Value?.ToString() ?? "",
                        PhatSinhNo = Convert.ToDecimal(row.Cells["PhatSinhNo"].Value),
                        PhatSinhCo = Convert.ToDecimal(row.Cells["PhatSinhCo"].Value),
                        DuCuoi = Convert.ToDecimal(row.Cells["DuCuoi"].Value)
                    });
                }

                // Parse số liệu
                decimal duDauKy = 0, duCuoiKy = 0, tongPSNo = 0, tongPSCo = 0;
                decimal.TryParse(txtDuDauKy.Text.Replace(",", ""), out duDauKy);
                decimal.TryParse(txtDuCuoiKy.Text.Replace(",", ""), out duCuoiKy);
                decimal.TryParse(txtTongPSNo.Text.Replace(",", ""), out tongPSNo);
                decimal.TryParse(txtTongPSCo.Text.Replace(",", ""), out tongPSCo);

                // Tạo dữ liệu in theo mẫu S03b-DN
                PhieuData data = new PhieuData
                {
                    TuNgay = dtpTuNgay.Value,
                    DenNgay = dtpDenNgay.Value,
                    TenTaiKhoan = cboTaiKhoan.Text,
                    MaTaiKhoan = cboTaiKhoan.SelectedValue?.ToString() ?? "",
                    
                    // Số dư đầu năm
                    SoDuDauNam = Math.Abs(duDauNam),
                    TinhChatDuDauNam = tinhChatDuDauNam,
                    
                    // Số dư đầu kỳ
                    SoDuDauKy = duDauKy,
                    TinhChatDuDauKy = lblDuDauKy.Text,
                    
                    // Số dư cuối kỳ
                    SoDuCuoiKy = duCuoiKy,
                    TinhChatDuCuoiKy = lblDuCuoiKy.Text,
                    
                    // Tổng phát sinh
                    TongPSNo = tongPSNo,
                    TongPSCo = tongPSCo,
                    
                    // Chi tiết
                    ChiTietSoCai = chiTietList.ToArray()
                };

                // Mở form Print Preview mới
                FrSoCaiPrint printForm = new FrSoCaiPrint(data);
                printForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in sổ cái: " + ex.Message + "\n\nChi tiết: " + ex.ToString(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
