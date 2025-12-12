using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.IO;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Colors;
using iText.Kernel.Geom;
using iText.Kernel.Font;
using iText.IO.Font;
using iText.IO.Font.Constants;
using PdfColor = iText.Kernel.Colors.Color;
using DrawingColor = System.Drawing.Color;

namespace THNNSALEAEON
{
    /// <summary>
    /// Helper class để in các loại phiếu theo chuẩn Thông tư 200/2014/TT-BTC
    /// </summary>
    public class PhieuInHelper
    {
        private PrintDocument printDoc;
        private string loaiPhieu;
        private PhieuData data;

        public PhieuInHelper(string loaiPhieu, PhieuData data)
        {
            this.loaiPhieu = loaiPhieu;
            this.data = data;
            printDoc = new PrintDocument();
            printDoc.PrintPage += PrintDoc_PrintPage;
        }

        public void Print()
        {
            try
            {
                // Kiểm tra xem có máy in nào được cài đặt không
                if (PrinterSettings.InstalledPrinters.Count == 0)
                {
                    // Không có máy in, tự động xuất ra PDF
                    MessageBox.Show("Máy không có máy in. Hệ thống sẽ xuất phiếu ra PDF.", 
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ExportToPdf();
                    return;
                }

                // Có máy in, mở PrintPreviewDialog để xem và in phiếu
                PrintPreviewDialog preview = new PrintPreviewDialog();
                preview.Document = printDoc;
                preview.Width = 1000;
                preview.Height = 700;
                preview.WindowState = FormWindowState.Normal;
                preview.StartPosition = FormStartPosition.CenterScreen;
                preview.Text = "Xem và In " + GetTieuDe();
                preview.ShowIcon = false;
                preview.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị preview: " + ex.Message + "\n\nBạn vẫn có thể xem phiếu này trên màn hình.", 
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Xuất phiếu ra file PDF
        /// </summary>
        public void ExportToPdf()
        {
            try
            {
                // Hiển thị SaveFileDialog để chọn nơi lưu file
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "PDF Files (*.pdf)|*.pdf|All Files (*.*)|*.*";
                saveDialog.FileName = GetTieuDe().Replace(" ", "_") + "_" + data.MaPhieu + ".pdf";
                saveDialog.DefaultExt = "pdf";
                saveDialog.Title = "Lưu file PDF";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveDialog.FileName;
                    CreatePdfDocument(filePath);
                    MessageBox.Show("Xuất PDF thành công!\n\nFile đã được lưu tại:\n" + filePath, 
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất PDF: " + ex.Message + "\n\nChi tiết: " + ex.ToString(), 
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Tạo document PDF sử dụng iText
        /// </summary>
        private void CreatePdfDocument(string filePath)
        {
            PdfWriter writer = new PdfWriter(filePath);
            PdfDocument pdf = new PdfDocument(writer);
            Document document = new Document(pdf, PageSize.A4);
            document.SetMargins(70, 70, 40, 40);

            // Tạo fonts
            PdfFont fontNormal = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            PdfFont fontBold = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
            PdfFont fontItalic = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_OBLIQUE);
            PdfFont fontBoldItalic = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLDOBLIQUE);

            // Header - Bảng 2 cột: Trái (Đơn vị/Địa chỉ) và Phải (Mẫu số/Ban hành)
            Table headerTopTable = new Table(2).UseAllAvailableWidth();
            
            // Cột trái: Thông tin đơn vị
            string tenDonVi = "CÔNG TY TNHH AEON VIỆT NAM";
            string diaChiDonVi = "Số 30 Đường Bờ Bao Tân Thắng - Phường Sơn Kỳ - Quận Tân Phú - TP. HCM";
            
            Paragraph leftPara = new Paragraph();
            // Màu xanh dương cho tên đơn vị và địa chỉ
            DeviceRgb blueColor = new DeviceRgb(0, 102, 204);
            // "Đơn vị:" in đậm, màu đen
            leftPara.Add(new Text("Đơn vị: ").SetFont(fontBold).SetFontSize(10));
            // Tên đơn vị màu xanh
            leftPara.Add(new Text(tenDonVi).SetFont(fontNormal).SetFontSize(10).SetFontColor(blueColor));
            leftPara.Add(new Text("\n"));
            // "Địa chỉ:" và địa chỉ màu xanh
            leftPara.Add(new Text($"Địa chỉ: {diaChiDonVi}").SetFont(fontNormal).SetFontSize(10).SetFontColor(blueColor));
            
            Cell leftCell = new Cell().Add(leftPara).SetBorder(iText.Layout.Borders.Border.NO_BORDER).SetTextAlignment(TextAlignment.LEFT);
            headerTopTable.AddCell(leftCell);
            
            // Cột phải: Mẫu số và dòng ban hành
            Paragraph rightPara = new Paragraph();
            rightPara.Add(new Text("Mẫu số 02 - TT").SetFont(fontBold).SetFontSize(10));
            rightPara.Add(new Text("\n"));
            rightPara.Add(new Text("(Ban hành theo Thông tư số 200/2014/TT-BTC").SetFont(fontItalic).SetFontSize(8));
            rightPara.Add(new Text("\n"));
            rightPara.Add(new Text("ngày 22/12/2014 của Bộ Tài chính)").SetFont(fontItalic).SetFontSize(8));
            
            Cell rightCell = new Cell().Add(rightPara).SetBorder(iText.Layout.Borders.Border.NO_BORDER).SetTextAlignment(TextAlignment.RIGHT);
            headerTopTable.AddCell(rightCell);
            
            document.Add(headerTopTable);
            document.Add(new Paragraph("\n"));

            // Tiêu đề phiếu ở giữa (cỡ chữ to, in đậm)
            string tieuDe = GetTieuDe();
            Paragraph title = new Paragraph(new Text(tieuDe).SetFont(fontBold).SetFontSize(18))
                .SetTextAlignment(TextAlignment.CENTER);
            document.Add(title);

            document.Add(new Paragraph("\n"));

            // Ngày tháng ở giữa, ngay dưới tiêu đề
            string ngayThang = $"Ngày {data.NgayLap.Day} tháng {data.NgayLap.Month} năm {data.NgayLap.Year}";
            Paragraph ngayThangPara = new Paragraph(new Text(ngayThang).SetFont(fontItalic))
                .SetTextAlignment(TextAlignment.CENTER);
            document.Add(ngayThangPara);
            
            document.Add(new Paragraph("\n"));

            // Bên phải: Quyển số, Số phiếu, Tài khoản (chỉ bên phải)
            // Nếu TK Nợ là 334 (tiền lương), không hiển thị TK Nợ/Có
            string quyenSo = "Quyển số: 01";
            string soPhieu = $"Số: {data.MaPhieu}";
            string tkNoValue = string.IsNullOrEmpty(data.TKNo) ? "334" : data.TKNo;
            string tkCoValue = string.IsNullOrEmpty(data.TKCo) ? "1111" : data.TKCo;
            bool hideTK = (tkNoValue == "334" || tkNoValue.StartsWith("334"));
            
            Paragraph rightDetailPara = new Paragraph();
            rightDetailPara.Add(new Text(quyenSo).SetFont(fontNormal));
            rightDetailPara.Add(new Text("\n"));
            rightDetailPara.Add(new Text(soPhieu).SetFont(fontNormal));
            if (!hideTK)
            {
                rightDetailPara.Add(new Text("\n"));
                rightDetailPara.Add(new Text($"Nợ: {tkNoValue}").SetFont(fontNormal));
                rightDetailPara.Add(new Text("\n"));
                rightDetailPara.Add(new Text($"Có: {tkCoValue}").SetFont(fontNormal));
            }
            rightDetailPara.SetTextAlignment(TextAlignment.RIGHT);
            document.Add(rightDetailPara);

            document.Add(new Paragraph("\n"));

            // Nội dung phiếu theo loại
            switch (loaiPhieu)
            {
                case "PT":
                    AddPhieuThuContent(document, fontNormal, fontBold, fontItalic);
                    break;
                case "PC":
                    AddPhieuChiContent(document, fontNormal, fontBold, fontItalic);
                    break;
                case "PN":
                    AddPhieuNhapKhoContent(document, fontNormal, fontBold, fontItalic);
                    break;
                case "BC":
                    AddPhieuBaoCoContent(document, fontNormal, fontBold, fontItalic);
                    break;
                case "TH":
                    AddPhieuTraHangContent(document, fontNormal, fontBold, fontItalic);
                    break;
                case "BL":
                    AddHoaDonBanHangContent(document, fontNormal, fontBold, fontItalic);
                    break;
                case "SNK":
                    AddSoNhatKyChungContent(document, fontNormal, fontBold, fontItalic);
                    break;
                case "SQT":
                    AddSoQuyTienMatContent(document, fontNormal, fontBold, fontItalic);
                    break;
                case "STG":
                    AddSoTienGuiNganHangContent(document, fontNormal, fontBold, fontItalic);
                    break;
                case "SC":
                    AddSoCaiContent(document, fontNormal, fontBold, fontItalic);
                    break;
                case "BCDT":
                    AddBaoCaoDoanhThuContent(document, fontNormal, fontBold, fontItalic);
                    break;
                case "BCCP":
                    AddBaoCaoChiPhiContent(document, fontNormal, fontBold, fontItalic);
                    break;
                case "QLCT":
                    AddQuanLyChungTuContent(document, fontNormal, fontBold, fontItalic);
                    break;
            }

            // Chữ ký (không in cho các sổ và báo cáo)
            if (loaiPhieu != "SNK" && loaiPhieu != "SQT" && loaiPhieu != "STG" && 
                loaiPhieu != "SC" && loaiPhieu != "BCDT" && loaiPhieu != "BCCP" && loaiPhieu != "QLCT")
            {
                document.Add(new Paragraph("\n\n"));
                AddChuKy(document, fontNormal, fontBold, fontItalic);
            }

            document.Close();
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font fontCompany = new Font("Arial", 13, FontStyle.Bold);
            Font fontHeader = new Font("Arial", 10);
            Font fontTitle = new Font("Arial", 18, FontStyle.Bold);
            Font fontSubTitle = new Font("Arial", 11, FontStyle.Italic);
            Font fontNormal = new Font("Arial", 11);
            Font fontBold = new Font("Arial", 11, FontStyle.Bold);
            Font fontMoney = new Font("Arial", 12, FontStyle.Bold);
            Font fontItalic = new Font("Arial", 10, FontStyle.Italic);

            Brush brush = Brushes.Black;
            Pen borderPen = new Pen(DrawingColor.Black, 2);
            Pen linePen = new Pen(DrawingColor.Gray, 1);
            
            float y = 40;
            float leftMargin = 70;
            float rightMargin = e.PageBounds.Width - 70;
            float centerX = e.PageBounds.Width / 2;

            // Border trang
            g.DrawRectangle(new Pen(DrawingColor.Black, 1), leftMargin - 10, 30, rightMargin - leftMargin + 20, e.PageBounds.Height - 60);

            // Header phần trên: Bên trái (Đơn vị/Địa chỉ) và Bên phải (Mẫu số/Ban hành) - cùng một hàng
            float headerTopY = y;
            
            // Bên phải: Mẫu số và dòng ban hành (canh phải trong margin) - tính trước để biết vị trí
            Font fontMauSo = new Font("Arial", 10, FontStyle.Bold);
            Font fontBanHanh = new Font("Arial", 8, FontStyle.Italic);
            string mauSo = "Mẫu số 02 - TT";
            string banHanh1 = "(Ban hành theo Thông tư số 200/2014/TT-BTC";
            string banHanh2 = "ngày 22/12/2014 của Bộ Tài chính)";
            
            SizeF mauSoSize = g.MeasureString(mauSo, fontMauSo);
            SizeF banHanh1Size = g.MeasureString(banHanh1, fontBanHanh);
            SizeF banHanh2Size = g.MeasureString(banHanh2, fontBanHanh);
            float maxRightWidth = Math.Max(Math.Max(mauSoSize.Width, banHanh1Size.Width), banHanh2Size.Width);
            
            // Dịch sang phải thêm 20px (giảm offset từ 20 xuống 0)
            float rightInfoX = e.MarginBounds.Right - maxRightWidth;
            
            // Bên trái: Thông tin đơn vị (khoảng 20px từ lề trái để gần lề hơn)
            float leftInfoX = e.MarginBounds.Left ;
            string tenDonVi = "CÔNG TY TNHH AEON VIỆT NAM";
            string diaChiDonVi = "Số 30 Đường Bờ Bao Tân Thắng - Phường Sơn Kỳ - Quận Tân Phú - TP. HCM";
            
            // Tính toán chiều rộng cho phần bên trái
            // Đảm bảo không đè lên phần bên phải: cần ít nhất 80px khoảng trống
            float minGap = 80; // Khoảng cách tối thiểu giữa phần trái và phải (giảm để cho phần trái rộng hơn)
            float maxLeftWidth = rightInfoX - leftInfoX - minGap;
            
            // Đảm bảo phần trái có đủ không gian để hiển thị đầy đủ địa chỉ
            // Địa chỉ dài, cần ít nhất 400-450px để hiển thị đầy đủ
            float desiredWidth = 420; // Chiều rộng mong muốn
            maxLeftWidth = Math.Max(maxLeftWidth, desiredWidth);
            
            float leftInfoHeight = 18;
            
            // Vẽ phần bên trái với khả năng wrap text
            StringFormat leftFormat = new StringFormat();
            leftFormat.Alignment = StringAlignment.Near;
            leftFormat.LineAlignment = StringAlignment.Near;
            leftFormat.Trimming = StringTrimming.None;
            
            // Màu xanh dương cho tên đơn vị và địa chỉ
            SolidBrush blueBrush = new SolidBrush(DrawingColor.FromArgb(0, 102, 204));
            // Font đậm cho "Đơn vị:"
            Font fontBoldHeader = new Font("Arial", 10, FontStyle.Bold);
            
            // Vẽ "Đơn vị:" in đậm, màu đen
            string labelDonVi = "Đơn vị:";
            SizeF labelDonViSize = g.MeasureString(labelDonVi, fontBoldHeader);
            g.DrawString(labelDonVi, fontBoldHeader, brush, leftInfoX, headerTopY);
            
            // Vẽ tên đơn vị với màu xanh
            float tenDonViX = leftInfoX + labelDonViSize.Width + 5; // Cách "Đơn vị:" 5px
            RectangleF rect1 = new RectangleF(tenDonViX, headerTopY, maxLeftWidth - (tenDonViX - leftInfoX), leftInfoHeight + 5);
            g.DrawString(tenDonVi, fontHeader, brush, rect1, leftFormat);
            
            // Vẽ "Địa chỉ:" và địa chỉ với màu xanh
            string labelDiaChi = "Địa chỉ:";
            SizeF labelDiaChiSize = g.MeasureString(labelDiaChi, fontHeader);
            g.DrawString(labelDiaChi, fontHeader, brush, leftInfoX, headerTopY + leftInfoHeight);
            
            // Vẽ địa chỉ với màu xanh và chiều cao đủ để wrap xuống 2-3 dòng nếu cần
            float diaChiX = leftInfoX + labelDiaChiSize.Width + 5; // Cách "Địa chỉ:" 5px
            RectangleF rect2 = new RectangleF(diaChiX, headerTopY + leftInfoHeight, maxLeftWidth - (diaChiX - leftInfoX), leftInfoHeight * 4);
            SizeF actualSize = g.MeasureString(diaChiDonVi, fontHeader, new SizeF(maxLeftWidth - (diaChiX - leftInfoX), leftInfoHeight * 4), leftFormat);
            rect2.Height = actualSize.Height + 5; // Thêm 5px padding
            g.DrawString(diaChiDonVi, fontHeader, brush, rect2, leftFormat);
            
            // Tính lại chiều cao phần bên trái dựa trên chiều cao thực tế
            float actualLeftHeight = leftInfoHeight + rect2.Height + 5;
            
            // Vẽ phần bên phải
            g.DrawString(mauSo, fontMauSo, brush, rightInfoX + maxRightWidth - mauSoSize.Width, headerTopY);
            g.DrawString(banHanh1, fontBanHanh, brush, rightInfoX + maxRightWidth - banHanh1Size.Width, headerTopY + 15);
            g.DrawString(banHanh2, fontBanHanh, brush, rightInfoX + maxRightWidth - banHanh2Size.Width, headerTopY + 27);
            
            // Tính chiều cao của phần header trên (lấy phần cao nhất)
            // Sử dụng chiều cao thực tế đã tính ở trên
            float rightSectionHeight = 27 + 15; // Mẫu số + 2 dòng ban hành
            float headerTopHeight = Math.Max(actualLeftHeight, rightSectionHeight);
            
            // Tiêu đề phiếu ở giữa trang (cỡ chữ to, in đậm) - cách header trên một khoảng
            string tieuDe = GetTieuDe();
            SizeF titleSize = g.MeasureString(tieuDe, fontTitle);
            float titleX = centerX - titleSize.Width / 2;
            float titleY = headerTopY + headerTopHeight + 25; // Cách header trên 25px
            g.DrawString(tieuDe, fontTitle, brush, titleX, titleY);
            
            // Ngày tháng ở giữa, ngay dưới tiêu đề
            y = titleY + titleSize.Height + 15;
            string ngayThang = $"Ngày {data.NgayLap.Day} tháng {data.NgayLap.Month} năm {data.NgayLap.Year}";
            SizeF ngayThangSize = g.MeasureString(ngayThang, fontSubTitle);
            float ngayThangX = centerX - ngayThangSize.Width / 2;
            g.DrawString(ngayThang, fontSubTitle, brush, ngayThangX, y);
            
            // Thông tin bên phải (Quyển số, Số phiếu, Tài khoản) - cùng hàng với ngày tháng
            float detailInfoY = y;
            
            // Y tiếp theo sau phần này
            y += ngayThangSize.Height + 15;

            // Bên phải: Quyển số, Số phiếu, Tài khoản Nợ/Có (4 dòng)
            // Nếu TK Nợ là 334 (tiền lương), không hiển thị TK Nợ/Có
            float rightDetailX = rightMargin - 150;
            string quyenSo = "Quyển số: 01";
            string soPhieu = $"Số: {data.MaPhieu}";
            string tkNoValue = string.IsNullOrEmpty(data.TKNo) ? "334" : data.TKNo;
            string tkCoValue = string.IsNullOrEmpty(data.TKCo) ? "1111" : data.TKCo;
            bool hideTK = (tkNoValue == "334" || tkNoValue.StartsWith("334"));
            
            g.DrawString(quyenSo, fontNormal, brush, rightDetailX, detailInfoY);
            g.DrawString(soPhieu, fontNormal, brush, rightDetailX, detailInfoY + 18);
            if (!hideTK)
            {
                g.DrawString($"Nợ: {tkNoValue}", fontNormal, brush, rightDetailX, detailInfoY + 36);
                g.DrawString($"Có: {tkCoValue}", fontNormal, brush, rightDetailX, detailInfoY + 54);
                // Y tiếp theo sau phần chi tiết (lấy phần cao nhất: 4 dòng bên phải = 54 + 18 = 72px)
                y = detailInfoY + 72 + 15; // Thêm 15px spacing
            }
            else
            {
                // Y tiếp theo sau phần chi tiết (chỉ có 2 dòng: Quyển số và Số phiếu = 18 + 18 = 36px)
                y = detailInfoY + 36 + 15; // Thêm 15px spacing
            }

            // Đường kẻ ngang
            g.DrawLine(linePen, leftMargin + 10, y, rightMargin - 10, y);
            y += 15;

            // Nội dung phiếu
            switch (loaiPhieu)
            {
                case "PT":
                    PrintPhieuThu(g, ref y, leftMargin, rightMargin, fontNormal, fontBold, fontItalic, brush);
                    break;
                case "PC":
                    PrintPhieuChi(g, ref y, leftMargin, rightMargin, fontNormal, fontBold, fontItalic, brush);
                    break;
                case "PN":
                    PrintPhieuNhapKho(g, ref y, leftMargin, rightMargin, fontNormal, fontBold, fontItalic, brush);
                    break;
                case "BC":
                    PrintPhieuBaoCo(g, ref y, leftMargin, rightMargin, fontNormal, fontBold, fontItalic, brush);
                    break;
                case "TH":
                    PrintPhieuTraHang(g, ref y, leftMargin, rightMargin, fontNormal, fontBold, fontItalic, brush);
                    break;
                case "BL":
                    PrintHoaDonBanHang(g, ref y, leftMargin, rightMargin, fontNormal, fontBold, fontItalic, brush);
                    break;
                case "SNK":
                    PrintSoNhatKyChung(g, ref y, leftMargin, rightMargin, fontNormal, fontBold, fontItalic, brush, e);
                    break;
                case "SQT":
                    PrintSoQuyTienMat(g, ref y, leftMargin, rightMargin, fontNormal, fontBold, fontItalic, brush, e);
                    break;
                case "STG":
                    PrintSoTienGuiNganHang(g, ref y, leftMargin, rightMargin, fontNormal, fontBold, fontItalic, brush, e);
                    break;
                case "SC":
                    PrintSoCai(g, ref y, leftMargin, rightMargin, fontNormal, fontBold, fontItalic, brush, e);
                    break;
                case "BCDT":
                    PrintBaoCaoDoanhThu(g, ref y, leftMargin, rightMargin, fontNormal, fontBold, fontItalic, brush, e);
                    break;
                case "BCCP":
                    PrintBaoCaoChiPhi(g, ref y, leftMargin, rightMargin, fontNormal, fontBold, fontItalic, brush, e);
                    break;
                case "QLCT":
                    PrintQuanLyChungTu(g, ref y, leftMargin, rightMargin, fontNormal, fontBold, fontItalic, brush, e);
                    break;
            }

            // Chữ ký (không in cho các sổ và báo cáo)
            if (loaiPhieu != "SNK" && loaiPhieu != "SQT" && loaiPhieu != "STG" && 
                loaiPhieu != "SC" && loaiPhieu != "BCDT" && loaiPhieu != "BCCP" && loaiPhieu != "QLCT")
            {
                y += 40;
                PrintChuKy(g, y, leftMargin, rightMargin, fontNormal, fontBold, fontItalic, brush);
            }
        }

        private void PrintPhieuTraHang(Graphics g, ref float y, float left, float right, Font fontNormal, Font fontBold, Font fontItalic, Brush brush)
        {
            float boxWidth = right - left - 40;
            float xStart = left + 20;
            
            // Thông tin khách hàng - với background
            RectangleF infoBox = new RectangleF(xStart, y, boxWidth, 100);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(250, 250, 250)), infoBox);
            g.DrawRectangle(new Pen(DrawingColor.LightGray, 1), xStart, y, boxWidth, 100);
            
            y += 10;
            g.DrawString("Khách hàng:", fontBold, brush, xStart + 10, y);
            g.DrawString(data.NguoiNop ?? "", fontNormal, brush, xStart + 120, y);
            y += 25;
            g.DrawString("Địa chỉ:", fontBold, brush, xStart + 10, y);
            g.DrawString(data.DiaChi ?? "", fontNormal, brush, xStart + 120, y);
            y += 25;
            g.DrawString("Lý do trả hàng:", fontBold, brush, xStart + 10, y);
            g.DrawString(data.LyDo ?? "", fontNormal, brush, xStart + 120, y);
            y += 30;

            // Bảng chi tiết - Thêm cột Thuế suất (%) và Tổng tiền
            float col1Width = 35;   // STT
            float col2Width = 200;  // Tên hàng hóa
            float col3Width = 50;   // ĐVT
            float col4Width = 70;   // Số lượng
            float col5Width = 80;   // Đơn giá
            float col6Width = 90;   // Thành tiền
            float col7Width = 60;   // Thuế suất (%)
            float col8Width = boxWidth - (col1Width + col2Width + col3Width + col4Width + col5Width + col6Width + col7Width); // Tổng tiền
            
            float colX1 = xStart;
            float colX2 = colX1 + col1Width;
            float colX3 = colX2 + col2Width;
            float colX4 = colX3 + col3Width;
            float colX5 = colX4 + col4Width;
            float colX6 = colX5 + col5Width;
            float colX7 = colX6 + col6Width;
            float colX8 = colX7 + col7Width;

            // Header bảng
            RectangleF headerRect = new RectangleF(colX1, y, boxWidth, 30);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(230, 240, 255)), headerRect);
            g.DrawRectangle(new Pen(DrawingColor.Black, 2), colX1, y, boxWidth, 30);
            
            // Vẽ các đường kẻ dọc cho header
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX2, y, colX2, y + 30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX3, y, colX3, y + 30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX4, y, colX4, y + 30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX5, y, colX5, y + 30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX6, y, colX6, y + 30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX7, y, colX7, y + 30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX8, y, colX8, y + 30);
            
