using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Jogo
{
    internal class Program
    {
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
            int linha = 20, coluna = 30, pastilha = 0, parede = 90;

            Console.WriteLine("Nome: ");
            Jogador jogador = new Jogador(Console.ReadLine());

            Labirinto l1 = new Labirinto(linha, coluna, pastilha, parede);
            Random nu = new Random();
            l1.GerarLabirinto(nu);
            Personagem pacman = new Personagem(1, 1);

            Fantasma[] fantasmas = new Fantasma[3];
            fantasmas[0] = new Fantasma(nu, 'F', ConsoleColor.Red, "curto", l1, linha, coluna, pacman);
            fantasmas[1] = new Fantasma(nu, 'F', ConsoleColor.Cyan, "longo", l1, linha, coluna, pacman);
            fantasmas[2] = new Fantasma(nu, 'F', ConsoleColor.Magenta, "imitador", l1, linha, coluna, pacman);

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
                    Console.Beep(5000,10);
                }

                if (l1.ComerPastilha(pacman.linha1, pacman.coluna1))
                {
                    pontos += 10;
                }

                bool morreu = false;
                for (int i = 0; i < fantasmas.Length; i++)
                {
                    if (fantasmas[i].Linha == pacman.linha1 && fantasmas[i].Coluna == pacman.coluna1)
                    {
                        morreu = true;
                    }
                }

                if (!morreu)
                {
                    char dirPac = ParaChar(direcao);
                    foreach (Fantasma f in fantasmas)
                    {
                        char d = f.EscolherDirecao(pacman, dirPac, l1);
                        f.Mover(d, l1);
                    }
                    for (int i = 0; i < fantasmas.Length; i++)
                    {
                        if (fantasmas[i].Linha == pacman.linha1 && fantasmas[i].Coluna == pacman.coluna1)
                        {
                            morreu = true;
                        }
                    }
                }

                l1.ImprimirLabirinto(pacman.linha1, pacman.coluna1);

                foreach (Fantasma f in fantasmas)
                {
                    f.Desenhar();
                }
                Console.SetCursorPosition(0, linha);

                Console.WriteLine("Pontos: " + pontos);


                if (morreu)
                {
                    Console.Clear();
                    Console.WriteLine("Um fantasma te pegou! Fim de jogo.");
                    jogador.Pontos += pontos;                
                    Console.WriteLine("Pontos: " + pontos);
                    Arquivo.RegistrarPontuacao(jogador);       
                    Console.WriteLine("Pressione qualquer tecla para sair.");
                    Console.ReadKey(true);     
                    return;
                }

                if (!l1.TemPastilha())
                {
                    Console.Clear();
                    Console.WriteLine("Você comeu todas as pastilhas! Você venceu!");
                    jogador.Pontos += pontos;
                    Console.WriteLine("Pontos: " + pontos);
                    Arquivo.RegistrarPontuacao(jogador);
                    Console.WriteLine("Pressione qualquer tecla para sair.");
                    Console.ReadKey(true);
                    return;
                }

                System.Threading.Thread.Sleep(600);
            }
        }
    }
}