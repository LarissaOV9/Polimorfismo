using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Casa casa = new Casa();
            casa.Abrir();
        }
        public class Porta
        {
            public void Abrir()
            {
                Console.WriteLine("A porta doi aberta!");
            }
        }
            public class Casa
            {
                private Porta porta;

                public Casa()
                {
                    porta = new Porta();
                }
                public void Abrir()
                {
                    porta.Abrir();
                }
            }
        }
    }

