using System;
using System.Diagnostics;
using System.Threading;

namespace projPong
{
    /// <summary>
    /// Coração do programa: contém as regras da partida (movimento, colisões, pontuação,
    /// fim de jogo) e é a dona da THREAD que processa o jogo continuamente, sem depender
    /// da interface gráfica.
    ///
    /// A interface (FormularioPrincipal) nunca mexe diretamente nos objetos do jogo:
    /// ela envia comandos (NovaPartida, Pausar, Retomar, DefinirDirecao...) e recebe
    /// "fotografias" do estado (QuadroDoJogo) através do evento AoAtualizar.
    ///
    /// Regra de ouro de sincronização: todo acesso ao estado do jogo é feito dentro de
    /// lock(_trava), pois duas threads o usam (a da interface e a do jogo).
    /// </summary>
    public class Jogo
    {
        #region Configurações

        public const int Largura = 800;             // área lógica de jogo (pixels)
        public const int Altura = 450;
        public const int PontosParaVencer = 5;      // pontuação que encerra a partida

        private const double LarguraRaquete = 14;
        private const double AlturaRaquete = 90;
        private const double MargemRaquete = 24;        // distância entre a raquete e a borda lateral
        private const double VelocidadeRaquete = 460;   // pixels por segundo

        private const double TamanhoBola = 16;
        private const double VelocidadeInicialBola = 360;  // pixels por segundo
        private const double EscalaMaximaBola = 1.7;       // a bola nunca passa de 170% da velocidade inicial
        private const double FatorDeAceleracao = 1.06;     // +6% de velocidade a cada rebatida

        private const double TempoDeSaque = 1.0;           // segundos com a bola parada no centro após cada ponto
        private const int IntervaloDoQuadroMs = 15;        // pausa entre ciclos da thread (≈ 60 quadros por segundo)
        private const double PassoNominal = IntervaloDoQuadroMs / 1000.0;
        private const double PassoMaximo = 0.05;           // acima disso houve pausa ou travamento

        #endregion

        #region Atributos

        // Associação / composição: o jogo "possui" uma bola e dois jogadores (cada um com sua raquete)
        private readonly Bola _bola;
        private readonly Jogador _jogador1;
        private readonly Jogador _jogador2;
        private readonly Random _sorteio = new Random();

        // Estado da partida (SEMPRE acessar dentro de lock(_trava))
        private EstadoPartida _estado = EstadoPartida.Aguardando;
        private string _nomeVencedor = string.Empty;
        private double _esperaDoSaque;      // tempo restante com a bola parada no centro
        private long _sequencia;            // numeração dos quadros enviados à interface

        // Thread e sincronização
        private readonly Thread _thread;
        private readonly ManualResetEvent _podeExecutar = new ManualResetEvent(false); // "portão" da thread
        private readonly object _trava = new object();
        private bool _threadIniciada;
        private bool _encerrando;

        #endregion

        #region Evento e propriedades públicas

        /// <summary>
        /// Disparado a cada quadro e também quando o estado muda (pausa, fim de jogo...).
        /// ATENÇÃO: quem assina recebe a chamada na thread do jogo, NÃO na da interface.
        /// Por isso a janela usa BeginInvoke antes de mexer em qualquer controle.
        /// </summary>
        public event Action<QuadroDoJogo> AoAtualizar = delegate { };

        public EstadoPartida Estado
        {
            get { lock (_trava) { return _estado; } }
        }

        #endregion

        #region Construtor

        public Jogo()
        {
            var raquete1 = new Raquete(MargemRaquete, LarguraRaquete, AlturaRaquete, VelocidadeRaquete, Altura);
            var raquete2 = new Raquete(Largura - MargemRaquete - LarguraRaquete, LarguraRaquete, AlturaRaquete, VelocidadeRaquete, Altura);

            _jogador1 = new Jogador("Jogador 1", raquete1);
            _jogador2 = new Jogador("Jogador 2", raquete2);
            _bola = new Bola(TamanhoBola, VelocidadeInicialBola, EscalaMaximaBola);
            ReposicionarBola();

            // A thread é criada aqui, mas só começa a rodar em IniciarThread().
            _thread = new Thread(LoopDoJogo);
            _thread.Name = "Thread do Jogo";

            // Thread de segundo plano (background): mesmo que algo dê errado no encerramento,
            // ela não mantém o processo vivo depois que a janela fecha.
            _thread.IsBackground = true;
        }

        #endregion

        #region Comandos chamados pela interface (executam na thread da interface)

        /// <summary>
        /// Cria o processamento paralelo: dispara a thread do jogo. Ela nasce "bloqueada",
        /// esperando NovaPartida() abrir o portão. Só tem efeito na primeira chamada.
        /// </summary>
        public void IniciarThread()
        {
            lock (_trava)
            {
                if (_threadIniciada || _encerrando) return;
                _threadIniciada = true;
            }

            _thread.Start();
            Notificar();    // envia o primeiro quadro (tela inicial)
        }

