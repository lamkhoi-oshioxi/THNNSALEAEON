using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    /// <summary>
    /// Form Lập Bill - Sử dụng cấu trúc database có sẵn
    /// Bảng: DMBILL (MASOBILL, MAKH, MANV, NGAYLAPBILL, LOAIBILL, KHOASO, MAPTTT)
    /// Bảng: CHITIETBILL (MASOBILL, MASP, MAGG, SOLUONG)
    /// </summary>
    public partial class FrBill : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;
        private DataTable dtChiTiet = new DataTable();
        private string currentMaSoBill = "";
        private string currentMaNV = "NV001"; // Mặc định, nên load từ session đăng nhập
        private bool isEditing = false;
        private bool isKhoaSo = false;
        private decimal vatPercent = 0; // Không có mặc định, phải lấy từ THUESUAT

        public FrBill()
        {
            InitializeComponent();
        }

        private void FrBill_Load(object sender, EventArgs e)
        {
            InitializeChiTietTable();
            LoadComboBoxes();
            LoadBills();
            SetFormState(FormState.View);
            dtpNgayLapBill.Value = DateTime.Now;
        }

        private void InitializeChiTietTable()
        {
            dtChiTiet.Columns.Add("MASP", typeof(string));
            dtChiTiet.Columns.Add("TENSP", typeof(string));
            dtChiTiet.Columns.Add("DVT", typeof(string));
            dtChiTiet.Columns.Add("MAGG", typeof(string));
            dtChiTiet.Columns.Add("TENGG", typeof(string));
            dtChiTiet.Columns.Add("PHANTRAMGIAM", typeof(decimal));
            dtChiTiet.Columns.Add("TONHANG", typeof(decimal)); // Số lượng tồn kho
            dtChiTiet.Columns.Add("SOLUONG", typeof(decimal));
            dtChiTiet.Columns.Add("DONGIA", typeof(decimal));
            dtChiTiet.Columns.Add("THANHTIEN", typeof(decimal));

            dgvChiTiet.DataSource = dtChiTiet;
            
            // Ẩn cột TONHANG (chỉ dùng để validate, không hiển thị)
            if (dgvChiTiet.Columns["TONHANG"] != null)
            {
                dgvChiTiet.Columns["TONHANG"].Visible = false;
            }
            
            dgvChiTiet.Columns["MASP"].HeaderText = "Mã SP";
            dgvChiTiet.Columns["TENSP"].HeaderText = "Tên sản phẩm";
            dgvChiTiet.Columns["DVT"].HeaderText = "ĐVT";
            dgvChiTiet.Columns["MAGG"].HeaderText = "Mã GG";
            dgvChiTiet.Columns["TENGG"].HeaderText = "Giảm giá";
            dgvChiTiet.Columns["PHANTRAMGIAM"].HeaderText = "% Giảm";
            dgvChiTiet.Columns["SOLUONG"].HeaderText = "Số lượng";
            dgvChiTiet.Columns["DONGIA"].HeaderText = "Đơn giá";
            dgvChiTiet.Columns["THANHTIEN"].HeaderText = "Thành tiền";

            dgvChiTiet.Columns["DONGIA"].DefaultCellStyle.Format = "N0";
            dgvChiTiet.Columns["THANHTIEN"].DefaultCellStyle.Format = "N0";
            dgvChiTiet.Columns["SOLUONG"].DefaultCellStyle.Format = "N2";
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Load nhân viên
                    string queryNV = "SELECT MANV, TENNV FROM NHANVIEN_ ORDER BY TENNV";
                    SqlDataAdapter adapterNV = new SqlDataAdapter(queryNV, conn);
                    DataTable dtNV = new DataTable();
                    adapterNV.Fill(dtNV);
                    cboNhanVien.DataSource = dtNV;
                    cboNhanVien.DisplayMember = "TENNV";
                    cboNhanVien.ValueMember = "MANV";
                    if (dtNV.Rows.Count > 0) cboNhanVien.SelectedIndex = 0;

                    // Load khách hàng
                    string queryKH = "SELECT MAKH, TENKH FROM KHACHHANG ORDER BY TENKH";
                    SqlDataAdapter adapterKH = new SqlDataAdapter(queryKH, conn);
                    DataTable dtKH = new DataTable();
                    adapterKH.Fill(dtKH);
                    cboKhachHang.DataSource = dtKH;
                    cboKhachHang.DisplayMember = "TENKH";
                    cboKhachHang.ValueMember = "MAKH";
                    cboKhachHang.SelectedIndex = -1;

                    // Load sản phẩm
                    string querySP = "SELECT MASP, TENSP, DVTINH, DONGIABAN FROM SANPHAM WHERE CONHANG = 1 ORDER BY TENSP";
                    SqlDataAdapter adapterSP = new SqlDataAdapter(querySP, conn);
                    DataTable dtSP = new DataTable();
                    adapterSP.Fill(dtSP);
                    cboSanPham.DataSource = dtSP;
                    cboSanPham.DisplayMember = "TENSP";
                    cboSanPham.ValueMember = "MASP";
                    cboSanPham.SelectedIndex = -1;

                    // Load giảm giá - Bao gồm cả GG000 (Không có giảm giá)
                    string queryGG = @"SELECT MAGG, TENGG, PHANTRAMGIAM FROM GIAMGIA 
                                      ORDER BY CASE WHEN MAGG = 'GG000' THEN 0 ELSE 1 END, TENGG";
                    SqlDataAdapter adapterGG = new SqlDataAdapter(queryGG, conn);
                    DataTable dtGG = new DataTable();
                    adapterGG.Fill(dtGG);
                    
                    cboGiamGia.DataSource = dtGG;
                    cboGiamGia.DisplayMember = "TENGG";
                    cboGiamGia.ValueMember = "MAGG";
                    
                    // Chọn GG000 (Không có giảm giá) làm mặc định
                    for (int i = 0; i < cboGiamGia.Items.Count; i++)
                    {
                        DataRowView drv = (DataRowView)cboGiamGia.Items[i];
                        if (drv["MAGG"].ToString() == "GG000")
                        {
                            cboGiamGia.SelectedIndex = i;
                            break;
                        }
                    }
                    if (cboGiamGia.SelectedIndex == -1 && cboGiamGia.Items.Count > 0)
                        cboGiamGia.SelectedIndex = 0;

                    // Load phương thức thanh toán
                    string queryPTTT = "SELECT MAPTTT, TENPTTT FROM PTTHANHTOAN ORDER BY TENPTTT";
                    SqlDataAdapter adapterPTTT = new SqlDataAdapter(queryPTTT, conn);
                    DataTable dtPTTT = new DataTable();
                    adapterPTTT.Fill(dtPTTT);
                    cboPTThanhToan.DataSource = dtPTTT;
                    cboPTThanhToan.DisplayMember = "TENPTTT";
                    cboPTThanhToan.ValueMember = "MAPTTT";
                    if (dtPTTT.Rows.Count > 0) cboPTThanhToan.SelectedIndex = 0;

                    // Load loại bill
                    cboLoaiBill.Items.Clear();
                    cboLoaiBill.Items.AddRange(new string[] { "Bán lẻ", "Bán sỉ", "Online" });
                    cboLoaiBill.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBills()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT B.MASOBILL, B.NGAYLAPBILL, ISNULL(K.TENKH, 'Khách lẻ') AS TENKH, N.TENNV, B.LOAIBILL,
                                    P.TENPTTT,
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
                                    -- Tổng thanh toán (Trước VAT + VAT)
                                    ISNULL(CAST((
                                        SELECT SUM(ISNULL(TRY_CAST(C.SOLUONG AS FLOAT), 0) * ISNULL(S.DONGIABAN, 0) * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100.0))
                                        FROM CHITIETBILL C
                                        LEFT JOIN SANPHAM S ON C.MASP = S.MASP
                                        LEFT JOIN GIAMGIA G ON C.MAGG = G.MAGG
                                        WHERE C.MASOBILL = B.MASOBILL
                                    ) AS FLOAT), 0) * (1 + ISNULL(B.THUESUAT, 0) / 100.0) AS TONGTHANHTOAN,
                                    CASE WHEN B.KHOASO = 1 THEN N'Đã khóa sổ' ELSE N'Chưa khóa' END AS TRANGTHAI
                                    FROM DMBILL B
                                    LEFT JOIN KHACHHANG K ON B.MAKH = K.MAKH
                                    LEFT JOIN NHANVIEN_ N ON B.MANV = N.MANV
                                    LEFT JOIN PTTHANHTOAN P ON B.MAPTTT = P.MAPTTT
                                    WHERE B.MASOBILL LIKE 'BH%'
                                    ORDER BY B.NGAYLAPBILL DESC, B.MASOBILL DESC";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvBills.DataSource = dt;

                    dgvBills.Columns["MASOBILL"].HeaderText = "Mã Bill";
                    dgvBills.Columns["NGAYLAPBILL"].HeaderText = "Ngày lập";
                    dgvBills.Columns["TENKH"].HeaderText = "Khách hàng";
                    dgvBills.Columns["TENNV"].HeaderText = "Nhân viên";
                    dgvBills.Columns["LOAIBILL"].HeaderText = "Loại bill";
                    dgvBills.Columns["TENPTTT"].HeaderText = "PT thanh toán";
                    if (dgvBills.Columns.Contains("TONGTRUOCVAT"))
                    {
                        dgvBills.Columns["TONGTRUOCVAT"].HeaderText = "Trước VAT";
                        dgvBills.Columns["TONGTRUOCVAT"].DefaultCellStyle.Format = "N0";
                    }
                    if (dgvBills.Columns.Contains("TIENVAT"))
                    {
                        dgvBills.Columns["TIENVAT"].HeaderText = "Tiền VAT";
                        dgvBills.Columns["TIENVAT"].DefaultCellStyle.Format = "N0";
                    }
                    dgvBills.Columns["TONGTHANHTOAN"].HeaderText = "Tổng thanh toán";
                    dgvBills.Columns["TONGTHANHTOAN"].DefaultCellStyle.Format = "N0";
                    dgvBills.Columns["TRANGTHAI"].HeaderText = "Trạng thái";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách bill: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetFormState(FormState state)
        {
            switch (state)
            {
                case FormState.View:
                    grpThongTin.Enabled = false;
                    grpChiTiet.Enabled = false;
                    btnThem.Enabled = true;
                    btnSua.Enabled = false;
                    btnXoa.Enabled = false;
                    btnLuu.Enabled = false;
                    btnGhiSo.Enabled = false;
                    btnHuy.Enabled = false;
                    btnInBill.Enabled = false;
                    btnLapPhieuThu.Enabled = false;
                    btnLapPhieuBaoCo.Enabled = false;
                    break;

                case FormState.Add:
                case FormState.Edit:
                    grpThongTin.Enabled = true;
                    grpChiTiet.Enabled = true;
                    btnThem.Enabled = false;
                    btnSua.Enabled = false;
                    btnXoa.Enabled = false;
                    btnLuu.Enabled = true;
                    btnGhiSo.Enabled = false;
                    btnHuy.Enabled = true;
                    btnInBill.Enabled = false;
                    btnLapPhieuThu.Enabled = false;
                    btnLapPhieuBaoCo.Enabled = false;
                    break;

                case FormState.Saved:
                    grpThongTin.Enabled = false;
                    grpChiTiet.Enabled = false;
                    btnThem.Enabled = true;
                    btnSua.Enabled = !isKhoaSo;
                    btnXoa.Enabled = !isKhoaSo;
                    btnLuu.Enabled = false;
                    btnGhiSo.Enabled = !isKhoaSo;
                    btnHuy.Enabled = false;
                    btnInBill.Enabled = true;
                    btnLapPhieuThu.Enabled = isKhoaSo; // Chỉ cho phép lập phiếu khi đã ghi sổ
                    btnLapPhieuBaoCo.Enabled = isKhoaSo;
                    break;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Đảm bảo ngày lập bill là ngày hiện tại trước khi tạo mã
            dtpNgayLapBill.Value = DateTime.Now;
            
            ClearForm();
            
            // Tạo mã bill mới sau khi clear form
            GenerateNewMaSoBill();
            
            isEditing = false;
            isKhoaSo = false;
            SetFormState(FormState.Add);
        }

        private void GenerateNewMaSoBill()
        {
            try
            {
                // Đảm bảo ngày lập bill là ngày hiện tại
                if (dtpNgayLapBill.Value.Date != DateTime.Now.Date)
                {
                    dtpNgayLapBill.Value = DateTime.Now;
                }
                
                DateTime date = dtpNgayLapBill.Value;
                string datePart = date.ToString("ddMMyy"); // Format: DDMMYY
                string prefix = "BH" + datePart; // VD: BH241125
                
                int maxRetries = 100;
                int retryCount = 0;
                bool isUnique = false;
                string newMaBill = "";
                
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    while (!isUnique && retryCount < maxRetries)
                    {
                        // Tìm số thứ tự lớn nhất trong DMBILL (bảng bill) và CHUNGTU (bảng chứng từ)
                        string query = @"
                            SELECT MAX(CAST(SUBSTRING(MASOBILL, 9, 3) AS INT)) AS MaxNumber
                            FROM (
                                SELECT MASOBILL FROM DMBILL 
                                WHERE MASOBILL LIKE @Prefix + '%'
                                UNION ALL
                                SELECT MACT AS MASOBILL FROM CHUNGTU 
                                WHERE MACT LIKE @Prefix + '%' AND MALOAICT = 'BH'
                            ) AS Combined
                            WHERE ISNUMERIC(SUBSTRING(MASOBILL, 9, 3)) = 1";
                        
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@Prefix", prefix);
                        object result = cmd.ExecuteScalar();
                        
                        int nextNumber = 1;
                        if (result != null && result != DBNull.Value)
                        {
                            nextNumber = Convert.ToInt32(result) + 1;
                        }
                        
                        // Sinh mã mới: prefix + 3 số (001, 002, ...)
                        newMaBill = prefix + nextNumber.ToString("000");
                        
                        // Kiểm tra mã có trùng trong cả DMBILL và CHUNGTU không
                        string checkQuery = @"
                            SELECT COUNT(*) 
                            FROM (
                                SELECT MASOBILL AS Ma FROM DMBILL WHERE MASOBILL = @MaBill
                                UNION ALL
                                SELECT MACT AS Ma FROM CHUNGTU WHERE MACT = @MaBill
                            ) AS Combined";
                        
                        SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                        checkCmd.Parameters.AddWithValue("@MaBill", newMaBill);
                        int count = (int)checkCmd.ExecuteScalar();
                        
                        if (count == 0)
                        {
                            // Mã không trùng, có thể sử dụng
                            isUnique = true;
                        }
                        else
                        {
                            // Mã đã tồn tại, tăng số và thử lại
                            nextNumber++;
                            retryCount++;
                        }
                    }
                    
                    if (!isUnique)
                    {
                        // Nếu không tìm được mã duy nhất, dùng timestamp
                        newMaBill = "BH" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    }
                }
                
                currentMaSoBill = newMaBill;
                txtMaSoBill.Text = currentMaSoBill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo mã bill: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtMaSoBill.Clear();
            dtpNgayLapBill.Value = DateTime.Now;
            cboKhachHang.SelectedIndex = -1;
            if (cboNhanVien.Items.Count > 0) cboNhanVien.SelectedIndex = 0;
            cboLoaiBill.SelectedIndex = 0;
            cboPTThanhToan.SelectedIndex = 0;
            txtTongTruocVAT.Text = "0";
            txtVAT.Text = "";
            txtTienVAT.Text = "0";
            txtTongTien.Text = "0";
            vatPercent = 0;
            dtChiTiet.Clear();
            cboSanPham.SelectedIndex = -1;
            
            // Reset về GG000 (Không có giảm giá)
            for (int i = 0; i < cboGiamGia.Items.Count; i++)
            {
                DataRowView drv = (DataRowView)cboGiamGia.Items[i];
                if (drv["MAGG"].ToString() == "GG000")
                {
                    cboGiamGia.SelectedIndex = i;
                    break;
                }
            }
            
            txtSoLuong.Text = "1";
            currentMaSoBill = "";
        }

        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedIndex != -1)
            {
                DataRowView drv = (DataRowView)cboSanPham.SelectedItem;
                decimal donGia = Convert.ToDecimal(drv["DONGIABAN"]);
                
                // Hiển thị giá bên cạnh combobox sản phẩm
                grpChiTiet.Text = "Chi tiết bill - Giá: " + donGia.ToString("N0") + " VNĐ";
            }
        }

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal soLuong;
            if (!decimal.TryParse(txtSoLuong.Text, out soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataRowView drvSP = (DataRowView)cboSanPham.SelectedItem;
            string maSP = drvSP["MASP"].ToString();
            string tenSP = drvSP["TENSP"].ToString();
            string dvt = drvSP["DVTINH"].ToString();
            decimal donGia = Convert.ToDecimal(drvSP["DONGIABAN"]);

            DataRowView drvGG = (DataRowView)cboGiamGia.SelectedItem;
            string maGG = drvGG["MAGG"].ToString();
            string tenGG = drvGG["TENGG"].ToString();
            decimal phanTramGiam = Convert.ToDecimal(drvGG["PHANTRAMGIAM"]);
            
            // Lấy số lượng tồn kho từ TONHANG (dùng kho mặc định)
            decimal tonHang = GetTonHang(maSP);
            
            // Kiểm tra SP đã có trong danh sách chưa
            DataRow existingRow = null;
            decimal soLuongHienTai = 0;
            foreach (DataRow row in dtChiTiet.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                if (row["MASP"].ToString() == maSP && row["MAGG"].ToString() == maGG)
                {
                    existingRow = row;
                    soLuongHienTai = Convert.ToDecimal(row["SOLUONG"]);
                    break;
                }
            }

            // Tính số lượng tổng sau khi thêm
            decimal soLuongMoi = soLuongHienTai + soLuong;
            
            // Validate số lượng không được vượt quá tồn kho
            if (soLuongMoi > tonHang)
            {
                MessageBox.Show($"Số lượng vượt quá tồn kho!\nTồn kho hiện tại: {tonHang:N2}\nSố lượng đã chọn: {soLuongHienTai:N2}\nSố lượng còn lại có thể bán: {tonHang - soLuongHienTai:N2}", 
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                
                // Tự động set về số lượng tối đa có thể bán
                if (tonHang > soLuongHienTai)
                {
                    soLuong = tonHang - soLuongHienTai;
                    soLuongMoi = tonHang;
                }
                else
                {
                    MessageBox.Show("Sản phẩm này đã hết hàng trong kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            
            decimal thanhTien = soLuongMoi * donGia * (1 - phanTramGiam / 100);

            if (existingRow != null)
            {
                existingRow["SOLUONG"] = soLuongMoi;
                existingRow["THANHTIEN"] = thanhTien;
            }
            else
            {
                DataRow newRow = dtChiTiet.NewRow();
                newRow["MASP"] = maSP;
                newRow["TENSP"] = tenSP;
                newRow["DVT"] = dvt;
                newRow["MAGG"] = maGG;
                newRow["TENGG"] = tenGG;
                newRow["PHANTRAMGIAM"] = phanTramGiam;
                newRow["TONHANG"] = tonHang;
                newRow["SOLUONG"] = soLuongMoi;
                newRow["DONGIA"] = donGia;
                newRow["THANHTIEN"] = thanhTien;
                dtChiTiet.Rows.Add(newRow);
            }

            CalculateTotals();
            cboSanPham.SelectedIndex = -1;
            
            // Reset về GG000 (Không có giảm giá)
            for (int i = 0; i < cboGiamGia.Items.Count; i++)
            {
                DataRowView drv = (DataRowView)cboGiamGia.Items[i];
                if (drv["MAGG"].ToString() == "GG000")
                {
                    cboGiamGia.SelectedIndex = i;
                    break;
                }
            }
            
            txtSoLuong.Text = "1";
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow != null)
            {
                dgvChiTiet.Rows.RemoveAt(dgvChiTiet.CurrentRow.Index);
                CalculateTotals();
            }
        }

        private void CalculateTotals()
        {
            decimal tongTruocVAT = 0;
            foreach (DataRow row in dtChiTiet.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                tongTruocVAT += Convert.ToDecimal(row["THANHTIEN"]);
            }

            decimal tienVAT = tongTruocVAT * vatPercent / 100;
            decimal tongThanhToan = tongTruocVAT + tienVAT;

            txtTongTruocVAT.Text = tongTruocVAT.ToString("N0");
            txtTienVAT.Text = tienVAT.ToString("N0");
            txtTongTien.Text = tongThanhToan.ToString("N0");
        }

        private void txtVAT_TextChanged(object sender, EventArgs e)
        {
            decimal vat;
            if (decimal.TryParse(txtVAT.Text.Replace(",", ""), out vat) && vat >= 0 && vat <= 100)
            {
                vatPercent = vat;
                CalculateTotals();
            }
            else if (string.IsNullOrWhiteSpace(txtVAT.Text))
            {
                // Nếu textbox rỗng, giữ nguyên giá trị hiện tại
                return;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboKhachHang.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm ít nhất một sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                        // Lưu DMBILL (bao gồm THUESUAT) - Bắt buộc phải có VAT
                        if (string.IsNullOrWhiteSpace(txtVAT.Text))
                        {
                            MessageBox.Show("Vui lòng nhập thuế suất (VAT)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            trans.Rollback();
                            return;
                        }

                        decimal thueSuat;
                        if (!decimal.TryParse(txtVAT.Text.Replace(",", ""), out thueSuat) || thueSuat < 0 || thueSuat > 100)
                        {
                            MessageBox.Show("Thuế suất (VAT) không hợp lệ! Vui lòng nhập số từ 0 đến 100.", 
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            trans.Rollback();
                            return;
                        }

                        vatPercent = thueSuat; // Đồng bộ với biến
                        
                        string queryBill;
                        if (isEditing)
                        {
                            queryBill = @"UPDATE DMBILL SET MAKH = @MaKH, MANV = @MaNV, NGAYLAPBILL = @NgayLapBill,
                                         LOAIBILL = @LoaiBill, MAPTTT = @MaPTTT, THUESUAT = @ThueSuat
                                         WHERE MASOBILL = @MaSoBill";
                        }
                        else
                        {
                            queryBill = @"INSERT INTO DMBILL (MASOBILL, MAKH, MANV, NGAYLAPBILL, LOAIBILL, KHOASO, MAPTTT, THUESUAT)
                                         VALUES (@MaSoBill, @MaKH, @MaNV, @NgayLapBill, @LoaiBill, 0, @MaPTTT, @ThueSuat)";
                        }

                        SqlCommand cmdBill = new SqlCommand(queryBill, conn, trans);
                        cmdBill.Parameters.AddWithValue("@MaSoBill", currentMaSoBill);
                        cmdBill.Parameters.AddWithValue("@MaKH", cboKhachHang.SelectedValue);
                        cmdBill.Parameters.AddWithValue("@MaNV", cboNhanVien.SelectedValue ?? (object)DBNull.Value);
                        cmdBill.Parameters.AddWithValue("@NgayLapBill", dtpNgayLapBill.Value);
                        cmdBill.Parameters.AddWithValue("@LoaiBill", cboLoaiBill.Text);
                        cmdBill.Parameters.AddWithValue("@MaPTTT", cboPTThanhToan.SelectedValue ?? (object)DBNull.Value);
                        cmdBill.Parameters.AddWithValue("@ThueSuat", thueSuat);
                        cmdBill.ExecuteNonQuery();

                        // Xóa chi tiết cũ và BUTTOAN/CHUNGTU cũ nếu đang sửa
                        if (isEditing)
                        {
                            // Xóa BUTTOAN cũ
                            string deleteBT = @"DELETE FROM BUTTOAN WHERE MACT IN (SELECT MACT FROM CHUNGTU WHERE SOCT = @MaSoBill AND MALOAICT = 'BH')";
                            SqlCommand cmdDeleteBT = new SqlCommand(deleteBT, conn, trans);
                            cmdDeleteBT.Parameters.AddWithValue("@MaSoBill", currentMaSoBill);
                            cmdDeleteBT.ExecuteNonQuery();
                            
                            // Xóa CHUNGTU cũ
                            string deleteCT = "DELETE FROM CHUNGTU WHERE SOCT = @MaSoBill AND MALOAICT = 'BH'";
                            SqlCommand cmdDeleteCT = new SqlCommand(deleteCT, conn, trans);
                            cmdDeleteCT.Parameters.AddWithValue("@MaSoBill", currentMaSoBill);
                            cmdDeleteCT.ExecuteNonQuery();
                            
                            // Xóa CHITIETBILL cũ
                            string deleteDetail = "DELETE FROM CHITIETBILL WHERE MASOBILL = @MaSoBill";
                            SqlCommand cmdDelete = new SqlCommand(deleteDetail, conn, trans);
                            cmdDelete.Parameters.AddWithValue("@MaSoBill", currentMaSoBill);
                            cmdDelete.ExecuteNonQuery();
                        }

                        // Lưu CHITIETBILL
                        // Lấy kho mặc định để trừ tồn
                        string maKho = GetMaKhoDefault(conn, trans);
                        if (string.IsNullOrEmpty(maKho))
                        {
                            throw new Exception("Không tìm thấy kho mặc định! Vui lòng kiểm tra lại cấu hình kho.");
                        }
                        
                        string queryDetail = @"INSERT INTO CHITIETBILL (MASOBILL, MASP, MAGG, SOLUONG)
                                              VALUES (@MaSoBill, @MaSP, @MaGG, @SoLuong)";
                        
                        foreach (DataRow row in dtChiTiet.Rows)
                        {
                            if (row.RowState == DataRowState.Deleted) continue;
                            
                            string maSP = row["MASP"].ToString();
                            decimal soLuong = Convert.ToDecimal(row["SOLUONG"]);
                            
                            // Insert CHITIETBILL
                            SqlCommand cmdDetail = new SqlCommand(queryDetail, conn, trans);
                            cmdDetail.Parameters.AddWithValue("@MaSoBill", currentMaSoBill);
                            cmdDetail.Parameters.AddWithValue("@MaSP", maSP);
                            cmdDetail.Parameters.AddWithValue("@MaGG", row["MAGG"]);
                            cmdDetail.Parameters.AddWithValue("@SoLuong", soLuong);
                            cmdDetail.ExecuteNonQuery();
                            
                            // Trừ số lượng tồn kho trong TONHANG
                            string queryCheckTon = "SELECT SLTON FROM TONHANG WHERE MAKHO = @MaKho AND MASP = @MaSP";
                            SqlCommand cmdCheckTon = new SqlCommand(queryCheckTon, conn, trans);
                            cmdCheckTon.Parameters.AddWithValue("@MaKho", maKho);
                            cmdCheckTon.Parameters.AddWithValue("@MaSP", maSP);
                            object tonResult = cmdCheckTon.ExecuteScalar();
                            
                            if (tonResult != null && tonResult != DBNull.Value)
                            {
                                // Cập nhật tồn hiện tại
                                decimal tonHienTai = 0;
                                decimal.TryParse(tonResult.ToString(), out tonHienTai);
                                decimal tonMoi = tonHienTai - soLuong;
                                
                                // Đảm bảo tồn không âm
                                if (tonMoi < 0)
                                {
                                    throw new Exception($"Số lượng tồn kho không đủ cho sản phẩm {row["TENSP"]}!\nTồn kho hiện tại: {tonHienTai:N2}\nSố lượng cần: {soLuong:N2}");
                                }
                                
                                string queryUpdateTon = @"UPDATE TONHANG 
                                                         SET SLTON = @SLTon 
                                                         WHERE MAKHO = @MaKho AND MASP = @MaSP";
                                SqlCommand cmdUpdateTon = new SqlCommand(queryUpdateTon, conn, trans);
                                cmdUpdateTon.Parameters.AddWithValue("@SLTon", tonMoi.ToString());
                                cmdUpdateTon.Parameters.AddWithValue("@MaKho", maKho);
                                cmdUpdateTon.Parameters.AddWithValue("@MaSP", maSP);
                                cmdUpdateTon.ExecuteNonQuery();
                            }
                            else
                            {
                                // Nếu không có tồn kho, báo lỗi
                                throw new Exception($"Sản phẩm {row["TENSP"]} không có trong kho {maKho}!");
                            }
                        }

                        // Tính tổng trước VAT và số lượng
                        decimal tongTruocVAT = 0;
                        decimal tongSoLuong = 0;
                        foreach (DataRow row in dtChiTiet.Rows)
                        {
                            if (row.RowState == DataRowState.Deleted) continue;
                            tongTruocVAT += Convert.ToDecimal(row["THANHTIEN"]);
                            tongSoLuong += Convert.ToDecimal(row["SOLUONG"]);
                        }

                        // Lấy MATKCT từ TAIKHOANCT dựa trên MAKH
                        string maKH = cboKhachHang.SelectedValue?.ToString() ?? "";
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

                        // Tạo CHUNGTU cho bill (chưa thanh toán, còn là hóa đơn)
                        string maCT = GenerateNewMaCT(conn, trans);
                        string queryCT = @"INSERT INTO CHUNGTU (MACT, MALOAICT, SOCT, NGAYCT, DIENGIAI)
                                          VALUES (@MaCT, 'BH', @SoCT, @NgayCT, @DienGiai)";
                        SqlCommand cmdCT = new SqlCommand(queryCT, conn, trans);
                        cmdCT.Parameters.AddWithValue("@MaCT", maCT);
                        cmdCT.Parameters.AddWithValue("@SoCT", currentMaSoBill);
                        cmdCT.Parameters.AddWithValue("@NgayCT", dtpNgayLapBill.Value);
                        cmdCT.Parameters.AddWithValue("@DienGiai", "Hóa đơn bán hàng - " + currentMaSoBill);
                        cmdCT.ExecuteNonQuery();

                        // Tạo BUTTOAN: Nợ 131 (Phải thu khách hàng) / Có 5111 (Doanh thu bán hàng) - Chưa thanh toán
                        string maBT = GenerateNewMaBT(conn, trans);
                        string queryBT = @"INSERT INTO BUTTOAN (MABT, MACT, MATKCT, NOIDUNG, TKNO01, TKCO01, SOLUONG, SOTIEN)
                                          VALUES (@MaBT, @MaCT, @MaTKCT, @NoiDung, @TKNo, @TKCo, @SoLuong, @SoTien)";
                        SqlCommand cmdBT = new SqlCommand(queryBT, conn, trans);
                        cmdBT.Parameters.AddWithValue("@MaBT", maBT);
                        cmdBT.Parameters.AddWithValue("@MaCT", maCT);
                        cmdBT.Parameters.AddWithValue("@MaTKCT", maTKCT);
                        cmdBT.Parameters.AddWithValue("@NoiDung", "Hóa đơn bán hàng - " + currentMaSoBill);
                        cmdBT.Parameters.AddWithValue("@TKNo", "131"); // Phải thu khách hàng
                        cmdBT.Parameters.AddWithValue("@TKCo", "5111"); // Doanh thu bán hàng
                        cmdBT.Parameters.AddWithValue("@SoLuong", tongSoLuong);
                        cmdBT.Parameters.AddWithValue("@SoTien", tongTruocVAT);
                        cmdBT.ExecuteNonQuery();

                        // Tạo BUTTOAN VAT: Nợ 131 / Có 33311 (VAT đầu ra) - Nếu có VAT
                        if (thueSuat > 0)
                        {
                            decimal tienVAT = tongTruocVAT * thueSuat / 100;
                            string maBT2 = GenerateNewMaBT(conn, trans);
                            string queryBT2 = @"INSERT INTO BUTTOAN (MABT, MACT, MATKCT, NOIDUNG, TKNO01, TKCO01, SOLUONG, SOTIEN)
                                              VALUES (@MaBT, @MaCT, @MaTKCT, @NoiDung, @TKNo, @TKCo, @SoLuong, @SoTien)";
                            SqlCommand cmdBT2 = new SqlCommand(queryBT2, conn, trans);
                            cmdBT2.Parameters.AddWithValue("@MaBT", maBT2);
                            cmdBT2.Parameters.AddWithValue("@MaCT", maCT);
                            cmdBT2.Parameters.AddWithValue("@MaTKCT", maTKCT);
                            cmdBT2.Parameters.AddWithValue("@NoiDung", "Hóa đơn bán hàng - VAT - " + currentMaSoBill);
                            cmdBT2.Parameters.AddWithValue("@TKNo", "131"); // Phải thu khách hàng
                            cmdBT2.Parameters.AddWithValue("@TKCo", "33311"); // VAT đầu ra
                            cmdBT2.Parameters.AddWithValue("@SoLuong", tongSoLuong);
                            cmdBT2.Parameters.AddWithValue("@SoTien", tienVAT);
                            cmdBT2.ExecuteNonQuery();
                        }

                        trans.Commit();
                        MessageBox.Show("Lưu bill thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBills();
                        // Reload lại bill detail từ database để đảm bảo đồng bộ VAT
                        LoadBillDetail(currentMaSoBill);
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
                MessageBox.Show("Lỗi lưu bill: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGhiSo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaSoBill))
            {
                MessageBox.Show("Vui lòng chọn bill cần ghi sổ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn ghi sổ (khóa sổ) bill này?\nSau khi ghi sổ không thể sửa/xóa!", 
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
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
                        // 1. Cập nhật trạng thái bill (khóa sổ) - Chỉ set KHOASO = 1, chưa tạo CHUNGTU
                        string updateBill = "UPDATE DMBILL SET KHOASO = 1 WHERE MASOBILL = @MaSoBill";
                        SqlCommand cmdUpdateBill = new SqlCommand(updateBill, conn, trans);
                        cmdUpdateBill.Parameters.AddWithValue("@MaSoBill", currentMaSoBill);
                        cmdUpdateBill.ExecuteNonQuery();

                        trans.Commit();
                        isKhoaSo = true;
                        MessageBox.Show("Ghi sổ bill thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBills();
                        SetFormState(FormState.Saved);

                        // 4. Tự động mở form lập phiếu thu hoặc phiếu báo có dựa trên phương thức thanh toán
                        string pttt = cboPTThanhToan.Text.ToLower().Trim();
                        if (pttt.Contains("tiền mặt") || pttt.Contains("tien mat") || pttt == "tiền mặt")
                        {
                            // Mở form lập phiếu thu
                            try
                            {
                                FrPhieuThu frPhieuThu = new FrPhieuThu(currentMaSoBill);
                                frPhieuThu.ShowDialog(this);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Lỗi mở form phiếu thu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else if (pttt.Contains("chuyển khoản") || pttt.Contains("chuyen khoan") || pttt.Contains("chuyển khoản") || pttt.Contains("ck") || pttt.Contains("ngân hàng") || pttt.Contains("ngan hang"))
                        {
                            // Mở form lập phiếu báo có
                            try
                            {
                                FrPhieuBaoCo frPhieuBaoCo = new FrPhieuBaoCo(currentMaSoBill);
                                frPhieuBaoCo.ShowDialog(this);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Lỗi mở form phiếu báo có: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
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

        private string GenerateNewMaCT(SqlConnection conn, SqlTransaction trans)
        {
            int maxRetries = 100;
            int retryCount = 0;
            
            try
            {
                string newMaCT = "";
                bool isUnique = false;

                while (!isUnique && retryCount < maxRetries)
                {
                    string query = @"SELECT MAX(TRY_CAST(SUBSTRING(MACT, 3, LEN(MACT)) AS BIGINT)) 
                                    FROM CHUNGTU 
                                    WHERE MACT LIKE 'CT%' 
                                      AND ISNUMERIC(SUBSTRING(MACT, 3, LEN(MACT))) = 1";
                    SqlCommand cmd = new SqlCommand(query, conn, trans);
                    object result = cmd.ExecuteScalar();
                    long nextNumber = (result != DBNull.Value && result != null) ? Convert.ToInt64(result) + 1 : 1;
                    newMaCT = "CT" + nextNumber.ToString();

                    // Kiểm tra mã có trùng không
                    string checkQuery = "SELECT COUNT(*) FROM CHUNGTU WHERE MACT = @MaCT";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn, trans);
                    checkCmd.Parameters.AddWithValue("@MaCT", newMaCT);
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
                    newMaCT = "CT" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                }

                return newMaCT;
            }
            catch
            {
                // Nếu lỗi, sinh mã mới bằng timestamp
                return "CT" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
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

        private string GetMaTKCT(SqlConnection conn, SqlTransaction trans, string maKH)
        {
            // Lấy mã tài khoản chi tiết của khách hàng
            // TAIKHOANCT có MAKH - dùng để phân biệt công nợ từng khách hàng
            try
            {
                string query = "SELECT TOP 1 MATKCT FROM TAIKHOANCT WHERE MAKH = @MaKH";
                SqlCommand cmd = new SqlCommand(query, conn, trans);
                cmd.Parameters.AddWithValue("@MaKH", maKH);
                object result = cmd.ExecuteScalar();
                return result?.ToString() ?? "";
            }
            catch
            {
                return "";
            }
        }

        private string GetMaKhoDefault(SqlConnection conn, SqlTransaction trans)
        {
            try
            {
                string query = "SELECT TOP 1 MAKHO FROM KHOHANG ORDER BY MAKHO";
                SqlCommand cmd;
                if (trans != null)
                {
                    cmd = new SqlCommand(query, conn, trans);
                }
                else
                {
                    cmd = new SqlCommand(query, conn);
                }
                object result = cmd.ExecuteScalar();
                return result?.ToString() ?? "";
            }
            catch
            {
                return "";
            }
        }

        private decimal GetTonHang(string maSP)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    // Lấy kho mặc định
                    string maKho = GetMaKhoDefault(conn, null);
                    if (string.IsNullOrEmpty(maKho))
                    {
                        // Nếu không có kho, trả về 0
                        return 0;
                    }
                    
                    // Lấy số lượng tồn từ TONHANG
                    string query = "SELECT SLTON FROM TONHANG WHERE MAKHO = @MaKho AND MASP = @MaSP";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaKho", maKho);
                    cmd.Parameters.AddWithValue("@MaSP", maSP);
                    object result = cmd.ExecuteScalar();
                    
                    if (result != null && result != DBNull.Value)
                    {
                        decimal tonHang;
                        if (decimal.TryParse(result.ToString(), out tonHang))
                        {
                            return tonHang;
                        }
                    }
                    
                    return 0; // Không có tồn kho
                }
            }
            catch
            {
                return 0;
            }
        }

        private void dgvBills_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBills.Rows[e.RowIndex];
                currentMaSoBill = row.Cells["MASOBILL"].Value.ToString();
                isKhoaSo = row.Cells["TRANGTHAI"].Value.ToString() == "Đã khóa sổ";
                LoadBillDetail(currentMaSoBill);
                SetFormState(FormState.Saved);
            }
        }

        private void LoadBillDetail(string maSoBill)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Load header
                    string queryHeader = @"SELECT B.*, K.TENKH FROM DMBILL B
                                          LEFT JOIN KHACHHANG K ON B.MAKH = K.MAKH
                                          WHERE B.MASOBILL = @MaSoBill";
                    SqlCommand cmdHeader = new SqlCommand(queryHeader, conn);
                    cmdHeader.Parameters.AddWithValue("@MaSoBill", maSoBill);
                    SqlDataReader reader = cmdHeader.ExecuteReader();

                    if (reader.Read())
                    {
                        txtMaSoBill.Text = reader["MASOBILL"].ToString();
                        dtpNgayLapBill.Value = Convert.ToDateTime(reader["NGAYLAPBILL"]);
                        cboKhachHang.SelectedValue = reader["MAKH"];
                        
                        // Load nhân viên
                        if (reader["MANV"] != DBNull.Value)
                        {
                            cboNhanVien.SelectedValue = reader["MANV"];
                        }
                        
                        cboLoaiBill.Text = reader["LOAIBILL"].ToString();
                        
                        if (reader["MAPTTT"] != DBNull.Value)
                        {
                            cboPTThanhToan.SelectedValue = reader["MAPTTT"];
                        }

                        // Load THUESUAT (VAT) từ DMBILL - Bắt buộc phải có
                        if (reader["THUESUAT"] != DBNull.Value)
                        {
                            decimal thueSuat = Convert.ToDecimal(reader["THUESUAT"]);
                            vatPercent = thueSuat;
                            // Tạm thời disable event để tránh trigger txtVAT_TextChanged khi load
                            txtVAT.TextChanged -= txtVAT_TextChanged;
                            txtVAT.Text = thueSuat.ToString("0.##"); // Format không có dấu phẩy
                            txtVAT.TextChanged += txtVAT_TextChanged;
                        }
                        else
                        {
                            // Nếu bill cũ chưa có THUESUAT, yêu cầu nhập
                            vatPercent = 0;
                            txtVAT.TextChanged -= txtVAT_TextChanged;
                            txtVAT.Text = "";
                            txtVAT.TextChanged += txtVAT_TextChanged;
                            MessageBox.Show("Bill này chưa có thông tin thuế suất (THUESUAT)! Vui lòng nhập thuế suất và lưu lại.", 
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    reader.Close();

                    // Load detail
                    string queryDetail = @"SELECT C.MASP, S.TENSP, S.DVTINH AS DVT, 
                                          C.MAGG, G.TENGG, G.PHANTRAMGIAM,
                                          C.SOLUONG, S.DONGIABAN AS DONGIA,
                                          (C.SOLUONG * S.DONGIABAN * (1 - ISNULL(G.PHANTRAMGIAM, 0) / 100)) AS THANHTIEN
                                          FROM CHITIETBILL C
                                          INNER JOIN SANPHAM S ON C.MASP = S.MASP
                                          LEFT JOIN GIAMGIA G ON C.MAGG = G.MAGG
                                          WHERE C.MASOBILL = @MaSoBill";
                    SqlDataAdapter adapter = new SqlDataAdapter(queryDetail, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@MaSoBill", maSoBill);
                    dtChiTiet.Clear();
                    adapter.Fill(dtChiTiet);

                    // Tính tổng sau khi đã set đúng vatPercent
                    CalculateTotals();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết bill: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaSoBill))
            {
                MessageBox.Show("Vui lòng chọn bill cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isKhoaSo)
            {
                MessageBox.Show("Không thể sửa bill đã khóa sổ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            isEditing = true;
            SetFormState(FormState.Edit);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaSoBill))
            {
                MessageBox.Show("Vui lòng chọn bill cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isKhoaSo)
            {
                MessageBox.Show("Không thể xóa bill đã khóa sổ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa bill này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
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
                        string deleteDetail = "DELETE FROM CHITIETBILL WHERE MASOBILL = @MaSoBill";
                        SqlCommand cmdDetail = new SqlCommand(deleteDetail, conn, trans);
                        cmdDetail.Parameters.AddWithValue("@MaSoBill", currentMaSoBill);
                        cmdDetail.ExecuteNonQuery();

                        string deleteBill = "DELETE FROM DMBILL WHERE MASOBILL = @MaSoBill";
                        SqlCommand cmdBill = new SqlCommand(deleteBill, conn, trans);
                        cmdBill.Parameters.AddWithValue("@MaSoBill", currentMaSoBill);
                        cmdBill.ExecuteNonQuery();

                        trans.Commit();
                        MessageBox.Show("Xóa bill thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                        LoadBills();
                        SetFormState(FormState.View);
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
                MessageBox.Show("Lỗi xóa bill: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            ClearForm();
            SetFormState(FormState.View);
        }

        private void btnLapPhieuThu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaSoBill))
            {
                MessageBox.Show("Vui lòng chọn bill cần lập phiếu thu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!isKhoaSo)
            {
                MessageBox.Show("Vui lòng ghi sổ bill trước khi lập phiếu thu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra phương thức thanh toán
            string pttt = cboPTThanhToan.Text.ToLower();
            if (!pttt.Contains("tiền mặt") && !pttt.Contains("tiền mặt"))
            {
                MessageBox.Show("Bill này không thanh toán bằng tiền mặt!\nChỉ có thể lập phiếu thu cho bill thanh toán tiền mặt.", 
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                FrPhieuThu frPhieuThu = new FrPhieuThu(currentMaSoBill);
                frPhieuThu.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi mở form phiếu thu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLapPhieuBaoCo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaSoBill))
            {
                MessageBox.Show("Vui lòng chọn bill cần lập phiếu báo có!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!isKhoaSo)
            {
                MessageBox.Show("Vui lòng ghi sổ bill trước khi lập phiếu báo có!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra phương thức thanh toán
            string pttt = cboPTThanhToan.Text.ToLower();
            if (!pttt.Contains("chuyển khoản") && !pttt.Contains("chuyển khoản"))
            {
                MessageBox.Show("Bill này không thanh toán bằng chuyển khoản!\nChỉ có thể lập phiếu báo có cho bill thanh toán chuyển khoản.", 
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                FrPhieuBaoCo frPhieuBaoCo = new FrPhieuBaoCo(currentMaSoBill);
                frPhieuBaoCo.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi mở form phiếu báo có: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInBill_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaSoBill))
            {
                MessageBox.Show("Vui lòng chọn bill cần in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    // Lấy thông tin header
                    string queryHeader = @"SELECT b.MASOBILL, b.NGAYLAPBILL, ISNULL(k.TENKH, 'Khách lẻ') AS TENKH,
                        ISNULL(k.DIACHIKH, '') AS DIACHI, ISNULL(k.SDTKH, '') AS SODT,
                        ISNULL(p.TENPTTT, 'Tiền mặt') AS TENPTTT
                        FROM DMBILL b
                        LEFT JOIN KHACHHANG k ON b.MAKH = k.MAKH
                        LEFT JOIN PTTHANHTOAN p ON b.MAPTTT = p.MAPTTT
                        WHERE b.MASOBILL = @MaSoBill";
                    
                    SqlCommand cmdHeader = new SqlCommand(queryHeader, conn);
                    cmdHeader.Parameters.AddWithValue("@MaSoBill", currentMaSoBill);
                    SqlDataReader reader = cmdHeader.ExecuteReader();
                    
                    if (!reader.Read())
                    {
                        MessageBox.Show("Không tìm thấy bill!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        reader.Close();
                        return;
                    }
                    
                    string tenKH = reader["TENKH"].ToString();
                    string diaChi = reader["DIACHI"].ToString();
                    string soDT = reader["SODT"].ToString();
                    DateTime ngayLap = Convert.ToDateTime(reader["NGAYLAPBILL"]);
                    string pttt = reader["TENPTTT"].ToString();
                    reader.Close();
                    
                    // Lấy chi tiết
                    string queryChiTiet = @"SELECT ct.MASP, s.TENSP, s.DVTINH AS DVT,
                        ct.SOLUONG, s.DONGIABAN AS DONGIA,
                        (ct.SOLUONG * s.DONGIABAN * (100 - ISNULL(g.PHANTRAMGIAM, 0)) / 100) AS THANHTIEN,
                        ISNULL(g.PHANTRAMGIAM, 0) AS GIAMGIA
                        FROM CHITIETBILL ct
                        INNER JOIN SANPHAM s ON ct.MASP = s.MASP
                        LEFT JOIN GIAMGIA g ON ct.MAGG = g.MAGG
                        WHERE ct.MASOBILL = @MaSoBill
                        ORDER BY ct.MASP";
                    
                    SqlCommand cmdChiTiet = new SqlCommand(queryChiTiet, conn);
                    cmdChiTiet.Parameters.AddWithValue("@MaSoBill", currentMaSoBill);
                    SqlDataReader readerCT = cmdChiTiet.ExecuteReader();
                    
                    System.Collections.Generic.List<PhieuChiTietItem> chiTiet = new System.Collections.Generic.List<PhieuChiTietItem>();
                    decimal tongTruocVAT = 0;
                    while (readerCT.Read())
                    {
                        decimal thanhTien = Convert.ToDecimal(readerCT["THANHTIEN"]);
                        tongTruocVAT += thanhTien;
                        
                        chiTiet.Add(new PhieuChiTietItem
                        {
                            MaSP = readerCT["MASP"].ToString(),
                            TenSP = readerCT["TENSP"].ToString(),
                            DVT = readerCT["DVT"].ToString(),
                            SoLuong = Convert.ToDecimal(readerCT["SOLUONG"]),
                            DonGia = Convert.ToDecimal(readerCT["DONGIA"]),
                            ThanhTien = thanhTien
                        });
                    }
                    readerCT.Close();
                    
                    // Tính VAT và tổng thanh toán (lấy THUESUAT từ DMBILL - Bắt buộc phải có)
                    decimal vatPercentBill = 0;
                    
                    // Lấy THUESUAT từ DMBILL
                    string queryThueSuatBill = "SELECT THUESUAT FROM DMBILL WHERE MASOBILL = @MaSoBill";
                    SqlCommand cmdThueSuatBill = new SqlCommand(queryThueSuatBill, conn);
                    cmdThueSuatBill.Parameters.AddWithValue("@MaSoBill", currentMaSoBill);
                    object resultThueSuatBill = cmdThueSuatBill.ExecuteScalar();
                    if (resultThueSuatBill != null && resultThueSuatBill != DBNull.Value)
                    {
                        vatPercentBill = Convert.ToDecimal(resultThueSuatBill);
                    }
                    else
                    {
                        // Nếu không có THUESUAT, báo lỗi
                        MessageBox.Show("Bill này chưa có thông tin thuế suất (THUESUAT)! Vui lòng cập nhật thuế suất trước khi in.", 
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    
                    decimal tienVAT = tongTruocVAT * vatPercentBill / 100;
                    decimal tongThanhToan = tongTruocVAT + tienVAT;
                    
                    // Chuẩn bị dữ liệu để in
                    PhieuData data = new PhieuData
                    {
                        MaPhieu = currentMaSoBill,
                        NgayLap = ngayLap,
                        NguoiNop = tenKH,
                        DiaChi = diaChi + (string.IsNullOrEmpty(soDT) ? "" : " - ĐT: " + soDT),
                        LyDo = "Thanh toán: " + pttt,
                        SoTien = tongThanhToan, // Tổng thanh toán sau VAT
                        SoTienChu = PhieuInHelper.DocTienBangChu(tongThanhToan),
                        ChiTiet = chiTiet.ToArray(),
                        // Có thể thêm VAT vào LyDo để hiển thị
                        TKNo = "131", // Phải thu khách hàng
                        TKCo = "511"  // Doanh thu bán hàng
                    };
                    
                    // In bill sử dụng PhieuInHelper với format BTC 200/2014
                    PhieuInHelper printHelper = new PhieuInHelper("BL", data);
                    printHelper.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in bill: " + ex.Message + "\n\n" + ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private enum FormState
        {
            View,
            Add,
            Edit,
            Saved
        }
    }
}
