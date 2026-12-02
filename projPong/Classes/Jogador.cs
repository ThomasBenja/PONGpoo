using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projPong.Classes
{
    public class Jogador
    {

        private string _nome;
        private int _pontos;
        private Raquete _raquete;

        public Jogador(string nome, Raquete raquete)
        {
            if (raquete == null)
            {
                throw new ArgumentNullException(nameof(raquete));
            }

            _nome = nome;
            _raquete = raquete;
            _pontos = 0;
        }

        public string Nome
        {
            get { return _nome; }
        }

        public Raquete Raquete
        {
            get { return _raquete; }
        }

        public int Pontos
        {
            get { return _pontos; }
        }

        public void MarcarPonto()
        {
            _pontos++;
        }

        public void ZerarPontos()
        {
            _pontos = 0;
        }
    }
}
