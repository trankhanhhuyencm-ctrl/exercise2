using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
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
            //7. Arithmetic Operations
            Console.Write("Nhập số đầu tiên: ");
            int k = int.Parse(Console.ReadLine());
            Console.Write("Nhập số thứ hai: ");
            int h = int.Parse(Console.ReadLine());
            Console.WriteLine($"{k} + {h} = {k + h}");
            Console.WriteLine($"{k} - {h} = {k - h}");
            Console.WriteLine($"{k} x {h} = {k * h}");
            Console.WriteLine($"{k} : {h} = {k / h}");
            //5. Swap Two Numbers
            int temp = k;
            k = h;
            h = temp;
            Console.WriteLine("Sau khi chuyển đổi: ");
            Console.WriteLine("Số thứ nhất là: " +k);
            Console.WriteLine("Số thứ hai là: " +h);
            
            //6. Multiply Three Numbers
            Console.Write("Nhập số đầu tiên: ");
            int g = int.Parse(Console.ReadLine());
            Console.Write("Nhập số thứ hai: ");
            int e = int.Parse(Console.ReadLine());
            Console.Write("Nhập số thứ ba: ");
            int f = int.Parse(Console.ReadLine());
            Console.WriteLine($"{g} x {e} x {f} = {g * e * f}");
            //10.Specified Formula with Three Numbers
            Console.WriteLine($"Kết quả của ({g}+{e})*{f} = {(g + e) * f} và ({g}*{e})+({e}*{f}) = {(g*e)+(g*f)} ");
            //9. Average of Four Numbers
            Console.Write("Nhập số thứ tư: ");
            int l = int.Parse(Console.ReadLine());
            float sum = g + e + f + l;
            float average = sum / 4;
            Console.WriteLine($"Trung bình công của {g} , {e} , {f} , {l} là : {average}");
            //8. Multiplication Table
            Console.Write("Enter the number: ");
            int number = int.Parse(Console.ReadLine());
            for (int i = 1; i <= 10; i++) 
            {
                Console.WriteLine($"{number} * {i} = {number * i}");
            }
            //11. Print Age Message
            Console.Write("Enter your age: ");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine($"You look older than {age}");
            //12. Repeat Number in Rows
            Console.Write("Enter a digit: ");
            int digit = int.Parse(Console.ReadLine());
            Console.WriteLine("{0} {0} {0} {0}",digit);
            Console.WriteLine("{0}{0}{0}{0}", digit);
            Console.WriteLine("{0} {0} {0} {0}", digit);
            Console.WriteLine("{0}{0}{0}{0}", digit);
            //14. Celsius to Kelvin and Fahrenheit
            Console.Write("Enter the amount of celsius: ");
            float cel = float.Parse(Console.ReadLine());
            Console.WriteLine($"Kelvin = {cel * 273.15f}");
            Console.WriteLine($"Fahrenheit = {(cel *1.8f) + 32}  ");
            //15. Remove Character by Index
            Console.Write("Nhập kí tự: ");
            string kitu = Console.ReadLine();
            Console.Write("Xóa kí tự tại vị trí thứ: ");
            int xoa = int.Parse(Console.ReadLine());
            Console.WriteLine(kitu.Remove(xoa-1,1));
            //16.Swap First and Last Characters
            if (kitu.Length > 1)
            {
                string result = kitu[kitu.Length - 1] + kitu.Substring(1, kitu.Length - 2) + kitu[0];
                Console.WriteLine(result);
            }
            else
            { 
                Console.WriteLine(kitu);
            }
            //17. Add First Character to Front and Back
            Console.Write("Hãy viết một dòng gì đó: ");
            string str = Console.ReadLine();
            string rs = str[0] + str + str[0];
            Console.WriteLine(rs);
            //18. Check Positive and Negative Pair
            Console.Write("Nhập số nguyên thứ nhất: ");
            int a18 = int.Parse(Console.ReadLine());
            Console.Write("Nhập số nguyên thứ hai: ");
            int b18 = int.Parse(Console.ReadLine());
            bool result18 = (a18 < 0 && b18 > 0) || (a18 > 0 && b18 < 0);
            Console.WriteLine($"Kiểm tra có một số nguyên âm và một số nguyên dương là: {result18}");
            //27. Sum of Digits in Integer
            Console.Write("Input a number: ");
            int n = int.Parse(Console.ReadLine());
            int sum27 = 0;
            while (n != 0)
            {
                sum27 += n % 10;  // lấy chữ số cuối           
                n /= 10; // Bỏ chữ số cuối 
            }
            Console.WriteLine("Sum of the digits of the said integer: " + sum27);
            //30. Hexadecimal to Decimal
            Console.Write("Hexadecimal number: ");
            string hex = Console.ReadLine();

            int decimalNumber = Convert.ToInt32(hex, 16);

            Console.WriteLine("Convert to Decimal number: " + decimalNumber);
            //34. Check String Starts with Word
            Console.Write("Input a string: ");
            string str34 = Console.ReadLine();

            bool result34 = str34.StartsWith("Hello");

            Console.WriteLine("Trong câu bắt đầu bằng Hello là:" + result34);
        }
    }
    }
