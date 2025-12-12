using System;
using System.IO;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Font;
using iText.IO.Font;
using iText.Kernel.Colors;

namespace THNNSALEAEON
{
    public class SoCaiPdfHelper
    {
        private PhieuData model;
        private PdfFont fontNormal;
        private PdfFont fontBold;
        private PdfFont fontItalic;

        public SoCaiPdfHelper(PhieuData data)
        {
            this.model = data;
        }

        public void ExportToPdf(string filePath)
        {
            PdfWriter writer = null;
            PdfDocument pdfDoc = null;
            Document doc = null;
            FileStream fs = null;

            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }

                fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
                writer = new PdfWriter(fs);
                pdfDoc = new PdfDocument(writer);
                doc = new Document(pdfDoc, iText.Kernel.Geom.PageSize.A4.Rotate()); // Landscape
                doc.SetMargins(20, 20, 20, 20);

                LoadFonts();

                AddHeader(doc);
                AddTitle(doc);
                AddInfo(doc);
                AddDataTable(doc);
                AddFooter(doc);

                doc.Close();
                pdfDoc.Close();
                writer.Close();
                fs.Close();
            }
            catch (Exception ex)
            {
                try { if (doc != null) doc.Close(); } catch { }
                try { if (pdfDoc != null) pdfDoc.Close(); } catch { }
                try { if (writer != null) writer.Close(); } catch { }
                try { if (fs != null) fs.Close(); } catch { }

                throw new Exception($"Lỗi tạo PDF Sổ Cái: {ex.Message}", ex);
            }
        }

        private void LoadFonts()
        {
            string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
            string fontBoldPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arialbd.ttf");
            string fontItalicPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "ariali.ttf");

            fontNormal = PdfFontFactory.CreateFont(fontPath, PdfEncodings.IDENTITY_H);
            fontBold = PdfFontFactory.CreateFont(fontBoldPath, PdfEncodings.IDENTITY_H);
            fontItalic = PdfFontFactory.CreateFont(fontItalicPath, PdfEncodings.IDENTITY_H);
        }

        private void AddHeader(Document doc)
        {
            Table headerTable = new Table(2).UseAllAvailableWidth();
            headerTable.SetBorder(iText.Layout.Borders.Border.NO_BORDER);

            // Cột trái
            Paragraph leftPara = new Paragraph();
            leftPara.Add(new Text("Đơn vị: ").SetFont(fontBold).SetFontSize(10));
            leftPara.Add(new Text("Công ty TNHH AEON Việt Nam\n").SetFont(fontNormal).SetFontSize(10));
            leftPara.Add(new Text("Địa chỉ: ").SetFont(fontBold).SetFontSize(9));
            leftPara.Add(new Text("Số 30 Đường Bờ Bao Tân Thắng - Phường Sơn Kỳ - Quận Tân Phú - TP. HCM").SetFont(fontNormal).SetFontSize(9));

            Cell leftCell = new Cell().Add(leftPara).SetBorder(iText.Layout.Borders.Border.NO_BORDER);
            headerTable.AddCell(leftCell);

            // Cột phải
            Paragraph rightPara = new Paragraph();
            rightPara.Add(new Text("Mẫu số S03b-DN\n").SetFont(fontBold).SetFontSize(10));
            rightPara.Add(new Text("(Ban hành theo Thông tư số 200/2014/TT-BTC\n").SetFont(fontItalic).SetFontSize(8));
            rightPara.Add(new Text("ngày 22/12/2014 của Bộ Tài chính)").SetFont(fontItalic).SetFontSize(8));
            rightPara.SetTextAlignment(TextAlignment.RIGHT);

            Cell rightCell = new Cell().Add(rightPara).SetBorder(iText.Layout.Borders.Border.NO_BORDER);
            headerTable.AddCell(rightCell);

            doc.Add(headerTable);
            doc.Add(new Paragraph("\n"));
        }

        private void AddTitle(Document doc)
        {
            Paragraph title = new Paragraph(new Text("SỔ CÁI").SetFont(fontBold).SetFontSize(16))
                .SetTextAlignment(TextAlignment.CENTER);
            doc.Add(title);

            Paragraph subTitle = new Paragraph(new Text("(Dùng cho hình thức kế toán Nhật ký chung)").SetFont(fontItalic).SetFontSize(10))
                .SetTextAlignment(TextAlignment.CENTER);
            doc.Add(subTitle);

            doc.Add(new Paragraph("\n"));
        }

        private void AddInfo(Document doc)
        {
            Paragraph info = new Paragraph();
            info.Add(new Text($"Năm: {model.TuNgay.Year}\n").SetFont(fontItalic).SetFontSize(10));
            info.Add(new Text($"Tên tài khoản: {model.TenTaiKhoan}\n").SetFont(fontNormal).SetFontSize(10));
            info.Add(new Text($"Số hiệu: {model.MaTaiKhoan}").SetFont(fontNormal).SetFontSize(10));

            doc.Add(info);
            doc.Add(new Paragraph("\n"));
        }

        private void AddDataTable(Document doc)
        {
            // Tạo bảng với 6 cột
            float[] columnWidths = { 12f, 15f, 30f, 12f, 15f, 16f };
            Table table = new Table(UnitValue.CreatePercentArray(columnWidths)).UseAllAvailableWidth();

            DeviceRgb headerColor = new DeviceRgb(230, 240, 255);

            // Header row 1
            table.AddHeaderCell(CreateHeaderCell("Ngày, tháng\nghi sổ", headerColor));
            table.AddHeaderCell(CreateHeaderCell("Chứng từ\nSố hiệu", headerColor));
            table.AddHeaderCell(CreateHeaderCell("Diễn giải", headerColor));
            table.AddHeaderCell(CreateHeaderCell("Số hiệu TK\nđối ứng", headerColor));
            table.AddHeaderCell(CreateHeaderCell("Nợ", headerColor));
            table.AddHeaderCell(CreateHeaderCell("Có", headerColor));

            // Header row 2 - Ký hiệu
            table.AddCell(CreateHeaderCell("A", headerColor));
            table.AddCell(CreateHeaderCell("B", headerColor));
            table.AddCell(CreateHeaderCell("C", headerColor));
            table.AddCell(CreateHeaderCell("E", headerColor));
            table.AddCell(CreateHeaderCell("1", headerColor));
            table.AddCell(CreateHeaderCell("2", headerColor));

            // Dòng "Số dư đầu năm"
            table.AddCell(CreateCell("- Số dư đầu năm", TextAlignment.LEFT, true, 3));
            table.AddCell(CreateCell("", TextAlignment.CENTER));
            table.AddCell(CreateCell(model.SoDuDauNam.ToString("N0"), TextAlignment.RIGHT, true));
            table.AddCell(CreateCell("", TextAlignment.RIGHT));

            // Dòng "Số phát sinh trong tháng"
            table.AddCell(CreateCell("- Số phát sinh trong tháng", TextAlignment.LEFT, false, 6));

            // Chi tiết
            if (model.ChiTietSoCai != null)
            {
                foreach (var item in model.ChiTietSoCai)
                {
                    table.AddCell(CreateCell(item.NgayCT.ToString("dd/MM/yyyy"), TextAlignment.CENTER));
                    table.AddCell(CreateCell(item.SoCT, TextAlignment.CENTER));
                    table.AddCell(CreateCell(item.DienGiai, TextAlignment.LEFT));
                    table.AddCell(CreateCell(item.TKDoiUng, TextAlignment.CENTER));
                    table.AddCell(CreateCell(item.PhatSinhNo > 0 ? item.PhatSinhNo.ToString("N0") : "", TextAlignment.RIGHT));
                    table.AddCell(CreateCell(item.PhatSinhCo > 0 ? item.PhatSinhCo.ToString("N0") : "", TextAlignment.RIGHT));
                }
            }

            // Cộng số phát sinh tháng
            table.AddCell(CreateCell("- Cộng Số phát sinh tháng", TextAlignment.LEFT, true, 4));
            table.AddCell(CreateCell(model.TongPSNo.ToString("N0"), TextAlignment.RIGHT, true));
            table.AddCell(CreateCell(model.TongPSCo.ToString("N0"), TextAlignment.RIGHT, true));

            // Số dư cuối tháng
            decimal duCuoi = model.SoDuCuoiKy;
            string tinhChat = model.TinhChatDuCuoiKy?.Contains("Nợ") == true ? "Nợ" : "Có";
            
            table.AddCell(CreateCell("- Số dư cuối tháng", TextAlignment.LEFT, true, 4));
            if (tinhChat == "Nợ")
            {
                table.AddCell(CreateCell(Math.Abs(duCuoi).ToString("N0"), TextAlignment.RIGHT, true));
                table.AddCell(CreateCell("", TextAlignment.RIGHT));
            }
            else
            {
                table.AddCell(CreateCell("", TextAlignment.RIGHT));
                table.AddCell(CreateCell(Math.Abs(duCuoi).ToString("N0"), TextAlignment.RIGHT, true));
            }

            // Cộng lũy kế từ đầu quý
            table.AddCell(CreateCell("- Cộng lũy kế từ đầu quý", TextAlignment.LEFT, false, 6));

            doc.Add(table);
        }

        private void AddFooter(Document doc)
        {
            doc.Add(new Paragraph("\n"));

            Paragraph ghiChu = new Paragraph();
            ghiChu.Add(new Text("- Số mấy sổ ... trang, đánh số từ trang 01 đến trang ...\n").SetFont(fontItalic).SetFontSize(8));
            ghiChu.Add(new Text($"- Ngày mở sổ: {model.TuNgay:dd/MM/yyyy}").SetFont(fontItalic).SetFontSize(8));
            doc.Add(ghiChu);

            doc.Add(new Paragraph("\n\n"));

            // Chữ ký
            Table signTable = new Table(3).UseAllAvailableWidth();
            signTable.SetBorder(iText.Layout.Borders.Border.NO_BORDER);

            Paragraph nguoiLap = new Paragraph();
            nguoiLap.Add(new Text("Người lập biểu\n").SetFont(fontBold).SetFontSize(10));
            nguoiLap.Add(new Text("(Ký, họ tên)").SetFont(fontItalic).SetFontSize(9));
            nguoiLap.SetTextAlignment(TextAlignment.CENTER);
            signTable.AddCell(new Cell().Add(nguoiLap).SetBorder(iText.Layout.Borders.Border.NO_BORDER));

            Paragraph keToan = new Paragraph();
            keToan.Add(new Text("Kế toán trưởng\n").SetFont(fontBold).SetFontSize(10));
            keToan.Add(new Text("(Ký, họ tên)").SetFont(fontItalic).SetFontSize(9));
            keToan.SetTextAlignment(TextAlignment.CENTER);
            signTable.AddCell(new Cell().Add(keToan).SetBorder(iText.Layout.Borders.Border.NO_BORDER));

            Paragraph giamDoc = new Paragraph();
            giamDoc.Add(new Text($"Ngày .... tháng .... năm {DateTime.Now.Year}\n").SetFont(fontItalic).SetFontSize(9));
            giamDoc.Add(new Text("Người đại diện theo pháp luật\n").SetFont(fontBold).SetFontSize(10));
            giamDoc.Add(new Text("(Ký, họ tên, đóng dấu)").SetFont(fontItalic).SetFontSize(9));
            giamDoc.SetTextAlignment(TextAlignment.CENTER);
            signTable.AddCell(new Cell().Add(giamDoc).SetBorder(iText.Layout.Borders.Border.NO_BORDER));

            doc.Add(signTable);
        }

        private Cell CreateHeaderCell(string text, DeviceRgb bgColor)
        {
            Paragraph p = new Paragraph(new Text(text).SetFont(fontBold).SetFontSize(9));
            p.SetTextAlignment(TextAlignment.CENTER);
            
            Cell cell = new Cell().Add(p);
            cell.SetBackgroundColor(bgColor);
            cell.SetPadding(5);
            cell.SetTextAlignment(TextAlignment.CENTER);
            
            return cell;
        }

        private Cell CreateCell(string text, TextAlignment alignment, bool bold = false, int colspan = 1)
        {
            PdfFont font = bold ? fontBold : fontNormal;
            Paragraph p = new Paragraph(new Text(text).SetFont(font).SetFontSize(9));
            p.SetTextAlignment(alignment);
            
            Cell cell = new Cell(1, colspan).Add(p);
            cell.SetPadding(5);
            
            return cell;
        }
    }
}

