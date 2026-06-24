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
    public class TasksPage : UserControl, ICxPage
    {
        public string PageTitle => "Tarefas";
        public string PageDescription => "Organize pendências, prioridades e atividades por projeto.";

        public TasksPage()
        {
            BackColor = CxTheme.Background;

            CxPageHeader header = new CxPageHeader
            {
                Title = "Tarefas",
                Description = "Acompanhe o fluxo de trabalho dos seus projetos.",
                Dock = DockStyle.Top
            };

            Controls.Add(header);
        }
    }
}
