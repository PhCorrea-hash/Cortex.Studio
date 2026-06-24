using Cortex.Studio.Documents.Models;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Components
{
    public class CxDocumentHistoryCard : Panel
    {
        private readonly Label _titleLabel;
        private readonly Label _metaLabel;
        private readonly Label _statusLabel;
        private readonly Button _openButton;
        private readonly Button _rerunButton;

        private CxDocumentJobHistoryItem? _historyItem;

        public event EventHandler<CxDocumentJobHistoryItem>? OpenRequested;

        public event EventHandler<CxDocumentJobHistoryItem>? RerunRequested;

        public CxDocumentJobHistoryItem? HistoryItem
        {
            get => _historyItem;
            set
            {
                _historyItem = value;
                Bind();
            }
        }

        public CxDocumentHistoryCard()
        {
            Height = 88;
            Dock = DockStyle.Top;
            BackColor = CxTheme.Surface;
            Padding = new Padding(14);
            Margin = new Padding(0, 0, 0, 10);

            _statusLabel = new Label
            {
                Dock = DockStyle.Left,
                Width = 96,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = CxFonts.TextBold(8),
                ForeColor = Color.White,
                BackColor = CxTheme.SurfaceLight
            };

            Panel textPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14, 0, 0, 0),
                BackColor = Color.Transparent
            };

            _titleLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 30,
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(10),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            _metaLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 24,
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8.5f),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            Panel actionsPanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 190,
                BackColor = Color.Transparent
            };

            _openButton = CreateButton("Abrir", 0, CxTheme.SurfaceLight);
            _rerunButton = CreateButton("Executar", 88, CxTheme.Primary);

            _openButton.Click += (_, _) =>
            {
                if (_historyItem != null)
                    OpenRequested?.Invoke(this, _historyItem);
            };

            _rerunButton.Click += (_, _) =>
            {
                if (_historyItem != null)
                    RerunRequested?.Invoke(this, _historyItem);
            };

            actionsPanel.Controls.Add(_openButton);
            actionsPanel.Controls.Add(_rerunButton);

            textPanel.Controls.Add(_metaLabel);
            textPanel.Controls.Add(_titleLabel);

            Controls.Add(textPanel);
            Controls.Add(actionsPanel);
            Controls.Add(_statusLabel);
        }

        private Button CreateButton(string text, int left, Color color)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(left, 20),
                Size = new Size(80, 34),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(8),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }

        private void Bind()
        {
            if (_historyItem == null)
                return;

            _titleLabel.Text = string.IsNullOrWhiteSpace(_historyItem.JobName)
                ? "Processamento sem nome"
                : _historyItem.JobName;

            _metaLabel.Text =
                $"{_historyItem.OperationType} • {_historyItem.OutputFormat} • " +
                $"{_historyItem.ProcessedFiles}/{_historyItem.TotalFiles} arquivos • " +
                $"{FormatDate(_historyItem.FinishedAt)}";

            _statusLabel.Text = _historyItem.Status.ToString();
            _statusLabel.BackColor = GetStatusColor(_historyItem);
        }

        private Color GetStatusColor(CxDocumentJobHistoryItem item)
        {
            return item.Status.ToString() switch
            {
                "Completed" => CxTheme.Success,
                "CompletedWithWarnings" => CxTheme.Warning,
                "Failed" => CxTheme.Danger,
                "Cancelled" => CxTheme.TextMuted,
                _ => CxTheme.SurfaceLight
            };
        }

        private string FormatDate(DateTime? date)
        {
            if (date == null)
                return "sem data";

            return date.Value.ToString("dd/MM/yyyy HH:mm");
        }
    }
}
