using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Operacoes operacoes = new Operacoes();
            operacoes.Multiplicar(10, 5);
            operacoes.Multiplicar(10, 5, 2);
            operacoes.Multiplicar(10, 5, 2, 10);
        }
        public class Operacoes
        {
            public void Multiplicar(int a, int b)
            {
                Console.WriteLine(a * b);
            }
            public void Multiplicar(int a, int b, int c)
            {
                Console.WriteLine(a * b * c);
            }
            public void Multiplicar(int a, int b, int c, int d)
            {
                Console.WriteLine(a * b * c * d);
            }
        }
    }
}
