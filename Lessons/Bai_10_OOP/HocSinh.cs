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
        // Encapsulation (đóng gói) là nguyên lý che giấu dữ liệu bên trong class
        // và chỉ cho phép truy cập thông qua các phương thức được định nghĩa
        public String HoTen
        {
            get;
            set;
        }
        public int Tuoi
        {
            get { return tuoi; }
            set
            {
                if(value > 0 && value <= 100)
                {
                    tuoi = value;
                }
            }
        }
        public double DiemTB
        {
            get { return diemTB; }
            set
            {
                if(value >= 0 && value <= 10)
                {
                    diemTB = value;
                }
            }
        }


        // Properties ( thuộc tính ) 
        // cung cấp cách thức linh hoạt để đọc,
        // ghi hoặc tính toán giá trị của các Trường riêng tư
        /*public String HoTen;
        public int Tuoi;
        public double DiemTB;*/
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

        // Method ToString: là phương thức được kế thừa từ class obj 
        // được sử dụng để trả về chuỗi mô tả đối tượng
        public override string ToString()
        {
            return $"Ho ten: {HoTen} | Tuoi: {Tuoi} | Diem trung binh: {DiemTB} | Xep loai: {xepLoai()}";
        }
    }
}
