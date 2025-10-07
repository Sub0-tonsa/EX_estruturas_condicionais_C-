using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX5___IMC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1° passo - variaveis
            float imc, peso, altura;

            //2° passo - Entrada de dados
            Console.WriteLine("Programa que calcula o imc da pessoa e o classifica");
            Console.WriteLine("===================================================");
            Console.Write("Digite o seu peso: ");
            peso = float.Parse(Console.ReadLine());
            Console.Write("Digite sua altura: ");
            altura = float.Parse(Console.ReadLine());

            //3° passo - processamento

            imc = peso / (altura * altura);

            //4° passo - Saida de dados
            if (imc < 16.9)
            {
                Console.WriteLine($"Seu imc é {imc}, você está Muito abaixo do peso!!!!");
            }
            else if (imc < 18.4)
            {
                Console.WriteLine($"Seu imc é {imc}, você está Abaixo do peso");
            }
            else if (imc < 24.9)
            {
                Console.WriteLine($"Seu imc é {imc}, você está no Peso normal");
            }
            else if (imc < 29.9)
            {
                Console.WriteLine($"Seu imc é {imc}, você está Acima do peso");
            }
            else if (imc < 34.9)
            {
                Console.WriteLine($"Seu imc é {imc}, você está na Obesidade I");
            }
            else if (imc < 40.0)
            {
                Console.WriteLine($"Seu imc é {imc}, você está na Obesidade II");
            }
            else
            {
                Console.WriteLine($"Seu imc é {imc}, você está na Obesidade III");
            }
        }
    }
}
