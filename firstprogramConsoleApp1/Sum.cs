using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace firstprogramConsoleApp1
{
    internal class Sum
    {
        public void Add()
        {
            int a, b;

            Console.Write("Enter first number: ");
            a = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter second number: ");
            b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Sum = " + (a + b));
        }


    }
}
