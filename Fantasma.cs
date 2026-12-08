using System;
// REMOVI: using System.Collections.Generic; (só era usado pela Queue, que já saiu)

namespace Jogo
{
    // REMOVI: o enum TipoFantasma inteiro (agora o tipo é um texto: "curto", "longo" ou "imitador")

    internal class Fantasma
    {
        // Um fantasma vai na direção do Pac-Man pelo caminho mais curto, outro pelo mais longo, e o último imita os movimentos dele.
        private int linha;
        private int coluna;
        public char caractere;
        public ConsoleColor cor;   // cor do fantasma
        public string tipo;        // MODIFIQUEI: era TipoFantasma, agora é texto: "curto", "longo" ou "imitador"

        // "labi" é private no Labirinto, então guardamos o tamanho dele aqui
        private int totalLinhas;
        private int totalColunas;

        // Posição atual (só leitura), usada para detectar colisão com o Pac-Man
        public int Linha { get { return linha; } }
        public int Coluna { get { return coluna; } }

        // MODIFIQUEI: o parâmetro "tipo" agora é string
        public Fantasma(Random r, char caractere, ConsoleColor cor, string tipo,
                        Labirinto l, int totalLinhas, int totalColunas, Personagem pacman)
        {
            this.caractere = caractere; // guarda o caractere
            this.cor = cor;             // guarda a cor
            this.tipo = tipo;           // guarda o comportamento
            this.totalLinhas = totalLinhas;
            this.totalColunas = totalColunas;

            do
            {
                // sorteia só no miolo, as bordas são parede
                this.linha = r.Next(1, totalLinhas - 1);
                this.coluna = r.Next(1, totalColunas - 1);
            }
            // repete se caiu em parede OU a menos de 6 casas do Pac-Man
            while (l.VerificarColisao(this.linha, this.coluna)
                   || Math.Abs(this.linha - pacman.linha1) + Math.Abs(this.coluna - pacman.coluna1) < 6);
        }

        public void Desenhar()
        {
            Console.SetCursorPosition(coluna, linha); // cursor x = coluna, y = linha
            Console.ForegroundColor = cor;            // muda a cor do texto
            Console.Write(caractere);
            Console.ResetColor();                     // reseta a cor
        }

        private bool PodeAndar(int novaLinha, int novaColuna, Labirinto l)
        {
            if (novaLinha < 0 || novaLinha >= totalLinhas) return false;
            if (novaColuna < 0 || novaColuna >= totalColunas) return false;

            // VerificarColisao devolve true quando é parede
            return !l.VerificarColisao(novaLinha, novaColuna);
        }

        // converte uma direção w,a,s,d em deslocamento entre linhas e colunas
        private static bool Deslocamento(char direcao, out int dLinha, out int dColuna)
        {
            dLinha = 0;  // começa sem deslocamento
            dColuna = 0;

            switch (char.ToUpper(direcao)) // aceita maiúscula e minúscula
            {
                case 'W': dLinha = -1; return true;  // diminui a linha
                case 'S': dLinha = 1; return true;   // aumenta a linha
                case 'A': dColuna = -1; return true; // diminui a coluna
                case 'D': dColuna = 1; return true;  // aumenta a coluna
                default: return false;
            }
        }

        public bool Mover(char direcao, Labirinto l)
        {
            if (!Deslocamento(direcao, out int dl, out int dc)) return false; // direção inválida

            int novaLinha = linha + dl;
            int novaColuna = coluna + dc;

            if (!PodeAndar(novaLinha, novaColuna, l)) return false;

            linha = novaLinha;   // confirma a nova linha
            coluna = novaColuna; // confirma a nova coluna
            return true;
        }

        // Versão que recebe o Personagem direto
        public char EscolherDirecao(Personagem pacman, char ultimaDirecaoPacman, Labirinto l)
        {
            return EscolherDirecao(pacman.linha1, pacman.coluna1, ultimaDirecaoPacman, l);
        }

