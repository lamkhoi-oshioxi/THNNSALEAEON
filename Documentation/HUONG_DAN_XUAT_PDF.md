# Hướng Dẫn Sử Dụng Chức Năng Xuất PDF

## Tổng Quan

Chức năng xuất PDF đã được tích hợp vào class `PhieuInHelper`. Bạn có thể xuất các loại phiếu và báo cáo ra file PDF một cách dễ dàng.

## Các Package NuGet Đã Cài Đặt

Các package sau đã được cài đặt sẵn trong dự án:
- **itext** (version 9.1.0) - Thư viện chính để tạo PDF
- **itext.commons** (version 9.1.0)
- **itext.bouncy-castle-adapter** (version 9.1.0)
- **BouncyCastle.Cryptography** (version 2.5.0)

## Cách Sử Dụng

### 1. Xuất PDF từ Code

Sau khi tạo `PhieuInHelper` và chuẩn bị dữ liệu, bạn chỉ cần gọi method `ExportToPdf()`:

```csharp
// Ví dụ: Xuất PDF cho Báo Cáo Doanh Thu
PhieuData data = new PhieuData
{
    TuNgay = dtpTuNgay.Value,
    DenNgay = dtpDenNgay.Value,
    SoButToan = chiTietList.Count,
    SoTien = tongDoanhThu,
    ChiTietBaoCao = chiTietList.ToArray()
};

PhieuInHelper printHelper = new PhieuInHelper("BCDT", data);
printHelper.ExportToPdf(); // Xuất ra file PDF
```

### 2. Thêm Nút Xuất PDF vào Form

Bạn có thể thêm một nút "Xuất PDF" vào các form báo cáo:

```csharp
private void btnXuatPDF_Click(object sender, EventArgs e)
{
    try
    {
        // Chuẩn bị dữ liệu (giống như khi in)
        PhieuData data = new PhieuData
        {
            // ... điền dữ liệu
        };

        PhieuInHelper printHelper = new PhieuInHelper("BCDT", data);
        printHelper.ExportToPdf();
    }
    catch (Exception ex)
    {
        MessageBox.Show("Lỗi xuất PDF: " + ex.Message, "Lỗi", 
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
```

### 3. Các Loại Phiếu Hỗ Trợ Xuất PDF

Tất cả các loại phiếu sau đều hỗ trợ xuất PDF:
- **PT** - Phiếu Thu
- **PC** - Phiếu Chi
- **PN** - Phiếu Nhập Kho
- **BC** - Phiếu Báo Có
- **TH** - Phiếu Trả Hàng
- **BL** - Hóa Đơn Bán Hàng
- **SNK** - Sổ Nhật Ký Chung
- **SQT** - Sổ Quỹ Tiền Mặt
- **STG** - Sổ Tiền Gửi Ngân Hàng
- **SC** - Sổ Cái Tài Khoản
- **BCDT** - Báo Cáo Doanh Thu
- **BCCP** - Báo Cáo Chi Phí
- **QLCT** - Quản Lý Chứng Từ

## Tính Năng

- ✅ Tự động hiển thị SaveFileDialog để chọn nơi lưu file
- ✅ Tên file mặc định: `[Tên_Phiếu]_[Mã_Phiếu].pdf`
- ✅ Định dạng PDF chuẩn A4
- ✅ Giữ nguyên định dạng và bố cục như khi in
- ✅ Hỗ trợ tiếng Việt đầy đủ
- ✅ Bảng biểu được format đẹp với màu sắc

## Lưu Ý

1. **Restore Packages**: Nếu gặp lỗi khi build, hãy chạy lệnh restore packages:
   ```
   nuget restore THNNSALEAEON.sln
   ```

2. **Font**: PDF sử dụng font mặc định của iText, hỗ trợ tiếng Việt tốt.

3. **File Path**: Người dùng sẽ được yêu cầu chọn nơi lưu file PDF khi gọi `ExportToPdf()`.

## Ví Dụ Hoàn Chỉnh

```csharp
// Trong form FrBaoCaoDoanhThu.cs, thêm method:
private void btnXuatPDF_Click(object sender, EventArgs e)
{
    try
    {
        // Lấy dữ liệu từ DataGridView
        List<BaoCaoChiTiet> chiTietList = new List<BaoCaoChiTiet>();
        foreach (DataGridViewRow row in dgvBaoCao.Rows)
        {
            if (row.Cells["NgayChungTu"].Value != null)
            {
                chiTietList.Add(new BaoCaoChiTiet
                {
                    NgayChungTu = Convert.ToDateTime(row.Cells["NgayChungTu"].Value),
                    SoChungTu = row.Cells["SoChungTu"].Value?.ToString() ?? "",
                    NoiDung = row.Cells["NoiDung"].Value?.ToString() ?? "",
                    SoTien = Convert.ToDecimal(row.Cells["DoanhThu"].Value)
                });
            }
        }

        decimal tongDoanhThu = 0;
        decimal.TryParse(txtTongDoanhThu.Text.Replace(",", ""), out tongDoanhThu);

        // Tạo dữ liệu
        PhieuData data = new PhieuData
        {
            TuNgay = dtpTuNgay.Value,
            DenNgay = dtpDenNgay.Value,
            SoButToan = chiTietList.Count,
            SoTien = tongDoanhThu,
            ChiTietBaoCao = chiTietList.ToArray()
        };

        // Xuất PDF
        PhieuInHelper printHelper = new PhieuInHelper("BCDT", data);
        printHelper.ExportToPdf();
    }
    catch (Exception ex)
    {
        MessageBox.Show("Lỗi xuất PDF: " + ex.Message, "Lỗi", 
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
```

## Hỗ Trợ

Nếu gặp vấn đề, vui lòng kiểm tra:
1. Đã restore packages chưa
2. Các using statements đã đầy đủ chưa
3. Dữ liệu `PhieuData` đã được điền đầy đủ chưa

