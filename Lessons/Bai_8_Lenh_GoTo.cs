using System;
using System.Collections.Generic;
using System.Text;
public class Bai8
{
    public static void Run()
    {
        int a; Console.Write("Nhap a = "); a = int.Parse(Console.ReadLine());
        int b; Console.Write("Nhap b = "); b = int.Parse(Console.ReadLine());
        L1: // nếu bên dưới vào default thì sẽ quay lại ở đây
        Console.Write("Nhap: 1 = Tong | 2 = Hieu | 3 = Tich | 4 = Thuong ==> Nhap lua chon: ");
        int option; option = int.Parse(Console.ReadLine());
        switch (option)
        {
            case 1: Console.WriteLine($"Tong la: {a + b}"); break;
            case 2: Console.WriteLine($"Hieu la: {a - b}"); break;
            case 3: Console.WriteLine($"Tich la: {a * b}"); break;
            case 4: Console.WriteLine($"Thuong la: {a / b}"); break;
            default:
                {
                    Console.WriteLine("Nhap sai vui long nhap lai");
                    goto L1; // Tạo điểm sẽ quay về lại
                }
        }
    }
}