            y += 8;
            g.DrawString("STT", fontBold, brush, colX1 + 3, y);
            g.DrawString("Tên hàng", fontBold, brush, colX2 + 3, y);
            g.DrawString("ĐVT", fontBold, brush, colX3 + 3, y);
            g.DrawString("Số lượng", fontBold, brush, colX4 + 3, y);
            g.DrawString("Đơn giá", fontBold, brush, colX5 + 3, y);
            g.DrawString("Thành tiền", fontBold, brush, colX6 + 3, y);
            g.DrawString("Thuế suất (%)", fontBold, brush, colX7 + 3, y);
            g.DrawString("Tổng tiền", fontBold, brush, colX8 + 3, y);
            y += 22;

            // Chi tiết với màu xen kẽ
            if (data.ChiTiet != null)
            {
                int stt = 1;
                foreach (var item in data.ChiTiet)
                {
                    if (stt % 2 == 0)
                    {
                        RectangleF rowRect = new RectangleF(colX1, y, boxWidth, 22);
                        g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(248, 248, 248)), rowRect);
                    }
                    
                    g.DrawRectangle(Pens.LightGray, colX1, y, boxWidth, 22);
                    
                    g.DrawLine(Pens.LightGray, colX2, y, colX2, y + 22);
                    g.DrawLine(Pens.LightGray, colX3, y, colX3, y + 22);
                    g.DrawLine(Pens.LightGray, colX4, y, colX4, y + 22);
                    g.DrawLine(Pens.LightGray, colX5, y, colX5, y + 22);
                    g.DrawLine(Pens.LightGray, colX6, y, colX6, y + 22);
                    g.DrawLine(Pens.LightGray, colX7, y, colX7, y + 22);
                    g.DrawLine(Pens.LightGray, colX8, y, colX8, y + 22);
                    
