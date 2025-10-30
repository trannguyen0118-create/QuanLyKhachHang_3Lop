using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QLKhachHang
{
    public class KhachHangDTO
    {
        private string maKH;
        private string tenKH;
        private string sdt;
        List<SanPhamDTO> lstSP;
        public string MaKH
        {
            get { return maKH; }
            set { maKH = value; }
        }
        public string TenKH
        {
            get { return tenKH; }
            set { tenKH = value; }
        }
        public string SDT
        {
            get { return sdt; }
            set { sdt = value; }
        }
        public List<SanPhamDTO> LSTSP
        {
            get { return lstSP; }
            set { lstSP = value; }
        }
        public KhachHangDTO()
        {
            MaKH= string.Empty;
            TenKH= string.Empty;
            SDT= string.Empty;
            LSTSP = new List<SanPhamDTO>();
        }
        public KhachHangDTO(string maKH, string tenKH, string sdt, List<SanPhamDTO> lstSP)
        {
            MaKH = maKH;
            TenKH = tenKH;
            SDT = sdt;
            LSTSP = lstSP;
        }
        public double TongTien()
        {
            double tong = 0;
            foreach (var sp in LSTSP)
            {
                tong += sp.TienSauGiamGia();
            }
            return tong;
        }
    }
}
