using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Components
{
    public class CxSidebarButton : UserControl
    {
        private readonly Label _iconLabel;
        private readonly Label _textLabel;

        private bool _active;

        public string ButtonKey { get; set; } = string.Empty;

        public string Icon
        {
            get => _iconLabel.Text;
            set => _iconLabel.Text = value;
        }

        public string TextValue
        {
            get => _textLabel.Text;
            set => _textLabel.Text = value;
        }

        public bool Active
        {
            get => _active;
            set
            {
                _active = value;
                ApplyState();
            }
        }

        public CxSidebarButton()
        {
            Height = 42;
            Dock = DockStyle.Top;
            Cursor = Cursors.Hand;
            BackColor = Color.Transparent;
            Padding = new Padding(10, 0, 10, 0);
            Margin = new Padding(0, 0, 0, 6);

            _iconLabel = new Label
            {
                Dock = DockStyle.Left,
                Width = 34,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = CxFonts.Icon(11),
                ForeColor = CxTheme.TextSecondary,
                Cursor = Cursors.Hand
            };

            _textLabel = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = CxFonts.Text(9.5f),
                ForeColor = CxTheme.TextSecondary,
                Cursor = Cursors.Hand
            };

            Controls.Add(_textLabel);
            Controls.Add(_iconLabel);

            AttachHoverEvents(this);
            AttachHoverEvents(_iconLabel);
            AttachHoverEvents(_textLabel);

            AttachChildClick(_iconLabel);
            AttachChildClick(_textLabel);
        }

        private void AttachHoverEvents(Control control)
        {
            control.MouseEnter += (_, _) =>
            {
                if (!Active)
                    BackColor = CxTheme.SurfaceLight;
            };

            control.MouseLeave += (_, _) =>
            {
                if (!Active)
                    BackColor = Color.Transparent;
            };
        }

        private void AttachChildClick(Control control)
        {
            control.Click += (_, e) =>
            {
                base.OnClick(e);
            };
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
        }

        private void ApplyState()
        {
            if (Active)
            {
                BackColor = CxTheme.Primary;
                _textLabel.ForeColor = Color.White;
                _iconLabel.ForeColor = Color.White;
            }
            else
            {
                BackColor = Color.Transparent;
                _textLabel.ForeColor = CxTheme.TextSecondary;
                _iconLabel.ForeColor = CxTheme.TextSecondary;
            }
        }
    }
}
