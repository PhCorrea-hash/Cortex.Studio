using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Theme
{
    public class CxFonts
    {
        public static Font Title(float size = 20)
        {
            return new Font("Segoe UI", size, FontStyle.Bold);
        }

        public static Font Subtitle(float size = 10)
        {
            return new Font("Segoe UI", size, FontStyle.Regular);
        }

        public static Font Text(float size = 10)
        {
            return new Font("Segoe UI", size, FontStyle.Regular);
        }

        public static Font TextBold(float size = 10)
        {
            return new Font("Segoe UI", size, FontStyle.Bold);
        }

        public static Font Mono(float size = 9)
        {
            return new Font("Consolas", size, FontStyle.Regular);
        }

        public static Font Icon(float size = 13)
        {
            return new Font("Segoe UI Emoji", size, FontStyle.Regular);
        }
    }
}
