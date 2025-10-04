using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Bai1
{ 

    internal class Program
    {
    static bool laSNT(int x)
    {
        if (x < 2) return false;
        for (int i = 2; i <= Math.Sqrt(x); i++)
        {
            if (x % i == 0) return false;
        }
        return true;

    }
    static bool laSCP(int x)
    {
        if (x < 0) return false;
        int k = (int)Math.Sqrt(x);
        return k * k == x;
    }
    static int tongSOLE(int[] arr)
    {
        int sum = 0;
        foreach (int x in arr)
        {
            if (x % 2 != 0)
                sum += x;
        }
        return sum;
    }
    static int demSNT(int[] arr)
    {
        int count = 0;
        foreach (int x in arr)
        {
            if (laSNT(x))
                count++;
        }
        return count;

    }
    static int demSCPNN(int[] arr)
    {
        int min = int.MaxValue;
        foreach (int x in arr)
        {
            if (laSCP(x) && x < min)
                min = x;
        }
        return (min == int.MaxValue) ? -1 : min;
    }
    static void Main(string[] args)
        {
            int n;
            do
            {
                Console.Write("Nhap so phan tu n: ");
                n = int.Parse(Console.ReadLine());
                if (n <= 0)
                {
                    Console.WriteLine("Gia tri n khong hop le, vui long nhap lai!");
                }
            } while (n <= 0);

            int[] arr = new int[n];
            Random rand = new Random();
            Console.WriteLine("Mang ngau nhien la:");
            for(int i=0; i<n; i++)
            {
                arr[i] = rand.Next(1, 201);
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();
            Console.WriteLine("Tong cac so le: " + tongSOLE(arr));
            Console.WriteLine("So luong so nguyen to: " + demSNT(arr));
            Console.WriteLine("So chinh phuong nho nhat la: " + demSCPNN(arr));

        }
    }
}

