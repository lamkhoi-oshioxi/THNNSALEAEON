using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    public partial class FrPhieuChi : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;
        private string currentMaPC = "";
        private string selectedMaBill = "";
        private bool isEditMode = false;
        private bool isPosted = false;
        private bool fromPhieuTraHang = false;
        private string maPTHFromTraHang = "";
        private decimal soTienFromTraHang = 0;

        private enum FormState
        {
            View,
            Add,
            Edit,
            Saved
        }

        public FrPhieuChi()
        {
            InitializeComponent();
        }

        public FrPhieuChi(string maBill)
        {
            InitializeComponent();
            selectedMaBill = maBill;
        }

        // Constructor để mở từ phiếu trả hàng với TK Nợ = 131, TK Có = 111/112
        public FrPhieuChi(string maPTH, bool fromPhieuTraHangFlag, decimal soTien)
        {
            InitializeComponent();
            fromPhieuTraHang = fromPhieuTraHangFlag;
            maPTHFromTraHang = maPTH;
            soTienFromTraHang = soTien;
        }

        private void FrPhieuChi_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadPhieuChi();
            SetFormState(FormState.View);
            
            // Kiểm tra nếu mở từ phiếu trả hàng
            if (fromPhieuTraHang)
            {
                // Tự động set TK Nợ = 131, TK Có = 1111 (mặc định), và số tiền
                try
                {
                    cboTKNo.SelectedValue = "131";
                }
                catch { }
                
                try
                {
                    cboTKCo.SelectedValue = "1111";
                }
                catch
                {
                    try
                    {
                        cboTKCo.SelectedValue = "111";
                    }
                    catch { }
                }
                
                // Đảm bảo số tiền luôn là SỐ DƯƠNG (không có dấu âm)
                if (soTienFromTraHang != 0)
                {
                    decimal soTienDuong = Math.Abs(soTienFromTraHang);
                    txtSoTien.Text = soTienDuong.ToString("N0");
                }
                
                txtNoiDung.Text = "Trả lại tiền cho khách hàng (bao gồm VAT) - Phiếu trả hàng: " + maPTHFromTraHang;
                
                // Tự động chuyển sang chế độ thêm mới
                btnThem_Click(null, null);
            }
            
            if (!string.IsNullOrEmpty(selectedMaBill))
            {
                SearchBillByMa(selectedMaBill);
                btnThem_Click(null, null);
            }
        }

        private void GenerateNewMaPC()
        {
            try
            {
                currentMaPC = ChungTuHelper.SinhMaChungTu("PC", dtpNgay.Value);
                txtMaPC.Text = currentMaPC;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sinh mã phiếu chi: " + ex.Message);
            }
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Load Tài khoản Nợ (TK chi phí, TK công nợ...) - Thêm 131 nếu chưa có
                    string queryTKNo = @"SELECT DISTINCT MATK, MATK + ' - ' + TENTK AS DISPLAY 
                                        FROM (
                                            SELECT MATKC1 AS MATK, TENTKC1 AS TENTK FROM TAIKHOANC1
                                            UNION
                                            SELECT MATKC2 AS MATK, TENTKC2 AS TENTK FROM TAIKHOANC2
                                            UNION
                                            SELECT '131' AS MATK, N'Phải thu khách hàng' AS TENTK
                                        ) AS TK
                                        ORDER BY MATK";
                    SqlDataAdapter adapterTKNo = new SqlDataAdapter(queryTKNo, conn);
                    DataTable dtTKNo = new DataTable();
                    adapterTKNo.Fill(dtTKNo);
                    cboTKNo.DataSource = dtTKNo;
                    cboTKNo.DisplayMember = "DISPLAY";
                    cboTKNo.ValueMember = "MATK";

                    // Load Tài khoản Có (TK tiền mặt, ngân hàng) - Thêm 1111, 1121 nếu chưa có
                    string queryTKCo = @"SELECT DISTINCT MATK, MATK + ' - ' + TENTK AS DISPLAY 
                                        FROM (
                                            SELECT MATKC1 AS MATK, TENTKC1 AS TENTK FROM TAIKHOANC1
                                            UNION
                                            SELECT MATKC2 AS MATK, TENTKC2 AS TENTK FROM TAIKHOANC2
                                            UNION
                                            SELECT '1111' AS MATK, N'Tiền mặt' AS TENTK
                                            UNION
                                            SELECT '1121' AS MATK, N'Tiền gửi ngân hàng' AS TENTK
                                        ) AS TK
                                        WHERE MATK IN ('111', '1111', '112', '1121')
                                        ORDER BY MATK";
                    SqlDataAdapter adapterTKCo = new SqlDataAdapter(queryTKCo, conn);
                    DataTable dtTKCo = new DataTable();
                    adapterTKCo.Fill(dtTKCo);
                    cboTKCo.DataSource = dtTKCo;
                    cboTKCo.DisplayMember = "DISPLAY";
                    cboTKCo.ValueMember = "MATK";
                    
                    // Set mặc định: TK Nợ = 131, TK Có = 1111
                    try
                    {
                        cboTKNo.SelectedValue = "131";
                    }
                    catch
                    {
                        if (cboTKNo.Items.Count > 0) cboTKNo.SelectedIndex = 0;
                    }
                    
                    try
                    {
                        cboTKCo.SelectedValue = "1111";
                    }
                    catch
                    {
                        try
                        {
                            cboTKCo.SelectedValue = "111";
                        }
                        catch
                        {
                            if (cboTKCo.Items.Count > 0) cboTKCo.SelectedIndex = 0;
                        }
                    }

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
            // Tìm bill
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
                                    ) AS FLOAT), 0) * (1 + ISNULL(B.THUESUAT, 0) / 100.0) AS TONGTHANHTOAN
                                    FROM DMBILL B
                                    LEFT JOIN KHACHHANG K ON B.MAKH = K.MAKH
                                    WHERE B.NGAYLAPBILL BETWEEN @TuNgay AND @DenNgay";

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

        private void LoadPhieuChi()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT CT.MACT AS MAPC, 
                                    CT.NGAYCT AS NGAYCHI, 
                                    CT.MACT AS SOCT,
                                    CASE 
                                        WHEN EXISTS(SELECT 1 FROM BUTTOAN BT WHERE BT.MACT = CT.MACT)
                                        THEN ISNULL((SELECT TOP 1 ABS(BT.SOTIEN) FROM BUTTOAN BT WHERE BT.MACT = CT.MACT), 0)
                                        ELSE CASE WHEN CHARINDEX('|', CT.SOCT) > 0 
                                                  THEN CAST(SUBSTRING(CT.SOCT, 1, CHARINDEX('|', CT.SOCT) - 1) AS FLOAT) 
                                                  ELSE 0 END
                                    END AS SOTIEN,
                                    CT.DIENGIAI,
                                    CASE WHEN EXISTS(SELECT 1 FROM BUTTOAN BT WHERE BT.MACT = CT.MACT) 
                                         THEN N'Đã ghi sổ' ELSE N'Chưa ghi sổ' END AS TRANGTHAI
                                    FROM CHUNGTU CT
                                    WHERE CT.MALOAICT = 'PC'
                                    ORDER BY CT.NGAYCT DESC";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvPhieuChi.DataSource = dt;

                    // Format columns
                    if (dgvPhieuChi.Columns["MAPC"] != null)
                        dgvPhieuChi.Columns["MAPC"].HeaderText = "Mã phiếu chi";
                    if (dgvPhieuChi.Columns["NGAYCHI"] != null)
                    {
                        dgvPhieuChi.Columns["NGAYCHI"].HeaderText = "Ngày chi";
                        dgvPhieuChi.Columns["NGAYCHI"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    }
                    if (dgvPhieuChi.Columns["SOCT"] != null)
                        dgvPhieuChi.Columns["SOCT"].HeaderText = "Số chứng từ";
                    if (dgvPhieuChi.Columns["SOTIEN"] != null)
                    {
                        dgvPhieuChi.Columns["SOTIEN"].HeaderText = "Số tiền";
                        dgvPhieuChi.Columns["SOTIEN"].DefaultCellStyle.Format = "N0";
                        dgvPhieuChi.Columns["SOTIEN"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                    if (dgvPhieuChi.Columns["DIENGIAI"] != null)
                        dgvPhieuChi.Columns["DIENGIAI"].HeaderText = "Diễn giải";
                    if (dgvPhieuChi.Columns["TRANGTHAI"] != null)
                        dgvPhieuChi.Columns["TRANGTHAI"].HeaderText = "Trạng thái";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách: " + ex.Message);
            }
        }

        private void SetFormState(FormState state)
        {
            switch (state)
            {
                case FormState.View:
                    grpThongTin.Enabled = false;
                    grpTaiKhoanCT.Enabled = false;
                    btnThem.Enabled = true;
                    btnLuu.Enabled = false;
                    btnSua.Enabled = true;
                    btnXoa.Enabled = true;
                    btnGhiSo.Enabled = true;
                    btnHuy.Enabled = false;
                    btnIn.Enabled = false;
                    break;
                case FormState.Add:
                case FormState.Edit:
                    grpThongTin.Enabled = true;
                    grpTaiKhoanCT.Enabled = true;
                    btnThem.Enabled = false;
                    btnLuu.Enabled = true;
                    btnSua.Enabled = false;
                    btnXoa.Enabled = false;
                    btnGhiSo.Enabled = false;
                    btnHuy.Enabled = true;
                    btnIn.Enabled = false;
                    txtSoTien.ReadOnly = false;
                    txtNoiDung.ReadOnly = false;
                    break;
                case FormState.Saved:
                    grpThongTin.Enabled = false;
                    grpTaiKhoanCT.Enabled = false;
                    btnThem.Enabled = true;
                    btnLuu.Enabled = false;
                    btnSua.Enabled = !isPosted;
                    btnXoa.Enabled = !isPosted;
                    btnGhiSo.Enabled = !isPosted;
                    btnHuy.Enabled = false;
                    btnIn.Enabled = true;
                    break;
            }
        }

        private void ClearForm()
        {
            txtMaPC.Clear();
            txtSoTien.Clear();
            txtNoiDung.Clear();
            txtKhachHang.Clear();
            dtpNgay.Value = DateTime.Now;
            selectedMaBill = "";
            currentMaPC = "";
            
            // Clear TAIKHOANCT fields
            txtMaTKCT.Clear();
            cboNhanVien.SelectedIndex = -1;
            cboMaTKC1.SelectedIndex = -1;
            cboKhachHangTKCT.SelectedIndex = 0;
            cboNhaCungCap.SelectedIndex = 0;
            cboMaTKC2.SelectedIndex = -1;
            txtTenTKCT.Clear();
            
            isPosted = false;
            isEditMode = false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ClearForm();
            GenerateNewMaPC();
            GenerateNewMaTKCT();
            
            // Set mặc định: TK Nợ = 131, TK Có = 1111
            try
            {
                cboTKNo.SelectedValue = "131";
            }
            catch { }
            
            try
            {
                cboTKCo.SelectedValue = "1111";
            }
            catch
            {
                try
                {
                    cboTKCo.SelectedValue = "111";
                }
                catch { }
            }
            
            isEditMode = false;
            SetFormState(FormState.Add);
            txtSoTien.Focus();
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

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtSoTien.Text))
            {
                MessageBox.Show("Vui lòng nhập số tiền!");
                txtSoTien.Focus();
                return;
            }

            decimal soTien;
            if (!decimal.TryParse(txtSoTien.Text.Replace(",", ""), out soTien) || soTien <= 0)
            {
                MessageBox.Show("Số tiền không hợp lệ!");
                txtSoTien.Focus();
                return;
            }

            // Giới hạn số tiền tối đa (1 triệu tỷ)
            if (soTien >= 1000000000000000m)
            {
                MessageBox.Show("Số tiền quá lớn! Vui lòng nhập số tiền nhỏ hơn 1 triệu tỷ.");
                txtSoTien.Focus();
                return;
            }

            if (cboTKNo.SelectedValue == null || cboTKCo.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản!");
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
                        // Lấy thông tin VAT và số lượng từ bill nếu có
                        decimal tongTruocVAT = 0;
                        decimal tienVAT = 0;
                        decimal vatPercent = 0;
                        decimal tongSoLuong = 0;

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
                        string queryChungTu;
                        if (isEditMode)
                        {
                            queryChungTu = @"UPDATE CHUNGTU 
                                           SET NGAYCT = @NgayCT, SOCT = @SoCT, DIENGIAI = @DienGiai
                                           WHERE MACT = @MaCT AND MALOAICT = 'PC'";
                        }
                        else
                        {
                            queryChungTu = @"INSERT INTO CHUNGTU (MACT, MALOAICT, NGAYCT, SOCT, DIENGIAI)
                                           VALUES (@MaCT, 'PC', @NgayCT, @SoCT, @DienGiai)";
                        }

                        SqlCommand cmdChungTu = new SqlCommand(queryChungTu, conn, trans);
                        cmdChungTu.Parameters.AddWithValue("@MaCT", currentMaPC);
                        cmdChungTu.Parameters.AddWithValue("@NgayCT", dtpNgay.Value);
                        cmdChungTu.Parameters.AddWithValue("@SoCT", string.IsNullOrEmpty(selectedMaBill) ? currentMaPC : selectedMaBill);
                        cmdChungTu.Parameters.AddWithValue("@DienGiai", txtNoiDung.Text.Trim());
                        cmdChungTu.ExecuteNonQuery();

                        // 2. Xóa BUTTOAN cũ nếu đang sửa
                        if (isEditMode)
                        {
                            string queryDeleteBT = "DELETE FROM BUTTOAN WHERE MACT = @MaCT";
                            SqlCommand cmdDeleteBT = new SqlCommand(queryDeleteBT, conn, trans);
                            cmdDeleteBT.Parameters.AddWithValue("@MaCT", currentMaPC);
                            cmdDeleteBT.ExecuteNonQuery();
                        }

                        // 3. Tạo BUTTOAN: Nợ TK Nợ / Có TK Có
                        string tkNo = ((DataRowView)cboTKNo.SelectedItem)["MATK"].ToString();
                        string tkCo = ((DataRowView)cboTKCo.SelectedItem)["MATK"].ToString();

                        // Nếu có bill và có VAT, tạo 2 BUTTOAN (tổng trước VAT và VAT)
                        if (!string.IsNullOrEmpty(selectedMaBill) && tongTruocVAT > 0)
                        {
                            // BUTTOAN 1: Tổng trước VAT
                            string maBT1 = GenerateNewMaBT(conn, trans);
                            string queryBT1 = @"INSERT INTO BUTTOAN (MABT, MACT, MATKCT, NOIDUNG, TKNO01, TKCO01, SOLUONG, SOTIEN)
                                                VALUES (@MaBT, @MaCT, @MaTKCT, @NoiDung, @TKNo, @TKCo, @SoLuong, @SoTien)";
                            SqlCommand cmdBT1 = new SqlCommand(queryBT1, conn, trans);
                            cmdBT1.Parameters.AddWithValue("@MaBT", maBT1);
                            cmdBT1.Parameters.AddWithValue("@MaCT", currentMaPC);
                            cmdBT1.Parameters.AddWithValue("@MaTKCT", maTKCT);
                            cmdBT1.Parameters.AddWithValue("@NoiDung", txtNoiDung.Text.Trim() + " - Tổng trước VAT");
                            cmdBT1.Parameters.AddWithValue("@TKNo", tkNo);
                            cmdBT1.Parameters.AddWithValue("@TKCo", tkCo);
                            cmdBT1.Parameters.AddWithValue("@SoLuong", tongSoLuong);
                            cmdBT1.Parameters.AddWithValue("@SoTien", tongTruocVAT);
                            cmdBT1.ExecuteNonQuery();

                            // BUTTOAN 2: VAT (nếu có)
                            if (tienVAT > 0)
                            {
                                string maBT2 = GenerateNewMaBT(conn, trans);
                                string queryBT2 = @"INSERT INTO BUTTOAN (MABT, MACT, MATKCT, NOIDUNG, TKNO01, TKCO01, SOLUONG, SOTIEN)
                                                    VALUES (@MaBT, @MaCT, @MaTKCT, @NoiDung, @TKNo, @TKCo, @SoLuong, @SoTien)";
                                SqlCommand cmdBT2 = new SqlCommand(queryBT2, conn, trans);
                                cmdBT2.Parameters.AddWithValue("@MaBT", maBT2);
                                cmdBT2.Parameters.AddWithValue("@MaCT", currentMaPC);
                                cmdBT2.Parameters.AddWithValue("@MaTKCT", maTKCT);
                                cmdBT2.Parameters.AddWithValue("@NoiDung", txtNoiDung.Text.Trim() + " - VAT");
                                cmdBT2.Parameters.AddWithValue("@TKNo", tkNo);
                                cmdBT2.Parameters.AddWithValue("@TKCo", "33311"); // 33311 - VAT đầu vào
                                cmdBT2.Parameters.AddWithValue("@SoLuong", tongSoLuong);
                                cmdBT2.Parameters.AddWithValue("@SoTien", tienVAT);
                                cmdBT2.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // Không có bill: Tạo BUTTOAN đơn giản với số tiền từ txtSoTien (Nợ 131 / Có 1111)
                            string maBT = GenerateNewMaBT(conn, trans);
                            string queryBT = @"INSERT INTO BUTTOAN (MABT, MACT, MATKCT, NOIDUNG, TKNO01, TKCO01, SOLUONG, SOTIEN)
                                               VALUES (@MaBT, @MaCT, @MaTKCT, @NoiDung, @TKNo, @TKCo, @SoLuong, @SoTien)";
                            SqlCommand cmdBT = new SqlCommand(queryBT, conn, trans);
                            cmdBT.Parameters.AddWithValue("@MaBT", maBT);
                            cmdBT.Parameters.AddWithValue("@MaCT", currentMaPC);
                            cmdBT.Parameters.AddWithValue("@MaTKCT", maTKCT);
                            cmdBT.Parameters.AddWithValue("@NoiDung", txtNoiDung.Text.Trim());
                            cmdBT.Parameters.AddWithValue("@TKNo", tkNo); // Mặc định: 131 - Phải thu khách hàng
                            cmdBT.Parameters.AddWithValue("@TKCo", tkCo); // Mặc định: 1111 - Tiền mặt
                            cmdBT.Parameters.AddWithValue("@SoLuong", 0); // Không có số lượng cho phiếu chi thông thường
                            cmdBT.Parameters.AddWithValue("@SoTien", soTien); // Số tiền từ txtSoTien
                            cmdBT.ExecuteNonQuery();
                        }

                        trans.Commit();
                        MessageBox.Show(isEditMode ? "Cập nhật phiếu chi thành công!" : "Lưu phiếu chi thành công!");
                        isEditMode = false;
                        SetFormState(FormState.Saved);
                        LoadPhieuChi();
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

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaPC))
            {
                MessageBox.Show("Vui lòng chọn phiếu chi cần sửa!");
                return;
            }

            if (isPosted)
            {
                MessageBox.Show("Không thể sửa phiếu đã ghi sổ!");
                return;
            }

            isEditMode = true;
            SetFormState(FormState.Edit);
            txtSoTien.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaPC))
            {
                MessageBox.Show("Vui lòng chọn phiếu chi cần xóa!");
                return;
            }

            if (isPosted)
            {
                MessageBox.Show("Không thể xóa phiếu đã ghi sổ!");
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa phiếu chi này?", 
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        // Delete from BUTTOAN first
                        string queryBT = "DELETE FROM BUTTOAN WHERE MACT = @MaCT";
                        SqlCommand cmdBT = new SqlCommand(queryBT, conn);
                        cmdBT.Parameters.AddWithValue("@MaCT", currentMaPC);
                        cmdBT.ExecuteNonQuery();

                        // Then delete from CHUNGTU
                        string query = "DELETE FROM CHUNGTU WHERE MACT = @MaCT AND MALOAICT = 'PC'";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@MaCT", currentMaPC);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Xóa phiếu chi thành công!");
                        ClearForm();
                        LoadPhieuChi();
                        SetFormState(FormState.View);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa: " + ex.Message);
                }
            }
        }

        private void btnGhiSo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaPC))
            {
                MessageBox.Show("Vui lòng chọn phiếu chi cần ghi sổ!");
                return;
            }

            if (isPosted)
            {
                MessageBox.Show("Phiếu này đã được ghi sổ!");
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
                        decimal soTien = decimal.Parse(txtSoTien.Text.Replace(",", ""));
                        string tkNo = cboTKNo.SelectedValue?.ToString() ?? "";
                        string tkCo = cboTKCo.SelectedValue?.ToString() ?? "";
                        string maTKCT = txtMaTKCT.Text.Trim();

                        // Kiểm tra xem phiếu chi có liên kết với bill không (qua SOCT)
                        decimal vatPercent = 0;
                        string maBillFromCT = "";
                        decimal tongSoLuong = 0;
                        
                        // Lấy SOCT từ CHUNGTU để kiểm tra có bill không
                        string queryGetSOCT = "SELECT SOCT FROM CHUNGTU WHERE MACT = @MaCT AND MALOAICT = 'PC'";
                        SqlCommand cmdGetSOCT = new SqlCommand(queryGetSOCT, conn, trans);
                        cmdGetSOCT.Parameters.AddWithValue("@MaCT", currentMaPC);
                        object resultSOCT = cmdGetSOCT.ExecuteScalar();
                        
                        if (resultSOCT != null && resultSOCT != DBNull.Value)
                        {
                            string soCT = resultSOCT.ToString();
                            // Nếu SOCT chứa mã bill (format: BH...)
                            if (soCT.StartsWith("BH"))
                            {
                                maBillFromCT = soCT;
                                
                                // Lấy THUESUAT từ DMBILL
                                string queryThueSuat = "SELECT ISNULL(THUESUAT, 0) AS THUESUAT FROM DMBILL WHERE MASOBILL = @MaBill";
                                SqlCommand cmdThueSuat = new SqlCommand(queryThueSuat, conn, trans);
                                cmdThueSuat.Parameters.AddWithValue("@MaBill", maBillFromCT);
                                object resultThueSuat = cmdThueSuat.ExecuteScalar();
                                if (resultThueSuat != null && resultThueSuat != DBNull.Value)
                                {
                                    vatPercent = Convert.ToDecimal(resultThueSuat);
                                }

                                // Tính tổng số lượng từ CHITIETBILL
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
                        }

                        // Kiểm tra xem đã có BUTTOAN chưa (nếu đã lưu rồi thì không tạo lại)
                        string queryCheckBT = "SELECT COUNT(*) FROM BUTTOAN WHERE MACT = @MaCT";
                        SqlCommand cmdCheckBT = new SqlCommand(queryCheckBT, conn, trans);
                        cmdCheckBT.Parameters.AddWithValue("@MaCT", currentMaPC);
                        int countBT = (int)cmdCheckBT.ExecuteScalar();

                        // Nếu chưa có BUTTOAN, tạo mới (trường hợp phiếu chi chưa được lưu với BUTTOAN)
                        if (countBT == 0)
                        {
                            // Tạo bút toán: Nợ TK Nợ / Có TK Có
                            string maButToan = GenerateNewMaBT(conn, trans);
                            string queryButToan = @"INSERT INTO BUTTOAN 
                                (MABT, MACT, MATKCT, NOIDUNG, TKNO01, TKCO01, SOTIEN, SOLUONG)
                                VALUES (@MaBT, @MaCT, @MATKCT, @NoiDung, @TKNo, @TKCo, @SoTien, @SoLuong)";

                            SqlCommand cmdButToan = new SqlCommand(queryButToan, conn, trans);
                            cmdButToan.Parameters.AddWithValue("@MaBT", maButToan);
                            cmdButToan.Parameters.AddWithValue("@MaCT", currentMaPC);
                            cmdButToan.Parameters.AddWithValue("@MATKCT", maTKCT);
                            cmdButToan.Parameters.AddWithValue("@NoiDung", txtNoiDung.Text);
                            cmdButToan.Parameters.AddWithValue("@TKNo", tkNo);
                            cmdButToan.Parameters.AddWithValue("@TKCo", tkCo);
                            cmdButToan.Parameters.AddWithValue("@SoTien", soTien);
                            cmdButToan.Parameters.AddWithValue("@SoLuong", tongSoLuong);
                            cmdButToan.ExecuteNonQuery();
                        }

                        // Nếu có VAT, tạo thêm bút toán VAT
                        if (vatPercent > 0 && !string.IsNullOrEmpty(maBillFromCT))
                        {
                            // Tính VAT từ bill
                            string queryTongTruocVAT = @"SELECT ISNULL(SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) * ISNULL(S.DONGIABAN, 0) * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0)), 0) AS TONGTIEN
                                                        FROM CHITIETBILL C
                                                        LEFT JOIN SANPHAM S ON C.MASP = S.MASP
                                                        LEFT JOIN GIAMGIA G ON C.MAGG = G.MAGG
                                                        WHERE C.MASOBILL = @MaBill";
                            SqlCommand cmdTong = new SqlCommand(queryTongTruocVAT, conn, trans);
                            cmdTong.Parameters.AddWithValue("@MaBill", maBillFromCT);
                            object resultTong = cmdTong.ExecuteScalar();
                            decimal tongTruocVAT = 0;
                            if (resultTong != null && resultTong != DBNull.Value)
                            {
                                tongTruocVAT = Convert.ToDecimal(resultTong);
                            }
                            decimal tienVAT = tongTruocVAT * vatPercent / 100;

                            if (tienVAT > 0)
                            {
                                string maBT2 = GenerateNewMaBT(conn, trans);
                                string queryBT2 = @"INSERT INTO BUTTOAN (MABT, MACT, MATKCT, NOIDUNG, TKNO01, TKCO01, SOLUONG, SOTIEN)
                                                    VALUES (@MaBT, @MaCT, @MaTKCT, @NoiDung, @TKNo, @TKCo, @SoLuong, @SoTien)";
                                SqlCommand cmdBT2 = new SqlCommand(queryBT2, conn, trans);
                                cmdBT2.Parameters.AddWithValue("@MaBT", maBT2);
                                cmdBT2.Parameters.AddWithValue("@MaCT", currentMaPC);
                                cmdBT2.Parameters.AddWithValue("@MaTKCT", maTKCT);
                                cmdBT2.Parameters.AddWithValue("@NoiDung", txtNoiDung.Text.Trim() + " - VAT");
                                cmdBT2.Parameters.AddWithValue("@TKNo", tkNo);
                                cmdBT2.Parameters.AddWithValue("@TKCo", "33311"); // 33311 - VAT đầu vào
                                cmdBT2.Parameters.AddWithValue("@SoLuong", tongSoLuong);
                                cmdBT2.Parameters.AddWithValue("@SoTien", tienVAT);
                                cmdBT2.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                        string vatInfo = vatPercent > 0 ? $"\nVAT: {vatPercent}%" : "";
                        MessageBox.Show($"Ghi sổ thành công!\nPhiếu chi: {currentMaPC}\nSố tiền: {soTien:N0} VNĐ\nNợ TK {tkNo} / Có TK {tkCo}{vatInfo}", 
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        isPosted = true;
                        SetFormState(FormState.Saved);
                        LoadPhieuChi();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        throw new Exception("Lỗi ghi sổ: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnHuy_Click(object sender, EventArgs e)
        {
            ClearForm();
            SetFormState(FormState.View);
            LoadPhieuChi();
        }

        private void dgvBills_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && grpThongTin.Enabled)
            {
                DataGridViewRow row = dgvBills.Rows[e.RowIndex];
                selectedMaBill = row.Cells["MABILL"].Value.ToString();
                
                txtKhachHang.Text = row.Cells["TENKH"].Value?.ToString();
                txtSoTien.Text = Convert.ToDecimal(row.Cells["TONGTHANHTOAN"].Value).ToString("N0");
                txtNoiDung.Text = "Chi tiền - Bill: " + selectedMaBill;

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

        private void dgvPhieuChi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    currentMaPC = dgvPhieuChi.Rows[e.RowIndex].Cells["MAPC"].Value.ToString();
                    string trangThai = dgvPhieuChi.Rows[e.RowIndex].Cells["TRANGTHAI"].Value.ToString();
                    isPosted = (trangThai == "Đã ghi sổ");

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = @"SELECT CT.MACT, CT.NGAYCT, CT.DIENGIAI, CT.SOCT,
                                       ISNULL(SUM(BT.SOTIEN), 0) AS SOTIEN
                                       FROM CHUNGTU CT
                                       LEFT JOIN BUTTOAN BT ON CT.MACT = BT.MACT
                                       WHERE CT.MACT = @MaCT AND CT.MALOAICT = 'PC'
                                       GROUP BY CT.MACT, CT.NGAYCT, CT.DIENGIAI, CT.SOCT";
                        
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@MaCT", currentMaPC);
                        
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtMaPC.Text = reader["MACT"].ToString();
                                dtpNgay.Value = Convert.ToDateTime(reader["NGAYCT"]);
                                txtNoiDung.Text = reader["DIENGIAI"].ToString();
                                txtSoTien.Text = Convert.ToDecimal(reader["SOTIEN"]).ToString("N0");
                                
                                // Extract bill from SOCT if available
                                if (reader["SOCT"] != DBNull.Value)
                                {
                                    string soCT = reader["SOCT"].ToString();
                                    if (soCT.StartsWith("BH"))
                                    {
                                        selectedMaBill = soCT;
                                    }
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
                        cmdTKCT.Parameters.AddWithValue("@MaCT", currentMaPC);
                        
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

                        // Load TK từ BUTTOAN
                        string queryBT = "SELECT TOP 1 TKNO01, TKCO01 FROM BUTTOAN WHERE MACT = @MaCT";
                        SqlCommand cmdBT = new SqlCommand(queryBT, conn);
                        cmdBT.Parameters.AddWithValue("@MaCT", currentMaPC);
                        SqlDataReader readerBT = cmdBT.ExecuteReader();
                        if (readerBT.Read())
                        {
                            if (readerBT["TKNO01"] != DBNull.Value)
                                SetComboBoxValue(cboTKNo, readerBT["TKNO01"].ToString());
                            if (readerBT["TKCO01"] != DBNull.Value)
                                SetComboBoxValue(cboTKCo, readerBT["TKCO01"].ToString());
                        }
                        readerBT.Close();
                    }

                    SetFormState(FormState.Saved);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải thông tin: " + ex.Message);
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

        private void SearchBillByMa(string maBill)
        {
            txtMaBill.Text = maBill;
            btnTimKiem_Click(null, null);
        }

        private void txtSoTien_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép nhập số và phím điều khiển
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtSoTien_Leave(object sender, EventArgs e)
        {
            // Format số tiền khi rời khỏi textbox
            if (!string.IsNullOrWhiteSpace(txtSoTien.Text))
            {
                decimal soTien;
                if (decimal.TryParse(txtSoTien.Text.Replace(",", ""), out soTien))
                {
                    txtSoTien.Text = soTien.ToString("N0");
                }
            }
        }

        private void txtSoTien_Enter(object sender, EventArgs e)
        {
            // Bỏ format khi focus vào textbox
            if (!string.IsNullOrWhiteSpace(txtSoTien.Text))
            {
                txtSoTien.Text = txtSoTien.Text.Replace(",", "");
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaPC))
            {
                MessageBox.Show("Vui lòng chọn phiếu chi cần in!");
                return;
            }

            try
            {
                // Validate và parse số tiền
                if (string.IsNullOrWhiteSpace(txtSoTien.Text))
                {
                    MessageBox.Show("Vui lòng nhập số tiền!");
                    return;
                }

                decimal soTien;
                if (!decimal.TryParse(txtSoTien.Text.Replace(",", "").Replace(".", ""), out soTien))
                {
                    MessageBox.Show("Số tiền không hợp lệ!");
                    return;
                }

                // Giới hạn số tiền khi in (1 triệu tỷ)
                if (soTien >= 1000000000000000m)
                {
                    MessageBox.Show("Số tiền quá lớn! Không thể in phiếu với số tiền trên 1 triệu tỷ.");
                    return;
                }

                // Lấy tên tài khoản an toàn
                string tkNoText = cboTKNo.Text;
                string tkCoText = cboTKCo.Text;
                
                // Nếu text có dấu '-' thì lấy phần sau dấu '-', không thì lấy toàn bộ
                string tenTKNo = tkNoText.Contains("-") && tkNoText.Split('-').Length > 1 
                    ? tkNoText.Split('-')[1].Trim() 
                    : tkNoText;
                    
                string tenTKCo = tkCoText.Contains("-") && tkCoText.Split('-').Length > 1 
                    ? tkCoText.Split('-')[1].Trim() 
                    : tkCoText;
                
                PhieuData data = new PhieuData
                {
                    MaPhieu = currentMaPC,
                    NgayLap = dtpNgay.Value,
                    NguoiNhan = cboNhanVien.Text,
                    DiaChi = "Công ty TNHH AEON Việt Nam",
                    LyDo = txtNoiDung.Text,
                    SoTien = soTien,
                    SoTienChu = PhieuInHelper.DocTienBangChu(soTien),
                    KemTheo = "01",
                    TKNo = cboTKNo.SelectedValue.ToString() + " - " + tenTKNo,
                    TKCo = cboTKCo.SelectedValue.ToString() + " - " + tenTKCo
                };

                PhieuInHelper printHelper = new PhieuInHelper("PC", data);
                printHelper.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in phiếu: " + ex.Message + "\n\nChi tiết: " + ex.ToString());
            }
        }
    }
}
