using System;
using System.IO;
using System.Windows.Forms;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Font;
using iText.IO.Font;
using iText.Kernel.Colors;
using iText.Layout.Borders;

namespace THNNSALEAEON
{
    /// <summary>
    /// Helper class để in Sổ Quỹ Tiền Mặt (TK 111) theo mẫu S07-DN (TT200/2014/TT-BTC)
    /// Xuất PDF theo đúng mẫu trong ảnh
    /// </summary>
    public class SoQuyTienMatPrintHelper
    {
        private SoQuyTienMatReportModel model;
        private PdfFont font;
        private PdfFont fontBold;

        public SoQuyTienMatPrintHelper(SoQuyTienMatReportModel model)
        {
            this.model = model;
        }

        public void Print()
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "PDF Files (*.pdf)|*.pdf";
            saveDialog.FileName = "SoQuyTienMat_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";
            saveDialog.DefaultExt = "pdf";
            saveDialog.Title = "Lưu Sổ Quỹ Tiền Mặt";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    GeneratePdf(saveDialog.FileName);
                    MessageBox.Show("Xuất PDF thành công!\n\nFile: " + saveDialog.FileName, 
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Mở file PDF
                    try
                    {
                        System.Diagnostics.Process.Start(saveDialog.FileName);
                    }
                    catch
                    {
                        // Ignore if cannot open
                    }
                }
                catch (Exception ex)
                {
                    string errorMsg = "Lỗi xuất PDF:\n\n";
                    errorMsg += "Message: " + ex.Message + "\n\n";
                    errorMsg += "Type: " + ex.GetType().Name + "\n\n";
                    if (ex.InnerException != null)
                    {
                        errorMsg += "Inner: " + ex.InnerException.Message + "\n\n";
                    }
                    errorMsg += "StackTrace:\n" + ex.StackTrace;
                    
                    MessageBox.Show(errorMsg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void GeneratePdf(string filePath)
        {
            // Step 1: Load fonts
            LoadFonts();

            // Step 2: Xóa file cũ nếu tồn tại
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            // Step 3: Tạo PDF writer
            using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            using (PdfWriter writer = new PdfWriter(fs))
            using (PdfDocument pdfDoc = new PdfDocument(writer))
            using (Document doc = new Document(pdfDoc, iText.Kernel.Geom.PageSize.A4.Rotate()))
            {
                doc.SetMargins(20, 20, 20, 20);

                // Step 4: Thêm nội dung
                AddContent(doc);
            }
        }

        private void LoadFonts()
        {
            try
            {
                string arialPath = @"C:\Windows\Fonts\arial.ttf";
                string arialBoldPath = @"C:\Windows\Fonts\arialbd.ttf";
                
                if (File.Exists(arialPath) && File.Exists(arialBoldPath))
                {
                    font = PdfFontFactory.CreateFont(arialPath, PdfEncodings.IDENTITY_H);
                    fontBold = PdfFontFactory.CreateFont(arialBoldPath, PdfEncodings.IDENTITY_H);
                }
                else
                {
                    // Fallback - use default fonts
                    byte[] fontBytes = File.ReadAllBytes(@"C:\Windows\Fonts\arial.ttf");
                    font = PdfFontFactory.CreateFont(fontBytes, PdfEncodings.IDENTITY_H);
                    fontBold = font;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi load font: " + ex.Message, ex);
            }
        }

        private void AddContent(Document doc)
        {
            // Header
            Table headerTable = new Table(UnitValue.CreatePercentArray(new float[] { 50, 50 }));
            headerTable.SetWidth(UnitValue.CreatePercentValue(100));

            // Cột trái
            Cell leftCell = new Cell();
            leftCell.SetBorder(Border.NO_BORDER);
            Paragraph leftPara = new Paragraph();
            leftPara.Add(new Text("Đơn vị: ").SetFont(fontBold).SetFontSize(10));
            leftPara.Add(new Text(model.DonVi ?? "...................").SetFont(font).SetFontSize(10));
            leftPara.Add("\n");
            leftPara.Add(new Text("Địa chỉ: ").SetFont(fontBold).SetFontSize(10));
            leftPara.Add(new Text(model.DiaChi ?? "...................").SetFont(font).SetFontSize(10));
            leftCell.Add(leftPara);
            leftCell.SetTextAlignment(TextAlignment.LEFT);

            // Cột phải
            Cell rightCell = new Cell();
            rightCell.SetBorder(Border.NO_BORDER);
            Paragraph rightPara = new Paragraph();
            rightPara.Add(new Text("Mẫu số S07-DN\n").SetFont(fontBold).SetFontSize(10));
            rightPara.Add(new Text("(Ban hành theo Thông tư số 200/2014/TT-BTC\n").SetFont(font).SetFontSize(8));
            rightPara.Add(new Text("Ngày 22/12/2014 của Bộ Tài chính)").SetFont(font).SetFontSize(8));
            rightCell.Add(rightPara);
            rightCell.SetTextAlignment(TextAlignment.RIGHT);

            headerTable.AddCell(leftCell);
            headerTable.AddCell(rightCell);
            doc.Add(headerTable);

            // Tiêu đề
            Paragraph title = new Paragraph("SỔ QUỸ TIỀN MẶT");
            title.SetFont(fontBold);
            title.SetFontSize(16);
            title.SetTextAlignment(TextAlignment.CENTER);
            title.SetMarginTop(10);
            title.SetMarginBottom(5);
            doc.Add(title);

            // Loại quỹ
            Paragraph loaiQuy = new Paragraph("Loại quỹ: " + (model.LoaiQuy ?? "VND"));
            loaiQuy.SetFont(font);
            loaiQuy.SetFontSize(10);
            loaiQuy.SetTextAlignment(TextAlignment.CENTER);
            loaiQuy.SetMarginBottom(10);
            doc.Add(loaiQuy);

            // Bảng dữ liệu
            AddDataTable(doc);

            // Footer
            AddFooter(doc);
        }

        private void AddDataTable(Document doc)
        {
            // Tạo bảng với 7 cột
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 10, 10, 10, 28, 14, 14, 14 }));
            table.SetWidth(UnitValue.CreatePercentValue(100));

            // Header row 1
            AddHeaderCell(table, "Ngày tháng\nghi sổ");
            AddHeaderCell(table, "Ngày tháng\nchứng từ");
            AddHeaderCell(table, "Số hiệu\nchứng từ");
            AddHeaderCell(table, "Diễn giải");
            AddHeaderCell(table, "Thu");
            AddHeaderCell(table, "Chi");
            AddHeaderCell(table, "Tồn");

            // Header row 2 - Ký hiệu
            AddSymbolCell(table, "A");
            AddSymbolCell(table, "B");
            AddSymbolCell(table, "C");
            AddSymbolCell(table, "E");
            AddSymbolCell(table, "1");
            AddSymbolCell(table, "2");
            AddSymbolCell(table, "3");

            // Dữ liệu
            if (model.ChiTiet != null && model.ChiTiet.Count > 0)
            {
                foreach (var item in model.ChiTiet)
                {
                    AddDataCell(table, item.NgayGhiSo.ToString("dd/MM/yyyy"), TextAlignment.CENTER);
                    AddDataCell(table, item.NgayChungTu.ToString("dd/MM/yyyy"), TextAlignment.CENTER);
                    AddDataCell(table, item.SoHieuChungTu ?? "", TextAlignment.CENTER);
                    AddDataCell(table, item.DienGiai ?? "", TextAlignment.LEFT);
                    AddDataCell(table, item.Thu > 0 ? item.Thu.ToString("N0") : "", TextAlignment.RIGHT);
                    AddDataCell(table, item.Chi > 0 ? item.Chi.ToString("N0") : "", TextAlignment.RIGHT);
                    AddDataCell(table, item.Ton.ToString("N0"), TextAlignment.RIGHT);
                }
            }

            // Thêm dòng trống
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    AddDataCell(table, "", TextAlignment.CENTER);
                }
            }

