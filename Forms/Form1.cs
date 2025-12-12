using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace THNNSALEAEON
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void phiếuTrảHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrPhieuTraHang fr = new FrPhieuTraHang();
            fr.ShowDialog(this);
        }

       

        

        private void hàngHóaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrDanhMucNhomSP fr = new FrDanhMucNhomSP();
            fr.ShowDialog(this);
        }

        private void kháchHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrDanhMucKhachHang fr = new FrDanhMucKhachHang();
            fr.ShowDialog(this);
        }

        private void nhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrDanhMucNhanVien fr = new FrDanhMucNhanVien();
            fr.ShowDialog(this);
        }

        

        

        private void phiếuNhậpKhoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrPhieuNhapKho fr = new FrPhieuNhapKho();
            fr.ShowDialog(this);
        }

        private void nhàCungCấpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrDanhMucNCC fr = new FrDanhMucNCC();
            fr.ShowDialog(this);
        }

        private void phiếuTínhTiềnBillToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrBill fr = new FrBill();
            fr.ShowDialog(this);
        }

       

        private void tồnKhoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrTonKho fr = new FrTonKho();
            fr.ShowDialog(this);
        }

        private void sốDưĐầuKỳToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrSoDuDauKy fr = new FrSoDuDauKy();
            fr.ShowDialog(this);
        }

        private void tàiKhoảnĐăngNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrTaiKhoan fr = new FrTaiKhoan();
            fr.ShowDialog(this);
        }

        private void sổNhậtKýToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrSoNhatKyChung fr = new FrSoNhatKyChung();
            fr.ShowDialog(this);
        }

        private void sổCáiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrSoCai fr = new FrSoCai();
            fr.ShowDialog(this);
        }

        private void sảnPhẩmToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrDanhMucSanPham fr = new FrDanhMucSanPham();
            fr.ShowDialog(this);
        }

        private void chứngTừToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrQuanLyChungTu fr = new FrQuanLyChungTu();
            fr.ShowDialog(this);
        }

        private void phiếuYêuCầuTrảHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrPhieuTraHang fr = new FrPhieuTraHang();
            fr.ShowDialog(this);
        }

        private void phiếuNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrPhieuNhapKho fr = new FrPhieuNhapKho();
            fr.ShowDialog(this);
        }

        private void sảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrDanhMucSanPham fr = new FrDanhMucSanPham();
            fr.ShowDialog(this);
        }

        private void đăngNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Fr1DANGNHAP fr = new Fr1DANGNHAP();
            fr.ShowDialog(this);
        }

       

        

        private void phieuBaoCoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrPhieuBaoCo fr = new FrPhieuBaoCo();
            fr.ShowDialog(this);
        }

        

        

        private void báoCáoBánHàngCuốiCaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrBaoCaoCuoiCa fr = new FrBaoCaoCuoiCa();
            fr.ShowDialog(this);
        }

        private void sOQUYTIENMATToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrSoQuyTienMat fr = new FrSoQuyTienMat();
            fr.ShowDialog(this);
        }

        private void sổQuyTienMatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrSoQuyTienMat fr = new FrSoQuyTienMat();
            fr.ShowDialog(this);
        }

        private void tàiKhoảnC1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrTaiKhoanC1 fr = new FrTaiKhoanC1();
            fr.ShowDialog(this);
        }

        private void tàiKhoảnC2ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrTaiKhoanC2 fr = new FrTaiKhoanC2();
            fr.ShowDialog(this);
        }

        private void tàiKhoảnChiTiếtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrTaiKhoanChiTiet fr = new FrTaiKhoanChiTiet();
            fr.ShowDialog(this);
        }

        private void doanhThuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrBaoCaoDoanhThu fr = new FrBaoCaoDoanhThu();
            fr.ShowDialog(this);
        }

        private void chiPhíToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrBaoCaoChiPhi fr = new FrBaoCaoChiPhi();
            fr.ShowDialog(this);
        }

        private void phiếuChiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrPhieuChi fr = new FrPhieuChi();
            fr.ShowDialog(this);
        }

        private void sảnPhẩmToolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            FrDanhMucSanPham fr = new FrDanhMucSanPham();
            fr.ShowDialog(this);
        }

        private void khoHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void baocaonhapxuattonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrBaoCaoNhapXuatTon fr = new FrBaoCaoNhapXuatTon();
            fr.ShowDialog(this);
        }

        private void bÁOCÁOToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
