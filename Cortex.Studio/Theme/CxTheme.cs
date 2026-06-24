using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Theme
{
    public class CxTheme
    {
        public static readonly Color Background = Color.FromArgb(17, 18, 23);
        public static readonly Color Surface = Color.FromArgb(24, 26, 32);
        public static readonly Color SurfaceLight = Color.FromArgb(31, 34, 42);
        public static readonly Color SurfaceHover = Color.FromArgb(39, 43, 54);

        public static readonly Color Border = Color.FromArgb(48, 52, 64);

        public static readonly Color TextPrimary = Color.FromArgb(244, 244, 245);
        public static readonly Color TextSecondary = Color.FromArgb(161, 161, 170);
        public static readonly Color TextMuted = Color.FromArgb(113, 113, 122);

        public static readonly Color Primary = Color.FromArgb(124, 58, 237);
        public static readonly Color PrimaryHover = Color.FromArgb(139, 92, 246);

        public static readonly Color Blue = Color.FromArgb(37, 99, 235);
        public static readonly Color Success = Color.FromArgb(34, 197, 94);
        public static readonly Color Warning = Color.FromArgb(245, 158, 11);
        public static readonly Color Danger = Color.FromArgb(239, 68, 68);

        public static readonly Color Transparent = Color.Transparent;
    }
}
