using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai3
{
    internal class Program
    {
        static bool namNhuan (int year)
        {
            return (year % 400 == 0) || (year % 4 == 0 && year % 100 != 0);
        }
        static bool IsValidDate (int day, int month, int year)
        {
            if (year < 1) return false;
            if (month < 1 || month > 12) return false;
            int[] daysInMonth = { 0, 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            if (month == 2 && namNhuan(year))
            {
                return day >= 1 && day <= 29;
            }
            return day >= 1 && day <= daysInMonth[month];
        }
        static void Main(string[] args)
        {
            Console.Write("Nhap ngay: ");
            int day = int.Parse(Console.ReadLine());
            Console.Write("Nhap thang: ");
            int month = int.Parse(Console.ReadLine());
            Console.Write("Nhap nam: ");
            int year = int.Parse(Console.ReadLine());
            if (IsValidDate(day, month, year))
                Console.WriteLine("Ngay thang nam hop le.");
            else
                Console.WriteLine("Ngay thang nam khong hop le.");


        }
    }
}
