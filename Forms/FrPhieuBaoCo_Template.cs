using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    /// <summary>
    /// Form Phiếu Báo Có - Thu tiền qua ngân hàng
    /// Tương tự FrPhieuThu nhưng dùng TK 112 (Tiền gửi ngân hàng)
    /// </summary>
    public partial class FrPhieuBaoCo : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;
        private string currentMaPBC = "";
        private string selectedMaBill = "";
        private bool isPosted = false;
        private bool isEditMode = false;

        public FrPhieuBaoCo()
        {
            InitializeComponent();
        }

        public FrPhieuBaoCo(string maBill)
        {
            InitializeComponent();
            selectedMaBill = maBill;
        }

        private void FrPhieuBaoCo_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadPhieuBaoCo();
            SetFormState(FormState.View);
            
            if (!string.IsNullOrEmpty(selectedMaBill))
            {
                SearchBillByMa(selectedMaBill);
                btnThem_Click(null, null);
            }
        }

        private void GenerateNewMaPBC()
        {
            try
            {
                // Sử dụng ChungTuHelper để sinh mã Báo Có tự động
                // Format: BC + DDMMYY + 3 số tăng dần (VD: BC211124001)
                currentMaPBC = ChungTuHelper.SinhMaChungTu("BC", dtpNgay.Value);
                txtMaPBC.Text = currentMaPBC;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sinh mã Phiếu Báo Có: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Load tất cả tài khoản từ TAIKHOANC1 và C2 cho TK Nợ
                    string queryTKNo = @"SELECT DISTINCT MATK, MATK + ' - ' + TENTK AS DISPLAY 
                                        FROM (
                                            SELECT MATKC1 AS MATK, TENTKC1 AS TENTK FROM TAIKHOANC1
                                            UNION
                                            SELECT MATKC2 AS MATK, TENTKC2 AS TENTK FROM TAIKHOANC2
                                        ) AS TK
                                        ORDER BY MATK";
                    SqlDataAdapter adapterTKNo = new SqlDataAdapter(queryTKNo, conn);
                    DataTable dtTKNo = new DataTable();
                    adapterTKNo.Fill(dtTKNo);
                    cboTKNo.DataSource = dtTKNo;
                    cboTKNo.DisplayMember = "DISPLAY";
                    cboTKNo.ValueMember = "MATK";
                    // Mặc định chọn 1121 (Tiền gửi ngân hàng) - Đề xuất cho thanh toán chuyển khoản
                    try
                    {
                        cboTKNo.SelectedValue = "1121";
                    }
                    catch
                    {
                        // Nếu không có 1121, thử chọn 112
                        try
                        {
                            cboTKNo.SelectedValue = "112";
                        }
                        catch { }
                    }

                    // Load tất cả tài khoản cho TK Có
                    string queryTKCo = @"SELECT DISTINCT MATK, MATK + ' - ' + TENTK AS DISPLAY 
                                        FROM (
                                            SELECT MATKC1 AS MATK, TENTKC1 AS TENTK FROM TAIKHOANC1
                                            UNION
                                            SELECT MATKC2 AS MATK, TENTKC2 AS TENTK FROM TAIKHOANC2
                                        ) AS TK
                                        ORDER BY MATK";
                    SqlDataAdapter adapterTKCo = new SqlDataAdapter(queryTKCo, conn);
                    DataTable dtTKCo = new DataTable();
                    adapterTKCo.Fill(dtTKCo);
                    cboTKCo.DataSource = dtTKCo;
                    cboTKCo.DisplayMember = "DISPLAY";
                    cboTKCo.ValueMember = "MATK";
                    // Mặc định chọn 131 (Phải thu khách hàng)
                    cboTKCo.SelectedValue = "131";

                    // Load Tài khoản C1 - Format: Mã - Tên
                    string queryTKC1 = "SELECT MATKC1, MATKC1 + ' - ' + TENTKC1 AS DISPLAY FROM TAIKHOANC1 ORDER BY MATKC1";
                    SqlDataAdapter adapterTKC1 = new SqlDataAdapter(queryTKC1, conn);
                    DataTable dtTKC1 = new DataTable();
                    adapterTKC1.Fill(dtTKC1);
                    cboMaTKC1.DataSource = dtTKC1;
                    cboMaTKC1.DisplayMember = "DISPLAY";
                    cboMaTKC1.ValueMember = "MATKC1";
                    cboMaTKC1.SelectedIndex = -1;

                    // Load Tài khoản C2 - Format: Mã - Tên
                    string queryTKC2 = "SELECT MATKC2, MATKC2 + ' - ' + TENTKC2 AS DISPLAY FROM TAIKHOANC2 ORDER BY MATKC2";
                    SqlDataAdapter adapterTKC2 = new SqlDataAdapter(queryTKC2, conn);
                    DataTable dtTKC2 = new DataTable();
                    adapterTKC2.Fill(dtTKC2);
                    cboMaTKC2.DataSource = dtTKC2;
                    cboMaTKC2.DisplayMember = "DISPLAY";
                    cboMaTKC2.ValueMember = "MATKC2";
                    cboMaTKC2.SelectedIndex = -1;

                    // Load Nhân viên
                    string queryNV = "SELECT MANV, TENNV FROM NHANVIEN_ ORDER BY TENNV";
                    SqlDataAdapter adapterNV = new SqlDataAdapter(queryNV, conn);
                    DataTable dtNV = new DataTable();
                    adapterNV.Fill(dtNV);
                    cboNhanVien.DataSource = dtNV;
                    cboNhanVien.DisplayMember = "TENNV";
                    cboNhanVien.ValueMember = "MANV";
                    cboNhanVien.SelectedIndex = -1;

                    // Load Khách hàng
                    string queryKH = "SELECT MAKH, TENKH FROM KHACHHANG ORDER BY TENKH";
                    SqlDataAdapter adapterKH = new SqlDataAdapter(queryKH, conn);
                    DataTable dtKH = new DataTable();
                    adapterKH.Fill(dtKH);
                    DataRow emptyRow = dtKH.NewRow();
                    emptyRow["MAKH"] = "";
                    emptyRow["TENKH"] = "-- Chọn khách hàng --";
                    dtKH.Rows.InsertAt(emptyRow, 0);
                    cboKhachHangTKCT.DataSource = dtKH;
                    cboKhachHangTKCT.DisplayMember = "TENKH";
                    cboKhachHangTKCT.ValueMember = "MAKH";
                    cboKhachHangTKCT.SelectedIndex = 0;

                    // Load Nhà cung cấp
                    string queryNCC = "SELECT MANCC, TENNCC FROM NCC ORDER BY TENNCC";
                    SqlDataAdapter adapterNCC = new SqlDataAdapter(queryNCC, conn);
                    DataTable dtNCC = new DataTable();
                    adapterNCC.Fill(dtNCC);
                    DataRow emptyRowNCC = dtNCC.NewRow();
                    emptyRowNCC["MANCC"] = "";
                    emptyRowNCC["TENNCC"] = "-- Chọn nhà cung cấp --";
                    dtNCC.Rows.InsertAt(emptyRowNCC, 0);
                    cboNhaCungCap.DataSource = dtNCC;
                    cboNhaCungCap.DisplayMember = "TENNCC";
                    cboNhaCungCap.ValueMember = "MANCC";
                    cboNhaCungCap.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            // Tìm bill có PT thanh toán = "Chuyển khoản"
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT B.MASOBILL AS MABILL, B.NGAYLAPBILL AS NGAYBILL, K.TENKH, 
                                    ISNULL(CAST((
                                        SELECT SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) * ISNULL(S.DONGIABAN, 0) * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0))
                                        FROM CHITIETBILL C
                                        LEFT JOIN SANPHAM S ON C.MASP = S.MASP
                                        LEFT JOIN GIAMGIA G ON C.MAGG = G.MAGG
                                        WHERE C.MASOBILL = B.MASOBILL
                                    ) AS FLOAT), 0) * 1.1 AS TONGTHANHTOAN
                                    FROM DMBILL B
                                    LEFT JOIN KHACHHANG K ON B.MAKH = K.MAKH
                                    LEFT JOIN PTTHANHTOAN PT ON B.MAPTTT = PT.MAPTTT
                                    WHERE PT.TENPTTT = N'Chuyển khoản'
                                    AND B.NGAYLAPBILL BETWEEN @TuNgay AND @DenNgay";

                    if (!string.IsNullOrWhiteSpace(txtMaBill.Text))
                    {
                        query += " AND B.MASOBILL LIKE @MaBill";
                    }
                    
                    query += " ORDER BY B.NGAYLAPBILL DESC, B.MASOBILL DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                    cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date.AddDays(1));

                    if (!string.IsNullOrWhiteSpace(txtMaBill.Text))
                    {
                        cmd.Parameters.AddWithValue("@MaBill", "%" + txtMaBill.Text + "%");
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvBills.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKhachHang.Text) || string.IsNullOrWhiteSpace(txtSoTien.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal soTien;
            if (!decimal.TryParse(txtSoTien.Text.Replace(",", ""), out soTien) || soTien <= 0)
            {
                MessageBox.Show("Số tiền không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validation TAIKHOANCT
            if (string.IsNullOrWhiteSpace(txtMaTKCT.Text))
            {
                MessageBox.Show("Vui lòng nhập mã tài khoản chi tiết!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboMaTKC1.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn mã tài khoản cấp 1!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboMaTKC2.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn mã tài khoản cấp 2!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlTransaction trans = conn.BeginTransaction();

                    try
                    {
                        // Lấy thông tin VAT và số lượng từ bill
                        decimal tongTruocVAT = 0;
                        decimal tienVAT = 0;
                        decimal vatPercent = 0;
                        decimal tongSoLuong = 0; // Tổng số lượng từ CHITIETBILL

                        if (!string.IsNullOrEmpty(selectedMaBill))
                        {
                            // Lấy THUESUAT (VAT) từ DMBILL - Bắt buộc phải có
                            string queryThueSuat = "SELECT THUESUAT FROM DMBILL WHERE MASOBILL = @MaBill";
                            SqlCommand cmdThueSuat = new SqlCommand(queryThueSuat, conn, trans);
                            cmdThueSuat.Parameters.AddWithValue("@MaBill", selectedMaBill);
                            object resultThueSuat = cmdThueSuat.ExecuteScalar();
                            if (resultThueSuat != null && resultThueSuat != DBNull.Value)
                            {
                                vatPercent = Convert.ToDecimal(resultThueSuat);
                            }
                            else
                            {
                                // Nếu không có THUESUAT trong bill, báo lỗi
                                MessageBox.Show("Bill không có thông tin thuế suất (THUESUAT)! Vui lòng kiểm tra lại bill.", 
                                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                trans.Rollback();
                                return;
                            }

                            // Tính tổng trước VAT từ CHITIETBILL
                            string queryTongTruocVAT = @"SELECT ISNULL(SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) * ISNULL(S.DONGIABAN, 0) * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0)), 0) AS TONGTIEN
                                                        FROM CHITIETBILL C
                                                        LEFT JOIN SANPHAM S ON C.MASP = S.MASP
                                                        LEFT JOIN GIAMGIA G ON C.MAGG = G.MAGG
                                                        WHERE C.MASOBILL = @MaBill";
                            SqlCommand cmdTong = new SqlCommand(queryTongTruocVAT, conn, trans);
                            cmdTong.Parameters.AddWithValue("@MaBill", selectedMaBill);
                            object resultTong = cmdTong.ExecuteScalar();
                            if (resultTong != null && resultTong != DBNull.Value)
                            {
                                tongTruocVAT = Convert.ToDecimal(resultTong);
                            }

                            // Tính tổng số lượng từ CHITIETBILL
                            string queryTongSoLuong = @"SELECT ISNULL(SUM(ISNULL(TRY_CAST(SOLUONG AS FLOAT), 0)), 0) AS TONGSOLUONG
                                                        FROM CHITIETBILL
                                                        WHERE MASOBILL = @MaBill";
                            SqlCommand cmdSoLuong = new SqlCommand(queryTongSoLuong, conn, trans);
                            cmdSoLuong.Parameters.AddWithValue("@MaBill", selectedMaBill);
                            object resultSoLuong = cmdSoLuong.ExecuteScalar();
                            if (resultSoLuong != null && resultSoLuong != DBNull.Value)
                            {
                                tongSoLuong = Convert.ToDecimal(resultSoLuong);
                            }

                            // Tính VAT từ THUESUAT của bill
                            tienVAT = tongTruocVAT * vatPercent / 100;
                        }
                        else
                        {
                            // Nếu không có bill, yêu cầu chọn bill để lấy THUESUAT
                            MessageBox.Show("Vui lòng chọn bill để lấy thông tin thuế suất (THUESUAT)!", 
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            trans.Rollback();
                            return;
                        }

                        // Lưu TAIKHOANCT trước
                        string maTKCT = txtMaTKCT.Text.Trim();
                        string maTKC1 = cboMaTKC1.SelectedValue?.ToString();
                        string maTKC2 = cboMaTKC2.SelectedValue?.ToString();

                        // Kiểm tra MATKCT đã tồn tại chưa
                        string queryCheck = "SELECT COUNT(*) FROM TAIKHOANCT WHERE MATKCT = @MaTKCT";
                        SqlCommand cmdCheck = new SqlCommand(queryCheck, conn, trans);
                        cmdCheck.Parameters.AddWithValue("@MaTKCT", maTKCT);
                        int count = (int)cmdCheck.ExecuteScalar();

                        if (count == 0)
                        {
                            // Insert TAIKHOANCT mới
                            string queryInsertTKCT = @"INSERT INTO TAIKHOANCT (MATKCT, MANV, MATKC1, MAKH, MANCC, MATKC2, TENTKCT)
                                                       VALUES (@MATKCT, @MANV, @MATKC1, @MAKH, @MANCC, @MATKC2, @TENTKCT)";
                            SqlCommand cmdInsertTKCT = new SqlCommand(queryInsertTKCT, conn, trans);
                            cmdInsertTKCT.Parameters.AddWithValue("@MATKCT", maTKCT);
                            cmdInsertTKCT.Parameters.AddWithValue("@MANV", cboNhanVien.SelectedIndex >= 0 && cboNhanVien.SelectedValue != null ? cboNhanVien.SelectedValue : (object)DBNull.Value);
                            cmdInsertTKCT.Parameters.AddWithValue("@MATKC1", maTKC1);
                            cmdInsertTKCT.Parameters.AddWithValue("@MAKH", cboKhachHangTKCT.SelectedIndex > 0 && cboKhachHangTKCT.SelectedValue != null ? cboKhachHangTKCT.SelectedValue : (object)DBNull.Value);
                            cmdInsertTKCT.Parameters.AddWithValue("@MANCC", cboNhaCungCap.SelectedIndex > 0 && cboNhaCungCap.SelectedValue != null ? cboNhaCungCap.SelectedValue : (object)DBNull.Value);
                            cmdInsertTKCT.Parameters.AddWithValue("@MATKC2", maTKC2);
                            cmdInsertTKCT.Parameters.AddWithValue("@TENTKCT", string.IsNullOrWhiteSpace(txtTenTKCT.Text) ? (object)DBNull.Value : txtTenTKCT.Text.Trim());
                            cmdInsertTKCT.ExecuteNonQuery();
                        }
                        else
                        {
                            // Update TAIKHOANCT nếu đã tồn tại
                            string queryUpdateTKCT = @"UPDATE TAIKHOANCT 
                                                       SET MANV = @MANV, MATKC1 = @MATKC1, MAKH = @MAKH, MANCC = @MANCC, MATKC2 = @MATKC2, TENTKCT = @TENTKCT
                                                       WHERE MATKCT = @MATKCT";
                            SqlCommand cmdUpdateTKCT = new SqlCommand(queryUpdateTKCT, conn, trans);
                            cmdUpdateTKCT.Parameters.AddWithValue("@MATKCT", maTKCT);
                            cmdUpdateTKCT.Parameters.AddWithValue("@MANV", cboNhanVien.SelectedIndex >= 0 && cboNhanVien.SelectedValue != null ? cboNhanVien.SelectedValue : (object)DBNull.Value);
                            cmdUpdateTKCT.Parameters.AddWithValue("@MATKC1", maTKC1);
                            cmdUpdateTKCT.Parameters.AddWithValue("@MAKH", cboKhachHangTKCT.SelectedIndex > 0 && cboKhachHangTKCT.SelectedValue != null ? cboKhachHangTKCT.SelectedValue : (object)DBNull.Value);
                            cmdUpdateTKCT.Parameters.AddWithValue("@MANCC", cboNhaCungCap.SelectedIndex > 0 && cboNhaCungCap.SelectedValue != null ? cboNhaCungCap.SelectedValue : (object)DBNull.Value);
                            cmdUpdateTKCT.Parameters.AddWithValue("@MATKC2", maTKC2);
                            cmdUpdateTKCT.Parameters.AddWithValue("@TENTKCT", string.IsNullOrWhiteSpace(txtTenTKCT.Text) ? (object)DBNull.Value : txtTenTKCT.Text.Trim());
                            cmdUpdateTKCT.ExecuteNonQuery();
                        }

                        // 1. Tạo CHUNGTU
                        string queryCT = @"INSERT INTO CHUNGTU (MACT, MALOAICT, SOCT, NGAYCT, DIENGIAI)
                                        VALUES (@MaCT, 'BC', @SoCT, @NgayCT, @DienGiai)";
                        SqlCommand cmdCT = new SqlCommand(queryCT, conn, trans);
                        cmdCT.Parameters.AddWithValue("@MaCT", currentMaPBC);
                        cmdCT.Parameters.AddWithValue("@SoCT", string.IsNullOrEmpty(selectedMaBill) ? currentMaPBC : selectedMaBill);
                        cmdCT.Parameters.AddWithValue("@NgayCT", dtpNgay.Value);
                        cmdCT.Parameters.AddWithValue("@DienGiai", txtDienGiai.Text.Trim());
                        cmdCT.ExecuteNonQuery();

                        // 2. Tạo BUTTOAN chính: Nợ 112 (Tiền gửi ngân hàng) / Có 131 (Phải thu khách hàng) - Tổng trước VAT
                        string tkNo = ((DataRowView)cboTKNo.SelectedItem)["MATK"].ToString();
                        string tkCo = ((DataRowView)cboTKCo.SelectedItem)["MATK"].ToString();

                        string maBT1 = GenerateNewMaBT(conn, trans);
                        string queryBT1 = @"INSERT INTO BUTTOAN (MABT, MACT, MATKCT, NOIDUNG, TKNO01, TKCO01, SOLUONG, SOTIEN)
                                            VALUES (@MaBT, @MaCT, @MaTKCT, @NoiDung, @TKNo, @TKCo, @SoLuong, @SoTien)";
                        SqlCommand cmdBT1 = new SqlCommand(queryBT1, conn, trans);
                        cmdBT1.Parameters.AddWithValue("@MaBT", maBT1);
                        cmdBT1.Parameters.AddWithValue("@MaCT", currentMaPBC);
                        cmdBT1.Parameters.AddWithValue("@MaTKCT", maTKCT);
                        cmdBT1.Parameters.AddWithValue("@NoiDung", txtDienGiai.Text.Trim() + " - Tổng trước VAT");
                        cmdBT1.Parameters.AddWithValue("@TKNo", tkNo); // 112 - Tiền gửi ngân hàng
                        cmdBT1.Parameters.AddWithValue("@TKCo", tkCo); // 131 - Phải thu khách hàng
                        cmdBT1.Parameters.AddWithValue("@SoLuong", tongSoLuong);
                        cmdBT1.Parameters.AddWithValue("@SoTien", tongTruocVAT);
                        cmdBT1.ExecuteNonQuery();

                        // 3. Tạo BUTTOAN VAT: Nợ 131 / Có 33311 (VAT đầu ra) - Nếu có VAT
                        if (tienVAT > 0)
                        {
                            string maBT2 = GenerateNewMaBT(conn, trans);
                            string queryBT2 = @"INSERT INTO BUTTOAN (MABT, MACT, MATKCT, NOIDUNG, TKNO01, TKCO01, SOLUONG, SOTIEN)
                                                VALUES (@MaBT, @MaCT, @MaTKCT, @NoiDung, @TKNo, @TKCo, @SoLuong, @SoTien)";
                            SqlCommand cmdBT2 = new SqlCommand(queryBT2, conn, trans);
                            cmdBT2.Parameters.AddWithValue("@MaBT", maBT2);
                            cmdBT2.Parameters.AddWithValue("@MaCT", currentMaPBC);
                            cmdBT2.Parameters.AddWithValue("@MaTKCT", maTKCT);
                            cmdBT2.Parameters.AddWithValue("@NoiDung", txtDienGiai.Text.Trim() + " - VAT");
                            cmdBT2.Parameters.AddWithValue("@TKNo", "131"); // 131 - Phải thu khách hàng
                            cmdBT2.Parameters.AddWithValue("@TKCo", "33311"); // 33311 - VAT đầu ra
                            cmdBT2.Parameters.AddWithValue("@SoLuong", tongSoLuong);
                            cmdBT2.Parameters.AddWithValue("@SoTien", tienVAT);
                            cmdBT2.ExecuteNonQuery();
                        }

                        trans.Commit();
                        MessageBox.Show("Lưu phiếu báo có thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPhieuBaoCo();
                        SetFormState(FormState.Saved);
                        isPosted = false;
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
                MessageBox.Show("Lỗi lưu: " + ex.Message);
            }
        }

        private void btnGhiSo_Click(object sender, EventArgs e)
        {
            // Ghi sổ: Nợ 112 / Có 131 hoặc 511
            if (string.IsNullOrEmpty(currentMaPBC))
            {
                MessageBox.Show("Vui lòng chọn phiếu báo có cần ghi sổ!");
                return;
            }

            if (isPosted)
            {
                MessageBox.Show("Phiếu báo có đã được ghi sổ!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlTransaction trans = conn.BeginTransaction();

                    try
                    {
                        // Kiểm tra CHUNGTU đã tồn tại chưa
                        string checkQuery = "SELECT COUNT(*) FROM CHUNGTU WHERE MACT = @MaCT AND MALOAICT = 'BC'";
                        SqlCommand cmdCheck = new SqlCommand(checkQuery, conn, trans);
                        cmdCheck.Parameters.AddWithValue("@MaCT", currentMaPBC);
                        int exists = (int)cmdCheck.ExecuteScalar();

                        if (exists == 0)
                        {
                            MessageBox.Show("Vui lòng lưu phiếu báo có trước khi ghi sổ!");
                            trans.Rollback();
                            return;
                        }

                        // Tạo BUTTOAN (bút toán kế toán)
                        string tkNo = cboTKNo.SelectedValue?.ToString() ?? "112";
                        string tkCo = cboTKCo.SelectedValue?.ToString() ?? "131";
                        
                        // Tìm MATKCT phù hợp trong TAIKHOANCT
                        string queryFindTKCT = @"SELECT TOP 1 MATKCT FROM TAIKHOANCT 
                                                WHERE MATKC1 = @MATKC1 AND MATKC2 = @MATKC2";
                        SqlCommand cmdFindTKCT = new SqlCommand(queryFindTKCT, conn, trans);
                        cmdFindTKCT.Parameters.AddWithValue("@MATKC1", tkNo);
                        cmdFindTKCT.Parameters.AddWithValue("@MATKC2", tkCo);
                        object resultTKCT = cmdFindTKCT.ExecuteScalar();
                        
                        string maTKCT;
                        if (resultTKCT == null)
                        {
                            // Nếu không tìm thấy, lấy MATKCT đầu tiên trong database
                            string queryFirstTKCT = "SELECT TOP 1 MATKCT FROM TAIKHOANCT";
                            SqlCommand cmdFirstTKCT = new SqlCommand(queryFirstTKCT, conn, trans);
                            object firstResult = cmdFirstTKCT.ExecuteScalar();
                            
                            if (firstResult == null)
                            {
                                MessageBox.Show("Không tìm thấy tài khoản chi tiết trong hệ thống. Vui lòng thêm dữ liệu TAIKHOANCT!");
                                trans.Rollback();
                                return;
                            }
                            maTKCT = firstResult.ToString();
                        }
                        else
                        {
                            maTKCT = resultTKCT.ToString();
                        }

                        // Lấy số lượng từ CHITIETBILL nếu có bill
                        decimal tongSoLuong = 0;
                        // Lấy selectedMaBill từ CHUNGTU.SOCT
                        string maBillFromCT = "";
                        string queryGetBill = "SELECT SOCT FROM CHUNGTU WHERE MACT = @MaCT AND MALOAICT = 'BC'";
                        SqlCommand cmdGetBill = new SqlCommand(queryGetBill, conn, trans);
                        cmdGetBill.Parameters.AddWithValue("@MaCT", currentMaPBC);
                        object resultBill = cmdGetBill.ExecuteScalar();
                        if (resultBill != null && resultBill != DBNull.Value)
                        {
                            maBillFromCT = resultBill.ToString();
                        }

                        if (!string.IsNullOrEmpty(maBillFromCT))
                        {
                            string queryTongSoLuong = @"SELECT ISNULL(SUM(ISNULL(TRY_CAST(SOLUONG AS FLOAT), 0)), 0) AS TONGSOLUONG
                                                        FROM CHITIETBILL
                                                        WHERE MASOBILL = @MaBill";
                            SqlCommand cmdSoLuong = new SqlCommand(queryTongSoLuong, conn, trans);
                            cmdSoLuong.Parameters.AddWithValue("@MaBill", maBillFromCT);
                            object resultSoLuong = cmdSoLuong.ExecuteScalar();
                            if (resultSoLuong != null && resultSoLuong != DBNull.Value)
                            {
                                tongSoLuong = Convert.ToDecimal(resultSoLuong);
                            }
                        }

                        // Delete draft BUTTOAN if exists
                        string queryDeleteDraft = "DELETE FROM BUTTOAN WHERE MACT = @MaCT AND NOIDUNG = 'DRAFT'";
                        SqlCommand cmdDeleteDraft = new SqlCommand(queryDeleteDraft, conn, trans);
                        cmdDeleteDraft.Parameters.AddWithValue("@MaCT", currentMaPBC);
                        cmdDeleteDraft.ExecuteNonQuery();

                        // Insert actual BUTTOAN with full accounting info
                        string queryButToan = @"INSERT INTO BUTTOAN (MABT, MACT, MATKCT, NOIDUNG, TKNO01, TKCO01, SOLUONG, SOTIEN)
                                               VALUES (@MaBT, @MaCT, @MATKCT, @NoiDung, @TKNo, @TKCo, @SoLuong, @SoTien)";
                        SqlCommand cmdButToan = new SqlCommand(queryButToan, conn, trans);
                        cmdButToan.Parameters.AddWithValue("@MaBT", currentMaPBC + "_BT");
                        cmdButToan.Parameters.AddWithValue("@MaCT", currentMaPBC);
                        cmdButToan.Parameters.AddWithValue("@MATKCT", maTKCT);
                        cmdButToan.Parameters.AddWithValue("@NoiDung", txtDienGiai.Text);
                        cmdButToan.Parameters.AddWithValue("@TKNo", tkNo);
                        cmdButToan.Parameters.AddWithValue("@TKCo", tkCo);
                        cmdButToan.Parameters.AddWithValue("@SoLuong", tongSoLuong);
                        cmdButToan.Parameters.AddWithValue("@SoTien", decimal.Parse(txtSoTien.Text.Replace(",", "")));
                        cmdButToan.ExecuteNonQuery();

                        trans.Commit();
                        isPosted = true;
                        MessageBox.Show("Ghi sổ thành công!");
                        LoadPhieuBaoCo();
                        SetFormState(FormState.Saved);
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi ghi sổ: " + ex.Message);
            }
        }

        private void dgvBills_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && grpThongTin.Enabled)
            {
                DataGridViewRow row = dgvBills.Rows[e.RowIndex];
                selectedMaBill = row.Cells["MABILL"].Value.ToString();
                
                txtKhachHang.Text = row.Cells["TENKH"].Value?.ToString();
                txtSoTien.Text = Convert.ToDecimal(row.Cells["TONGTHANHTOAN"].Value).ToString("N0");
                txtDienGiai.Text = "Thu tiền chuyển khoản - Bill: " + selectedMaBill;

                // Tự động điền khách hàng vào TAIKHOANCT
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string queryKH = "SELECT MAKH FROM DMBILL WHERE MASOBILL = @MaBill";
                        SqlCommand cmdKH = new SqlCommand(queryKH, conn);
                        cmdKH.Parameters.AddWithValue("@MaBill", selectedMaBill);
                        object result = cmdKH.ExecuteScalar();
                        if (result != null)
                        {
                            string maKH = result.ToString();
                            // Tìm và chọn khách hàng trong combobox
                            for (int i = 0; i < cboKhachHangTKCT.Items.Count; i++)
                            {
                                DataRowView drv = (DataRowView)cboKhachHangTKCT.Items[i];
                                if (drv["MAKH"].ToString() == maKH)
                                {
                                    cboKhachHangTKCT.SelectedIndex = i;
                                    break;
                                }
                            }
                        }
                    }
                }
                catch { }
            }
        }

        private void dgvPhieuBaoCo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvPhieuBaoCo.Rows[e.RowIndex];
                    currentMaPBC = row.Cells["MAPBC"].Value?.ToString();
                    
                    // Load thông tin phiếu báo có
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = @"SELECT CT.MACT, CT.NGAYCT, CT.DIENGIAI, CT.SOCT,
                                       ISNULL(SUM(BT.SOTIEN), 0) AS SOTIEN
                                       FROM CHUNGTU CT
                                       LEFT JOIN BUTTOAN BT ON CT.MACT = BT.MACT
                                       WHERE CT.MACT = @MaCT AND CT.MALOAICT = 'BC'
                                       GROUP BY CT.MACT, CT.NGAYCT, CT.DIENGIAI, CT.SOCT";
                        
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@MaCT", currentMaPBC);
                        
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtMaPBC.Text = reader["MACT"].ToString();
                                dtpNgay.Value = Convert.ToDateTime(reader["NGAYCT"]);
                                txtDienGiai.Text = reader["DIENGIAI"].ToString();
                                txtSoTien.Text = Convert.ToDecimal(reader["SOTIEN"]).ToString("N0");
                                
                                // Extract customer name from description if available
                                string dienGiai = reader["DIENGIAI"].ToString();
                                if (dienGiai.Contains(" - Bill: "))
                                {
                                    selectedMaBill = dienGiai.Substring(dienGiai.IndexOf(" - Bill: ") + 9);
                                }
                                else if (reader["SOCT"] != DBNull.Value)
                                {
                                    selectedMaBill = reader["SOCT"].ToString();
                                }
                            }
                        }

                        // Load TAIKHOANCT từ BUTTOAN
                        string queryTKCT = @"SELECT TOP 1 BT.MATKCT, TKCT.MANV, TKCT.MATKC1, TKCT.MAKH, TKCT.MANCC, TKCT.MATKC2, TKCT.TENTKCT
                                            FROM BUTTOAN BT
                                            LEFT JOIN TAIKHOANCT TKCT ON BT.MATKCT = TKCT.MATKCT
                                            WHERE BT.MACT = @MaCT
                                            ORDER BY BT.MABT";
                        SqlCommand cmdTKCT = new SqlCommand(queryTKCT, conn);
                        cmdTKCT.Parameters.AddWithValue("@MaCT", currentMaPBC);
                        
                        using (SqlDataReader reader = cmdTKCT.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtMaTKCT.Text = reader["MATKCT"] != DBNull.Value ? reader["MATKCT"].ToString() : "";
                                
                                if (reader["MANV"] != DBNull.Value)
                                    SetComboBoxValue(cboNhanVien, reader["MANV"].ToString());
                                
                                if (reader["MATKC1"] != DBNull.Value)
                                    SetComboBoxValue(cboMaTKC1, reader["MATKC1"].ToString());
                                
                                if (reader["MAKH"] != DBNull.Value)
                                    SetComboBoxValue(cboKhachHangTKCT, reader["MAKH"].ToString());
                                
                                if (reader["MANCC"] != DBNull.Value)
                                    SetComboBoxValue(cboNhaCungCap, reader["MANCC"].ToString());
                                
                                if (reader["MATKC2"] != DBNull.Value)
                                    SetComboBoxValue(cboMaTKC2, reader["MATKC2"].ToString());
                                
                                txtTenTKCT.Text = reader["TENTKCT"] != DBNull.Value ? reader["TENTKCT"].ToString() : "";
                            }
                        }
                    }
                    
                    // Check if posted (có bút toán thực, không phải DRAFT)
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string queryCheck = "SELECT COUNT(*) FROM BUTTOAN WHERE MACT = @MaCT AND NOIDUNG != 'DRAFT'";
                        SqlCommand cmdCheck = new SqlCommand(queryCheck, conn);
                        cmdCheck.Parameters.AddWithValue("@MaCT", currentMaPBC);
                        int count = (int)cmdCheck.ExecuteScalar();
                        isPosted = (count > 0);
                    }
                    
                    SetFormState(FormState.Saved);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi load phiếu báo có: " + ex.Message);
                }
            }
        }

        private void SetComboBoxValue(ComboBox cbo, string value)
        {
            for (int i = 0; i < cbo.Items.Count; i++)
            {
                DataRowView drv = (DataRowView)cbo.Items[i];
                if (drv[cbo.ValueMember].ToString() == value)
                {
                    cbo.SelectedIndex = i;
                    return;
                }
            }
        }

        private void LoadPhieuBaoCo()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT CT.MACT AS MAPBC, CT.NGAYCT AS NGAYPBC, 
                                    CT.DIENGIAI, 
                                    ISNULL((SELECT TOP 1 SOTIEN FROM BUTTOAN WHERE MACT = CT.MACT), 0) AS SOTIEN,
                                    CASE WHEN EXISTS(SELECT 1 FROM BUTTOAN BT WHERE BT.MACT = CT.MACT AND BT.NOIDUNG != 'DRAFT') 
                                         THEN N'Đã ghi sổ' ELSE N'Chưa ghi sổ' END AS TRANGTHAI
                                    FROM CHUNGTU CT
                                    WHERE CT.MALOAICT = 'BC'
                                    ORDER BY CT.NGAYCT DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvPhieuBaoCo.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách: " + ex.Message);
            }
        }

        private void SearchBillByMa(string maBill)
        {
            txtMaBill.Text = maBill;
            btnTimKiem_Click(null, null);
        }

        private void SetFormState(FormState state)
        {
            switch (state)
            {
                case FormState.View:
                    grpThongTin.Enabled = false;
                    btnThem.Enabled = true;
                    btnSua.Enabled = false;
                    btnXoa.Enabled = false;
                    btnLuu.Enabled = false;
                    btnGhiSo.Enabled = false;
                    btnHuy.Enabled = false;
                    btnIn.Enabled = false;
                    break;

                case FormState.Add:
                case FormState.Edit:
                    grpThongTin.Enabled = true;
                    btnThem.Enabled = false;
                    btnSua.Enabled = false;
                    btnXoa.Enabled = false;
                    btnLuu.Enabled = true;
                    btnGhiSo.Enabled = false;
                    btnHuy.Enabled = true;
                    btnIn.Enabled = false;
                    break;

                case FormState.Saved:
                    grpThongTin.Enabled = false;
                    btnThem.Enabled = true;
                    btnSua.Enabled = !isPosted;
                    btnXoa.Enabled = !isPosted;
                    btnLuu.Enabled = false;
                    btnGhiSo.Enabled = !isPosted;
                    btnHuy.Enabled = false;
                    btnIn.Enabled = true;
                    break;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ClearForm();
            GenerateNewMaPBC();
            GenerateNewMaTKCT();
            isEditMode = false;
            SetFormState(FormState.Add);
        }

        private void GenerateNewMaTKCT()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT MAX(TRY_CAST(SUBSTRING(MATKCT, 5, LEN(MATKCT)) AS BIGINT)) 
                                    FROM TAIKHOANCT 
                                    WHERE MATKCT LIKE 'TKCT%' 
                                      AND ISNUMERIC(SUBSTRING(MATKCT, 5, LEN(MATKCT))) = 1";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    object result = cmd.ExecuteScalar();
                    long nextNumber = (result != DBNull.Value && result != null) ? Convert.ToInt64(result) + 1 : 1;
                    txtMaTKCT.Text = "TKCT" + nextNumber.ToString("000");
                }
            }
            catch (Exception ex)
            {
                txtMaTKCT.Text = "TKCT" + DateTime.Now.ToString("yyyyMMddHHmmss");
            }
        }

        private void ClearForm()
        {
            txtMaPBC.Clear();
            dtpNgay.Value = DateTime.Now;
            txtKhachHang.Clear();
            txtSoTien.Clear();
            txtDienGiai.Clear();
            selectedMaBill = "";
            currentMaPBC = "";
            
            // Clear TAIKHOANCT fields
            txtMaTKCT.Clear();
            cboNhanVien.SelectedIndex = -1;
            cboMaTKC1.SelectedIndex = -1;
            cboKhachHangTKCT.SelectedIndex = 0;
            cboNhaCungCap.SelectedIndex = 0;
            cboMaTKC2.SelectedIndex = -1;
            txtTenTKCT.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaPBC))
            {
                MessageBox.Show("Vui lòng chọn phiếu báo có cần sửa!");
                return;
            }
            isEditMode = true;
            SetFormState(FormState.Edit);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaPBC))
            {
                MessageBox.Show("Vui lòng chọn phiếu báo có cần xóa!");
                return;
            }

            if (isPosted)
            {
                MessageBox.Show("Không thể xóa phiếu báo có đã ghi sổ!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        // Delete from BUTTOAN first
                        string queryBT = "DELETE FROM BUTTOAN WHERE MACT = @MaCT";
                        SqlCommand cmdBT = new SqlCommand(queryBT, conn);
                        cmdBT.Parameters.AddWithValue("@MaCT", currentMaPBC);
                        cmdBT.ExecuteNonQuery();

                        // Then delete from CHUNGTU
                        string queryCT = "DELETE FROM CHUNGTU WHERE MACT = @MaCT AND MALOAICT = 'BC'";
                        SqlCommand cmdCT = new SqlCommand(queryCT, conn);
                        cmdCT.Parameters.AddWithValue("@MaCT", currentMaPBC);
                        cmdCT.ExecuteNonQuery();
                        
                        MessageBox.Show("Xóa thành công!");
                        LoadPhieuBaoCo();
                        ClearForm();
                        SetFormState(FormState.View);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa: " + ex.Message);
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            ClearForm();
            SetFormState(FormState.View);
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaPBC))
            {
                MessageBox.Show("Vui lòng chọn phiếu báo có cần in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    // Lấy đầy đủ thông tin phiếu báo có và khách hàng
                    string query = @"SELECT CT.MACT, CT.NGAYCT, CT.DIENGIAI, CT.SOCT,
                                    BT.SOTIEN, BT.TKNO01, BT.TKCO01,
                                    COALESCE(K.TENKH, TKCT.TENTKCT, N'Khách hàng') AS TENKH,
                                    COALESCE(K.DIACHIKH, N'') AS DIACHI,
                                    COALESCE(K.SDTKH, N'') AS SDT
                                    FROM CHUNGTU CT
                                    LEFT JOIN BUTTOAN BT ON CT.MACT = BT.MACT
                                    LEFT JOIN DMBILL B ON CT.SOCT = B.MASOBILL
                                    LEFT JOIN KHACHHANG K ON B.MAKH = K.MAKH
                                    LEFT JOIN TAIKHOANCT TKCT ON BT.MATKCT = TKCT.MATKCT
                                    WHERE CT.MACT = @MaPBC AND CT.MALOAICT = 'BC'";
                    
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaPBC", currentMaPBC);
                    SqlDataReader reader = cmd.ExecuteReader();
                    
                    if (!reader.Read())
                    {
                        MessageBox.Show("Không tìm thấy phiếu báo có!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        reader.Close();
                        return;
                    }
                    
                    decimal soTien = reader["SOTIEN"] != DBNull.Value ? Convert.ToDecimal(reader["SOTIEN"]) : decimal.Parse(txtSoTien.Text.Replace(",", ""));
                    string tenKH = reader["TENKH"].ToString();
                    string diaChi = reader["DIACHI"].ToString();
                    string sdt = reader["SDT"].ToString();
                    DateTime ngayLap = reader["NGAYCT"] != DBNull.Value ? Convert.ToDateTime(reader["NGAYCT"]) : dtpNgay.Value;
                    string dienGiai = reader["DIENGIAI"] != DBNull.Value ? reader["DIENGIAI"].ToString() : txtDienGiai.Text;
                    
                    // Ghép địa chỉ với SĐT nếu có
                    if (!string.IsNullOrEmpty(sdt))
                    {
                        diaChi += (string.IsNullOrEmpty(diaChi) ? "" : " - ") + "ĐT: " + sdt;
                    }
                    
                    string tkNo = reader["TKNO01"] != DBNull.Value ? reader["TKNO01"].ToString() : (cboTKNo.SelectedValue?.ToString() ?? "112");
                    string tkCo = reader["TKCO01"] != DBNull.Value ? reader["TKCO01"].ToString() : (cboTKCo.SelectedValue?.ToString() ?? "131");
                    
                    reader.Close();
                    
                    // Lấy thông tin tài khoản ngân hàng nếu có
                    string taiKhoanNH = "";
                    try
                    {
                        if (cboTKNo.SelectedValue != null)
                        {
                            taiKhoanNH = cboTKNo.Text;
                        }
                    }
                    catch { }
                    
                    // Chuẩn bị dữ liệu để in
                    PhieuData data = new PhieuData
                    {
                        MaPhieu = currentMaPBC,
                        NgayLap = ngayLap,
                        NguoiNop = tenKH,
                        DiaChi = string.IsNullOrEmpty(diaChi) ? "Công ty TNHH AEON Việt Nam" : diaChi,
                        LyDo = dienGiai,
                        SoTien = soTien,
                        SoTienChu = PhieuInHelper.DocTienBangChu(soTien),
                        TaiKhoanNH = taiKhoanNH,
                        TKNo = tkNo,
                        TKCo = tkCo,
                        KemTheo = "01"
                    };
                    
                    // In phiếu báo có sử dụng PhieuInHelper với format BTC 200/2014
                    PhieuInHelper printHelper = new PhieuInHelper("BC", data);
                    printHelper.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in phiếu báo có: " + ex.Message + "\n\n" + ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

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
                    // Nếu không tìm được mã duy nhất, dùng timestamp
                    newMaBT = "BT" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                }

                return newMaBT;
            }
            catch
            {
                // Nếu lỗi, sinh mã mới bằng timestamp
                return "BT" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
            }
        }

        private enum FormState { View, Add, Edit, Saved }
    }
}
