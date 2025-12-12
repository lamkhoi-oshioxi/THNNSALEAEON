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
            if (e.RowIndex >= 0 && grpThongTin.Enabled)
            {
                try
                {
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
                    MessageBox.Show("Lỗi tải chi tiết phiếu trả: " + ex.Message);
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
                    
                    // Lấy mã bill trả (bill âm) từ DIENGIAI
                    string queryBill = "SELECT DIENGIAI FROM CHUNGTU WHERE MACT = @MaPTH";
                    SqlCommand cmdBill = new SqlCommand(queryBill, conn);
                    cmdBill.Parameters.AddWithValue("@MaPTH", maPTH);
                    string dienGiai = cmdBill.ExecuteScalar()?.ToString();
                    
                    string maBillTra = ""; // Bill trả (bill âm - BT...)
                    string maBillGoc = ""; // Bill gốc
                    
                    if (!string.IsNullOrEmpty(dienGiai))
                    {
                        // Format: "Trả hàng - Bill gốc: BL5 - Bill trả: BT000001 - Lý do..."
                        if (dienGiai.Contains("Bill trả: "))
                        {
                            int start = dienGiai.IndexOf("Bill trả: ") + 10;
                            int end = dienGiai.IndexOf(" - ", start);
                            if (end > start)
                            {
                                maBillTra = dienGiai.Substring(start, end - start).Trim();
                            }
                            else
                            {
                                // Nếu không có dấu " - " tiếp theo, lấy hết
                                maBillTra = dienGiai.Substring(start).Trim();
                                // Loại bỏ ký tự xuống dòng, tab, khoảng trắng thừa
                                if (maBillTra.Contains(" "))
                                    maBillTra = maBillTra.Substring(0, maBillTra.IndexOf(" "));
                            }
                        }
                        
                        if (dienGiai.Contains("Bill gốc: "))
                        {
                            int start = dienGiai.IndexOf("Bill gốc: ") + 11;
                            int end = dienGiai.IndexOf(" - ", start);
                            if (end > start)
                            {
                                maBillGoc = dienGiai.Substring(start, end - start).Trim();
                            }
                        }
                    }
                    
                    // Hiển thị mã bill trả và bill gốc
                    if (!string.IsNullOrEmpty(maBillGoc))
                        txtMaBill.Text = "Gốc: " + maBillGoc + " / Trả: " + maBillTra;
                    else
                        txtMaBill.Text = maBillTra;
                    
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
                        
                        // Tính tổng tiền ngay sau khi load xong
                        CalculateTotal();
                        
                        // Format các cột tiền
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
                        
                        // Tính tổng tiền ngay sau khi load xong
                        CalculateTotal();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy thông tin bill trả hàng từ phiếu PTH: " + maPTH, 
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        dtChiTiet.Clear();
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
                        // Lưu tổng tiền và số lượng vào SOCT để sau này lấy ra (format: TongTien|TongSoLuong)
                        cmdChungTu.Parameters.AddWithValue("@SoCT", tongTien.ToString() + "|" + tongSoLuong.ToString());
                        cmdChungTu.Parameters.AddWithValue("@DienGiai", "Nhập kho từ PTH: " + selectedMaPTH + " - Kho: " + cboKho.Text + " - " + txtGhiChu.Text);
                        cmdChungTu.ExecuteNonQuery();

                        // Lưu thông tin nhập kho tạm thời (chưa ghi sổ)
                        // Khi ghi sổ mới cập nhật TONHANG và tạo BUTTOAN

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
                        
                        // BUTTOAN cho PTH đã được tạo trong FrPhieuTraHang_Template.cs khi lưu
                        // Không cần tạo lại ở đây
                        
                        // TẠO BUTTOAN CHO PHIẾU NHẬP KHO (PN) VÀ CẬP NHẬT TỒN KHO
                        // BUTTOAN: Nợ 156/155 (Hàng hóa) / Có 632 (Giá vốn hàng bán) - Nhập kho giá vốn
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
                            decimal thanhTien = slNhap * giaVon;
                            
                            string maButToan = GenerateNewMaBT(conn, trans);
                            
                            // Sử dụng lại tkNo và tkCo đã khai báo ở trên (hoặc lấy từ combobox nếu chưa có)
                            if (string.IsNullOrEmpty(tkNo)) tkNo = cboTKNo.SelectedValue?.ToString() ?? "156";
                            if (string.IsNullOrEmpty(tkCo)) tkCo = cboTKCo.SelectedValue?.ToString() ?? "632";
                            
                            // BUTTOAN nhập kho: Nợ 156/155 (Hàng hóa), Có 632 (Giá vốn hàng bán)
                            string queryButToan = @"INSERT INTO BUTTOAN 
                                (MABT, MACT, MATKCT, NOIDUNG, TKNO01, TKCO01, SOTIEN, SOLUONG)
                                VALUES (@MaBT, @MaCT, @MATKCT, @NoiDung, @TKNo, @TKCo, @SoTien, @SoLuong)";
                            
                            SqlCommand cmdButToan = new SqlCommand(queryButToan, conn, trans);
                            cmdButToan.Parameters.AddWithValue("@MaBT", maButToan);
                            cmdButToan.Parameters.AddWithValue("@MaCT", currentMaPN);
                            cmdButToan.Parameters.AddWithValue("@MATKCT", matkct);
                            cmdButToan.Parameters.AddWithValue("@NoiDung", 
                                $"Nhập kho từ trả hàng - {tensp}");
                            cmdButToan.Parameters.AddWithValue("@TKNo", tkNo); // 156 hoặc 155 - Hàng hóa
                            cmdButToan.Parameters.AddWithValue("@TKCo", tkCo); // 632 - Giá vốn hàng bán
                            cmdButToan.Parameters.AddWithValue("@SoTien", thanhTien);
                            cmdButToan.Parameters.AddWithValue("@SoLuong", slNhap);
                            cmdButToan.ExecuteNonQuery();
                            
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
                                    CT.MACT AS SOCT,
                                    CASE 
                                        WHEN EXISTS(SELECT 1 FROM BUTTOAN BT WHERE BT.MACT = CT.MACT AND BT.TKNO01 = '156')
                                        THEN ISNULL((SELECT SUM(ABS(BT.SOTIEN)) FROM BUTTOAN BT WHERE BT.MACT = CT.MACT AND BT.TKNO01 = '156'), 0)
                                        ELSE CASE WHEN CHARINDEX('|', CT.SOCT) > 0 
                                                  THEN CAST(SUBSTRING(CT.SOCT, 1, CHARINDEX('|', CT.SOCT) - 1) AS FLOAT) 
                                                  ELSE 0 END
                                    END AS TONGTIEN,
                                    CASE 
                                        WHEN EXISTS(SELECT 1 FROM BUTTOAN BT WHERE BT.MACT = CT.MACT AND BT.TKNO01 = '156')
                                        THEN ISNULL((SELECT SUM(ABS(BT.SOLUONG)) FROM BUTTOAN BT WHERE BT.MACT = CT.MACT AND BT.TKNO01 = '156'), 0)
                                        ELSE CASE WHEN CHARINDEX('|', CT.SOCT) > 0 
                                                  THEN CAST(SUBSTRING(CT.SOCT, CHARINDEX('|', CT.SOCT) + 1, LEN(CT.SOCT)) AS FLOAT) 
                                                  ELSE 0 END
                                    END AS SOLUONGNHAP,
                                    CT.DIENGIAI,
                                    CASE WHEN EXISTS(SELECT 1 FROM BUTTOAN BT WHERE BT.MACT = CT.MACT AND BT.TKNO01 = '156') 
                                         THEN N'Đã ghi sổ - Đã nhập kho' 
                                         ELSE N'Chưa ghi sổ' END AS TRANGTHAI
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
                        }
                        reader.Close();
                        
                        // Load chi tiết phiếu trả hàng nếu có
                        if (!string.IsNullOrEmpty(selectedMaPTH))
                        {
                            LoadChiTietPhieuTra(selectedMaPTH);
                            CalculateTotal();
                        }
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
            GenerateNewMaPN();
            dtpNgay.Value = DateTime.Now;
            txtGhiChu.Clear();
            txtTongTien.Text = "0";
            dtChiTiet.Clear();
            giaVonSanPham.Clear();
            selectedMaPTH = "";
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

        private enum FormState { View, Add, Edit, Saved }
    }
}
