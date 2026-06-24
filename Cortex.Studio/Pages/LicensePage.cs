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
    public class LicensePage : UserControl, ICxPage
    {
        public string PageTitle => "Licenças";
        public string PageDescription => "Gerencie sua chave, plano, validade e recursos disponíveis.";

        public LicensePage()
        {
            BackColor = CxTheme.Background;

            CxPageHeader header = new CxPageHeader
            {
                Title = "Licenças",
                Description = "Veja o status da sua licença e os recursos disponíveis.",
                Dock = DockStyle.Top
            };

            Controls.Add(header);
        }
    }
}
