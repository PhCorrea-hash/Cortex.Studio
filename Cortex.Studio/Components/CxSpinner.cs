using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Components
{
    public class CxSpinner : Control
    {
        private readonly System.Windows.Forms.Timer _animTimer;
        private int _startAngle = 0;
        private int _sweepAngle = 30;
        private int _sweepDirection = 1;

        public Color SpinnerColor { get; set; } = CxTheme.Primary;
        public Color TrackColor { get; set; } = CxTheme.SurfaceLight;
        public int Thickness { get; set; } = 4;

        public CxSpinner()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);

            DoubleBuffered = true;
            Size = new Size(40, 40);

            // Agora o C# vai aceitar isso sem lançar a Exception
            BackColor = Color.Transparent;

            _animTimer = new System.Windows.Forms.Timer
            {
                Interval = 15
            };

            _animTimer.Tick += AnimTimer_Tick;
        }

        private void AnimTimer_Tick(object? sender, EventArgs e)
        {
            // Gira o círculo constantemente
            _startAngle = (_startAngle + 6) % 360;

            // Faz o traço esticar e encolher (Efeito Lagarta)
            _sweepAngle += 4 * _sweepDirection;

            if (_sweepAngle > 280)
                _sweepDirection = -1; // Começa a encolher
            else if (_sweepAngle < 40)
                _sweepDirection = 1;  // Começa a crescer

            // Força o WinForms a redesenhar o componente
            Invalidate();
        }

        public void Start()
        {
            Visible = true;
            _animTimer.Start();
        }

        public void Stop()
        {
            _animTimer.Stop();
            Visible = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Deixa as bordas do desenho suaves e sem serrilhado
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Calcula a área onde o círculo vai ser desenhado, respeitando a espessura da linha
            Rectangle rect = new Rectangle(
                Thickness / 2,
                Thickness / 2,
                Width - Thickness,
                Height - Thickness
            );

            // 1. Desenha a trilha de fundo (opcional, deixa mais elegante)
            using (Pen trackPen = new Pen(TrackColor, Thickness))
            {
                e.Graphics.DrawEllipse(trackPen, rect);
            }

            // 2. Desenha o anel animado principal
            using (Pen spinnerPen = new Pen(SpinnerColor, Thickness))
            {
                // Deixa as pontas da linha arredondadas
                spinnerPen.StartCap = LineCap.Round;
                spinnerPen.EndCap = LineCap.Round;

                e.Graphics.DrawArc(spinnerPen, rect, _startAngle, _sweepAngle);
            }
        }

        // Garante que o Timer seja destruído da memória quando o componente for fechado
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animTimer?.Stop();
                _animTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