            doc.Add(table);
        }

        private void AddHeaderCell(Table table, string text)
        {
            Cell cell = new Cell();
            Paragraph p = new Paragraph(text);
            p.SetFont(fontBold);
            p.SetFontSize(9);
            cell.Add(p);
            cell.SetTextAlignment(TextAlignment.CENTER);
            cell.SetVerticalAlignment(VerticalAlignment.MIDDLE);
            cell.SetBackgroundColor(ColorConstants.LIGHT_GRAY);
            cell.SetBorder(new SolidBorder(ColorConstants.BLACK, 1));
            cell.SetMinHeight(25);
            table.AddCell(cell);
        }

        private void AddSymbolCell(Table table, string text)
        {
            Cell cell = new Cell();
            Paragraph p = new Paragraph(text);
            p.SetFont(fontBold);
            p.SetFontSize(9);
            cell.Add(p);
            cell.SetTextAlignment(TextAlignment.CENTER);
            cell.SetVerticalAlignment(VerticalAlignment.MIDDLE);
            cell.SetBackgroundColor(ColorConstants.LIGHT_GRAY);
            cell.SetBorder(new SolidBorder(ColorConstants.BLACK, 1));
            cell.SetMinHeight(20);
            table.AddCell(cell);
        }

        private void AddDataCell(Table table, string text, TextAlignment alignment)
        {
            Cell cell = new Cell();
            Paragraph p = new Paragraph(text);
            p.SetFont(font);
            p.SetFontSize(9);
            cell.Add(p);
            cell.SetTextAlignment(alignment);
            cell.SetVerticalAlignment(VerticalAlignment.MIDDLE);
            cell.SetBorder(new SolidBorder(ColorConstants.LIGHT_GRAY, 0.5f));
            cell.SetMinHeight(20);
            table.AddCell(cell);
        }

        private void AddFooter(Document doc)
        {
            // Ghi chú
            Paragraph note1 = new Paragraph("- Số mấy sổ ... trang, đánh số từ trang 01 đến trang ...");
            note1.SetFont(font);
            note1.SetFontSize(9);
            note1.SetMarginTop(10);
            doc.Add(note1);

            Paragraph note2 = new Paragraph("- Ngày mở sổ: " + model.TuNgay.ToString("dd/MM/yyyy"));
            note2.SetFont(font);
            note2.SetFontSize(9);
            doc.Add(note2);

            // Chữ ký
            Table signTable = new Table(UnitValue.CreatePercentArray(new float[] { 33.33f, 33.33f, 33.34f }));
            signTable.SetWidth(UnitValue.CreatePercentValue(100));
            signTable.SetMarginTop(30);

            // Người ghi sổ
            Cell c1 = new Cell();
            c1.SetBorder(Border.NO_BORDER);
            Paragraph p1 = new Paragraph();
            p1.Add(new Text("Người ghi sổ\n").SetFont(fontBold).SetFontSize(10));
            p1.Add(new Text("(Ký, họ tên)").SetFont(font).SetFontSize(9));
            p1.SetTextAlignment(TextAlignment.CENTER);
            c1.Add(p1);
            c1.SetMinHeight(60);
            signTable.AddCell(c1);

            // Kế toán trưởng
            Cell c2 = new Cell();
            c2.SetBorder(Border.NO_BORDER);
            Paragraph p2 = new Paragraph();
            p2.Add(new Text("Kế toán trưởng\n").SetFont(fontBold).SetFontSize(10));
            p2.Add(new Text("(Ký, họ tên)").SetFont(font).SetFontSize(9));
            p2.SetTextAlignment(TextAlignment.CENTER);
            c2.Add(p2);
            c2.SetMinHeight(60);
            signTable.AddCell(c2);

            // Giám đốc
            Cell c3 = new Cell();
            c3.SetBorder(Border.NO_BORDER);
            Paragraph p3 = new Paragraph();
            p3.Add(new Text("Ngày .... tháng .... năm ....\n").SetFont(font).SetFontSize(9));
            p3.Add(new Text("Giám đốc\n").SetFont(fontBold).SetFontSize(10));
            p3.Add(new Text("(Ký, họ tên, đóng dấu)").SetFont(font).SetFontSize(9));
            p3.SetTextAlignment(TextAlignment.CENTER);
            c3.Add(p3);
            c3.SetMinHeight(60);
            signTable.AddCell(c3);

            doc.Add(signTable);
        }
    }
}
