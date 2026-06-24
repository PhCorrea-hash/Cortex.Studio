using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Components
{
    public class CxCardViewModel
    {
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;

        // Ex: Para a versão do Pacote ou Status do Projeto
        public string BadgeText { get; set; } = string.Empty;
        public Color BadgeColor { get; set; } = Color.Gray;

        // Ex: Para o link do Github ou Responsável do Projeto
        public string FooterText { get; set; } = string.Empty;
        public string IconText { get; set; } = "📄";
    }
}
