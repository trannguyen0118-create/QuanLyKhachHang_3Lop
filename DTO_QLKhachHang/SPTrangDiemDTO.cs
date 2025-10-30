using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QLKhachHang
{
    public class SPTrangDiemDTO:SanPhamDTO
    {
        public SPTrangDiemDTO()
        {
        }
        public SPTrangDiemDTO(string maSP, string tenSP, double trongLuong, double giaBan, string xuatXu, DateTime ngaySanXuat) : base(maSP, tenSP, trongLuong, giaBan, xuatXu, ngaySanXuat)
        {
        }
        public override double TienSauGiamGia()
        {
            if (GiaBan > 200000)
                return base.TienSauGiamGia() * 0.9;
            else if (GiaBan >= 100000 && GiaBan <= 200000)
                return base.TienSauGiamGia() * 0.93;
            else
                return base.TienSauGiamGia() * 0.95;
        }
    }
}
