using System;
using System.Collections.Generic;
using System.Text;
public class Bai6{
    public static void Run()
    {
        // Khai bao mang 1 chieu:
        int[] a = new int[5] { 1, 2, 3, 4, 5 };

        // Duyet mang 1 chieu:

        // Cach 1:
        for (int i = 0; i < a.Length; i++)
        {
            Console.Write(i + " ");
        }
        Console.WriteLine("\n==================");

        // Cach 2:
        foreach (int x in a)
        {
            Console.Write(x + " ");
        }


        // Khai bao mang 2 chieu:
        const int row = 4;
        const int colum = 3;
        int[,] e = new int[row, colum];
        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < colum; j++)
            {
                e[i, j] = i + j;
            }
        }

        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < colum; j++)
            {
                Console.Write(e[i, j] + " ");
            }
            Console.WriteLine();
        }
    }
}