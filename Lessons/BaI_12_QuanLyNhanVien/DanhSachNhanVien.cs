using System;
using System.Collections.Generic;
using System.Text;

namespace C__Visual_Studio.Lessons.BaI_12_QuanLyNhanVien
{
    class DanhSachNhanVien
    {
        List<NhanVien> ds = new List<NhanVien>();
        public void nhap()
        {
            while(true)
            {
                int op;
                Console.Write("Nhap: 0 = Thoat nhap | 1 = Nhap ==> "); op = int.Parse(Console.ReadLine()!);
                if (op == 0) break;
                else if (op == 1)
                {
                    NhanVien nv = new NhanVien();
                    Console.WriteLine("==============================================");
                    Console.Write("Nhap ma nhan vien: "); nv.MaNV = Console.ReadLine()!;
                    Console.Write("Nhap ten nhan vien: "); nv.Hoten = Console.ReadLine()!;
                    Console.Write("Nhap nam sinh: "); nv.NamSinh = int.Parse(Console.ReadLine()!);
                    Console.Write("Nhap luong co ban: "); nv.LuongCB = int.Parse(Console.ReadLine()!);
                    Console.Write("Nhap so ngay lam: "); nv.SoNgayLam = int.Parse(Console.ReadLine()!);
                    ds.Add(nv);
                }
                else Console.WriteLine("Chi duoc nhap 0 hoac 1");
            }
        }
        public void xuat()
        {
            if (ds.Count == 0)
            {
                Console.WriteLine("Danh sach rong. Khong the thuc hien");
                return;
            }
            foreach (NhanVien x in ds)
            {
                Console.WriteLine(x.ToString());
            }
        }
        public void maxLuongNhanVien()
        {
            if(ds.Count == 0)
            {
                Console.WriteLine("Danh sach rong. Khong the thuc hien");
                return;
            }
            int maxLuong = 0;
            foreach(NhanVien x in ds)
            {
                if(x.tinhLuong() > maxLuong)
                {
                    maxLuong = x.tinhLuong();
                }
            }
            foreach(NhanVien x in ds)
            {
                if(x.tinhLuong() == maxLuong)
                {
                    Console.WriteLine(x.ToString());
                }
            }
        }
    }
}
