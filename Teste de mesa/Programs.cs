using System;

namespace TesteDeMesaParaCodigo
{
    class Program
    {
        static void Main(string[] args)
        {
            // Inicialização das variáveis conforme o teste
            int a = 10;
            int b = 20;
            int c = 0; // Inicializado para armazenar o cálculo

            // Criando o vetor 'v' com tamanho 6 (baseado nos índices 0 a 5 do seu teste)
            int[] v = new int[6];

            // Execução da lógica passo a passo

            // Passo: c = (a + b) / 2
            c = (a + b) / 2; // (10 + 20) / 2 = 15

            // Passo: v[i] = 5 (Assumindo i como índice, vamos iterar conforme o teste)
            // No seu teste, você preenche v[3] com 5
            v[3] = 5;

            // Passo: c = c - 40
            c = c - 40; // 15 - 40 = -25

            // Passo: v[3] = a + b + c
            v[3] = a + b + c; // 10 + 20 + (-25) = 5

            // Exibição dos resultados (Simulando o PRINT do teste)
            Console.WriteLine("Valores finais:");
            Console.WriteLine($"a: {a}, b: {b}, c: {c}");

            Console.WriteLine("Conteúdo do Vetor v:");
            for (int i = 0; i < v.Length; i++)
            {
                Console.WriteLine($"v[{i}] = {v[i]}");
            }

            // Manter console aberto
            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}
