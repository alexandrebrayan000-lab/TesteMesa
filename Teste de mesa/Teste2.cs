using System;

namespace LoopVetor
{
    public static class Teste2
    {
        // Converted Main into a Run method to avoid duplicate entry point
        public static void Run()
        {
            int a = 2;
            int[] v = new int[7];

            while (a < 6)
            {
                v[a] = 10 * a;
                a++;
            }

            Console.WriteLine("Valores armazenados no vetor:");
            for (int i = 0; i < v.Length; i++)
            {
                if (v[i] != 0)
                {
                    Console.WriteLine($"v[{i}] = {v[i]}");
                }
            }
        }
    }
}
