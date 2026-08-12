using System;
using System.Collections.Generic;
using System.Text;
public class Bai4
{
    public static void Run()
    {
        // Cau lenh if-else:
        /*double a, b;
        Console.WriteLine("Giai phuong trinh bac nhat ax + b = 0");
        Console.WriteLine("=======================================");
        
        Console.Write("Nhap gia tri a = ");
        a = double.Parse(Console.ReadLine());
        
        Console.Write("Nhap gia tri b = ");
        b = double.Parse(Console.ReadLine());
        
        if(a == 0)
        {
            if(b == 0)
            {
                Console.WriteLine("Phuong trinh co vo so nghiem");
            } else 
            {
            Console.WriteLine("Phuong trinh vo nghiem");
            }
        } else
        {
            Console.WriteLine($"Nghiem cua phuong trinh {a}x + {b} = 0 la: {-b/2}");
        }
        Console.WriteLine("Nhan phim bat ki de thoat");
        Console.ReadLine()!;*/

        // Cau lenh switch-case:
        int month, year, day;
        /*if(month <= 0 || month > 12)
        {
            Console.WriteLine("Thang khong hop le");
            return;
        } */
        do
        {
            Console.Write("Nhap vao so thang: ");
            month = int.Parse(Console.ReadLine()!);
            if (month <= 0 || month > 12)
            {
                Console.WriteLine("Thanh khong hop le.");
            }
        } while (month < 1 || month > 12);
        Console.Write("Nhap vao so nam: ");
        year = int.Parse(Console.ReadLine()!);
        switch (month)
        {
            case 1:
            case 3:
            case 5:
            case 7:
            case 8:
            case 10:
            case 12:
                day = 31;
                break;
            case 4:
            case 6:
            case 9:
            case 11:
                day = 30;
                break;
            case 2:
                {
                    if (kiemTraNamNhuan(year))
                    {
                        day = 29;
                    }
                    else
                    {
                        day = 28;
                    }
                    break;
                }
            default: day = 0; break;
        }
        Console.WriteLine($"So ngay trong thang {month} nam {year} la: {day}");
        static bool kiemTraNamNhuan(int year)
        {
            return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
        }
    }
}
