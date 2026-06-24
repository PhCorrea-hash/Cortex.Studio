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
    public class HistoryPage : UserControl, ICxPage
    {
        public string PageTitle => "Histórico";
        public string PageDescription => "Registro de gerações, documentos processados e ações recentes.";

        public HistoryPage()
        {
            BackColor = CxTheme.Background;

            CxPageHeader header = new CxPageHeader
            {
                Title = "Histórico",
                Description = "Acompanhe tudo que foi feito no Cortex.Studio.",
                Dock = DockStyle.Top
            };

            Controls.Add(header);
        }
    }
}
