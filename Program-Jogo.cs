using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jogo
{
    internal class Program
    {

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

            ConsoleKey direcao = ConsoleKey.RightArrow;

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

                if (tabuleiro.VerificarColisao(l1.parede))
                {
                    Console.Clear();
                    Console.WriteLine("Você perdeu!");
                    Console.WriteLine(jogador.Nome);
                    Console.WriteLine(jogador.Pontos);
                    Console.ReadLine();
                    break;
                }

                l1.ImprimirLabirinto(pacman.linha1, pacman.coluna1);
                


                Console.WriteLine("Use as setas para mudar a direção.");
                Console.WriteLine("ESC para sair.");

                Console.WriteLine("Linha: " + pacman.linha1);
                Console.WriteLine("Coluna: " + pacman.coluna1);

                System.Threading.Thread.Sleep(300);
            }

        }
    } 
}
