using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX2___positivo_negativo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1° passo - Variaveis
            float n1;

            // 2° passo - Entrada de dados
            Console.WriteLine("Programa para dizer se o número é positivo ou negativo");
            Console.WriteLine("======================================================");
            Console.Write("Digite um número: ");
            n1 = float.Parse(Console.ReadLine());

            // 3° passo - Saida de dados
            if (n1 >= 0)
            {
                Console.WriteLine($"O número {n1} é positivo");
            }
            else
            {
                Console.WriteLine($"O número {n1} é negativo");
            }
        }
    }
}
