using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Components
{
    public class CxDocumentActionCard : Panel
    {
        private readonly Label _iconLabel;
        private readonly Label _titleLabel;
        private readonly Label _descriptionLabel;

        public event EventHandler? ActionClicked;

        public string Icon
        {
            get => _iconLabel.Text;
            set => _iconLabel.Text = value;
        }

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

        public CxDocumentActionCard()
        {
            Width = 260;
            Height = 118;
            BackColor = CxTheme.Surface;
            Padding = new Padding(16);
            Cursor = Cursors.Hand;

            _iconLabel = new Label
            {
                Dock = DockStyle.Left,
                Width = 46,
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
                Height = 30,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = CxFonts.TextBold(10),
                ForeColor = CxTheme.TextPrimary
            };

            _descriptionLabel = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft,
                Font = CxFonts.Text(8.5f),
                ForeColor = CxTheme.TextSecondary
            };

            textPanel.Controls.Add(_descriptionLabel);
            textPanel.Controls.Add(_titleLabel);

            Controls.Add(textPanel);
            Controls.Add(_iconLabel);

            AttachClick(this);
            AttachClick(_iconLabel);
            AttachClick(_titleLabel);
            AttachClick(_descriptionLabel);
            AttachClick(textPanel);

            MouseEnter += (_, _) => BackColor = CxTheme.SurfaceHover;
            MouseLeave += (_, _) => BackColor = CxTheme.Surface;
        }

        private void AttachClick(Control control)
        {
            control.Click += (_, e) => ActionClicked?.Invoke(this, e);
        }
    }
}
