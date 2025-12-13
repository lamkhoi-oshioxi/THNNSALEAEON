using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    /// <summary>
    /// Form Phiếu Nhập Kho - Nhập lại hàng từ khách trả
    /// </summary>
    public partial class FrPhieuNhapKho : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;
        private string currentMaPN = "";
        private string selectedMaPTH = "";
        private string maBillGoc = ""; // Lưu mã hóa đơn bán hàng gốc (BH) để lưu vào SOCT
        private bool isPosted = false;
        private bool isEditMode = false;
        private DataTable dtChiTiet = new DataTable();
        private Dictionary<string, decimal> giaVonSanPham = new Dictionary<string, decimal>(); // Lưu giá vốn thực tế

        public FrPhieuNhapKho()
        {
            InitializeComponent();
        }

        private void FrPhieuNhapKho_Load(object sender, EventArgs e)
        {
            InitializeChiTietTable();
            LoadComboBoxes();
            LoadPhieuNhapKho();
            LoadKho();
            GenerateNewMaPN();
            SetFormState(FormState.View);
            
            // Đăng ký events
            dgvPhieuNhap.CellClick += dgvPhieuNhap_CellClick;
            dgvPhieuTraHang.CellClick += dgvPhieuTraHang_CellClick;
            dgvPhieuTraHang.CellDoubleClick += dgvPhieuTraHang_CellDoubleClick;
        }

        private void InitializeChiTietTable()
        {
            dtChiTiet.Columns.Add("MASP", typeof(string));
            dtChiTiet.Columns.Add("TENSP", typeof(string));
            dtChiTiet.Columns.Add("DVT", typeof(string));
            dtChiTiet.Columns.Add("SLTRA", typeof(decimal));
            dtChiTiet.Columns.Add("SLNHAP", typeof(decimal));
            dtChiTiet.Columns.Add("DONGIABAN", typeof(decimal)); // Giá bán (tham khảo)
            dtChiTiet.Columns.Add("GIAVON", typeof(decimal)); // Giá vốn thực tế
            dtChiTiet.Columns.Add("THANHTIEN", typeof(decimal));

            dgvChiTiet.DataSource = dtChiTiet;
            
            // Chỉ cho phép edit SLNHAP và GIAVON
            dgvChiTiet.ReadOnly = false;
            dgvChiTiet.Columns["MASP"].ReadOnly = true;
            dgvChiTiet.Columns["TENSP"].ReadOnly = true;
            dgvChiTiet.Columns["DVT"].ReadOnly = true;
            dgvChiTiet.Columns["SLTRA"].ReadOnly = true;
            dgvChiTiet.Columns["DONGIABAN"].ReadOnly = true;
            dgvChiTiet.Columns["SLNHAP"].ReadOnly = false; // Cho phép edit
            dgvChiTiet.Columns["GIAVON"].ReadOnly = false; // Cho phép edit
            dgvChiTiet.Columns["THANHTIEN"].ReadOnly = true;
            
            // Set header text
            dgvChiTiet.Columns["MASP"].HeaderText = "Mã SP";
            dgvChiTiet.Columns["TENSP"].HeaderText = "Tên SP";
            dgvChiTiet.Columns["DVT"].HeaderText = "ĐVT";
            dgvChiTiet.Columns["SLTRA"].HeaderText = "SL trả";
            dgvChiTiet.Columns["SLNHAP"].HeaderText = "SL nhập";
            dgvChiTiet.Columns["DONGIABAN"].HeaderText = "Giá bán";
            dgvChiTiet.Columns["GIAVON"].HeaderText = "Giá vốn";
            dgvChiTiet.Columns["THANHTIEN"].HeaderText = "Thành tiền";
            
            dgvChiTiet.CellValueChanged += dgvChiTiet_CellValueChanged;
            dgvChiTiet.CellEndEdit += dgvChiTiet_CellEndEdit;
            dgvChiTiet.DataBindingComplete += dgvChiTiet_DataBindingComplete;
        }

        private void SetupChiTietColumns()
        {
            if (dgvChiTiet.Columns.Count == 0) return;
            
            // Chỉ cho phép edit SLNHAP và GIAVON
            if (dgvChiTiet.Columns["MASP"] != null)
                dgvChiTiet.Columns["MASP"].ReadOnly = true;
            if (dgvChiTiet.Columns["TENSP"] != null)
                dgvChiTiet.Columns["TENSP"].ReadOnly = true;
            if (dgvChiTiet.Columns["DVT"] != null)
                dgvChiTiet.Columns["DVT"].ReadOnly = true;
            if (dgvChiTiet.Columns["SLTRA"] != null)
                dgvChiTiet.Columns["SLTRA"].ReadOnly = true;
            if (dgvChiTiet.Columns["DONGIABAN"] != null)
                dgvChiTiet.Columns["DONGIABAN"].ReadOnly = true;
            if (dgvChiTiet.Columns["SLNHAP"] != null)
                dgvChiTiet.Columns["SLNHAP"].ReadOnly = false; // Cho phép edit
            if (dgvChiTiet.Columns["GIAVON"] != null)
                dgvChiTiet.Columns["GIAVON"].ReadOnly = false; // Cho phép edit
            if (dgvChiTiet.Columns["THANHTIEN"] != null)
                dgvChiTiet.Columns["THANHTIEN"].ReadOnly = true;
            
            // Set header text
            if (dgvChiTiet.Columns["MASP"] != null)
                dgvChiTiet.Columns["MASP"].HeaderText = "Mã SP";
            if (dgvChiTiet.Columns["TENSP"] != null)
                dgvChiTiet.Columns["TENSP"].HeaderText = "Tên SP";
            if (dgvChiTiet.Columns["DVT"] != null)
                dgvChiTiet.Columns["DVT"].HeaderText = "ĐVT";
            if (dgvChiTiet.Columns["SLTRA"] != null)
                dgvChiTiet.Columns["SLTRA"].HeaderText = "SL trả";
            if (dgvChiTiet.Columns["SLNHAP"] != null)
                dgvChiTiet.Columns["SLNHAP"].HeaderText = "SL nhập";
            if (dgvChiTiet.Columns["DONGIABAN"] != null)
                dgvChiTiet.Columns["DONGIABAN"].HeaderText = "Giá bán";
            if (dgvChiTiet.Columns["GIAVON"] != null)
                dgvChiTiet.Columns["GIAVON"].HeaderText = "Giá vốn";
            if (dgvChiTiet.Columns["THANHTIEN"] != null)
                dgvChiTiet.Columns["THANHTIEN"].HeaderText = "Thành tiền";
        }

        private void FormatChiTietColumns()
        {
            if (dgvChiTiet.Columns.Count == 0) return;
            
            // Format các cột tiền và số lượng
            if (dgvChiTiet.Columns["DONGIABAN"] != null)
            {
                dgvChiTiet.Columns["DONGIABAN"].DefaultCellStyle.Format = "N0";
                dgvChiTiet.Columns["DONGIABAN"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvChiTiet.Columns["GIAVON"] != null)
            {
                dgvChiTiet.Columns["GIAVON"].DefaultCellStyle.Format = "N0";
                dgvChiTiet.Columns["GIAVON"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvChiTiet.Columns["THANHTIEN"] != null)
            {
                dgvChiTiet.Columns["THANHTIEN"].DefaultCellStyle.Format = "N0";
                dgvChiTiet.Columns["THANHTIEN"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvChiTiet.Columns["SLTRA"] != null)
            {
                dgvChiTiet.Columns["SLTRA"].DefaultCellStyle.Format = "N0";
                dgvChiTiet.Columns["SLTRA"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvChiTiet.Columns["SLNHAP"] != null)
            {
                dgvChiTiet.Columns["SLNHAP"].DefaultCellStyle.Format = "N0";
                dgvChiTiet.Columns["SLNHAP"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void dgvChiTiet_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // Trigger calculation sau khi edit xong
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                string columnName = dgvChiTiet.Columns[e.ColumnIndex].Name;
                if (columnName == "SLNHAP" || columnName == "GIAVON")
                {
                    CalculateTotal();
                }
            }
        }

        private void dgvChiTiet_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // Setup lại các cột
            SetupChiTietColumns();
            
            // Format lại các cột sau khi bind data
            if (dgvChiTiet.Columns["SLNHAP"] != null)
            {
                dgvChiTiet.Columns["SLNHAP"].DefaultCellStyle.Format = "N0";
                dgvChiTiet.Columns["SLNHAP"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvChiTiet.Columns["SLTRA"] != null)
            {
                dgvChiTiet.Columns["SLTRA"].DefaultCellStyle.Format = "N0";
                dgvChiTiet.Columns["SLTRA"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvChiTiet.Columns["DONGIABAN"] != null)
            {
                dgvChiTiet.Columns["DONGIABAN"].DefaultCellStyle.Format = "N0";
                dgvChiTiet.Columns["DONGIABAN"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvChiTiet.Columns["GIAVON"] != null)
            {
                dgvChiTiet.Columns["GIAVON"].DefaultCellStyle.Format = "N0";
                dgvChiTiet.Columns["GIAVON"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvChiTiet.Columns["THANHTIEN"] != null)
            {
                dgvChiTiet.Columns["THANHTIEN"].DefaultCellStyle.Format = "N0";
                dgvChiTiet.Columns["THANHTIEN"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void GenerateNewMaPN()
        {
            try
            {
                // Sử dụng ChungTuHelper để sinh mã Phiếu Nhập Kho tự động
                // Format: PN + DDMMYY + 3 số tăng dần (VD: PN211124001)
                currentMaPN = ChungTuHelper.SinhMaChungTu("PN", dtpNgay.Value);
                txtMaPN.Text = currentMaPN;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sinh mã Phiếu Nhập Kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // TK Nợ - Load tất cả tài khoản từ TAIKHOANC1 và C2, thêm 156, 155 nếu chưa có
                    string queryTKNo = @"SELECT DISTINCT MATK, MATK + ' - ' + TENTK AS DISPLAY 
                                        FROM (
                                            SELECT MATKC1 AS MATK, TENTKC1 AS TENTK FROM TAIKHOANC1
                                            UNION
                                            SELECT MATKC2 AS MATK, TENTKC2 AS TENTK FROM TAIKHOANC2
                                            UNION
                                            SELECT '156' AS MATK, N'Hàng hóa' AS TENTK
                                            UNION
                                            SELECT '155' AS MATK, N'Thành phẩm' AS TENTK
                                        ) AS TK
                                        ORDER BY MATK";
                    SqlDataAdapter adapterTKNo = new SqlDataAdapter(queryTKNo, conn);
                    DataTable dtTKNo = new DataTable();
                    adapterTKNo.Fill(dtTKNo);
                    cboTKNo.DataSource = dtTKNo;
                    cboTKNo.DisplayMember = "DISPLAY";
                    cboTKNo.ValueMember = "MATK";
                    
                    // Mặc định chọn 156 (Hàng hóa)
                    try
                    {
                        cboTKNo.SelectedValue = "156";
                    }
                    catch
                    {
                        if (cboTKNo.Items.Count > 0) cboTKNo.SelectedIndex = 0;
                    }

                    // TK Có - Load tất cả tài khoản từ TAIKHOANC1 và C2, thêm 632 nếu chưa có
                    string queryTKCo = @"SELECT DISTINCT MATK, MATK + ' - ' + TENTK AS DISPLAY 
                                        FROM (
                                            SELECT MATKC1 AS MATK, TENTKC1 AS TENTK FROM TAIKHOANC1
                                            UNION
                                            SELECT MATKC2 AS MATK, TENTKC2 AS TENTK FROM TAIKHOANC2
                                            UNION
                                            SELECT '632' AS MATK, N'Giá vốn hàng bán' AS TENTK
                                        ) AS TK
                                        ORDER BY MATK";
                    SqlDataAdapter adapterTKCo = new SqlDataAdapter(queryTKCo, conn);
                    DataTable dtTKCo = new DataTable();
                    adapterTKCo.Fill(dtTKCo);
                    cboTKCo.DataSource = dtTKCo;
                    cboTKCo.DisplayMember = "DISPLAY";
                    cboTKCo.ValueMember = "MATK";
                    
                    // Mặc định chọn 632 (Giá vốn hàng bán)
                    try
                    {
                        cboTKCo.SelectedValue = "632";
                    }
                    catch
                    {
                        if (cboTKCo.Items.Count > 0) cboTKCo.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu tài khoản: " + ex.Message);
            }
        }

        private void LoadKho()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT MAKHO, MAKHO + ' - ' + TENKHO AS TENKHO FROM KHOHANG ORDER BY MAKHO";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    cboKho.DataSource = dt;
                    cboKho.DisplayMember = "TENKHO";
                    cboKho.ValueMember = "MAKHO";
                    
                    if (cboKho.Items.Count > 0) cboKho.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách kho: " + ex.Message);
            }
        }

        private void btnTimPhieuTra_Click(object sender, EventArgs e)
        {
            // Tìm phiếu trả hàng chưa nhập kho
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT CT.MACT AS MAPTH, 
                                    CT.NGAYCT AS NGAYTRA, 
                                    CT.SOCT,
                                    ISNULL((SELECT TOP 1 ABS(BT.SOTIEN) 
                                            FROM BUTTOAN BT 
                                            WHERE BT.MACT = CT.MACT 
                                            AND BT.SOTIEN > 0), 0) AS SOTIEN,
                                    ISNULL((SELECT TOP 1 ABS(BT.SOLUONG) 
                                            FROM BUTTOAN BT 
                                            WHERE BT.MACT = CT.MACT 
                                            AND BT.SOLUONG > 0), 0) AS SOLUONGTRA,
                                    CT.DIENGIAI,
                                    CASE 
                                        WHEN EXISTS(SELECT 1 FROM CHUNGTU PN WHERE PN.MALOAICT = 'PN' AND PN.DIENGIAI LIKE '%PTH: ' + CT.MACT + '%')
                                             AND EXISTS(SELECT 1 FROM BUTTOAN BT WHERE BT.MACT IN (SELECT MACT FROM CHUNGTU WHERE MALOAICT = 'PN' AND DIENGIAI LIKE '%PTH: ' + CT.MACT + '%'))
                                        THEN N'Đã nhập kho'
                                        WHEN EXISTS(SELECT 1 FROM BUTTOAN BT WHERE BT.MACT = CT.MACT) 
                                        THEN N'Đã ghi sổ - Chưa nhập kho'
                                        ELSE N'Chưa ghi sổ' 
                                    END AS TRANGTHAI
                                    FROM CHUNGTU CT
                                    WHERE CT.MALOAICT = 'TH'
                                    AND CT.NGAYCT BETWEEN @TuNgay AND @DenNgay";

                    if (!string.IsNullOrWhiteSpace(txtMaPhieuTra.Text))
                    {
                        query += " AND CT.MACT LIKE @MaPTH";
                    }

                    query += " ORDER BY CT.NGAYCT DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                    cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date.AddDays(1));

                    if (!string.IsNullOrWhiteSpace(txtMaPhieuTra.Text))
                        cmd.Parameters.AddWithValue("@MaPTH", "%" + txtMaPhieuTra.Text + "%");

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvPhieuTraHang.DataSource = dt;
                    
                    // Format columns
                    if (dgvPhieuTraHang.Columns["MAPTH"] != null)
                        dgvPhieuTraHang.Columns["MAPTH"].HeaderText = "Mã phiếu trả";
                    if (dgvPhieuTraHang.Columns["NGAYTRA"] != null)
                    {
                        dgvPhieuTraHang.Columns["NGAYTRA"].HeaderText = "Ngày trả";
                        dgvPhieuTraHang.Columns["NGAYTRA"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    }
                    if (dgvPhieuTraHang.Columns["SOCT"] != null)
                        dgvPhieuTraHang.Columns["SOCT"].HeaderText = "Số CT";
                    if (dgvPhieuTraHang.Columns["SOTIEN"] != null)
                    {
                        dgvPhieuTraHang.Columns["SOTIEN"].HeaderText = "Số tiền";
                        dgvPhieuTraHang.Columns["SOTIEN"].DefaultCellStyle.Format = "N0";
                        dgvPhieuTraHang.Columns["SOTIEN"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                    if (dgvPhieuTraHang.Columns["SOLUONGTRA"] != null)
                    {
                        dgvPhieuTraHang.Columns["SOLUONGTRA"].HeaderText = "Số lượng";
                        dgvPhieuTraHang.Columns["SOLUONGTRA"].DefaultCellStyle.Format = "N0";
                        dgvPhieuTraHang.Columns["SOLUONGTRA"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                    if (dgvPhieuTraHang.Columns["DIENGIAI"] != null)
                        dgvPhieuTraHang.Columns["DIENGIAI"].HeaderText = "Diễn giải";
                    if (dgvPhieuTraHang.Columns["TRANGTHAI"] != null)
                        dgvPhieuTraHang.Columns["TRANGTHAI"].HeaderText = "Trạng thái";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void dgvPhieuTraHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    selectedMaPTH = dgvPhieuTraHang.Rows[e.RowIndex].Cells["MAPTH"].Value.ToString();
                    txtMaPhieuTraChon.Text = selectedMaPTH;
                    
                    // Nếu form đang ở trạng thái View, tự động chuyển sang Add để có thể nhập kho
                    if (!grpThongTin.Enabled)
                    {
                        btnThem_Click(sender, e);
                    }
                    
                    // Tự động set TK Nợ = 156, TK Có = 632 khi chọn phiếu trả hàng
                    SetTaiKhoanMacDinh();
                    
                    // Load chi tiết sản phẩm từ phiếu trả hàng
                    LoadChiTietPhieuTra(selectedMaPTH);
                    
                    CalculateTotal();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi chọn phiếu trả: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvPhieuTraHang_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    // Kiểm tra nếu form đang ở trạng thái View thì chuyển sang Add
                    if (!grpThongTin.Enabled)
                    {
                        // Chuyển sang trạng thái Add để có thể chọn phiếu trả hàng
                        btnThem_Click(sender, e);
                    }
                    
                    selectedMaPTH = dgvPhieuTraHang.Rows[e.RowIndex].Cells["MAPTH"].Value.ToString();
                    txtMaPhieuTraChon.Text = selectedMaPTH;
                    
                    // Tự động set TK Nợ = 156, TK Có = 632 khi chọn phiếu trả hàng
                    SetTaiKhoanMacDinh();
                    
                    // Load chi tiết sản phẩm từ phiếu trả hàng
                    LoadChiTietPhieuTra(selectedMaPTH);
                    
                    CalculateTotal();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải chi tiết phiếu trả: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SetTaiKhoanMacDinh()
        {
            // Tự động set TK Nợ = 156 (Hàng hóa), TK Có = 632 (Giá vốn hàng bán)
            try
            {
                cboTKNo.SelectedValue = "156";
            }
            catch
            {
                // Nếu không có 156, thử 155
                try
                {
                    cboTKNo.SelectedValue = "155";
                }
                catch
                {
                    if (cboTKNo.Items.Count > 0) cboTKNo.SelectedIndex = 0;
                }
            }
            
            try
            {
                cboTKCo.SelectedValue = "632";
            }
            catch
            {
                if (cboTKCo.Items.Count > 0) cboTKCo.SelectedIndex = 0;
            }
        }

        private void LoadChiTietPhieuTra(string maPTH)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    string maBillTra = ""; // Bill trả (bill âm - BT...)
                    maBillGoc = ""; // Reset maBillGoc
                    
                    // Cách 1: Lấy từ DIENGIAI của CHUNGTU
                    string queryBill = "SELECT DIENGIAI, SOCT FROM CHUNGTU WHERE MACT = @MaPTH";
                    SqlCommand cmdBill = new SqlCommand(queryBill, conn);
                    cmdBill.Parameters.AddWithValue("@MaPTH", maPTH);
                    using (SqlDataReader reader = cmdBill.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string dienGiai = reader["DIENGIAI"] != DBNull.Value ? reader["DIENGIAI"].ToString() : "";
                            string soct = reader["SOCT"] != DBNull.Value ? reader["SOCT"].ToString() : "";
                            
                            if (!string.IsNullOrEmpty(dienGiai))
                            {
                                // Thử nhiều format khác nhau
                                // Format 1: "Trả hàng - Bill gốc: XXX - Bill trả: YYY - Lý do..."
                                // Format 2: "Trả hàng - Bill trả: YYY - Bill gốc: XXX - Lý do..."
                                // Format 3: "Bill trả: YYY" hoặc "Bill tra: YYY"
                                
                                string[] patterns = new[] { "Bill trả: ", "Bill tra: ", "Bill trả:", "Bill tra:", "Bill Trả: " };
                                foreach (string pattern in patterns)
                                {
                                    if (dienGiai.Contains(pattern) && string.IsNullOrEmpty(maBillTra))
                                    {
                                        int start = dienGiai.IndexOf(pattern) + pattern.Length;
                                        // Tìm ký tự kết thúc
                                        int end = dienGiai.Length;
                                        int end1 = dienGiai.IndexOf(" - ", start);
                                        int end2 = dienGiai.IndexOf("\n", start);
                                        int end3 = dienGiai.IndexOf("\r", start);
                                        
                                        if (end1 > start) end = Math.Min(end, end1);
                                        if (end2 > start) end = Math.Min(end, end2);
                                        if (end3 > start) end = Math.Min(end, end3);
                                        
                                        if (end > start)
                                        {
                                            maBillTra = dienGiai.Substring(start, end - start).Trim();
                                            // Làm sạch: loại bỏ khoảng trắng, dấu phẩy, dấu chấm ở cuối
                                            maBillTra = maBillTra.TrimEnd(' ', ',', '.', '-', ';');
                                            break;
                                        }
                                    }
                                }
                                
                                // Tìm Bill gốc
                                string[] patternsGoc = new[] { "Bill gốc: ", "Bill goc: ", "Bill gốc:", "Bill goc:" };
                                foreach (string pattern in patternsGoc)
                                {
                                    if (dienGiai.Contains(pattern) && string.IsNullOrEmpty(maBillGoc))
                                    {
                                        int start = dienGiai.IndexOf(pattern) + pattern.Length;
                                        int end = dienGiai.Length;
                                        int end1 = dienGiai.IndexOf(" - ", start);
                                        int end2 = dienGiai.IndexOf("\n", start);
                                        int end3 = dienGiai.IndexOf("\r", start);
                                        
                                        if (end1 > start) end = Math.Min(end, end1);
                                        if (end2 > start) end = Math.Min(end, end2);
                                        if (end3 > start) end = Math.Min(end, end3);
                                        
                                        if (end > start)
                                        {
                                            maBillGoc = dienGiai.Substring(start, end - start).Trim();
                                            maBillGoc = maBillGoc.TrimEnd(' ', ',', '.', '-', ';');
                                            break;
                                        }
                                    }
                                }
                            }
                            
                            // Cách 2: Nếu không tìm thấy trong DIENGIAI, thử dùng SOCT nếu nó là mã bill
                            if (string.IsNullOrEmpty(maBillTra) && !string.IsNullOrEmpty(soct))
                            {
                                if (soct.StartsWith("BT") || soct.StartsWith("BL") || soct.StartsWith("BH") || soct.StartsWith("H"))
                                {
                                    // Kiểm tra xem SOCT có phải là bill trả không (số lượng âm trong CHITIETBILL)
                                    string checkBill = "SELECT COUNT(*) FROM CHITIETBILL WHERE MASOBILL = @MaBill AND SOLUONG < 0";
                                    SqlCommand cmdCheck = new SqlCommand(checkBill, conn);
                                    cmdCheck.Parameters.AddWithValue("@MaBill", soct);
                                    int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                                    if (count > 0)
                                    {
                                        maBillTra = soct;
                                    }
                                }
                            }
                        }
                        reader.Close();
                    }
                    
                    // Cách 3: Tìm từ BUTTOAN NOIDUNG
                    if (string.IsNullOrEmpty(maBillTra))
                    {
                        string queryBT = @"SELECT NOIDUNG FROM BUTTOAN 
                                          WHERE MACT = @MaPTH 
                                          AND (NOIDUNG LIKE '%Bill:%' OR NOIDUNG LIKE '%Bill trả:%' OR NOIDUNG LIKE '%BT%' OR NOIDUNG LIKE '%BL%')";
                        SqlCommand cmdBT = new SqlCommand(queryBT, conn);
                        cmdBT.Parameters.AddWithValue("@MaPTH", maPTH);
                        using (SqlDataReader btReader = cmdBT.ExecuteReader())
                        {
                            while (btReader.Read() && string.IsNullOrEmpty(maBillTra))
                            {
                                string noiDungBT = btReader["NOIDUNG"].ToString();
                                
                                // Tìm mã bill trong NOIDUNG với nhiều format khác nhau
                                // Ưu tiên các pattern cụ thể trước
                                string[] patterns = { "Bill: ", "Bill trả: ", "Bill tra: ", "Bill gốc: ", "Bill goc: " };
                                bool found = false;
                                
                                foreach (string pattern in patterns)
                                {
                                    if (noiDungBT.Contains(pattern) && !found)
                                    {
                                        int start = noiDungBT.IndexOf(pattern) + pattern.Length;
                                        // Tìm ký tự kết thúc (khoảng trắng, dấu -, hoặc ký tự đặc biệt)
                                        int end = noiDungBT.Length;
                                        // Giới hạn tìm trong 30 ký tự đầu tiên sau pattern để tránh lấy nhầm
                                        int maxLen = Math.Min(start + 30, noiDungBT.Length);
                                        for (int i = start; i < maxLen; i++)
                                        {
                                            char c = noiDungBT[i];
                                            if (c == ' ' || c == '-' || c == '\n' || c == '\r' || c == ',' || c == '.' || c == ';')
                                            {
                                                end = i;
                                                break;
                                            }
                                        }
                                        
                                        if (end > start)
                                        {
                                            string tempBill = noiDungBT.Substring(start, end - start).Trim();
                                            tempBill = tempBill.TrimEnd(' ', ',', '.', '-', ';');
                                            
                                            // Kiểm tra xem có phải là bill trả không (có số lượng âm trong CHITIETBILL)
                                            if (!string.IsNullOrEmpty(tempBill) && (tempBill.StartsWith("BT") || tempBill.StartsWith("BL") || tempBill.StartsWith("BH") || tempBill.StartsWith("H")))
                                            {
                                                string checkBill = "SELECT COUNT(*) FROM CHITIETBILL WHERE MASOBILL = @MaBill AND SOLUONG < 0";
                                                SqlCommand cmdCheck = new SqlCommand(checkBill, conn);
                                                cmdCheck.Parameters.AddWithValue("@MaBill", tempBill);
                                                int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                                                if (count > 0)
                                                {
                                                    maBillTra = tempBill;
                                                    found = true;
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                }
                                
                                // Nếu chưa tìm thấy, thử tìm các mã bill pattern trong NOIDUNG (BTxxx, BLxxx, BHxxx)
                                if (!found)
                                {
                                    System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex(@"\b(BT|BL|BH|H)\d+\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                                    System.Text.RegularExpressions.MatchCollection matches = regex.Matches(noiDungBT);
                                    foreach (System.Text.RegularExpressions.Match match in matches)
                                    {
                                        string tempBill = match.Value.ToUpper();
                                        // Kiểm tra xem có phải là bill trả không
                                        string checkBill = "SELECT COUNT(*) FROM CHITIETBILL WHERE MASOBILL = @MaBill AND SOLUONG < 0";
                                        SqlCommand cmdCheck = new SqlCommand(checkBill, conn);
                                        cmdCheck.Parameters.AddWithValue("@MaBill", tempBill);
                                        int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                                        if (count > 0)
                                        {
                                            maBillTra = tempBill;
                                            break;
                                        }
                                    }
                                }
                            }
                            btReader.Close();
                        }
                    }
                    
                    // Cách 4: Tìm từ tất cả các bill có số lượng âm và liên kết với PTH qua BUTTOAN
                    if (string.IsNullOrEmpty(maBillTra))
                    {
                        // Lấy tất cả các bill có số lượng âm trong CHITIETBILL
                        string queryAllBills = @"SELECT DISTINCT MASOBILL FROM CHITIETBILL WHERE SOLUONG < 0";
                        SqlCommand cmdAllBills = new SqlCommand(queryAllBills, conn);
                        using (SqlDataReader billReader = cmdAllBills.ExecuteReader())
                        {
                            while (billReader.Read() && string.IsNullOrEmpty(maBillTra))
                            {
                                string tempBill = billReader["MASOBILL"].ToString();
                                // Kiểm tra xem bill này có liên quan đến PTH không qua BUTTOAN
                                string checkBT = @"SELECT COUNT(*) FROM BUTTOAN 
                                                  WHERE MACT = @MaPTH 
                                                  AND (NOIDUNG LIKE '%' + @MaBill + '%' OR NOIDUNG LIKE '%Bill%')";
                                SqlCommand cmdCheckBT = new SqlCommand(checkBT, conn);
                                cmdCheckBT.Parameters.AddWithValue("@MaPTH", maPTH);
                                cmdCheckBT.Parameters.AddWithValue("@MaBill", tempBill);
                                int count = Convert.ToInt32(cmdCheckBT.ExecuteScalar());
                                if (count > 0)
                                {
                                    maBillTra = tempBill;
                                    break;
                                }
                            }
                            billReader.Close();
                        }
                    }
                    
                    // Hiển thị mã bill trả và bill gốc
                    if (!string.IsNullOrEmpty(maBillGoc) && !string.IsNullOrEmpty(maBillTra))
                        txtMaBill.Text = "Gốc: " + maBillGoc + " / Trả: " + maBillTra;
                    else if (!string.IsNullOrEmpty(maBillTra))
                        txtMaBill.Text = "Trả: " + maBillTra;
                    else
                        txtMaBill.Text = "";
                    
                    if (!string.IsNullOrEmpty(maBillTra))
                    {
                        // Load chi tiết từ CHITIETBILL của bill trả (số lượng âm)
                        // Lấy giá vốn từ DONGIAVON trong bảng SANPHAM
                        string query = @"SELECT 
                                        C.MASP, 
                                        S.TENSP, 
                                        S.DVTINH AS DVT, 
                                        ABS(C.SOLUONG) AS SLTRA, 
                                        ABS(C.SOLUONG) AS SLNHAP,
                                        S.DONGIABAN AS DONGIABAN,
                                        -- Lấy giá vốn từ DONGIAVON, nếu NULL thì dùng 70% giá bán
                                        ISNULL(S.DONGIAVON, S.DONGIABAN * 0.7) AS GIAVON,
                                        (ABS(C.SOLUONG) * ISNULL(S.DONGIAVON, S.DONGIABAN * 0.7)) AS THANHTIEN
                                        FROM CHITIETBILL C
                                        INNER JOIN SANPHAM S ON C.MASP = S.MASP
                                        WHERE C.MASOBILL = @MaBill
                                        AND C.SOLUONG < 0
                                        ORDER BY S.TENSP";
                        
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@MaBill", maBillTra);
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        
                        // Clear và fill lại dtChiTiet
                        dtChiTiet.Clear();
                        adapter.Fill(dtChiTiet);
                        
                        // Lưu giá vốn vào dictionary
                        giaVonSanPham.Clear();
                        foreach (DataRow row in dtChiTiet.Rows)
                        {
                            string masp = row["MASP"].ToString();
                            decimal giavon = Convert.ToDecimal(row["GIAVON"]);
                            giaVonSanPham[masp] = giavon;
                        }
                        
                        // Đảm bảo DataGridView được refresh
                        dgvChiTiet.DataSource = null;
                        dgvChiTiet.DataSource = dtChiTiet;
                        
                        // Setup lại các cột sau khi fill dữ liệu
                        SetupChiTietColumns();
                        
                        // Format các cột
                        FormatChiTietColumns();
                        
                        // Tính tổng tiền ngay sau khi load xong
                        CalculateTotal();
                    }
                    else
                    {
                        // Không tìm thấy bill trả sau khi đã thử cả 3 cách
                        MessageBox.Show("Không tìm thấy thông tin bill trả hàng từ phiếu PTH: " + maPTH + 
                            "\n\nĐã thử tìm theo:\n" +
                            "1. DIENGIAI có chứa 'Bill trả: XXX'\n" +
                            "2. SOCT có phải là mã bill (BT, BL, BH...)\n" +
                            "3. BUTTOAN có NOIDUNG chứa thông tin bill\n\n" +
                            "Vui lòng kiểm tra lại dữ liệu phiếu trả hàng.", 
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        dtChiTiet.Clear();
                        dgvChiTiet.DataSource = null;
                        dgvChiTiet.DataSource = dtChiTiet;
                        SetupChiTietColumns();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết: " + ex.Message + "\n\nStack trace: " + ex.StackTrace, 
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvChiTiet_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // Tính lại thành tiền khi nhập SL nhập hoặc thay đổi giá vốn
            if (e.RowIndex >= 0 && (e.ColumnIndex == dgvChiTiet.Columns["SLNHAP"].Index || 
                e.ColumnIndex == dgvChiTiet.Columns["GIAVON"].Index))
            {
                DataGridViewRow row = dgvChiTiet.Rows[e.RowIndex];
                
                if (row.Cells["SLTRA"].Value == null || row.Cells["SLNHAP"].Value == null || 
                    row.Cells["GIAVON"].Value == null)
                    return;
                    
                decimal slTra = Convert.ToDecimal(row.Cells["SLTRA"].Value);
                decimal slNhap = Convert.ToDecimal(row.Cells["SLNHAP"].Value);
                decimal giaVon = Convert.ToDecimal(row.Cells["GIAVON"].Value);

                if (slNhap > slTra)
                {
                    MessageBox.Show("Số lượng nhập không được lớn hơn số lượng trả!");
                    row.Cells["SLNHAP"].Value = slTra;
                    return;
                }
                
                if (slNhap < 0)
                {
                    MessageBox.Show("Số lượng nhập phải lớn hơn 0!");
                    row.Cells["SLNHAP"].Value = 0;
                    return;
                }
                
                if (giaVon < 0)
                {
                    MessageBox.Show("Giá vốn phải lớn hơn 0!");
                    return;
                }

                row.Cells["THANHTIEN"].Value = slNhap * giaVon;
                
                // Cập nhật giá vốn vào dictionary
                string masp = row.Cells["MASP"].Value.ToString();
                giaVonSanPham[masp] = giaVon;
                
                CalculateTotal();
            }
        }

        private void CalculateTotal()
        {
            decimal tongTien = 0;
            foreach (DataGridViewRow row in dgvChiTiet.Rows)
            {
                if (row.Cells["THANHTIEN"].Value != null)
                {
                    tongTien += Convert.ToDecimal(row.Cells["THANHTIEN"].Value);
                }
            }
            txtTongTien.Text = tongTien.ToString("N0");
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedMaPTH))
            {
                MessageBox.Show("Vui lòng chọn phiếu trả hàng!");
                return;
            }

            if (cboKho.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn kho nhập!");
                return;
            }

            // Kiểm tra có SP nào được nhập không
            bool coSpNhap = false;
            foreach (DataGridViewRow row in dgvChiTiet.Rows)
            {
                if (row.Cells["SLNHAP"].Value != null && Convert.ToDecimal(row.Cells["SLNHAP"].Value) > 0)
                {
                    coSpNhap = true;
                    break;
                }
            }

            if (!coSpNhap)
            {
                MessageBox.Show("Vui lòng nhập số lượng nhập cho ít nhất một sản phẩm!");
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
                        decimal tongTien = decimal.Parse(txtTongTien.Text.Replace(",", ""));
                        
                        // Tính tổng số lượng nhập
                        decimal tongSoLuong = 0;
                        foreach (DataGridViewRow row in dgvChiTiet.Rows)
                        {
                            if (row.Cells["SLNHAP"].Value != null)
                            {
                                tongSoLuong += Convert.ToDecimal(row.Cells["SLNHAP"].Value);
                            }
                        }
                        
                        string queryChungTu;
                        if (isEditMode)
                        {
                            // Update
                            queryChungTu = @"UPDATE CHUNGTU 
                                           SET NGAYCT = @NgayCT, SOCT = @SoCT, DIENGIAI = @DienGiai
                                           WHERE MACT = @MaCT AND MALOAICT = 'PN'";
                        }
                        else
                        {
                            // Insert
                            queryChungTu = @"INSERT INTO CHUNGTU (MACT, MALOAICT, NGAYCT, SOCT, DIENGIAI)
                                           VALUES (@MaCT, 'PN', @NgayCT, @SoCT, @DienGiai)";
                        }

                        SqlCommand cmdChungTu = new SqlCommand(queryChungTu, conn, trans);
                        cmdChungTu.Parameters.AddWithValue("@MaCT", currentMaPN);
                        cmdChungTu.Parameters.AddWithValue("@NgayCT", dtpNgay.Value);
                        // Lưu mã hóa đơn bán hàng gốc (BH) vào SOCT
                        cmdChungTu.Parameters.AddWithValue("@SoCT", string.IsNullOrEmpty(maBillGoc) ? "" : maBillGoc);
                        string dienGiai = "Nhập kho từ PTH: " + selectedMaPTH + " - Kho: " + cboKho.Text + " - " + txtGhiChu.Text;
                        cmdChungTu.Parameters.AddWithValue("@DienGiai", dienGiai);
                        cmdChungTu.ExecuteNonQuery();

                        // Tạo BUTTOAN tổng để lưu số lượng và tiền (chưa ghi sổ)
                        // Khi ghi sổ sẽ xóa BUTTOAN tổng này và tạo BUTTOAN chi tiết cho từng sản phẩm
                        string tkNo = cboTKNo.SelectedValue?.ToString() ?? "156";
                        string tkCo = cboTKCo.SelectedValue?.ToString() ?? "632";
                        
                        // Tìm MATKCT từ TAIKHOANCT
                        string queryMATKCT = @"SELECT TOP 1 MATKCT FROM TAIKHOANCT 
                                              WHERE MATKC1 = @TKNo AND MATKC2 = @TKCo";
                        SqlCommand cmdMATKCT = new SqlCommand(queryMATKCT, conn, trans);
                        cmdMATKCT.Parameters.AddWithValue("@TKNo", tkNo);
                        cmdMATKCT.Parameters.AddWithValue("@TKCo", tkCo);
                        object matkctResult = cmdMATKCT.ExecuteScalar();
                        
                        string matkct;
                        if (matkctResult == null)
                        {
                            // Fallback: lấy MATKCT đầu tiên
                            string queryFallback = "SELECT TOP 1 MATKCT FROM TAIKHOANCT";
                            SqlCommand cmdFallback = new SqlCommand(queryFallback, conn, trans);
                            matkct = cmdFallback.ExecuteScalar()?.ToString() ?? "";
                        }
                        else
                        {
                            matkct = matkctResult.ToString();
                        }
                        
                        // Xóa BUTTOAN chi tiết cũ nếu có (khi sửa)
                        string queryDeleteBT = "DELETE FROM BUTTOAN WHERE MACT = @MaCT";
                        SqlCommand cmdDeleteBT = new SqlCommand(queryDeleteBT, conn, trans);
                        cmdDeleteBT.Parameters.AddWithValue("@MaCT", currentMaPN);
                        cmdDeleteBT.ExecuteNonQuery();
                        
                        // Tạo BUTTOAN chi tiết cho từng sản phẩm (chưa ghi sổ)
                        // Format NOIDUNG: "Nhập kho từ trả hàng - MASP:SP001 - Tên SP"
                        if (!string.IsNullOrEmpty(matkct))
                        {
                            foreach (DataGridViewRow row in dgvChiTiet.Rows)
                            {
                                if (row.Cells["SLNHAP"].Value == null || 
                                    Convert.ToDecimal(row.Cells["SLNHAP"].Value) <= 0)
                                    continue;
                                
                                string masp = row.Cells["MASP"].Value.ToString();
                                string tensp = row.Cells["TENSP"].Value.ToString();
                                decimal slNhap = Convert.ToDecimal(row.Cells["SLNHAP"].Value);
                                decimal giaVon = Convert.ToDecimal(row.Cells["GIAVON"].Value);
                                decimal thanhTien = slNhap * giaVon;
                                
                                string maButToan = GenerateNewMaBT(conn, trans);
                                string queryButToan = @"INSERT INTO BUTTOAN 
                                    (MABT, MACT, MATKCT, NOIDUNG, TKNO01, TKCO01, SOTIEN, SOLUONG)
                                    VALUES (@MaBT, @MaCT, @MATKCT, @NoiDung, @TKNo, @TKCo, @SoTien, @SoLuong)";
                                
                                SqlCommand cmdButToan = new SqlCommand(queryButToan, conn, trans);
                                cmdButToan.Parameters.AddWithValue("@MaBT", maButToan);
                                cmdButToan.Parameters.AddWithValue("@MaCT", currentMaPN);
                                cmdButToan.Parameters.AddWithValue("@MATKCT", matkct);
                                cmdButToan.Parameters.AddWithValue("@NoiDung", $"Nhập kho từ trả hàng - MASP:{masp} - {tensp}");
                                cmdButToan.Parameters.AddWithValue("@TKNo", tkNo);
                                cmdButToan.Parameters.AddWithValue("@TKCo", tkCo);
                                cmdButToan.Parameters.AddWithValue("@SoTien", thanhTien);
                                cmdButToan.Parameters.AddWithValue("@SoLuong", slNhap);
                                cmdButToan.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                        MessageBox.Show(isEditMode ? "Cập nhật phiếu nhập kho thành công!" : "Lưu phiếu nhập kho thành công!");
                        isEditMode = false;
                        SetFormState(FormState.Saved);
                        LoadPhieuNhapKho();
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

        private void btnGhiSo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaPN))
            {
                MessageBox.Show("Vui lòng lưu phiếu nhập kho trước khi ghi sổ!");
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
                        // Tìm MATKCT từ TAIKHOANCT dựa trên TK Nợ và TK Có
                        string tkNo = cboTKNo.SelectedValue?.ToString();
                        string tkCo = cboTKCo.SelectedValue?.ToString();
                        
                        string queryMATKCT = @"SELECT TOP 1 MATKCT FROM TAIKHOANCT 
                                              WHERE MATKC1 = @TKNo AND MATKC2 = @TKCo";
                        SqlCommand cmdMATKCT = new SqlCommand(queryMATKCT, conn, trans);
                        cmdMATKCT.Parameters.AddWithValue("@TKNo", tkNo);
                        cmdMATKCT.Parameters.AddWithValue("@TKCo", tkCo);
                        object matkctResult = cmdMATKCT.ExecuteScalar();
                        
                        string matkct;
                        if (matkctResult == null)
                        {
                            // Fallback: lấy MATKCT đầu tiên
                            string queryFallback = "SELECT TOP 1 MATKCT FROM TAIKHOANCT";
                            SqlCommand cmdFallback = new SqlCommand(queryFallback, conn, trans);
                            matkct = cmdFallback.ExecuteScalar()?.ToString();
                        }
                        else
                        {
                            matkct = matkctResult.ToString();
                        }

                        decimal tongTien = decimal.Parse(txtTongTien.Text.Replace(",", ""));
                        string maKho = cboKho.SelectedValue?.ToString();
                        
                        // BUTTOAN chi tiết đã được tạo khi lưu, chỉ cần cập nhật tồn kho
                        // BUTTOAN cho PTH đã được tạo trong FrPhieuTraHang_Template.cs khi lưu
                        // Không cần tạo lại ở đây
                        
                        // CẬP NHẬT TỒN KHO cho từng sản phẩm
                        int stt = 0;
                        foreach (DataGridViewRow row in dgvChiTiet.Rows)
                        {
                            if (row.Cells["SLNHAP"].Value == null || 
                                Convert.ToDecimal(row.Cells["SLNHAP"].Value) <= 0)
                                continue;
                                
                            stt++;
                            string masp = row.Cells["MASP"].Value.ToString();
                            string tensp = row.Cells["TENSP"].Value.ToString();
                            decimal slNhap = Convert.ToDecimal(row.Cells["SLNHAP"].Value);
                            decimal giaVon = Convert.ToDecimal(row.Cells["GIAVON"].Value);
                            // Cập nhật Tồn hàng (bảng TONHANG với SLTON là CHAR)
                            string queryCheckTon = "SELECT SLTON FROM TONHANG WHERE MAKHO = @MaKho AND MASP = @MaSP";
                            SqlCommand cmdCheckTon = new SqlCommand(queryCheckTon, conn, trans);
                            cmdCheckTon.Parameters.AddWithValue("@MaKho", maKho);
                            cmdCheckTon.Parameters.AddWithValue("@MaSP", masp);
                            object tonResult = cmdCheckTon.ExecuteScalar();
                            
                            if (tonResult != null && tonResult != DBNull.Value)
                            {
                                // Cập nhật tồn hiện tại
                                decimal tonHienTai = 0;
                                decimal.TryParse(tonResult.ToString(), out tonHienTai);
                                decimal tonMoi = tonHienTai + slNhap;
                                
                                string queryUpdateTon = @"UPDATE TONHANG 
                                                         SET SLTON = @SLTon 
                                                         WHERE MAKHO = @MaKho AND MASP = @MaSP";
                                SqlCommand cmdUpdateTon = new SqlCommand(queryUpdateTon, conn, trans);
                                cmdUpdateTon.Parameters.AddWithValue("@SLTon", tonMoi.ToString());
                                cmdUpdateTon.Parameters.AddWithValue("@MaKho", maKho);
                                cmdUpdateTon.Parameters.AddWithValue("@MaSP", masp);
                                cmdUpdateTon.ExecuteNonQuery();
                            }
                            else
                            {
                                // Tạo mới tồn kho
                                string queryInsertTon = @"INSERT INTO TONHANG (MAKHO, MASP, SLTON) 
                                                         VALUES (@MaKho, @MaSP, @SLTon)";
                                SqlCommand cmdInsertTon = new SqlCommand(queryInsertTon, conn, trans);
                                cmdInsertTon.Parameters.AddWithValue("@MaKho", maKho);
                                cmdInsertTon.Parameters.AddWithValue("@MaSP", masp);
                                cmdInsertTon.Parameters.AddWithValue("@SLTon", slNhap.ToString());
                                cmdInsertTon.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                        MessageBox.Show($"Ghi sổ thành công!\n- Phiếu nhập kho: {currentMaPN}\n- Đã tạo {stt} bút toán (Nợ 156/155 / Có 632 - Nhập kho giá vốn)\n- Đã cập nhật tồn kho cho {stt} sản phẩm", 
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        isPosted = true;
                        SetFormState(FormState.Saved);
                        LoadPhieuNhapKho();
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

        private void LoadPhieuNhapKho()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT CT.MACT AS MAPN, 
                                    CT.NGAYCT AS NGAYNHAP, 
                                    CT.SOCT,
                                    ISNULL((SELECT SUM(ABS(BT.SOTIEN)) FROM BUTTOAN BT WHERE BT.MACT = CT.MACT), 0) AS TONGTIEN,
                                    ISNULL((SELECT SUM(ABS(BT.SOLUONG)) FROM BUTTOAN BT WHERE BT.MACT = CT.MACT), 0) AS SOLUONGNHAP,
                                    CT.DIENGIAI,
                                    CASE WHEN EXISTS(SELECT 1 FROM BUTTOAN BT WHERE BT.MACT = CT.MACT) 
                                         THEN N'Đã lưu - Chưa ghi sổ' 
                                         ELSE N'Chưa lưu' END AS TRANGTHAI
                                    FROM CHUNGTU CT
                                    WHERE CT.MALOAICT = 'PN'
                                    ORDER BY CT.NGAYCT DESC";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvPhieuNhap.DataSource = dt;
                    
                    // Format columns
                    if (dgvPhieuNhap.Columns["MAPN"] != null)
                        dgvPhieuNhap.Columns["MAPN"].HeaderText = "Mã phiếu nhập";
                    if (dgvPhieuNhap.Columns["NGAYNHAP"] != null)
                    {
                        dgvPhieuNhap.Columns["NGAYNHAP"].HeaderText = "Ngày nhập";
                        dgvPhieuNhap.Columns["NGAYNHAP"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    }
                    if (dgvPhieuNhap.Columns["SOCT"] != null)
                        dgvPhieuNhap.Columns["SOCT"].HeaderText = "Số chứng từ";
                    if (dgvPhieuNhap.Columns["TONGTIEN"] != null)
                    {
                        dgvPhieuNhap.Columns["TONGTIEN"].HeaderText = "Tổng tiền";
                        dgvPhieuNhap.Columns["TONGTIEN"].DefaultCellStyle.Format = "N0";
                        dgvPhieuNhap.Columns["TONGTIEN"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                    if (dgvPhieuNhap.Columns["SOLUONGNHAP"] != null)
                    {
                        dgvPhieuNhap.Columns["SOLUONGNHAP"].HeaderText = "Số lượng nhập";
                        dgvPhieuNhap.Columns["SOLUONGNHAP"].DefaultCellStyle.Format = "N0";
                        dgvPhieuNhap.Columns["SOLUONGNHAP"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                    if (dgvPhieuNhap.Columns["DIENGIAI"] != null)
                        dgvPhieuNhap.Columns["DIENGIAI"].HeaderText = "Diễn giải";
                    if (dgvPhieuNhap.Columns["TRANGTHAI"] != null)
                        dgvPhieuNhap.Columns["TRANGTHAI"].HeaderText = "Trạng thái";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách: " + ex.Message);
            }
        }

        private void dgvPhieuNhap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    currentMaPN = dgvPhieuNhap.Rows[e.RowIndex].Cells["MAPN"].Value.ToString();
                    
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        
                        string query = @"SELECT CT.MACT, CT.NGAYCT, CT.SOCT, CT.DIENGIAI,
                                        CASE WHEN EXISTS(SELECT 1 FROM BUTTOAN WHERE MACT = CT.MACT) THEN 1 ELSE 0 END AS DAGHISO
                                        FROM CHUNGTU CT
                                        WHERE CT.MACT = @MaCT";
                        
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@MaCT", currentMaPN);
                        SqlDataReader reader = cmd.ExecuteReader();
                        
                        if (reader.Read())
                        {
                            txtMaPN.Text = reader["MACT"].ToString();
                            dtpNgay.Value = Convert.ToDateTime(reader["NGAYCT"]);
                            
                            // Load SOCT (mã hóa đơn bán hàng gốc)
                            string soCT = reader["SOCT"]?.ToString() ?? "";
                            
                            string dienGiai = reader["DIENGIAI"].ToString();
                            if (dienGiai.Contains("PTH: "))
                            {
                                string[] parts = dienGiai.Split(new[] { "PTH: ", " -" }, StringSplitOptions.None);
                                if (parts.Length >= 2)
                                {
                                    selectedMaPTH = parts[1].Trim();
                                    txtMaPhieuTraChon.Text = selectedMaPTH;
                                }
                            }
                            
                            // Extract ghi chú
                            if (dienGiai.Contains(" - "))
                            {
                                int lastDash = dienGiai.LastIndexOf(" - ");
                                if (lastDash > 0)
                                {
                                    txtGhiChu.Text = dienGiai.Substring(lastDash + 3).Trim();
                                }
                            }
                            
                            isPosted = Convert.ToBoolean(reader["DAGHISO"]);
                            
                            // Extract kho từ DIENGIAI (format: "Nhập kho từ PTH: ... - Kho: ... - ...")
                            if (dienGiai.Contains("Kho: "))
                            {
                                int khoStart = dienGiai.IndexOf("Kho: ") + 5;
                                int khoEnd = dienGiai.IndexOf(" - ", khoStart);
                                if (khoEnd > khoStart)
                                {
                                    string tenKho = dienGiai.Substring(khoStart, khoEnd - khoStart).Trim();
                                    // Tìm mã kho từ tên kho
                                    for (int i = 0; i < cboKho.Items.Count; i++)
                                    {
                                        DataRowView row = cboKho.Items[i] as DataRowView;
                                        if (row != null && row["TENKHO"].ToString().Contains(tenKho))
                                        {
                                            cboKho.SelectedIndex = i;
                                            break;
                                        }
                                    }
                                }
                            }
                            
                            // Load lại chi tiết để lấy maBillGoc và số lượng nhập đã lưu
                            if (!string.IsNullOrEmpty(selectedMaPTH))
                            {
                                LoadChiTietPhieuTra(selectedMaPTH);
                                // Load số lượng nhập từ BUTTOAN nếu đã lưu
                                LoadSoLuongNhapTuButToan(currentMaPN, conn);
                                CalculateTotal();
                            }
                            else
                            {
                                // Nếu không có selectedMaPTH, thử load trực tiếp từ BUTTOAN
                                LoadChiTietTuButToan(currentMaPN, conn);
                                CalculateTotal();
                            }
                        }
                        reader.Close();
                    }
                    
                    SetFormState(FormState.Saved);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải phiếu nhập: " + ex.Message);
                }
            }
        }

        private void SetFormState(FormState state)
        {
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
                    dgvChiTiet.ReadOnly = false; // Cho phép sửa
                    btnThem.Enabled = false;
                    btnLuu.Enabled = true;
                    btnSua.Enabled = false;
                    btnXoa.Enabled = false;
                    btnGhiSo.Enabled = false;
                    btnHuy.Enabled = true;
                    break;
                    
                case FormState.Saved:
                    grpTimKiem.Enabled = true;
                    grpThongTin.Enabled = true; // Cho phép xem chi tiết
                    btnThem.Enabled = true;
                    btnLuu.Enabled = false;
                    btnSua.Enabled = true;
                    btnXoa.Enabled = true;
                    btnGhiSo.Enabled = !isPosted;
                    btnHuy.Enabled = false;
                    // Disable các control nhập liệu nhưng vẫn cho phép xem
                    dgvChiTiet.ReadOnly = true; // Chỉ cho xem, không cho sửa
                    break;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            GenerateNewMaPN();
            dtpNgay.Value = DateTime.Now;
            txtGhiChu.Clear();
            txtTongTien.Text = "0";
            dtChiTiet.Clear();
            giaVonSanPham.Clear();
            selectedMaPTH = "";
            maBillGoc = "";
            txtMaPhieuTraChon.Clear();
            txtMaBill.Clear();
            isPosted = false;
            isEditMode = false;
            SetFormState(FormState.Add);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaPN))
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập kho cần sửa!");
                return;
            }

            if (isPosted)
            {
                MessageBox.Show("Không thể sửa phiếu nhập kho đã ghi sổ!");
                return;
            }

            isEditMode = true;
            SetFormState(FormState.Edit);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaPN))
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập kho cần xóa!");
                return;
            }

            if (isPosted)
            {
                MessageBox.Show("Không thể xóa phiếu nhập kho đã ghi sổ!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa phiếu nhập kho " + currentMaPN + "?",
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
                            string query = "DELETE FROM CHUNGTU WHERE MACT = @MaCT AND MALOAICT = 'PN'";
                            SqlCommand cmd = new SqlCommand(query, conn, trans);
                            cmd.Parameters.AddWithValue("@MaCT", currentMaPN);
                            cmd.ExecuteNonQuery();

                            trans.Commit();
                            MessageBox.Show("Xóa phiếu nhập kho thành công!");
                            
                            currentMaPN = "";
                            txtMaPN.Clear();
                            txtGhiChu.Clear();
                            txtTongTien.Text = "0";
                            dtChiTiet.Clear();
                            
                            LoadPhieuNhapKho();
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
            LoadPhieuNhapKho();
            SetFormState(FormState.View);
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaPN))
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập kho cần in!");
                return;
            }

            try
            {
                decimal tongTien = decimal.Parse(txtTongTien.Text.Replace(",", ""));
                
                // Lấy chi tiết từ dgvChiTiet
                System.Collections.Generic.List<PhieuChiTietItem> chiTiet = new System.Collections.Generic.List<PhieuChiTietItem>();
                foreach (DataGridViewRow row in dgvChiTiet.Rows)
                {
                    if (row.Cells["MASP"].Value != null)
                    {
                        chiTiet.Add(new PhieuChiTietItem
                        {
                            MaSP = row.Cells["MASP"].Value.ToString(),
                            TenSP = row.Cells["TENSP"].Value.ToString(),
                            DVT = row.Cells["DVT"].Value.ToString(),
                            SoLuong = Convert.ToDecimal(row.Cells["SLNHAP"].Value),
                            DonGia = Convert.ToDecimal(row.Cells["GIAVON"].Value),
                            ThanhTien = Convert.ToDecimal(row.Cells["THANHTIEN"].Value)
                        });
                    }
                }

                PhieuData data = new PhieuData
                {
                    MaPhieu = currentMaPN,
                    NgayLap = dtpNgay.Value,
                    NguoiGiao = "Khách hàng trả",
                    TenKho = cboKho.Text,
                    LyDo = txtGhiChu.Text,
                    SoTien = tongTien,
                    SoTienChu = PhieuInHelper.DocTienBangChu(tongTien),
                    ChiTiet = chiTiet.ToArray()
                };

                PhieuInHelper printHelper = new PhieuInHelper("PN", data);
                printHelper.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in phiếu: " + ex.Message);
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

        private void LoadChiTietTuButToan(string maPN, SqlConnection conn)
        {
            try
            {
                // Load toàn bộ chi tiết từ BUTTOAN
                // Format NOIDUNG: "Nhập kho từ trả hàng - MASP:SP001 - Tên SP"
                string query = @"SELECT BT.NOIDUNG, BT.SOLUONG, BT.SOTIEN
                                FROM BUTTOAN BT
                                WHERE BT.MACT = @MaCT 
                                AND BT.NOIDUNG LIKE 'Nhập kho từ trả hàng - MASP:%'";
                
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaCT", maPN);
                SqlDataReader reader = cmd.ExecuteReader();
                
                dtChiTiet.Clear();
                
                while (reader.Read())
                {
                    string noiDung = reader["NOIDUNG"].ToString();
                    decimal slNhap = Convert.ToDecimal(reader["SOLUONG"]);
                    decimal soTien = Convert.ToDecimal(reader["SOTIEN"]);
                    
                    // Parse MASP từ NOIDUNG: "Nhập kho từ trả hàng - MASP:SP001 - Tên SP"
                    string masp = "";
                    if (noiDung.Contains("MASP:"))
                    {
                        int start = noiDung.IndexOf("MASP:") + 5;
                        int end = noiDung.IndexOf(" - ", start);
                        if (end > start)
                        {
                            masp = noiDung.Substring(start, end - start).Trim();
                        }
                    }
                    
                    if (string.IsNullOrEmpty(masp)) continue;
                    
                    // Lấy thông tin sản phẩm từ SANPHAM
                    string querySP = "SELECT TENSP, DVTINH, DONGIABAN, DONGIAVON FROM SANPHAM WHERE MASP = @MASP";
                    SqlCommand cmdSP = new SqlCommand(querySP, conn);
                    cmdSP.Parameters.AddWithValue("@MASP", masp);
                    SqlDataReader readerSP = cmdSP.ExecuteReader();
                    
                    if (readerSP.Read())
                    {
                        string tenSP = readerSP["TENSP"].ToString();
                        string dvt = readerSP["DVTINH"].ToString();
                        decimal dongiaBan = Convert.ToDecimal(readerSP["DONGIABAN"]);
                        decimal giaVon = soTien / slNhap;
                        
                        // Parse tên SP từ NOIDUNG (sau dấu " - " cuối cùng)
                        int lastDash = noiDung.LastIndexOf(" - ");
                        if (lastDash > 0)
                        {
                            tenSP = noiDung.Substring(lastDash + 3).Trim();
                        }
                        
                        DataRow newRow = dtChiTiet.NewRow();
                        newRow["MASP"] = masp;
                        newRow["TENSP"] = tenSP;
                        newRow["DVT"] = dvt;
                        newRow["SLTRA"] = slNhap; // Số lượng trả = số lượng nhập (tạm thời)
                        newRow["SLNHAP"] = slNhap;
                        newRow["DONGIABAN"] = dongiaBan;
                        newRow["GIAVON"] = giaVon;
                        newRow["THANHTIEN"] = soTien;
                        dtChiTiet.Rows.Add(newRow);
                        
                        giaVonSanPham[masp] = giaVon;
                    }
                    readerSP.Close();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load chi tiết từ BUTTOAN: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSoLuongNhapTuButToan(string maPN, SqlConnection conn)
        {
            try
            {
                // Load số lượng nhập và giá vốn từ BUTTOAN
                // Format NOIDUNG: "Nhập kho từ trả hàng - MASP:SP001 - Tên SP"
                string query = @"SELECT NOIDUNG, SOLUONG, SOTIEN 
                                FROM BUTTOAN 
                                WHERE MACT = @MaCT 
                                AND NOIDUNG LIKE 'Nhập kho từ trả hàng - MASP:%'";
                
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaCT", maPN);
                SqlDataReader reader = cmd.ExecuteReader();
                
                Dictionary<string, decimal> slNhapTuBT = new Dictionary<string, decimal>();
                Dictionary<string, decimal> giaVonTuBT = new Dictionary<string, decimal>();
                
                while (reader.Read())
                {
                    string noiDung = reader["NOIDUNG"].ToString();
                    decimal slNhap = Convert.ToDecimal(reader["SOLUONG"]);
                    decimal soTien = Convert.ToDecimal(reader["SOTIEN"]);
                    
                    // Parse MASP từ NOIDUNG: "Nhập kho từ trả hàng - MASP:SP001 - Tên SP"
                    if (noiDung.Contains("MASP:"))
                    {
                        int start = noiDung.IndexOf("MASP:") + 5;
                        int end = noiDung.IndexOf(" - ", start);
                        if (end > start)
                        {
                            string masp = noiDung.Substring(start, end - start).Trim();
                            slNhapTuBT[masp] = slNhap;
                            // Tính giá vốn = SOTIEN / SOLUONG
                            if (slNhap > 0)
                            {
                                giaVonTuBT[masp] = soTien / slNhap;
                            }
                        }
                    }
                }
                reader.Close();
                
                // Cập nhật số lượng nhập và giá vốn vào dtChiTiet
                foreach (DataRow row in dtChiTiet.Rows)
                {
                    string masp = row["MASP"].ToString();
                    if (slNhapTuBT.ContainsKey(masp))
                    {
                        row["SLNHAP"] = slNhapTuBT[masp];
                        if (giaVonTuBT.ContainsKey(masp))
                        {
                            row["GIAVON"] = giaVonTuBT[masp];
                            // Cập nhật lại giá vốn vào dictionary
                            giaVonSanPham[masp] = giaVonTuBT[masp];
                        }
                        // Tính lại thành tiền
                        decimal slNhap = slNhapTuBT[masp];
                        decimal giaVon = giaVonTuBT.ContainsKey(masp) ? giaVonTuBT[masp] : Convert.ToDecimal(row["GIAVON"]);
                        row["THANHTIEN"] = slNhap * giaVon;
                    }
                }
            }
            catch (Exception ex)
            {
                // Nếu lỗi, không làm gì, giữ nguyên số lượng từ phiếu trả hàng
                System.Diagnostics.Debug.WriteLine("Lỗi load số lượng từ BUTTOAN: " + ex.Message);
            }
        }

        private enum FormState { View, Add, Edit, Saved }
    }
}
