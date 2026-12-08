using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Jogo
{


    internal class Labirinto
    {
        private char[,] labi;
        private int pastilha;
        private int parede;

        public Labirinto(int linha, int coluna, int p, int par)
        {
            labi = new char[linha, coluna];
            this.pastilha = p;
            this.parede = par;
        }
        public void GerarLabirinto(Random r)
        {
            for (int i = 0; i < labi.GetLength(0); i++)
            {
                for (int j = 0; j < labi.GetLength(1); j++)
                {
                    if (i == 0 || i == labi.GetLength(0) - 1 || j == 0 || j == labi.GetLength(1) - 1)
                    {
                        labi[i, j] = '#';

                    }
                    else
                    {
                        labi[i, j] = ' ';
                    }

                }
            }
            for (int i = 0; i < labi.GetLength(0); i++)
            {
                for (int j = 0; j < labi.GetLength(1); j++)
                {
                    int linha = r.Next(0, labi.GetLength(0));
                    int coluna = r.Next(0, labi.GetLength(1));
                    if (labi[linha, coluna] == ' ')
                    {
                        labi[linha, coluna] = '.';
                    }
                }

            }
            for (int i = 0; i < labi.GetLength(0); i++)
            {
                for (int j = 0; j < labi.GetLength(1); j++)
                {
                    int linha = r.Next(0, labi.GetLength(0));
                    int coluna = r.Next(0, labi.GetLength(1));
                    if (labi[linha, coluna] == ' ')
                    {
                        labi[linha, coluna] = '#';
                    }
                }
            }
        }

        public void ImprimirLabirinto(int linhaPac, int colunaPac)
        {
            for (int i = 0; i < labi.GetLength(0); i++)
            {
                for (int j = 0; j < labi.GetLength(1); j++)
                {
                    if (i == linhaPac && j == colunaPac)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write('C');
                        Console.ResetColor();
                    }
                    else
                    {
                        // escolhe a cor conforme o que tem na casa
                        if (labi[i, j] == '#') Console.ForegroundColor = ConsoleColor.Blue;        // paredes
                        else if (labi[i, j] == '.') Console.ForegroundColor = ConsoleColor.White;  // pastilhas

                        Console.Write(labi[i, j]);   // escreve UMA vez só
                        Console.ResetColor();        // volta à cor padrão
                    }
                }
                Console.WriteLine();
            }
        }
        private bool TemPastilha(char[,] labirinto)
        {
            bool tp = false;
            for (int i = 0; i < labi.GetLength(0); i++)
            {
                for (int j = 0; j < labi.GetLength(1); j++)
                {

                    if (labi[i, j] == '.')
                    {
                        return tp = true;
                    }
                    else
                    {
                        return tp;
                    }
                }

            }
            return tp = true;
        }

         public bool VerificarColisao(int linha, int coluna)
         {
             
            return labi[linha, coluna] == '#';
         }

        public bool ComerPastilha(int linha, int coluna)
        {
            if (labi[linha, coluna] == '.')
            {
                labi[linha, coluna] = ' ';
                return true;
                    
            }
            else
            {
                return false;
            }
        }
    }
}

