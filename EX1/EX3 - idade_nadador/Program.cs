using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX3___idade_nadador
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1° passo - variaveis
            int idade_nada;

            // 2° passo - Entrada de dados
            Console.WriteLine("Programa que le a idade de um nadador e classifica pela a idade");
            Console.WriteLine("==================================================================");
            Console.Write("Digite sua idade: ");
            idade_nada = int.Parse(Console.ReadLine());

            // 3° passo - Saida de dados
            if (idade_nada <= 7)
            {
                Console.WriteLine($"Sua idade: {idade_nada}, você está na categoria Infatil A");
            } 
            else if (idade_nada <= 11)
            {
                Console.WriteLine($"Sua idade: {idade_nada}, você está na categoria Infatil B");
            }
            else if (idade_nada <= 13)
            {
                Console.WriteLine($"Sua idade: {idade_nada}, você está na categoria Juvenil A");
            }
            else if (idade_nada <= 17)
            {
                Console.WriteLine($"Sua idade: {idade_nada}, você está na categoria Juvenil B");
            }
            else
            {
                Console.WriteLine($"Sua idade: {idade_nada}, você está na categoria Adultos");
            }
        }
    }
}
