<<<<<<< HEAD
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuniCodi
{
    class Program
    {

        static void Main(string[] args)
        {
            int a = 6;
            int b = 10;
            HoanDoi(ref a, ref b);

            PhanTichSo(423, out int tram, out int chuc, out int donVi);

            TinhToan(10, 3, out int tong, out int hieu, out int tich, out double thuong);   


        }
        static void HoanDoi(ref int a, ref int b)
        {
            int temp;
            temp = a;
            a = b;
            b = temp;
            Console.WriteLine("a = {0}, b = {1}", a, b);
        }
        static void PhanTichSo(int so, out int tram, out int chuc, out int donVi)
        {
            tram = chuc = donVi = 0;
           try
            {
                if (so < 1 || so > 999)
                {
                    throw new Exception("So khong hop le");
                }
                tram = so / 100;
                chuc = (so % 100) / 10;
                donVi = so % 10;
                Console.WriteLine("Tram: {0}, Chuc: {1}, Don vi: {2}", tram, chuc, donVi);
            } 
            catch (Exception ex)
            {
                Console.WriteLine("Vui long nhap so tu 1 den 999");
            }
                

        }
        static void TinhToan(int a, int b, out int tong, out int hieu, out int tich, out double thuong)
        {
            tong = hieu = tich = 0;
            thuong = 0.0;
            try
            {
                tong = a + b;
                hieu = a - b;
                tich = a * b;
                thuong = (double)a / b;
                Console.WriteLine("Tong: {0}, Hieu: {1}, Tich: {2}, Thuong:{3}", tong, hieu, tich, thuong);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Vui long nhap vao 2 so int");
            }

        }
    }
}
=======
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuniCodi
{
    class Program
    {

        static void Main(string[] args)
        {
            int a = 6;
            int b = 10;
            HoanDoi(ref a, ref b);

            PhanTichSo(423, out int tram, out int chuc, out int donVi);

            TinhToan(10, 3, out int tong, out int hieu, out int tich, out double thuong);   


        }
        static void HoanDoi(ref int a, ref int b)
        {
            int temp;
            temp = a;
            a = b;
            b = temp;
            Console.WriteLine("a = {0}, b = {1}", a, b);
        }
        static void PhanTichSo(int so, out int tram, out int chuc, out int donVi)
        {
            tram = chuc = donVi = 0;
           try
            {
                if (so < 1 || so > 999)
                {
                    throw new Exception("So khong hop le");
                }
                tram = so / 100;
                chuc = (so % 100) / 10;
                donVi = so % 10;
                Console.WriteLine("Tram: {0}, Chuc: {1}, Don vi: {2}", tram, chuc, donVi);
            } 
            catch (Exception ex)
            {
                Console.WriteLine("Vui long nhap so tu 1 den 999");
            }
                

        }
        static void TinhToan(int a, int b, out int tong, out int hieu, out int tich, out double thuong)
        {
            tong = hieu = tich = 0;
            thuong = 0.0;
            try
            {
                tong = a + b;
                hieu = a - b;
                tich = a * b;
                thuong = (double)a / b;
                Console.WriteLine("Tong: {0}, Hieu: {1}, Tich: {2}, Thuong:{3}", tong, hieu, tich, thuong);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Vui long nhap vao 2 so int");
            }

        }
    }
}
>>>>>>> 2a6738d3e5cef26dcbff11b4ad8c537bf5e259f9
