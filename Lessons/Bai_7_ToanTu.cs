using System;
using System.Collections.Generic;
using System.Text;
public class Bai7
{
    public static void Run()
    {
        // Toan tu: + - * / %
        // ()
        // Toan tu gan: = , +=, -=, *=, /=, %=
        // Toan tu tang hoac giam: --, ++
        int a;
        Console.Write("Nhap gia tri a = "); a = int.Parse(Console.ReadLine());
        int b;
        Console.Write("Nhap gia tri b = "); b = int.Parse(Console.ReadLine());
        Console.WriteLine($"{a} + {b} = {a + b}");
        Console.WriteLine($"{a} - {b} = {a - b}");
        Console.WriteLine($"{a} * {b} = {a * b}");
        Console.WriteLine($"{a} / {b} = {a / b}");
        Console.WriteLine($"{a} % {b} = {a % b}");

        Console.WriteLine();

        // Toan tu logic: ==, >, <, >=, <=, !=
        int c = 5;
        int d = 6;
        Console.WriteLine($"c == d ==> {c == d}");
        Console.WriteLine($"c > d ==> {c > d}");
        Console.WriteLine($"c >= d ==> {c >= d}");
        Console.WriteLine($"c < d ==> {c < d}");
        Console.WriteLine($"c <= d ==> {c <= d}");
        Console.WriteLine($"c != d ==> {c != d}");

        Console.WriteLine();

        // Toan tu: && || !
        bool e = false;
        bool g = true;
        Console.WriteLine($"e && g = {e && g}"); // Nếu cả hai đều true, false thì trả về true, false. Ngược lại trả về false
        Console.WriteLine($"e || g = {e || g}"); // Nếu 1 trong 2 là true thì trả về true. Ngược lại cả 2 đều false thì trả về false
        Console.WriteLine($"!e = {!e}"); // Trả về phủ định lại của biến đó, ví dụ: phủ định của true là false
    }
}