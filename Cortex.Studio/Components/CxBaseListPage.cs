using Cortex.Studio.Global.Classes.Data.Classes;
using Cortex.Studio.Global.Utils;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Components
{
    public abstract class CxBaseListPage<T> : UserControl where T : class
    {
        // Componentes Padrão que todas as telas terão
        protected FlowLayoutPanel _cardsContainer = default!;
        protected CxCardGrid<T> _grid = default!;
        protected FlowLayoutPanel _filtersPanel = default!;
        protected CxSpinner _loadingSpinner = default!;
        protected List<CxFilterField> _filters = new();
        protected ObjectDataQuery Query = new ObjectDataQuery();
        protected List<string> Filtros = new();

        public CxBaseListPage()
        {
            BackColor = CxTheme.Background;
            Dock = DockStyle.Fill;
            BuildBaseLayout();
            BuildFilters();
        }

        private void BuildBaseLayout()
        {
            // Header e Container Principal já desenhados aqui!
            CxDesignUtils.BuildHeader(this, GetPageTitle(), GetPageDescription(), new Point(24, 24));

            // Filtro e Search
            _filtersPanel = new FlowLayoutPanel { Location = new Point(24, 100), Size = new Size(1100, 60), FlowDirection = FlowDirection.LeftToRight };
            Controls.Add(_filtersPanel);

            // Container para o grid
            _grid = new CxCardGrid<T> { Location = new Point(24, 150), Size = new Size(1100, 600) };
            _grid.ItemClicked += (s, item) => OnItemClicked(item);
            Controls.Add(_grid);

            // O pai cria o Spinner
            _loadingSpinner = new CxSpinner { Location = new Point(500, 400), Visible = false };
            Controls.Add(_loadingSpinner);
            _loadingSpinner.BringToFront();
        }

        // Métodos que as páginas filhas devem implementar (o "contrato")
        protected abstract List<CxFilterField> GetFilters();
        protected abstract string GetPageTitle();
        protected abstract string GetPageDescription();
        protected abstract Task<IEnumerable<T>> FetchDataAsync(string searchTerm);
        protected abstract CxCardViewModel MapToViewModel(T item);
        protected abstract void OnItemClicked(T item);

        // A lógica de carregamento é reutilizada!
        protected void BuildFilters()
        {
            _filters = GetFilters();
            foreach (var field in _filters)
            {
                var operador = "";

                switch (field.Type)
                {
                    case CxFilterType.Text:
                        _filtersPanel.Controls.Add(CxDesignUtils.CreateTextBox("Pesquisar...", field.CurrentValue?.ToString() ?? string.Empty, value =>
                        {
                            field.CurrentValue = value;
                            string filterPrefix = $"{field.PropertyName} ILIKE";
                            Filtros.RemoveAll(f => f.StartsWith(filterPrefix));
                            if (!string.IsNullOrWhiteSpace(value))
                            {
                                Filtros.Add($"{filterPrefix} '%{value}%'");
                            }
                            _ = RefreshData();
                        }, width: 300));
                        break;
                    case CxFilterType.ComboBox:
                        _filtersPanel.Controls.Add(CxDesignUtils.CreateComboBox("Selecione", field.Options, field.CurrentValue?.ToString() ?? string.Empty, value =>
                        {
                            field.CurrentValue = value;                           
                            Filtros.Add($"{field.PropertyName} ILIKE '%{value}%'");
                            RefreshData().ConfigureAwait(false);
                        }, width: 300));
                        break;
                    case CxFilterType.Date:
                        _filtersPanel.Controls.Add(CxDesignUtils.CreateDateInput("Data", CxObjectUtils.TryConvert(field.CurrentValue), value =>
                        {
                            field.CurrentValue = value;
                            Filtros.Add($"{field.PropertyName} LIKE '%{value}%'");
                            RefreshData().ConfigureAwait(false);
                        }, width: 300));
                        break;
                }                                  
            }
        }

        protected async Task RefreshData()
        {
            _loadingSpinner.Start();

            var strFilro = "";

            if (Filtros.Count > 0)
            {
                strFilro = String.Join(" AND ", Filtros.ToArray());
            }
            var data = await FetchDataAsync(strFilro);
            _grid.BindData(data, MapToViewModel);

            _loadingSpinner.Stop();
        }
    }
}