        public char EscolherDirecao(int pacLinha, int pacColuna, char ultimaDirecaoPacman, Labirinto l)
        {
            // MODIFIQUEI: compara com texto em vez do enum
            // O Imitador simplesmente repete o último movimento do Pac-Man.
            if (tipo == "imitador") return ultimaDirecaoPacman;

            char[] direcoes = { 'W', 'A', 'S', 'D' };   // as 4 direções possíveis
            char melhor = ' ';                           // melhor direção encontrada (' ' = nenhuma)
            int melhorDist = (tipo == "curto") ? int.MaxValue : -1; // MODIFIQUEI: ponto de partida da comparação

            foreach (char d in direcoes)
            {
                Deslocamento(d, out int dl, out int dc);    // deslocamento desta direção
                int nl = linha + dl;                        // linha da casa vizinha
                int nc = coluna + dc;                       // coluna da casa vizinha

                if (!PodeAndar(nl, nc, l)) continue;        // ignora vizinhas inválidas

                // Distância real (andando pelo labirinto) da vizinha até o Pac-Man.
                int dist = Distancia(nl, nc, pacLinha, pacColuna, l);
                if (dist < 0) continue;                     // -1 = sem caminho, ignora

                // MODIFIQUEI: "curto" escolhe a MENOR distância; o outro (longo) escolhe a MAIOR.
                bool melhorou = (tipo == "curto") ? dist < melhorDist : dist > melhorDist;
                if (melhorou)
                {
                    melhorDist = dist;                      // guarda a nova melhor distância
                    melhor = d;                             // guarda a direção correspondente
                }
            }

            return melhor;                                  // ' ' se não achou nenhuma
        }

        // Busca em largura (BFS): menor número de passos entre dois pontos do labirinto.
        // Retorna -1 se não existir caminho.
        private int Distancia(int l0, int c0, int l1, int c1, Labirinto l)
        {
            int[,] dist = new int[totalLinhas, totalColunas]; // distância de cada célula até a origem
            for (int i = 0; i < totalLinhas; i++)
                for (int j = 0; j < totalColunas; j++)
                    dist[i, j] = -1;                        // -1 = ainda não visitada

            // fila feita com dois vetores (um para linhas, outro para colunas)
            int tamanho = totalLinhas * totalColunas;
            int[] filaLinha = new int[tamanho];             // linhas das casas a visitar
            int[] filaColuna = new int[tamanho];            // colunas das casas a visitar
            int inicio = 0;                                 // posição da próxima casa a ser visitada
            int fim = 0;                                    // próxima posição livre para guardar uma casa

            filaLinha[fim] = l0;                            // começa na origem
            filaColuna[fim] = c0;
            fim++;
            dist[l0, c0] = 0;                               // origem está a 0 passos dela mesma

            int[] dLin = { -1, 1, 0, 0 };                   // deslocamentos de linha (cima, baixo, esq, dir)
            int[] dCol = { 0, 0, -1, 1 };                   // deslocamentos de coluna

            while (inicio < fim)                            // enquanto ainda sobrar casa para visitar
            {
                int cl = filaLinha[inicio];                 // linha da casa atual
                int cc = filaColuna[inicio];                // coluna da casa atual
                inicio++;                                   // passa para a próxima da fila

                if (cl == l1 && cc == c1) return dist[cl, cc]; // chegou ao destino

                for (int k = 0; k < 4; k++)                 // olha as 4 vizinhas
                {
                    int nl = cl + dLin[k];
                    int nc = cc + dCol[k];

                    if (!PodeAndar(nl, nc, l)) continue;    // parede ou fora do mapa
                    if (dist[nl, nc] != -1) continue;       // já visitada

                    dist[nl, nc] = dist[cl, cc] + 1;        // um passo a mais que a atual

                    filaLinha[fim] = nl;                    // guarda a vizinha no final da fila
                    filaColuna[fim] = nc;
                    fim++;
                }
            }

            return -1;                                      // acabaram as casas: sem caminho
        }
    }
}                                                 // fecha o namespace Jogo