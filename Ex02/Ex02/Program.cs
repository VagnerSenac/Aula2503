using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n2, n3, soma;
            Console.WriteLine("Digite primeiro Numero: ");
            n2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite segundo Numero: ");
            n3 = int.Parse(Console.ReadLine());

            soma = n2 + n3;

            Console.WriteLine("o Total é  " + soma);

        }
    }
}
