using System;
using System.Diagnostics;
using System.Threading;

namespace projPong.Classes
{
    public class Jogo
    {
        public const int Largura = 800;
        public const int Altura = 450;
        public const int PontosParaVencer = 5;

        private const double LarguraRaquete = 14;
        private const double AlturaRaquete = 90;
        private const double MargemRaquete = 24;
        private const double VelocidadeRaquete = 460;

        private const double TamanhoBola = 16;
        private const double VelocidadeInicialBola = 360;
        private const double EscalaMaximaBola = 1.7;
        private const double FatorDeAceleracao = 1.06;

        private const double TempoDeSaque = 1.0;
        private const int IntervaloDoQuadroMs = 15;
        private const double PassoNominal = IntervaloDoQuadroMs / 1000.0;
        private const double PassoMaximo = 0.05;


        private Bola _bola;
        private Jogador _jogador1;
        private Jogador _jogador2;
        private Random _sorteio;


        private EstadoPartida _estado;
        private string _nomeVencedor;
        private double _esperaDoSaque;
        private long _sequencia;


        private Thread _thread;
        private ManualResetEvent _podeExecutar;
        private object _trava;
        private bool _threadIniciada;
        private bool _encerrando;


        public event Action<QuadroDoJogo> AoAtualizar = delegate { };

        public Jogo()
        {
            _trava = new object();
            _podeExecutar = new ManualResetEvent(false);
            _sorteio = new Random();
            _estado = EstadoPartida.Aguardando;
            _nomeVencedor = "";

            Raquete raquete1 = new Raquete(MargemRaquete, LarguraRaquete, AlturaRaquete, VelocidadeRaquete, Altura);
            Raquete raquete2 = new Raquete(Largura - MargemRaquete - LarguraRaquete, LarguraRaquete, AlturaRaquete, VelocidadeRaquete, Altura);

            _jogador1 = new Jogador("Jogador 1", raquete1);
            _jogador2 = new Jogador("Jogador 2", raquete2);
            _bola = new Bola(TamanhoBola, VelocidadeInicialBola, EscalaMaximaBola);
            ReposicionarBola();


            _thread = new Thread(LoopDoJogo);
            _thread.Name = "Thread do Jogo";


            _thread.IsBackground = true;
        }

        public EstadoPartida Estado
        {
            get
            {
                lock (_trava)
                {
                    return _estado;
                }
            }
        }

        private bool Encerrando
        {
            get
            {
                lock (_trava)
                {
                    return _encerrando;
                }
            }
        }


        public void IniciarThread()
        {
            lock (_trava)
            {
                if (_threadIniciada || _encerrando)
                {
                    return;
                }

                _threadIniciada = true;
            }

            _thread.Start();
            Notificar();
        }


        public void NovaPartida()
        {
            lock (_trava)
            {
                if (_encerrando)
                {
                    return;
                }

                _jogador1.ZerarPontos();
                _jogador2.ZerarPontos();
                _jogador1.Raquete.Centralizar();
                _jogador2.Raquete.Centralizar();
                _nomeVencedor = "";
                ReposicionarBola();
                DefinirEstado(EstadoPartida.EmAndamento);
            }

            Notificar();
        }


        public void Pausar()
        {
            lock (_trava)
            {
                if (_encerrando || _estado != EstadoPartida.EmAndamento)
                {
                    return;
                }

                DefinirEstado(EstadoPartida.Pausada);
            }

            Notificar();
        }

        public void Retomar()
        {
            lock (_trava)
            {
                if (_encerrando || _estado != EstadoPartida.Pausada)
                {
                    return;
                }

                DefinirEstado(EstadoPartida.EmAndamento);
            }

            Notificar();
        }

        public void AlternarPausa()
        {
            EstadoPartida atual = Estado;

            if (atual == EstadoPartida.EmAndamento)
            {
                Pausar();
            }
            else if (atual == EstadoPartida.Pausada)
            {
                Retomar();
            }
        }


        public void DefinirDirecao(int numeroDoJogador, int direcao)
        {
            lock (_trava)
            {
                if (numeroDoJogador == 1)
                {
                    _jogador1.Raquete.Direcao = direcao;
                }
                else if (numeroDoJogador == 2)
                {
                    _jogador2.Raquete.Direcao = direcao;
                }
            }
        }


        public void Encerrar()
        {
            lock (_trava)
            {
                if (_encerrando)
                {
                    return;
                }

                _encerrando = true;
            }

            _podeExecutar.Set();

            bool terminou = true;

            if (_threadIniciada)
            {
                terminou = _thread.Join(2000);
            }


            if (terminou)
            {
                _podeExecutar.Dispose();
            }
        }


