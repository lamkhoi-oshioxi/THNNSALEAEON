using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    public partial class FrSoQuyTienMatPrint : Form
    {
        private SoQuyTienMatReportModel model;
        private PrintDocument printDoc;
        private int currentPage = 0;

        public FrSoQuyTienMatPrint(SoQuyTienMatReportModel model)
        {
            InitializeComponent();
            this.model = model;
            this.printDoc = new PrintDocument();
            this.printDoc.PrintPage += PrintDoc_PrintPage;
        }

        private void FrSoQuyTienMatPrint_Load(object sender, EventArgs e)
        {
            // Hiển thị preview
            ShowPreview();
        }

        private void ShowPreview()
        {
            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = printDoc;
            preview.Width = 1200;
            preview.Height = 800;
            preview.StartPosition = FormStartPosition.CenterScreen;
            preview.Text = "Xem trước - Sổ Quỹ Tiền Mặt";
            preview.ShowDialog();
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font fontTitle = new Font("Arial", 16, FontStyle.Bold);
            Font fontBold = new Font("Arial", 10, FontStyle.Bold);
            Font fontNormal = new Font("Arial", 9);
            Font fontSmall = new Font("Arial", 8);

            float y = 40;
            float leftMargin = 50;
            float rightMargin = e.PageBounds.Width - 50;
            float pageWidth = rightMargin - leftMargin;

            // Header
            g.DrawString("Đơn vị: " + (model.DonVi ?? "..................."), fontNormal, Brushes.Black, leftMargin, y);
            g.DrawString("Mẫu số S07-DN", fontBold, Brushes.Black, rightMargin - 150, y);
            y += 20;

            g.DrawString("Địa chỉ: " + (model.DiaChi ?? "..................."), fontNormal, Brushes.Black, leftMargin, y);
            g.DrawString("(Ban hành theo Thông tư số 200/2014/TT-BTC", fontSmall, Brushes.Black, rightMargin - 320, y);
            y += 15;

            g.DrawString("Ngày 22/12/2014 của Bộ Tài chính)", fontSmall, Brushes.Black, rightMargin - 320, y);
            y += 30;

            // Tiêu đề
            string title = "SỔ QUỸ TIỀN MẶT";
            SizeF titleSize = g.MeasureString(title, fontTitle);
            g.DrawString(title, fontTitle, Brushes.Black, leftMargin + (pageWidth - titleSize.Width) / 2, y);
            y += 30;

            // Loại quỹ
            string loaiQuyText = "Loại quỹ: " + (model.LoaiQuy ?? "VND");
            SizeF loaiQuySize = g.MeasureString(loaiQuyText, fontNormal);
            g.DrawString(loaiQuyText, fontNormal, Brushes.Black, leftMargin + (pageWidth - loaiQuySize.Width) / 2, y);
            y += 25;

            // Bảng
            DrawTable(g, ref y, leftMargin, rightMargin, fontBold, fontNormal, e);

            e.HasMorePages = false;
        }

        private void DrawTable(Graphics g, ref float y, float left, float right, Font fontBold, Font fontNormal, PrintPageEventArgs e)
        {
            float boxWidth = right - left;
            // Tăng chiều rộng cột để không bị đè
            float col1W = 80, col2W = 80, col3W = 90, col4W = 250, col5W = 90, col6W = 90, col7W = boxWidth - (col1W + col2W + col3W + col4W + col5W + col6W);
            float[] colX = { left, left + col1W, left + col1W + col2W, left + col1W + col2W + col3W,
                           left + col1W + col2W + col3W + col4W, left + col1W + col2W + col3W + col4W + col5W,
                           left + col1W + col2W + col3W + col4W + col5W + col6W };

            Pen borderPen = new Pen(Color.Black, 1);
            Pen lightPen = new Pen(Color.LightGray, 0.5f);

            // Header row 1 - Tăng chiều cao
            g.FillRectangle(new SolidBrush(Color.FromArgb(230, 240, 255)), left, y, boxWidth, 32);
            g.DrawRectangle(borderPen, left, y, boxWidth, 32);
            for (int i = 1; i < 7; i++) g.DrawLine(borderPen, colX[i], y, colX[i], y + 32);

            DrawCenteredText(g, "Ngày tháng\nghi sổ", fontBold, colX[0], colX[1], y, 32);
            DrawCenteredText(g, "Ngày tháng\nchứng từ", fontBold, colX[1], colX[2], y, 32);
            DrawCenteredText(g, "Số hiệu\nchứng từ", fontBold, colX[2], colX[3], y, 32);
            DrawCenteredText(g, "Diễn giải", fontBold, colX[3], colX[4], y, 32);
            DrawCenteredText(g, "Thu", fontBold, colX[4], colX[5], y, 32);
            DrawCenteredText(g, "Chi", fontBold, colX[5], colX[6], y, 32);
            DrawCenteredText(g, "Tồn", fontBold, colX[6], right, y, 32);
            y += 32;

            // Header row 2 - Ký hiệu
            g.FillRectangle(new SolidBrush(Color.FromArgb(230, 240, 255)), left, y, boxWidth, 25);
            g.DrawRectangle(borderPen, left, y, boxWidth, 25);
            for (int i = 1; i < 7; i++) g.DrawLine(borderPen, colX[i], y, colX[i], y + 25);

            DrawCenteredText(g, "A", fontBold, colX[0], colX[1], y, 25);
            DrawCenteredText(g, "B", fontBold, colX[1], colX[2], y, 25);
            DrawCenteredText(g, "C", fontBold, colX[2], colX[3], y, 25);
            DrawCenteredText(g, "E", fontBold, colX[3], colX[4], y, 25);
            DrawCenteredText(g, "1", fontBold, colX[4], colX[5], y, 25);
            DrawCenteredText(g, "2", fontBold, colX[5], colX[6], y, 25);
            DrawCenteredText(g, "3", fontBold, colX[6], right, y, 25);
            y += 25;

            // Dữ liệu - Tăng chiều cao dòng
            if (model.ChiTiet != null && model.ChiTiet.Count > 0)
            {
                foreach (var item in model.ChiTiet)
                {
                    if (y > e.PageBounds.Height - 200)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    float rowHeight = 28; // Tăng chiều cao dòng
                    g.DrawRectangle(lightPen, left, y, boxWidth, rowHeight);
                    for (int i = 1; i < 7; i++) g.DrawLine(lightPen, colX[i], y, colX[i], y + rowHeight);

                    DrawCenteredText(g, item.NgayGhiSo.ToString("dd/MM/yyyy"), fontNormal, colX[0], colX[1], y, rowHeight);
                    DrawCenteredText(g, item.NgayChungTu.ToString("dd/MM/yyyy"), fontNormal, colX[1], colX[2], y, rowHeight);
                    DrawCenteredText(g, item.SoHieuChungTu ?? "", fontNormal, colX[2], colX[3], y, rowHeight);
                    
                    // Wrap text cho diễn giải nếu quá dài
                    string dienGiai = item.DienGiai ?? "";
                    if (dienGiai.Length > 35) dienGiai = dienGiai.Substring(0, 32) + "...";
                    DrawLeftText(g, dienGiai, fontNormal, colX[3] + 5, colX[4], y, rowHeight);
                    
                    DrawRightText(g, item.Thu > 0 ? item.Thu.ToString("N0") : "", fontNormal, colX[4] + 5, colX[5] - 5, y, rowHeight);
                    DrawRightText(g, item.Chi > 0 ? item.Chi.ToString("N0") : "", fontNormal, colX[5] + 5, colX[6] - 5, y, rowHeight);
                    DrawRightText(g, item.Ton.ToString("N0"), new Font("Arial", 9, FontStyle.Bold), colX[6] + 5, right - 5, y, rowHeight);

                    y += rowHeight;
                }
            }

            // Thêm dòng trống
            for (int i = 0; i < 3; i++)
            {
                float rowHeight = 28;
                g.DrawRectangle(lightPen, left, y, boxWidth, rowHeight);
                for (int j = 1; j < 7; j++) g.DrawLine(lightPen, colX[j], y, colX[j], y + rowHeight);
                y += rowHeight;
            }

            y += 15;

            // Footer - Ghi chú
            Font fontSmallItalic = new Font("Arial", 8, FontStyle.Italic);
            g.DrawString("- Số mấy sổ ... trang, đánh số từ trang 01 đến trang ...", fontSmallItalic, Brushes.Black, left, y);
            y += 20;
            g.DrawString("- Ngày mở sổ: " + model.TuNgay.ToString("dd/MM/yyyy"), fontSmallItalic, Brushes.Black, left, y);
            y += 35;

            // Chữ ký
            float signWidth = boxWidth / 3;
            float signY = y;

            // Người ghi sổ
            DrawCenteredText(g, "Người ghi sổ", fontBold, left, left + signWidth, signY, 18);
            DrawCenteredText(g, "(Ký, họ tên)", fontNormal, left, left + signWidth, signY + 22, 18);

            // Kế toán trưởng
            DrawCenteredText(g, "Kế toán trưởng", fontBold, left + signWidth, left + signWidth * 2, signY, 18);
            DrawCenteredText(g, "(Ký, họ tên)", fontNormal, left + signWidth, left + signWidth * 2, signY + 22, 18);

            // Giám đốc
            DrawCenteredText(g, "Ngày .... tháng .... năm ....", fontNormal, left + signWidth * 2, right, signY, 18);
            DrawCenteredText(g, "Giám đốc", fontBold, left + signWidth * 2, right, signY + 22, 18);
            DrawCenteredText(g, "(Ký, họ tên, đóng dấu)", fontNormal, left + signWidth * 2, right, signY + 44, 18);
        }

        private void DrawCenteredText(Graphics g, string text, Font font, float left, float right, float y, float height)
        {
            SizeF size = g.MeasureString(text, font);
            float x = left + (right - left - size.Width) / 2;
            float yPos = y + (height - size.Height) / 2;
            g.DrawString(text, font, Brushes.Black, x, yPos);
        }

        private void DrawLeftText(Graphics g, string text, Font font, float left, float right, float y, float height)
        {
            float yPos = y + (height - font.GetHeight(g)) / 2;
            // Giới hạn text để không vượt qua cột
            RectangleF rect = new RectangleF(left, yPos, right - left - 5, height);
            StringFormat sf = new StringFormat();
            sf.Trimming = StringTrimming.EllipsisCharacter;
            sf.FormatFlags = StringFormatFlags.NoWrap;
            g.DrawString(text, font, Brushes.Black, rect, sf);
        }

        private void DrawRightText(Graphics g, string text, Font font, float left, float right, float y, float height)
        {
            SizeF size = g.MeasureString(text, font);
            float x = right - size.Width;
            float yPos = y + (height - size.Height) / 2;
            g.DrawString(text, font, Brushes.Black, x, yPos);
        }

        private void btnXuatPDF_Click(object sender, EventArgs e)
        {
            try
            {
                var helper = new SoQuyTienMatPrintHelper(model);
                helper.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất PDF: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
