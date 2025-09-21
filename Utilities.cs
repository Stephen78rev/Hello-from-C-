using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BethanysPieShopHRM
{
    internal class Utilities
    {
        public static double AddTwoNumbers(int a, int b)
        {
            return a + b;
        }

        public static double SubtractTwoNumbers(int a, int b)
        {
            return a - b;
        }
        public static double MultiplyTwoNumbers(int a, int b)
        {
            return a * b;
        }
        public static double DivideTwoNumbers(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero");
            }
            return a / b;
        }
        public static double SelectNumbers(int a)
        {
            Console.WriteLine("please enter a number: ");
            int firstNumber = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("please enter a second number: ");
            int secondNumber = Convert.ToInt32(Console.ReadLine());

            double result = 0;

            if (a == 1)
            {
                result = AddTwoNumbers(firstNumber, secondNumber);
            }
            else if (a == 2)
            {
                result = SubtractTwoNumbers(firstNumber, secondNumber);
            }
            else if (a == 3)
            {
                result = MultiplyTwoNumbers(firstNumber, secondNumber);
            }
            else if (a == 4)
            {
                result = DivideTwoNumbers(firstNumber, secondNumber);
            }
            else
            {
                Console.WriteLine("Invalid operation selected.");
                return double.NaN;
            }

            Console.WriteLine("The answer is...");
            Console.WriteLine(result);
            Console.WriteLine("Press Enter to return");
            
            var userSelection2 = Console.ReadLine();
            return result;
        }

    }

}

