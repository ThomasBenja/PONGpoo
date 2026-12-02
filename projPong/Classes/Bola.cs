using System;
using System.Drawing;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projPong.Classes
{

    public class Bola
    {
        private double _velocidadeInicial;
        private double _escalaMaxima;
        private double _velocidadeX;
        private double _velocidadeY;
        private double _escala;

        private double _x;
        private double _y;
        private double _tamanho;
        private int _direcaoX;
        private int _direcaoY;

        public Bola(double tamanho, double velocidadeInicial, double escalaMaxima)
        {
            _tamanho = tamanho;
            _velocidadeInicial = velocidadeInicial;
            _escalaMaxima = escalaMaxima;
            _velocidadeX = velocidadeInicial;
            _velocidadeY = velocidadeInicial * 0.5;
            _escala = 1.0;
            _direcaoX = 1;
            _direcaoY = 1;
        }

        public double X
        {
            get { return _x; }
            set { _x = value; }
        }

        public double Y
        {
            get { return _y; }
            set { _y = value; }
        }

        public double Tamanho
        {
            get { return _tamanho; }
        }

        public int DirecaoX
        {
            get { return _direcaoX; }
        }

        public int DirecaoY
        {
            get { return _direcaoY; }
        }

        public double Esquerda()
        {
            return _x;
        }

        public double Direita()
        {
            return _x + _tamanho;
        }

        public double Topo()
        {
            return _y;
        }

        public double Fundo()
        {
            return _y + _tamanho;
        }

        public RectangleF Limites()
        {
            return new RectangleF((float)_x, (float)_y, (float)_tamanho, (float)_tamanho);
        }

        public void Mover(double segundos)
        {
            _x += _direcaoX * _velocidadeX * _escala * segundos;
            _y += _direcaoY * _velocidadeY * _escala * segundos;
        }

        public void InverterDirecaoX()
        {
            _direcaoX = -_direcaoX;
        }

        public void InverterDirecaoY()
        {
            _direcaoY = -_direcaoY;
        }

        public void Acelerar(double fator)
        {
            double novaEscala = _escala * fator;

            if (novaEscala > _escalaMaxima)
            {
                _escala = _escalaMaxima;
            }
            else
            {
                _escala = novaEscala;
            }
        }

        public void Reiniciar(double centroX, double centroY, Random sorteio)
        {
            _x = centroX - _tamanho / 2;
            _y = centroY - _tamanho / 2;

            _escala = 1.0;
            _velocidadeX = _velocidadeInicial;
            _velocidadeY = _velocidadeInicial * (0.35 + 0.5 * sorteio.NextDouble());

            if (sorteio.Next(2) == 0)
            {
                _direcaoX = -1;
            }
            else
            {
                _direcaoX = 1;
            }

            if (sorteio.Next(2) == 0)
            {
                _direcaoY = -1;
            }
            else
            {
                _direcaoY = 1;
            }
        }
    }
}