        private void LoopDoJogo()
        {
            Stopwatch relogio = Stopwatch.StartNew();
            double anterior = relogio.Elapsed.TotalSeconds;

            while (!Encerrando)
            {

                _podeExecutar.WaitOne();

                if (Encerrando)
                {
                    break;
                }


                double agora = relogio.Elapsed.TotalSeconds;
                double dt = agora - anterior;
                anterior = agora;

                if (dt > PassoMaximo)
                {
                    dt = PassoNominal;
                }

                QuadroDoJogo quadro;

                lock (_trava)
                {
                    Atualizar(dt);
                    quadro = CriarQuadro();
                }


                AoAtualizar(quadro);

                Thread.Sleep(IntervaloDoQuadroMs);
            }
        }



        private void Atualizar(double dt)
        {

            if (_estado != EstadoPartida.EmAndamento)
            {
                return;
            }

            _jogador1.Raquete.Mover(dt);
            _jogador2.Raquete.Mover(dt);


            if (_esperaDoSaque > 0)
            {
                _esperaDoSaque -= dt;
                return;
            }


            double xAntes = _bola.X;
            _bola.Mover(dt);

            TratarColisaoComBordas();
            TratarColisaoComRaquetes(xAntes);
            VerificarPonto();
        }


        private void TratarColisaoComBordas()
        {
            if (_bola.Topo() <= 0)
            {
                _bola.Y = 0;

                if (_bola.DirecaoY < 0)
                {
                    _bola.InverterDirecaoY();
                }
            }
            else if (_bola.Fundo() >= Altura)
            {
                _bola.Y = Altura - _bola.Tamanho;

                if (_bola.DirecaoY > 0)
                {
                    _bola.InverterDirecaoY();
                }
            }
        }


        private void TratarColisaoComRaquetes(double xAntes)
        {
            Raquete esquerda = _jogador1.Raquete;
            Raquete direita = _jogador2.Raquete;

            if (_bola.DirecaoX < 0)
            {

                bool cruzou = xAntes >= esquerda.Direita() && _bola.X <= esquerda.Direita();

                if (cruzou && SobrepoeVerticalmente(esquerda))
                {
                    _bola.X = esquerda.Direita();
                    Rebater();
                }
            }
            else
            {

                bool cruzou = xAntes + _bola.Tamanho <= direita.Esquerda() && _bola.Direita() >= direita.Esquerda();

                if (cruzou && SobrepoeVerticalmente(direita))
                {
                    _bola.X = direita.Esquerda() - _bola.Tamanho;
                    Rebater();
                }
            }
        }

        private void Rebater()
        {
            _bola.InverterDirecaoX();
            _bola.Acelerar(FatorDeAceleracao);
        }

        private bool SobrepoeVerticalmente(Raquete raquete)
        {
            return _bola.Fundo() >= raquete.Topo() && _bola.Topo() <= raquete.Fundo();
        }

        private void VerificarPonto()
        {
            if (_bola.Direita() < 0)
            {
                MarcarPonto(_jogador2);
            }
            else if (_bola.X > Largura)
            {
                MarcarPonto(_jogador1);
            }
        }

        private void MarcarPonto(Jogador autor)
        {
            autor.MarcarPonto();
            ReposicionarBola();

            if (autor.Pontos >= PontosParaVencer)
            {
                _nomeVencedor = autor.Nome;
                DefinirEstado(EstadoPartida.Finalizada);
            }
        }

        private void ReposicionarBola()
        {
            _bola.Reiniciar(Largura / 2.0, Altura / 2.0, _sorteio);
            _esperaDoSaque = TempoDeSaque;
        }


        private void DefinirEstado(EstadoPartida novoEstado)
        {
            _estado = novoEstado;

            if (novoEstado == EstadoPartida.EmAndamento)
            {
                _podeExecutar.Set();
            }
            else
            {
                _podeExecutar.Reset();
            }
        }

        private QuadroDoJogo CriarQuadro()
        {
            _sequencia++;

            return new QuadroDoJogo(
                _sequencia,
                _bola.Limites(),
                _jogador1.Raquete.Limites(),
                _jogador2.Raquete.Limites(),
                _jogador1.Pontos,
                _jogador2.Pontos,
                _estado,
                _nomeVencedor);
        }

        private void Notificar()
        {
            QuadroDoJogo quadro;

            lock (_trava)
            {
                quadro = CriarQuadro();
            }

            AoAtualizar(quadro);
        }

    }
}
