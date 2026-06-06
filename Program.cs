using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXER_8_JOSEMAR
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int linha = 0; linha < 5; linha++)
            {
                for (int coluna = 0; coluna < 5; coluna++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();

                // Bordas

                for (int linha = 0; linha < 5; linha++)
                {
                    for (int coluna = 0; coluna < 5; coluna++)
                    {
                        if (linha == 0 || linha == 4 || coluna == 0 || coluna == 4)
                        {
                            Console.Write("*");
                        }
                        else
                        {
                            Console.Write(" ");
                        }
                    }

                    Console.WriteLine();
                }
            }
        }
    }
}