                    g.DrawString(stt.ToString(), fontNormal, brush, colX1 + 3, y + 4);
                    g.DrawString(item.TenSP ?? "", fontNormal, brush, colX2 + 3, y + 4);
                    g.DrawString(item.DVT ?? "", fontNormal, brush, colX3 + 3, y + 4);
                    g.DrawString(ChungTuHelper.FormatMoney(item.SoLuong, 2), fontNormal, brush, colX4 + 3, y + 4);
                    g.DrawString(ChungTuHelper.FormatMoney(item.DonGia, 2), fontNormal, brush, colX5 + 3, y + 4);
                    g.DrawString(ChungTuHelper.FormatMoney(item.ThanhTien, 2), fontNormal, brush, colX6 + 3, y + 4);
                    g.DrawString(ChungTuHelper.FormatMoney(item.ThueSuat), fontNormal, brush, colX7 + 3, y + 4);
                    g.DrawString(ChungTuHelper.FormatMoney(item.TongTien, 2), fontNormal, brush, colX8 + 3, y + 4);
                    y += 22;
                    stt++;
                }
            }

            // Tổng thành tiền, Tổng thuế, Tổng tiền
            y += 5;
            RectangleF summaryRect = new RectangleF(colX1, y, boxWidth, 70);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(230, 240, 255)), summaryRect);
            g.DrawRectangle(new Pen(DrawingColor.Black, 2), colX1, y, boxWidth, 70);
            
            // Vẽ đường kẻ dọc cho phần tổng
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX8, y, colX8, y + 70);
            
            y += 8;
            g.DrawString("Tổng thành tiền:", fontBold, brush, colX1 + 5, y);
            g.DrawString(ChungTuHelper.FormatMoney(data.TongThanhTien, 2), fontBold, brush, colX8 + 5, y);
            y += 20;

            g.DrawString("Tổng thuế:", fontBold, brush, colX1 + 5, y);
            g.DrawString(ChungTuHelper.FormatMoney(data.TongThue, 2), fontBold, brush, colX8 + 5, y);
            y += 20;

            SolidBrush blueDarkBrush = new SolidBrush(DrawingColor.FromArgb(0, 51, 102)); // Màu xanh đậm
            g.DrawString("Tổng tiền:", new Font("Arial", 11, FontStyle.Bold), brush, colX1 + 5, y);
            g.DrawString(ChungTuHelper.FormatMoney(data.SoTien, 2) + " VNĐ", new Font("Arial", 11, FontStyle.Bold), blueDarkBrush, colX8 + 5, y);
            y += 30;

            g.DrawString($"Bằng chữ: {data.SoTienChu ?? ""}", new Font("Arial", 10, FontStyle.Italic), brush, xStart, y);
            y += 10;
        }

        private string GetTieuDe()
        {
            switch (loaiPhieu)
            {
                case "PT": return "PHIẾU THU";
                case "PC": return "PHIẾU CHI";
                case "PN": return "PHIẾU NHẬP KHO";
                case "BC": return "PHIẾU BÁO CÓ";
                case "TH": return "PHIẾU TRẢ HÀNG";
                case "BL": return "HÓA ĐƠN BÁN HÀNG";
                case "SNK": return "SỔ NHẬT KÝ CHUNG";
                case "SQT": return "SỔ QUỸ TIỀN MẶT (TK 111)";
                case "STG": return "SỔ TIỀN GỬI NGÂN HÀNG (TK 112)";
                case "SC": return "SỔ CÁI TÀI KHOẢN";
                case "BCDT": return "BÁO CÁO DOANH THU";
                case "BCCP": return "BÁO CÁO CHI PHÍ";
                case "QLCT": return "QUẢN LÝ CHỨNG TỪ";
                default: return "PHIẾU";
            }
        }

        #region PDF Export Methods

        private void AddPhieuThuContent(Document document, PdfFont fontNormal, PdfFont fontBold, PdfFont fontItalic)
        {
            // Thông tin người nộp
            Table infoTable = new Table(2).UseAllAvailableWidth();
            infoTable.SetBackgroundColor(new DeviceRgb(250, 250, 250));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text("Họ và tên người nộp tiền:").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text(data.NguoiNop ?? "").SetFont(fontNormal))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text("Địa chỉ:").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text(data.DiaChi ?? "").SetFont(fontNormal))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text("Lý do nộp:").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text(data.LyDo ?? "").SetFont(fontNormal))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            document.Add(infoTable);

            document.Add(new Paragraph("\n"));

            // Số tiền
            Table moneyTable = new Table(2).UseAllAvailableWidth();
            moneyTable.SetBackgroundColor(new DeviceRgb(230, 240, 255));
            moneyTable.AddCell(new Cell().Add(new Paragraph(new Text("Số tiền:").SetFont(fontBold).SetFontSize(12))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            moneyTable.AddCell(new Cell().Add(new Paragraph(new Text($"{ChungTuHelper.FormatMoney(data.SoTien)} VNĐ").SetFont(fontBold).SetFontSize(14).SetFontColor(new DeviceRgb(0, 51, 102)))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            moneyTable.AddCell(new Cell().Add(new Paragraph(new Text("Bằng chữ:").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            moneyTable.AddCell(new Cell().Add(new Paragraph(new Text(data.SoTienChu ?? "").SetFont(fontItalic))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            document.Add(moneyTable);

            document.Add(new Paragraph(new Text($"\nKèm theo: {data.KemTheo ?? "0"} chứng từ gốc").SetFont(fontItalic)));
        }

        private void AddPhieuChiContent(Document document, PdfFont fontNormal, PdfFont fontBold, PdfFont fontItalic)
        {
            // Thông tin người nhận
            Table infoTable = new Table(2).UseAllAvailableWidth();
            infoTable.SetBackgroundColor(new DeviceRgb(250, 250, 250));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text("Họ và tên người nhận tiền:").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER).SetPadding(5));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text(data.NguoiNhan ?? "").SetFont(fontNormal))).SetBorder(iText.Layout.Borders.Border.NO_BORDER).SetPadding(5));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text("Địa chỉ:").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER).SetPadding(5));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text(data.DiaChi ?? "").SetFont(fontNormal))).SetBorder(iText.Layout.Borders.Border.NO_BORDER).SetPadding(5));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text("Lý do chi:").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER).SetPadding(5));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text(data.LyDo ?? "").SetFont(fontNormal))).SetBorder(iText.Layout.Borders.Border.NO_BORDER).SetPadding(5));
            document.Add(infoTable);

            document.Add(new Paragraph("\n"));

            // Số tiền - Luôn hiển thị số DƯƠNG (không có dấu âm)
            Table moneyTable = new Table(2).UseAllAvailableWidth();
            moneyTable.SetBackgroundColor(new DeviceRgb(230, 240, 255));
            moneyTable.AddCell(new Cell().Add(new Paragraph(new Text("Số tiền:").SetFont(fontBold).SetFontSize(12))).SetBorder(iText.Layout.Borders.Border.NO_BORDER).SetPadding(5));
            moneyTable.AddCell(new Cell().Add(new Paragraph(new Text($"{ChungTuHelper.FormatMoney(Math.Abs(data.SoTien))} VNĐ").SetFont(fontBold).SetFontSize(14).SetFontColor(new DeviceRgb(0, 51, 102)))).SetBorder(iText.Layout.Borders.Border.NO_BORDER).SetPadding(5));
            moneyTable.AddCell(new Cell().Add(new Paragraph(new Text("Bằng chữ:").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER).SetPadding(5));
            moneyTable.AddCell(new Cell().Add(new Paragraph(new Text(data.SoTienChu ?? "").SetFont(fontItalic))).SetBorder(iText.Layout.Borders.Border.NO_BORDER).SetPadding(5));
            document.Add(moneyTable);

            document.Add(new Paragraph(new Text($"\nKèm theo: {data.KemTheo ?? "0"} chứng từ gốc").SetFont(fontItalic)));
        }

        private void AddPhieuNhapKhoContent(Document document, PdfFont fontNormal, PdfFont fontBold, PdfFont fontItalic)
        {
            // Thông tin nhập kho
            Table infoTable = new Table(2).UseAllAvailableWidth();
            infoTable.SetBackgroundColor(new DeviceRgb(250, 250, 250));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text("Họ và tên người giao:").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text(data.NguoiGiao ?? "").SetFont(fontNormal))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text("Nhập tại kho:").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text(data.TenKho ?? "").SetFont(fontNormal))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text("Lý do nhập:").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text(data.LyDo ?? "").SetFont(fontNormal))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            document.Add(infoTable);

            document.Add(new Paragraph("\n"));

            // Bảng chi tiết
            AddChiTietTable(document, "NHẬP KHO", fontNormal, fontBold);

            document.Add(new Paragraph(new Text($"\nBằng chữ: {data.SoTienChu ?? ""}").SetFont(fontItalic)));
        }

        private void AddPhieuBaoCoContent(Document document, PdfFont fontNormal, PdfFont fontBold, PdfFont fontItalic)
        {
            // Thông tin người gửi
            Table infoTable = new Table(2).UseAllAvailableWidth();
            infoTable.SetBackgroundColor(new DeviceRgb(250, 250, 250));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text("Người gửi tiền:").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text(data.NguoiNop ?? "").SetFont(fontNormal))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text("Nội dung chuyển khoản:").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text(data.LyDo ?? "").SetFont(fontNormal))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text("Tài khoản ngân hàng:").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text(data.TaiKhoanNH ?? "").SetFont(fontNormal))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            document.Add(infoTable);

            document.Add(new Paragraph("\n"));

            // Số tiền
            Table moneyTable = new Table(2).UseAllAvailableWidth();
            moneyTable.SetBackgroundColor(new DeviceRgb(230, 240, 255));
            moneyTable.AddCell(new Cell().Add(new Paragraph(new Text("Số tiền:").SetFont(fontBold).SetFontSize(12))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            moneyTable.AddCell(new Cell().Add(new Paragraph(new Text($"{ChungTuHelper.FormatMoney(data.SoTien)} VNĐ").SetFont(fontBold).SetFontSize(14).SetFontColor(new DeviceRgb(0, 51, 102)))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            moneyTable.AddCell(new Cell().Add(new Paragraph(new Text("Bằng chữ:").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            moneyTable.AddCell(new Cell().Add(new Paragraph(new Text(data.SoTienChu ?? "").SetFont(fontItalic))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            document.Add(moneyTable);

            document.Add(new Paragraph(new Text($"\nKèm theo: {data.KemTheo ?? "0"} chứng từ gốc").SetFont(fontItalic)));
        }

        private void AddPhieuTraHangContent(Document document, PdfFont fontNormal, PdfFont fontBold, PdfFont fontItalic)
        {
            // Thông tin khách hàng
            Table infoTable = new Table(2).UseAllAvailableWidth();
            infoTable.SetBackgroundColor(new DeviceRgb(250, 250, 250));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text("Khách hàng:").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text(data.NguoiNop ?? "").SetFont(fontNormal))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text("Địa chỉ:").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text(data.DiaChi ?? "").SetFont(fontNormal))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text("Lý do trả hàng:").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text(data.LyDo ?? "").SetFont(fontNormal))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            document.Add(infoTable);

            document.Add(new Paragraph("\n"));

            // Bảng chi tiết với VAT
            Table table = new Table(8).UseAllAvailableWidth();
            table.SetBackgroundColor(new DeviceRgb(230, 240, 255));

            // Header
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("STT").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Tên hàng").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("ĐVT").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Số lượng").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Đơn giá").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Thành tiền").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Thuế suất (%)").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Tổng tiền").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));

            // Chi tiết
            if (data.ChiTiet != null)
            {
                int stt = 1;
                foreach (var item in data.ChiTiet)
                {
                    table.AddCell(new Cell().Add(new Paragraph(new Text(stt.ToString()).SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.TenSP ?? "").SetFont(fontNormal))));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.DVT ?? "").SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(item.SoLuong, 2)).SetFont(fontNormal))).SetTextAlignment(TextAlignment.RIGHT));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(item.DonGia, 2)).SetFont(fontNormal))).SetTextAlignment(TextAlignment.RIGHT));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(item.ThanhTien, 2)).SetFont(fontNormal))).SetTextAlignment(TextAlignment.RIGHT));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(item.ThueSuat)).SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(item.TongTien, 2)).SetFont(fontNormal))).SetTextAlignment(TextAlignment.RIGHT));
                    stt++;
                }
            }

            // Tổng thành tiền
            table.AddCell(new Cell(1, 5).Add(new Paragraph(new Text("Tổng thành tiền:").SetFont(fontBold))).SetBackgroundColor(new DeviceRgb(230, 240, 255)));
            table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(data.TongThanhTien, 2)).SetFont(fontBold))).SetTextAlignment(TextAlignment.RIGHT).SetBackgroundColor(new DeviceRgb(230, 240, 255)));
            table.AddCell(new Cell(1, 2).SetBackgroundColor(new DeviceRgb(230, 240, 255)));

            // Tổng thuế
            table.AddCell(new Cell(1, 5).Add(new Paragraph(new Text("Tổng thuế:").SetFont(fontBold))).SetBackgroundColor(new DeviceRgb(230, 240, 255)));
            table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(data.TongThue, 2)).SetFont(fontBold))).SetTextAlignment(TextAlignment.RIGHT).SetBackgroundColor(new DeviceRgb(230, 240, 255)));
            table.AddCell(new Cell(1, 2).SetBackgroundColor(new DeviceRgb(230, 240, 255)));

            // Tổng tiền
            table.AddCell(new Cell(1, 5).Add(new Paragraph(new Text("Tổng tiền:").SetFont(fontBold).SetFontSize(12))).SetBackgroundColor(new DeviceRgb(230, 240, 255)));
            table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(data.SoTien, 2)).SetFont(fontBold).SetFontSize(12))).SetTextAlignment(TextAlignment.RIGHT).SetBackgroundColor(new DeviceRgb(230, 240, 255)));
            table.AddCell(new Cell(1, 2).SetBackgroundColor(new DeviceRgb(230, 240, 255)));

            document.Add(table);

            document.Add(new Paragraph(new Text($"\nBằng chữ: {data.SoTienChu ?? ""}").SetFont(fontItalic)));
        }

        private void AddHoaDonBanHangContent(Document document, PdfFont fontNormal, PdfFont fontBold, PdfFont fontItalic)
        {
            // Thông tin khách hàng
            Table infoTable = new Table(2).UseAllAvailableWidth();
            infoTable.SetBackgroundColor(new DeviceRgb(250, 250, 250));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text("Khách hàng:").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text(data.NguoiNop ?? "").SetFont(fontNormal))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text("Địa chỉ:").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text(data.DiaChi ?? "").SetFont(fontNormal))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text("Hình thức:").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            infoTable.AddCell(new Cell().Add(new Paragraph(new Text(data.LyDo ?? "").SetFont(fontNormal))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            document.Add(infoTable);

            document.Add(new Paragraph("\n"));

            // Bảng chi tiết
            AddChiTietTable(document, "BÁN HÀNG", fontNormal, fontBold);

            document.Add(new Paragraph(new Text($"\nBằng chữ: {data.SoTienChu ?? ""}").SetFont(fontItalic)));
        }

        private void AddChiTietTable(Document document, string loai, PdfFont fontNormal, PdfFont fontBold)
        {
            Table table = new Table(7).UseAllAvailableWidth();
            table.SetBackgroundColor(new DeviceRgb(230, 240, 255));

            // Header
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("STT").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Mã SP").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Tên hàng hóa").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("ĐVT").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("SL").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Đơn giá").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Thành tiền").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));

            // Chi tiết
            if (data.ChiTiet != null)
            {
                int stt = 1;
                foreach (var item in data.ChiTiet)
                {
                    table.AddCell(new Cell().Add(new Paragraph(new Text(stt.ToString()).SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.MaSP ?? "").SetFont(fontNormal))));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.TenSP ?? "").SetFont(fontNormal))));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.DVT ?? "").SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(item.SoLuong)).SetFont(fontNormal))).SetTextAlignment(TextAlignment.RIGHT));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(item.DonGia)).SetFont(fontNormal))).SetTextAlignment(TextAlignment.RIGHT));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(item.ThanhTien)).SetFont(fontNormal))).SetTextAlignment(TextAlignment.RIGHT));
                    stt++;
                }
            }

            // Tổng cộng
            table.AddCell(new Cell(1, 6).Add(new Paragraph(new Text("Tổng cộng:").SetFont(fontBold))).SetBackgroundColor(new DeviceRgb(230, 240, 255)));
            table.AddCell(new Cell().Add(new Paragraph(new Text($"{ChungTuHelper.FormatMoney(data.SoTien)} VNĐ").SetFont(fontBold).SetFontColor(new DeviceRgb(0, 51, 102)))).SetTextAlignment(TextAlignment.RIGHT).SetBackgroundColor(new DeviceRgb(230, 240, 255)));

            document.Add(table);
        }

        private void AddSoNhatKyChungContent(Document document, PdfFont fontNormal, PdfFont fontBold, PdfFont fontItalic)
        {
            // Header theo mẫu S03a-DN
            document.Add(new Paragraph(new Text("SỔ NHẬT KÝ CHUNG").SetFont(fontBold).SetFontSize(16)).SetTextAlignment(TextAlignment.CENTER));
            document.Add(new Paragraph(new Text($"Năm {data.TuNgay:yyyy}").SetFont(fontBold)).SetTextAlignment(TextAlignment.CENTER));
            document.Add(new Paragraph("\n"));

            // Table với 10 cột theo chuẩn S03a-DN: A, B, C, D, E, G, H, 1, 2
            Table table = new Table(10).UseAllAvailableWidth();
            table.SetBackgroundColor(new DeviceRgb(240, 248, 255));

            // Header row 1: Tên các cột chính
            table.AddHeaderCell(new Cell(1, 1).Add(new Paragraph(new Text("Ngày, tháng ghi sổ").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell(2, 1).Add(new Paragraph(new Text("Chứng từ").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell(1, 1).Add(new Paragraph(new Text("Diễn giải").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell(1, 1).Add(new Paragraph(new Text("Đã ghi sổ cái").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell(1, 1).Add(new Paragraph(new Text("STT dòng").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell(1, 1).Add(new Paragraph(new Text("Số hiệu TK đối ứng").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell(2, 1).Add(new Paragraph(new Text("Số phát sinh").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));

            // Header row 2: Chi tiết các cột
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Số hiệu").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Ngày, tháng").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Nợ").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Có").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));

            // Dòng "Số trang trước chuyển sang"
            table.AddCell(new Cell(1, 4).Add(new Paragraph(new Text("Số trang trước chuyển sang").SetFont(fontItalic))));
            table.AddCell(new Cell().Add(new Paragraph(new Text("").SetFont(fontNormal))));
            table.AddCell(new Cell().Add(new Paragraph(new Text("").SetFont(fontNormal))));
            table.AddCell(new Cell().Add(new Paragraph(new Text("").SetFont(fontNormal))));
            table.AddCell(new Cell().Add(new Paragraph(new Text("").SetFont(fontNormal))));
            table.AddCell(new Cell().Add(new Paragraph(new Text("").SetFont(fontNormal))));

            decimal tongNo = 0;
            decimal tongCo = 0;

            if (data.ChiTietSoNhatKy != null)
            {
                int stt = 1;
                foreach (var item in data.ChiTietSoNhatKy)
                {
                    decimal soTienNo = item.SoTienNo;
                    decimal soTienCo = item.SoTienCo;
                    
                    tongNo += soTienNo;
                    tongCo += soTienCo;

                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.NgayChungTu.ToString("dd/MM/yyyy")).SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.SoChungTu ?? "").SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.NgayChungTu.ToString("dd/MM/yyyy")).SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.NoiDung ?? "").SetFont(fontNormal))));
                    table.AddCell(new Cell().Add(new Paragraph(new Text("").SetFont(fontNormal)))); // Đã ghi sổ cái
                    table.AddCell(new Cell().Add(new Paragraph(new Text(stt.ToString()).SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.TKCo ?? "").SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(soTienNo)).SetFont(fontNormal))).SetTextAlignment(TextAlignment.RIGHT));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(soTienCo)).SetFont(fontNormal))).SetTextAlignment(TextAlignment.RIGHT));
                    stt++;
                }
            }

            // Dòng "Cộng chuyển sang trang sau"
            table.AddCell(new Cell(1, 4).Add(new Paragraph(new Text("Cộng chuyển sang trang sau").SetFont(fontBold))));
            table.AddCell(new Cell().Add(new Paragraph(new Text("x").SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
            table.AddCell(new Cell().Add(new Paragraph(new Text("x").SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
            table.AddCell(new Cell().Add(new Paragraph(new Text("x").SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
            table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(tongNo)).SetFont(fontBold))).SetTextAlignment(TextAlignment.RIGHT));
            table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(tongCo)).SetFont(fontBold))).SetTextAlignment(TextAlignment.RIGHT));

            document.Add(table);
            
            // Footer với thông tin người lập, kế toán trưởng, người đại diện
            document.Add(new Paragraph("\n"));
            document.Add(new Paragraph(new Text($"- Sổ này có ... trang, đánh số từ trang số 01 đến trang ...").SetFont(fontNormal)));
            document.Add(new Paragraph(new Text($"- Ngày mở sổ: {data.TuNgay:dd/MM/yyyy}").SetFont(fontNormal)));
            document.Add(new Paragraph("\n"));
            
            // Chữ ký
            Table signatureTable = new Table(3).UseAllAvailableWidth();
            signatureTable.AddCell(new Cell().Add(new Paragraph(new Text("Người lập biểu").SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
            signatureTable.AddCell(new Cell().Add(new Paragraph(new Text("Kế toán trưởng").SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
            signatureTable.AddCell(new Cell().Add(new Paragraph(new Text("Người đại diện theo pháp luật").SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
            signatureTable.AddCell(new Cell().Add(new Paragraph(new Text("(Ký, họ tên)").SetFont(fontItalic))).SetTextAlignment(TextAlignment.CENTER));
            signatureTable.AddCell(new Cell().Add(new Paragraph(new Text("(Ký, họ tên)").SetFont(fontItalic))).SetTextAlignment(TextAlignment.CENTER));
            signatureTable.AddCell(new Cell().Add(new Paragraph(new Text("(Ký, họ tên, đóng dấu)").SetFont(fontItalic))).SetTextAlignment(TextAlignment.CENTER));
            document.Add(signatureTable);
        }

        private void AddSoQuyTienMatContent(Document document, PdfFont fontNormal, PdfFont fontBold, PdfFont fontItalic)
        {
            document.Add(new Paragraph(new Text($"Từ ngày {data.TuNgay:dd/MM/yyyy} đến ngày {data.DenNgay:dd/MM/yyyy}").SetFont(fontBold)).SetTextAlignment(TextAlignment.CENTER));
            document.Add(new Paragraph(new Text($"Số dư đầu kỳ: {data.SoDuDauKy:N0} VNĐ").SetFont(fontBold)));
            document.Add(new Paragraph("\n"));

            Table table = new Table(7).UseAllAvailableWidth();
            table.SetBackgroundColor(new DeviceRgb(230, 240, 255));

            // Header
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("STT").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Ngày").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Số CT").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Nội dung").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Thu").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Chi").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Số dư").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));

            if (data.ChiTietSoQuy != null)
            {
                int stt = 1;
                foreach (var item in data.ChiTietSoQuy)
                {
                    table.AddCell(new Cell().Add(new Paragraph(new Text(stt.ToString()).SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.NgayChungTu.ToString("dd/MM/yyyy")).SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.SoChungTu ?? "").SetFont(fontNormal))));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.NoiDung ?? "").SetFont(fontNormal))));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(item.ThuTien)).SetFont(fontNormal))).SetTextAlignment(TextAlignment.RIGHT));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(item.ChiTien)).SetFont(fontNormal))).SetTextAlignment(TextAlignment.RIGHT));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(item.SoDu)).SetFont(fontBold))).SetTextAlignment(TextAlignment.RIGHT));
                    stt++;
                }
            }

            // Tổng cộng
            table.AddCell(new Cell(1, 3).Add(new Paragraph(new Text("Tổng cộng:").SetFont(fontBold))).SetBackgroundColor(new DeviceRgb(230, 240, 255)));
            table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(data.TongThu)).SetFont(fontBold))).SetTextAlignment(TextAlignment.RIGHT).SetBackgroundColor(new DeviceRgb(230, 240, 255)));
            table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(data.TongChi)).SetFont(fontBold))).SetTextAlignment(TextAlignment.RIGHT).SetBackgroundColor(new DeviceRgb(230, 240, 255)));
            table.AddCell(new Cell().Add(new Paragraph(new Text($"{ChungTuHelper.FormatMoney(data.SoDuCuoiKy)} VNĐ").SetFont(fontBold).SetFontColor(new DeviceRgb(0, 51, 102)))).SetTextAlignment(TextAlignment.RIGHT).SetBackgroundColor(new DeviceRgb(230, 240, 255)));

            document.Add(table);
            AddChuKy(document, fontNormal, fontBold, fontItalic);
        }

        private void AddSoTienGuiNganHangContent(Document document, PdfFont fontNormal, PdfFont fontBold, PdfFont fontItalic)
        {
            AddSoQuyTienMatContent(document, fontNormal, fontBold, fontItalic); // Tương tự
        }

        private void AddSoCaiContent(Document document, PdfFont fontNormal, PdfFont fontBold, PdfFont fontItalic)
        {
            document.Add(new Paragraph(new Text($"Từ ngày {data.TuNgay:dd/MM/yyyy} đến ngày {data.DenNgay:dd/MM/yyyy}").SetFont(fontBold)).SetTextAlignment(TextAlignment.CENTER));
            document.Add(new Paragraph(new Text($"Tài khoản: {data.TenTaiKhoan ?? ""}").SetFont(fontBold)));
            document.Add(new Paragraph(new Text($"Dư đầu kỳ: {data.SoDuDauKy:N0} VNĐ ({data.TinhChatDuDauKy ?? ""})").SetFont(fontNormal)));
            document.Add(new Paragraph("\n"));

            Table table = new Table(8).UseAllAvailableWidth();
            table.SetBackgroundColor(new DeviceRgb(230, 240, 255));

            // Header
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("STT").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Ngày").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Số CT").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Diễn giải").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("TK ĐƯ").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("PS Nợ").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("PS Có").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Dư cuối").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));

            if (data.ChiTietSoCai != null)
            {
                int stt = 1;
                foreach (var item in data.ChiTietSoCai)
                {
                    table.AddCell(new Cell().Add(new Paragraph(new Text(stt.ToString()).SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.NgayCT.ToString("dd/MM/yyyy")).SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.SoCT ?? "").SetFont(fontNormal))));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.DienGiai ?? "").SetFont(fontNormal))));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.TKDoiUng ?? "").SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(item.PhatSinhNo)).SetFont(fontNormal))).SetTextAlignment(TextAlignment.RIGHT));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(item.PhatSinhCo)).SetFont(fontNormal))).SetTextAlignment(TextAlignment.RIGHT));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(item.DuCuoi)).SetFont(fontBold))).SetTextAlignment(TextAlignment.RIGHT));
                    stt++;
                }
            }

            // Tổng cộng
            table.AddCell(new Cell(1, 5).Add(new Paragraph(new Text("Tổng cộng:").SetFont(fontBold))).SetBackgroundColor(new DeviceRgb(230, 240, 255)));
            table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(data.TongPSNo)).SetFont(fontBold))).SetTextAlignment(TextAlignment.RIGHT).SetBackgroundColor(new DeviceRgb(230, 240, 255)));
            table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(data.TongPSCo)).SetFont(fontBold))).SetTextAlignment(TextAlignment.RIGHT).SetBackgroundColor(new DeviceRgb(230, 240, 255)));
            table.AddCell(new Cell().Add(new Paragraph(new Text($"{ChungTuHelper.FormatMoney(data.SoDuCuoiKy)} ({data.TinhChatDuCuoiKy ?? ""})").SetFont(fontBold).SetFontColor(new DeviceRgb(0, 51, 102)))).SetTextAlignment(TextAlignment.RIGHT).SetBackgroundColor(new DeviceRgb(230, 240, 255)));

            document.Add(table);
            AddChuKy(document, fontNormal, fontBold, fontItalic);
        }

        private void AddBaoCaoDoanhThuContent(Document document, PdfFont fontNormal, PdfFont fontBold, PdfFont fontItalic)
        {
            document.Add(new Paragraph(new Text($"Từ ngày {data.TuNgay:dd/MM/yyyy} đến ngày {data.DenNgay:dd/MM/yyyy}").SetFont(fontBold)).SetTextAlignment(TextAlignment.CENTER));
            document.Add(new Paragraph("\n"));

            Table table = new Table(5).UseAllAvailableWidth();
            table.SetBackgroundColor(new DeviceRgb(230, 240, 255));

            // Header
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("STT").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Ngày").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Số CT").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Nội dung").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Doanh thu").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));

            if (data.ChiTietBaoCao != null)
            {
                int stt = 1;
                foreach (var item in data.ChiTietBaoCao)
                {
                    table.AddCell(new Cell().Add(new Paragraph(new Text(stt.ToString()).SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.NgayChungTu.ToString("dd/MM/yyyy")).SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.SoChungTu ?? "").SetFont(fontNormal))));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.NoiDung ?? "").SetFont(fontNormal))));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(item.SoTien)).SetFont(fontNormal))).SetTextAlignment(TextAlignment.RIGHT));
                    stt++;
                }
            }

            // Tổng cộng
            table.AddCell(new Cell(1, 4).Add(new Paragraph(new Text($"Tổng cộng: {data.SoButToan} bút toán").SetFont(fontBold))).SetBackgroundColor(new DeviceRgb(230, 240, 255)));
            table.AddCell(new Cell().Add(new Paragraph(new Text($"{data.SoTien:N0} VNĐ").SetFont(fontBold).SetFontColor(new DeviceRgb(0, 51, 102)))).SetTextAlignment(TextAlignment.RIGHT).SetBackgroundColor(new DeviceRgb(230, 240, 255)));

            document.Add(table);
            AddChuKy(document, fontNormal, fontBold, fontItalic);
        }

        private void AddBaoCaoChiPhiContent(Document document, PdfFont fontNormal, PdfFont fontBold, PdfFont fontItalic)
        {
            document.Add(new Paragraph(new Text($"Từ ngày {data.TuNgay:dd/MM/yyyy} đến ngày {data.DenNgay:dd/MM/yyyy}").SetFont(fontBold)).SetTextAlignment(TextAlignment.CENTER));
            document.Add(new Paragraph("\n"));

            Table table = new Table(6).UseAllAvailableWidth();
            table.SetBackgroundColor(new DeviceRgb(230, 240, 255));

            // Header
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("STT").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Ngày").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Số CT").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Nội dung").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Loại chi phí").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Chi phí").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));

            if (data.ChiTietBaoCao != null)
            {
                int stt = 1;
                foreach (var item in data.ChiTietBaoCao)
                {
                    table.AddCell(new Cell().Add(new Paragraph(new Text(stt.ToString()).SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.NgayChungTu.ToString("dd/MM/yyyy")).SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.SoChungTu ?? "").SetFont(fontNormal))));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.NoiDung ?? "").SetFont(fontNormal))));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.LoaiChiPhi ?? "").SetFont(fontNormal))));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(item.SoTien)).SetFont(fontNormal))).SetTextAlignment(TextAlignment.RIGHT));
                    stt++;
                }
            }

            // Tổng cộng
            table.AddCell(new Cell(1, 5).Add(new Paragraph(new Text($"Tổng cộng: {data.SoButToan} bút toán").SetFont(fontBold))).SetBackgroundColor(new DeviceRgb(230, 240, 255)));
            table.AddCell(new Cell().Add(new Paragraph(new Text($"{data.SoTien:N0} VNĐ").SetFont(fontBold).SetFontColor(new DeviceRgb(0, 51, 102)))).SetTextAlignment(TextAlignment.RIGHT).SetBackgroundColor(new DeviceRgb(230, 240, 255)));

            document.Add(table);
            AddChuKy(document, fontNormal, fontBold, fontItalic);
        }

        private void AddQuanLyChungTuContent(Document document, PdfFont fontNormal, PdfFont fontBold, PdfFont fontItalic)
        {
            document.Add(new Paragraph(new Text($"Từ ngày {data.TuNgay:dd/MM/yyyy} đến ngày {data.DenNgay:dd/MM/yyyy}").SetFont(fontBold)).SetTextAlignment(TextAlignment.CENTER));
            document.Add(new Paragraph("\n"));

            Table table = new Table(7).UseAllAvailableWidth();
            table.SetBackgroundColor(new DeviceRgb(230, 240, 255));

            // Header
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("STT").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Ngày CT").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Số CT").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Loại").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Loại chứng từ").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Diễn giải").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(new Text("Tổng tiền").SetFont(fontBold))).SetTextAlignment(TextAlignment.CENTER));

            if (data.ChiTietChungTu != null)
            {
                int stt = 1;
                foreach (var item in data.ChiTietChungTu)
                {
                    table.AddCell(new Cell().Add(new Paragraph(new Text(stt.ToString()).SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.NgayChungTu.ToString("dd/MM/yyyy")).SetFont(fontNormal))).SetTextAlignment(TextAlignment.CENTER));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.SoChungTu ?? "").SetFont(fontNormal))));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.MaLoaiCT ?? "").SetFont(fontNormal))));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.LoaiChungTu ?? "").SetFont(fontNormal))));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(item.DienGiai ?? "").SetFont(fontNormal))));
                    table.AddCell(new Cell().Add(new Paragraph(new Text(ChungTuHelper.FormatMoney(item.TongTien)).SetFont(fontNormal))).SetTextAlignment(TextAlignment.RIGHT));
                    stt++;
                }
            }

            // Tổng cộng
            table.AddCell(new Cell(1, 6).Add(new Paragraph(new Text($"Tổng số: {data.SoButToan} chứng từ").SetFont(fontBold))).SetBackgroundColor(new DeviceRgb(230, 240, 255)));
            table.AddCell(new Cell().Add(new Paragraph(new Text($"{data.SoTien:N0} VNĐ").SetFont(fontBold).SetFontColor(new DeviceRgb(0, 51, 102)))).SetTextAlignment(TextAlignment.RIGHT).SetBackgroundColor(new DeviceRgb(230, 240, 255)));

            document.Add(table);
            AddChuKy(document, fontNormal, fontBold, fontItalic);
        }

        private void AddChuKy(Document document, PdfFont fontNormal, PdfFont fontBold, PdfFont fontItalic)
        {
            document.Add(new Paragraph("\n\n"));
            Table signatureTable = new Table(3).UseAllAvailableWidth();
            signatureTable.AddCell(new Cell().Add(new Paragraph(new Text("Người lập biểu").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            signatureTable.AddCell(new Cell().Add(new Paragraph(new Text("Kế toán trưởng").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            signatureTable.AddCell(new Cell().Add(new Paragraph(new Text("Giám đốc").SetFont(fontBold))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            signatureTable.AddCell(new Cell().Add(new Paragraph(new Text("(Ký, họ tên)").SetFont(fontItalic))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            signatureTable.AddCell(new Cell().Add(new Paragraph(new Text("(Ký, họ tên)").SetFont(fontItalic))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            signatureTable.AddCell(new Cell().Add(new Paragraph(new Text("(Ký, họ tên)").SetFont(fontItalic))).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            document.Add(signatureTable);
        }

        #endregion

        private void PrintPhieuThu(Graphics g, ref float y, float left, float right, Font fontNormal, Font fontBold, Font fontItalic, Brush brush)
        {
            float boxWidth = right - left - 40;
            float xStart = left + 20;
            
            // Thông tin người nộp - với background
            RectangleF infoBox = new RectangleF(xStart, y, boxWidth, 100);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(250, 250, 250)), infoBox);
            g.DrawRectangle(new Pen(DrawingColor.LightGray, 1), xStart, y, boxWidth, 100);
            
            y += 10;
            g.DrawString("Họ và tên người nộp tiền:", fontBold, brush, xStart + 10, y);
            g.DrawString(data.NguoiNop, fontNormal, brush, xStart + 200, y);
            y += 25;
            g.DrawString("Địa chỉ:", fontBold, brush, xStart + 10, y);
            g.DrawString(data.DiaChi, fontNormal, brush, xStart + 200, y);
            y += 25;
            g.DrawString("Lý do nộp:", fontBold, brush, xStart + 10, y);
            g.DrawString(data.LyDo, fontNormal, brush, xStart + 200, y);
            y += 30;

            // Số tiền - với box nổi bật
            y += 10;
            RectangleF moneyBox = new RectangleF(xStart, y, boxWidth, 65);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(230, 240, 255)), moneyBox);
            g.DrawRectangle(new Pen(DrawingColor.FromArgb(0, 51, 102), 2), xStart, y, boxWidth, 65);
            
            y += 15;
            g.DrawString("Số tiền:", new Font("Arial", 12, FontStyle.Bold), brush, xStart + 10, y);
            SolidBrush blueDarkBrush = new SolidBrush(DrawingColor.FromArgb(0, 51, 102)); // Màu xanh đậm
            g.DrawString($"{data.SoTien:N0} VNĐ", new Font("Arial", 14, FontStyle.Bold), blueDarkBrush, xStart + 120, y);
            y += 28;
            g.DrawString("Bằng chữ:", fontBold, brush, xStart + 10, y);
            g.DrawString(data.SoTienChu, new Font("Arial", 10, FontStyle.Italic), brush, xStart + 120, y);
            y += 35;

            g.DrawString($"Kèm theo: {data.KemTheo} chứng từ gốc", fontItalic, brush, xStart + 10, y);
            y += 10;
        }

        private void PrintPhieuChi(Graphics g, ref float y, float left, float right, Font fontNormal, Font fontBold, Font fontItalic, Brush brush)
        {
            float boxWidth = right - left - 40;
            float xStart = left + 20;
            
            // Thông tin người nhận - với background và chiều cao lớn hơn
            RectangleF infoBox = new RectangleF(xStart, y, boxWidth, 110);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(250, 250, 250)), infoBox);
            g.DrawRectangle(new Pen(DrawingColor.LightGray, 1), xStart, y, boxWidth, 110);
            
            y += 10;
            g.DrawString("Họ và tên người nhận tiền:", fontBold, brush, xStart + 10, y);
            
            // Vẽ tên người nhận với wrap text
            string nguoiNhan = data.NguoiNhan ?? "";
            RectangleF rectNguoiNhan = new RectangleF(xStart + 220, y, boxWidth - 230, 20);
            g.DrawString(nguoiNhan, fontNormal, brush, rectNguoiNhan);
            
            y += 28;
            g.DrawString("Địa chỉ:", fontBold, brush, xStart + 10, y);
            
            // Vẽ địa chỉ với wrap text
            string diaChi = data.DiaChi ?? "";
            RectangleF rectDiaChi = new RectangleF(xStart + 220, y, boxWidth - 230, 35);
            g.DrawString(diaChi, fontNormal, brush, rectDiaChi);
            
            y += 38;
            g.DrawString("Lý do chi:", fontBold, brush, xStart + 10, y);
            
            // Vẽ lý do với wrap text
            string lyDo = data.LyDo ?? "";
            RectangleF rectLyDo = new RectangleF(xStart + 220, y, boxWidth - 230, 20);
            g.DrawString(lyDo, fontNormal, brush, rectLyDo);
            
            y += 30;

            // Số tiền - với box nổi bật
            y += 10;
            RectangleF moneyBox = new RectangleF(xStart, y, boxWidth, 70);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(230, 240, 255)), moneyBox);
            g.DrawRectangle(new Pen(DrawingColor.FromArgb(0, 51, 102), 2), xStart, y, boxWidth, 70);
            
            y += 15;
            g.DrawString("Số tiền:", new Font("Arial", 12, FontStyle.Bold), brush, xStart + 10, y);
            SolidBrush blueDarkBrush = new SolidBrush(DrawingColor.FromArgb(0, 51, 102)); // Màu xanh đậm
            g.DrawString($"{Math.Abs(data.SoTien):N0} VNĐ", new Font("Arial", 14, FontStyle.Bold), blueDarkBrush, xStart + 120, y);
            y += 30;
            g.DrawString("Bằng chữ:", fontBold, brush, xStart + 10, y);
            
            // Vẽ số tiền chữ với wrap text
            string soTienChu = data.SoTienChu ?? "";
            RectangleF rectTienChu = new RectangleF(xStart + 120, y, boxWidth - 130, 20);
            g.DrawString(soTienChu, new Font("Arial", 10, FontStyle.Italic), brush, rectTienChu);
            
            y += 30;

            string kemTheo = data.KemTheo ?? "0";
            g.DrawString($"Kèm theo: {kemTheo} chứng từ gốc", fontItalic, brush, xStart + 10, y);
            y += 10;
        }

        private void PrintPhieuNhapKho(Graphics g, ref float y, float left, float right, Font fontNormal, Font fontBold, Font fontItalic, Brush brush)
        {
            float boxWidth = right - left - 40;
            float xStart = left + 20;
            
            // Thông tin nhập kho - với background
            RectangleF infoBox = new RectangleF(xStart, y, boxWidth, 75);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(250, 250, 250)), infoBox);
            g.DrawRectangle(new Pen(DrawingColor.LightGray, 1), xStart, y, boxWidth, 75);
            
            y += 10;
            g.DrawString("Họ và tên người giao:", fontBold, brush, xStart + 10, y);
            g.DrawString(data.NguoiGiao, fontNormal, brush, xStart + 180, y);
            y += 25;
            g.DrawString("Nhập tại kho:", fontBold, brush, xStart + 10, y);
            g.DrawString(data.TenKho, fontNormal, brush, xStart + 180, y);
            y += 25;
            g.DrawString("Lý do nhập:", fontBold, brush, xStart + 10, y);
            g.DrawString(data.LyDo, fontNormal, brush, xStart + 180, y);
            y += 30;

            // Bảng chi tiết với border đẹp hơn - Điều chỉnh độ rộng cột
            float col1Width = 40;   // STT
            float col2Width = 80;   // Mã SP
            float col3Width = 250;  // Tên hàng hóa
            float col4Width = 60;   // ĐVT
            float col5Width = 60;   // SL
            float col6Width = 90;   // Đơn giá
            float col7Width = boxWidth - (col1Width + col2Width + col3Width + col4Width + col5Width + col6Width); // Thành tiền
            
            float colX1 = xStart;
            float colX2 = colX1 + col1Width;
            float colX3 = colX2 + col2Width;
            float colX4 = colX3 + col3Width;
            float colX5 = colX4 + col4Width;
            float colX6 = colX5 + col5Width;
            float colX7 = colX6 + col6Width;

            // Header bảng với background xanh nhạt
            RectangleF headerRect = new RectangleF(colX1, y, boxWidth, 30);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(230, 240, 255)), headerRect);
            g.DrawRectangle(new Pen(DrawingColor.Black, 2), colX1, y, boxWidth, 30);
            
            // Vẽ các đường kẻ dọc cho header
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX2, y, colX2, y + 30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX3, y, colX3, y + 30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX4, y, colX4, y + 30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX5, y, colX5, y + 30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX6, y, colX6, y + 30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX7, y, colX7, y + 30);
            
            y += 8;
            g.DrawString("STT", fontBold, brush, colX1 + 5, y);
            g.DrawString("Mã SP", fontBold, brush, colX2 + 5, y);
            g.DrawString("Tên hàng hóa", fontBold, brush, colX3 + 5, y);
            g.DrawString("ĐVT", fontBold, brush, colX4 + 5, y);
            g.DrawString("SL", fontBold, brush, colX5 + 5, y);
            g.DrawString("Đơn giá", fontBold, brush, colX6 + 5, y);
            g.DrawString("Thành tiền", fontBold, brush, colX7 + 5, y);
            y += 22;

            // Chi tiết với màu xen kẽ
            if (data.ChiTiet != null)
            {
                int stt = 1;
                foreach (var item in data.ChiTiet)
                {
                    // Màu nền xen kẽ
                    if (stt % 2 == 0)
                    {
                        RectangleF rowRect = new RectangleF(colX1, y, boxWidth, 22);
                        g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(248, 248, 248)), rowRect);
                    }
                    
                    g.DrawRectangle(Pens.LightGray, colX1, y, boxWidth, 22);
                    
                    // Vẽ các đường kẻ dọc cho từng dòng
                    g.DrawLine(Pens.LightGray, colX2, y, colX2, y + 22);
                    g.DrawLine(Pens.LightGray, colX3, y, colX3, y + 22);
                    g.DrawLine(Pens.LightGray, colX4, y, colX4, y + 22);
                    g.DrawLine(Pens.LightGray, colX5, y, colX5, y + 22);
                    g.DrawLine(Pens.LightGray, colX6, y, colX6, y + 22);
                    g.DrawLine(Pens.LightGray, colX7, y, colX7, y + 22);
                    
                    g.DrawString(stt.ToString(), fontNormal, brush, colX1 + 5, y + 4);
                    g.DrawString(item.MaSP, fontNormal, brush, colX2 + 5, y + 4);
                    g.DrawString(item.TenSP, fontNormal, brush, colX3 + 5, y + 4);
                    g.DrawString(item.DVT, fontNormal, brush, colX4 + 5, y + 4);
                    g.DrawString(ChungTuHelper.FormatMoney(item.SoLuong), fontNormal, brush, colX5 + 5, y + 4);
                    g.DrawString(ChungTuHelper.FormatMoney(item.DonGia), fontNormal, brush, colX6 + 5, y + 4);
                    g.DrawString(ChungTuHelper.FormatMoney(item.ThanhTien), fontNormal, brush, colX7 + 5, y + 4);
                    y += 22;
                    stt++;
                }
            }

            // Tổng cộng với background vàng nhạt
            RectangleF totalRect = new RectangleF(colX1, y, boxWidth, 25);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(230, 240, 255)), totalRect);
            g.DrawRectangle(new Pen(DrawingColor.Black, 2), colX1, y, boxWidth, 25);

            // Vẽ đường kẻ dọc cho dòng tổng cộng
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX7, y, colX7, y + 25);

            g.DrawString("Tổng cộng:", fontBold, brush, colX1 + 5, y + 5);
            g.DrawString(ChungTuHelper.FormatMoney(data.SoTien) + " VNĐ", fontBold, new SolidBrush(DrawingColor.FromArgb(0, 51, 102)), colX7 + 5, y + 5);
            y += 30;

            g.DrawString($"Bằng chữ: {data.SoTienChu}", new Font("Arial", 10, FontStyle.Italic), brush, xStart, y);
            y += 10;
        }

        private void PrintHoaDonBanHang(Graphics g, ref float y, float left, float right, Font fontNormal, Font fontBold, Font fontItalic, Brush brush)
        {
            float boxWidth = right - left - 40;
            float xStart = left + 20;
            
            // Thông tin khách hàng - với background
            RectangleF infoBox = new RectangleF(xStart, y, boxWidth, 75);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(250, 250, 250)), infoBox);
            g.DrawRectangle(new Pen(DrawingColor.LightGray, 1), xStart, y, boxWidth, 75);
            
            y += 10;
            g.DrawString("Khách hàng:", fontBold, brush, xStart + 10, y);
            g.DrawString(data.NguoiNop, fontNormal, brush, xStart + 120, y);
            y += 25;
            g.DrawString("Địa chỉ:", fontBold, brush, xStart + 10, y);
            g.DrawString(data.DiaChi, fontNormal, brush, xStart + 120, y);
            y += 25;
            g.DrawString("Hình thức:", fontBold, brush, xStart + 10, y);
            g.DrawString(data.LyDo, fontNormal, brush, xStart + 120, y);
            y += 30;

            // Bảng chi tiết - Điều chỉnh độ rộng cột
            float col1Width = 40;   // STT
            float col2Width = 80;   // Mã SP
            float col3Width = 250;  // Tên hàng hóa
            float col4Width = 60;   // ĐVT
            float col5Width = 60;   // SL
            float col6Width = 90;   // Đơn giá
            float col7Width = boxWidth - (col1Width + col2Width + col3Width + col4Width + col5Width + col6Width); // Thành tiền
            
            float colX1 = xStart;
            float colX2 = colX1 + col1Width;
            float colX3 = colX2 + col2Width;
            float colX4 = colX3 + col3Width;
            float colX5 = colX4 + col4Width;
            float colX6 = colX5 + col5Width;
            float colX7 = colX6 + col6Width;

            // Header bảng
            RectangleF headerRect = new RectangleF(colX1, y, boxWidth, 30);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(230, 240, 255)), headerRect);
            g.DrawRectangle(new Pen(DrawingColor.Black, 2), colX1, y, boxWidth, 30);
            
            // Vẽ các đường kẻ dọc cho header
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX2, y, colX2, y + 30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX3, y, colX3, y + 30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX4, y, colX4, y + 30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX5, y, colX5, y + 30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX6, y, colX6, y + 30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX7, y, colX7, y + 30);
            
            y += 8;
            g.DrawString("STT", fontBold, brush, colX1 + 5, y);
            g.DrawString("Mã SP", fontBold, brush, colX2 + 5, y);
            g.DrawString("Tên hàng hóa", fontBold, brush, colX3 + 5, y);
            g.DrawString("ĐVT", fontBold, brush, colX4 + 5, y);
            g.DrawString("SL", fontBold, brush, colX5 + 5, y);
            g.DrawString("Đơn giá", fontBold, brush, colX6 + 5, y);
            g.DrawString("Thành tiền", fontBold, brush, colX7 + 5, y);
            y += 22;

            // Chi tiết với màu xen kẽ
            if (data.ChiTiet != null)
            {
                int stt = 1;
                foreach (var item in data.ChiTiet)
                {
                    if (stt % 2 == 0)
                    {
                        RectangleF rowRect = new RectangleF(colX1, y, boxWidth, 22);
                        g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(248, 248, 248)), rowRect);
                    }
                    
                    g.DrawRectangle(Pens.LightGray, colX1, y, boxWidth, 22);
                    
                    g.DrawLine(Pens.LightGray, colX2, y, colX2, y + 22);
                    g.DrawLine(Pens.LightGray, colX3, y, colX3, y + 22);
                    g.DrawLine(Pens.LightGray, colX4, y, colX4, y + 22);
                    g.DrawLine(Pens.LightGray, colX5, y, colX5, y + 22);
                    g.DrawLine(Pens.LightGray, colX6, y, colX6, y + 22);
                    g.DrawLine(Pens.LightGray, colX7, y, colX7, y + 22);
                    
                    g.DrawString(stt.ToString(), fontNormal, brush, colX1 + 5, y + 4);
                    g.DrawString(item.MaSP, fontNormal, brush, colX2 + 5, y + 4);
                    g.DrawString(item.TenSP, fontNormal, brush, colX3 + 5, y + 4);
                    g.DrawString(item.DVT, fontNormal, brush, colX4 + 5, y + 4);
                    g.DrawString(ChungTuHelper.FormatMoney(item.SoLuong), fontNormal, brush, colX5 + 5, y + 4);
                    g.DrawString(ChungTuHelper.FormatMoney(item.DonGia), fontNormal, brush, colX6 + 5, y + 4);
                    g.DrawString(ChungTuHelper.FormatMoney(item.ThanhTien), fontNormal, brush, colX7 + 5, y + 4);
                    y += 22;
                    stt++;
                }
            }

            // Tổng cộng
            RectangleF totalRect = new RectangleF(colX1, y, boxWidth, 25);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(230, 240, 255)), totalRect);
            g.DrawRectangle(new Pen(DrawingColor.Black, 2), colX1, y, boxWidth, 25);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX7, y, colX7, y + 25);

            g.DrawString("Tổng cộng:", fontBold, brush, colX1 + 5, y + 5);
            SolidBrush blueDarkBrush = new SolidBrush(DrawingColor.FromArgb(0, 51, 102)); // Màu xanh đậm
            g.DrawString(ChungTuHelper.FormatMoney(data.SoTien) + " VNĐ", fontBold, blueDarkBrush, colX7 + 5, y + 5);
            y += 30;

            g.DrawString($"Bằng chữ: {data.SoTienChu}", new Font("Arial", 10, FontStyle.Italic), brush, xStart, y);
            y += 10;
        }

        private void PrintPhieuBaoCo(Graphics g, ref float y, float left, float right, Font fontNormal, Font fontBold, Font fontItalic, Brush brush)
        {
            float boxWidth = right - left - 40;
            float xStart = left + 20;
            
            // Thông tin người gửi - với background
            RectangleF infoBox = new RectangleF(xStart, y, boxWidth, 125);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(250, 250, 250)), infoBox);
            g.DrawRectangle(new Pen(DrawingColor.LightGray, 1), xStart, y, boxWidth, 125);
            
            y += 10;
            g.DrawString("Người gửi tiền:", fontBold, brush, xStart + 10, y);
            g.DrawString(data.NguoiNop, fontNormal, brush, xStart + 150, y);
            y += 25;
            g.DrawString("Nội dung chuyển khoản:", fontBold, brush, xStart + 10, y);
            g.DrawString(data.LyDo, fontNormal, brush, xStart + 200, y);
            y += 25;
            g.DrawString("Tài khoản ngân hàng:", fontBold, brush, xStart + 10, y);
            g.DrawString(data.TaiKhoanNH, fontNormal, brush, xStart + 200, y);
            y += 30;

            // Số tiền - với box nổi bật
            y += 10;
            RectangleF moneyBox = new RectangleF(xStart, y, boxWidth, 65);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(230, 240, 255)), moneyBox);
            g.DrawRectangle(new Pen(DrawingColor.FromArgb(0, 51, 102), 2), xStart, y, boxWidth, 65);
            
            y += 15;
            g.DrawString("Số tiền:", new Font("Arial", 12, FontStyle.Bold), brush, xStart + 10, y);
            SolidBrush blueDarkBrush = new SolidBrush(DrawingColor.FromArgb(0, 51, 102)); // Màu xanh đậm
            g.DrawString($"{data.SoTien:N0} VNĐ", new Font("Arial", 14, FontStyle.Bold), blueDarkBrush, xStart + 120, y);
            y += 28;
            g.DrawString("Bằng chữ:", fontBold, brush, xStart + 10, y);
            g.DrawString(data.SoTienChu, new Font("Arial", 10, FontStyle.Italic), brush, xStart + 120, y);
            y += 35;

            g.DrawString($"Kèm theo: {data.KemTheo} chứng từ gốc", fontItalic, brush, xStart + 10, y);
            y += 10;
        }

        private void PrintSoNhatKyChung(Graphics g, ref float y, float left, float right, Font fontNormal, Font fontBold, Font fontItalic, Brush brush, PrintPageEventArgs e)
        {
            float boxWidth = right - left - 40;
            float xStart = left + 20;
            
            // Kỳ báo cáo
            string kyBaoCao = $"Từ ngày {data.TuNgay:dd/MM/yyyy} đến ngày {data.DenNgay:dd/MM/yyyy}";
            SizeF kySize = g.MeasureString(kyBaoCao, fontBold);
            g.DrawString(kyBaoCao, fontBold, brush, (e.PageBounds.Width - kySize.Width) / 2, y);
            y += 30;

            // Bảng chi tiết
            float col1Width = 50;   // STT
            float col2Width = 90;   // Ngày CT
            float col3Width = 100;  // Số CT
            float col4Width = 60;   // Loại CT
            float col5Width = 210;  // Nội dung
            float col6Width = 80;   // TK Nợ
            float col7Width = 80;   // TK Có
            float col8Width = boxWidth - (col1Width + col2Width + col3Width + col4Width + col5Width + col6Width + col7Width); // Số tiền
            
            float colX1 = xStart;
            float colX2 = colX1 + col1Width;
            float colX3 = colX2 + col2Width;
            float colX4 = colX3 + col3Width;
            float colX5 = colX4 + col4Width;
            float colX6 = colX5 + col5Width;
            float colX7 = colX6 + col6Width;
            float colX8 = colX7 + col7Width;

            // Header bảng với background xanh nhạt
            RectangleF headerRect = new RectangleF(colX1, y, boxWidth, 35);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(230, 240, 255)), headerRect);
            g.DrawRectangle(new Pen(DrawingColor.Black, 2), colX1, y, boxWidth, 35);
            
            // Vẽ các đường kẻ dọc cho header
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX2, y, colX2, y + 35);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX3, y, colX3, y + 35);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX4, y, colX4, y + 35);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX5, y, colX5, y + 35);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX6, y, colX6, y + 35);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX7, y, colX7, y + 35);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX8, y, colX8, y + 35);
            
            y += 10;
            g.DrawString("STT", fontBold, brush, colX1 + 5, y);
            g.DrawString("Ngày CT", fontBold, brush, colX2 + 5, y);
            g.DrawString("Số CT", fontBold, brush, colX3 + 5, y);
            g.DrawString("Loại", fontBold, brush, colX4 + 5, y);
            g.DrawString("Nội dung", fontBold, brush, colX5 + 5, y);
            g.DrawString("TK Nợ", fontBold, brush, colX6 + 5, y);
            g.DrawString("TK Có", fontBold, brush, colX7 + 5, y);
            g.DrawString("Số tiền", fontBold, brush, colX8 + 5, y);
            y += 25;

            // Chi tiết với màu xen kẽ
            if (data.ChiTietSoNhatKy != null)
            {
                int stt = 1;
                foreach (var item in data.ChiTietSoNhatKy)
                {
                    // Kiểm tra nếu hết trang
                    if (y > e.PageBounds.Height - 150)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    // Màu nền xen kẽ
                    if (stt % 2 == 0)
                    {
                        RectangleF rowRect = new RectangleF(colX1, y, boxWidth, 25);
                        g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(248, 248, 248)), rowRect);
                    }
                    
                    g.DrawRectangle(Pens.LightGray, colX1, y, boxWidth, 25);
                    
                    // Vẽ các đường kẻ dọc cho từng dòng
                    g.DrawLine(Pens.LightGray, colX2, y, colX2, y + 25);
                    g.DrawLine(Pens.LightGray, colX3, y, colX3, y + 25);
                    g.DrawLine(Pens.LightGray, colX4, y, colX4, y + 25);
                    g.DrawLine(Pens.LightGray, colX5, y, colX5, y + 25);
                    g.DrawLine(Pens.LightGray, colX6, y, colX6, y + 25);
                    g.DrawLine(Pens.LightGray, colX7, y, colX7, y + 25);
                    g.DrawLine(Pens.LightGray, colX8, y, colX8, y + 25);
                    
                    // Truncate nội dung nếu quá dài
                    string noiDung = item.NoiDung;
                    if (noiDung.Length > 35)
                        noiDung = noiDung.Substring(0, 32) + "...";
                    
                    g.DrawString(stt.ToString(), new Font("Arial", 9), brush, colX1 + 5, y + 6);
                    g.DrawString(item.NgayChungTu.ToString("dd/MM/yyyy"), new Font("Arial", 9), brush, colX2 + 5, y + 6);
                    g.DrawString(item.SoChungTu, new Font("Arial", 9), brush, colX3 + 5, y + 6);
                    g.DrawString(item.LoaiChungTu, new Font("Arial", 9), brush, colX4 + 5, y + 6);
                    g.DrawString(noiDung, new Font("Arial", 9), brush, colX5 + 5, y + 6);
                    g.DrawString(item.TKNo, new Font("Arial", 9), brush, colX6 + 5, y + 6);
                    g.DrawString(item.TKCo, new Font("Arial", 9), brush, colX7 + 5, y + 6);
                    g.DrawString(ChungTuHelper.FormatMoney(item.SoTien), new Font("Arial", 9), brush, colX8 + 5, y + 6);
                    y += 25;
                    stt++;
                }
            }

            // Tổng cộng với background vàng nhạt
            RectangleF totalRect = new RectangleF(colX1, y, boxWidth, 30);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(230, 240, 255)), totalRect);
            g.DrawRectangle(new Pen(DrawingColor.Black, 2), colX1, y, boxWidth, 30);

            // Vẽ đường kẻ dọc cho dòng tổng cộng
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX8, y, colX8, y + 30);

            g.DrawString($"Tổng cộng: {data.SoButToan} bút toán", fontBold, brush, colX1 + 5, y + 8);
            g.DrawString(ChungTuHelper.FormatMoney(data.SoTien) + " VNĐ", fontBold, new SolidBrush(DrawingColor.FromArgb(0, 51, 102)), colX8 + 5, y + 8);
            y += 40;

            // Chữ ký
            y += 20;
            float col1 = left + 50;
            float col2 = left + 280;
            float col3 = left + 510;

            g.DrawString("Người lập biểu", fontBold, brush, col1, y);
            g.DrawString("Kế toán trưởng", fontBold, brush, col2, y);
            g.DrawString("Giám đốc", fontBold, brush, col3, y);
            y += 15;
            g.DrawString("(Ký, họ tên)", fontItalic, brush, col1, y);
            g.DrawString("(Ký, họ tên)", fontItalic, brush, col2, y);
            g.DrawString("(Ký, họ tên)", fontItalic, brush, col3, y);
        }

        private void PrintSoQuyTienMat(Graphics g, ref float y, float left, float right, Font fontNormal, Font fontBold, Font fontItalic, Brush brush, PrintPageEventArgs e)
        {
            float boxWidth = right - left - 40;
            float xStart = left + 20;
            
            // Kỳ báo cáo và số dư đầu kỳ
            string kyBaoCao = $"Từ ngày {data.TuNgay:dd/MM/yyyy} đến ngày {data.DenNgay:dd/MM/yyyy}";
            SizeF kySize = g.MeasureString(kyBaoCao, fontBold);
            g.DrawString(kyBaoCao, fontBold, brush, (e.PageBounds.Width - kySize.Width) / 2, y);
            y += 25;
            
            g.DrawString($"Số dư đầu kỳ: {data.SoDuDauKy:N0} VNĐ", fontBold, brush, xStart, y);
            y += 30;

            // Bảng chi tiết
            float col1W = 50, col2W = 90, col3W = 100, col4W = 180, col5W = 100, col6W = 100, col7W = boxWidth - (col1W+col2W+col3W+col4W+col5W+col6W);
            float[] colX = {xStart, xStart+col1W, xStart+col1W+col2W, xStart+col1W+col2W+col3W, xStart+col1W+col2W+col3W+col4W, xStart+col1W+col2W+col3W+col4W+col5W, xStart+col1W+col2W+col3W+col4W+col5W+col6W};

            // Header
            RectangleF headerRect = new RectangleF(colX[0], y, boxWidth, 30);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(230, 240, 255)), headerRect);
            g.DrawRectangle(new Pen(DrawingColor.Black, 2), colX[0], y, boxWidth, 30);
            for(int i=1; i<7; i++) g.DrawLine(new Pen(DrawingColor.Black, 1), colX[i], y, colX[i], y+30);
            
            y += 8;
            g.DrawString("STT", fontBold, brush, colX[0]+5, y);
            g.DrawString("Ngày", fontBold, brush, colX[1]+5, y);
            g.DrawString("Số CT", fontBold, brush, colX[2]+5, y);
            g.DrawString("Nội dung", fontBold, brush, colX[3]+5, y);
            g.DrawString("Thu", fontBold, brush, colX[4]+5, y);
            g.DrawString("Chi", fontBold, brush, colX[5]+5, y);
            g.DrawString("Số dư", fontBold, brush, colX[6]+5, y);
            y += 22;

            // Chi tiết
            if (data.ChiTietSoQuy != null)
            {
                int stt = 1;
                foreach (var item in data.ChiTietSoQuy)
                {
                    if (y > e.PageBounds.Height - 150) { e.HasMorePages = true; return; }
                    
                    if (stt % 2 == 0) g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(248, 248, 248)), new RectangleF(colX[0], y, boxWidth, 22));
                    g.DrawRectangle(Pens.LightGray, colX[0], y, boxWidth, 22);
                    for(int i=1; i<7; i++) g.DrawLine(Pens.LightGray, colX[i], y, colX[i], y+22);
                    
                    string noiDung = item.NoiDung.Length > 28 ? item.NoiDung.Substring(0, 25)+"..." : item.NoiDung;
                    g.DrawString(stt.ToString(), new Font("Arial", 9), brush, colX[0]+5, y+4);
                    g.DrawString(item.NgayChungTu.ToString("dd/MM/yyyy"), new Font("Arial", 9), brush, colX[1]+5, y+4);
                    g.DrawString(item.SoChungTu, new Font("Arial", 9), brush, colX[2]+5, y+4);
                    g.DrawString(noiDung, new Font("Arial", 9), brush, colX[3]+5, y+4);
                    g.DrawString(ChungTuHelper.FormatMoney(item.ThuTien), new Font("Arial", 9), brush, colX[4]+5, y+4);
                    g.DrawString(ChungTuHelper.FormatMoney(item.ChiTien), new Font("Arial", 9), brush, colX[5]+5, y+4);
                    g.DrawString(ChungTuHelper.FormatMoney(item.SoDu), new Font("Arial", 9, FontStyle.Bold), brush, colX[6]+5, y+4);
                    y += 22;
                    stt++;
                }
            }

            // Tổng cộng
            RectangleF totalRect = new RectangleF(colX[0], y, boxWidth, 30);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(230, 240, 255)), totalRect);
            g.DrawRectangle(new Pen(DrawingColor.Black, 2), colX[0], y, boxWidth, 30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX[4], y, colX[4], y+30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX[5], y, colX[5], y+30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX[6], y, colX[6], y+30);

            g.DrawString("Tổng cộng:", fontBold, brush, colX[0]+5, y+8);
            g.DrawString(ChungTuHelper.FormatMoney(data.TongThu), fontBold, brush, colX[4]+5, y+8);
            g.DrawString(ChungTuHelper.FormatMoney(data.TongChi), fontBold, brush, colX[5]+5, y+8);
            g.DrawString(ChungTuHelper.FormatMoney(data.SoDuCuoiKy) + " VNĐ", fontBold, new SolidBrush(DrawingColor.FromArgb(0, 51, 102)), colX[6]+5, y+8);
            y += 40;

            // Chữ ký
            y += 20;
            float col1 = left + 50, col2 = left + 280, col3 = left + 510;
            g.DrawString("Người lập biểu", fontBold, brush, col1, y);
            g.DrawString("Kế toán trưởng", fontBold, brush, col2, y);
            g.DrawString("Giám đốc", fontBold, brush, col3, y);
            y += 15;
            g.DrawString("(Ký, họ tên)", fontItalic, brush, col1, y);
            g.DrawString("(Ký, họ tên)", fontItalic, brush, col2, y);
            g.DrawString("(Ký, họ tên)", fontItalic, brush, col3, y);
        }

        private void PrintSoTienGuiNganHang(Graphics g, ref float y, float left, float right, Font fontNormal, Font fontBold, Font fontItalic, Brush brush, PrintPageEventArgs e)
        {
            // Tương tự PrintSoQuyTienMat
            PrintSoQuyTienMat(g, ref y, left, right, fontNormal, fontBold, fontItalic, brush, e);
        }

        private void PrintSoCai(Graphics g, ref float y, float left, float right, Font fontNormal, Font fontBold, Font fontItalic, Brush brush, PrintPageEventArgs e)
        {
            float boxWidth = right - left - 40;
            float xStart = left + 20;
            
            // Kỳ báo cáo và tài khoản
            string kyBaoCao = $"Từ ngày {data.TuNgay:dd/MM/yyyy} đến ngày {data.DenNgay:dd/MM/yyyy}";
            SizeF kySize = g.MeasureString(kyBaoCao, fontBold);
            g.DrawString(kyBaoCao, fontBold, brush, (e.PageBounds.Width - kySize.Width) / 2, y);
            y += 25;
            
            g.DrawString($"Tài khoản: {data.TenTaiKhoan}", fontBold, brush, xStart, y);
            y += 20;
            g.DrawString($"Dư đầu kỳ: {data.SoDuDauKy:N0} VNĐ ({data.TinhChatDuDauKy})", fontNormal, brush, xStart, y);
            y += 30;

            // Bảng chi tiết
            float col1W = 40, col2W = 80, col3W = 90, col4W = 180, col5W = 70, col6W = 100, col7W = 100, col8W = boxWidth-(col1W+col2W+col3W+col4W+col5W+col6W+col7W);
            float[] colX = {xStart, xStart+col1W, xStart+col1W+col2W, xStart+col1W+col2W+col3W, xStart+col1W+col2W+col3W+col4W, xStart+col1W+col2W+col3W+col4W+col5W, xStart+col1W+col2W+col3W+col4W+col5W+col6W, xStart+col1W+col2W+col3W+col4W+col5W+col6W+col7W};

            // Header
            RectangleF headerRect = new RectangleF(colX[0], y, boxWidth, 30);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(230, 240, 255)), headerRect);
            g.DrawRectangle(new Pen(DrawingColor.Black, 2), colX[0], y, boxWidth, 30);
            for(int i=1; i<8; i++) g.DrawLine(new Pen(DrawingColor.Black, 1), colX[i], y, colX[i], y+30);
            
            y += 8;
            g.DrawString("STT", fontBold, brush, colX[0]+5, y);
            g.DrawString("Ngày", fontBold, brush, colX[1]+5, y);
            g.DrawString("Số CT", fontBold, brush, colX[2]+5, y);
            g.DrawString("Diễn giải", fontBold, brush, colX[3]+5, y);
            g.DrawString("TK ĐƯ", fontBold, brush, colX[4]+5, y);
            g.DrawString("PS Nợ", fontBold, brush, colX[5]+5, y);
            g.DrawString("PS Có", fontBold, brush, colX[6]+5, y);
            g.DrawString("Dư cuối", fontBold, brush, colX[7]+5, y);
            y += 22;

            // Chi tiết
            if (data.ChiTietSoCai != null)
            {
                int stt = 1;
                foreach (var item in data.ChiTietSoCai)
                {
                    if (y > e.PageBounds.Height - 150) { e.HasMorePages = true; return; }
                    
                    if (stt % 2 == 0) g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(248, 248, 248)), new RectangleF(colX[0], y, boxWidth, 22));
                    g.DrawRectangle(Pens.LightGray, colX[0], y, boxWidth, 22);
                    for(int i=1; i<8; i++) g.DrawLine(Pens.LightGray, colX[i], y, colX[i], y+22);
                    
                    string dienGiai = item.DienGiai.Length > 28 ? item.DienGiai.Substring(0, 25)+"..." : item.DienGiai;
                    g.DrawString(stt.ToString(), new Font("Arial", 9), brush, colX[0]+3, y+4);
                    g.DrawString(item.NgayCT.ToString("dd/MM/yyyy"), new Font("Arial", 9), brush, colX[1]+3, y+4);
                    g.DrawString(item.SoCT, new Font("Arial", 9), brush, colX[2]+3, y+4);
                    g.DrawString(dienGiai, new Font("Arial", 9), brush, colX[3]+3, y+4);
                    g.DrawString(item.TKDoiUng, new Font("Arial", 9), brush, colX[4]+3, y+4);
                    g.DrawString(ChungTuHelper.FormatMoney(item.PhatSinhNo), new Font("Arial", 9), brush, colX[5]+3, y+4);
                    g.DrawString(ChungTuHelper.FormatMoney(item.PhatSinhCo), new Font("Arial", 9), brush, colX[6]+3, y+4);
                    g.DrawString(ChungTuHelper.FormatMoney(item.DuCuoi), new Font("Arial", 9, FontStyle.Bold), brush, colX[7]+3, y+4);
                    y += 22;
                    stt++;
                }
            }

            // Tổng cộng
            RectangleF totalRect = new RectangleF(colX[0], y, boxWidth, 30);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(230, 240, 255)), totalRect);
            g.DrawRectangle(new Pen(DrawingColor.Black, 2), colX[0], y, boxWidth, 30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX[5], y, colX[5], y+30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX[6], y, colX[6], y+30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX[7], y, colX[7], y+30);

            g.DrawString("Tổng cộng:", fontBold, brush, colX[0]+5, y+8);
            g.DrawString(ChungTuHelper.FormatMoney(data.TongPSNo), fontBold, brush, colX[5]+5, y+8);
            g.DrawString(ChungTuHelper.FormatMoney(data.TongPSCo), fontBold, brush, colX[6]+5, y+8);
            g.DrawString($"{ChungTuHelper.FormatMoney(data.SoDuCuoiKy)} ({data.TinhChatDuCuoiKy})", fontBold, new SolidBrush(DrawingColor.FromArgb(0, 51, 102)), colX[7]+5, y+8);
            y += 40;

            // Chữ ký
            y += 20;
            float col1 = left + 50, col2 = left + 280, col3 = left + 510;
            g.DrawString("Người lập biểu", fontBold, brush, col1, y);
            g.DrawString("Kế toán trưởng", fontBold, brush, col2, y);
            g.DrawString("Giám đốc", fontBold, brush, col3, y);
            y += 15;
            g.DrawString("(Ký, họ tên)", fontItalic, brush, col1, y);
            g.DrawString("(Ký, họ tên)", fontItalic, brush, col2, y);
            g.DrawString("(Ký, họ tên)", fontItalic, brush, col3, y);
        }

        private void PrintBaoCaoDoanhThu(Graphics g, ref float y, float left, float right, Font fontNormal, Font fontBold, Font fontItalic, Brush brush, PrintPageEventArgs e)
        {
            float boxWidth = right - left - 40;
            float xStart = left + 20;
            
            string kyBaoCao = $"Từ ngày {data.TuNgay:dd/MM/yyyy} đến ngày {data.DenNgay:dd/MM/yyyy}";
            SizeF kySize = g.MeasureString(kyBaoCao, fontBold);
            g.DrawString(kyBaoCao, fontBold, brush, (e.PageBounds.Width - kySize.Width) / 2, y);
            y += 30;

            // Bảng chi tiết
            float col1W = 40, col2W = 90, col3W = 100, col4W = 280, col5W = boxWidth-(col1W+col2W+col3W+col4W);
            float[] colX = {xStart, xStart+col1W, xStart+col1W+col2W, xStart+col1W+col2W+col3W, xStart+col1W+col2W+col3W+col4W};

            // Header
            RectangleF headerRect = new RectangleF(colX[0], y, boxWidth, 30);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(230, 240, 255)), headerRect);
            g.DrawRectangle(new Pen(DrawingColor.Black, 2), colX[0], y, boxWidth, 30);
            for(int i=1; i<5; i++) g.DrawLine(new Pen(DrawingColor.Black, 1), colX[i], y, colX[i], y+30);
            
            y += 8;
            g.DrawString("STT", fontBold, brush, colX[0]+5, y);
            g.DrawString("Ngày", fontBold, brush, colX[1]+5, y);
            g.DrawString("Số CT", fontBold, brush, colX[2]+5, y);
            g.DrawString("Nội dung", fontBold, brush, colX[3]+5, y);
            g.DrawString("Doanh thu", fontBold, brush, colX[4]+5, y);
            y += 22;

            // Chi tiết
            if (data.ChiTietBaoCao != null)
            {
                int stt = 1;
                foreach (var item in data.ChiTietBaoCao)
                {
                    if (y > e.PageBounds.Height - 150) { e.HasMorePages = true; return; }
                    
                    if (stt % 2 == 0) g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(248, 248, 248)), new RectangleF(colX[0], y, boxWidth, 22));
                    g.DrawRectangle(Pens.LightGray, colX[0], y, boxWidth, 22);
                    for(int i=1; i<5; i++) g.DrawLine(Pens.LightGray, colX[i], y, colX[i], y+22);
                    
                    string noiDung = item.NoiDung.Length > 42 ? item.NoiDung.Substring(0, 39)+"..." : item.NoiDung;
                    g.DrawString(stt.ToString(), new Font("Arial", 9), brush, colX[0]+5, y+4);
                    g.DrawString(item.NgayChungTu.ToString("dd/MM/yyyy"), new Font("Arial", 9), brush, colX[1]+5, y+4);
                    g.DrawString(item.SoChungTu, new Font("Arial", 9), brush, colX[2]+5, y+4);
                    g.DrawString(noiDung, new Font("Arial", 9), brush, colX[3]+5, y+4);
                    g.DrawString(ChungTuHelper.FormatMoney(item.SoTien), new Font("Arial", 9), brush, colX[4]+5, y+4);
                    y += 22;
                    stt++;
                }
            }

            // Tổng cộng
            RectangleF totalRect = new RectangleF(colX[0], y, boxWidth, 30);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(230, 240, 255)), totalRect);
            g.DrawRectangle(new Pen(DrawingColor.Black, 2), colX[0], y, boxWidth, 30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX[4], y, colX[4], y+30);

            g.DrawString($"Tổng cộng: {data.SoButToan} bút toán", fontBold, brush, colX[0]+5, y+8);
            g.DrawString(ChungTuHelper.FormatMoney(data.SoTien) + " VNĐ", fontBold, new SolidBrush(DrawingColor.FromArgb(0, 51, 102)), colX[4]+5, y+8);
            y += 40;

            // Chữ ký
            y += 20;
            float col1 = left + 50, col2 = left + 280, col3 = left + 510;
            g.DrawString("Người lập biểu", fontBold, brush, col1, y);
            g.DrawString("Kế toán trưởng", fontBold, brush, col2, y);
            g.DrawString("Giám đốc", fontBold, brush, col3, y);
            y += 15;
            g.DrawString("(Ký, họ tên)", fontItalic, brush, col1, y);
            g.DrawString("(Ký, họ tên)", fontItalic, brush, col2, y);
            g.DrawString("(Ký, họ tên)", fontItalic, brush, col3, y);
        }

        private void PrintBaoCaoChiPhi(Graphics g, ref float y, float left, float right, Font fontNormal, Font fontBold, Font fontItalic, Brush brush, PrintPageEventArgs e)
        {
            // Tương tự PrintBaoCaoDoanhThu nhưng thêm cột loại chi phí
            float boxWidth = right - left - 40;
            float xStart = left + 20;
            
            string kyBaoCao = $"Từ ngày {data.TuNgay:dd/MM/yyyy} đến ngày {data.DenNgay:dd/MM/yyyy}";
            SizeF kySize = g.MeasureString(kyBaoCao, fontBold);
            g.DrawString(kyBaoCao, fontBold, brush, (e.PageBounds.Width - kySize.Width) / 2, y);
            y += 30;

            // Bảng chi tiết
            float col1W = 40, col2W = 80, col3W = 90, col4W = 200, col5W = 110, col6W = boxWidth-(col1W+col2W+col3W+col4W+col5W);
            float[] colX = {xStart, xStart+col1W, xStart+col1W+col2W, xStart+col1W+col2W+col3W, xStart+col1W+col2W+col3W+col4W, xStart+col1W+col2W+col3W+col4W+col5W};

            // Header
            RectangleF headerRect = new RectangleF(colX[0], y, boxWidth, 30);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(230, 240, 255)), headerRect);
            g.DrawRectangle(new Pen(DrawingColor.Black, 2), colX[0], y, boxWidth, 30);
            for(int i=1; i<6; i++) g.DrawLine(new Pen(DrawingColor.Black, 1), colX[i], y, colX[i], y+30);
            
            y += 8;
            g.DrawString("STT", fontBold, brush, colX[0]+5, y);
            g.DrawString("Ngày", fontBold, brush, colX[1]+5, y);
            g.DrawString("Số CT", fontBold, brush, colX[2]+5, y);
            g.DrawString("Nội dung", fontBold, brush, colX[3]+5, y);
            g.DrawString("Loại chi phí", fontBold, brush, colX[4]+5, y);
            g.DrawString("Chi phí", fontBold, brush, colX[5]+5, y);
            y += 22;

            // Chi tiết
            if (data.ChiTietBaoCao != null)
            {
                int stt = 1;
                foreach (var item in data.ChiTietBaoCao)
                {
                    if (y > e.PageBounds.Height - 150) { e.HasMorePages = true; return; }
                    
                    if (stt % 2 == 0) g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(248, 248, 248)), new RectangleF(colX[0], y, boxWidth, 22));
                    g.DrawRectangle(Pens.LightGray, colX[0], y, boxWidth, 22);
                    for(int i=1; i<6; i++) g.DrawLine(Pens.LightGray, colX[i], y, colX[i], y+22);
                    
                    string noiDung = item.NoiDung.Length > 30 ? item.NoiDung.Substring(0, 27)+"..." : item.NoiDung;
                    string loaiCP = item.LoaiChiPhi.Length > 16 ? item.LoaiChiPhi.Substring(0, 13)+"..." : item.LoaiChiPhi;
                    g.DrawString(stt.ToString(), new Font("Arial", 9), brush, colX[0]+5, y+4);
                    g.DrawString(item.NgayChungTu.ToString("dd/MM/yyyy"), new Font("Arial", 9), brush, colX[1]+5, y+4);
                    g.DrawString(item.SoChungTu, new Font("Arial", 9), brush, colX[2]+5, y+4);
                    g.DrawString(noiDung, new Font("Arial", 9), brush, colX[3]+5, y+4);
                    g.DrawString(loaiCP, new Font("Arial", 9), brush, colX[4]+5, y+4);
                    g.DrawString(ChungTuHelper.FormatMoney(item.SoTien), new Font("Arial", 9), brush, colX[5]+5, y+4);
                    y += 22;
                    stt++;
                }
            }

            // Tổng cộng
            RectangleF totalRect = new RectangleF(colX[0], y, boxWidth, 30);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(230, 240, 255)), totalRect);
            g.DrawRectangle(new Pen(DrawingColor.Black, 2), colX[0], y, boxWidth, 30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX[5], y, colX[5], y+30);

            g.DrawString($"Tổng cộng: {data.SoButToan} bút toán", fontBold, brush, colX[0]+5, y+8);
            g.DrawString(ChungTuHelper.FormatMoney(data.SoTien) + " VNĐ", fontBold, new SolidBrush(DrawingColor.FromArgb(0, 51, 102)), colX[5]+5, y+8);
            y += 40;

            // Chữ ký
            y += 20;
            float col1 = left + 50, col2 = left + 280, col3 = left + 510;
            g.DrawString("Người lập biểu", fontBold, brush, col1, y);
            g.DrawString("Kế toán trưởng", fontBold, brush, col2, y);
            g.DrawString("Giám đốc", fontBold, brush, col3, y);
            y += 15;
            g.DrawString("(Ký, họ tên)", fontItalic, brush, col1, y);
            g.DrawString("(Ký, họ tên)", fontItalic, brush, col2, y);
            g.DrawString("(Ký, họ tên)", fontItalic, brush, col3, y);
        }

        private void PrintQuanLyChungTu(Graphics g, ref float y, float left, float right, Font fontNormal, Font fontBold, Font fontItalic, Brush brush, PrintPageEventArgs e)
        {
            float boxWidth = right - left - 40;
            float xStart = left + 20;
            
            string kyBaoCao = $"Từ ngày {data.TuNgay:dd/MM/yyyy} đến ngày {data.DenNgay:dd/MM/yyyy}";
            SizeF kySize = g.MeasureString(kyBaoCao, fontBold);
            g.DrawString(kyBaoCao, fontBold, brush, (e.PageBounds.Width - kySize.Width) / 2, y);
            y += 30;

            // Bảng chi tiết
            float col1W = 40, col2W = 90, col3W = 100, col4W = 70, col5W = 130, col6W = 220, col7W = boxWidth-(col1W+col2W+col3W+col4W+col5W+col6W);
            float[] colX = {xStart, xStart+col1W, xStart+col1W+col2W, xStart+col1W+col2W+col3W, xStart+col1W+col2W+col3W+col4W, xStart+col1W+col2W+col3W+col4W+col5W, xStart+col1W+col2W+col3W+col4W+col5W+col6W};

            // Header
            RectangleF headerRect = new RectangleF(colX[0], y, boxWidth, 30);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(230, 240, 255)), headerRect);
            g.DrawRectangle(new Pen(DrawingColor.Black, 2), colX[0], y, boxWidth, 30);
            for(int i=1; i<7; i++) g.DrawLine(new Pen(DrawingColor.Black, 1), colX[i], y, colX[i], y+30);
            
            y += 8;
            g.DrawString("STT", fontBold, brush, colX[0]+5, y);
            g.DrawString("Ngày CT", fontBold, brush, colX[1]+5, y);
            g.DrawString("Số CT", fontBold, brush, colX[2]+5, y);
            g.DrawString("Loại", fontBold, brush, colX[3]+5, y);
            g.DrawString("Loại chứng từ", fontBold, brush, colX[4]+5, y);
            g.DrawString("Diễn giải", fontBold, brush, colX[5]+5, y);
            g.DrawString("Tổng tiền", fontBold, brush, colX[6]+5, y);
            y += 22;

            // Chi tiết
            if (data.ChiTietChungTu != null)
            {
                int stt = 1;
                foreach (var item in data.ChiTietChungTu)
                {
                    if (y > e.PageBounds.Height - 150) { e.HasMorePages = true; return; }
                    
                    if (stt % 2 == 0) g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(248, 248, 248)), new RectangleF(colX[0], y, boxWidth, 22));
                    g.DrawRectangle(Pens.LightGray, colX[0], y, boxWidth, 22);
                    for(int i=1; i<7; i++) g.DrawLine(Pens.LightGray, colX[i], y, colX[i], y+22);
                    
                    string dienGiai = item.DienGiai.Length > 32 ? item.DienGiai.Substring(0, 29)+"..." : item.DienGiai;
                    string loaiCT = item.LoaiChungTu.Length > 18 ? item.LoaiChungTu.Substring(0, 15)+"..." : item.LoaiChungTu;
                    g.DrawString(stt.ToString(), new Font("Arial", 9), brush, colX[0]+5, y+4);
                    g.DrawString(item.NgayChungTu.ToString("dd/MM/yyyy"), new Font("Arial", 9), brush, colX[1]+5, y+4);
                    g.DrawString(item.SoChungTu, new Font("Arial", 9), brush, colX[2]+5, y+4);
                    g.DrawString(item.MaLoaiCT, new Font("Arial", 9), brush, colX[3]+5, y+4);
                    g.DrawString(loaiCT, new Font("Arial", 9), brush, colX[4]+5, y+4);
                    g.DrawString(dienGiai, new Font("Arial", 9), brush, colX[5]+5, y+4);
                    g.DrawString(ChungTuHelper.FormatMoney(item.TongTien), new Font("Arial", 9), brush, colX[6]+5, y+4);
                    y += 22;
                    stt++;
                }
            }

            // Tổng cộng
            RectangleF totalRect = new RectangleF(colX[0], y, boxWidth, 30);
            g.FillRectangle(new SolidBrush(DrawingColor.FromArgb(230, 240, 255)), totalRect);
            g.DrawRectangle(new Pen(DrawingColor.Black, 2), colX[0], y, boxWidth, 30);
            g.DrawLine(new Pen(DrawingColor.Black, 1), colX[6], y, colX[6], y+30);

            g.DrawString($"Tổng số: {data.SoButToan} chứng từ", fontBold, brush, colX[0]+5, y+8);
            g.DrawString(ChungTuHelper.FormatMoney(data.SoTien) + " VNĐ", fontBold, new SolidBrush(DrawingColor.FromArgb(0, 51, 102)), colX[6]+5, y+8);
            y += 40;

            // Chữ ký
            y += 20;
            float col1 = left + 50, col2 = left + 280, col3 = left + 510;
            g.DrawString("Người lập biểu", fontBold, brush, col1, y);
            g.DrawString("Kế toán trưởng", fontBold, brush, col2, y);
            g.DrawString("Giám đốc", fontBold, brush, col3, y);
            y += 15;
            g.DrawString("(Ký, họ tên)", fontItalic, brush, col1, y);
            g.DrawString("(Ký, họ tên)", fontItalic, brush, col2, y);
            g.DrawString("(Ký, họ tên)", fontItalic, brush, col3, y);
        }

        private void PrintChuKy(Graphics g, float y, float left, float right, Font fontNormal, Font fontBold, Font fontItalic, Brush brush)
        {
            float col1 = left;
            float col2 = left + 200;
            float col3 = left + 400;

            g.DrawString("Người lập phiếu", fontBold, brush, col1, y);
            g.DrawString("Kế toán trưởng", fontBold, brush, col2, y);
            g.DrawString("Giám đốc", fontBold, brush, col3, y);
            y += 15;
            g.DrawString("(Ký, họ tên)", fontItalic, brush, col1, y);
            g.DrawString("(Ký, họ tên)", fontItalic, brush, col2, y);
            g.DrawString("(Ký, họ tên)", fontItalic, brush, col3, y);
        }

        public static string DocTienBangChu(decimal soTien)
        {
            string[] mangSo = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
            string[] mangDonVi = { "", "nghìn", "triệu", "tỷ", "nghìn tỷ", "triệu tỷ", "tỷ tỷ" };
            
            // Luôn lấy giá trị tuyệt đối (số dương)
            soTien = Math.Abs(soTien);
            
            if (soTien == 0) return "Không đồng";
            
            // Giới hạn số tiền tối đa để tránh lỗi
            if (soTien >= 1000000000000000m) // 1 triệu tỷ
            {
                return "Số tiền quá lớn";
            }
            
            string ketQua = "";
            int donVi = 0;
            long soNguyen = (long)soTien;
            
            while (soNguyen > 0)
            {
                int so3Chu = (int)(soNguyen % 1000);
                if (so3Chu > 0)
                {
                    string chuoi = DocSo3ChuSo(so3Chu, mangSo);
                    // Kiểm tra donVi không vượt quá mảng
                    if (donVi < mangDonVi.Length)
                    {
                        ketQua = chuoi + " " + mangDonVi[donVi] + " " + ketQua;
                    }
                    else
                    {
                        return "Số tiền quá lớn";
                    }
                }
                soNguyen /= 1000;
                donVi++;
            }
            
            return ketQua.Trim() + " đồng";
        }

        private static string DocSo3ChuSo(int so, string[] mangSo)
        {
            int tram = so / 100;
            int chuc = (so % 100) / 10;
            int donVi = so % 10;
            
            string ketQua = "";
            
            if (tram > 0)
            {
                ketQua = mangSo[tram] + " trăm";
                if (chuc == 0 && donVi > 0)
                    ketQua += " lẻ";
            }
            
            if (chuc > 1)
            {
                ketQua += " " + mangSo[chuc] + " mươi";
                if (donVi == 1)
                    ketQua += " mốt";
                else if (donVi > 0)
                    ketQua += " " + mangSo[donVi];
            }
            else if (chuc == 1)
            {
                ketQua += " mười";
                if (donVi > 0)
                    ketQua += " " + mangSo[donVi];
            }
            else if (donVi > 0)
            {
                ketQua += " " + mangSo[donVi];
            }
            
            return ketQua.Trim();
        }
    }

    /// <summary>
    /// Class chứa dữ liệu phiếu
    /// </summary>
    public class PhieuData
    {
        public string MaPhieu { get; set; }
        public DateTime NgayLap { get; set; }
        public string NguoiNop { get; set; }
        public string NguoiNhan { get; set; }
        public string NguoiGiao { get; set; }
        public string DiaChi { get; set; }
        public string LyDo { get; set; }
        public decimal SoTien { get; set; }
        public string SoTienChu { get; set; }
        public string KemTheo { get; set; }
        public string TKNo { get; set; }
        public string TKCo { get; set; }
        public string TenKho { get; set; }
        public string TaiKhoanNH { get; set; }
        public PhieuChiTietItem[] ChiTiet { get; set; }
        
        // Cho Sổ Nhật Ký Chung
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
        public int SoButToan { get; set; }
        public SoNhatKyChiTiet[] ChiTietSoNhatKy { get; set; }
        
        // Cho Sổ Quỹ Tiền Mặt / Sổ Tiền Gửi Ngân Hàng
        public decimal SoDuDauKy { get; set; }
        public decimal SoDuCuoiKy { get; set; }
        public decimal TongThu { get; set; }
        public decimal TongChi { get; set; }
        public SoQuyChiTiet[] ChiTietSoQuy { get; set; }
        
        // Cho Sổ Cái (Mẫu S03b-DN)
        public string MaTaiKhoan { get; set; } // Mã tài khoản
        public string TenTaiKhoan { get; set; } // Tên tài khoản
        public decimal SoDuDauNam { get; set; } // Số dư đầu năm
        public string TinhChatDuDauNam { get; set; } // (Dư Nợ) hoặc (Dư Có)
        public string TinhChatDuDauKy { get; set; }
        public string TinhChatDuCuoiKy { get; set; }
        public decimal TongPSNo { get; set; }
        public decimal TongPSCo { get; set; }
        public SoCaiChiTiet[] ChiTietSoCai { get; set; }
        
        // Cho Báo Cáo Doanh Thu / Chi Phí / Chứng Từ
        public BaoCaoChiTiet[] ChiTietBaoCao { get; set; }
        public ChungTuChiTiet[] ChiTietChungTu { get; set; }
        
        // Cho Hóa đơn trả lại / Phiếu trả hàng (có VAT)
        public decimal TongThanhTien { get; set; } // Tổng thành tiền (trước VAT)
        public decimal TongThue { get; set; } // Tổng thuế VAT
        public decimal ThueSuat { get; set; } // Thuế suất chung (%)
    }

    public class PhieuChiTietItem
    {
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public string DVT { get; set; }
        public decimal SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }
        public decimal ThueSuat { get; set; } // Thuế suất (%)
        public decimal TongTien { get; set; } // Tổng tiền (bao gồm VAT)
    }

    public class SoNhatKyChiTiet
    {
        public DateTime NgayChungTu { get; set; }
        public string SoChungTu { get; set; }
        public string LoaiChungTu { get; set; }
        public string NoiDung { get; set; }
        public string TKNo { get; set; }
        public string TKCo { get; set; }
        public decimal SoTien { get; set; }
        public decimal SoTienNo { get; set; } // Số phát sinh Nợ
        public decimal SoTienCo { get; set; } // Số phát sinh Có
    }

    public class SoQuyChiTiet
    {
        public DateTime NgayChungTu { get; set; }
        public string SoChungTu { get; set; }
        public string NoiDung { get; set; }
        public decimal ThuTien { get; set; }
        public decimal ChiTien { get; set; }
        public decimal SoDu { get; set; }
    }

    public class SoCaiChiTiet
    {
        public DateTime NgayCT { get; set; }
        public string SoCT { get; set; }
        public string DienGiai { get; set; }
        public string TKDoiUng { get; set; }
        public decimal PhatSinhNo { get; set; }
        public decimal PhatSinhCo { get; set; }
        public decimal DuCuoi { get; set; }
    }

    public class BaoCaoChiTiet
    {
        public DateTime NgayChungTu { get; set; }
        public string SoChungTu { get; set; }
        public string NoiDung { get; set; }
        public string LoaiChiPhi { get; set; }
        public decimal SoTien { get; set; }
    }

    public class ChungTuChiTiet
    {
        public DateTime NgayChungTu { get; set; }
        public string SoChungTu { get; set; }
        public string MaLoaiCT { get; set; }
        public string LoaiChungTu { get; set; }
        public string DienGiai { get; set; }
        public decimal TongTien { get; set; }
    }
}