        /// <summary>Zera o placar, centraliza tudo e libera a thread para começar a partida.</summary>
        public void NovaPartida()
        {
            lock (_trava)
            {
                if (_encerrando) return;

                _jogador1.ZerarPontos();
                _jogador2.ZerarPontos();
                _jogador1.Raquete.Centralizar();
                _jogador2.Raquete.Centralizar();
                _nomeVencedor = string.Empty;
                ReposicionarBola();
                DefinirEstado(EstadoPartida.EmAndamento);   // abre o portão: a thread acorda
            }

            Notificar();
        }

        /// <summary>PAUSAR: fecha o portão. A thread termina o ciclo atual e dorme em WaitOne().</summary>
        public void Pausar()
        {
            lock (_trava)
            {
                if (_encerrando || _estado != EstadoPartida.EmAndamento) return;
                DefinirEstado(EstadoPartida.Pausada);
            }

            Notificar();
        }

        /// <summary>RETOMAR: reabre o portão e a thread continua de onde parou.</summary>
        public void Retomar()
        {
            lock (_trava)
            {
                if (_encerrando || _estado != EstadoPartida.Pausada) return;
                DefinirEstado(EstadoPartida.EmAndamento);
            }

            Notificar();
        }

        public void AlternarPausa()
        {
            EstadoPartida atual = Estado;

            if (atual == EstadoPartida.EmAndamento) Pausar();
            else if (atual == EstadoPartida.Pausada) Retomar();
        }

        /// <summary>
        /// Informa para onde o jogador quer mover a raquete: -1 (cima), 0 (parar) ou +1 (baixo).
        /// É chamado a cada tecla pressionada/solta, enquanto a thread do jogo lê esse valor
        /// a cada quadro: por isso o acesso é protegido por lock.
        /// </summary>
        public void DefinirDirecao(int numeroDoJogador, int direcao)
        {
            lock (_trava)
            {
                if (numeroDoJogador == 1) _jogador1.Raquete.Direcao = direcao;
                else if (numeroDoJogador == 2) _jogador2.Raquete.Direcao = direcao;
            }
        }

        /// <summary>
        /// ENCERRAR: sinaliza a parada, acorda a thread (caso esteja bloqueada) e espera ela
        /// terminar (Join). Deve ser chamado ao fechar a janela.
        /// </summary>
        public void Encerrar()
        {
            lock (_trava)
            {
                if (_encerrando) return;
                _encerrando = true;
            }

            _podeExecutar.Set();    // se a thread estiver dormindo em WaitOne(), acorda para perceber o encerramento

            bool terminou = true;
            if (_threadIniciada)
                terminou = _thread.Join(2000);   // espera, no máximo, 2 segundos

            // Só libera o objeto de sincronização se a thread realmente acabou de usá-lo.
            if (terminou) _podeExecutar.Dispose();
        }

        #endregion

        #region Thread do jogo

        /// <summary>
        /// Método executado pela thread. Repete até o encerramento:
        ///   1) espera o portão abrir (pausa / retomada);
        ///   2) calcula quanto tempo passou desde o último ciclo;
        ///   3) atualiza o jogo (dentro do lock);
        ///   4) avisa a interface (evento);
        ///   5) dorme alguns milissegundos (Thread.Sleep), como nos exercícios da Lista 8.
        /// </summary>
        private void LoopDoJogo()
        {
            Stopwatch relogio = Stopwatch.StartNew();
            double anterior = relogio.Elapsed.TotalSeconds;

            while (!Encerrando)
            {
                // PAUSA / RETOMADA: enquanto o estado não for EmAndamento o portão está fechado
                // e a thread dorme aqui, sem gastar CPU, até alguém chamar Set().
                _podeExecutar.WaitOne();
                if (Encerrando) break;

                // Tempo REAL desde o ciclo anterior: o jogo anda na mesma velocidade
                // em qualquer computador, mesmo que o Sleep demore mais que o previsto.
                double agora = relogio.Elapsed.TotalSeconds;
                double dt = agora - anterior;
                anterior = agora;
                if (dt > PassoMaximo) dt = PassoNominal;    // veio de uma pausa (ou travamento): usa um passo normal

                QuadroDoJogo quadro;
                lock (_trava)
                {
                    Atualizar(dt);
                    quadro = CriarQuadro();
                }

                // Fora do lock: quem assina o evento só recebe uma cópia (o quadro).
                AoAtualizar(quadro);

                Thread.Sleep(IntervaloDoQuadroMs);
            }
        }

        #endregion

        #region Regras do jogo (executam na thread do jogo, sempre dentro do lock)

