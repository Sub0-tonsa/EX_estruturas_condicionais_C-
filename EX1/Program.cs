using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1° passo - Variaveis
            int idade;

            // 2° passo - Entrada de dados 
            Console.WriteLine("Programa para dizer se é maior ou menor");
            Console.WriteLine("=======================================");
            Console.Write("Digite sua idade: ");
            idade = int.Parse(Console.ReadLine());

            // 3° passo - Saida de dados
            // operadores aritmeticos: +,-,*,/,%
            // operadores relacionais (comparar valores): > (maior), < (menor), >=, <=, ==, !=

            if (idade >= 18)
            {
                Console.WriteLine($"Sua idade é {idade}, você é maior ou igual de idade");
            }
            else
            {
                Console.WriteLine($"Sua idade é {idade}, você é menor de idade");
            }
        }
    }
}
