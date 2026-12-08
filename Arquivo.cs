using System.IO;

namespace Jogo
{
    internal class Arquivo
    {
        private static string arquivo = "scores.txt";

        public static void RegistrarPontuacao(Jogador jogador)
        {
            using (StreamWriter sw = new StreamWriter(arquivo))
            {
                sw.WriteLine(jogador.Nome + ";" + jogador.Pontos);
            }

        }

        public static Jogador Salvamento()
        {
            if (!File.Exists(arquivo))
            {
                return null;
            }

            string[] linhas = File.ReadAllLines(arquivo);
            string[] informacoes = linhas[0].Split(';');

            string nome = informacoes[0];
            int pontos = int.Parse(informacoes[1]);

            Jogador jogador = new Jogador(nome);
            jogador.Pontos = pontos;

            return jogador;

        }
    }
}
