using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jogo
{
    internal class Labirinto
    {
        public char[,] labi;
        public int pastilha;
        public int parede;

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
                    if (i == 0 || i == labi.GetLength(0) || j == 0 || j == labi.GetLength(1))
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
                    int coluna = r.Next(0, labi.GetLength(0));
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

        public void ImprimirLabirinto(char[,] labirinto)
        {
            for(int i = 0;i < labirinto.GetLength(0); i++)
            {
                for(int j = 0;j < labirinto.GetLength(1); j++)
                {
                    Console.WriteLine(labirinto[i, j]);
                }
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
    }
}
