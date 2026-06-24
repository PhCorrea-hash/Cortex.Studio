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
    public class ProfilePage : UserControl, ICxPage
    {
        public string PageTitle => "Perfil";
        public string PageDescription => "Dados do usuário, conta conectada e preferências pessoais.";

        public ProfilePage()
        {
            BackColor = CxTheme.Background;

            CxPageHeader header = new CxPageHeader
            {
                Title = "Perfil",
                Description = "Gerencie sua conta e informações pessoais.",
                Dock = DockStyle.Top
            };

            Controls.Add(header);
        }
    }
}
