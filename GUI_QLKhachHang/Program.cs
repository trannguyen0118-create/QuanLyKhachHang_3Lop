using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI_QLKhachHang
{
    public class Program
    {
        static void Main(string[] args)
        {
            KhachHangGUI gui = new KhachHangGUI();
            int chon;
            do
            {
                Console.Clear();
                Console.WriteLine("========== QUAN LY KHACH HANG ==========");
                Console.WriteLine("1.  Hien thi danh sach khach hang");
                Console.WriteLine("2.  Hien thi danh sach san pham");
                Console.WriteLine("3.  Hien thi san pham cua khach hang");
                Console.WriteLine("4.  Them khach hang moi");
                Console.WriteLine("5.  Them san pham moi");
                Console.WriteLine("6.  Loc san pham gia tren 300.000");
                Console.WriteLine("7.  Loc san pham trang điem");
                Console.WriteLine("8.  Tim san pham theo xuat xu");
                Console.WriteLine("9.  Xem khach hang mua nhieu tien nhat");
                Console.WriteLine("10. Cap nhat gia trang diem");
                Console.WriteLine("11. Khach hang mua nhieu hon 3 san pham");
                Console.WriteLine("12. San pham co ngay SX tren 3 thang");
                Console.WriteLine("0.  Thoát");
                Console.WriteLine("========================================");
                Console.Write("Nhap lua chon: ");

                if (!int.TryParse(Console.ReadLine(), out chon))
                {
                    Console.WriteLine("Vui long nhap so trong chuong trinh!");
                    Console.ReadKey();
                    continue;
                }

                switch (chon)
                {
                    case 1:
                        gui.HienThiDSKhachHang();
                        break;
                    case 2:
                        gui.HienThiDSSanPham();
                        break;
                    case 3:
                        Console.Write("\nNhap ma KH can xem: ");
                        string maKH = Console.ReadLine();
                        gui.HienThiDSSanPham(maKH);
                        break;
                    case 4:
                        gui.ThemKhachHang();
                        break;
                    case 5:
                        gui.ThemSanPham();
                        break;
                    case 6:
                        gui.LocSPGiaTren300();
                        break;
                    case 7:
                        gui.LocSPTrangDiem();
                        break;
                    case 8:
                        gui.TimTheoXuatXu();
                        break;
                    case 9:
                        gui.XemKHMuaNhieuTienNhat();
                        break;
                    case 10:
                        gui.CapNhatGia();
                        break;
                    case 11:
                        gui.KhachHangMuaHon3SP();
                        break;
                    case 12:
                        gui.SPCoNgaySXTren3Thang();
                        break;
                    case 0:
                        Console.WriteLine("\nThoat chuong trinh...");
                        break;
                    default:
                        Console.WriteLine("Lua chon khong hop le!");
                        break;
                }

                if (chon != 0)
                {
                    Console.WriteLine("\nNhan phim bat ky đe tiep tuc...");
                    Console.ReadKey();
                }

            } while (chon != 0);
        }
    }
}
