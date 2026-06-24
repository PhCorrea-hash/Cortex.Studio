using Cortex.Studio.Documents.Models;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Components
{
    public class CxDocumentPresetCard : Panel
    {
        private readonly Label _iconLabel;
        private readonly Label _titleLabel;
        private readonly Label _descriptionLabel;
        private readonly Label _metaLabel;

        private CxDocumentJobPreset? _preset;

        public event EventHandler<CxDocumentJobPreset>? PresetSelected;

        public CxDocumentJobPreset? Preset
        {
            get => _preset;
            set
            {
                _preset = value;
                Bind();
            }
        }

        public CxDocumentPresetCard()
        {
            Width = 250;
            Height = 118;
            BackColor = CxTheme.Surface;
            Padding = new Padding(14);
            Cursor = Cursors.Hand;
            Margin = new Padding(0, 0, 14, 14);

            _iconLabel = new Label
            {
                Dock = DockStyle.Left,
                Width = 42,
                TextAlign = ContentAlignment.TopCenter,
                Font = CxFonts.Icon(20),
                ForeColor = CxTheme.TextPrimary
            };

            Panel textPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 0, 0, 0),
                BackColor = Color.Transparent
            };

            _titleLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 26,
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(9.5f),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            _descriptionLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 42,
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(8.2f),
                TextAlign = ContentAlignment.TopLeft,
                AutoEllipsis = true
            };

            _metaLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 22,
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(7.8f),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            textPanel.Controls.Add(_metaLabel);
            textPanel.Controls.Add(_descriptionLabel);
            textPanel.Controls.Add(_titleLabel);

            Controls.Add(textPanel);
            Controls.Add(_iconLabel);

            AttachClick(this);
            AttachClick(_iconLabel);
            AttachClick(_titleLabel);
            AttachClick(_descriptionLabel);
            AttachClick(_metaLabel);
            AttachClick(textPanel);

            MouseEnter += (_, _) => BackColor = CxTheme.SurfaceHover;
            MouseLeave += (_, _) => BackColor = CxTheme.Surface;
        }

        private void AttachClick(Control control)
        {
            control.Click += (_, _) =>
            {
                if (_preset != null)
                    PresetSelected?.Invoke(this, _preset);
            };
        }

        private void Bind()
        {
            if (_preset == null)
                return;

            _iconLabel.Text = _preset.IconText;
            _titleLabel.Text = _preset.Name;
            _descriptionLabel.Text = _preset.Description;
            _metaLabel.Text = $"{_preset.Category} • {_preset.OperationType} • {_preset.Rules.Count} regra(s)";
        }
    }
}
