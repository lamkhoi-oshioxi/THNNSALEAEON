using System;
using System.Data.SqlClient;

namespace THNNSALEAEON
{
    /// <summary>
    /// Helper class để sinh mã chứng từ tự động
    /// Format: MALOAICT + DDMMYY + ### (3 số tăng dần)
    /// Ví dụ: BH210124001, PT210124002, PTH210124003
    /// </summary>
    public static class ChungTuHelper
    {
        private static string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;

        /// <summary>
        /// Sinh mã chứng từ tự động - Đảm bảo không trùng
        /// </summary>
        /// <param name="maLoaiCT">Mã loại chứng từ: BH, PT, PC, BC, PN, PX, PTH</param>
        /// <param name="ngayLap">Ngày lập chứng từ (mặc định là hôm nay)</param>
        /// <returns>Mã chứng từ mới (VD: BH210124001)</returns>
        public static string SinhMaChungTu(string maLoaiCT, DateTime? ngayLap = null)
        {
            if (string.IsNullOrEmpty(maLoaiCT))
                throw new ArgumentException("Mã loại chứng từ không được để trống!");

            // Chuẩn hóa mã loại CT
            maLoaiCT = maLoaiCT.ToUpper().Trim();

            // Kiểm tra mã loại CT hợp lệ
            string[] validTypes = { "BH", "PT", "PC", "BC", "PN", "PX", "PTH" };
            if (Array.IndexOf(validTypes, maLoaiCT) == -1)
                throw new ArgumentException($"Mã loại chứng từ không hợp lệ! Chỉ chấp nhận: {string.Join(", ", validTypes)}");

            DateTime date = ngayLap ?? DateTime.Now;
            string datePart = date.ToString("ddMMyy"); // Format: DDMMYY (210124 = 21/01/2024)

            string prefix = maLoaiCT + datePart; // VD: BH210124, PTH210124

            // Map mã loại CT để tìm trong database (PTH -> TH)
            string maLoaiCTInDB = maLoaiCT;
            if (maLoaiCT == "PTH")
            {
                maLoaiCTInDB = "TH"; // Trong database, phiếu trả hàng dùng MALOAICT = 'TH'
            }

            int maxRetries = 100; // Tối đa 100 lần thử để tránh vòng lặp vô hạn
            int retryCount = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string newMaCT = "";
                    bool isUnique = false;

                    while (!isUnique && retryCount < maxRetries)
                    {
                        // Tìm số thứ tự lớn nhất trong ngày với prefix này
                        // Sử dụng maLoaiCTInDB để tìm trong database
                        string query = @"
                            SELECT TOP 1 MACT 
                            FROM CHUNGTU 
                            WHERE MALOAICT = @MaLoaiCT 
                              AND MACT LIKE @Prefix + '%'
                              AND CONVERT(DATE, NGAYCT) = @NgayLap
                            ORDER BY MACT DESC";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@MaLoaiCT", maLoaiCTInDB);
                        cmd.Parameters.AddWithValue("@Prefix", prefix);
                        cmd.Parameters.AddWithValue("@NgayLap", date.Date);

                        object result = cmd.ExecuteScalar();

                        int nextNumber = 1;

                        if (result != null)
                        {
                            string lastMaCT = result.ToString();
                            // Lấy 3 số cuối (VD: BH210124001 -> 001)
                            if (lastMaCT.Length >= 3)
                            {
                                string lastNumberStr = lastMaCT.Substring(lastMaCT.Length - 3);
                                if (int.TryParse(lastNumberStr, out int lastNumber))
                                {
                                    nextNumber = lastNumber + 1;
                                }
                            }
                        }

                        // Sinh mã mới: prefix + 3 số (001, 002, ...)
                        newMaCT = prefix + nextNumber.ToString("000");

                        // Kiểm tra mã có trùng không
                        string checkQuery = "SELECT COUNT(*) FROM CHUNGTU WHERE MACT = @MaCT";
                        SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                        checkCmd.Parameters.AddWithValue("@MaCT", newMaCT);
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
                        throw new Exception($"Không thể sinh mã chứng từ duy nhất sau {maxRetries} lần thử!");
                    }

                    return newMaCT;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi sinh mã chứng từ: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Kiểm tra mã chứng từ đã tồn tại chưa
        /// </summary>
        public static bool KiemTraMaTonTai(string maCT)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM CHUNGTU WHERE MACT = @MaCT";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaCT", maCT);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Lấy tên loại chứng từ
        /// </summary>
        public static string LayTenLoaiChungTu(string maLoaiCT)
        {
            switch (maLoaiCT?.ToUpper())
            {
                case "BH": return "Bán hàng";
                case "PT": return "Phiếu thu";
                case "PC": return "Phiếu chi";
                case "BC": return "Báo có ngân hàng";
                case "PN": return "Phiếu nhập kho";
                case "PX": return "Phiếu xuất kho";
                case "PTH": return "Phiếu trả hàng";
                default: return "Không xác định";
            }
        }

        /// <summary>
        /// Đặt connection string tùy chỉnh (nếu cần)
        /// </summary>
        public static void SetConnectionString(string connStr)
        {
            connectionString = connStr;
        }

        /// <summary>
        /// Format tiền tệ với dấu chấm (.) làm dấu phân cách hàng nghìn
        /// Ví dụ: 1000000 -> "1.000.000"
        /// </summary>
        /// <param name="amount">Số tiền cần format</param>
        /// <param name="decimals">Số chữ số thập phân (mặc định 0)</param>
        /// <returns>Chuỗi tiền tệ đã format</returns>
        public static string FormatMoney(decimal amount, int decimals = 0)
        {
            if (decimals == 0)
            {
                // Format không có phần thập phân: 1000000 -> "1.000.000"
                return amount.ToString("N0").Replace(",", ".");
            }
            else
            {
                // Format có phần thập phân: 1000000.50 -> "1.000.000,50"
                string formatted = amount.ToString($"N{decimals}");
                // Thay thế dấu phân cách hàng nghìn từ "," thành "."
                // Nhưng giữ lại dấu phân cách thập phân
                int lastCommaIndex = formatted.LastIndexOf(',');
                if (lastCommaIndex > 0)
                {
                    string integerPart = formatted.Substring(0, lastCommaIndex).Replace(",", ".");
                    string decimalPart = formatted.Substring(lastCommaIndex);
                    return integerPart + decimalPart;
                }
                return formatted.Replace(",", ".");
            }
        }

        /// <summary>
        /// Format tiền tệ với dấu chấm (.) làm dấu phân cách hàng nghìn (overload cho double)
        /// </summary>
        public static string FormatMoney(double amount, int decimals = 0)
        {
            return FormatMoney((decimal)amount, decimals);
        }

        /// <summary>
        /// Format tiền tệ với dấu chấm (.) làm dấu phân cách hàng nghìn (overload cho int)
        /// </summary>
        public static string FormatMoney(int amount, int decimals = 0)
        {
            return FormatMoney((decimal)amount, decimals);
        }
    }
}
