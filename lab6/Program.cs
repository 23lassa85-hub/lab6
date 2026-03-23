using System;
using Lab6;

namespace Lab6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите M:");
            int M = int.Parse(Console.ReadLine());
            Console.Write("Введите N:");
            int N = int.Parse(Console.ReadLine());

            int maxDiv = 0;
            int bestNum = M;

            for (int i = M; i <= N; i++)
            {
                int div = 0;
                for (int j = 1; j <= i; j++)
                {
                    if (i % j == 0) div++;
                }
                if (div > maxDiv)
                {
                    maxDiv = div;
                    bestNum = i;
                }
            }

            Console.WriteLine("Число:" + bestNum + ", делителей:" + maxDiv);

            string Simple(int n)
            {
                int c = 0;
                for (int i = 1; i <= n; i++)
                {
                    if (n % i == 0) c++;
                }
                return c.ToString();
            }

            SimpleDelegate del = Simple;
            Console.WriteLine(del(bestNum));
        }
    }

    delegate string SimpleDelegate(int n);
}
