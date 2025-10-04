using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Pract_Parallel_1
{
    class Match
    {
        public static void Factorial(int n)
        {
            BigInteger res = BigInteger.One;
            for (int i = 1; i <= n; i++)
            {
                res *= i;
            }
            Console.WriteLine($"Number {n} = factorial {res}, Thread id: {Thread.CurrentThread.ManagedThreadId}");
        }
    }
}
