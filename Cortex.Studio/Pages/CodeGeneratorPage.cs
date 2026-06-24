using Cortex.Studio.Components;
using Cortex.Studio.Navigation;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Pages
{
    public class CodeGeneratorPage : UserControl, ICxPage
    {
        public string PageTitle => "Gerador de Código";
        public string PageDescription => "Use templates para gerar classes, controllers, services, SQL e interfaces.";

        public CodeGeneratorPage()
        {
            BackColor = CxTheme.Background;

            CxPageHeader header = new CxPageHeader
            {
                Title = "Gerador de Código",
                Description = "Escolha um tipo de geração para começar.",
                Dock = DockStyle.Top
            };

            Controls.Add(header);
        }
    }
}