        private void Atualizar(double dt)
        {
            // O estado pode ter mudado (pausa) entre o WaitOne() e a obtenção do lock.
            if (_estado != EstadoPartida.EmAndamento) return;

            // 1) Raquetes (a classe Raquete não deixa passar dos limites)
            _jogador1.Raquete.Mover(dt);
            _jogador2.Raquete.Mover(dt);

            // 2) Após cada ponto a bola espera um instante no centro
            if (_esperaDoSaque > 0)
            {
                _esperaDoSaque -= dt;
                return;
            }

            // 3) Bola: guarda a posição anterior, move e trata as colisões
            double xAntes = _bola.X;
            _bola.Mover(dt);

            TratarColisaoComBordas();
            TratarColisaoComRaquetes(xAntes);
            VerificarPonto();
        }

        /// <summary>
        /// Bordas superior e inferior: inverte a direção vertical.
        /// A bola também é recolocada dentro da área, então ela nunca "atravessa" a borda.
        /// </summary>
        private void TratarColisaoComBordas()
        {
            if (_bola.Topo <= 0)
            {
                _bola.Y = 0;
                if (_bola.DirecaoY < 0) _bola.InverterDirecaoY();
            }
            else if (_bola.Fundo >= Altura)
            {
                _bola.Y = Altura - _bola.Tamanho;
                if (_bola.DirecaoY > 0) _bola.InverterDirecaoY();
            }
        }

        /// <summary>
        /// Raquetes: inverte a direção horizontal.
        /// O teste é "a bola CRUZOU a face da raquete neste quadro?" (posição antes x depois),
        /// e não apenas "as figuras se sobrepõem?". Assim a bola não atravessa a raquete,
        /// mesmo se andar vários pixels em um único quadro, e não "gruda" nela rebatendo várias vezes.
        /// </summary>
        private void TratarColisaoComRaquetes(double xAntes)
        {
            Raquete esquerda = _jogador1.Raquete;
            Raquete direita = _jogador2.Raquete;

            if (_bola.DirecaoX < 0)
            {
                // Indo para a esquerda: rebate se cruzou a face direita da raquete do Jogador 1
                bool cruzou = xAntes >= esquerda.Direita && _bola.Esquerda <= esquerda.Direita;

                if (cruzou && SobrepoeVerticalmente(esquerda))
                {
                    _bola.X = esquerda.Direita;     // encosta a bola na raquete
                    Rebater();
                }
            }
            else
            {
                // Indo para a direita: rebate se cruzou a face esquerda da raquete do Jogador 2
                bool cruzou = xAntes + _bola.Tamanho <= direita.Esquerda && _bola.Direita >= direita.Esquerda;

                if (cruzou && SobrepoeVerticalmente(direita))
                {
                    _bola.X = direita.Esquerda - _bola.Tamanho;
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
            return _bola.Fundo >= raquete.Topo && _bola.Topo <= raquete.Fundo;
        }

        /// <summary>A bola passou da raquete e saiu da área: o adversário marca ponto.</summary>
        private void VerificarPonto()
        {
            if (_bola.Direita < 0)                  // saiu pela esquerda (passou do Jogador 1)
                MarcarPonto(_jogador2);
            else if (_bola.Esquerda > Largura)      // saiu pela direita (passou do Jogador 2)
                MarcarPonto(_jogador1);
        }

        private void MarcarPonto(Jogador autor)
        {
            autor.MarcarPonto();
            ReposicionarBola();     // volta ao centro com nova direção inicial

            if (autor.Pontos >= PontosParaVencer)
            {
                _nomeVencedor = autor.Nome;
                DefinirEstado(EstadoPartida.Finalizada);    // fecha o portão: a thread vai dormir
            }
        }

        private void ReposicionarBola()
        {
            _bola.Reiniciar(Largura / 2.0, Altura / 2.0, _sorteio);
            _esperaDoSaque = TempoDeSaque;
        }

        /// <summary>
        /// Único lugar que muda o estado da partida. O "portão" da thread fica ABERTO
        /// somente em EmAndamento, então estado e thread nunca ficam inconsistentes.
        /// </summary>
        private void DefinirEstado(EstadoPartida novoEstado)
        {
            _estado = novoEstado;

            if (novoEstado == EstadoPartida.EmAndamento) _podeExecutar.Set();
            else _podeExecutar.Reset();
        }

        #endregion

        #region Comunicação com a interface

        /// <summary>Monta a fotografia do estado atual. Chamar SEMPRE dentro do lock.</summary>
        private QuadroDoJogo CriarQuadro()
        {
            _sequencia++;

            return new QuadroDoJogo(_sequencia,
                                    _bola.Limites,
                                    _jogador1.Raquete.Limites,
                                    _jogador2.Raquete.Limites,
                                    _jogador1.Pontos,
                                    _jogador2.Pontos,
                                    _estado,
                                    _nomeVencedor);
        }

        /// <summary>Envia o estado atual à interface (usado quando o estado muda fora do laço da thread).</summary>
        private void Notificar()
        {
            QuadroDoJogo quadro;
            lock (_trava)
            {
                quadro = CriarQuadro();
            }

            AoAtualizar(quadro);
        }

        private bool Encerrando
        {
            get { lock (_trava) { return _encerrando; } }
        }

        #endregion
    }
}
