using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    public partial class FrPhieuThu : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;
        private string currentMaPT = "";
        private string selectedMaBill = "";
        private bool isPosted = false;

        public FrPhieuThu()
        {
            InitializeComponent();
        }

        public FrPhieuThu(string maBill)
        {
            InitializeComponent();
            selectedMaBill = maBill;
        }

        private void FrPhieuThu_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadPhieuThu();
            SetFormState(FormState.View);
            dtpNgayPT.Value = DateTime.Now;
            dtpTuNgay.Value = DateTime.Now.AddMonths(-1);
            dtpDenNgay.Value = DateTime.Now;

            if (!string.IsNullOrEmpty(selectedMaBill))
            {
                SearchBillByMa(selectedMaBill);
                btnThem_Click(null, null);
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
                    // Mặc định chọn 1111 (Tiền mặt) - Đề xuất cho thanh toán tiền mặt
                    try
                    {
                        cboTKNo.SelectedValue = "1111";
                    }
                    catch
                    {
                        // Nếu không có 1111, thử chọn 111
                        try
                        {
                            cboTKNo.SelectedValue = "111";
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

                    // Load phương thức thanh toán
                    cboPTThanhToan.Items.Clear();
                    cboPTThanhToan.Items.Add("Tiền mặt");
                    cboPTThanhToan.SelectedIndex = 0;

                    // Cấu hình định dạng mặc định (dấu chấm)
                    if (dgvBills.Columns.Count > 0)
                    {
                        if (dgvBills.Columns.Contains("TONGTRUOCVAT")) dgvBills.Columns["TONGTRUOCVAT"].DefaultCellStyle.Format = "N0";
                        if (dgvBills.Columns.Contains("TIENVAT")) dgvBills.Columns["TIENVAT"].DefaultCellStyle.Format = "N0";
                        if (dgvBills.Columns.Contains("TONGTHANHTOAN")) dgvBills.Columns["TONGTHANHTOAN"].DefaultCellStyle.Format = "N0";
                    }
                    if (dgvPhieuThu.Columns.Count > 0)
                    {
                        if (dgvPhieuThu.Columns.Contains("TONGTRUOCVAT")) dgvPhieuThu.Columns["TONGTRUOCVAT"].DefaultCellStyle.Format = "N0";
                        if (dgvPhieuThu.Columns.Contains("TIENVAT")) dgvPhieuThu.Columns["TIENVAT"].DefaultCellStyle.Format = "N0";
                        if (dgvPhieuThu.Columns.Contains("TONGTHANHTOAN")) dgvPhieuThu.Columns["TONGTHANHTOAN"].DefaultCellStyle.Format = "N0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPhieuThu()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Danh sách Phiếu Thu hiển thị đầy đủ: Trước VAT, VAT, Tổng thanh toán
                    string query = @"SELECT
                                    CT.MACT AS MAPT,
                                    CT.NGAYCT AS NGAYPT,
                                    COALESCE(K.TENKH, N'Không xác định') AS TENKH,
                                    -- Tổng trước VAT (không gồm VAT)
                                    ISNULL((SELECT SUM(SOTIEN) FROM BUTTOAN BT1
                                           WHERE BT1.MACT = CT.MACT AND ISNULL(BT1.TKCO01, '') <> '33311'), 0) AS TONGTRUOCVAT,
                                    -- Tiền VAT (TK Có 33311)
                                    ISNULL((SELECT SUM(SOTIEN) FROM BUTTOAN BT2
                                           WHERE BT2.MACT = CT.MACT AND ISNULL(BT2.TKCO01, '') = '33311'), 0) AS TIENVAT,
                                    -- Tổng thanh toán (tổng tất cả bút toán)
                                    ISNULL((SELECT SUM(SOTIEN) FROM BUTTOAN BT3 WHERE BT3.MACT = CT.MACT), 0) AS TONGTHANHTOAN,
                                    CT.DIENGIAI,
                                    CASE WHEN ISNULL(B.KHOASO, 0) = 1 THEN N'Đã ghi sổ' ELSE N'Chưa ghi sổ' END AS TRANGTHAI
                                    FROM CHUNGTU CT
                                    LEFT JOIN DMBILL B ON CT.SOCT = B.MASOBILL
                                    LEFT JOIN KHACHHANG K ON B.MAKH = K.MAKH
                                    WHERE CT.MALOAICT = 'PT'
                                    ORDER BY CT.NGAYCT DESC, CT.MACT DESC";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvPhieuThu.DataSource = dt;

                    if (dgvPhieuThu.Columns.Contains("MAPT")) dgvPhieuThu.Columns["MAPT"].HeaderText = "Mã PT";
                    if (dgvPhieuThu.Columns.Contains("NGAYPT")) dgvPhieuThu.Columns["NGAYPT"].HeaderText = "Ngày";
                    if (dgvPhieuThu.Columns.Contains("TENKH")) dgvPhieuThu.Columns["TENKH"].HeaderText = "Khách hàng";
                    if (dgvPhieuThu.Columns.Contains("TONGTRUOCVAT")) { dgvPhieuThu.Columns["TONGTRUOCVAT"].HeaderText = "Trước VAT"; dgvPhieuThu.Columns["TONGTRUOCVAT"].DefaultCellStyle.Format = "N0"; }
                    if (dgvPhieuThu.Columns.Contains("TIENVAT")) { dgvPhieuThu.Columns["TIENVAT"].HeaderText = "Tiền VAT"; dgvPhieuThu.Columns["TIENVAT"].DefaultCellStyle.Format = "N0"; }
                    if (dgvPhieuThu.Columns.Contains("TONGTHANHTOAN")) { dgvPhieuThu.Columns["TONGTHANHTOAN"].HeaderText = "Tổng thanh toán"; dgvPhieuThu.Columns["TONGTHANHTOAN"].DefaultCellStyle.Format = "N0"; }
                    if (dgvPhieuThu.Columns.Contains("DIENGIAI")) dgvPhieuThu.Columns["DIENGIAI"].HeaderText = "Diễn giải";
                    if (dgvPhieuThu.Columns.Contains("TRANGTHAI")) dgvPhieuThu.Columns["TRANGTHAI"].HeaderText = "Trạng thái";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách phiếu thu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT B.MASOBILL, B.NGAYLAPBILL, K.TENKH, K.SDTKH,
                                    -- Tổng trước VAT
                                    ISNULL(CAST((
                                        SELECT SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) * ISNULL(S.DONGIABAN, 0) * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0))
                                        FROM CHITIETBILL C
                                        LEFT JOIN SANPHAM S ON C.MASP = S.MASP
                                        LEFT JOIN GIAMGIA G ON C.MAGG = G.MAGG
                                        WHERE C.MASOBILL = B.MASOBILL
                                    ) AS FLOAT), 0) AS TONGTRUOCVAT,
                                    -- Tiền VAT
                                    ISNULL(CAST((
                                        SELECT SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) * ISNULL(S.DONGIABAN, 0) * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0))
                                        FROM CHITIETBILL C
                                        LEFT JOIN SANPHAM S ON C.MASP = S.MASP
                                        LEFT JOIN GIAMGIA G ON C.MAGG = G.MAGG
                                        WHERE C.MASOBILL = B.MASOBILL
                                    ) AS FLOAT), 0) * ISNULL(B.THUESUAT, 0) / 100.0 AS TIENVAT,
                                    -- Tổng thanh toán
                                    ISNULL(CAST((
                                        SELECT SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) * ISNULL(S.DONGIABAN, 0) * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0))
                                        FROM CHITIETBILL C
                                        LEFT JOIN SANPHAM S ON C.MASP = S.MASP
                                        LEFT JOIN GIAMGIA G ON C.MAGG = G.MAGG
                                        WHERE C.MASOBILL = B.MASOBILL
                                    ) AS FLOAT), 0) * (1 + ISNULL(B.THUESUAT, 0) / 100.0) AS TONGTHANHTOAN,
                                    CASE WHEN B.KHOASO = 1 THEN N'Đã ghi sổ' ELSE N'Chưa ghi sổ' END AS TRANGTHAI
                                    FROM DMBILL B
                                    LEFT JOIN KHACHHANG K ON B.MAKH = K.MAKH
                                    WHERE B.NGAYLAPBILL BETWEEN @TuNgay AND @DenNgay";

                    if (!string.IsNullOrWhiteSpace(txtMaBill.Text))
                    {
                        query += " AND B.MASOBILL LIKE @MaBill";
                    }
                    if (!string.IsNullOrWhiteSpace(txtSDT.Text))
                    {
                        query += " AND K.SDTKH LIKE @SDT";
                    }

                    query += " ORDER BY B.NGAYLAPBILL DESC, B.MASOBILL DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                    cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1));

                    if (!string.IsNullOrWhiteSpace(txtMaBill.Text))
                    {
                        cmd.Parameters.AddWithValue("@MaBill", "%" + txtMaBill.Text.Trim() + "%");
                    }
                    if (!string.IsNullOrWhiteSpace(txtSDT.Text))
                    {
                        cmd.Parameters.AddWithValue("@SDT", "%" + txtSDT.Text.Trim() + "%");
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvBills.DataSource = dt;

                    dgvBills.Columns["MASOBILL"].HeaderText = "Mã Bill";
                    dgvBills.Columns["NGAYLAPBILL"].HeaderText = "Ngày";
                    dgvBills.Columns["TENKH"].HeaderText = "Khách hàng";
                    dgvBills.Columns["SDTKH"].HeaderText = "SĐT";
                    if (dgvBills.Columns.Contains("TONGTRUOCVAT")) { dgvBills.Columns["TONGTRUOCVAT"].HeaderText = "Trước VAT"; dgvBills.Columns["TONGTRUOCVAT"].DefaultCellStyle.Format = "N0"; }
                    if (dgvBills.Columns.Contains("TIENVAT")) { dgvBills.Columns["TIENVAT"].HeaderText = "Tiền VAT"; dgvBills.Columns["TIENVAT"].DefaultCellStyle.Format = "N0"; }
                    dgvBills.Columns["TONGTHANHTOAN"].HeaderText = "Tổng thanh toán";
                    dgvBills.Columns["TONGTHANHTOAN"].DefaultCellStyle.Format = "N0";
                    dgvBills.Columns["TRANGTHAI"].HeaderText = "Trạng thái";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SearchBillByMa(string maBill)
        {
            txtMaBill.Text = maBill;
            btnTimKiem_Click(null, null);
        }

        private void dgvBills_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && grpThongTin.Enabled)
            {
                DataGridViewRow row = dgvBills.Rows[e.RowIndex];
                selectedMaBill = row.Cells["MASOBILL"].Value.ToString();

                // Fill thông tin vào form
                txtKhachHang.Text = row.Cells["TENKH"].Value?.ToString();
                // Ưu tiên lấy Tổng thanh toán (đã gồm VAT). Fallback: tính từ Trước VAT + VAT nếu cần
                decimal tongThanhToan = 0;
                if (dgvBills.Columns["TONGTHANHTOAN"] != null && row.Cells["TONGTHANHTOAN"].Value != null && row.Cells["TONGTHANHTOAN"].Value != DBNull.Value)
                {
                    decimal.TryParse(row.Cells["TONGTHANHTOAN"].Value.ToString(), out tongThanhToan);
                }
                else
                {
                    decimal truocVAT = 0, tienVAT = 0;
                    if (dgvBills.Columns["TONGTRUOCVAT"] != null && row.Cells["TONGTRUOCVAT"].Value != null) decimal.TryParse(row.Cells["TONGTRUOCVAT"].Value.ToString(), out truocVAT);
                    if (dgvBills.Columns["TIENVAT"] != null && row.Cells["TIENVAT"].Value != null) decimal.TryParse(row.Cells["TIENVAT"].Value.ToString(), out tienVAT);
                    tongThanhToan = truocVAT + tienVAT;
                }
                txtSoTien.Text = tongThanhToan.ToString("N0");
                txtDienGiai.Text = "Thu tiền bán hàng - Bill: " + selectedMaBill;
            }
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
            GenerateNewMaPT();
            SetFormState(FormState.Add);
        }

        private void GenerateNewMaPT()
        {
            try
            {
                // Sử dụng ChungTuHelper để sinh mã Phiếu Thu tự động
                // Format: PT + DDMMYY + 3 số tăng dần (VD: PT211124001)
                currentMaPT = ChungTuHelper.SinhMaChungTu("PT", dtpNgayPT.Value);
                txtMaPT.Text = currentMaPT;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo mã phiếu thu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtMaPT.Clear();
            dtpNgayPT.Value = DateTime.Now;
            txtKhachHang.Clear();
            txtSoTien.Clear();
            txtDienGiai.Clear();
            selectedMaBill = "";
            currentMaPT = "";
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

                        // Lấy MATKCT mặc định (bỏ phần kiểm tra TAIKHOANCT)
                        string maTKCT = "TKCT000"; // Giá trị mặc định
                        string queryDefaultTKCT = "SELECT TOP 1 MATKCT FROM TAIKHOANCT ORDER BY MATKCT";
                        SqlCommand cmdDefault = new SqlCommand(queryDefaultTKCT, conn, trans);
                        object defaultTKCT = cmdDefault.ExecuteScalar();
                        if (defaultTKCT != null)
                        {
                            maTKCT = defaultTKCT.ToString();
                        }

                        // 1. Tạo CHUNGTU
                        string queryCT = @"INSERT INTO CHUNGTU (MACT, MALOAICT, SOCT, NGAYCT, DIENGIAI)
                                        VALUES (@MaCT, 'PT', @SoCT, @NgayCT, @DienGiai)";
                        SqlCommand cmdCT = new SqlCommand(queryCT, conn, trans);
                        cmdCT.Parameters.AddWithValue("@MaCT", currentMaPT);
                        cmdCT.Parameters.AddWithValue("@SoCT", selectedMaBill ?? currentMaPT);
                        cmdCT.Parameters.AddWithValue("@NgayCT", dtpNgayPT.Value);
                        cmdCT.Parameters.AddWithValue("@DienGiai", txtDienGiai.Text.Trim());
                        cmdCT.ExecuteNonQuery();

                        // 2. Tạo BUTTOAN chính: Nợ 111 (Tiền mặt) / Có 131 (Phải thu khách hàng) - Tổng trước VAT
                        string tkNo = ((DataRowView)cboTKNo.SelectedItem)["MATK"].ToString();
                        string tkCo = ((DataRowView)cboTKCo.SelectedItem)["MATK"].ToString();

                        string maBT1 = GenerateNewMaBT(conn, trans);
                        string queryBT1 = @"INSERT INTO BUTTOAN (MABT, MACT, MATKCT, NOIDUNG, TKNO01, TKCO01, SOLUONG, SOTIEN)
                                            VALUES (@MaBT, @MaCT, @MaTKCT, @NoiDung, @TKNo, @TKCo, @SoLuong, @SoTien)";
                        SqlCommand cmdBT1 = new SqlCommand(queryBT1, conn, trans);
                        cmdBT1.Parameters.AddWithValue("@MaBT", maBT1);
                        cmdBT1.Parameters.AddWithValue("@MaCT", currentMaPT);
                        cmdBT1.Parameters.AddWithValue("@MaTKCT", maTKCT);
                        cmdBT1.Parameters.AddWithValue("@NoiDung", txtDienGiai.Text.Trim() + " - Tổng trước VAT");
                        cmdBT1.Parameters.AddWithValue("@TKNo", tkNo); // 111 - Tiền mặt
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
                            cmdBT2.Parameters.AddWithValue("@MaCT", currentMaPT);
                            cmdBT2.Parameters.AddWithValue("@MaTKCT", maTKCT);
                            cmdBT2.Parameters.AddWithValue("@NoiDung", txtDienGiai.Text.Trim() + " - VAT");
                            cmdBT2.Parameters.AddWithValue("@TKNo", "131"); // 131 - Phải thu khách hàng
                            cmdBT2.Parameters.AddWithValue("@TKCo", "33311"); // 33311 - VAT đầu ra
                            cmdBT2.Parameters.AddWithValue("@SoLuong", tongSoLuong);
                            cmdBT2.Parameters.AddWithValue("@SoTien", tienVAT);
                            cmdBT2.ExecuteNonQuery();
                        }

                        trans.Commit();
                        MessageBox.Show("Lưu phiếu thu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPhieuThu();
                        SetFormState(FormState.Saved);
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
                MessageBox.Show("Lỗi lưu phiếu thu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGhiSo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaPT))
            {
                MessageBox.Show("Vui lòng chọn phiếu thu cần ghi sổ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn ghi sổ phiếu thu này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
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
                        // 1. Lấy thông tin từ Phiếu Thu hiện tại
                        string tkNo = ((DataRowView)cboTKNo.SelectedItem)["MATK"].ToString();
                        string tkCo = ((DataRowView)cboTKCo.SelectedItem)["MATK"].ToString();
                        decimal soTien = decimal.Parse(txtSoTien.Text.Replace(",", ""));

                        // 2. Lấy MAKH từ Bill nếu có
                        string maKH = "";
                        if (!string.IsNullOrEmpty(selectedMaBill))
                        {
                            string queryKH = "SELECT MAKH FROM DMBILL WHERE MASOBILL = @MaBill";
                            SqlCommand cmdKH = new SqlCommand(queryKH, conn, trans);
                            cmdKH.Parameters.AddWithValue("@MaBill", selectedMaBill);
                            object resultKH = cmdKH.ExecuteScalar();
                            if (resultKH != null)
                                maKH = resultKH.ToString();
                        }

                        // 3. Cập nhật BUTTOAN với MABT
                        string queryButToan = @"UPDATE BUTTOAN SET MATKCT = @MaTKCT
                                               WHERE MACT = @MaCT";
                        SqlCommand cmdButToan = new SqlCommand(queryButToan, conn, trans);
                        cmdButToan.Parameters.AddWithValue("@MaTKCT", maKH ?? "");
                        cmdButToan.Parameters.AddWithValue("@MaCT", currentMaPT);
                        cmdButToan.ExecuteNonQuery();

                        // 4. Cập nhật KHOASO trong DMBILL nếu có liên kết với Bill
                        if (!string.IsNullOrEmpty(selectedMaBill))
                        {
                            string updateBill = "UPDATE DMBILL SET KHOASO = 1 WHERE MASOBILL = @MaBill";
                            SqlCommand cmdUpdateBill = new SqlCommand(updateBill, conn, trans);
                            cmdUpdateBill.Parameters.AddWithValue("@MaBill", selectedMaBill);
                            cmdUpdateBill.ExecuteNonQuery();
                        }

                        trans.Commit();
                        isPosted = true;
                        MessageBox.Show("Ghi sổ phiếu thu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPhieuThu();
                        SetFormState(FormState.Saved);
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
                MessageBox.Show("Lỗi ghi sổ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvPhieuThu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPhieuThu.Rows[e.RowIndex];
                currentMaPT = row.Cells["MAPT"].Value.ToString();
                isPosted = row.Cells["TRANGTHAI"].Value.ToString() == "Đã ghi sổ";
                LoadPhieuThuDetail(currentMaPT);
                SetFormState(FormState.Saved);
            }
        }

        private void LoadPhieuThuDetail(string maPT)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Lấy thông tin CHUNGTU và tính TỔNG của tất cả BUTTOAN entries
                    string query = @"SELECT CT.MACT, CT.NGAYCT, CT.SOCT, CT.DIENGIAI, B.KHOASO,
                                    (SELECT MIN(TKNO01) FROM BUTTOAN WHERE MACT = CT.MACT) AS TKNO01,
                                    (SELECT MIN(TKCO01) FROM BUTTOAN WHERE MACT = CT.MACT) AS TKCO01,
                                    ISNULL((SELECT SUM(SOTIEN) FROM BUTTOAN WHERE MACT = CT.MACT), 0) AS SOTIEN,
                                    K.TENKH, B.MASOBILL
                                    FROM CHUNGTU CT
                                    LEFT JOIN DMBILL B ON CT.SOCT = B.MASOBILL
                                    LEFT JOIN KHACHHANG K ON B.MAKH = K.MAKH
                                    WHERE CT.MACT = @MaCT AND CT.MALOAICT = 'PT'";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaCT", maPT);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtMaPT.Text = reader["MACT"].ToString();
                        dtpNgayPT.Value = reader["NGAYCT"] != DBNull.Value ? Convert.ToDateTime(reader["NGAYCT"]) : DateTime.Now;
                        txtKhachHang.Text = reader["TENKH"] != DBNull.Value ? reader["TENKH"].ToString() : "";
                        // Hiển thị TỔNG của tất cả BUTTOAN entries (goods + VAT)
                        txtSoTien.Text = reader["SOTIEN"] != DBNull.Value ? Convert.ToDecimal(reader["SOTIEN"]).ToString("N0") : "0";
                        txtDienGiai.Text = reader["DIENGIAI"] != DBNull.Value ? reader["DIENGIAI"].ToString() : "";
                        selectedMaBill = reader["MASOBILL"] != DBNull.Value ? reader["MASOBILL"].ToString() : "";

                        if (reader["TKNO01"] != DBNull.Value)
                            SetTKByValue(cboTKNo, reader["TKNO01"].ToString());
                        if (reader["TKCO01"] != DBNull.Value)
                            SetTKByValue(cboTKCo, reader["TKCO01"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết phiếu thu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetTKByValue(ComboBox cbo, string value)
        {
            for (int i = 0; i < cbo.Items.Count; i++)
            {
                DataRowView drv = (DataRowView)cbo.Items[i];
                if (drv["MATK"].ToString() == value)
                {
                    cbo.SelectedIndex = i;
                    break;
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaPT))
            {
                MessageBox.Show("Vui lòng chọn phiếu thu cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isPosted)
            {
                MessageBox.Show("Không thể xóa phiếu thu đã ghi sổ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa phiếu thu này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Xóa BUTTOAN trước
                    string queryBT = "DELETE FROM BUTTOAN WHERE MACT = @MaCT";
                    SqlCommand cmdBT = new SqlCommand(queryBT, conn);
                    cmdBT.Parameters.AddWithValue("@MaCT", currentMaPT);
                    cmdBT.ExecuteNonQuery();
                    
                    // Xóa CHUNGTU
                    string queryCT = "DELETE FROM CHUNGTU WHERE MACT = @MaCT";
                    SqlCommand cmdCT = new SqlCommand(queryCT, conn);
                    cmdCT.Parameters.AddWithValue("@MaCT", currentMaPT);
                    cmdCT.ExecuteNonQuery();

                    MessageBox.Show("Xóa phiếu thu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadPhieuThu();
                    SetFormState(FormState.View);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa phiếu thu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            ClearForm();
            SetFormState(FormState.View);
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaPT))
            {
                MessageBox.Show("Vui lòng chọn phiếu thu cần in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Lấy đầy đủ thông tin phiếu thu và khách hàng
                    // QUAN TRỌNG: Tính TỔNG của tất cả BUTTOAN entries (goods + VAT)
                    string query = @"SELECT CT.MACT, CT.NGAYCT, CT.DIENGIAI, CT.SOCT,
                                    ISNULL((SELECT SUM(SOTIEN) FROM BUTTOAN WHERE MACT = CT.MACT), 0) AS SOTIEN,
                                    (SELECT MIN(TKNO01) FROM BUTTOAN WHERE MACT = CT.MACT) AS TKNO01,
                                    (SELECT MIN(TKCO01) FROM BUTTOAN WHERE MACT = CT.MACT) AS TKCO01,
                                    COALESCE(K.TENKH, N'Khách hàng') AS TENKH,
                                    COALESCE(K.DIACHIKH, N'') AS DIACHI,
                                    COALESCE(K.SDTKH, N'') AS SDT,
                                    B.MAKH
                                    FROM CHUNGTU CT
                                    LEFT JOIN DMBILL B ON CT.SOCT = B.MASOBILL
                                    LEFT JOIN KHACHHANG K ON B.MAKH = K.MAKH
                                    WHERE CT.MACT = @MaPT AND CT.MALOAICT = 'PT'";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaPT", currentMaPT);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (!reader.Read())
                    {
                        MessageBox.Show("Không tìm thấy phiếu thu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        reader.Close();
                        return;
                    }

                    // Lấy TỔNG của tất cả BUTTOAN entries (bao gồm cả goods amount và VAT amount)
                    decimal soTien = reader["SOTIEN"] != DBNull.Value ? Convert.ToDecimal(reader["SOTIEN"]) : decimal.Parse(txtSoTien.Text.Replace(",", ""));
                    string tenKH = reader["TENKH"].ToString();
                    string diaChi = reader["DIACHI"].ToString();
                    string sdt = reader["SDT"].ToString();
                    DateTime ngayLap = reader["NGAYCT"] != DBNull.Value ? Convert.ToDateTime(reader["NGAYCT"]) : dtpNgayPT.Value;
                    string dienGiai = reader["DIENGIAI"] != DBNull.Value ? reader["DIENGIAI"].ToString() : txtDienGiai.Text;

                    // Ghép địa chỉ với SĐT nếu có
                    if (!string.IsNullOrEmpty(sdt))
                    {
                        diaChi += (string.IsNullOrEmpty(diaChi) ? "" : " - ") + "ĐT: " + sdt;
                    }

                    string tkNo = reader["TKNO01"] != DBNull.Value ? reader["TKNO01"].ToString() : (cboTKNo.SelectedValue?.ToString() ?? "111");
                    string tkCo = reader["TKCO01"] != DBNull.Value ? reader["TKCO01"].ToString() : (cboTKCo.SelectedValue?.ToString() ?? "131");

                    reader.Close();

                    // Chuẩn bị dữ liệu để in
                    PhieuData data = new PhieuData
                    {
                        MaPhieu = currentMaPT,
                        NgayLap = ngayLap,
                        NguoiNop = tenKH,
                        DiaChi = string.IsNullOrEmpty(diaChi) ? "Công ty TNHH AEON Việt Nam" : diaChi,
                        LyDo = dienGiai,
                        SoTien = soTien,  // Tổng của tất cả BUTTOAN entries (goods + VAT)
                        SoTienChu = PhieuInHelper.DocTienBangChu(soTien),
                        KemTheo = "01",
                        TKNo = tkNo,
                        TKCo = tkCo
                    };

                    // In phiếu thu sử dụng PhieuInHelper với format BTC 200/2014
                    PhieuInHelper printHelper = new PhieuInHelper("PT", data);
                    printHelper.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in phiếu thu: " + ex.Message + "\n\n" + ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private enum FormState
        {
            View,
            Add,
            Edit,
            Saved
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}
