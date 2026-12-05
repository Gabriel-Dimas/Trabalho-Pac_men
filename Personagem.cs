using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Jogo
{
	internal class Personagem
	{
		private int linha;
		private int coluna;

		public Personagem(int linha, int coluna)
		{
			this.linha = linha;
			this.coluna = coluna;
		}

		public int linha1
		{
			get { return this.linha; }
			set { this.linha = value; }
		}

		public int coluna1
		{
			get { return this.coluna; }
			set { this.coluna = value; }
		}

		public void AndarParaCima()
		{
			linha--;
		}

		public void AndarParaBaixo()
		{
			linha++;
		}

		public void AndarParadireita()
		{
			coluna++;
		}

		public void AndarParaesquerda()
		{
			coluna--;
		}
	}
}