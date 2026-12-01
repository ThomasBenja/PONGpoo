using System;

namespace projPong
{
    /// <summary>
    /// Representa um jogador: nome, pontuação e a raquete que ele controla.
    /// </summary>
    public class Jogador
    {
     
        private int _pontos;

     
        public string Nome { get; }

        /// <summary>Associação: todo jogador controla uma raquete.</summary>
        public Raquete Raquete { get; }

        /// <summary>Somente leitura: a pontuação só muda por MarcarPonto() ou ZerarPontos().</summary>
        public int Pontos
        {
            get { return _pontos; }
        }

    
        public Jogador(string nome, Raquete raquete)
        {
            if (raquete == null) throw new ArgumentNullException(nameof(raquete));

            Nome = nome;
            Raquete = raquete;
        }

   
        public void MarcarPonto() { _pontos++; }

        public void ZerarPontos() { _pontos = 0; }
    }
}
