using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Jogo
{
    internal class PacMan
    {
        private int linha;
        private int coluna;
        private int pontuacao;
        public char caractere;

        public PacMan(Random r, char caractere, Labirinto l) 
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
                    case 'Y':
                        Console.BackgroundColor = ConsoleColor.Yellow;
                        break;
                    default:
                        Console.BackgroundColor = ConsoleColor.DarkGray;
                        break;
                }

                Console.Write(" ");
            }
            Console.WriteLine();
        }
        static void Mover(char direcao, Labirinto l)
        {
            bool rodando = true;
            int linha = 20;
            int coluna = 30;
            ConsoleKey direcaoAtual = ConsoleKey.RightArrow;
            while (rodando)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo tecla = Console.ReadKey(true);
                    if (tecla.Key == ConsoleKey.UpArrow ||
                    tecla.Key == ConsoleKey.DownArrow ||
                    tecla.Key == ConsoleKey.LeftArrow ||
                    tecla.Key == ConsoleKey.RightArrow)
                    {
                        direcaoAtual = tecla.Key;
                    }
                    else if (tecla.Key == ConsoleKey.Escape)
                    {
                        rodando = false;
                    }
                }
                if (direcaoAtual == ConsoleKey.UpArrow) linha--;
                else if (direcaoAtual == ConsoleKey.DownArrow) linha++;
                else if (direcaoAtual == ConsoleKey.LeftArrow) coluna--;
                else if (direcaoAtual == ConsoleKey.RightArrow) coluna++;
                Console.Clear();
                Console.WriteLine($"Posição: [{linha}, {coluna}] | ESC para sair");
                Console.SetCursorPosition(Math.Max(0, coluna), Math.Max(0, linha) + 2);
                Console.Write("P");
               
                Thread.Sleep(250);
            }
        }

        static void ComerPastilha(Labirinto l)
        {
            if (l.labi =! '.' )
                Console.Beep();
            
        }
        
    }
}
