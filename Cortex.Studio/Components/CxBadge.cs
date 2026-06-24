using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Components
{
    public class CxBadge : Label
    {
        public CxBadge()
        {
            AutoSize = false;
            Height = 28;
            Width = 90;
            TextAlign = ContentAlignment.MiddleCenter;
            Font = CxFonts.TextBold(8.5f);
            ForeColor = Color.White;
            BackColor = CxTheme.Primary;
        }
    }
}
