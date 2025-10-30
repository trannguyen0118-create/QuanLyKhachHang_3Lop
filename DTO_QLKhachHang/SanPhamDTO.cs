using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QLKhachHang
{
    public abstract class SanPhamDTO
    {
        protected string maSP;
        protected string tenSP;
        protected double trongLuong;
        protected double giaBan;
        protected string xuatXu;
        protected DateTime ngaySanXuat;

        public string MaSP
        {
            get { return maSP; }
            set { maSP = value; }
        }
        public string TenSP
        {
            get { return tenSP; }
            set { tenSP = value; }
        }
        public double TrongLuong
        {
            get { return trongLuong; }
            set { trongLuong = value; }
        }
        public double GiaBan
        {
            get { return giaBan; }
            set { giaBan = value; }
        }
        public string XuatXu
        {
            get { return xuatXu; }
            set { xuatXu = value; }
        }
        public DateTime NgaySanXuat
        {
            get { return ngaySanXuat; }
            set { ngaySanXuat = value; }
        }
        public SanPhamDTO()
        {
            MaSP = string.Empty;
            TenSP = string.Empty;
            TrongLuong = 3.2;
            GiaBan = 0;
            XuatXu = string.Empty;
            NgaySanXuat = DateTime.Now;
        }

        public SanPhamDTO(string maSP, string tenSP, double trongLuong, double giaBan, string xuatXu, DateTime ngaySanXuat)
        {
            MaSP=maSP;
            TenSP=tenSP;
            TrongLuong=trongLuong;
            GiaBan=giaBan;
            XuatXu=xuatXu;
            NgaySanXuat=ngaySanXuat;
        }
        public virtual double TienSauGiamGia()
        {
            double giamGia = 0;
            double thang = (DateTime.Now - NgaySanXuat).Days / 30;
            if (thang >= 12)
                giamGia = 0.1;
            else if (thang >= 9)
                giamGia = 0.05;
            else
                giamGia = 0.03;
            return GiaBan * (1 - giamGia);
        }
    }
}
