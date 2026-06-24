using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Components
{
    public class CxPageHeader : Panel
    {
        private readonly Label _titleLabel;
        private readonly Label _descriptionLabel;

        public string Title
        {
            get => _titleLabel.Text;
            set => _titleLabel.Text = value;
        }

        public string Description
        {
            get => _descriptionLabel.Text;
            set => _descriptionLabel.Text = value;
        }

        public CxPageHeader()
        {
            Dock = DockStyle.Top;
            Height = 86;
            BackColor = Color.Transparent;

            _titleLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 44,
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(24),
                TextAlign = ContentAlignment.MiddleLeft
            };

            _descriptionLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 28,
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(10),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Controls.Add(_descriptionLabel);
            Controls.Add(_titleLabel);
        }
    }
}
