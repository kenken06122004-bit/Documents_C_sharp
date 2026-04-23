using System;
using System.Collections.Generic;
using System.Text;

namespace C__Visual_Studio.Lessons.BaI_12_QuanLyNhanVien
{
   class NhanVien
    {
        private string _maNV;
        private string _hoten;
        private bool _gioiTinh;
        private int _namSinh;
        private int _luongCB;
        private int _soNgayLam;

        public NhanVien()
        {
            
        }
        public NhanVien(string maNV, string hoten, int namSinh, int luongCB, int soNgayLam)
        {
            MaNV = maNV;
            Hoten = hoten;
            NamSinh = namSinh;
            LuongCB = luongCB;
            SoNgayLam = soNgayLam;
        }

        public string MaNV
        {
            get { return _maNV; }
            set
            {
                if(value.Length >= 10)
                {
                    _maNV = value;
                }
            }
        }
        public string Hoten
        {
            get { return  _hoten; }
            set
            {
                if( value.Length >= 10)
                {
                    _maNV = value;
                }
            }
        }
        public int NamSinh
        {
            get { return  _namSinh; } 
            set
            {
                if(value >= 1990 && value <= 2009)
                {
                    _namSinh = value;
                }
            }
        }
        public int LuongCB
        {
            get { return _luongCB; }
            set
            {
                if(value >= 30000 && value <= 100000)
                {
                    _luongCB = value;
                }
            }
        }
        public int SoNgayLam
        {
            get { return _soNgayLam; }
            set
            {
                if(value > 0)
                {
                    _soNgayLam = value;
                }
            }
        }
        public override string ToString()
        {
            return $"Ma nhan vien: {MaNV} | Ten nhan vien: {Hoten} | Nam sinh: {NamSinh} | Luong co ban: {LuongCB} | So ngay lam viec: {SoNgayLam}";
        }
        public int tinhLuong()
        {
            if(SoNgayLam >= 25)
            {
                return (SoNgayLam * LuongCB) + 20000;
            }
            return SoNgayLam * LuongCB;
        }
    }
}
