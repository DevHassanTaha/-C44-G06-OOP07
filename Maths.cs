using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp10
{
    public static class Maths
    {
        public static int operationCount = 0;
        public static double Add(double a, double b)
        {
            operationCount++;
            Console.WriteLine($"{a + b}");
            return a + b;
        }
        public static double Subtract(double a, double b)
        {
            operationCount++;
            Console.WriteLine($"{a - b}");
            return a - b;
        }
        public static double Multiply(double a, double b)
        {
            operationCount++;
            Console.WriteLine($"{a * b}");
            return a * b;
        }
        public static double Divide(double a, double b)
        {
            operationCount++;
            if (b == 0)
            {
                Console.WriteLine("Cannot divide by zero.");
            }
            Console.WriteLine($"{a / b}");
            return a / b;
        }
        public static double Power(double a, int b)
        {
            double result = 1;
            operationCount++;
            if (b > 0)
            {
                for (int i = 1; i <= b; i++)
                {
                    result *= a;
                }
            }
            else if (b < 0)
            {
                for (int i = -1; i >= b; i--)
                {
                    result *= a;
                }
                result = 1 / result;
            }
            else
            {
                result = 1;
            }
            Console.WriteLine($"{result}");
            return result;
        }
        public static double Average(double[] numbers)
        {
            operationCount++;
            if (numbers.Length == 0)
            {
                Console.WriteLine("Cannot calculate average of an empty array.");
                return 0;
            }
            double sum = 0;
            foreach (var number in numbers)
            {
                sum += number;
            }
            Console.WriteLine($"{sum / numbers.Length}");
            return sum / numbers.Length;


        }
        public static void ShowOperationCount()
        {
            Console.WriteLine($"{operationCount}");
        }
    }
}
