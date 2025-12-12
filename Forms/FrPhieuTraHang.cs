using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    /// <summary>
    /// Form Phiếu Trả Hàng - Khách hàng trả lại hàng đã mua
    /// Sử dụng bảng CHUNGTU (MALOAICT = 'TH') và BUTTOAN
    /// </summary>
    public partial class FrPhieuTraHang : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;
        private string currentMaPTH = "";
        private string selectedMaBill = "";
        private bool isPosted = false;
        private bool isEditMode = false;
        private DataTable dtChiTiet = new DataTable();

        public FrPhieuTraHang()
        {
            InitializeComponent();
        }

        public FrPhieuTraHang(string maBill)
        {
            InitializeComponent();
            selectedMaBill = maBill;
        }

        private void FrPhieuTraHang_Load(object sender, EventArgs e)
        {
            InitializeChiTietTable();
            LoadComboBoxes();
            LoadPhieuTraHang();
            SetFormState(FormState.View);
            dtpTuNgay.Value = DateTime.Now.AddMonths(-1);
            dtpDenNgay.Value = DateTime.Now;
            
            if (!string.IsNullOrEmpty(selectedMaBill))
            {
                SearchBillByMa(selectedMaBill);
                btnThem_Click(null, null);
            }
        }

        private void InitializeChiTietTable()
        {
            dtChiTiet.Columns.Add("MASP", typeof(string));
            dtChiTiet.Columns.Add("TENSP", typeof(string));
            dtChiTiet.Columns.Add("DVT", typeof(string));
            dtChiTiet.Columns.Add("SLMUA", typeof(decimal));
            dtChiTiet.Columns.Add("SLTRA", typeof(decimal));
            dtChiTiet.Columns.Add("DONGIA", typeof(decimal));
            dtChiTiet.Columns.Add("THANHTIEN", typeof(decimal));

            dgvChiTietBill.DataSource = dtChiTiet;
            
            dgvChiTietBill.Columns["MASP"].HeaderText = "Mã SP";
            dgvChiTietBill.Columns["TENSP"].HeaderText = "Tên sản phẩm";
            dgvChiTietBill.Columns["DVT"].HeaderText = "ĐVT";
            dgvChiTietBill.Columns["SLMUA"].HeaderText = "SL Mua";
            dgvChiTietBill.Columns["SLTRA"].HeaderText = "SL Trả";
            dgvChiTietBill.Columns["DONGIA"].HeaderText = "Đơn giá";
            dgvChiTietBill.Columns["THANHTIEN"].HeaderText = "Thành tiền";

            dgvChiTietBill.Columns["MASP"].ReadOnly = true;
            dgvChiTietBill.Columns["TENSP"].ReadOnly = true;
            dgvChiTietBill.Columns["DVT"].ReadOnly = true;
            dgvChiTietBill.Columns["SLMUA"].ReadOnly = true;
            dgvChiTietBill.Columns["DONGIA"].ReadOnly = true;
            dgvChiTietBill.Columns["THANHTIEN"].ReadOnly = true;
            dgvChiTietBill.Columns["SLTRA"].ReadOnly = false;

            dgvChiTietBill.Columns["DONGIA"].DefaultCellStyle.Format = "N0";
            dgvChiTietBill.Columns["THANHTIEN"].DefaultCellStyle.Format = "N0";
            dgvChiTietBill.Columns["SLMUA"].DefaultCellStyle.Format = "N2";
            dgvChiTietBill.Columns["SLTRA"].DefaultCellStyle.Format = "N2";
        }

        private void GenerateNewMaPTH()
        {
            try
            {
                // Sử dụng ChungTuHelper để sinh mã Phiếu Trả Hàng tự động
                // Format: PTH + DDMMYY + 3 số tăng dần (VD: PTH211124001)
                currentMaPTH = ChungTuHelper.SinhMaChungTu("PTH", dtpNgay.Value);
                txtMaPTH.Text = currentMaPTH;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sinh mã Phiếu Trả Hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Load tất cả tài khoản cho TK Nợ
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
                    // Mặc định chọn 5212 (Hàng bán bị trả lại) - Đề xuất cho phiếu trả hàng
                    try
                    {
                        cboTKNo.SelectedValue = "5212";
                    }
                    catch
                    {
                        // Nếu không có 5212, thử chọn 521
                        try
                        {
                            cboTKNo.SelectedValue = "521";
                        }
                        catch
                        {
                            if (cboTKNo.Items.Count > 0) cboTKNo.SelectedIndex = 0;
                        }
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
                    // Mặc định chọn 1111 (Tiền mặt) - Đề xuất cho phiếu trả hàng
                    try
                    {
                        cboTKCo.SelectedValue = "1111";
                    }
                    catch
                    {
                        // Nếu không có 1111, thử chọn 111
                        try
                        {
                            cboTKCo.SelectedValue = "111";
                        }
                        catch
                        {
                            if (cboTKCo.Items.Count > 0) cboTKCo.SelectedIndex = 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            // Tìm bill đã khóa sổ (đã bán)
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT B.MASOBILL AS MABILL, B.NGAYLAPBILL AS NGAYBILL, 
                                    K.TENKH, K.SDT,
                                    (SELECT SUM(CT.SOLUONG * SP.DONGIABAN * (1 - GG.PHANTRAMGIAM/100))
                                     FROM CHITIETBILL CT 
                                     LEFT JOIN SANPHAM SP ON CT.MASP = SP.MASP
                                     LEFT JOIN GIAMGIA GG ON CT.MAGG = GG.MAGG
                                     WHERE CT.MASOBILL = B.MASOBILL) AS TONGTHANHTOAN
                                    FROM DMBILL B
                                    LEFT JOIN KHACHHANG K ON B.MAKH = K.MAKH
                                    WHERE B.KHOASO = 1
                                    AND B.NGAYLAPBILL BETWEEN @TuNgay AND @DenNgay";

                    if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                    {
                        query += @" AND (B.MASOBILL LIKE @Search 
                                   OR K.TENKH LIKE @Search 
                                   OR K.SDT LIKE @Search)";
                    }
                    
                    query += " ORDER BY B.NGAYLAPBILL DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                    cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date.AddDays(1));

                    if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                    {
                        cmd.Parameters.AddWithValue("@Search", "%" + txtTimKiem.Text + "%");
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

        private void dgvBills_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && grpThongTin.Enabled)
            {
                DataGridViewRow row = dgvBills.Rows[e.RowIndex];
                selectedMaBill = row.Cells["MABILL"].Value.ToString();
                
                // Load chi tiết sản phẩm của bill này
                LoadBillDetails(selectedMaBill);
                
                txtKhachHang.Text = row.Cells["TENKH"].Value?.ToString();
                txtDienGiai.Text = "Trả hàng - Bill: " + selectedMaBill;
            }
        }

        private void LoadBillDetails(string maBill)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT CT.MASP, SP.TENSP, SP.DVTINH AS DVT,
                                    CT.SOLUONG AS SLMUA, 
                                    0 AS SLTRA,
                                    SP.DONGIABAN AS DONGIA,
                                    0 AS THANHTIEN
                                    FROM CHITIETBILL CT
                                    LEFT JOIN SANPHAM SP ON CT.MASP = SP.MASP
                                    WHERE CT.MASOBILL = @MaBill";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaBill", maBill);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    dtChiTiet.Clear();
                    adapter.Fill(dtChiTiet);
                    
                    txtSoTien.Text = "0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết: " + ex.Message);
            }
        }

        private void dgvChiTietBill_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvChiTietBill.Columns["SLTRA"].Index)
            {
                DataGridViewRow row = dgvChiTietBill.Rows[e.RowIndex];
                
                try
                {
                    decimal slMua = Convert.ToDecimal(row.Cells["SLMUA"].Value);
                    decimal slTra = Convert.ToDecimal(row.Cells["SLTRA"].Value);
                    decimal donGia = Convert.ToDecimal(row.Cells["DONGIA"].Value);

                    if (slTra > slMua)
                    {
                        MessageBox.Show("Số lượng trả không được lớn hơn số lượng mua!");
                        row.Cells["SLTRA"].Value = 0;
                        row.Cells["THANHTIEN"].Value = 0;
                        return;
                    }

                    if (slTra < 0)
                    {
                        row.Cells["SLTRA"].Value = 0;
                        row.Cells["THANHTIEN"].Value = 0;
                        return;
                    }

                    row.Cells["THANHTIEN"].Value = slTra * donGia;
                    CalculateTotal();
                }
                catch
                {
                    row.Cells["SLTRA"].Value = 0;
                    row.Cells["THANHTIEN"].Value = 0;
                }
            }
        }

        private void CalculateTotal()
        {
            decimal tongTien = 0;
            foreach (DataRow row in dtChiTiet.Rows)
            {
                if (row.RowState != DataRowState.Deleted)
                {
                    tongTien += Convert.ToDecimal(row["THANHTIEN"]);
                }
            }
            txtSoTien.Text = tongTien.ToString("N0");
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

                    if (isEditMode)
                    {
                        // UPDATE existing record
                        string queryCT = @"UPDATE CHUNGTU 
                                         SET NGAYCT = @NgayCT, SOCT = @SoCT, DIENGIAI = @DienGiai
                                         WHERE MACT = @MaCT AND MALOAICT = 'TH'";

                        SqlCommand cmd = new SqlCommand(queryCT, conn);
                        cmd.Parameters.AddWithValue("@MaCT", currentMaPTH);
                        cmd.Parameters.AddWithValue("@NgayCT", dtpNgay.Value);
                        cmd.Parameters.AddWithValue("@SoCT", soTien);
                        cmd.Parameters.AddWithValue("@DienGiai", txtDienGiai.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Cập nhật phiếu trả hàng thành công!");
                    }
                    else
                    {
                        // INSERT new record
                        string queryCT = @"INSERT INTO CHUNGTU (MACT, MALOAICT, SOCT, NGAYCT, DIENGIAI)
                                        VALUES (@MaCT, 'TH', @SoCT, @NgayCT, @DienGiai)";

                        SqlCommand cmd = new SqlCommand(queryCT, conn);
                        cmd.Parameters.AddWithValue("@MaCT", currentMaPTH);
                        cmd.Parameters.AddWithValue("@SoCT", soTien);
                        cmd.Parameters.AddWithValue("@NgayCT", dtpNgay.Value);
                        cmd.Parameters.AddWithValue("@DienGiai", txtDienGiai.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Lưu phiếu trả hàng thành công!");
                    }
                    
                    LoadPhieuTraHang();
                    SetFormState(FormState.Saved);
                    isPosted = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu: " + ex.Message);
            }
        }

        private void btnGhiSo_Click(object sender, EventArgs e)
        {
            // Ghi sổ: Nợ TK được chọn / Có TK được chọn
            if (string.IsNullOrEmpty(currentMaPTH))
            {
                MessageBox.Show("Vui lòng chọn phiếu trả hàng cần ghi sổ!");
                return;
            }

            if (isPosted)
            {
                MessageBox.Show("Phiếu trả hàng đã được ghi sổ!");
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
                        string checkQuery = "SELECT COUNT(*) FROM CHUNGTU WHERE MACT = @MaCT AND MALOAICT = 'TH'";
                        SqlCommand cmdCheck = new SqlCommand(checkQuery, conn, trans);
                        cmdCheck.Parameters.AddWithValue("@MaCT", currentMaPTH);
                        int exists = (int)cmdCheck.ExecuteScalar();

                        if (exists == 0)
                        {
                            MessageBox.Show("Vui lòng lưu phiếu trả hàng trước khi ghi sổ!");
                            trans.Rollback();
                            return;
                        }

                        // Tìm MATKCT phù hợp
                        string tkNo = cboTKNo.SelectedValue?.ToString() ?? "5212";
                        string tkCo = cboTKCo.SelectedValue?.ToString() ?? "1111";
                        
                        string queryFindTKCT = @"SELECT TOP 1 MATKCT FROM TAIKHOANCT 
                                                WHERE MATKC1 = @MATKC1 AND MATKC2 = @MATKC2";
                        SqlCommand cmdFindTKCT = new SqlCommand(queryFindTKCT, conn, trans);
                        cmdFindTKCT.Parameters.AddWithValue("@MATKC1", tkNo);
                        cmdFindTKCT.Parameters.AddWithValue("@MATKC2", tkCo);
                        object resultTKCT = cmdFindTKCT.ExecuteScalar();
                        
                        string maTKCT;
                        if (resultTKCT == null)
                        {
                            // Nếu không tìm thấy, lấy MATKCT đầu tiên
                            string queryFirstTKCT = "SELECT TOP 1 MATKCT FROM TAIKHOANCT";
                            SqlCommand cmdFirstTKCT = new SqlCommand(queryFirstTKCT, conn, trans);
                            object firstResult = cmdFirstTKCT.ExecuteScalar();
                            
                            if (firstResult == null)
                            {
                                MessageBox.Show("Không tìm thấy tài khoản chi tiết trong hệ thống!");
                                trans.Rollback();
                                return;
                            }
                            maTKCT = firstResult.ToString();
                        }
                        else
                        {
                            maTKCT = resultTKCT.ToString();
                        }

                        // Tạo BUTTOAN
                        string queryButToan = @"INSERT INTO BUTTOAN (MABT, MACT, MATKCT, NOIDUNG, TKNO01, TKCO01, SOTIEN)
                                               VALUES (@MaBT, @MaCT, @MATKCT, @NoiDung, @TKNo, @TKCo, @SoTien)";
                        SqlCommand cmdButToan = new SqlCommand(queryButToan, conn, trans);
                        cmdButToan.Parameters.AddWithValue("@MaBT", currentMaPTH + "_BT");
                        cmdButToan.Parameters.AddWithValue("@MaCT", currentMaPTH);
                        cmdButToan.Parameters.AddWithValue("@MATKCT", maTKCT);
                        cmdButToan.Parameters.AddWithValue("@NoiDung", txtDienGiai.Text);
                        cmdButToan.Parameters.AddWithValue("@TKNo", tkNo);
                        cmdButToan.Parameters.AddWithValue("@TKCo", tkCo);
                        cmdButToan.Parameters.AddWithValue("@SoTien", decimal.Parse(txtSoTien.Text.Replace(",", "")));
                        cmdButToan.ExecuteNonQuery();

                        trans.Commit();
                        isPosted = true;
                        MessageBox.Show("Ghi sổ thành công!");
                        LoadPhieuTraHang();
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

        private void dgvPhieuTraHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvPhieuTraHang.Rows[e.RowIndex];
                    currentMaPTH = row.Cells["MAPTH"].Value.ToString();
                    
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = @"SELECT CT.MACT, CT.NGAYCT, CT.DIENGIAI, CAST(CT.SOCT AS FLOAT) AS SOCT
                                        FROM CHUNGTU CT
                                        WHERE CT.MACT = @MaCT AND CT.MALOAICT = 'TH'";
                        
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@MaCT", currentMaPTH);
                        
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtMaPTH.Text = reader["MACT"].ToString();
                                dtpNgay.Value = Convert.ToDateTime(reader["NGAYCT"]);
                                txtDienGiai.Text = reader["DIENGIAI"].ToString();
                                txtSoTien.Text = Convert.ToDecimal(reader["SOCT"]).ToString("N0");
                                
                                string dienGiai = reader["DIENGIAI"].ToString();
                                if (dienGiai.Contains(" - Bill: "))
                                {
                                    selectedMaBill = dienGiai.Substring(dienGiai.IndexOf("Bill: ") + 6).Trim();
                                }
                            }
                        }
                    }
                    
                    // Kiểm tra đã ghi sổ chưa
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string checkQuery = "SELECT COUNT(*) FROM BUTTOAN WHERE MACT = @MaCT";
                        SqlCommand cmd = new SqlCommand(checkQuery, conn);
                        cmd.Parameters.AddWithValue("@MaCT", currentMaPTH);
                        isPosted = (int)cmd.ExecuteScalar() > 0;
                    }
                    
                    SetFormState(FormState.Saved);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void LoadPhieuTraHang()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Danh sách Phiếu Trả Hàng hiển thị: Số tiền đã có VAT
                    string query = @"SELECT
                                    CT.MACT AS MAPTH,
                                    CT.NGAYCT AS NGAYPTH,
                                    CT.DIENGIAI,
                                    -- Tổng trước VAT (không gồm VAT) - từ BUTTOAN có TK Có = 131 và TK Nợ = 5212
                                    ISNULL((SELECT SUM(SOTIEN) FROM BUTTOAN BT1
                                           WHERE BT1.MACT = CT.MACT 
                                           AND (BT1.TKNO01 = '5212' OR BT1.TKNO01 LIKE '5212%')
                                           AND (BT1.TKCO01 = '131' OR BT1.TKCO01 LIKE '131%')), 0) AS TONGTRUOCVAT,
                                    -- Tiền VAT (TK Có 33311 hoặc TK Nợ 33311)
                                    ISNULL((SELECT SUM(SOTIEN) FROM BUTTOAN BT2
                                           WHERE BT2.MACT = CT.MACT 
                                           AND (BT2.TKNO01 = '33311' OR BT2.TKNO01 LIKE '33311%'
                                                OR BT2.TKCO01 = '33311' OR BT2.TKCO01 LIKE '33311%')), 0) AS TIENVAT,
                                    -- Tổng thanh toán = Tổng trước VAT + VAT (số tiền đã có VAT)
                                    CASE 
                                        WHEN EXISTS(SELECT 1 FROM BUTTOAN BT WHERE BT.MACT = CT.MACT) THEN
                                            -- Đã ghi sổ: Tính từ BUTTOAN (Trước VAT + VAT) nếu có bút toán VAT riêng
                                            CASE 
                                                WHEN EXISTS(SELECT 1 FROM BUTTOAN BT2 WHERE BT2.MACT = CT.MACT 
                                                           AND (BT2.TKNO01 = '33311' OR BT2.TKNO01 LIKE '33311%'
                                                                OR BT2.TKCO01 = '33311' OR BT2.TKCO01 LIKE '33311%')) THEN
                                                    -- Có bút toán VAT riêng: Tổng trước VAT + VAT
                                                    ISNULL((SELECT SUM(SOTIEN) FROM BUTTOAN BT1
                                                           WHERE BT1.MACT = CT.MACT 
                                                           AND (BT1.TKNO01 = '5212' OR BT1.TKNO01 LIKE '5212%')
                                                           AND (BT1.TKCO01 = '131' OR BT1.TKCO01 LIKE '131%')), 0) +
                                                    ISNULL((SELECT SUM(SOTIEN) FROM BUTTOAN BT2
                                                           WHERE BT2.MACT = CT.MACT 
                                                           AND (BT2.TKNO01 = '33311' OR BT2.TKNO01 LIKE '33311%'
                                                                OR BT2.TKCO01 = '33311' OR BT2.TKCO01 LIKE '33311%')), 0)
                                                ELSE
                                                    -- Không có bút toán VAT riêng: Lấy từ CHUNGTU.SOCT và tính VAT từ bill
                                                    CAST(CT.SOCT AS FLOAT) + 
                                                    ISNULL((
                                                        SELECT CAST(CT.SOCT AS FLOAT) * ISNULL(B.THUESUAT, 0) / 100
                                                        FROM DMBILL B
                                                        WHERE CT.DIENGIAI LIKE '%Bill: ' + B.MASOBILL + '%'
                                                        OR CT.DIENGIAI LIKE '%Bill:' + B.MASOBILL + '%'
                                                        OR CT.DIENGIAI LIKE '%' + B.MASOBILL + '%'
                                                    ), CAST(CT.SOCT AS FLOAT) * 0.1) -- Mặc định VAT 10%
                                            END
                                        ELSE
                                            -- Chưa ghi sổ: Lấy từ CHUNGTU.SOCT (số tiền trước VAT) và tính VAT từ bill gốc
                                            CAST(CT.SOCT AS FLOAT) + 
                                            ISNULL((
                                                SELECT CAST(CT.SOCT AS FLOAT) * ISNULL(B.THUESUAT, 0) / 100
                                                FROM DMBILL B
                                                WHERE CT.DIENGIAI LIKE '%Bill: ' + B.MASOBILL + '%'
                                                OR CT.DIENGIAI LIKE '%Bill:' + B.MASOBILL + '%'
                                                OR CT.DIENGIAI LIKE '%' + B.MASOBILL + '%'
                                            ), CAST(CT.SOCT AS FLOAT) * 0.1) -- Mặc định VAT 10% nếu không tìm thấy bill
                                    END AS TONGTHANHTOAN,
                                    CASE WHEN EXISTS(SELECT 1 FROM BUTTOAN BT WHERE BT.MACT = CT.MACT) 
                                         THEN N'Đã ghi sổ' ELSE N'Chưa ghi sổ' END AS TRANGTHAI
                                    FROM CHUNGTU CT
                                    WHERE CT.MALOAICT = 'TH'
                                    ORDER BY CT.NGAYCT DESC, CT.MACT DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvPhieuTraHang.DataSource = dt;

                    // Format columns
                    if (dgvPhieuTraHang.Columns.Contains("MAPTH")) dgvPhieuTraHang.Columns["MAPTH"].HeaderText = "Mã PTH";
                    if (dgvPhieuTraHang.Columns.Contains("NGAYPTH")) dgvPhieuTraHang.Columns["NGAYPTH"].HeaderText = "Ngày";
                    if (dgvPhieuTraHang.Columns.Contains("DIENGIAI")) dgvPhieuTraHang.Columns["DIENGIAI"].HeaderText = "Diễn giải";
                    if (dgvPhieuTraHang.Columns.Contains("TONGTRUOCVAT")) 
                    { 
                        dgvPhieuTraHang.Columns["TONGTRUOCVAT"].HeaderText = "Trước VAT"; 
                        dgvPhieuTraHang.Columns["TONGTRUOCVAT"].DefaultCellStyle.Format = "N0"; 
                    }
                    if (dgvPhieuTraHang.Columns.Contains("TIENVAT")) 
                    { 
                        dgvPhieuTraHang.Columns["TIENVAT"].HeaderText = "Tiền VAT"; 
                        dgvPhieuTraHang.Columns["TIENVAT"].DefaultCellStyle.Format = "N0"; 
                    }
                    if (dgvPhieuTraHang.Columns.Contains("TONGTHANHTOAN")) 
                    { 
                        dgvPhieuTraHang.Columns["TONGTHANHTOAN"].HeaderText = "Số tiền (đã VAT)"; 
                        dgvPhieuTraHang.Columns["TONGTHANHTOAN"].DefaultCellStyle.Format = "N0"; 
                    }
                    if (dgvPhieuTraHang.Columns.Contains("TRANGTHAI")) dgvPhieuTraHang.Columns["TRANGTHAI"].HeaderText = "Trạng thái";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách: " + ex.Message);
            }
        }

        private void SearchBillByMa(string maBill)
        {
            txtTimKiem.Text = maBill;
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
                    btnLapPhieuChi.Enabled = false;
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
                    btnLapPhieuChi.Enabled = false;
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
                    btnLapPhieuChi.Enabled = isPosted; // Chỉ lập phiếu chi sau khi ghi sổ
                    break;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ClearForm();
            GenerateNewMaPTH();
            isEditMode = false;
            SetFormState(FormState.Add);
        }

        private void ClearForm()
        {
            txtMaPTH.Clear();
            dtpNgay.Value = DateTime.Now;
            txtKhachHang.Clear();
            txtSoTien.Clear();
            txtDienGiai.Clear();
            selectedMaBill = "";
            currentMaPTH = "";
            dgvChiTietBill.DataSource = null;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaPTH))
            {
                MessageBox.Show("Vui lòng chọn phiếu trả hàng cần sửa!");
                return;
            }
            isEditMode = true;
            SetFormState(FormState.Edit);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaPTH))
            {
                MessageBox.Show("Vui lòng chọn phiếu trả hàng cần xóa!");
                return;
            }

            if (isPosted)
            {
                MessageBox.Show("Không thể xóa phiếu trả hàng đã ghi sổ!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlTransaction trans = conn.BeginTransaction();

                        try
                        {
                            // Xóa BUTTOAN trước (nếu có)
                            string deleteBT = "DELETE FROM BUTTOAN WHERE MACT = @MaCT";
                            SqlCommand cmdBT = new SqlCommand(deleteBT, conn, trans);
                            cmdBT.Parameters.AddWithValue("@MaCT", currentMaPTH);
                            cmdBT.ExecuteNonQuery();

                            // Xóa CHUNGTU
                            string deleteCT = "DELETE FROM CHUNGTU WHERE MACT = @MaCT AND MALOAICT = 'TH'";
                            SqlCommand cmdCT = new SqlCommand(deleteCT, conn, trans);
                            cmdCT.Parameters.AddWithValue("@MaCT", currentMaPTH);
                            cmdCT.ExecuteNonQuery();

                            trans.Commit();
                            MessageBox.Show("Xóa thành công!");
                            ClearForm();
                            LoadPhieuTraHang();
                            SetFormState(FormState.View);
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
                    MessageBox.Show("Lỗi xóa: " + ex.Message);
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            ClearForm();
            SetFormState(FormState.View);
        }

        private void btnLapPhieuChi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaPTH))
            {
                MessageBox.Show("Vui lòng chọn phiếu trả hàng!");
                return;
            }

            if (!isPosted)
            {
                MessageBox.Show("Vui lòng ghi sổ phiếu trả hàng trước!");
                return;
            }

            try
            {
                // Tính tổng tiền trả hàng (không có VAT)
                decimal soTienTruocVAT = decimal.Parse(txtSoTien.Text.Replace(",", ""));
                
                // Lấy thuế suất VAT từ bill gốc
                decimal thueSuatVAT = 0;
                if (!string.IsNullOrEmpty(selectedMaBill))
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string queryVAT = "SELECT ISNULL(THUESUAT, 0) AS THUESUAT FROM DMBILL WHERE MASOBILL = @MaBill";
                        SqlCommand cmd = new SqlCommand(queryVAT, conn);
                        cmd.Parameters.AddWithValue("@MaBill", selectedMaBill);
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            thueSuatVAT = Convert.ToDecimal(result);
                        }
                    }
                }
                
                // Tính tổng tiền bao gồm VAT (vì khách đã thanh toán có VAT)
                decimal soTienBaoGomVAT = soTienTruocVAT * (1 + thueSuatVAT / 100);
                
                // Mở form Phiếu Chi với số tiền DƯƠNG (không có dấu âm)
                FrPhieuChi frPhieuChi = new FrPhieuChi(currentMaPTH, true, Math.Abs(soTienBaoGomVAT));
                frPhieuChi.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lập phiếu chi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaPTH))
            {
                MessageBox.Show("Vui lòng chọn phiếu trả hàng cần in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                decimal soTien = decimal.Parse(txtSoTien.Text.Replace(",", ""));
                
                // Lấy chi tiết từ dgvChiTietBill
                System.Collections.Generic.List<PhieuChiTietItem> chiTiet = new System.Collections.Generic.List<PhieuChiTietItem>();
                foreach (DataGridViewRow row in dgvChiTietBill.Rows)
                {
                    if (row.Cells["MASP"].Value != null && row.Cells["SLTRA"].Value != null)
                    {
                        decimal slTra = Convert.ToDecimal(row.Cells["SLTRA"].Value);
                        if (slTra > 0) // Chỉ in các sản phẩm có số lượng trả > 0
                        {
                            chiTiet.Add(new PhieuChiTietItem
                            {
                                MaSP = row.Cells["MASP"].Value.ToString(),
                                TenSP = row.Cells["TENSP"].Value.ToString(),
                                DVT = row.Cells["DVT"].Value.ToString(),
                                SoLuong = slTra,
                                DonGia = Convert.ToDecimal(row.Cells["DONGIA"].Value),
                                ThanhTien = Convert.ToDecimal(row.Cells["THANHTIEN"].Value)
                            });
                        }
                    }
                }

                // Lấy thông tin khách hàng từ database nếu có
                string tenKH = txtKhachHang.Text;
                string diaChi = "Công ty TNHH AEON Việt Nam";
                
                if (!string.IsNullOrEmpty(selectedMaBill))
                {
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            conn.Open();
                            string queryKH = @"SELECT K.TENKH, K.DIACHIKH, K.SDTKH 
                                             FROM DMBILL B
                                             LEFT JOIN KHACHHANG K ON B.MAKH = K.MAKH
                                             WHERE B.MASOBILL = @MaBill";
                            SqlCommand cmdKH = new SqlCommand(queryKH, conn);
                            cmdKH.Parameters.AddWithValue("@MaBill", selectedMaBill);
                            SqlDataReader reader = cmdKH.ExecuteReader();
                            if (reader.Read())
                            {
                                if (reader["TENKH"] != DBNull.Value)
                                    tenKH = reader["TENKH"].ToString();
                                if (reader["DIACHIKH"] != DBNull.Value)
                                    diaChi = reader["DIACHIKH"].ToString();
                                if (reader["SDTKH"] != DBNull.Value && !string.IsNullOrEmpty(reader["SDTKH"].ToString()))
                                    diaChi += " - ĐT: " + reader["SDTKH"].ToString();
                            }
                            reader.Close();
                        }
                    }
                    catch { }
                }

                PhieuData data = new PhieuData
                {
                    MaPhieu = currentMaPTH,
                    NgayLap = dtpNgay.Value,
                    NguoiNop = string.IsNullOrEmpty(tenKH) ? "Khách hàng" : tenKH,
                    DiaChi = diaChi,
                    LyDo = txtDienGiai.Text,
                    SoTien = soTien,
                    SoTienChu = PhieuInHelper.DocTienBangChu(soTien),
                    ChiTiet = chiTiet.ToArray()
                };

                PhieuInHelper printHelper = new PhieuInHelper("TH", data);
                printHelper.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in phiếu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private enum FormState { View, Add, Edit, Saved }
    }
}
