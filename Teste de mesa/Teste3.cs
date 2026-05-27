using System;

namespace LoopVetorPasso2
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 7;
            int b = a - 6;

            int[] v = new int[10];

            while (b < a)
            {
                v[b] = b + a;
                b = b + 2;
            }

            Console.WriteLine("Conteúdo do Vetor v nas posições preenchidas:");
            for (int i = 0; i < v.Length; i++)
            {
                if (v[i] != 0)
                {
                    Console.WriteLine($"v[{i}] = {v[i]}");
                }
            }

            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}
