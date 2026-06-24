using Cortex.Studio.BusinessObjects.Classes;
using Cortex.Studio.Components;
using Cortex.Studio.Forms.Biblioteca;
using Cortex.Studio.Global.Classes;
using Cortex.Studio.Global.Classes.Data.Utils;
using Cortex.Studio.Global.Enums;
using Cortex.Studio.Global.Utils;
using Cortex.Studio.Navigation;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Pages.Biblioteca
{
    public class PackagesPage : CxBaseListPage<Package>
    {
        protected override string GetPageTitle() => "Pacotes e Frameworks";
        protected override string GetPageDescription() => "Gerencie suas bibliotecas base.";

        // O construtor é desnecessário se você não tiver lógica nova, 
        // mas se precisar de algo, lembre que o pai já chama BuildBaseLayout()
        public PackagesPage()
        {
            // Ao invés de LoadPackages(), use o método RefreshData() da classe base
            _ = RefreshData();
        }

        protected override async Task<IEnumerable<Package>> FetchDataAsync(string searchTerm)
        {
            if (!string.IsNullOrEmpty(searchTerm))
                Query.WhereCondition = searchTerm;               
            else 
                Query.WhereCondition = "";
            var dac = new ServerDataAccess<Package>(Query);
            return await dac.RetrieveListAsync();
        }

        protected override CxCardViewModel MapToViewModel(Package pkg) => new CxCardViewModel
        {
            IconText = "📦",
            Title = pkg.Name,
            Subtitle = "Framework / Repositório",
            BadgeText = $"v{pkg.Version}",
            BadgeColor = CxTheme.Primary,
            FooterText = pkg.PackageLink
        };

        protected override void OnItemClicked(Package pkg) => OpenPackageModal(pkg);

        protected override List<CxFilterField> GetFilters()
        {
            return new List<CxFilterField>
            {
                new CxFilterField { Label = "Pesquisar", PropertyName = nameof(Package.Name), CurrentValue = "", Type = CxFilterType.Text}
            };
        }

        private void OpenPackageModal(Package packageToEdit = null)
        {
            using (var modal = new PackageFormModal(packageToEdit))
            {
                if (modal.ShowDialog() == DialogResult.OK)
                {
                    CxMessage.Show("Pacote guardado com sucesso!", CxMessageType.Success);
                    RefreshData();
                }
            }
        }
    }
}
