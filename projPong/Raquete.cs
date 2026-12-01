using System;
using System.Drawing;

namespace projPong
{
    /// <summary>
    /// Raquete controlada por um jogador. Só se movimenta na vertical.
    /// A própria classe garante (encapsulamento) que ela nunca sai da área de jogo.
    /// </summary>
    public class Raquete
    {
      
        private double _y;                      
        private int _direcao;                
        private readonly double _alturaDaArea; 

       
        public double X { get; }               
        public double Largura { get; }
        public double Altura { get; }
        public double Velocidade { get; }       

        public double Y
        {
            get { return _y; }
            private set
            {
          
                if (value < 0) value = 0;
                if (value > _alturaDaArea - Altura) value = _alturaDaArea - Altura;
                _y = value;
            }
        }

        public int Direcao
        {
            get { return _direcao; }
            set { _direcao = Math.Sign(value); } 
        }

        public double Esquerda => X;
        public double Direita => X + Largura;
        public double Topo => Y;
        public double Fundo => Y + Altura;

        public RectangleF Limites => new RectangleF((float)X, (float)Y, (float)Largura, (float)Altura);


        public Raquete(double x, double largura, double altura, double velocidade, double alturaDaArea)
        {
            X = x;
            Largura = largura;
            Altura = altura;
            Velocidade = velocidade;
            _alturaDaArea = alturaDaArea;
            Centralizar();
        }

 

        /// <summary>Coloca a raquete no meio da área (vertical).</summary>
        public void Centralizar()
        {
            Y = (_alturaDaArea - Altura) / 2;
        }

        /// <summary>Move a raquete conforme a direção atual. O setter de Y impede de passar dos limites.</summary>
        public void Mover(double segundos)
        {
            Y = Y + Direcao * Velocidade * segundos;
        }
    }
}
