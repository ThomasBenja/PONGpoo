using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace projPong.Classes
{

    public class QuadroDoJogo
    {
        private long _sequencia;
        private RectangleF _limitesBola;
        private RectangleF _limitesRaquete1;
        private RectangleF _limitesRaquete2;
        private int _pontosJogador1;
        private int _pontosJogador2;
        private EstadoPartida _estado;
        private string _vencedor;

        public QuadroDoJogo(long sequencia, RectangleF limitesBola, RectangleF limitesRaquete1, RectangleF limitesRaquete2, int pontosJogador1, int pontosJogador2, EstadoPartida estado, string vencedor)
        {
            _sequencia = sequencia;
            _limitesBola = limitesBola;
            _limitesRaquete1 = limitesRaquete1;
            _limitesRaquete2 = limitesRaquete2;
            _pontosJogador1 = pontosJogador1;
            _pontosJogador2 = pontosJogador2;
            _estado = estado;
            _vencedor = vencedor;
        }


        public long Sequencia
        {
            get { return _sequencia; }
        }

        public RectangleF LimitesBola
        {
            get { return _limitesBola; }
        }

        public RectangleF LimitesRaquete1
        {
            get { return _limitesRaquete1; }
        }

        public RectangleF LimitesRaquete2
        {
            get { return _limitesRaquete2; }
        }

        public int PontosJogador1
        {
            get { return _pontosJogador1; }
        }

        public int PontosJogador2
        {
            get { return _pontosJogador2; }
        }

        public EstadoPartida Estado
        {
            get { return _estado; }
        }

        public string Vencedor
        {
            get { return _vencedor; }
        }
    }
}
