using System;
using System.Collections.Generic;
using System.Text;

namespace C__Visual_Studio.Lessons.Bai_11_QuanLySinhVien;

class Bai11
{
    public static void Run()
    {
        SinhVien sv = new SinhVien();
        int op;
        do
        {
            Console.Write("Nhap: 0 = Ket thuc chuong trinh | 1 = Nhap sinh vien | 2 = Hien thi thong tin ==> "); op = int.Parse(Console.ReadLine());
            switch(op)
            {
                case 0: break;
                case 1:
                    {
                        Console.Write("Nhap MSSV: "); sv._maSV = Console.ReadLine()!;
                        Console.Write("Nhap ho ten: "); sv._hoTen = Console.ReadLine()!;
                        Console.Write("Nhap nam sinh: "); sv._namSinh = int.Parse(Console.ReadLine()!);
                        Console.Write("Nhap diem toan: "); sv._diemToan = int.Parse(Console.ReadLine()!);
                        Console.Write("Nhap diem ly: "); sv._diemLy = int.Parse(Console.ReadLine()!);
                        Console.Write("Nhap diem hoa: "); sv._diemHoa = int.Parse(Console.ReadLine()!);
                        break;
                    }
                case 2: Console.WriteLine(sv.ToString()); break;
                default: Console.WriteLine("Chi nhap tu 0 --> 3"); return;
            }
        } while(op != 0);
    }
}