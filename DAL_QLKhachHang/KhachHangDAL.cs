using DTO_QLKhachHang;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace DAL_QLKhachHang
{
    public class KhachHangDAL
    {
        private List<KhachHangDTO> lstKH;
        public List<KhachHangDTO> LSTKH
        {
            get { return lstKH; }
            set { lstKH = value; }
        }
        public KhachHangDAL()
        {
            LSTKH=new List<KhachHangDTO>();
        }
        public KhachHangDAL(List<KhachHangDTO> lstKH)
        {
            LSTKH=lstKH;
        }
        public void DocDS()
        {
            XmlDocument doc = new XmlDocument();
            doc.Load("..\\..\\DSSanPham.xml");
            XmlNodeList dskh = doc.SelectNodes("/QLKH/KhachHang");
            foreach (XmlNode node in dskh)
            {
                string maKH = node["MaKH"].InnerText;
                string tenKH = node["TenKH"].InnerText;
                string sdt = node["SDT"].InnerText;

                List<SanPhamDTO> dsSP = new List<SanPhamDTO>();
                XmlNodeList dssp = node.SelectNodes("DSSanPham/SanPham");
                foreach (XmlNode node1 in dssp)
                {
                    SanPhamDTO sanpham;
                    int loai = int.Parse(node1.Attributes["loai"].Value);
                    string maSP = node1["MaSP"].InnerText;
                    string tenSP = node1["TenSP"].InnerText;
                    double trongLuong = double.Parse(node1["TrongLuong"].InnerText);
                    double giaBan = double.Parse(node1["GiaBan"].InnerText);
                    string xuatXu = node1["XuatXu"].InnerText;
                    DateTime ngaySX = DateTime.Parse(node1["NgaySanXuat"].InnerText);
                    if (loai == 1)
                    {
                        sanpham = new SPChamSocDaDTO(maSP,tenSP,trongLuong,giaBan,xuatXu,ngaySX);
                    }
                    else if (loai == 2)
                    {
                        sanpham = new SPTrangDiemDTO(maSP, tenSP, trongLuong, giaBan, xuatXu, ngaySX);
                    }
                    else
                    {
                        sanpham = new SPChongNangDTO(maSP, tenSP, trongLuong, giaBan, xuatXu, ngaySX);
                    }
                    dsSP.Add(sanpham);
                }
                KhachHangDTO kh=new KhachHangDTO(maKH,tenKH,sdt,dsSP);
                lstKH.Add(kh);            
            }
            
        }
    }
}
