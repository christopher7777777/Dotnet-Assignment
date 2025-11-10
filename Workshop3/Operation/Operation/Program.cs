using System;

namespace Operation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator cal = new Calculator();

            cal.Add(5, 2);
            cal.Subtract(10, 8);
            cal.Multiply(6, 6);
            cal.Divide(12, 2);
            

        }

        public class Calculator
        {
            public void Add(int a, int b)
            {
                Console.WriteLine("Sum: " + (a + b));
            }

            public void Subtract(int a, int b)
            {
                Console.WriteLine("Sub: " + (a - b));
            }

            public void Multiply(int a, int b)
            {
                Console.WriteLine("Multiple: " + (a * b));
            }

            public void Divide(int a, int b)
            {
                    Console.WriteLine("Division: " + (a / b));
            }

        }
    }
}
