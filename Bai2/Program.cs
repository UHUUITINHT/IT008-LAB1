using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai2
{
    internal class Program
    {
        static bool laSNT (int x)
        {
            if (x < 2)
                return false;
            for (int i = 2; i <= Math.Sqrt(x); i++)
                if (x % i == 0)
                    return false;
            return true;
        }
        static void Main(string[] args)
        {
            Console.Write("Nhap so nguyen duong n: ");
            int n = int.Parse(Console.ReadLine());
            int sum = 0;
            for (int i = 2; i < n; i++)
            {
                if (laSNT(i))
                    sum += i;
            }
            Console.WriteLine("Tong cac so nguyen to nho hon {0} la: {1}", n, sum);
        }
    }
}
