using System;
using System.Collections.Generic;
using System.Text;

namespace C__Visual_Studio.Lessons.BaI_12_QuanLyNhanVien
{
    class Bai12
    {
        public static void Run()
        {
            DanhSachNhanVien ds = new DanhSachNhanVien();
            int op; 
            do
            {
                Console.Write("Nhap: 0 = Ket thuc chuong trinh | 1 = Nhap nhan vien | 2 = Xuat danh sach | 3 = Tim nhan vien co maxLuong ===> "); op = int.Parse(Console.ReadLine()!);
                switch(op)
                {
                    case 0: break;
                    case 1: ds.nhap(); break;
                    case 2: ds.xuat(); break;
                    case 3: ds.maxLuongNhanVien(); break;
                    default: Console.WriteLine("Chi nhap tu 0 den 3"); return;
                }
            } while (op != 0);
        }
    }
}
