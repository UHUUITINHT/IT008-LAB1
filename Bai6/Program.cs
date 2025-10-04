using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Bai6
{
    internal class Program
    {
        static Random rand = new Random();
        static void PrintMatrix(int[,] a)
        {
            if (a.GetLength(0) == 0 || a.GetLength(1) == 0)
            {
                Console.WriteLine("Ma tran rong!");
                return;
            }
            int n = a.GetLength(0), m = a.GetLength(1);
            for (int i=0; i<n; i++)
            {
                for (int j = 0; j < m; j++)
                    Console.Write(a[i, j] + " ");
                Console.WriteLine();
            }
        }
        static int MaxElement(int[,] a)
        {
            if (a == null || a.GetLength(0) == 0 || a.GetLength(1) == 0)
                throw new InvalidOperationException("Ma tran rong!");
            int n = a.GetLength(0), m = a.GetLength(1);
            int max = a[0, 0];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    if (a[i, j] > max) max = a[i, j];
            return max;
        }
        static int MinElement(int[,] a)
        {
            if (a == null || a.GetLength(0) == 0 || a.GetLength(1) == 0)
                throw new InvalidOperationException("Ma tran rong!");
            int n = a.GetLength(0), m = a.GetLength(1);
            int min = a[0, 0];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    if (a[i, j] < min) min = a[i, j];
            return min;
        }
        static int RowWithMaxSum(int[,] a)
        {
            int n = a.GetLength(0), m = a.GetLength(1);
            if (n == 0 || m == 0) return -1;
            int maxSum = int.MinValue, rowIndex = 0;
            for(int i =0; i<n; i++)
            {
                int sum = 0;
                for (int j = 0; j < m; j++)
                    sum = sum + a[i, j];
                if(sum > maxSum)
                {
                    maxSum = sum;
                    rowIndex = i;
                }
            }
            return rowIndex;
        }
        static bool IsPrime (int x)
        {
            if (x < 2) return false;
            for (int i = 2; i <= Math.Sqrt(x); i++)
                if (x % i == 0) return false;
            return true;
        }
        static int SumNonPrime(int[,] a)
        {
            int n = a.GetLength(0), m = a.GetLength(1);
            int sum = 0;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    if (!IsPrime(a[i, j]))
                        sum = sum + a[i, j];
            return sum;
        }
        static int[,] DeleteRow(int[,] a, int k)
        {
            int n = a.GetLength(0), m = a.GetLength(1);
            if (k < 0 || k >= n) return a;
            if (n - 1 == 0) return new int[0, m];
            int[,] result = new int[n - 1, m];
            int r = 0;
            for (int i=0; i<n; i++)
            {
                if (i == k) continue;
                for (int j = 0; j < m; j++)
                    result[r, j] = a[i, j];
                r++;
            }
            return result;
        }
        static int[,] DeleteColWithMax(int[,] a)
        {
            if (a.GetLength(0) == 0 || a.GetLength(1) == 0)
                return a;
            int n = a.GetLength(0), m = a.GetLength(1);
            int max = MaxElement(a);
            int colIndex = -1;
            for (int j = 0; j < m; j++)
                for (int i = 0; i < n; i++)
                    if (a[i, j] == max)
                    {
                        colIndex = j;
                        break;
                    }
            if (colIndex == -1) return a;
            if (m - 1 == 0) return new int[n, 0];
            int[,] result = new int[n, m - 1];
            for (int i = 0; i < n; i++)
            {
                int c = 0;
                for (int j = 0; j < m; j++)
                {
                    if (j == colIndex) continue;
                    result[i, c] = a[i, j];
                    c++;
                }
            }
            return result;


        }
        static void Main(string[] args)
        {
            Console.Write("Nhap so dong n: ");
            int n = int.Parse(Console.ReadLine());
            Console.Write("Nhap so hang m: ");
            int m = int.Parse(Console.ReadLine());
            int[,] matrix = new int[n, m];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    matrix[i, j] = rand.Next(1, 100);
            Console.WriteLine("Ma tran ban dau la: ");
            PrintMatrix(matrix);
            Console.WriteLine("Phan tu lon nhat: " + MaxElement(matrix));
            Console.WriteLine("Phan tu nho nhat: " + MinElement(matrix));
            int rowMaxSum = RowWithMaxSum(matrix);
            Console.WriteLine("Dong co tong lon nhat: " + rowMaxSum);
            Console.WriteLine("Tong cac so khong phai so nguyen to: " + SumNonPrime(matrix));
            Console.Write("Nhap dong k can xoa: ");
            int k = int.Parse(Console.ReadLine());
            matrix = DeleteRow(matrix, k);
            Console.WriteLine("Ma tran sau khi xoa dong " + k + " la: "); 
            PrintMatrix(matrix);
            matrix = DeleteColWithMax(matrix);
            Console.WriteLine("Ma tran sau khi xoa cot chua phan tu lon nhat: ");
            PrintMatrix(matrix);
         

        }
    }
}
