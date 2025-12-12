using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    /// <summary>
    /// Form Phiếu Trả Hàng - Quản lý hàng bán bị trả lại
    /// </summary>
    public partial class FrPhieuTraHang : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;
        private string currentMaPTH = "";
        private string currentSOCT = ""; // Số hiệu phiếu trả (PTH0001, PTH0002...)
        private string currentMaBillTra = ""; // Mã bill trả (bill âm)
        private string selectedMaBill = "";
        private bool isPosted = false;
        private bool isEditMode = false;
        private DataTable dtChiTiet = new DataTable();
        private decimal vatPercent = 10m; // Mặc định 10%

        public FrPhieuTraHang()
        {
            InitializeComponent();
        }

        private void FrPhieuTraHang_Load(object sender, EventArgs e)
        {
            InitializeChiTietTable();
            LoadComboBoxes();
            LoadPhieuTraHang();
            GenerateNewMaPTH();
            SetFormState(FormState.View);
            
            // Đăng ký event cho DataGridView
            dgvPhieuTraHang.CellClick += dgvPhieuTraHang_CellClick;
            dgvChiTiet.CellValueChanged += dgvChiTiet_CellValueChanged;
            dgvChiTiet.CellFormatting += dgvChiTiet_CellFormatting;
            
            // Set giá trị VAT mặc định
            txtVAT.Text = vatPercent.ToString();
            txtVAT.TextChanged += txtVAT_TextChanged;
        }
        
        private void dgvChiTiet_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Format các cột số theo định dạng tiền tệ
            if (dgvChiTiet.Columns[e.ColumnIndex].Name == "DONGIA" || 
                dgvChiTiet.Columns[e.ColumnIndex].Name == "THANHTIEN")
            {
                if (e.Value != null && e.Value != DBNull.Value)
                {
                    decimal value = Convert.ToDecimal(e.Value);
                    e.Value = value.ToString("N0");
                    e.FormattingApplied = true;
                }
            }
        }
        
        private void txtVAT_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtVAT.Text, out decimal newVAT))
            {
                if (newVAT >= 0 && newVAT <= 100)
                {
                    vatPercent = newVAT;
                    CalculateTotal();
                }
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
            dtChiTiet.Columns.Add("MAGG", typeof(string)); // Mã giảm giá
            dtChiTiet.Columns.Add("THANHTIEN", typeof(decimal));

            dgvChiTiet.DataSource = dtChiTiet;
        }

        private void GenerateNewMaPTH()
        {
            try
            {
                // Sử dụng ChungTuHelper để sinh mã Phiếu Trả Hàng tự động
                // Format: PTH + DDMMYY + 3 số tăng dần (VD: PTH211124001)
                currentSOCT = ChungTuHelper.SinhMaChungTu("PTH", dtpNgay.Value);
                currentMaPTH = currentSOCT; // MACT và SOCT giống nhau
                txtMaPTH.Text = currentSOCT;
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

                    // TK Nợ - Load tất cả tài khoản từ TAIKHOANC1 và C2, thêm các TK cần thiết nếu chưa có
                    string queryTKNo = @"SELECT DISTINCT MATK, MATK + ' - ' + TENTK AS DISPLAY 
                                        FROM (
                                            SELECT MATKC1 AS MATK, TENTKC1 AS TENTK FROM TAIKHOANC1
                                            UNION
                                            SELECT MATKC2 AS MATK, TENTKC2 AS TENTK FROM TAIKHOANC2
                                            UNION
                                            SELECT '5212' AS MATK, N'Hàng bán bị trả lại' AS TENTK
                                            UNION
                                            SELECT '131' AS MATK, N'Phải thu khách hàng' AS TENTK
                                            UNION
                                            SELECT '3331' AS MATK, N'Thuế GTGT phải nộp' AS TENTK
                                            UNION
                                            SELECT '156' AS MATK, N'Hàng hóa' AS TENTK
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
                        if (cboTKNo.Items.Count > 0) cboTKNo.SelectedIndex = 0;
                    }

                    // TK Có - Load tất cả tài khoản từ TAIKHOANC1 và C2, thêm các TK cần thiết nếu chưa có
                    string queryTKCo = @"SELECT DISTINCT MATK, MATK + ' - ' + TENTK AS DISPLAY 
                                        FROM (
                                            SELECT MATKC1 AS MATK, TENTKC1 AS TENTK FROM TAIKHOANC1
                                            UNION
                                            SELECT MATKC2 AS MATK, TENTKC2 AS TENTK FROM TAIKHOANC2
                                            UNION
                                            SELECT '131' AS MATK, N'Phải thu khách hàng' AS TENTK
                                            UNION
                                            SELECT '511' AS MATK, N'Doanh thu bán hàng và cung cấp dịch vụ' AS TENTK
                                            UNION
                                            SELECT '632' AS MATK, N'Giá vốn hàng bán' AS TENTK
                                            UNION
                                            SELECT '1111' AS MATK, N'Tiền mặt' AS TENTK
                                            UNION
                                            SELECT '1121' AS MATK, N'Tiền gửi ngân hàng' AS TENTK
                                        ) AS TK
                                        ORDER BY MATK";
                    SqlDataAdapter adapterTKCo = new SqlDataAdapter(queryTKCo, conn);
                    DataTable dtTKCo = new DataTable();
                    adapterTKCo.Fill(dtTKCo);
                    cboTKCo.DataSource = dtTKCo;
                    cboTKCo.DisplayMember = "DISPLAY";
                    cboTKCo.ValueMember = "MATK";
                    // Mặc định chọn 131 (Phải thu khách hàng) - Đề xuất cho phiếu trả hàng
                    try
                    {
                        cboTKCo.SelectedValue = "131";
                    }
                    catch
                    {
                        if (cboTKCo.Items.Count > 0) cboTKCo.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void btnTimBill_Click(object sender, EventArgs e)
        {
            // Tìm bill đã bán
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT B.MASOBILL, B.NGAYLAPBILL, K.TENKH, K.SDTKH
                                    FROM DMBILL B
                                    LEFT JOIN KHACHHANG K ON B.MAKH = K.MAKH
                                    WHERE B.KHOASO = 1
                                    AND B.NGAYLAPBILL BETWEEN @TuNgay AND @DenNgay";

                    if (!string.IsNullOrWhiteSpace(txtMaBill.Text))
                    {
                        query += " AND B.MASOBILL LIKE @MaBill";
                    }
                    if (!string.IsNullOrWhiteSpace(txtSDT.Text))
                    {
                        query += " AND K.SDTKH LIKE @SDT";
                    }

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                    cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date.AddDays(1));

                    if (!string.IsNullOrWhiteSpace(txtMaBill.Text))
                        cmd.Parameters.AddWithValue("@MaBill", "%" + txtMaBill.Text + "%");
                    if (!string.IsNullOrWhiteSpace(txtSDT.Text))
                        cmd.Parameters.AddWithValue("@SDT", "%" + txtSDT.Text + "%");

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
                selectedMaBill = dgvBills.Rows[e.RowIndex].Cells["MASOBILL"].Value.ToString();
                
                // Lấy phương thức thanh toán từ bill và tự động set TK Nợ/Có
                SetTaiKhoanTuBill(selectedMaBill);
                
                LoadChiTietBill(selectedMaBill);
            }
        }

        private void SetTaiKhoanTuBill(string maBill)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Lấy MAPTTT và TENPTTT từ bill
                    string query = @"SELECT B.MAPTTT, P.TENPTTT 
                                    FROM DMBILL B
                                    LEFT JOIN PTTHANHTOAN P ON B.MAPTTT = P.MAPTTT
                                    WHERE B.MASOBILL = @MaBill";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaBill", maBill);
                    SqlDataReader reader = cmd.ExecuteReader();
                    
                    if (reader.Read())
                    {
                        string tenPTTT = reader["TENPTTT"]?.ToString() ?? "";
                        string maPTTT = reader["MAPTTT"]?.ToString() ?? "";
                        
                        // Nếu là tiền mặt hoặc chuyển khoản, set TK Nợ = 5212, TK Có = 131
                        bool isTienMat = tenPTTT.ToLower().Contains("tiền mặt") || 
                                        tenPTTT.ToLower().Contains("tien mat") ||
                                        maPTTT.ToLower().Contains("tm");
                        bool isChuyenKhoan = tenPTTT.ToLower().Contains("chuyển khoản") || 
                                            tenPTTT.ToLower().Contains("chuyen khoan") ||
                                            tenPTTT.ToLower().Contains("chuyển khoản") ||
                                            maPTTT.ToLower().Contains("ck");
                        
                        if (isTienMat || isChuyenKhoan)
                        {
                            // Set TK Nợ = 5212
                            try
                            {
                                cboTKNo.SelectedValue = "5212";
                            }
                            catch
                            {
                                // Nếu không có trong dropdown, thêm vào
                                if (cboTKNo.Items.Count > 0) cboTKNo.SelectedIndex = 0;
                            }
                            
                            // Set TK Có = 131
                            try
                            {
                                cboTKCo.SelectedValue = "131";
                            }
                            catch
                            {
                                if (cboTKCo.Items.Count > 0) cboTKCo.SelectedIndex = 0;
                            }
                        }
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                // Nếu lỗi, giữ nguyên giá trị hiện tại
            }
        }

        private void LoadChiTietBill(string maBill)
        {
            // Load chi tiết bill để khách chọn SP trả
            // Tính số lượng còn lại có thể trả = SLMua - tổng số đã trả từ các bill trả trước
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    // Lấy THUESUAT từ bill gốc
                    string queryThueSuat = "SELECT THUESUAT FROM DMBILL WHERE MASOBILL = @MaBill";
                    SqlCommand cmdThueSuat = new SqlCommand(queryThueSuat, conn);
                    cmdThueSuat.Parameters.AddWithValue("@MaBill", maBill);
                    object resultThueSuat = cmdThueSuat.ExecuteScalar();
                    if (resultThueSuat != null && resultThueSuat != DBNull.Value)
                    {
                        vatPercent = Convert.ToDecimal(resultThueSuat);
                        // Tạm thời disable event để tránh trigger txtVAT_TextChanged khi load
                        txtVAT.TextChanged -= txtVAT_TextChanged;
                        txtVAT.Text = vatPercent.ToString("0.##");
                        txtVAT.TextChanged += txtVAT_TextChanged;
                    }
                    else
                    {
                        // Nếu không có THUESUAT, yêu cầu nhập
                        vatPercent = 0;
                        txtVAT.TextChanged -= txtVAT_TextChanged;
                        txtVAT.Text = "";
                        txtVAT.TextChanged += txtVAT_TextChanged;
                        MessageBox.Show("Bill này chưa có thông tin thuế suất (THUESUAT)! Vui lòng nhập thuế suất.", 
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    
                    // Load chi tiết bill gốc và tính số lượng đã trả từ các phiếu trả hàng trước
                    string query = @"SELECT 
                                    C.MASP, 
                                    S.TENSP, 
                                    S.DVTINH AS DVT, 
                                    ABS(C.SOLUONG) AS SLMUAGOC,
                                    S.DONGIABAN * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100) AS DONGIA,
                                    C.MAGG
                                    FROM CHITIETBILL C
                                    INNER JOIN SANPHAM S ON C.MASP = S.MASP
                                    LEFT JOIN GIAMGIA G ON C.MAGG = G.MAGG
                                    WHERE C.MASOBILL = @MaBill";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaBill", maBill);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dtTemp = new DataTable();
                    adapter.Fill(dtTemp);
                    
                    // Tính số lượng đã trả cho từng sản phẩm từ các bill trả (BT) liên quan
                    dtChiTiet.Clear();
                    foreach (DataRow row in dtTemp.Rows)
                    {
                        string masp = row["MASP"].ToString();
                        decimal slMuaGoc = Convert.ToDecimal(row["SLMUAGOC"]);
                        
                        // Tính tổng số đã trả từ các bill trả (BT) liên quan đến bill gốc này (trừ bill trả hiện tại nếu đang edit)
                        string querySLDaTra = @"SELECT ISNULL(SUM(ABS(CT.SOLUONG)), 0) AS SLDATRA
                                                FROM CHITIETBILL CT
                                                INNER JOIN DMBILL DB ON CT.MASOBILL = DB.MASOBILL
                                                INNER JOIN CHUNGTU CH ON CH.DIENGIAI LIKE '%Bill gốc: ' + @MaBill + '%'
                                                WHERE CT.MASP = @MaSP
                                                  AND DB.MASOBILL LIKE 'BT%'
                                                  AND CT.SOLUONG < 0
                                                  AND (DB.MASOBILL != @CurrentBillTra OR @CurrentBillTra = '')";
                        
                        SqlCommand cmdSLDaTra = new SqlCommand(querySLDaTra, conn);
                        cmdSLDaTra.Parameters.AddWithValue("@MaBill", maBill);
                        cmdSLDaTra.Parameters.AddWithValue("@MaSP", masp);
                        cmdSLDaTra.Parameters.AddWithValue("@CurrentBillTra", currentMaBillTra ?? "");
                        object resultSLDaTra = cmdSLDaTra.ExecuteScalar();
                        decimal slDaTra = resultSLDaTra != null && resultSLDaTra != DBNull.Value ? Convert.ToDecimal(resultSLDaTra) : 0;
                        
                        // Tính số lượng đã trả trong phiếu trả hàng hiện tại (nếu đang edit)
                        decimal slTraTrongPhieuHienTai = 0;
                        if (!string.IsNullOrEmpty(currentMaBillTra))
                        {
                            string querySLTraHienTai = @"SELECT ISNULL(ABS(SOLUONG), 0) 
                                                          FROM CHITIETBILL 
                                                          WHERE MASOBILL = @CurrentBillTra AND MASP = @MaSP AND SOLUONG < 0";
                            SqlCommand cmdSLTraHienTai = new SqlCommand(querySLTraHienTai, conn);
                            cmdSLTraHienTai.Parameters.AddWithValue("@CurrentBillTra", currentMaBillTra);
                            cmdSLTraHienTai.Parameters.AddWithValue("@MaSP", masp);
                            object resultSLTraHienTai = cmdSLTraHienTai.ExecuteScalar();
                            if (resultSLTraHienTai != null && resultSLTraHienTai != DBNull.Value)
                            {
                                slTraTrongPhieuHienTai = Convert.ToDecimal(resultSLTraHienTai);
                            }
                        }
                        
                        decimal slConLai = slMuaGoc - slDaTra; // Số lượng còn lại có thể trả (đã trừ các phiếu trả trước)
                        
                        // Chỉ hiển thị sản phẩm còn có thể trả (slConLai > 0) hoặc đang có trong phiếu trả hàng hiện tại
                        if (slConLai > 0 || slTraTrongPhieuHienTai > 0)
                        {
                            DataRow newRow = dtChiTiet.NewRow();
                            newRow["MASP"] = row["MASP"];
                            newRow["TENSP"] = row["TENSP"];
                            newRow["DVT"] = row["DVT"];
                            newRow["SLMUA"] = slConLai + slTraTrongPhieuHienTai; // Hiển thị số lượng còn lại + số đã trả trong phiếu hiện tại
                            newRow["SLTRA"] = slTraTrongPhieuHienTai; // Hiển thị số lượng đã trả trong phiếu hiện tại (nếu đang edit)
                            newRow["DONGIA"] = row["DONGIA"];
                            newRow["MAGG"] = row["MAGG"];
                            newRow["THANHTIEN"] = slTraTrongPhieuHienTai * Convert.ToDecimal(row["DONGIA"]);
                            dtChiTiet.Rows.Add(newRow);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết: " + ex.Message);
            }
        }

        private void dgvChiTiet_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // Tính lại thành tiền khi nhập SL trả
            if (e.RowIndex >= 0 && dgvChiTiet.Columns.Count > 0)
            {
                // Tìm index của cột SLTRA
                int sltraIndex = -1;
                for (int i = 0; i < dgvChiTiet.Columns.Count; i++)
                {
                    if (dgvChiTiet.Columns[i].Name == "SLTRA" || dgvChiTiet.Columns[i].HeaderText == "SLTRA")
                    {
                        sltraIndex = i;
                        break;
                    }
                }

                if (sltraIndex >= 0 && e.ColumnIndex == sltraIndex)
                {
                    DataGridViewRow row = dgvChiTiet.Rows[e.RowIndex];
                    
                    // Kiểm tra các cell có giá trị không
                    if (row.Cells["SLMUA"].Value != null && 
                        row.Cells["DONGIA"].Value != null)
                    {
                        decimal slMua = Convert.ToDecimal(row.Cells["SLMUA"].Value); // SLMUA ở đây là số lượng còn lại có thể trả
                        decimal slTra = 0;
                        if (row.Cells["SLTRA"].Value != null && row.Cells["SLTRA"].Value != DBNull.Value)
                        {
                            decimal.TryParse(row.Cells["SLTRA"].Value.ToString(), out slTra);
                        }
                        decimal donGia = Convert.ToDecimal(row.Cells["DONGIA"].Value);

                        // Validate số lượng trả
                        if (slTra < 0)
                        {
                            MessageBox.Show("Số lượng trả không được âm!");
                            row.Cells["SLTRA"].Value = 0;
                            row.Cells["THANHTIEN"].Value = 0;
                            CalculateTotal();
                            return;
                        }

                        if (slTra > slMua)
                        {
                            MessageBox.Show($"Số lượng trả ({slTra:N2}) không được lớn hơn số lượng còn lại có thể trả ({slMua:N2})!");
                            row.Cells["SLTRA"].Value = slMua; // Tự động set về số lượng tối đa
                            slTra = slMua;
                        }

                        row.Cells["THANHTIEN"].Value = slTra * donGia;
                        CalculateTotal();
                    }
                }
            }
        }

        private void CalculateTotal()
        {
            decimal thanhTienChuaVAT = 0;
            
            // Xóa dòng tổng cũ nếu có
            for (int i = dgvChiTiet.Rows.Count - 1; i >= 0; i--)
            {
                if (dgvChiTiet.Rows[i].Cells["MASP"].Value?.ToString() == "TONG")
                {
                    dgvChiTiet.Rows.RemoveAt(i);
                }
            }
            
            // Tính tổng
            foreach (DataGridViewRow row in dgvChiTiet.Rows)
            {
                if (row.Cells["THANHTIEN"].Value != null && row.Cells["MASP"].Value?.ToString() != "TONG")
                {
                    thanhTienChuaVAT += Convert.ToDecimal(row.Cells["THANHTIEN"].Value);
                }
            }
            
            decimal tienVAT = thanhTienChuaVAT * (vatPercent / 100);
            decimal tongTienSauVAT = thanhTienChuaVAT + tienVAT;
            
            // Luôn cập nhật textbox (ngay cả khi = 0)
            txtThanhTien.Text = thanhTienChuaVAT.ToString("N0");
            txtTienVAT.Text = tienVAT.ToString("N0");
            txtTongTien.Text = tongTienSauVAT.ToString("N0");
            
            // Chỉ thêm dòng tổng vào grid khi có giá trị > 0
            if (thanhTienChuaVAT > 0)
            {
                DataRow totalRow = dtChiTiet.NewRow();
                totalRow["MASP"] = "TONG";
                totalRow["TENSP"] = "TỔNG CỘNG";
                totalRow["DVT"] = "";
                totalRow["SLMUA"] = DBNull.Value;
                totalRow["SLTRA"] = DBNull.Value;
                totalRow["DONGIA"] = DBNull.Value;
                totalRow["MAGG"] = "";
                totalRow["THANHTIEN"] = tongTienSauVAT;
                dtChiTiet.Rows.Add(totalRow);
                
                // Format dòng tổng
                int lastRowIndex = dgvChiTiet.Rows.Count - 1;
                if (lastRowIndex >= 0)
                {
                    dgvChiTiet.Rows[lastRowIndex].DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(230, 240, 255);
                    dgvChiTiet.Rows[lastRowIndex].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
                    dgvChiTiet.Rows[lastRowIndex].ReadOnly = true;
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedMaBill))
            {
                MessageBox.Show("Vui lòng chọn bill!");
                return;
            }

            // Kiểm tra có SP nào được chọn trả không
            bool coSpTra = false;
            foreach (DataGridViewRow row in dgvChiTiet.Rows)
            {
                if (row.Cells["MASP"].Value?.ToString() != "TONG" && 
                    row.Cells["SLTRA"].Value != null && 
                    Convert.ToDecimal(row.Cells["SLTRA"].Value) > 0)
                {
                    coSpTra = true;
                    break;
                }
            }

            if (!coSpTra)
            {
                MessageBox.Show("Vui lòng nhập số lượng trả cho ít nhất một sản phẩm!");
                return;
            }

            // Tính toán lại tổng tiền trước khi lưu
            CalculateTotal();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlTransaction trans = conn.BeginTransaction();

                    try
                    {
                        // Parse tổng tiền - sau khi đã CalculateTotal() thì phải có giá trị
                        decimal tongTien = 0;
                        string cleanText = txtTongTien.Text.Replace(",", "").Replace(".", "").Trim();
                        if (!decimal.TryParse(cleanText, out tongTien) || tongTien <= 0)
                        {
                            MessageBox.Show("Tổng tiền không hợp lệ! Vui lòng kiểm tra lại số lượng trả.");
                            trans.Rollback();
                            return;
                        }
                        
                        // 1. Tạo bill trả hàng trong DMBILL (bill âm)
                        string maKH = GetMaKHFromBill(selectedMaBill, conn, trans);
                        string maNV = GetMaNVFromBill(selectedMaBill, conn, trans);
                        
                        if (!isEditMode)
                        {
                            // Tạo mã bill trả mới - Đảm bảo không trùng
                            int maxRetries = 100;
                            int retryCount = 0;
                            bool isUnique = false;
                            
                            while (!isUnique && retryCount < maxRetries)
                            {
                                string queryMaxBill = "SELECT MAX(CAST(SUBSTRING(MASOBILL, 3, LEN(MASOBILL)) AS INT)) FROM DMBILL WHERE MASOBILL LIKE 'BT%'";
                                SqlCommand cmdMaxBill = new SqlCommand(queryMaxBill, conn, trans);
                                object maxBillResult = cmdMaxBill.ExecuteScalar();
                                int nextBillNumber = (maxBillResult != DBNull.Value && maxBillResult != null) ? Convert.ToInt32(maxBillResult) + 1 : 1;
                                currentMaBillTra = "BT" + nextBillNumber.ToString("D6");
                                
                                // Kiểm tra mã có trùng không
                                string checkQuery = "SELECT COUNT(*) FROM DMBILL WHERE MASOBILL = @MaBill";
                                SqlCommand checkCmd = new SqlCommand(checkQuery, conn, trans);
                                checkCmd.Parameters.AddWithValue("@MaBill", currentMaBillTra);
                                int count = (int)checkCmd.ExecuteScalar();
                                
                                if (count == 0)
                                {
                                    isUnique = true;
                                }
                                else
                                {
                                    nextBillNumber++;
                                    retryCount++;
                                }
                            }
                            
                            if (!isUnique)
                            {
                                // Nếu không tìm được mã duy nhất, dùng timestamp
                                currentMaBillTra = "BT" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                            }
                            
                            // Insert DMBILL (không có TONGTIEN - tổng tiền lưu trong BUTTOAN.SOTIEN)
                            string queryDMBILL = @"INSERT INTO DMBILL (MASOBILL, NGAYLAPBILL, MAKH, MANV, MAPTTT, KHOASO)
                                                  VALUES (@MaSoBill, @NgayLapBill, @MaKH, @MaNV, NULL, 0)";
                            SqlCommand cmdDMBILL = new SqlCommand(queryDMBILL, conn, trans);
                            cmdDMBILL.Parameters.AddWithValue("@MaSoBill", currentMaBillTra);
                            cmdDMBILL.Parameters.AddWithValue("@NgayLapBill", dtpNgay.Value);
                            cmdDMBILL.Parameters.AddWithValue("@MaKH", maKH ?? (object)DBNull.Value);
                            cmdDMBILL.Parameters.AddWithValue("@MaNV", maNV ?? "NV001");
                            cmdDMBILL.ExecuteNonQuery();
                            
                            // Insert CHITIETBILL cho các SP trả
                            foreach (DataGridViewRow row in dgvChiTiet.Rows)
                            {
                                // Bỏ qua dòng tổng
                                if (row.Cells["MASP"].Value?.ToString() == "TONG")
                                    continue;
                                    
                                decimal slTra = 0;
                                if (row.Cells["SLTRA"].Value != null && row.Cells["SLTRA"].Value != DBNull.Value)
                                {
                                    slTra = Convert.ToDecimal(row.Cells["SLTRA"].Value);
                                }
                                
                                if (slTra > 0)
                                {
                                    string masp = row.Cells["MASP"].Value?.ToString();
                                    if (string.IsNullOrEmpty(masp))
                                        continue;
                                        
                                    string magg = row.Cells["MAGG"].Value?.ToString(); // Lấy mã giảm giá từ bill gốc
                                    
                                    // CHITIETBILL chỉ lưu SOLUONG và MAGG (không có DONGIA, THANHTIEN)
                                    string queryCTBILL = @"INSERT INTO CHITIETBILL (MASOBILL, MASP, SOLUONG, MAGG)
                                                          VALUES (@MaSoBill, @MaSP, @SoLuong, @MaGG)";
                                    SqlCommand cmdCTBILL = new SqlCommand(queryCTBILL, conn, trans);
                                    cmdCTBILL.Parameters.AddWithValue("@MaSoBill", currentMaBillTra);
                                    cmdCTBILL.Parameters.AddWithValue("@MaSP", masp);
                                    cmdCTBILL.Parameters.AddWithValue("@SoLuong", -slTra); // Số âm
                                    cmdCTBILL.Parameters.AddWithValue("@MaGG", string.IsNullOrEmpty(magg) ? (object)DBNull.Value : magg);
                                    cmdCTBILL.ExecuteNonQuery();
                                }
                            }
                        }
                        
                        // 2. Kiểm tra và thêm 'TH' vào LOAICT nếu chưa có
                        string checkLoaiCT = "SELECT COUNT(*) FROM LOAICT WHERE MALOAICT = 'TH'";
                        SqlCommand cmdCheckLoaiCT = new SqlCommand(checkLoaiCT, conn, trans);
                        int countLoaiCT = (int)cmdCheckLoaiCT.ExecuteScalar();
                        
                        if (countLoaiCT == 0)
                        {
                            // Thêm 'TH' vào LOAICT
                            string insertLoaiCT = @"INSERT INTO LOAICT (MALOAICT, TENCT, MOTA)
                                                   VALUES ('TH', N'Phiếu trả hàng', N'Phiếu trả hàng bán')";
                            SqlCommand cmdInsertLoaiCT = new SqlCommand(insertLoaiCT, conn, trans);
                            cmdInsertLoaiCT.ExecuteNonQuery();
                        }
                        
                        // 3. Lưu vào CHUNGTU với SOCT là số hiệu phiếu (PTH0001...)
                        string queryChungTu;
                        if (isEditMode)
                        {
                            // Update
                            queryChungTu = @"UPDATE CHUNGTU 
                                           SET NGAYCT = @NgayCT, SOCT = @SoCT, DIENGIAI = @DienGiai
                                           WHERE MACT = @MaCT AND MALOAICT = 'TH'";
                        }
                        else
                        {
                            // Insert
                            queryChungTu = @"INSERT INTO CHUNGTU (MACT, MALOAICT, NGAYCT, SOCT, DIENGIAI)
                                           VALUES (@MaCT, 'TH', @NgayCT, @SoCT, @DienGiai)";
                        }

                        SqlCommand cmdChungTu = new SqlCommand(queryChungTu, conn, trans);
                        cmdChungTu.Parameters.AddWithValue("@MaCT", currentMaPTH);
                        cmdChungTu.Parameters.AddWithValue("@NgayCT", dtpNgay.Value);
                        cmdChungTu.Parameters.AddWithValue("@SoCT", currentSOCT); // SOCT là số hiệu phiếu
                        cmdChungTu.Parameters.AddWithValue("@DienGiai", "Trả hàng - Bill gốc: " + selectedMaBill + " - Bill trả: " + currentMaBillTra + " - " + txtLyDo.Text);
                        cmdChungTu.ExecuteNonQuery();

                        // 4. Lấy THUESUAT từ bill gốc và tính tổng trước VAT, VAT, số lượng
                        decimal vatPercentBill = 0;
                        decimal tongTruocVAT = 0;
                        decimal tienVAT = 0;
                        decimal tongSoLuongTra = 0;
                        
                        // Lấy THUESUAT từ bill gốc
                        string queryThueSuat = "SELECT THUESUAT FROM DMBILL WHERE MASOBILL = @MaBill";
                        SqlCommand cmdThueSuat = new SqlCommand(queryThueSuat, conn, trans);
                        cmdThueSuat.Parameters.AddWithValue("@MaBill", selectedMaBill);
                        object resultThueSuat = cmdThueSuat.ExecuteScalar();
                        if (resultThueSuat != null && resultThueSuat != DBNull.Value)
                        {
                            vatPercentBill = Convert.ToDecimal(resultThueSuat);
                        }
                        else
                        {
                            // Nếu không có THUESUAT, sử dụng giá trị từ txtVAT
                            if (!string.IsNullOrWhiteSpace(txtVAT.Text))
                            {
                                decimal.TryParse(txtVAT.Text.Replace(",", ""), out vatPercentBill);
                            }
                            else
                            {
                                MessageBox.Show("Bill không có thông tin thuế suất (THUESUAT)! Vui lòng nhập thuế suất.", 
                                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                trans.Rollback();
                                return;
                            }
                        }
                        
                        // Tính tổng trước VAT và số lượng từ chi tiết trả
                        foreach (DataGridViewRow row in dgvChiTiet.Rows)
                        {
                            if (row.Cells["MASP"].Value?.ToString() != "TONG" && 
                                row.Cells["SLTRA"].Value != null && 
                                row.Cells["SLTRA"].Value != DBNull.Value)
                            {
                                decimal slTra = Convert.ToDecimal(row.Cells["SLTRA"].Value);
                                if (slTra > 0)
                                {
                                    tongSoLuongTra += slTra;
                                    decimal thanhTien = Convert.ToDecimal(row.Cells["THANHTIEN"].Value);
                                    tongTruocVAT += thanhTien;
                                }
                            }
                        }
                        
                        // Tính VAT
                        tienVAT = tongTruocVAT * vatPercentBill / 100;
                        decimal tongTienSauVAT = tongTruocVAT + tienVAT;
                        
                        // Kiểm tra tổng tiền sau VAT phải khớp với txtTongTien
                        if (Math.Abs(tongTienSauVAT - tongTien) > 0.01m)
                        {
                            tongTien = tongTienSauVAT; // Sử dụng giá trị tính toán
                        }

                        // 5. Lấy MATKCT từ TAIKHOANCT dựa trên MAKH (maKH đã được lấy ở trên)
                        string maTKCT = GetMaTKCT(conn, trans, maKH);
                        
                        // Nếu không tìm thấy MATKCT từ MAKH, lấy MATKCT đầu tiên
                        if (string.IsNullOrEmpty(maTKCT))
                        {
                            string queryFirstTKCT = "SELECT TOP 1 MATKCT FROM TAIKHOANCT ORDER BY MATKCT";
                            SqlCommand cmdFirstTKCT = new SqlCommand(queryFirstTKCT, conn, trans);
                            object firstResult = cmdFirstTKCT.ExecuteScalar();
                            if (firstResult != null && firstResult != DBNull.Value)
                            {
                                maTKCT = firstResult.ToString();
                            }
                            else
                            {
                                // Nếu vẫn không có, tạo MATKCT mặc định
                                maTKCT = "TKCT000";
                            }
                        }

                        // 6. Lưu vào BUTTOAN - Xóa BUTTOAN cũ nếu đang edit
                        if (isEditMode)
                        {
                            string queryDeleteBT = "DELETE FROM BUTTOAN WHERE MACT = @MaCT";
                            SqlCommand cmdDeleteBT = new SqlCommand(queryDeleteBT, conn, trans);
                            cmdDeleteBT.Parameters.AddWithValue("@MaCT", currentMaPTH);
                            cmdDeleteBT.ExecuteNonQuery();
                        }

                        // Lấy tài khoản từ combobox (mặc định: TK Nợ = 5212, TK Có = 131)
                        string tkNo = cboTKNo.SelectedValue?.ToString() ?? "5212";
                        string tkCo = cboTKCo.SelectedValue?.ToString() ?? "131";

                        // BUTTOAN 1: Nợ 5212 (Hàng bán bị trả lại) / Có 131 (Phải thu khách hàng) - Tổng trước VAT
                        string maBT1 = GenerateNewMaBT(conn, trans);
                        string queryBT1 = @"INSERT INTO BUTTOAN (MABT, MACT, MATKCT, NOIDUNG, TKNO01, TKCO01, SOLUONG, SOTIEN)
                                            VALUES (@MaBT, @MaCT, @MaTKCT, @NoiDung, @TKNo, @TKCo, @SoLuong, @SoTien)";
                        SqlCommand cmdBT1 = new SqlCommand(queryBT1, conn, trans);
                        cmdBT1.Parameters.AddWithValue("@MaBT", maBT1);
                        cmdBT1.Parameters.AddWithValue("@MaCT", currentMaPTH);
                        cmdBT1.Parameters.AddWithValue("@MaTKCT", maTKCT);
                        cmdBT1.Parameters.AddWithValue("@NoiDung", "Trả hàng - Tổng trước VAT - Bill: " + selectedMaBill);
                        cmdBT1.Parameters.AddWithValue("@TKNo", tkNo); // 5212 - Hàng bán bị trả lại
                        cmdBT1.Parameters.AddWithValue("@TKCo", tkCo); // 131 - Phải thu khách hàng
                        cmdBT1.Parameters.AddWithValue("@SoLuong", tongSoLuongTra);
                        cmdBT1.Parameters.AddWithValue("@SoTien", tongTruocVAT);
                        cmdBT1.ExecuteNonQuery();

                        // BUTTOAN 2: Nợ 3331 (Thuế GTGT phải nộp) / Có 511 (Doanh thu bán hàng) - Phần thuế bị giảm
                        if (tienVAT > 0)
                        {
                            string maBT2 = GenerateNewMaBT(conn, trans);
                            string queryBT2 = @"INSERT INTO BUTTOAN (MABT, MACT, MATKCT, NOIDUNG, TKNO01, TKCO01, SOLUONG, SOTIEN)
                                                VALUES (@MaBT, @MaCT, @MaTKCT, @NoiDung, @TKNo, @TKCo, @SoLuong, @SoTien)";
                            SqlCommand cmdBT2 = new SqlCommand(queryBT2, conn, trans);
                            cmdBT2.Parameters.AddWithValue("@MaBT", maBT2);
                            cmdBT2.Parameters.AddWithValue("@MaCT", currentMaPTH);
                            cmdBT2.Parameters.AddWithValue("@MaTKCT", maTKCT);
                            cmdBT2.Parameters.AddWithValue("@NoiDung", "Trả hàng - Thuế bị giảm - Bill: " + selectedMaBill);
                            cmdBT2.Parameters.AddWithValue("@TKNo", "3331"); // 3331 - Thuế GTGT phải nộp
                            cmdBT2.Parameters.AddWithValue("@TKCo", "511"); // 511 - Doanh thu bán hàng
                            cmdBT2.Parameters.AddWithValue("@SoLuong", tongSoLuongTra);
                            cmdBT2.Parameters.AddWithValue("@SoTien", tienVAT);
                            cmdBT2.ExecuteNonQuery();
                        }

                        trans.Commit();
                        MessageBox.Show(isEditMode ? "Cập nhật phiếu trả hàng thành công!" : "Lưu phiếu trả hàng thành công!");
                        isEditMode = false;
                        SetFormState(FormState.Saved);
                        LoadPhieuTraHang();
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
                MessageBox.Show("Lỗi lưu: " + ex.Message);
            }
        }

        private string GetMaKHFromBill(string maBill, SqlConnection conn, SqlTransaction trans)
        {
            string query = "SELECT MAKH FROM DMBILL WHERE MASOBILL = @MaBill";
            SqlCommand cmd = new SqlCommand(query, conn, trans);
            cmd.Parameters.AddWithValue("@MaBill", maBill);
            object result = cmd.ExecuteScalar();
            return result?.ToString();
        }

        private string GetMaNVFromBill(string maBill, SqlConnection conn, SqlTransaction trans)
        {
            string query = "SELECT MANV FROM DMBILL WHERE MASOBILL = @MaBill";
            SqlCommand cmd = new SqlCommand(query, conn, trans);
            cmd.Parameters.AddWithValue("@MaBill", maBill);
            object result = cmd.ExecuteScalar();
            return result?.ToString();
        }

        private string GetMaTKCT(SqlConnection conn, SqlTransaction trans, string maKH)
        {
            if (string.IsNullOrEmpty(maKH))
                return null;

            try
            {
                string query = "SELECT TOP 1 MATKCT FROM TAIKHOANCT WHERE MAKH = @MaKH";
                SqlCommand cmd = new SqlCommand(query, conn, trans);
                cmd.Parameters.AddWithValue("@MaKH", maKH);
                object result = cmd.ExecuteScalar();
                return result?.ToString();
            }
            catch
            {
                return null;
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
                return "BT" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
            }
        }

        private void btnGhiSo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaPTH))
            {
                MessageBox.Show("Vui lòng chọn phiếu trả hàng cần ghi sổ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isPosted)
            {
                MessageBox.Show("Phiếu trả hàng đã được ghi sổ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Lấy tổng tiền từ phiếu trả hàng
            decimal soTien = 0;
            if (!string.IsNullOrWhiteSpace(txtTongTien.Text))
            {
                string cleanText = txtTongTien.Text.Replace(",", "").Replace(".", "").Trim();
                decimal.TryParse(cleanText, out soTien);
            }

            if (soTien <= 0)
            {
                MessageBox.Show("Tổng tiền không hợp lệ! Vui lòng kiểm tra lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Ghi sổ đã được thực hiện khi lưu (tạo BUTTOAN)
            // Sau khi ghi sổ, hỏi có muốn lập phiếu chi không
            DialogResult result = MessageBox.Show(
                "Phiếu trả hàng đã được ghi sổ!\n\nBạn có muốn lập Phiếu Chi để hoàn tiền cho khách hàng không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Mở form Phiếu Chi với TK Nợ = 131, TK Có = 111/112 (cho chọn)
                FrPhieuChi frPhieuChi = new FrPhieuChi(currentMaPTH, true, soTien);
                frPhieuChi.ShowDialog(this);
            }
            else
            {
                MessageBox.Show("Ghi sổ thành công!\n\nBạn có thể lập Phiếu Chi sau từ menu 'Chứng từ' -> 'Phiếu Chi'.", 
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            isPosted = true;
            LoadPhieuTraHang();
            SetFormState(FormState.Saved);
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
                // Parse tổng tiền
                decimal tongTien = 0;
                string cleanText = txtTongTien.Text.Replace(",", "").Replace(".", "").Trim();
                if (!decimal.TryParse(cleanText, out tongTien) || tongTien <= 0)
                {
                    MessageBox.Show("Tổng tiền không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Lấy thông tin VAT
                decimal vatPercent = 0;
                if (!string.IsNullOrWhiteSpace(txtVAT.Text))
                {
                    decimal.TryParse(txtVAT.Text.Replace(",", ""), out vatPercent);
                }

                // Tính tổng thành tiền và tổng thuế
                decimal tongThanhTien = 0;
                decimal tongThue = 0;
                
                if (!string.IsNullOrEmpty(selectedMaBill))
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        // Lấy THUESUAT từ bill gốc
                        string queryThueSuat = "SELECT THUESUAT FROM DMBILL WHERE MASOBILL = @MaBill";
                        SqlCommand cmdThueSuat = new SqlCommand(queryThueSuat, conn);
                        cmdThueSuat.Parameters.AddWithValue("@MaBill", selectedMaBill);
                        object resultThueSuat = cmdThueSuat.ExecuteScalar();
                        if (resultThueSuat != null && resultThueSuat != DBNull.Value)
                        {
                            vatPercent = Convert.ToDecimal(resultThueSuat);
                        }
                    }
                }

                // Lấy chi tiết từ dgvChiTiet
                System.Collections.Generic.List<PhieuChiTietItem> chiTiet = new System.Collections.Generic.List<PhieuChiTietItem>();
                foreach (DataGridViewRow row in dgvChiTiet.Rows)
                {
                    if (row.Cells["MASP"].Value != null && row.Cells["MASP"].Value?.ToString() != "TONG")
                    {
                        decimal thanhTien = Convert.ToDecimal(row.Cells["THANHTIEN"].Value);
                        decimal tienVAT = thanhTien * vatPercent / 100;
                        decimal tongTienItem = thanhTien + tienVAT;
                        
                        tongThanhTien += thanhTien;
                        tongThue += tienVAT;
                        
                        chiTiet.Add(new PhieuChiTietItem
                        {
                            MaSP = row.Cells["MASP"].Value?.ToString(),
                            TenSP = row.Cells["TENSP"].Value?.ToString(),
                            DVT = row.Cells["DVT"].Value?.ToString(),
                            SoLuong = Convert.ToDecimal(row.Cells["SLTRA"].Value),
                            DonGia = Convert.ToDecimal(row.Cells["DONGIA"].Value),
                            ThanhTien = thanhTien,
                            ThueSuat = vatPercent,
                            TongTien = tongTienItem
                        });
                    }
                }

                // Lấy thông tin khách hàng từ database
                string tenKH = "";
                string diaChi = "";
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
                    DiaChi = string.IsNullOrEmpty(diaChi) ? "Công ty TNHH AEON Việt Nam" : diaChi,
                    LyDo = txtLyDo.Text,
                    SoTien = tongTien,
                    SoTienChu = PhieuInHelper.DocTienBangChu(tongTien),
                    TongThanhTien = tongThanhTien,
                    TongThue = tongThue,
                    ThueSuat = vatPercent,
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

        

        private void LoadPhieuTraHang()
        {
            // Load danh sách phiếu trả hàng
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT CT.MACT AS MAPTH, 
                                    CT.SOCT, 
                                    CT.NGAYCT AS NGAYPTH, 
                                    CT.DIENGIAI,
                                    ISNULL((SELECT TOP 1 ABS(BT.SOLUONG) 
                                            FROM BUTTOAN BT 
                                            WHERE BT.MACT = CT.MACT 
                                            AND BT.SOLUONG > 0), 0) AS SOLUONGTRA,
                                    ISNULL((SELECT TOP 1 ABS(BT.SOTIEN) 
                                            FROM BUTTOAN BT 
                                            WHERE BT.MACT = CT.MACT 
                                            AND BT.SOTIEN > 0), 0) AS SOTIEN,
                                    CASE WHEN EXISTS(SELECT 1 FROM CHUNGTU PN 
                                                     WHERE PN.MALOAICT = 'PN' 
                                                     AND PN.DIENGIAI LIKE '%PTH: ' + CT.MACT + '%') 
                                         THEN N'Đã nhập kho' 
                                         WHEN EXISTS(SELECT 1 FROM BUTTOAN BT WHERE BT.MACT = CT.MACT)
                                         THEN N'Đã ghi sổ'
                                         ELSE N'Chưa ghi sổ' END AS TRANGTHAI
                                    FROM CHUNGTU CT
                                    WHERE CT.MALOAICT = 'TH'
                                    ORDER BY CT.NGAYCT DESC";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvPhieuTraHang.DataSource = dt;
                    
                    // Format các cột
                    if (dgvPhieuTraHang.Columns["MAPTH"] != null)
                    {
                        dgvPhieuTraHang.Columns["MAPTH"].HeaderText = "Mã phiếu trả";
                    }
                    if (dgvPhieuTraHang.Columns["SOCT"] != null)
                    {
                        dgvPhieuTraHang.Columns["SOCT"].HeaderText = "Số chứng từ";
                    }
                    if (dgvPhieuTraHang.Columns["NGAYPTH"] != null)
                    {
                        dgvPhieuTraHang.Columns["NGAYPTH"].HeaderText = "Ngày trả";
                        dgvPhieuTraHang.Columns["NGAYPTH"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    }
                    if (dgvPhieuTraHang.Columns["DIENGIAI"] != null)
                    {
                        dgvPhieuTraHang.Columns["DIENGIAI"].HeaderText = "Diễn giải";
                    }
                    if (dgvPhieuTraHang.Columns["SOLUONGTRA"] != null)
                    {
                        dgvPhieuTraHang.Columns["SOLUONGTRA"].DefaultCellStyle.Format = "N0";
                        dgvPhieuTraHang.Columns["SOLUONGTRA"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        dgvPhieuTraHang.Columns["SOLUONGTRA"].HeaderText = "Số lượng trả";
                    }
                    if (dgvPhieuTraHang.Columns["SOTIEN"] != null)
                    {
                        dgvPhieuTraHang.Columns["SOTIEN"].DefaultCellStyle.Format = "N0";
                        dgvPhieuTraHang.Columns["SOTIEN"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        dgvPhieuTraHang.Columns["SOTIEN"].HeaderText = "Số tiền";
                    }
                    if (dgvPhieuTraHang.Columns["TRANGTHAI"] != null)
                    {
                        dgvPhieuTraHang.Columns["TRANGTHAI"].HeaderText = "Trạng thái";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách: " + ex.Message);
            }
        }

        private void dgvPhieuTraHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    currentMaPTH = dgvPhieuTraHang.Rows[e.RowIndex].Cells["MAPTH"].Value.ToString();
                    
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        
                        // Load thông tin phiếu trả hàng
                        string query = @"SELECT CT.MACT, CT.NGAYCT, CT.SOCT, CT.DIENGIAI,
                                        CASE WHEN EXISTS(SELECT 1 FROM BUTTOAN WHERE MACT = CT.MACT) THEN 1 ELSE 0 END AS DAGHISO
                                        FROM CHUNGTU CT
                                        WHERE CT.MACT = @MaCT";
                        
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@MaCT", currentMaPTH);
                        SqlDataReader reader = cmd.ExecuteReader();
                        
                        if (reader.Read())
                        {
                            txtMaPTH.Text = reader["MACT"].ToString();
                            currentSOCT = reader["SOCT"].ToString();
                            dtpNgay.Value = Convert.ToDateTime(reader["NGAYCT"]);
                            
                            string dienGiai = reader["DIENGIAI"].ToString();
                            // Trích xuất từ diễn giải (format: "Trả hàng - Bill gốc: XXX - Bill trả: BTxxxxxx - Lý do")
                            if (dienGiai.Contains(" - "))
                            {
                                string[] parts = dienGiai.Split(new[] { " - " }, StringSplitOptions.None);
                                if (parts.Length >= 4)
                                {
                                    selectedMaBill = parts[1].Replace("Bill gốc: ", "").Trim();
                                    currentMaBillTra = parts[2].Replace("Bill trả: ", "").Trim();
                                    txtLyDo.Text = parts[3].Trim();
                                }
                            }
                            
                            isPosted = Convert.ToBoolean(reader["DAGHISO"]);
                        }
                        reader.Close();
                        
                        // Tính tổng tiền từ BUTTOAN (tổng SOTIEN của các bút toán)
                        if (!string.IsNullOrEmpty(currentMaPTH))
                        {
                            string queryTongTien = "SELECT SUM(ABS(SOTIEN)) FROM BUTTOAN WHERE MACT = @MaCT";
                            SqlCommand cmdTongTien = new SqlCommand(queryTongTien, conn);
                            cmdTongTien.Parameters.AddWithValue("@MaCT", currentMaPTH);
                            object tongTienResult = cmdTongTien.ExecuteScalar();
                            if (tongTienResult != null && tongTienResult != DBNull.Value)
                            {
                                txtTongTien.Text = Convert.ToDecimal(tongTienResult).ToString("N0");
                            }
                        }
                        
                        // Load chi tiết sản phẩm từ bill trả (để xem đã trả gì)
                        if (!string.IsNullOrEmpty(currentMaBillTra))
                        {
                            LoadChiTietBillTra(currentMaBillTra);
                        }
                    }
                    
                    SetFormState(FormState.Saved);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải phiếu trả hàng: " + ex.Message);
                }
            }
        }

        private void SetFormState(FormState state)
        {
            // Quản lý trạng thái form
            switch (state)
            {
                case FormState.View:
                    grpTimKiem.Enabled = true;
                    grpThongTin.Enabled = false;
                    btnThem.Enabled = true;
                    btnLuu.Enabled = false;
                    btnSua.Enabled = false;
                    btnXoa.Enabled = false;
                    btnGhiSo.Enabled = false;
                    btnHuy.Enabled = false;
                    break;
                    
                case FormState.Add:
                case FormState.Edit:
                    grpTimKiem.Enabled = true;
                    grpThongTin.Enabled = true;
                    btnThem.Enabled = false;
                    btnLuu.Enabled = true;
                    btnSua.Enabled = false;
                    btnXoa.Enabled = false;
                    btnGhiSo.Enabled = false;
                    btnHuy.Enabled = true;
                    break;
                    
                case FormState.Saved:
                    grpTimKiem.Enabled = true;
                    grpThongTin.Enabled = false;
                    btnThem.Enabled = true;
                    btnLuu.Enabled = false;
                    btnSua.Enabled = true;
                    btnXoa.Enabled = true;
                    btnGhiSo.Enabled = !isPosted;
                    btnHuy.Enabled = false;
                    break;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Tạo mới phiếu trả hàng
            GenerateNewMaPTH();
            dtpNgay.Value = DateTime.Now;
            txtLyDo.Clear();
            txtThanhTien.Text = "0";
            txtTienVAT.Text = "0";
            txtTongTien.Text = "0";
            txtVAT.Text = vatPercent.ToString();
            dtChiTiet.Clear();
            selectedMaBill = "";
            currentMaBillTra = "";
            isPosted = false;
            isEditMode = false;
            SetFormState(FormState.Add);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaPTH))
            {
                MessageBox.Show("Vui lòng chọn phiếu trả hàng cần sửa!");
                return;
            }

            if (isPosted)
            {
                MessageBox.Show("Không thể sửa phiếu trả hàng đã ghi sổ!");
                return;
            }

            // Khi edit, load lại chi tiết từ bill gốc để tính số lượng còn lại có thể trả
            if (!string.IsNullOrEmpty(selectedMaBill))
            {
                LoadChiTietBill(selectedMaBill);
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

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa phiếu trả hàng " + currentMaPTH + "?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlTransaction trans = conn.BeginTransaction();

                        try
                        {
                            // Lấy mã bill trả từ CHUNGTU
                            string queryGetBillTra = "SELECT DIENGIAI FROM CHUNGTU WHERE MACT = @MaCT";
                            SqlCommand cmdGetBillTra = new SqlCommand(queryGetBillTra, conn, trans);
                            cmdGetBillTra.Parameters.AddWithValue("@MaCT", currentMaPTH);
                            string dienGiai = cmdGetBillTra.ExecuteScalar()?.ToString();
                            
                            string maBillTra = "";
                            if (!string.IsNullOrEmpty(dienGiai) && dienGiai.Contains("Bill trả:"))
                            {
                                string[] parts = dienGiai.Split(new[] { " - " }, StringSplitOptions.None);
                                if (parts.Length >= 3)
                                {
                                    maBillTra = parts[2].Replace("Bill trả: ", "").Trim();
                                }
                            }
                            
                            // Xóa CHITIETBILL trước
                            if (!string.IsNullOrEmpty(maBillTra))
                            {
                                string queryCTBILL = "DELETE FROM CHITIETBILL WHERE MASOBILL = @MaSoBill";
                                SqlCommand cmdCTBILL = new SqlCommand(queryCTBILL, conn, trans);
                                cmdCTBILL.Parameters.AddWithValue("@MaSoBill", maBillTra);
                                cmdCTBILL.ExecuteNonQuery();
                                
                                // Xóa DMBILL
                                string queryDMBILL = "DELETE FROM DMBILL WHERE MASOBILL = @MaSoBill";
                                SqlCommand cmdDMBILL = new SqlCommand(queryDMBILL, conn, trans);
                                cmdDMBILL.Parameters.AddWithValue("@MaSoBill", maBillTra);
                                cmdDMBILL.ExecuteNonQuery();
                            }
                            
                            // Xóa từ CHUNGTU
                            string query = "DELETE FROM CHUNGTU WHERE MACT = @MaCT AND MALOAICT = 'TH'";
                            SqlCommand cmd = new SqlCommand(query, conn, trans);
                            cmd.Parameters.AddWithValue("@MaCT", currentMaPTH);
                            cmd.ExecuteNonQuery();

                            trans.Commit();
                            MessageBox.Show("Xóa phiếu trả hàng thành công!");
                            
                            // Reset form
                            currentMaPTH = "";
                            txtMaPTH.Clear();
                            txtLyDo.Clear();
                            txtTongTien.Text = "0";
                            dtChiTiet.Clear();
                            selectedMaBill = "";
                            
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
            isEditMode = false;
            LoadPhieuTraHang();
            SetFormState(FormState.View);
        }

        private void LoadChiTietBillTra(string maBillTra)
        {
            // Load chi tiết từ bill trả (để xem lại đã trả gì)
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT C.MASP, S.TENSP, S.DVTINH AS DVT, 
                                    0 AS SLMUA, 
                                    ABS(C.SOLUONG) AS SLTRA, 
                                    S.DONGIABAN * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100) AS DONGIA,
                                    C.MAGG,
                                    ABS(C.SOLUONG) * S.DONGIABAN * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100) AS THANHTIEN
                                    FROM CHITIETBILL C
                                    INNER JOIN SANPHAM S ON C.MASP = S.MASP
                                    LEFT JOIN GIAMGIA G ON C.MAGG = G.MAGG
                                    WHERE C.MASOBILL = @MaBillTra";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaBillTra", maBillTra);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    dtChiTiet.Clear();
                    adapter.Fill(dtChiTiet);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết bill trả: " + ex.Message);
            }
        }

        private enum FormState { View, Add, Edit, Saved }
    }
}
