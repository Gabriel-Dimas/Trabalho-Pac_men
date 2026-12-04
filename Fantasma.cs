using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jogo
{
    internal class Fantasma
    {
        private int linha;
        private int coluna;
        public char caractere;

        public Fantasma(Random r, char caractere, Labirinto l)
        {
            this.caractere = caractere;

            for (int i = 1; i < 20 - 1; i++)
            {
                for (int j = 1; j < 30 - 1; j++)
                {
                    this.linha = r.Next(1, l.labi.GetLength(0) - 1);
                }

            }

            for (int i = 1; i < 20 - 1; i++)
            {
                for (int j = 1; j < 30 - 1; j++)
                {
                    this.coluna = r.Next(1, l.labi.GetLength(1) - 1);
                }

            }

            char[] cor = { 'R', 'G', 'B', 'Y', 'M' };
            for (int i = 0; i < cor.Length; i++)
            {
                switch (cor[i])
                {
                    case 'R':
                        Console.BackgroundColor = ConsoleColor.Red;
                        break;
                    case 'G':
                        Console.BackgroundColor = ConsoleColor.Green;
                        break;
                    case 'B':
                        Console.BackgroundColor = ConsoleColor.Blue;
                        break;
                    default:
                        Console.BackgroundColor = ConsoleColor.DarkGray;
                        break;
                }
                
            Console.Write(" ");
            }
            Console.WriteLine();
        }

        public static Mover(char direcao, Labirinto l)
        {

        }

    }
}
