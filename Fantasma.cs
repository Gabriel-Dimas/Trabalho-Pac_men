using System;

namespace Jogo
{

    internal class Fantasma
    {
        private int linha;
        private int coluna;
        public char caractere;
        public ConsoleColor cor;
        public string tipo;

        private int totalLinhas;
        private int totalColunas;

        public int Linha { get { return linha; } }
        public int Coluna { get { return coluna; } }

        public Fantasma(Random r, char caractere, ConsoleColor cor, string tipo,
                        Labirinto l, int totalLinhas, int totalColunas, Personagem pacman)
        {
            this.caractere = caractere;
            this.cor = cor;
            this.tipo = tipo;
            this.totalLinhas = totalLinhas;
            this.totalColunas = totalColunas;

            int distLinha;
            int distColuna;

            do
            {
                this.linha = r.Next(1, totalLinhas - 1);
                this.coluna = r.Next(1, totalColunas - 1);

                distLinha = this.linha - pacman.linha1;
                if (distLinha < 0)
                {
                    distLinha = -distLinha;
                }

                distColuna = this.coluna - pacman.coluna1;
                if (distColuna < 0)
                {
                    distColuna = -distColuna;
                }
            }
            while (l.VerificarColisao(this.linha, this.coluna) || distLinha + distColuna < 8);
        }

        public void Desenhar()
        {
            Console.SetCursorPosition(coluna, linha);
            Console.ForegroundColor = cor;
            Console.Write(caractere);
            Console.ResetColor();
        }

        private bool PodeAndar(int novaLinha, int novaColuna, Labirinto l)
        {
            if (novaLinha < 0 || novaLinha >= totalLinhas) return false;
            if (novaColuna < 0 || novaColuna >= totalColunas) return false;

            return !l.VerificarColisao(novaLinha, novaColuna);
        }

        private static bool Deslocamento(char direcao, out int dLinha, out int dColuna)
        {
            dLinha = 0;
            dColuna = 0;

            switch (char.ToUpper(direcao))
            {
                case 'W': dLinha = -1; return true;
                case 'S': dLinha = 1; return true;
                case 'A': dColuna = -1; return true;
                case 'D': dColuna = 1; return true;
                default: return false;
            }
        }

        public bool Mover(char direcao, Labirinto l)
        {
            if (!Deslocamento(direcao, out int dl, out int dc)) return false;

            int novaLinha = linha + dl;
            int novaColuna = coluna + dc;

            if (!PodeAndar(novaLinha, novaColuna, l)) return false;

            linha = novaLinha;
            coluna = novaColuna;
            return true;
        }

        public char EscolherDirecao(Personagem pacman, char ultimaDirecaoPacman, Labirinto l)
        {
            return EscolherDirecao(pacman.linha1, pacman.coluna1, ultimaDirecaoPacman, l);
        }

        public char EscolherDirecao(int pacLinha, int pacColuna, char ultimaDirecaoPacman, Labirinto l)
        {
            if (tipo == "imitador") return ultimaDirecaoPacman;

            char[] direcoes = { 'W', 'A', 'S', 'D' };
            char melhor = ' ';
            int melhorDist = (tipo == "curto") ? int.MaxValue : -1;

            foreach (char d in direcoes)
            {
                Deslocamento(d, out int dl, out int dc);
                int nl = linha + dl;
                int nc = coluna + dc;

                if (!PodeAndar(nl, nc, l)) continue;

                int dist = Distancia(nl, nc, pacLinha, pacColuna, l);
                if (dist < 0) continue;

                bool melhorou = (tipo == "curto") ? dist < melhorDist : dist > melhorDist;
                if (melhorou)
                {
                    melhorDist = dist;
                    melhor = d;
                }
            }

            return melhor;
        }

        private int Distancia(int l0, int c0, int l1, int c1, Labirinto l)
        {
            int[,] dist = new int[totalLinhas, totalColunas];
            for (int i = 0; i < totalLinhas; i++)
                for (int j = 0; j < totalColunas; j++)
                    dist[i, j] = -1;

            int tamanho = totalLinhas * totalColunas;
            int[] filaLinha = new int[tamanho];
            int[] filaColuna = new int[tamanho];
            int inicio = 0;
            int fim = 0;

            filaLinha[fim] = l0;
            filaColuna[fim] = c0;
            fim++;
            dist[l0, c0] = 0;

            int[] dLin = { -1, 1, 0, 0 };
            int[] dCol = { 0, 0, -1, 1 };

            while (inicio < fim)
            {
                int cl = filaLinha[inicio];
                int cc = filaColuna[inicio];
                inicio++;

                if (cl == l1 && cc == c1) return dist[cl, cc];

                for (int k = 0; k < 4; k++)
                {
                    int nl = cl + dLin[k];
                    int nc = cc + dCol[k];

                    if (!PodeAndar(nl, nc, l)) continue;
                    if (dist[nl, nc] != -1) continue;

                    dist[nl, nc] = dist[cl, cc] + 1;

                    filaLinha[fim] = nl;
                    filaColuna[fim] = nc;
                    fim++;
                }
            }

            return -1;
        }
    }
}
