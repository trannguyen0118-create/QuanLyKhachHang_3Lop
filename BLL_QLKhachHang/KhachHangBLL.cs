using DAL_QLKhachHang;
using DTO_QLKhachHang;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_QLKhachHang
{
    public class KhachHangBLL
    {
        private KhachHangDAL dal;

        public KhachHangBLL()
        {
            dal = new KhachHangDAL();
            dal.DocDS(); // đọc dữ liệu ngay khi khởi tạo
        }

        // Lấy toàn bộ danh sách khách hàng
        public List<KhachHangDTO> LayDSKhachHang()
        {
            return dal.LSTKH;
        }

        // Xuất toàn bộ danh sách sản phẩm trong cửa hàng
        public List<SanPhamDTO> LayTatCaSanPham()
        {
            List<SanPhamDTO> allSP = new List<SanPhamDTO>();
            foreach (var kh in dal.LSTKH)
            {
                allSP.AddRange(kh.LSTSP);
            }
            return allSP;
        }

        // Tìm kiếm sản phẩm theo xuất xứ
        public List<SanPhamDTO> TimSanPhamTheoXuatXu(string xuatxu)
        {
            return LayTatCaSanPham()
                   .Where(sp => sp.XuatXu.Equals(xuatxu, StringComparison.OrdinalIgnoreCase))
                   .ToList();
        }

        // Tìm sản phẩm theo tên khách hàng
        public List<SanPhamDTO> TimSanPhamTheoTenKH(string tenKH)
        {
            var kh = dal.LSTKH.FirstOrDefault(k => k.TenKH.Equals(tenKH, StringComparison.OrdinalIgnoreCase));
            return kh != null ? kh.LSTSP : new List<SanPhamDTO>();
        }

        // Cập nhật giá bán cho loại sản phẩm Trang điểm (+5%)
        public void CapNhatGiaTrangDiem()
        {
            foreach (var sp in LayTatCaSanPham().OfType<SPTrangDiemDTO>())
            {
                sp.GiaBan *= 1.05;
            }
        }

        // Lọc sản phẩm có giá bán trên 300.000
        public List<SanPhamDTO> LaySPGiaTren300()
        {
            return LayTatCaSanPham().Where(sp => sp.GiaBan > 300000).ToList();
        }

        // Lọc sản phẩm thuộc loại Trang điểm
        public List<SPTrangDiemDTO> LaySPTrangDiem()
        {
            return LayTatCaSanPham().OfType<SPTrangDiemDTO>().ToList();
        }

        // Khách hàng mua nhiều hơn 3 sản phẩm
        public List<KhachHangDTO> LayKHMuaNhieuHon3()
        {
            return dal.LSTKH.Where(kh => kh.LSTSP.Count > 3).ToList();
        }

        // Khách hàng mua nhiều tiền nhất
        public KhachHangDTO KHMuaNhieuTienNhat()
        {
            return dal.LSTKH.OrderByDescending(kh => kh.TongTien()).FirstOrDefault();
        }

        // Lọc sản phẩm có ngày sản xuất trên 3 tháng
        public List<SanPhamDTO> LaySPTren3Thang()
        {
            DateTime now = DateTime.Now;
            return LayTatCaSanPham()
                .Where(sp => (now - sp.NgaySanXuat).TotalDays > 90)
                .ToList();
        }

        // Thêm khách hàng mới
        public void ThemKhachHang(KhachHangDTO kh)
        {
            dal.LSTKH.Add(kh);
        }

        // Thêm sản phẩm cho khách hàng
        public void ThemSanPhamChoKH(string maKH, SanPhamDTO sp)
        {
            var kh = dal.LSTKH.FirstOrDefault(k => k.MaKH == maKH);
            if (kh != null)
            {
                kh.LSTSP.Add(sp);
            }
        }
    }
}
