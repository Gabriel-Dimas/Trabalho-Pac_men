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

            Console.WriteLine("Nome do Jogador: ");
            nome = Console.ReadLine();

            Jogador j1 = new Jogador(nome);
            
            Labirinto l1 = new Labirinto(linha, coluna, pastilha, parede);
            
        }
    }
}
