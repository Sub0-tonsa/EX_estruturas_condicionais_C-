using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX4___salariohora_prof
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1° passo - variaveis
            int nprof, salario, hora_aulas;

            //2° passo - Entrada de dados
            Console.WriteLine("Programa que le o salario baseado de hora/aula de um profesor pelo seu nivel");
            Console.WriteLine("============================================================================");
            Console.Write("Digite o nivel do professor (1 até 3): ");
            nprof = int.Parse(Console.ReadLine());
            Console.Write("Digite as horas/aulas do professor: ");
            hora_aulas = int.Parse(Console.ReadLine());

            //3° passo - Saida de dados
            if (nprof == 1)
            {
                salario = hora_aulas * 12;
                Console.WriteLine($"O salario do professor é R$ {salario},00");
            }
            else if (nprof == 2)
            {
                salario = hora_aulas * 17;
                Console.WriteLine($"O salario do professor é R$ {salario},00");
            }
            else
            {
                salario = hora_aulas * 25;
                Console.WriteLine($"O salario do professor é R$ {salario},00");
            }
        }
    }
}
