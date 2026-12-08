using System;
using System.IO;

namespace Jogo
{
    internal class Arquivo
    {
        public static void RegistrarPontuacao(Jogador jogador)
        {
            string pastaUsuario = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string caminho = Path.Combine(pastaUsuario, "Downloads", "scores.txt");

            StreamWriter sw = new StreamWriter(caminho, true);
            sw.WriteLine(jogador.Nome + ";" + jogador.Pontos);
            sw.Close();
        }
    }
}
