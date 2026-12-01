using System.Drawing;

namespace projPong
{
    /// <summary>
    /// "Fotografia" imutável do estado do jogo em um instante.
    ///
    /// A thread do jogo cria o quadro e a interface apenas lê: assim as duas threads
    /// nunca disputam os mesmos objetos (Bola, Raquete...) na hora de desenhar a tela.
    /// </summary>
    public class QuadroDoJogo
    {
        /// <summary>Número crescente do quadro. Permite à interface descartar quadros que cheguem atrasados.</summary>
        public long Sequencia { get; }

        public RectangleF LimitesBola { get; }
        public RectangleF LimitesRaquete1 { get; }    
        public RectangleF LimitesRaquete2 { get; }   

        public int PontosJogador1 { get; }
        public int PontosJogador2 { get; }

        public EstadoPartida Estado { get; }

        /// <summary>Nome do vencedor (vazio enquanto a partida não terminou).</summary>
        public string Vencedor { get; }

        public QuadroDoJogo(long sequencia,
                            RectangleF limitesBola,
                            RectangleF limitesRaquete1,
                            RectangleF limitesRaquete2,
                            int pontosJogador1,
                            int pontosJogador2,
                            EstadoPartida estado,
                            string vencedor)
        {
            Sequencia = sequencia;
            LimitesBola = limitesBola;
            LimitesRaquete1 = limitesRaquete1;
            LimitesRaquete2 = limitesRaquete2;
            PontosJogador1 = pontosJogador1;
            PontosJogador2 = pontosJogador2;
            Estado = estado;
            Vencedor = vencedor;
        }
    }
}
