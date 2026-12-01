using System;
using System.Drawing;

namespace projPong
{
    /// <summary>
    /// A bola do jogo. Guarda posição, velocidade e direção e sabe se movimentar.
    /// As regras de colisão ficam na classe Jogo; a bola apenas obedece
    /// (inverte a direção, acelera, volta para o centro...).
    /// </summary>
    public class Bola
    {
        private readonly double _velocidadeInicial; 
        private readonly double _escalaMaxima;      
        private double _velocidadeX;               
        private double _velocidadeY;                
        private double _escala = 1.0; 

        
        public double X { get; set; }               
        public double Y { get; set; }
        public double Tamanho { get; }              
        public int DirecaoX { get; private set; } = 1;  
        public int DirecaoY { get; private set; } = 1;  

        
        public double Esquerda => X;
        public double Direita => X + Tamanho;
        public double Topo => Y;
        public double Fundo => Y + Tamanho;

        public RectangleF Limites => new RectangleF((float)X, (float)Y, (float)Tamanho, (float)Tamanho);

     
        public Bola(double tamanho, double velocidadeInicial, double escalaMaxima)
        {
            Tamanho = tamanho;
            _velocidadeInicial = velocidadeInicial;
            _escalaMaxima = escalaMaxima;
            _velocidadeX = velocidadeInicial;
            _velocidadeY = velocidadeInicial * 0.5;
        }


        /// <summary>
        /// Desloca a bola. A velocidade é dada em pixels por SEGUNDO, então o deslocamento
        /// depende do tempo real decorrido, e não de quantas vezes o laço da thread rodou.
        /// </summary>
        public void Mover(double segundos)
        {
            X += DirecaoX * _velocidadeX * _escala * segundos;
            Y += DirecaoY * _velocidadeY * _escala * segundos;
        }

        public void InverterDirecaoX() { DirecaoX = -DirecaoX; }

        public void InverterDirecaoY() { DirecaoY = -DirecaoY; }

        /// <summary>Aumenta a velocidade (multiplicando por fator), respeitando o teto.</summary>
        public void Acelerar(double fator)
        {
            _escala = Math.Min(_escala * fator, _escalaMaxima);
        }

        /// <summary>
        /// Leva a bola ao centro e sorteia uma nova direção inicial:
        /// lado (esquerda/direita), sentido vertical (cima/baixo) e inclinação.
        /// </summary>
        public void Reiniciar(double centroX, double centroY, Random sorteio)
        {
            X = centroX - Tamanho / 2;
            Y = centroY - Tamanho / 2;

            _escala = 1.0;
            _velocidadeX = _velocidadeInicial;
            _velocidadeY = _velocidadeInicial * (0.35 + 0.5 * sorteio.NextDouble()); 

            DirecaoX = sorteio.Next(2) == 0 ? -1 : 1;
            DirecaoY = sorteio.Next(2) == 0 ? -1 : 1;
        }
    }
}
