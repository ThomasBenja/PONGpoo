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

    public class Raquete
    {

        private double _x;
        private double _largura;
        private double _altura;
        private double _velocidade;
        private double _alturaDaArea;

        private double _y;
        private int _direcao;

        public Raquete(double x, double largura, double altura, double velocidade, double alturaDaArea)
        {
            _x = x;
            _largura = largura;
            _altura = altura;
            _velocidade = velocidade;
            _alturaDaArea = alturaDaArea;
            _direcao = 0;

            Centralizar();
        }

        public double X
        {
            get { return _x; }
        }

        public double Largura
        {
            get { return _largura; }
        }

        public double Altura
        {
            get { return _altura; }
        }

        public double Velocidade
        {
            get { return _velocidade; }
        }

        public double Y
        {
            get { return _y; }
            private set
            {
                if (value < 0)
                {
                    _y = 0;
                }
                else if (value > _alturaDaArea - _altura)
                {
                    _y = _alturaDaArea - _altura;
                }
                else
                {
                    _y = value;
                }
            }
        }

        public int Direcao
        {
            get { return _direcao; }
            set
            {

                if (value < 0)
                {
                    _direcao = -1;
                }
                else if (value > 0)
                {
                    _direcao = 1;
                }
                else
                {
                    _direcao = 0;
                }
            }
        }
        public double Esquerda()
        {
            return _x;
        }

        public double Direita()
        {
            return _x + _largura;
        }

        public double Topo()
        {
            return _y;
        }

        public double Fundo()
        {
            return _y + _altura;
        }

        public RectangleF Limites()
        {
            return new RectangleF((float)_x, (float)_y, (float)_largura, (float)_altura);
        }

        public void Centralizar()
        {
            Y = (_alturaDaArea - _altura) / 2;
        }
        public void Mover(double segundos)
        {
            Y = Y + _direcao * _velocidade * segundos;
        }
    }
}
