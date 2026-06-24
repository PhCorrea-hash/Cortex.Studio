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
    public class SettingsPage : UserControl, ICxPage
    {
        public string PageTitle => "Configurações";
        public string PageDescription => "Aparência, caminhos, geração, documentos e preferências avançadas.";

        public SettingsPage()
        {
            BackColor = CxTheme.Background;

            CxPageHeader header = new CxPageHeader
            {
                Title = "Configurações",
                Description = "Personalize o comportamento do Cortex.Studio.",
                Dock = DockStyle.Top
            };

            Controls.Add(header);
        }
    }
}
