using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap ngay:");
            int day = int.Parse(Console.ReadLine());
            Console.Write("Nhap thang:");
            int month = int.Parse(Console.ReadLine());
            Console.Write("Nhap nam:");
            int year = int.Parse(Console.ReadLine());
            try
            {
                DateTime date = new DateTime(year, month, day);
                DayOfWeek thu = date.DayOfWeek;
                Console.WriteLine("Ngay {0}/{1}/{2} la {3}", day, month, year, thu);
            }
            catch
            {
                Console.WriteLine("Ngay thang nam khong hop le!");
            }

        }
    }
}
