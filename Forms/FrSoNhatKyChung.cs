using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Linq;

namespace THNNSALEAEON
{
    /// <summary>
    /// Form Sổ Nhật Ký Chung - Hiển thị toàn bộ bút toán theo thời gian
    /// </summary>
    public partial class FrSoNhatKyChung : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;

        public FrSoNhatKyChung()
        {
            InitializeComponent();
        }

        private void FrSoNhatKyChung_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;
            LoadSoNhatKy();
        }

        private void LoadSoNhatKy()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Query lấy tất cả bút toán kèm thông tin bill và phương thức thanh toán
                    // Lấy cả SOCT và MACT để xử lý logic hiển thị số hiệu
                    string query = @"
                        SELECT 
                            B.MABT AS MaBT,
                            C.NGAYCT AS NgayChungTu,
                            C.SOCT AS SoCT,  -- Số chứng từ
                            C.MACT AS MaCT,  -- Mã chứng từ
                            C.MALOAICT AS LoaiChungTu,
                            B.NOIDUNG AS NoiDung,
                            COALESCE(B.TKNO01, '') AS TKNo1,
                            COALESCE(B.TKNO02, '') AS TKNo2,
                            COALESCE(B.TKNO03, '') AS TKNo3,
                            COALESCE(B.TKCO01, '') AS TKCo1,
                            COALESCE(B.TKCO02, '') AS TKCo2,
                            COALESCE(B.TKCO03, '') AS TKCo3,
                            B.SOTIEN AS SoTien,
                            B.SOLUONG AS SoLuong,
                            DM.MASOBILL AS MaBill,
                            DM.MAPTTT AS MaPTTT,
                            P.TENPTTT AS TenPTTT
                        FROM BUTTOAN B
                        INNER JOIN CHUNGTU C ON B.MACT = C.MACT
                        LEFT JOIN DMBILL DM ON C.SOCT = DM.MASOBILL
                        LEFT JOIN PTTHANHTOAN P ON DM.MAPTTT = P.MAPTTT
                        WHERE C.NGAYCT BETWEEN @TuNgay AND @DenNgay
                        ORDER BY C.NGAYCT, C.MACT, B.MABT";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                    cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1));

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dtRaw = new DataTable();
                    adapter.Fill(dtRaw);

                    // Nhóm các chứng từ theo SOCT để xác định chứng từ nào cần loại bỏ
                    // Key: SOCT, Value: List các MACT có cùng SOCT
                    var soCTGroups = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<string, string>>>();
                    foreach (DataRow row in dtRaw.Rows)
                    {
                        string soCT = row["SoCT"]?.ToString() ?? "";
                        string maCT = row["MaCT"]?.ToString() ?? "";
                        string loaiCT = row["LoaiChungTu"]?.ToString() ?? "";
                        
                        if (!string.IsNullOrEmpty(soCT))
                        {
                            if (!soCTGroups.ContainsKey(soCT))
                            {
                                soCTGroups[soCT] = new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<string, string>>();
                            }
                            // Thêm MACT và LoaiCT vào danh sách
                            soCTGroups[soCT].Add(new System.Collections.Generic.KeyValuePair<string, string>(maCT, loaiCT));
                        }
                    }
                    
                    // Xác định các MACT cần loại bỏ (BH có cùng SOCT với PT/PC/PN/BC/TH)
                    var maCTToLoaiBo = new System.Collections.Generic.HashSet<string>();
                    var maCTToSoHieu = new System.Collections.Generic.Dictionary<string, string>();
                    
                    foreach (var soCTGroup in soCTGroups)
                    {
                        string soCT = soCTGroup.Key;
                        var chungTuList = soCTGroup.Value;
                        
                        if (chungTuList.Count > 1)
                        {
                            // SOCT trùng -> tìm PT, PC, PN, BC, TH ưu tiên
                            var uuTien = chungTuList.FirstOrDefault(ct => 
                                ct.Value == "PT" || ct.Value == "PC" || ct.Value == "PN" || 
                                ct.Value == "BC" || ct.Value == "TH");
                            
                            if (!string.IsNullOrEmpty(uuTien.Key))
                            {
                                // Có PT/PC/PN/BC/TH -> loại bỏ tất cả BH có cùng SOCT
                                foreach (var ct in chungTuList)
                                {
                                    if (ct.Value == "BH")
                                    {
                                        // Loại bỏ BH
                                        maCTToLoaiBo.Add(ct.Key);
                                    }
                                    else
                                    {
                                        // Giữ lại PT/PC/PN/BC/TH, số hiệu là MACT của nó
                                        maCTToSoHieu[ct.Key] = uuTien.Key;
                                    }
                                }
                            }
                            else
                            {
                                // Chỉ có BH -> giữ lại tất cả, số hiệu là SOCT
                                foreach (var ct in chungTuList)
                                {
                                    maCTToSoHieu[ct.Key] = soCT;
                                }
                            }
                        }
                        else
                        {
                            // SOCT duy nhất -> số hiệu là SOCT
                            maCTToSoHieu[chungTuList[0].Key] = soCT;
                        }
                    }

                    // Tạo DataTable mới với cấu trúc theo chuẩn Sổ Nhật ký chung
                    DataTable dt = new DataTable();
                    dt.Columns.Add("STT", typeof(int));
                    dt.Columns.Add("NgayGhiSo", typeof(DateTime));
                    dt.Columns.Add("SoHieuCT", typeof(string));
                    dt.Columns.Add("NgayThangCT", typeof(DateTime));
                    dt.Columns.Add("DienGiai", typeof(string));
                    dt.Columns.Add("DaGhiSoCai", typeof(string));
                    dt.Columns.Add("STTDong", typeof(int));
                    dt.Columns.Add("TKNo", typeof(string));
                    dt.Columns.Add("TKCo", typeof(string));
                    dt.Columns.Add("SoPhatSinhNo", typeof(decimal));
                    dt.Columns.Add("SoPhatSinhCo", typeof(decimal));
                    dt.Columns.Add("MaCT", typeof(string));
                    dt.Columns.Add("LoaiCT", typeof(string));

                    // Dictionary để nhóm các bút toán theo nghiệp vụ
                    // Loại bỏ các bút toán của MACT bị loại bỏ
                    var groupedEntries = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<DataRow>>();
                    
                    foreach (DataRow row in dtRaw.Rows)
                    {
                        string maCT = row["MaCT"].ToString();
                        
                        // Bỏ qua các MACT bị loại bỏ
                        if (maCTToLoaiBo.Contains(maCT))
                        {
                            continue;
                        }
                        
                        if (!groupedEntries.ContainsKey(maCT))
                        {
                            groupedEntries[maCT] = new System.Collections.Generic.List<DataRow>();
                        }
                        groupedEntries[maCT].Add(row);
                    }

                    int sttDong = 1;
                    int sttNghiepVu = 1;

                    // Xử lý từng nhóm nghiệp vụ
                    foreach (var group in groupedEntries.OrderBy(g => 
                    {
                        if (g.Value.Count > 0)
                        {
                            return Convert.ToDateTime(g.Value[0]["NgayChungTu"]);
                        }
                        return DateTime.MinValue;
                    }))
                    {
                        var entries = group.Value;
                        if (entries.Count == 0) continue;

                        DataRow firstRow = entries[0];
                        DateTime ngayCT = Convert.ToDateTime(firstRow["NgayChungTu"]);
                        string loaiCT = firstRow["LoaiChungTu"].ToString();
                        string maCT = firstRow["MaCT"].ToString();
                        string soCTValue = firstRow["SoCT"]?.ToString() ?? "";
                        string maBill = firstRow["MaBill"]?.ToString() ?? "";
                        string tenPTTT = firstRow["TenPTTT"]?.ToString() ?? "";

                        // Logic xác định số hiệu chứng từ:
                        // 1. Nếu SOCT trùng và có PT/PC/PN/BC/TH -> lấy MACT của PT/PC/PN/BC/TH đó
                        // 2. Nếu SOCT trùng nhưng chỉ có BH -> lấy SOCT
                        // 3. Nếu SOCT duy nhất -> lấy SOCT
                        string soHieuCT = "";
                        
                        if (maCTToSoHieu.ContainsKey(maCT))
                        {
                            // Đã có trong dictionary -> lấy từ đó
                            soHieuCT = maCTToSoHieu[maCT];
                        }
                        else
                        {
                            // Không có trong dictionary (có thể SOCT rỗng hoặc chứng từ không có trong nhóm) -> dùng SOCT hoặc MACT
                            soHieuCT = !string.IsNullOrEmpty(soCTValue) ? soCTValue : maCT;
                        }

                        // Xử lý theo loại chứng từ
                        if (loaiCT == "BH") // Bán hàng
                        {
                            // Gộp doanh thu (5111) + VAT (33311) vào 1 hàng
                            var revenueEntries5111 = entries.Where(e => 
                                (e["TKCo1"].ToString() == "5111" || e["TKCo1"].ToString().StartsWith("5111"))
                            ).ToList();
                            
                            var revenueEntries33311 = entries.Where(e => 
                                (e["TKCo1"].ToString() == "33311" || e["TKCo1"].ToString().StartsWith("33311"))
                            ).ToList();

                            decimal tongDoanhThu = revenueEntries5111.Count > 0 
                                ? revenueEntries5111.Sum(e => Convert.ToDecimal(e["SoTien"])) 
                                : 0;
                            decimal tongVAT = revenueEntries33311.Count > 0 
                                ? revenueEntries33311.Sum(e => Convert.ToDecimal(e["SoTien"])) 
                                : 0;
                            decimal tongTien = tongDoanhThu + tongVAT; // Gộp VAT vào tổng tiền

                            if (tongTien > 0)
                            {
                                string tkNo = "131";
                                if (revenueEntries5111.Count > 0)
                                {
                                    tkNo = revenueEntries5111[0]["TKNo1"].ToString();
                                }
                                else if (revenueEntries33311.Count > 0)
                                {
                                    tkNo = revenueEntries33311[0]["TKNo1"].ToString();
                                }
                                string tkCo = "5111"; // TK Có: 5111 (doanh thu)

                                DataRow newRow = dt.NewRow();
                                newRow["STT"] = sttNghiepVu;
                                newRow["NgayGhiSo"] = ngayCT;
                                newRow["SoHieuCT"] = soHieuCT;
                                newRow["NgayThangCT"] = ngayCT;
                                newRow["DienGiai"] = $"Ghi nhận doanh thu bán hàng theo Bill số {maBill}";
                                newRow["DaGhiSoCai"] = "";
                                newRow["STTDong"] = sttDong++;
                                newRow["TKNo"] = tkNo; // TK Nợ: 131
                                newRow["TKCo"] = tkCo; // TK Có: 5111
                                newRow["SoPhatSinhNo"] = tongTien; // Tổng tiền (đã gộp VAT)
                                newRow["SoPhatSinhCo"] = tongTien; // Tổng tiền (đã gộp VAT)
                                newRow["MaCT"] = firstRow["MaCT"];
                                newRow["LoaiCT"] = loaiCT;
                                dt.Rows.Add(newRow);
                            }

                            // 2. Thanh toán: Nợ 1111 hoặc 1121 / Có 131
                            var paymentEntries = entries.Where(e =>
                                (e["TKNo1"].ToString() == "1111" || e["TKNo1"].ToString().StartsWith("1111") ||
                                 e["TKNo1"].ToString() == "1121" || e["TKNo1"].ToString().StartsWith("1121")) &&
                                (e["TKCo1"].ToString() == "131" || e["TKCo1"].ToString().StartsWith("131"))
                            ).ToList();

                            if (paymentEntries.Count > 0)
                            {
                                decimal tongThanhToan = paymentEntries.Sum(e => Convert.ToDecimal(e["SoTien"]));
                                string tkNo = paymentEntries[0]["TKNo1"].ToString();
                                string dienGiai = "";
                                
                                if (tkNo == "1121" || tkNo.StartsWith("1121"))
                                {
                                    dienGiai = $"Thu tiền khách hàng thanh toán bill {maBill} qua ngân hàng";
                                }
                                else
                                {
                                    dienGiai = $"Thu tiền bán hàng của khách theo Bill {maBill}";
                                }

                                DataRow newRow = dt.NewRow();
                                newRow["STT"] = sttNghiepVu;
                                newRow["NgayGhiSo"] = ngayCT;
                                newRow["SoHieuCT"] = soHieuCT;
                                newRow["NgayThangCT"] = ngayCT;
                                newRow["DienGiai"] = dienGiai;
                                newRow["DaGhiSoCai"] = "";
                                newRow["STTDong"] = sttDong++;
                                newRow["TKNo"] = tkNo; // TK Nợ: 1111 hoặc 1121
                                newRow["TKCo"] = "131"; // TK Có: 131
                                newRow["SoPhatSinhNo"] = tongThanhToan;
                                newRow["SoPhatSinhCo"] = 0;
                                newRow["MaCT"] = firstRow["MaCT"];
                                newRow["LoaiCT"] = loaiCT;
                                dt.Rows.Add(newRow);
                            }

                            // 3. Giá vốn: Nợ 632 / Có 156
                            var costEntries = entries.Where(e =>
                                (e["TKNo1"].ToString() == "632" || e["TKNo1"].ToString().StartsWith("632")) &&
                                (e["TKCo1"].ToString() == "156" || e["TKCo1"].ToString().StartsWith("156"))
                            ).ToList();

                            if (costEntries.Count > 0)
                            {
                                decimal tongGiaVon = costEntries.Sum(e => Convert.ToDecimal(e["SoTien"]));

                                DataRow newRow = dt.NewRow();
                                newRow["STT"] = sttNghiepVu;
                                newRow["NgayGhiSo"] = ngayCT;
                                newRow["SoHieuCT"] = soHieuCT;
                                newRow["NgayThangCT"] = ngayCT;
                                newRow["DienGiai"] = $"Xuất kho hàng bán theo Bill số {maBill}, ghi nhận giá vốn";
                                newRow["DaGhiSoCai"] = "";
                                newRow["STTDong"] = sttDong++;
                                newRow["TKNo"] = "632"; // TK Nợ: 632
                                newRow["TKCo"] = "156"; // TK Có: 156
                                newRow["SoPhatSinhNo"] = tongGiaVon;
                                newRow["SoPhatSinhCo"] = 0;
                                newRow["MaCT"] = firstRow["MaCT"];
                                newRow["LoaiCT"] = loaiCT;
                                dt.Rows.Add(newRow);
                            }
                        }
                        else if (loaiCT == "TH") // Trả hàng
                        {
                            // Gộp giảm doanh thu (5212) + giảm VAT (33311) vào 1 hàng
                            var returnEntries5212 = entries.Where(e =>
                                (e["TKNo1"].ToString() == "5212" || e["TKNo1"].ToString().StartsWith("5212"))
                            ).ToList();
                            
                            var returnEntries33311 = entries.Where(e =>
                                (e["TKNo1"].ToString() == "33311" || e["TKNo1"].ToString().StartsWith("33311"))
                            ).ToList();

                            decimal tongGiamDoanhThu = returnEntries5212.Count > 0 
                                ? returnEntries5212.Sum(e => Convert.ToDecimal(e["SoTien"])) 
                                : 0;
                            decimal tongGiamVAT = returnEntries33311.Count > 0 
                                ? returnEntries33311.Sum(e => Convert.ToDecimal(e["SoTien"])) 
                                : 0;
                            decimal tongTien = tongGiamDoanhThu + tongGiamVAT; // Gộp VAT vào tổng tiền

                            if (tongTien > 0)
                            {
                                DataRow newRow = dt.NewRow();
                                newRow["STT"] = sttNghiepVu;
                                newRow["NgayGhiSo"] = ngayCT;
                                newRow["SoHieuCT"] = soHieuCT;
                                newRow["NgayThangCT"] = ngayCT;
                                newRow["DienGiai"] = $"Phiếu trả hàng – giảm doanh thu theo Bill {maBill}";
                                newRow["DaGhiSoCai"] = "";
                                newRow["STTDong"] = sttDong++;
                                newRow["TKNo"] = "5212"; // TK Nợ: 5212
                                newRow["TKCo"] = "131"; // TK Có: 131
                                newRow["SoPhatSinhNo"] = tongTien; // Tổng tiền (đã gộp VAT)
                                newRow["SoPhatSinhCo"] = 0;
                                newRow["MaCT"] = firstRow["MaCT"];
                                newRow["LoaiCT"] = loaiCT;
                                dt.Rows.Add(newRow);
                            }

                            // 2. Nhập kho: Nợ 156 / Có 632
                            var returnInventoryEntries = entries.Where(e =>
                                (e["TKNo1"].ToString() == "156" || e["TKNo1"].ToString().StartsWith("156")) &&
                                (e["TKCo1"].ToString() == "632" || e["TKCo1"].ToString().StartsWith("632"))
                            ).ToList();

                            if (returnInventoryEntries.Count > 0)
                            {
                                decimal tongNhapKho = returnInventoryEntries.Sum(e => Convert.ToDecimal(e["SoTien"]));

                                DataRow newRow = dt.NewRow();
                                newRow["STT"] = sttNghiepVu;
                                newRow["NgayGhiSo"] = ngayCT;
                                newRow["SoHieuCT"] = soHieuCT;
                                newRow["NgayThangCT"] = ngayCT;
                                newRow["DienGiai"] = $"Phiếu nhập kho – đưa hàng về kho theo Bill {maBill}";
                                newRow["DaGhiSoCai"] = "";
                                newRow["STTDong"] = sttDong++;
                                newRow["TKNo"] = "156"; // TK Nợ: 156
                                newRow["TKCo"] = "632"; // TK Có: 632
                                newRow["SoPhatSinhNo"] = tongNhapKho;
                                newRow["SoPhatSinhCo"] = 0;
                                newRow["MaCT"] = firstRow["MaCT"];
                                newRow["LoaiCT"] = loaiCT;
                                dt.Rows.Add(newRow);
                            }

                            // 3. Hoàn tiền: Nợ 131 / Có 1111
                            var refundEntries = entries.Where(e =>
                                (e["TKNo1"].ToString() == "131" || e["TKNo1"].ToString().StartsWith("131")) &&
                                (e["TKCo1"].ToString() == "1111" || e["TKCo1"].ToString().StartsWith("1111"))
                            ).ToList();

                            if (refundEntries.Count > 0)
                            {
                                decimal tongHoanTien = refundEntries.Sum(e => Convert.ToDecimal(e["SoTien"]));

                                DataRow newRow = dt.NewRow();
                                newRow["STT"] = sttNghiepVu;
                                newRow["NgayGhiSo"] = ngayCT;
                                newRow["SoHieuCT"] = soHieuCT;
                                newRow["NgayThangCT"] = ngayCT;
                                newRow["DienGiai"] = $"Phiếu chi – hoàn tiền cho khách theo Bill {maBill}";
                                newRow["DaGhiSoCai"] = "";
                                newRow["STTDong"] = sttDong++;
                                newRow["TKNo"] = "131"; // TK Nợ: 131
                                newRow["TKCo"] = "1111"; // TK Có: 1111
                                newRow["SoPhatSinhNo"] = tongHoanTien;
                                newRow["SoPhatSinhCo"] = 0;
                                newRow["MaCT"] = firstRow["MaCT"];
                                newRow["LoaiCT"] = loaiCT;
                                dt.Rows.Add(newRow);
                            }
                        }
                        else if (loaiCT == "PT") // Phiếu thu
                        {
                            // Gộp tổng trước VAT + VAT vào 1 hàng
                            // 1. Bút toán chính: Nợ 1111/1121 / Có 131 (Tổng trước VAT)
                            var ptMainEntries = entries.Where(e =>
                                (e["TKNo1"].ToString() == "1111" || e["TKNo1"].ToString().StartsWith("1111") ||
                                 e["TKNo1"].ToString() == "1121" || e["TKNo1"].ToString().StartsWith("1121")) &&
                                (e["TKCo1"].ToString() == "131" || e["TKCo1"].ToString().StartsWith("131"))
                            ).ToList();

                            // 2. Bút toán VAT: Nợ 131 / Có 33311
                            var ptVATEntries = entries.Where(e =>
                                (e["TKNo1"].ToString() == "131" || e["TKNo1"].ToString().StartsWith("131")) &&
                                (e["TKCo1"].ToString() == "33311" || e["TKCo1"].ToString().StartsWith("33311"))
                            ).ToList();

                            decimal tongTruocVAT = ptMainEntries.Count > 0 
                                ? ptMainEntries.Sum(e => Convert.ToDecimal(e["SoTien"])) 
                                : 0;
                            decimal tongVAT = ptVATEntries.Count > 0 
                                ? ptVATEntries.Sum(e => Convert.ToDecimal(e["SoTien"])) 
                                : 0;
                            decimal tongTien = tongTruocVAT + tongVAT; // Gộp VAT vào tổng tiền

                            if (tongTien > 0)
                            {
                                string tkNo = "1111";
                                if (ptMainEntries.Count > 0)
                                {
                                    tkNo = ptMainEntries[0]["TKNo1"].ToString();
                                }
                                string tkCo = "131"; // TK Có: 131

                                DataRow newRow = dt.NewRow();
                                newRow["STT"] = sttNghiepVu;
                                newRow["NgayGhiSo"] = ngayCT;
                                newRow["SoHieuCT"] = soHieuCT;
                                newRow["NgayThangCT"] = ngayCT;
                                newRow["DienGiai"] = firstRow["NoiDung"].ToString();
                                newRow["DaGhiSoCai"] = "";
                                newRow["STTDong"] = sttDong++;
                                newRow["TKNo"] = tkNo; // TK Nợ: 1111 hoặc 1121
                                newRow["TKCo"] = tkCo; // TK Có: 131
                                newRow["SoPhatSinhNo"] = tongTien; // Tổng tiền (đã gộp VAT)
                                newRow["SoPhatSinhCo"] = tongTien; // Tổng tiền (đã gộp VAT)
                                newRow["MaCT"] = firstRow["MaCT"];
                                newRow["LoaiCT"] = loaiCT;
                                dt.Rows.Add(newRow);
                            }
                        }
                        else if (loaiCT == "BC") // Phiếu Báo Có
                        {
                            // Gộp VAT vào tổng tiền - chỉ hiển thị 1 dòng
                            // Lấy bút toán chính: Nợ 1121 / Có 131 (Tổng trước VAT)
                            var bcMainEntries = entries.Where(e =>
                                (e["TKNo1"].ToString() == "1121" || e["TKNo1"].ToString().StartsWith("1121")) &&
                                (e["TKCo1"].ToString() == "131" || e["TKCo1"].ToString().StartsWith("131"))
                            ).ToList();

                            // Lấy bút toán VAT: Nợ 131 / Có 33311
                            var bcVATEntries = entries.Where(e =>
                                (e["TKNo1"].ToString() == "131" || e["TKNo1"].ToString().StartsWith("131")) &&
                                (e["TKCo1"].ToString() == "33311" || e["TKCo1"].ToString().StartsWith("33311"))
                            ).ToList();

                            // Tính tổng tiền (bao gồm cả VAT)
                            decimal tongTruocVAT = bcMainEntries.Count > 0 
                                ? bcMainEntries.Sum(e => Convert.ToDecimal(e["SoTien"])) 
                                : 0;
                            decimal tongVAT = bcVATEntries.Count > 0 
                                ? bcVATEntries.Sum(e => Convert.ToDecimal(e["SoTien"])) 
                                : 0;
                            decimal tongTien = tongTruocVAT + tongVAT; // Gộp VAT vào tổng tiền

                            if (tongTien > 0)
                            {
                                string tkNo = "1121"; // TK Nợ: 1121 (Tiền gửi ngân hàng)
                                if (bcMainEntries.Count > 0)
                                {
                                    tkNo = bcMainEntries[0]["TKNo1"].ToString();
                                }
                                string tkCo = "131"; // TK Có: 131

                                DataRow newRow = dt.NewRow();
                                newRow["STT"] = sttNghiepVu;
                                newRow["NgayGhiSo"] = ngayCT;
                                newRow["SoHieuCT"] = soHieuCT;
                                newRow["NgayThangCT"] = ngayCT;
                                newRow["DienGiai"] = firstRow["NoiDung"].ToString();
                                newRow["DaGhiSoCai"] = "";
                                newRow["STTDong"] = sttDong++;
                                newRow["TKNo"] = tkNo; // TK Nợ: 1121
                                newRow["TKCo"] = tkCo; // TK Có: 131
                                newRow["SoPhatSinhNo"] = tongTien; // Tổng tiền (đã gộp VAT)
                                newRow["SoPhatSinhCo"] = tongTien; // Tổng tiền (đã gộp VAT)
                                newRow["MaCT"] = firstRow["MaCT"];
                                newRow["LoaiCT"] = loaiCT;
                                dt.Rows.Add(newRow);
                            }
                        }
                        else if (loaiCT == "PC") // Phiếu chi
                        {
                            // Gộp tổng trước VAT + VAT vào 1 hàng
                            // 1. Bút toán chính: Nợ 1111/1121 / Có 131 (Tổng trước VAT)
                            var pcMainEntries = entries.Where(e =>
                                (e["TKNo1"].ToString() == "1111" || e["TKNo1"].ToString().StartsWith("1111") ||
                                 e["TKNo1"].ToString() == "1121" || e["TKNo1"].ToString().StartsWith("1121")) &&
                                (e["TKCo1"].ToString() == "131" || e["TKCo1"].ToString().StartsWith("131"))
                            ).ToList();

                            // 2. Bút toán VAT: Nợ 1111/1121 / Có 33311
                            var pcVATEntries = entries.Where(e =>
                                (e["TKNo1"].ToString() == "1111" || e["TKNo1"].ToString().StartsWith("1111") ||
                                 e["TKNo1"].ToString() == "1121" || e["TKNo1"].ToString().StartsWith("1121")) &&
                                (e["TKCo1"].ToString() == "33311" || e["TKCo1"].ToString().StartsWith("33311"))
                            ).ToList();

                            decimal tongTruocVAT = pcMainEntries.Count > 0 
                                ? pcMainEntries.Sum(e => Convert.ToDecimal(e["SoTien"])) 
                                : 0;
                            decimal tongVAT = pcVATEntries.Count > 0 
                                ? pcVATEntries.Sum(e => Convert.ToDecimal(e["SoTien"])) 
                                : 0;
                            decimal tongTien = tongTruocVAT + tongVAT; // Gộp VAT vào tổng tiền

                            if (tongTien > 0)
                            {
                                string tkNo = "1111"; // TK Nợ: 1111 hoặc 1121
                                if (pcMainEntries.Count > 0)
                                {
                                    tkNo = pcMainEntries[0]["TKNo1"].ToString();
                                }
                                else if (pcVATEntries.Count > 0)
                                {
                                    tkNo = pcVATEntries[0]["TKNo1"].ToString();
                                }
                                string tkCo = "131"; // TK Có: 131

                                DataRow newRow = dt.NewRow();
                                newRow["STT"] = sttNghiepVu;
                                newRow["NgayGhiSo"] = ngayCT;
                                newRow["SoHieuCT"] = soHieuCT;
                                newRow["NgayThangCT"] = ngayCT;
                                newRow["DienGiai"] = firstRow["NoiDung"].ToString();
                                newRow["DaGhiSoCai"] = "";
                                newRow["STTDong"] = sttDong++;
                                newRow["TKNo"] = tkNo; // TK Nợ: 1111 hoặc 1121
                                newRow["TKCo"] = tkCo; // TK Có: 131
                                newRow["SoPhatSinhNo"] = tongTien; // Tổng tiền (đã gộp VAT)
                                newRow["SoPhatSinhCo"] = tongTien; // Tổng tiền (đã gộp VAT)
                                newRow["MaCT"] = firstRow["MaCT"];
                                newRow["LoaiCT"] = loaiCT;
                                dt.Rows.Add(newRow);
                            }
                        }
                        else if (loaiCT == "PN") // Phiếu nhập kho
                        {
                            // Phiếu nhập kho: Nợ 156/155 / Có 632 (không có VAT)
                            var pnEntries = entries.Where(e =>
                                (e["TKNo1"].ToString() == "156" || e["TKNo1"].ToString().StartsWith("156") ||
                                 e["TKNo1"].ToString() == "155" || e["TKNo1"].ToString().StartsWith("155")) &&
                                (e["TKCo1"].ToString() == "632" || e["TKCo1"].ToString().StartsWith("632"))
                            ).ToList();

                            if (pnEntries.Count > 0)
                            {
                                decimal tongTien = pnEntries.Sum(e => Convert.ToDecimal(e["SoTien"]));
                                string tkNo = pnEntries[0]["TKNo1"].ToString();
                                string tkCo = "632"; // TK Có: 632

                                DataRow newRow = dt.NewRow();
                                newRow["STT"] = sttNghiepVu;
                                newRow["NgayGhiSo"] = ngayCT;
                                newRow["SoHieuCT"] = soHieuCT;
                                newRow["NgayThangCT"] = ngayCT;
                                newRow["DienGiai"] = firstRow["NoiDung"].ToString();
                                newRow["DaGhiSoCai"] = "";
                                newRow["STTDong"] = sttDong++;
                                newRow["TKNo"] = tkNo; // TK Nợ: 156 hoặc 155
                                newRow["TKCo"] = tkCo; // TK Có: 632
                                newRow["SoPhatSinhNo"] = tongTien;
                                newRow["SoPhatSinhCo"] = 0;
                                newRow["MaCT"] = firstRow["MaCT"];
                                newRow["LoaiCT"] = loaiCT;
                                dt.Rows.Add(newRow);
                            }
                        }
                        else
                        {
                            // Các loại chứng từ khác: hiển thị từng bút toán riêng
                            foreach (var entry in entries)
                            {
                                decimal soTien = Convert.ToDecimal(entry["SoTien"]);
                                string tkNo = entry["TKNo1"].ToString();
                                string tkCo = entry["TKCo1"].ToString();

                                DataRow newRow = dt.NewRow();
                                newRow["STT"] = sttNghiepVu;
                                newRow["NgayGhiSo"] = ngayCT;
                                newRow["SoHieuCT"] = soHieuCT;
                                newRow["NgayThangCT"] = ngayCT;
                                newRow["DienGiai"] = entry["NoiDung"].ToString();
                                newRow["DaGhiSoCai"] = "";
                                newRow["STTDong"] = sttDong++;
                                newRow["TKNo"] = tkNo; // TK Nợ
                                newRow["TKCo"] = tkCo; // TK Có
                                newRow["SoPhatSinhNo"] = soTien;
                                newRow["SoPhatSinhCo"] = soTien;
                                newRow["MaCT"] = firstRow["MaCT"];
                                newRow["LoaiCT"] = loaiCT;
                                dt.Rows.Add(newRow);
                            }
                        }

                        sttNghiepVu++;
                    }

                    dgvSoNhatKy.DataSource = dt;

                    // Format columns theo chuẩn Sổ Nhật ký chung
                    if (dgvSoNhatKy.Columns.Contains("STT"))
                    {
                        dgvSoNhatKy.Columns["STT"].HeaderText = "STT";
                        dgvSoNhatKy.Columns["STT"].Width = 50;
                    }
                    if (dgvSoNhatKy.Columns.Contains("NgayGhiSo"))
                    {
                        dgvSoNhatKy.Columns["NgayGhiSo"].HeaderText = "Ngày, tháng ghi sổ";
                        dgvSoNhatKy.Columns["NgayGhiSo"].DefaultCellStyle.Format = "dd/MM/yyyy";
                        dgvSoNhatKy.Columns["NgayGhiSo"].Width = 100;
                    }
                    if (dgvSoNhatKy.Columns.Contains("SoHieuCT"))
                    {
                        dgvSoNhatKy.Columns["SoHieuCT"].HeaderText = "Số hiệu";
                        dgvSoNhatKy.Columns["SoHieuCT"].Width = 100;
                    }
                    if (dgvSoNhatKy.Columns.Contains("NgayThangCT"))
                    {
                        dgvSoNhatKy.Columns["NgayThangCT"].HeaderText = "Ngày, tháng";
                        dgvSoNhatKy.Columns["NgayThangCT"].DefaultCellStyle.Format = "dd/MM/yyyy";
                        dgvSoNhatKy.Columns["NgayThangCT"].Width = 100;
                    }
                    if (dgvSoNhatKy.Columns.Contains("DienGiai"))
                    {
                        dgvSoNhatKy.Columns["DienGiai"].HeaderText = "Diễn giải";
                        dgvSoNhatKy.Columns["DienGiai"].Width = 300;
                    }
                    if (dgvSoNhatKy.Columns.Contains("TKNo"))
                    {
                        dgvSoNhatKy.Columns["TKNo"].HeaderText = "TK Nợ";
                        dgvSoNhatKy.Columns["TKNo"].Width = 80;
                        dgvSoNhatKy.Columns["TKNo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                    if (dgvSoNhatKy.Columns.Contains("TKCo"))
                    {
                        dgvSoNhatKy.Columns["TKCo"].HeaderText = "TK Có";
                        dgvSoNhatKy.Columns["TKCo"].Width = 80;
                        dgvSoNhatKy.Columns["TKCo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                    if (dgvSoNhatKy.Columns.Contains("SoPhatSinhNo"))
                    {
                        dgvSoNhatKy.Columns["SoPhatSinhNo"].HeaderText = "Số phát sinh Nợ";
                        dgvSoNhatKy.Columns["SoPhatSinhNo"].DefaultCellStyle.Format = "N0";
                        dgvSoNhatKy.Columns["SoPhatSinhNo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        dgvSoNhatKy.Columns["SoPhatSinhNo"].Width = 120;
                    }
                    if (dgvSoNhatKy.Columns.Contains("SoPhatSinhCo"))
                    {
                        dgvSoNhatKy.Columns["SoPhatSinhCo"].HeaderText = "Số phát sinh Có";
                        dgvSoNhatKy.Columns["SoPhatSinhCo"].DefaultCellStyle.Format = "N0";
                        dgvSoNhatKy.Columns["SoPhatSinhCo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        dgvSoNhatKy.Columns["SoPhatSinhCo"].Width = 120;
                    }

                    // Hide columns không cần hiển thị
                    if (dgvSoNhatKy.Columns.Contains("DaGhiSoCai")) dgvSoNhatKy.Columns["DaGhiSoCai"].Visible = false;
                    if (dgvSoNhatKy.Columns.Contains("STTDong")) dgvSoNhatKy.Columns["STTDong"].Visible = false;
                    if (dgvSoNhatKy.Columns.Contains("MaCT")) dgvSoNhatKy.Columns["MaCT"].Visible = false;
                    if (dgvSoNhatKy.Columns.Contains("LoaiCT")) dgvSoNhatKy.Columns["LoaiCT"].Visible = false;

                    // Calculate totals
                    decimal tongNo = 0;
                    decimal tongCo = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        tongNo += Convert.ToDecimal(row["SoPhatSinhNo"]);
                        tongCo += Convert.ToDecimal(row["SoPhatSinhCo"]);
                    }
                    txtTongTien.Text = (tongNo + tongCo).ToString("N0");
                    lblSoGhiSo.Text = $"Tổng số: {dt.Rows.Count} nghiệp vụ";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải sổ nhật ký: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            LoadSoNhatKy();
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvSoNhatKy.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tạo danh sách chi tiết
                var chiTietList = new System.Collections.Generic.List<SoNhatKyChiTiet>();
                
                foreach (DataGridViewRow row in dgvSoNhatKy.Rows)
                {
                    if (row.IsNewRow) continue;

                    decimal soTienNo = Convert.ToDecimal(row.Cells["SoPhatSinhNo"].Value ?? 0);
                    decimal soTienCo = Convert.ToDecimal(row.Cells["SoPhatSinhCo"].Value ?? 0);

                    string tkNo = row.Cells["TKNo"].Value?.ToString() ?? "";
                    string tkCo = row.Cells["TKCo"].Value?.ToString() ?? "";
                    
                    chiTietList.Add(new SoNhatKyChiTiet
                    {
                        NgayChungTu = Convert.ToDateTime(row.Cells["NgayGhiSo"].Value),
                        SoChungTu = row.Cells["SoHieuCT"].Value?.ToString() ?? "",
                        LoaiChungTu = row.Cells["LoaiCT"].Value?.ToString() ?? "",
                        NoiDung = row.Cells["DienGiai"].Value?.ToString() ?? "",
                        TKNo = tkNo,
                        TKCo = tkCo,
                        SoTien = soTienNo + soTienCo, // Tổng để tính tổng cộng
                        SoTienNo = soTienNo,
                        SoTienCo = soTienCo
                    });
                }

                // Parse tổng tiền
                decimal tongTien = 0;
                decimal.TryParse(txtTongTien.Text.Replace(",", ""), out tongTien);

                // Tạo dữ liệu in
                PhieuData data = new PhieuData
                {
                    TuNgay = dtpTuNgay.Value,
                    DenNgay = dtpDenNgay.Value,
                    SoButToan = chiTietList.Count,
                    SoTien = tongTien,
                    ChiTietSoNhatKy = chiTietList.ToArray()
                };

                PhieuInHelper printHelper = new PhieuInHelper("SNK", data);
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
