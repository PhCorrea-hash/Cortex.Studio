using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Components
{
    public class CxMetricCard : CxCard
    {
        private readonly Label _titleLabel;
        private readonly Label _valueLabel;
        private readonly Label _descriptionLabel;

        public string Title
        {
            get => _titleLabel.Text;
            set => _titleLabel.Text = value;
        }

        public string Value
        {
            get => _valueLabel.Text;
            set => _valueLabel.Text = value;
        }

        public string Description
        {
            get => _descriptionLabel.Text;
            set => _descriptionLabel.Text = value;
        }

        public CxMetricCard()
        {
            Size = new Size(230, 120);

            _titleLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 24,
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(9),
                TextAlign = ContentAlignment.MiddleLeft
            };

            _valueLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 44,
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(22),
                TextAlign = ContentAlignment.MiddleLeft
            };

            _descriptionLabel = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8.5f),
                TextAlign = ContentAlignment.TopLeft
            };

            Controls.Add(_descriptionLabel);
            Controls.Add(_valueLabel);
            Controls.Add(_titleLabel);
        }
    }
}
