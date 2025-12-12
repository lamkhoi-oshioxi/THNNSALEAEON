using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace THNNSALEAEON
{
    /// <summary>
    /// Form Báo Cáo Bill - Hiển thị danh sách bill theo thời gian
    /// </summary>
    public partial class FrBaoCaoBill : Form
    {
        private string connectionString = Properties.Settings.Default.THNNSALEAEONConnectionString;

        public FrBaoCaoBill()
        {
            InitializeComponent();
        }

        private void FrBaoCaoBill_Load(object sender, EventArgs e)
        {
            // Khởi tạo giá trị mặc định cho date picker
            dtpTuNgay.Value = DateTime.Now.AddMonths(-1);
            dtpDenNgay.Value = DateTime.Now;
            
            // Load dữ liệu ban đầu
            LoadBaoCao();
        }

        private void LoadBaoCao()
        {
            try
            {
                // Kiểm tra ReportViewer
                if (reportViewer1 == null)
                {
                    MessageBox.Show("Lỗi: ReportViewer chưa được khởi tạo!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Cấu hình Report RDLC - Tìm file trong thư mục ứng dụng
                string appPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                string rdlcPath = System.IO.Path.Combine(appPath, "Reports", "ReportBill.rdlc");
                
                // Nếu không tìm thấy, thử đường dẫn hiện tại
                if (!System.IO.File.Exists(rdlcPath))
                {
                    rdlcPath = System.IO.Path.Combine(Application.StartupPath, "Reports", "ReportBill.rdlc");
                }
                
                // Nếu vẫn không tìm thấy, thử đường dẫn gốc project
                if (!System.IO.File.Exists(rdlcPath))
                {
                    string projectPath = System.IO.Directory.GetCurrentDirectory();
                    rdlcPath = System.IO.Path.Combine(projectPath, "Reports", "ReportBill.rdlc");
                }
                
                if (System.IO.File.Exists(rdlcPath))
                {
                    reportViewer1.LocalReport.ReportPath = rdlcPath;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy file ReportBill.rdlc.\n\n" +
                                   "Vui lòng đảm bảo file ReportBill.rdlc có trong thư mục Reports.\n\n" +
                                   "Đã tìm tại:\n- " + System.IO.Path.Combine(appPath, "Reports") + "\n- " + System.IO.Path.Combine(Application.StartupPath, "Reports") + 
                                   "\n- " + System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "Reports"), 
                                   "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Query lấy thông tin Bill kèm chi tiết với điều kiện tìm kiếm
                    string query = @"
                        SELECT 
                            B.MASOBILL,
                            B.NGAYLAPBILL,
                            B.LOAIBILL,
                            B.KHOASO,
                            ISNULL(KH.TENKH, N'Khách lẻ') AS TENKH,
                            ISNULL(KH.SDTKH, N'') AS SDT,
                            ISNULL(NV.TENNV, N'') AS TENNV,
                            ISNULL(PTT.TENPTTT, N'Tiền mặt') AS TENPTTT,
                            CB.MASP,
                            SP.TENSP,
                            SP.DVTINH AS DVT,
                            CB.SOLUONG,
                            SP.DONGIABAN AS DONGIA,
                            (CB.SOLUONG * SP.DONGIABAN * (100 - ISNULL(G.PHANTRAMGIAM, 0)) / 100) AS THANHTIEN
                        FROM DMBILL B
                        LEFT JOIN KHACHHANG KH ON B.MAKH = KH.MAKH
                        LEFT JOIN NHANVIEN_ NV ON B.MANV = NV.MANV
                        LEFT JOIN PTTHANHTOAN PTT ON B.MAPTTT = PTT.MAPTTT
                        LEFT JOIN CHITIETBILL CB ON B.MASOBILL = CB.MASOBILL
                        LEFT JOIN SANPHAM SP ON CB.MASP = SP.MASP
                        LEFT JOIN GIAMGIA G ON CB.MAGG = G.MAGG
                        WHERE 1=1";

                    // Thêm điều kiện tìm kiếm - Luôn có điều kiện ngày
                    query += " AND B.NGAYLAPBILL >= @TuNgay AND B.NGAYLAPBILL <= @DenNgay";

                    if (!string.IsNullOrWhiteSpace(txtMaBill.Text))
                    {
                        query += " AND B.MASOBILL LIKE @MaBill";
                    }

                    if (!string.IsNullOrWhiteSpace(txtTenKH.Text))
                    {
                        query += " AND KH.TENKH LIKE @TenKH";
                    }

                    query += " ORDER BY B.NGAYLAPBILL DESC, B.MASOBILL DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    
                    // Thêm parameters - Luôn có ngày
                    cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                    cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1));

                    if (!string.IsNullOrWhiteSpace(txtMaBill.Text))
                    {
                        cmd.Parameters.AddWithValue("@MaBill", "%" + txtMaBill.Text.Trim() + "%");
                    }

                    if (!string.IsNullOrWhiteSpace(txtTenKH.Text))
                    {
                        cmd.Parameters.AddWithValue("@TenKH", "%" + txtTenKH.Text.Trim() + "%");
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Kiểm tra dữ liệu
                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Không có dữ liệu bill để hiển thị!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    // Cấu hình Report DataSource
                    ReportDataSource reportDataSource = new ReportDataSource("DataSetBill", dt);
                    reportViewer1.LocalReport.DataSources.Clear();
                    reportViewer1.LocalReport.DataSources.Add(reportDataSource);

                    // Thêm parameters nếu cần
                    ReportParameter[] parameters = new ReportParameter[]
                    {
                        new ReportParameter("TenCongTy", "Công ty TNHH AEON Việt Nam"),
                        new ReportParameter("DiaChi", "30 Đ. Tân Thắng, Sơn Kỳ, Tân Phú, Hồ Chí Minh"),
                        new ReportParameter("NgayBaoCao", DateTime.Now.ToString("dd/MM/yyyy"))
                    };
                    reportViewer1.LocalReport.SetParameters(parameters);

                    // Làm mới báo cáo
                    reportViewer1.RefreshReport();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo: " + ex.Message + "\n\n" + ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadBaoCao();
        }

        private void btnXemTatCa_Click(object sender, EventArgs e)
        {
            // Reset các điều kiện tìm kiếm
            dtpTuNgay.Value = DateTime.Now.AddYears(-10); // Lấy dữ liệu 10 năm trước
            dtpDenNgay.Value = DateTime.Now;
            txtMaBill.Clear();
            txtTenKH.Clear();
            
            LoadBaoCao();
        }
    }
}
