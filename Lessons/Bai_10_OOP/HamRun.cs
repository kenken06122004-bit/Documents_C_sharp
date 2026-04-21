using System;
using System.Collections.Generic;
using System.Text;

namespace C__Visual_Studio.Lessons.Bai_10_OOP
{
    public class Bai10
    {
        public static void Run()
        {
            HocSinh hocSinh = new HocSinh();
            /*hocSinh.HoTen = "Nguyen Van Phi";
            hocSinh.Tuoi = 22;
            hocSinh.DiemTB = 9.5;

            hocSinh.HienThiThongTin();*/

            /*HocSinh[] danhSach = new HocSinh[10];
            for (int i = 0; i < danhSach.Length; i++)
            {
                danhSach[i] = new HocSinh();
                hocSinh.HoTen = "Nguyen Van " + i;
                hocSinh.Tuoi = 22;
                hocSinh.DiemTB = i;
                hocSinh.HienThiThongTin();

            }*/

            HocSinh hs = new HocSinh("Nguyen Van Phi", 22, 10);
            Console.WriteLine($"Ten: {hs.HoTen} | Tuoi: {hs.Tuoi} | Diem TB: {hs.DiemTB} | Xep loai: {hs.xepLoai()}");
        }
    }
}
