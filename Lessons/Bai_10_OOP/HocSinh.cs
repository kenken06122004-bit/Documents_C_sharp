using System;
using System.Collections.Generic;
using System.Text;

namespace C__Visual_Studio.Lessons.Bai_10_OOP
{
    public class HocSinh
    {
        // Trường dữ liệu là các biến được khai báo trực tiếp trong class để lưu trữ dữ liệu 
        private String hoTen;
        private int tuoi;
        private double diemTB;
        // Properties ( thuộc tính ) 
        // cung cấp cách thức linh hoạt để đọc,
        // ghi hoặc tính toán giá trị của các Trường riêng tư
        public String HoTen;
        public int Tuoi;
        public double DiemTB;
        public HocSinh()
        {
            HoTen = "No name";
            Tuoi = 0;
            DiemTB = 0;
        }
        public HocSinh(String hoTen, int tuoi, double diemTB)
        {
            HoTen = hoTen;
            Tuoi = tuoi;
            DiemTB = diemTB;
        }

        public void HienThiThongTin()
        {
            Console.WriteLine($"Ho ten: {HoTen} | Tuoi: {Tuoi} | Diem trung binh: {DiemTB} | Xep loai: {xepLoai()}");
        }

        public String xepLoai()
        {
            if (DiemTB >= 8)
            {
                return "Gioi";
            }
            else if (DiemTB >= 7)
            {
                return "Kha";
            }
            else if (DiemTB >= 5)
            {
                return "Trung binh";
            }
            else
            {
                return "Yeu";
            }
        }
    }
}
