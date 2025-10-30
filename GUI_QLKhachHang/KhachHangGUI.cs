using BLL_QLKhachHang;
using DTO_QLKhachHang;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI_QLKhachHang
{
    public class KhachHangGUI
    {

        private KhachHangBLL bll;

        public KhachHangGUI()
        {
            bll = new KhachHangBLL();
        }

        // Hiển thị danh sách khách hàng
        public void HienThiDSKhachHang()
        {
            List<KhachHangDTO> ds = bll.LayDSKhachHang();
            Console.WriteLine("\n===== DANH SACH KHACH HANG =====");
            foreach (var kh in ds)
            {
                Console.WriteLine($"Ma KH: {kh.MaKH} | Ten: {kh.TenKH} | SDT: {kh.SDT} | SL SP: {kh.LSTSP.Count}");
            }
        }
        // Hiển thị danh sách sản phẩm
        public void HienThiDSSanPham()
        {
            List<SanPhamDTO>ds=bll.LayTatCaSanPham();
            Console.WriteLine("\n===== DANH SACH SAN PHAM =====");
            foreach(var sp in ds)
            {
                Console.WriteLine($"Ma SP: {sp.MaSP} | Ten SP: {sp.TenSP} | Trong luong (g): {sp.TrongLuong} | Gia goc: {sp.GiaBan} | Gia sau giam: {sp.TienSauGiamGia():N0} | Xuat xu: {sp.XuatXu} | Ngay SX: {sp.NgaySanXuat}");
            }
        }
        // Hiển thị sản phẩm của 1 khách hàng
        public void HienThiDSSanPham(string maKH)
        {
            var kh = bll.LayDSKhachHang().FirstOrDefault(k => k.MaKH == maKH);
            if (kh != null)
            {
                Console.WriteLine($"\n--- SAN PHAM CUA KH {kh.TenKH} ---");
                foreach (var sp in kh.LSTSP)
                {
                    Console.WriteLine($"Ma SP: {sp.MaSP} | Ten: {sp.TenSP} | Trong luong (g): {sp.TrongLuong} | Gia ban: {sp.GiaBan} | Xuat xu: {sp.XuatXu} | Ngay SX: {sp.NgaySanXuat}");
                }
            }
            else
            {
                Console.WriteLine("Khong tim thay khach hang");
            }
        }

        // Thêm khách hàng mới
        public void ThemKhachHang()
        {
            Console.Write("\nNhap ma KH: ");
            string ma = Console.ReadLine();

            Console.Write("Nhap ten KH: ");
            string ten = Console.ReadLine();

            Console.Write("Nhap SDT: ");
            string sdt = Console.ReadLine();

            KhachHangDTO kh = new KhachHangDTO(ma, ten, sdt, new List<SanPhamDTO>());
            bll.ThemKhachHang(kh);

            Console.WriteLine("Da them khach hang moi!");
        }

        // Thêm sản phẩm cho khách hàng
        public void ThemSanPham()
        {
            Console.Write("\nNhap ma khach hang can them san pham: ");
            string maKH = Console.ReadLine();

            Console.Write("\nNhap ma san pham: ");
            string maSP = Console.ReadLine();

            Console.Write("Nhap ten san pham: ");
            string tenSP = Console.ReadLine();

            Console.Write("Nhap trong luong (g): ");
            double trongLuong = double.Parse(Console.ReadLine());

            Console.Write("Nhap gia ban: ");
            double giaBan = double.Parse(Console.ReadLine());

            Console.Write("Nhap xuat xu: ");
            string xuatXu = Console.ReadLine();

            Console.Write("Nhap ngay san xuat (dd/MM/yyyy): ");
            DateTime ngaySX = DateTime.Parse(Console.ReadLine());

            Console.WriteLine("\nChon loai san pham:");
            Console.WriteLine("1. Cham soc da");
            Console.WriteLine("2. Trang điem");
            Console.WriteLine("3. Chong nang");
            Console.Write("Nhap lua chon: ");
            int loai = int.Parse(Console.ReadLine());

            SanPhamDTO sp;

            if (loai == 1)
                sp = new SPChamSocDaDTO(maSP, tenSP, trongLuong, giaBan, xuatXu, ngaySX);
            else if (loai == 2)
                sp = new SPTrangDiemDTO(maSP, tenSP, trongLuong, giaBan, xuatXu, ngaySX);
            else
                sp = new SPChongNangDTO(maSP, tenSP, trongLuong, giaBan, xuatXu, ngaySX);
            bll.ThemSanPhamChoKH(maKH, sp);
            Console.WriteLine("Da them san pham moi!");
        }

        // Lọc sản phẩm có giá trên 300k
        public void LocSPGiaTren300()
        {
            var ds = bll.LaySPGiaTren300();
            Console.WriteLine("\n=== SAN PHAM GIA TREN 300,000 ===");
            foreach (var sp in ds)
            {
                Console.WriteLine($"{sp.TenSP} - {sp.GiaBan:N0} VND");
            }
        }

        // Lọc sản phẩm trang điểm
        public void LocSPTrangDiem()
        {
            var ds = bll.LaySPTrangDiem();
            Console.WriteLine("\n=== SAN PHAM TRANG ĐIEM ===");
            foreach (var sp in ds)
            {
                Console.WriteLine($"{sp.TenSP} - {sp.GiaBan:N0} VND");
            }
        }

        // Tìm sản phẩm theo xuất xứ
        public void TimTheoXuatXu()
        {
            Console.Write("\nNhap xuat xu can tim: ");
            string xuatxu = Console.ReadLine();
            var ds = bll.TimSanPhamTheoXuatXu(xuatxu);
            Console.WriteLine($"\n=== SAN PHAM CO XUAT XU {xuatxu.ToUpper()} ===");
            foreach (var sp in ds)
            {
                Console.WriteLine($"{sp.TenSP} - {sp.XuatXu}");
            }
        }

        // Xem khách hàng mua nhiều tiền nhất
        public void XemKHMuaNhieuTienNhat()
        {
            var kh = bll.KHMuaNhieuTienNhat();
            if (kh != null)
            {
                Console.WriteLine($"\nKhach hang mua nhieu tien nhat: {kh.TenKH}");
                Console.WriteLine($"Tong tien: {kh.TongTien():N0} VND");
            }
        }
        // Cập nhật giá SP trang điểm
        public void CapNhatGia()
        {
            bll.CapNhatGiaTrangDiem();
            var ds = bll.LaySPTrangDiem();
            Console.WriteLine("\n=== DANH SACH SAN PHAM TRANG DIEM SAU CAP NHAT GIA ===");
            foreach (var sp in ds)
            {
                Console.WriteLine($"Ma SP: {sp.MaSP} | Ten: {sp.TenSP} | Gia moi: {sp.GiaBan:N0} VNĐ");
            }
        }
        // Khách hàng mua nhiều hơn 3 SP
        public void KhachHangMuaHon3SP()
        {
            var ds = bll.LayKHMuaNhieuHon3();
            Console.WriteLine("\n=== DANH SACH KHACH HANG MUA NHIEU HON 3 SAN PHAM ===");
            if(ds.Count==0)
                Console.WriteLine("Khong co khach mua tren 3 san pham!");
            else
                foreach (var kh in ds)
                {
                    Console.WriteLine($"Ma KH: {kh.MaKH} | Ten: {kh.TenKH} | SDT: {kh.SDT}");
                }
        }
        // Sản phẩm có ngày sx trên 3 tháng
        public void SPCoNgaySXTren3Thang()
        {
            var ds=bll.LaySPTren3Thang();
            Console.WriteLine("\n=== DANH SACH SAN PHAM CO NGAY SX TREN 3 THANG ===");
            if (ds.Count == 0)
                Console.WriteLine("Khong co san pham nao!");
            else
                foreach (var sp in ds)
                {
                    Console.WriteLine($"Ma SP: {sp.MaSP} | Ten: {sp.TenSP} | Trong luong: {sp.TrongLuong} | Gia ban: {sp.GiaBan} | Xuat xu: {sp.XuatXu} | Ngay SX: {sp.NgaySanXuat}");
                }
        }
    }
}
