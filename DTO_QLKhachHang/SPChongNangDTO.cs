using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QLKhachHang
{
    public class SPChongNangDTO:SanPhamDTO
    {
        public SPChongNangDTO()
        {
        }
        public SPChongNangDTO(string maSP, string tenSP, double trongLuong, double giaBan, string xuatXu, DateTime ngaySanXuat) : base(maSP, tenSP, trongLuong, giaBan, xuatXu, ngaySanXuat)
        {
        }
    }
}
