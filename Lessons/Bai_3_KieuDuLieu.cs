using System;
using System.Collections.Generic;
using System.Text;
public class Bai3
{
    enum nhietDoCuaNuoc : int
    {
        doDongDa = 0,
        doNguoi = 20,
        doAm = 40,
        doNong = 60,
        doSoi = 100
    }
    public static void Run() { 
        nhietDoCuaNuoc nhietDo = nhietDoCuaNuoc.doNguoi;
        Console.WriteLine($"Ten = {nhietDo}");
        Console.WriteLine($"Gia tri: {(int)nhietDo}");
    }
}

