using Cortex.Studio.Global.Enums;
using Cortex.Studio.ProjectManagement.Models;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Components
{
    public class CxProjetoServicoGridCard : Panel
    {
        private readonly Label _statusLabel;
        private readonly Label _titleLabel;
        private readonly Label _clientLabel;
        private readonly Label _metaLabel;
        private readonly Label _progressLabel;
        private readonly ProgressBar _progressBar;

        private readonly Button _openButton;

        private CxProjetoServico? _projeto;

        public event EventHandler<CxProjetoServico>? OpenRequested;

        public CxProjetoServico? Projeto
        {
            get => _projeto;
            set
            {
                _projeto = value;
                Bind();
            }
        }

        public CxProjetoServicoGridCard()
        {
            Height = 92;
            Dock = DockStyle.Top;
            BackColor = CxTheme.Surface;
            Padding = new Padding(14);
            Margin = new Padding(0, 0, 0, 10);
            Cursor = Cursors.Hand;

            _statusLabel = new Label
            {
                Dock = DockStyle.Left,
                Width = 130,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = CxFonts.TextBold(8),
                ForeColor = Color.White,
                BackColor = CxTheme.SurfaceLight
            };

            Panel infoPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 0, 0, 0),
                BackColor = Color.Transparent
            };

            _titleLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 28,
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(10.5f),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            _clientLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 22,
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(8.8f),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            _metaLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 22,
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            Panel progressPanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 180,
                Padding = new Padding(14, 14, 14, 14),
                BackColor = Color.Transparent
            };

            _progressLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 22,
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(8.5f),
                TextAlign = ContentAlignment.MiddleCenter
            };

            _progressBar = new ProgressBar
            {
                Dock = DockStyle.Top,
                Height = 12,
                Minimum = 0,
                Maximum = 100
            };

            Panel actionsPanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 120,
                BackColor = Color.Transparent
            };

            _openButton = new Button
            {
                Text = "Abrir",
                Location = new Point(18, 26),
                Size = new Size(84, 34),
                BackColor = CxTheme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(8.5f),
                Cursor = Cursors.Hand
            };
            _openButton.FlatAppearance.BorderSize = 0;

            _openButton.Click += (_, _) =>
            {
                if (_projeto != null)
                    OpenRequested?.Invoke(this, _projeto);
            };

            Click += (_, _) =>
            {
                if (_projeto != null)
                    OpenRequested?.Invoke(this, _projeto);
            };

            infoPanel.Controls.Add(_metaLabel);
            infoPanel.Controls.Add(_clientLabel);
            infoPanel.Controls.Add(_titleLabel);

            progressPanel.Controls.Add(_progressBar);
            progressPanel.Controls.Add(_progressLabel);

            actionsPanel.Controls.Add(_openButton);

            Controls.Add(infoPanel);
            Controls.Add(actionsPanel);
            Controls.Add(progressPanel);
            Controls.Add(_statusLabel);

            MouseEnter += (_, _) => BackColor = CxTheme.SurfaceHover;
            MouseLeave += (_, _) => BackColor = CxTheme.Surface;
        }

        private void Bind()
        {
            if (_projeto == null)
                return;

            _titleLabel.Text = _projeto.NomeExibicao;

            _clientLabel.Text = string.IsNullOrWhiteSpace(_projeto.ClienteNome)
                ? "Sem cliente vinculado"
                : $"Cliente: {_projeto.ClienteNome}";

            _metaLabel.Text =
                $"{_projeto.Tipo} • {_projeto.Prioridade} • " +
                $"{_projeto.TarefasAbertas} tarefa(s) aberta(s) • " +
                $"{_projeto.TotalPendenciasAbertas} pendência(s)";

            _statusLabel.Text = _projeto.Status.ToString();
            _statusLabel.BackColor = GetStatusColor(_projeto.Status);

            int progress = Convert.ToInt32(Math.Clamp(_projeto.PercentualConcluido, 0, 100));

            _progressLabel.Text = $"{progress}% concluído";
            _progressBar.Value = progress;
        }

        private Color GetStatusColor(ECxProjetoServicoStatus status)
        {
            return status switch
            {
                ECxProjetoServicoStatus.EmAndamento => CxTheme.Primary,
                ECxProjetoServicoStatus.Concluido => CxTheme.Success,
                ECxProjetoServicoStatus.Pausado => CxTheme.Warning,
                ECxProjetoServicoStatus.Cancelado => CxTheme.Danger,
                ECxProjetoServicoStatus.AguardandoCliente => CxTheme.Warning,
                ECxProjetoServicoStatus.AguardandoTerceiros => CxTheme.Warning,
                ECxProjetoServicoStatus.EmHomologacao => CxTheme.Blue,
                _ => CxTheme.SurfaceLight
            };
        }
    }
}
