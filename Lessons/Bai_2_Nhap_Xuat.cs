using System;
using System.Collections.Generic;
using System.Text;
public class Bai2
{
    public static void Run()
    {
        /*
        Kiểu dữ liệu tên biến
        tên biến: 
        - a...z A...Z
        - 0...9
        - _
        - Không bắt đầu bằng số
        */
        String tenHocSinh = "ABC"; // Kiểu dãy ký tự
        int tuoiHocSinh = 17; // Kiểu số nguyên
        char a = 'a'; // Kiểu dữ liệu chỉ nhận 1 ký tự
        bool b = true; // Chỉ nhận true hoặc false

        Console.WriteLine("Tuoi hoc sinh la: {0}", tuoiHocSinh);

        Console.Title = "Vi du su dung Console"; // Thiết lập tiêu đề cho project và chỉ hiển thị ra khi chạy
                                                 // trên ứng dụng độc lập chứ không thể hiện ra khi chúng ta chạy trên terminal

        //Console.ForegroundColor = ConsoleColor.Green;
        // Câu lệnh này giúp chúng ta đổi màu chữ in ra màn hình

        Console.WriteLine("Hello, toi la Nguyen Van Phi");

        //Console.ResetColor();
        // Câu lệnh giúp trả về màu mặc định

        //Console.BackgroundColor = ConsoleColor.Black
        // Câu lệnh này giúp chúng ta làm màu nền cho các dòng chữ (như bút 2light)

        Console.WriteLine("Nhap vao ho va ten: ");
        String hoVaTen = Console.ReadLine();
        // Lệnh nhập dữ liệu vào

        Console.ReadLine(); // Câu lệnh này giúp giữ màn hình khi chúng ta chạy trên ứng dụng độc lập
    }
}
