using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jogo
{
    internal class Jogador
    {
        public string Nome;
        public int Pontos;

        public Jogador(string n)
        {
            Nome = n;
            this.Pontos = 0;


        }

    }
}
