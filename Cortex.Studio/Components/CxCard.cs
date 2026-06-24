using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Components
{
    public class CxCard : Panel
    {
        public CxCard()
        {
            BackColor = CxTheme.Surface;
            Padding = new Padding(18);
            Margin = new Padding(0, 0, 16, 16);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            using Pen borderPen = new Pen(CxTheme.Border);
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            e.Graphics.DrawRectangle(borderPen, rect);
        }
    }
}
