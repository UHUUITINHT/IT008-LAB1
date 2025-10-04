using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai4
{
    internal class Program
    {
        static bool namNhuan (int year)
        {
            return (year % 400 == 0) || (year % 4 == 0 && year % 100 != 0);
        }
        static int Getday (int month, int year)
        {
            int[] daysInMonth = { 0, 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            if (month < 1 || month > 12 || year < 1)
                return -1;
            if (month == 2 && namNhuan(year))
                return 29;
            return daysInMonth[month];
        }
        static void Main(string[] args)
        {
            Console.Write("Nhap thang: ");
            int month = int.Parse(Console.ReadLine());
            Console.Write("Nhap nam: ");
            int year = int.Parse(Console.ReadLine());
            int day = Getday(month, year);
            if (day == -1)
                Console.WriteLine("Du lieu khong hop le!");
            else
                Console.WriteLine("Thang {0} nam {1} co {2} ngay.", month, year, day);
        }
    }
}
