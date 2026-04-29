using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exercise2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            //1. Print Hello and Name
            Console.WriteLine("Hello:");
            Console.WriteLine("Tran Khanh Huyen");
            //2. Sum of Two Numbers
            int a = 10;
            int b = 20;
            Console.WriteLine($"{a} + {b} = {a + b}");
            //3. Divide Two Numbers
            int c = 25;
            int d = 5;
            Console.WriteLine($"{c} : {d} = {c/d}");
            //4. Specified Operations Results
            Console.WriteLine(-1 + 4 * 6);
            Console.WriteLine((35 + 5) % 7);
            Console.WriteLine(14 + -4 * 6 / 11);
            Console.WriteLine(2 + 15 / 6 * 1 - 7 % 2);
            //5. Swap Two Numbers
            Console.WriteLine("Nhập số đầu tiên: ");
            int k = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số thứ hai: ");
            int h = int.Parse(Console.ReadLine());
            int temp = k;
            k = h;
            h = temp;
            Console.WriteLine("Sau khi chuyển đổi: ");
            Console.WriteLine("Số thứ nhất là: " +k);
            Console.WriteLine("Số thứ hai là: " +h);
            //6. Multiply Three Numbers
            Console.WriteLine("Nhập số đầu tiên: ");
            int g = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số thứ hai: ");
            int e = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số thứ ba: ");
            int f = int.Parse(Console.ReadLine());
            Console.WriteLine($"{g} x {e} x {f} = {g * e * f}");

        }
    }
    }
