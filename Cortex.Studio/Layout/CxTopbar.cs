using Cortex.Studio.Components;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Layout
{
    public class CxTopbar : Panel
    {
        private readonly Label _pageTitleLabel;
        private readonly TextBox _searchBox;
        private readonly CxBadge _licenseBadge;
        private readonly Button _profileButton;

        public CxTopbar()
        {
            Dock = DockStyle.Top;
            Height = 68;
            BackColor = CxTheme.Background;
            Padding = new Padding(24, 14, 24, 12);

            _pageTitleLabel = new Label
            {
                Dock = DockStyle.Left,
                Width = 260,
                Text = "Dashboard",
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(13),
                TextAlign = ContentAlignment.MiddleLeft
            };

            _profileButton = new Button
            {
                Dock = DockStyle.Right,
                Width = 120,
                Text = "Pedro ▼",
                FlatStyle = FlatStyle.Flat,
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(9),
                Cursor = Cursors.Hand
            };
            _profileButton.FlatAppearance.BorderSize = 0;

            _licenseBadge = new CxBadge
            {
                Dock = DockStyle.Right,
                Width = 72,
                Text = "Pro",
                Margin = new Padding(0, 0, 12, 0)
            };

            _searchBox = new TextBox
            {
                Dock = DockStyle.Right,
                Width = 380,
                PlaceholderText = "Pesquisar projetos, templates, documentos...",
                BackColor = CxTheme.Surface,
                ForeColor = CxTheme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = CxFonts.Text(9.5f)
            };

            Controls.Add(_profileButton);
            Controls.Add(_licenseBadge);
            Controls.Add(_searchBox);
            Controls.Add(_pageTitleLabel);
        }

        public void SetPage(string title)
        {
            _pageTitleLabel.Text = title;
        }
    }
}
