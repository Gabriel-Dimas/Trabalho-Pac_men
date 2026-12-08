using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jogo
{
    internal class Program
    {
        // adicionado: método novo que converte a seta do teclado na letra W/A/S/D que o Fantasma entende
        static char ParaChar(ConsoleKey tecla)
        {
            switch (tecla)
            {
                case ConsoleKey.UpArrow: return 'W';
                case ConsoleKey.DownArrow: return 'S';
                case ConsoleKey.LeftArrow: return 'A';
                default: return 'D';
            }
        }

        static void Main(string[] args)
        {
            string nome;
            int linha = 20, coluna = 30, pastilha = 0, parede = 0;

            Jogador jogador = Arquivo.Salvamento();

            if (jogador == null)
            {
                Console.WriteLine("Nome: ");
                jogador = new Jogador(Console.ReadLine());
                Arquivo.RegistrarPontuacao(jogador);
            }

            jogador.Pontos += 10;
            Arquivo.RegistrarPontuacao(jogador);

            Labirinto l1 = new Labirinto(linha, coluna, pastilha, parede);
            Random nu = new Random();
            l1.GerarLabirinto(nu);
            Personagem pacman = new Personagem(5, 5);

            // adicio nado: lista com os 3 fantasmas (curto, longo e imitador).
            // O construtor recebe o tamanho do labirinto (linha, coluna) e o pacman
            List<Fantasma> fantasmas = new List<Fantasma>
            {
                new Fantasma(nu, 'F', ConsoleColor.Red, TipoFantasma.Curto, l1, linha, coluna, pacman),
                new Fantasma(nu, 'F', ConsoleColor.Cyan, TipoFantasma.Longo, l1, linha, coluna, pacman),
                new Fantasma(nu, 'F', ConsoleColor.Magenta, TipoFantasma.Imitador, l1, linha, coluna, pacman)
            };

            ConsoleKey direcao = ConsoleKey.RightArrow;

            int pontos = 0;

            while (true)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo tecla = Console.ReadKey(true);

                    switch (tecla.Key)
                    {
                        case ConsoleKey.UpArrow:
                            direcao = ConsoleKey.UpArrow;
                            break;

                        case ConsoleKey.DownArrow:
                            direcao = ConsoleKey.DownArrow;
                            break;

                        case ConsoleKey.RightArrow:
                            direcao = ConsoleKey.RightArrow;
                            break;

                        case ConsoleKey.LeftArrow:
                            direcao = ConsoleKey.LeftArrow;
                            break;

                        case ConsoleKey.Escape:
                            return;
                    }
                }

                int linhaAntes = pacman.linha1;
                int colunaAntes = pacman.coluna1;

                switch (direcao)
                {
                    case ConsoleKey.UpArrow:
                        pacman.AndarParaCima();
                        break;

                    case ConsoleKey.DownArrow:
                        pacman.AndarParaBaixo();
                        break;

                    case ConsoleKey.RightArrow:
                        pacman.AndarParadireita();
                        break;

                    case ConsoleKey.LeftArrow:
                        pacman.AndarParaesquerda();
                        break;
                }

                Console.Clear();

                if (l1.VerificarColisao(pacman.linha1, pacman.coluna1))
                {
                    pacman.linha1 = linhaAntes;
                    pacman.coluna1 = colunaAntes;
                }
                else
                {
                    Console.Beep();
                }

                if (l1.ComerPastilha(pacman.linha1, pacman.coluna1))
                {
                    pontos += 10;
                }

                // adicionado no código: confere se o Pac-Man andou para cima de um fantasma
                bool morreu = fantasmas.Any(f => f.Linha == pacman.linha1 && f.Coluna == pacman.coluna1);

                // adicionado no código: cada fantasma escolhe a direção conforme o tipo e anda 1 casa
                if (!morreu)
                {
                    char dirPac = ParaChar(direcao);
                    foreach (Fantasma f in fantasmas)
                    {
                        char d = f.EscolherDirecao(pacman, dirPac, l1);
                        f.Mover(d, l1);
                    }
                    // adicionado no código: confere se algum fantasma andou para cima do Pac-Man
                    morreu = fantasmas.Any(f => f.Linha == pacman.linha1 && f.Coluna == pacman.coluna1);
                }

                l1.ImprimirLabirinto(pacman.linha1, pacman.coluna1);

                // adicionado no código: desenha os fantasmas por cima do labirinto
                foreach (Fantasma f in fantasmas)
                {
                    f.Desenhar();
                }
                // adicionado no código: volta o cursor para baixo do labirinto, para os textos não ficarem por cima dele
                Console.SetCursorPosition(0, linha);

                Console.WriteLine("Pontos: " + pontos);
                Console.WriteLine("Use as setas para mudar a direção.");
                Console.WriteLine("ESC para sair.");

                Console.WriteLine("Linha: " + pacman.linha1);
                Console.WriteLine("Coluna: " + pacman.coluna1);

                // adicionado no código: fim de jogo quando um fantasma pega o Pac-Man
                if (morreu)
                {
                    Console.WriteLine("Um fantasma te pegou! Fim de jogo.");
                    jogador.Pontos += pontos;                   // soma os pontos da partida ao jogador
                    Arquivo.RegistrarPontuacao(jogador);        // salva a pontuação
                    Console.WriteLine("Pressione qualquer tecla para sair.");
                    Console.ReadKey(true);                      // segura a tela para dar tempo de ler a mensagem
                    return;
                }

                System.Threading.Thread.Sleep(600);
            }
            // removida a linha que nunca era executada
        }
    }
}