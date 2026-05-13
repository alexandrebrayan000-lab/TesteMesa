using System;

namespace TesteDeMesaParaCodigo
{
    class Program
    {
        static void Main(string[] args)
        { 
            int a = 10;
            int b = 20;
            int c = 0; 

            
            int[] v = new int[6];

           

            
            c = (a + b) / 2;    
            v[3] = 5;

           
            c = c - 40; 

            
            v[3] = a + b + c; 

            
            Console.WriteLine("Valores finais:");
            Console.WriteLine($"a: {a}, b: {b}, c: {c}");

            Console.WriteLine("Conteúdo do Vetor v:");
            for (int i = 0; i < v.Length; i++)
            {
                Console.WriteLine($"v[{i}] = {v[i]}");
            }
       
            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}