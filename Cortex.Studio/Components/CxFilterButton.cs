using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Components
{
    public class CxFilterButton : Button
    {
        private bool _active;

        public string FilterKey { get; set; } = string.Empty;

        public bool Active
        {
            get => _active;
            set
            {
                _active = value;
                ApplyState();
            }
        }

        public CxFilterButton()
        {
            Height = 34;
            Width = 110;
            FlatStyle = FlatStyle.Flat;
            Font = CxFonts.TextBold(8.5f);
            Cursor = Cursors.Hand;
            FlatAppearance.BorderSize = 0;

            ApplyState();
        }

        private void ApplyState()
        {
            if (_active)
            {
                BackColor = CxTheme.Primary;
                ForeColor = Color.White;
            }
            else
            {
                BackColor = CxTheme.SurfaceLight;
                ForeColor = CxTheme.TextSecondary;
            }
        }
    }
}
