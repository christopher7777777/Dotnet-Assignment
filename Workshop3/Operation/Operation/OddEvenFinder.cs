using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Operation.Program;

namespace Operation
{
    internal class OddEven
    {
        static void Main(string[] args)
        {
            OddEven oe = new OddEven();

            oe.OddEvenFinder(3);
            oe.OddEvenFinder(4);

        }
        public void OddEvenFinder(int number)
        {
            string result = (number % 2 == 0) ? " Even Number" : " is Odd Number";
            Console.WriteLine($"{number} is {result}");
        }
    }
}
