using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Params
{
    
    internal class Program
    {
        static int Sum(params int[] numbers)
        {
            int total = 0;

            foreach (int n in numbers)
            {
                total += n;
            }

            return total;
        }
        // with out params
        //static int Sum2(int[] numbers)
        //{
        //    int total = 0;

        //    foreach (int n in numbers)
        //    {
        //        total += n;
        //    }

        //    return total;
        //}

     

        static void Main(string[] args)
        {
          //  Sum2(new int[] { 10, 20, 30 });



            Console.WriteLine(Sum(10, 20));
            Console.WriteLine(Sum(10, 20, 30));
            Console.WriteLine(Sum(10, 20, 30, 40, 50));
        }
    }
}
