using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace projPong
{
    public partial class Form1 : Form
    {
        private readonly Jogo _jogo;
        private QuadroDoJogo _quadroAtual;

  
        private bool _wPressionado;
        private bool _sPressionado;
        private bool _cimaPressionado;
        private bool _baixoPressionado;

        
        private readonly Font _fontePlacar = new Font("Consolas", 36, FontStyle.Bold);
        private readonly Font _fonteTitulo = new Font("Segoe UI", 28, FontStyle.Bold);
        private readonly Font _fonteTexto = new Font("Segoe UI", 12, FontStyle.Regular);
        private readonly Pen _canetaLinhaCentral = new Pen(Color.FromArgb(90, Color.White), 3)
        {
            DashStyle = DashStyle.Dash
        };
        private readonly SolidBrush _pincelSobreposicao = new SolidBrush(Color.FromArgb(165, 0, 0, 0));

        public Form1()
        {
            InitializeComponent();

            Text = "Pong";
            ClientSize = new Size(Jogo.Largura, Jogo.Altura);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.Black;
            DoubleBuffered = true; 
            KeyPreview = true;

            _jogo = new Jogo();
            _jogo.AoAtualizar += Jogo_AoAtualizar;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            _jogo.IniciarThread();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _jogo.AoAtualizar -= Jogo_AoAtualizar;
            _jogo.Encerrar();
            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _fontePlacar.Dispose();
            _fonteTitulo.Dispose();
            _fonteTexto.Dispose();
            _canetaLinhaCentral.Dispose();
            _pincelSobreposicao.Dispose();
            base.OnFormClosed(e);
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            _wPressionado = false;
            _sPressionado = false;
            _cimaPressionado = false;
            _baixoPressionado = false;
            AtualizarDirecoes();
            _jogo.Pausar();
        }

        private void Jogo_AoAtualizar(QuadroDoJogo quadro)
        {
            if (IsDisposed || !IsHandleCreated) return;

            try
            {
                BeginInvoke(new Action<QuadroDoJogo>(ReceberQuadro), quadro);
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        private void ReceberQuadro(QuadroDoJogo quadro)
        {
            if (IsDisposed) return;
            if (_quadroAtual != null && quadro.Sequencia < _quadroAtual.Sequencia) return;

            _quadroAtual = quadro;
            Invalidate(); 
        }

        protected override bool IsInputKey(Keys keyData)
        {
            if (keyData == Keys.Up || keyData == Keys.Down)
                return true;

            return base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            switch (e.KeyCode)
            {
                case Keys.W:
                    _wPressionado = true;
                    AtualizarDirecoes();
                    break;
                case Keys.S:
                    _sPressionado = true;
                    AtualizarDirecoes();
                    break;
                case Keys.Up:
                    _cimaPressionado = true;
                    AtualizarDirecoes();
                    break;
                case Keys.Down:
                    _baixoPressionado = true;
                    AtualizarDirecoes();
                    break;
                case Keys.Enter:
                    if (_jogo.Estado == EstadoPartida.Aguardando || _jogo.Estado == EstadoPartida.Finalizada)
                        _jogo.NovaPartida();
                    break;
                case Keys.Space:
                case Keys.P:
                    _jogo.AlternarPausa();
                    break;
            }
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);

            switch (e.KeyCode)
            {
                case Keys.W:
                    _wPressionado = false;
                    AtualizarDirecoes();
                    break;
                case Keys.S:
                    _sPressionado = false;
                    AtualizarDirecoes();
                    break;
                case Keys.Up:
                    _cimaPressionado = false;
                    AtualizarDirecoes();
                    break;
                case Keys.Down:
                    _baixoPressionado = false;
                    AtualizarDirecoes();
                    break;
            }
        }

        private void AtualizarDirecoes()
        {
            int dirJogador1 = (_sPressionado ? 1 : 0) - (_wPressionado ? 1 : 0);
            int dirJogador2 = (_baixoPressionado ? 1 : 0) - (_cimaPressionado ? 1 : 0);

            _jogo.DefinirDirecao(1, dirJogador1);
            _jogo.DefinirDirecao(2, dirJogador2);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (_quadroAtual == null) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float meioX = Jogo.Largura / 2f;

            g.DrawLine(_canetaLinhaCentral, meioX, 0, meioX, Jogo.Altura);

            using (StringFormat alinhamento = new StringFormat { Alignment = StringAlignment.Center })
            {
                g.DrawString(_quadroAtual.PontosJogador1.ToString(), _fontePlacar, Brushes.White, meioX - 80, 20, alinhamento);
                g.DrawString(_quadroAtual.PontosJogador2.ToString(), _fontePlacar, Brushes.White, meioX + 80, 20, alinhamento);
            }

            g.FillRectangle(Brushes.White, _quadroAtual.LimitesRaquete1);
            g.FillRectangle(Brushes.White, _quadroAtual.LimitesRaquete2);
            g.FillEllipse(Brushes.White, _quadroAtual.LimitesBola);

            if (_quadroAtual.Estado == EstadoPartida.Aguardando)
            {
                DesenharMensagem(g,
                    "PONG",
                    "Pressione ENTER para começar\n\nJogador 1: W / S   |   Jogador 2: ↑ / ↓\nESPAÇO ou P para pausar");
            }
            else if (_quadroAtual.Estado == EstadoPartida.Pausada)
            {
                DesenharMensagem(g,
                    "PAUSADO",
                    "Pressione ESPAÇO ou P para continuar");
            }
            else if (_quadroAtual.Estado == EstadoPartida.Finalizada)
            {
                DesenharMensagem(g,
                    _quadroAtual.Vencedor + " venceu!",
                    "Pressione ENTER para jogar novamente");
            }
        }

        private void DesenharMensagem(Graphics g, string titulo, string subtitulo)
        {
            g.FillRectangle(_pincelSobreposicao, 0, 0, Jogo.Largura, Jogo.Altura);

            using (StringFormat centro = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            {
                RectangleF areaTitulo = new RectangleF(0, Jogo.Altura / 2f - 85, Jogo.Largura, 60);
                RectangleF areaSubtitulo = new RectangleF(0, Jogo.Altura / 2f - 10, Jogo.Largura, 110);

                g.DrawString(titulo, _fonteTitulo, Brushes.White, areaTitulo, centro);
                g.DrawString(subtitulo, _fonteTexto, Brushes.LightGray, areaSubtitulo, centro);
            }
        }
    }
}