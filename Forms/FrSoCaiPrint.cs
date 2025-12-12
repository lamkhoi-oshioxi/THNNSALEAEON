using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace THNNSALEAEON.Forms
{
    public partial class FrSoCaiPrint : Form
    {
        private PhieuData model;
        private PrintDocument printDoc;

        public FrSoCaiPrint(PhieuData data)
        {
            InitializeComponent();
            this.model = data;
            this.Load += FrSoCaiPrint_Load;
        }

        private void FrSoCaiPrint_Load(object sender, EventArgs e)
        {
            // Initialize PrintDocument
            printDoc = new PrintDocument();
            printDoc.PrintPage += PrintDoc_PrintPage;
            
            // Initialize PrintPreviewControl
            printPreviewControl1.Document = printDoc;
            printPreviewControl1.Zoom = 1.0;
            printPreviewControl1.InvalidatePreview();
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font fontBold = new Font("Arial", 10, FontStyle.Bold);
            Font fontNormal = new Font("Arial", 10);
            Font fontSmall = new Font("Arial", 9);
            Font fontTitle = new Font("Arial", 14, FontStyle.Bold);
            Font fontItalic = new Font("Arial", 9, FontStyle.Italic);

            Brush brush = Brushes.Black;
            Pen borderPen = new Pen(Color.Black, 1);

            float y = 40;
            float left = 50;
            float right = e.PageBounds.Width - 50;
            float centerX = e.PageBounds.Width / 2;

            // Header - Thông tin đơn vị và mẫu số
            DrawHeader(g, ref y, left, right, fontBold, fontNormal, fontSmall, fontItalic, brush);

            // Title - SỔ CÁI
            y += 20;
            DrawTitle(g, ref y, centerX, fontTitle, brush);

            // Thông tin sổ cái
            y += 15;
            DrawInfo(g, ref y, left, right, fontNormal, fontItalic, brush);

            // Bảng chi tiết
            y += 20;
            DrawTable(g, ref y, left, right, fontBold, fontNormal, brush, e);

            // Footer
            y += 30;
            DrawFooter(g, y, left, right, fontBold, fontNormal, fontItalic, brush);
        }

        private void DrawHeader(Graphics g, ref float y, float left, float right, Font fontBold, Font fontNormal, Font fontSmall, Font fontItalic, Brush brush)
        {
            // Bên trái: Đơn vị, Địa chỉ
            string donVi = "Đơn vị: Công ty TNHH AEON Việt Nam";
            string diaChi = "Địa chỉ: Số 30 Đường Bờ Bao Tân Thắng - Phường Sơn Kỳ - Quận Tân Phú - TP. HCM";
            
            g.DrawString(donVi, fontNormal, brush, left, y);
            y += 20;
            g.DrawString(diaChi, fontSmall, brush, left, y);

            // Bên phải: Mẫu số S03b-DN
            y = 40; // Reset về đầu
            float rightX = right - 200;
            g.DrawString("Mẫu số S03b-DN", fontBold, brush, rightX, y);
            y += 18;
            g.DrawString("(Ban hành theo Thông tư số 200/2014/TT-BTC", fontItalic, brush, rightX - 20, y);
            y += 15;
            g.DrawString("ngày 22/12/2014 của Bộ Tài chính)", fontItalic, brush, rightX - 20, y);
            
            y = 40 + 40; // Tổng chiều cao header
        }

        private void DrawTitle(Graphics g, ref float y, float centerX, Font fontTitle, Brush brush)
        {
            string title = "SỔ CÁI";
            SizeF titleSize = g.MeasureString(title, fontTitle);
            g.DrawString(title, fontTitle, brush, centerX - titleSize.Width / 2, y);
            y += titleSize.Height;
            
            Font fontSubTitle = new Font("Arial", 10, FontStyle.Italic);
            string subTitle = "(Dùng cho hình thức kế toán Nhật ký chung)";
            SizeF subTitleSize = g.MeasureString(subTitle, fontSubTitle);
            g.DrawString(subTitle, fontSubTitle, brush, centerX - subTitleSize.Width / 2, y);
            y += subTitleSize.Height;
        }

        private void DrawInfo(Graphics g, ref float y, float left, float right, Font fontNormal, Font fontItalic, Brush brush)
        {
            // Năm, Tên tài khoản, Số hiệu
            string nam = $"Năm: {model.TuNgay.Year}";
            string tenTK = $"Tên tài khoản: {model.TenTaiKhoan}";
            string soHieu = $"Số hiệu: {model.MaTaiKhoan}";
            
            g.DrawString(nam, fontItalic, brush, left, y);
            y += 18;
            g.DrawString(tenTK, fontNormal, brush, left, y);
            y += 18;
            g.DrawString(soHieu, fontNormal, brush, left, y);
            y += 5;
        }

        private void DrawTable(Graphics g, ref float y, float left, float right, Font fontBold, Font fontNormal, Brush brush, PrintPageEventArgs e)
        {
            float boxWidth = right - left;
            
            // Định nghĩa độ rộng các cột theo mẫu S03b-DN
            float col1W = 90;   // A: Ngày tháng ghi sổ
            float col2W = 100;  // B: Chứng từ (Số hiệu)
            float col3W = 250;  // C: Diễn giải
            float col4W = 80;   // E: TK đối ứng
            float col5W = 110;  // 1: Nợ
            float col6W = boxWidth - (col1W + col2W + col3W + col4W + col5W); // 2: Có
            
            float[] colX = { 
                left, 
                left + col1W, 
                left + col1W + col2W, 
                left + col1W + col2W + col3W,
                left + col1W + col2W + col3W + col4W,
                left + col1W + col2W + col3W + col4W + col5W
            };

            Pen tablePen = new Pen(Color.Black, 1);

            // Header row 1 - Tiêu đề cột
            float headerY = y;
            float headerH = 40;
            
            g.FillRectangle(new SolidBrush(Color.FromArgb(230, 240, 255)), left, y, boxWidth, headerH);
            g.DrawRectangle(tablePen, left, y, boxWidth, headerH);
            
            // Vẽ đường kẻ dọc
            for (int i = 1; i < 6; i++)
                g.DrawLine(tablePen, colX[i], y, colX[i], y + headerH);
            
            // Vẽ text header
            float headerTextY = y + 10;
            DrawCenteredText(g, "Ngày, tháng\nghi sổ", fontBold, colX[0], colX[1], headerTextY, headerH - 10);
            DrawCenteredText(g, "Chứng từ\nSố hiệu", fontBold, colX[1], colX[2], headerTextY, headerH - 10);
            DrawCenteredText(g, "Diễn giải", fontBold, colX[2], colX[3], headerTextY, headerH - 10);
            DrawCenteredText(g, "Số hiệu TK\nđối ứng", fontBold, colX[3], colX[4], headerTextY, headerH - 10);
            DrawCenteredText(g, "Nợ", fontBold, colX[4], colX[5], headerTextY, headerH - 10);
            DrawCenteredText(g, "Có", fontBold, colX[5], right, headerTextY, headerH - 10);
            y += headerH;

            // Header row 2 - Ký hiệu
            float kyHieuH = 25;
            g.FillRectangle(new SolidBrush(Color.FromArgb(230, 240, 255)), left, y, boxWidth, kyHieuH);
            g.DrawRectangle(tablePen, left, y, boxWidth, kyHieuH);
            for (int i = 1; i < 6; i++)
                g.DrawLine(tablePen, colX[i], y, colX[i], y + kyHieuH);
            
            DrawCenteredText(g, "A", fontBold, colX[0], colX[1], y, kyHieuH);
            DrawCenteredText(g, "B", fontBold, colX[1], colX[2], y, kyHieuH);
            DrawCenteredText(g, "C", fontBold, colX[2], colX[3], y, kyHieuH);
            DrawCenteredText(g, "E", fontBold, colX[3], colX[4], y, kyHieuH);
            DrawCenteredText(g, "1", fontBold, colX[4], colX[5], y, kyHieuH);
            DrawCenteredText(g, "2", fontBold, colX[5], right, y, kyHieuH);
            y += kyHieuH;

            // Dòng "Số dư đầu năm" và "Số phát sinh trong tháng"
            float rowH = 28;
            g.DrawRectangle(tablePen, left, y, boxWidth, rowH);
            for (int i = 1; i < 6; i++)
                g.DrawLine(tablePen, colX[i], y, colX[i], y + rowH);
            
            g.DrawString("- Số dư đầu năm", fontNormal, brush, colX[0] + 5, y + 5);
            DrawRightText(g, model.SoDuDauNam.ToString("N0"), fontBold, colX[4], colX[5] - 5, y, rowH);
            y += rowH;

            g.DrawRectangle(tablePen, left, y, boxWidth, rowH);
            for (int i = 1; i < 6; i++)
                g.DrawLine(tablePen, colX[i], y, colX[i], y + rowH);
            
            g.DrawString("- Số phát sinh trong tháng", fontNormal, brush, colX[0] + 5, y + 5);
            y += rowH;

            // Chi tiết dữ liệu
            if (model.ChiTietSoCai != null)
            {
                foreach (var item in model.ChiTietSoCai)
                {
                    if (y > e.PageBounds.Height - 200)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    g.DrawRectangle(Pens.LightGray, left, y, boxWidth, rowH);
                    for (int i = 1; i < 6; i++)
                        g.DrawLine(Pens.LightGray, colX[i], y, colX[i], y + rowH);
                    
                    DrawCenteredText(g, item.NgayCT.ToString("dd/MM/yyyy"), fontNormal, colX[0], colX[1], y, rowH);
                    DrawCenteredText(g, item.SoCT, fontNormal, colX[1], colX[2], y, rowH);
                    
                    string dienGiai = item.DienGiai ?? "";
                    if (dienGiai.Length > 40) dienGiai = dienGiai.Substring(0, 37) + "...";
                    DrawLeftText(g, dienGiai, fontNormal, colX[2] + 5, colX[3], y, rowH);
                    
                    DrawCenteredText(g, item.TKDoiUng, fontNormal, colX[3], colX[4], y, rowH);
                    DrawRightText(g, item.PhatSinhNo > 0 ? item.PhatSinhNo.ToString("N0") : "", fontNormal, colX[4], colX[5] - 5, y, rowH);
                    DrawRightText(g, item.PhatSinhCo > 0 ? item.PhatSinhCo.ToString("N0") : "", fontNormal, colX[5], right - 5, y, rowH);
                    
                    y += rowH;
                }
            }

            // Dòng tổng cộng
            g.DrawRectangle(tablePen, left, y, boxWidth, rowH);
            for (int i = 1; i < 6; i++)
                g.DrawLine(tablePen, colX[i], y, colX[i], y + rowH);
            
            g.DrawString("- Cộng Số phát sinh tháng", fontBold, brush, colX[0] + 5, y + 5);
            DrawRightText(g, model.TongPSNo.ToString("N0"), fontBold, colX[4], colX[5] - 5, y, rowH);
            DrawRightText(g, model.TongPSCo.ToString("N0"), fontBold, colX[5], right - 5, y, rowH);
            y += rowH;

            g.DrawRectangle(tablePen, left, y, boxWidth, rowH);
            for (int i = 1; i < 6; i++)
                g.DrawLine(tablePen, colX[i], y, colX[i], y + rowH);
            
            g.DrawString("- Số dư cuối tháng", fontBold, brush, colX[0] + 5, y + 5);
            decimal duCuoi = model.SoDuCuoiKy;
            string tinhChatDu = model.TinhChatDuCuoiKy?.Contains("Nợ") == true ? "Nợ" : "Có";
            if (tinhChatDu == "Nợ")
                DrawRightText(g, Math.Abs(duCuoi).ToString("N0"), fontBold, colX[4], colX[5] - 5, y, rowH);
            else
                DrawRightText(g, Math.Abs(duCuoi).ToString("N0"), fontBold, colX[5], right - 5, y, rowH);
            y += rowH;

            g.DrawRectangle(tablePen, left, y, boxWidth, rowH);
            for (int i = 1; i < 6; i++)
                g.DrawLine(tablePen, colX[i], y, colX[i], y + rowH);
            
            g.DrawString("- Cộng lũy kế từ đầu quý", fontNormal, brush, colX[0] + 5, y + 5);
            y += rowH;
        }

        private void DrawFooter(Graphics g, float y, float left, float right, Font fontBold, Font fontNormal, Font fontItalic, Brush brush)
        {
            Font fontSmallItalic = new Font("Arial", 8, FontStyle.Italic);
            
            // Ghi chú
            g.DrawString($"- Số mấy sổ ... trang, đánh số từ trang 01 đến trang ...", fontSmallItalic, brush, left, y);
            y += 20;
            g.DrawString($"- Ngày mở sổ: {model.TuNgay:dd/MM/yyyy}", fontSmallItalic, brush, left, y);
            y += 35;

            // Chữ ký
            float boxWidth = right - left;
            float signWidth = boxWidth / 3;

            // Người lập biểu
            DrawCenteredText(g, "Người lập biểu", fontBold, left, left + signWidth, y, 18);
            DrawCenteredText(g, "(Ký, họ tên)", fontItalic, left, left + signWidth, y + 22, 18);

            // Kế toán trưởng
            DrawCenteredText(g, "Kế toán trưởng", fontBold, left + signWidth, left + signWidth * 2, y, 18);
            DrawCenteredText(g, "(Ký, họ tên)", fontItalic, left + signWidth, left + signWidth * 2, y + 22, 18);

            // Người đại diện theo pháp luật (Giám đốc)
            float rightSignX = left + signWidth * 2;
            DrawCenteredText(g, $"Ngày .... tháng .... năm {DateTime.Now.Year}", fontItalic, rightSignX, right, y, 18);
            DrawCenteredText(g, "Người đại diện theo pháp luật", fontBold, rightSignX, right, y + 22, 18);
            DrawCenteredText(g, "(Ký, họ tên, đóng dấu)", fontItalic, rightSignX, right, y + 44, 18);
        }

        // Helper methods
        private void DrawCenteredText(Graphics g, string text, Font font, float left, float right, float y, float height)
        {
            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;
            RectangleF rect = new RectangleF(left, y, right - left, height);
            g.DrawString(text, font, Brushes.Black, rect, sf);
        }

        private void DrawLeftText(Graphics g, string text, Font font, float left, float right, float y, float height)
        {
            float yPos = y + (height - font.GetHeight(g)) / 2;
            RectangleF rect = new RectangleF(left, yPos, right - left - 5, height);
            StringFormat sf = new StringFormat();
            sf.Trimming = StringTrimming.EllipsisCharacter;
            sf.FormatFlags = StringFormatFlags.NoWrap;
            g.DrawString(text, font, Brushes.Black, rect, sf);
        }

        private void DrawRightText(Graphics g, string text, Font font, float left, float right, float y, float height)
        {
            float yPos = y + (height - font.GetHeight(g)) / 2;
            SizeF textSize = g.MeasureString(text, font);
            g.DrawString(text, font, Brushes.Black, right - textSize.Width, yPos);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintDialog printDialog = new PrintDialog();
            printDialog.Document = printDoc;
            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                printDoc.Print();
            }
        }

        private void btnExportPdf_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "PDF Files (*.pdf)|*.pdf|All Files (*.*)|*.*";
            saveDialog.FileName = $"SoCai_{model.MaTaiKhoan}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            saveDialog.DefaultExt = "pdf";
            saveDialog.Title = "Lưu file PDF";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    SoCaiPdfHelper pdfHelper = new SoCaiPdfHelper(model);
                    pdfHelper.ExportToPdf(saveDialog.FileName);
                    MessageBox.Show("Xuất PDF thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    System.Diagnostics.Process.Start(saveDialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xuất PDF: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

