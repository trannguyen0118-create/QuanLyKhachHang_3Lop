using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QLKhachHang
{
    public class SPChamSocDaDTO:SanPhamDTO
    {
        public SPChamSocDaDTO() 
        { 
        }
        public SPChamSocDaDTO(string maSP, string tenSP, double trongLuong, double giaBan, string xuatXu, DateTime ngaySanXuat) : base(maSP, tenSP, trongLuong, giaBan, xuatXu, ngaySanXuat)
        {
        }

        public override double TienSauGiamGia()
        {
            return base.TienSauGiamGia() * 0.9;
        }
    }
}
