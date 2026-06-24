using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Navigation
{
    public class CxNavigationService
    {
        private readonly Panel _contentPanel;
        private readonly Action<string, string>? _onPageChanged;

        private readonly Dictionary<string, CxNavigationItem> _items = new();

        public CxNavigationService(
            Panel contentPanel,
            Action<string, string>? onPageChanged = null)
        {
            _contentPanel = contentPanel;
            _onPageChanged = onPageChanged;
        }

        public void Register(CxNavigationItem item)
        {
            if (string.IsNullOrWhiteSpace(item.Key))
                throw new ArgumentException("A chave da navegação não pode ser vazia.");

            _items[item.Key] = item;
        }

        public void Navigate(string key)
        {
            if (!_items.TryGetValue(key, out CxNavigationItem? item))
                return;

            UserControl page = item.PageFactory.Invoke();
            page.Dock = DockStyle.Fill;

            _contentPanel.SuspendLayout();
            _contentPanel.Controls.Clear();
            _contentPanel.Controls.Add(page);
            _contentPanel.ResumeLayout();

            if (page is ICxPage cortexPage)
                _onPageChanged?.Invoke(cortexPage.PageTitle, cortexPage.PageDescription);
            else
                _onPageChanged?.Invoke(item.Title, string.Empty);
        }

        public void NavigateTo(UserControl page)
        {
            page.Dock = DockStyle.Fill;

            _contentPanel.SuspendLayout();
            _contentPanel.Controls.Clear();
            _contentPanel.Controls.Add(page);
            _contentPanel.ResumeLayout();

            if (page is ICxPage cortexPage)
                _onPageChanged?.Invoke(cortexPage.PageTitle, cortexPage.PageDescription);
        }
    }
}
