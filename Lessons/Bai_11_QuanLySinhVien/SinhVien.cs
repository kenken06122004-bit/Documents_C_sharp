using System;
using System.Collections.Generic;
using System.Text;

namespace C__Visual_Studio.Lessons.Bai_11_QuanLySinhVien;

class SinhVien
{
    private string maSV;
    private string hoTen;
    private int namSinh;
    private double diemToan, diemLy, diemHoa;

    // Properties + getter + setter:
    public string _maSV
    {
        get { return maSV; }
        set
        {
            if(value.Length == 10)
            {
                maSV = value;
            }
        }
    }
    public string _hoTen
    {
        get { return hoTen; }
        set
        {
            if(value.Length >= 3 && value.Length <= 250)
            {
                hoTen = value;
            }
        }
    }
    public int _namSinh
    {
        get { return  namSinh; }
        set
        {
            if(value >= 1900 && value <= 2025)
            {
                namSinh = value;
            }
        }
    }
    public double _diemToan
    {
        get { return diemToan; } 
        set
        {
            if( value >= 0 && value <= 10)
            {
                diemToan = value;
            }
        }
    }
    public double _diemLy
    {
        get { return diemLy; }
        set
        {
            if( value >= 0 && value < 10 )
            {
                diemLy = value;
            }
        }
    }
    public double _diemHoa
    {
        get { return diemHoa; }
        set
        {
            if(value >= 0 && value < 10 )
            {
                diemHoa = value;
            }
        }
    }

    // Constructer:
    public SinhVien()
    {
        maSV = "";
        hoTen = "";
        namSinh = 0;
        diemToan = 0;
        diemLy = 0;
        diemHoa = 0;
    }

    public SinhVien(string maSV, string hoTen, int namSinh, double diemToan, double diemLy, double diemHoa)
    {
        _maSV = maSV;
        _hoTen = hoTen;
        _namSinh = namSinh;
        _diemToan = diemToan;
        _diemLy = diemLy;
        _diemHoa = diemHoa;
    }

    // Methods:
    public double tinhDiemTB()
    {
        return (diemToan + diemLy + diemHoa) / 3;
    }
    public string xepLoai()
    {
        if (tinhDiemTB() >= 8) return "Gioi";
        else if (tinhDiemTB() >= 7) return "Kha";
        else if (tinhDiemTB() >= 5) return "Trung binh";
        else return "Yeu";
    }

    // ToString:
    public override string ToString()
    {
        return $"MSSV: {maSV} | Ten: {hoTen} | Nam sinh: {namSinh} | Diem Toan: {diemToan} | Diem ly: {diemLy} | Diem hoa: {diemHoa} | Diem trung binh: {tinhDiemTB()} | Xep loai: {xepLoai()}";
    }
}