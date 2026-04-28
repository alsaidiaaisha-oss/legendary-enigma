using System;

namespace project01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=============================");
            Console.WriteLine("Hello in Calculator App");
            Console.WriteLine("=============================");

            int fnum1;
            int Snum1;

            Console.WriteLine("Please Enter first Number");

            while (!int.TryParse(Console.ReadLine(), out fnum1))
            {
                Console.WriteLine("Invalid Number, Try Again:");
            }

            Console.WriteLine("=============================");

            Console.WriteLine("Please Enter second Number");

            while (!int.TryParse(Console.ReadLine(), out Snum1))
            {
                Console.WriteLine("Invalid Number, Try Again:");
            }

            Console.WriteLine("=============================");
            Console.WriteLine("please Choose an Operation");
            Console.WriteLine("+, -, *, /");

            char Operation = Convert.ToChar(Console.ReadLine());

            if (Operation == '+')
            {
                Console.WriteLine($"{fnum1} + {Snum1} = {fnum1 + Snum1}");
            }

            else if (Operation == '-')
            {
                Console.WriteLine($"{fnum1} - {Snum1} = {fnum1 - Snum1}");
            }

            else if (Operation == '*')
            {
                Console.WriteLine($"{fnum1} * {Snum1} = {fnum1 * Snum1}");
            }

            else if (Operation == '/')
            {
                if (Snum1 != 0)
                {
                    Console.WriteLine($"{fnum1} / {Snum1} = {fnum1 / Snum1}");
                }

                else
                {
                    Console.WriteLine("Cannot divide by zero");
                }
            }

            else
            {
                Console.WriteLine("Invalid Operation");
            }

            Console.ReadLine();
        }
    }
}