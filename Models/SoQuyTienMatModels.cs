using System;
using System.Collections.Generic;

namespace THNNSALEAEON
{
    /// <summary>
    /// Model cho báo cáo Sổ Quỹ Tiền Mặt (TK 111)
    /// </summary>
    public class SoQuyTienMatReportModel
    {
        public string DonVi { get; set; }
        public string DiaChi { get; set; }
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
        public string LoaiQuy { get; set; } // VND, USD, ...
        public string TaiKhoan { get; set; } // 1111
        public decimal SoDuDauKy { get; set; }
        public decimal TongThu { get; set; }
        public decimal TongChi { get; set; }
        public decimal SoDuCuoiKy { get; set; }
        public DateTime NgayLapPhieu { get; set; }
        public List<SoQuyTienMatChiTiet> ChiTiet { get; set; }

        public SoQuyTienMatReportModel()
        {
            ChiTiet = new List<SoQuyTienMatChiTiet>();
        }
    }

    /// <summary>
    /// Chi tiết từng dòng trong Sổ Quỹ Tiền Mặt
    /// </summary>
    public class SoQuyTienMatChiTiet
    {
        public DateTime NgayGhiSo { get; set; }
        public DateTime NgayChungTu { get; set; }
        public string SoHieuChungTu { get; set; }
        public string DienGiai { get; set; }
        public string TKDoiUng { get; set; }
        public decimal Thu { get; set; }
        public decimal Chi { get; set; }
        public decimal Ton { get; set; } // Số dư lũy kế
    }
}

