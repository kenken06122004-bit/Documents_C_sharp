using System;
using System.Collections.Generic;
using System.Text;
public class Bai5
{
    public static void Run()
    {
        int i = 1;

        while (i <= 10)
        {
            Console.Write(i + " ");
            i++;
        }

        Console.WriteLine("\n=====================");

        for (int j = 1; j <= 10; j++)
        {
            Console.Write(j + " ");
        }

        Console.WriteLine("\n=====================");

        for (int k = 1; k <= 10; k++, Console.Write(k + " ")) ;
        // Code chạy từ trái sang phải nên kết quả sẽ khác với các vòng trên, lúc đầu 
        // nó bằng 1 chạy qua và gặp k++ tăng lên thành 2 sau đó mới in ra

        Console.WriteLine("\n=====================");

        int[] a = new int[5] { 2, 4, 6, 8, 10 };
        foreach (int x in a)
        {
            Console.Write(x + " ");
        }
        // foreach giúp chúng ta duyệt qua từng phần tử. Trong đó x là đại diện từng phần tử trong mảng a
    }
}
