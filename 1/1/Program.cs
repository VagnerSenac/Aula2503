using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1)	Leia um número inteiro e mostre ele na tela.

            int n1;   // declarar variavel inteiro
            Console.WriteLine("Digite um número: "); //escreva ("Digite um número: ")
            n1 = int.Parse(Console.ReadLine()); //leia(n1)
            Console.WriteLine("Seu número é " + n1);  //escreva ("Seu número é ", n1)


        }
    }
}
