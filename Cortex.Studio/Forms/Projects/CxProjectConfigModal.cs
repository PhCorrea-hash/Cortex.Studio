using Cortex.Studio.BusinessObjects.Classes;
using Cortex.Studio.BusinessObjects.Entities;
using Cortex.Studio.Global.Classes;
using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cortex.Studio.Forms.Projects
{
    public partial class CxProjectConfigModal : Form
    {

        private readonly List<Package> _availablePackages;
        private readonly List<CxGeneratorTemplate> _availableTemplates;

        private readonly CxProjectConfig _workingConfig;

        private TextBox _txtProjectName = default!;
        private TextBox _txtProjectDescription = default!;
        private TextBox _txtProjectBasePath = default!;
        private TextBox _txtProjectAlias = default!;

        private ListBox _lstModules = default!;
        private TextBox _txtModuleName = default!;

        private CheckedListBox _lstPackages = default!;

        private ListBox _lstDatabases = default!;
        private TextBox _txtDatabaseName = default!;
        private ComboBox _cbDatabaseType = default!;
        private ComboBox _cbDatabaseUsage = default!;
        private TextBox _txtConnectionString = default!;

        private Panel _templateLibraryPanel = default!;
        private TextBox _txtTemplateSearch = default!;
        private ComboBox _cbTemplateTypeFilter = default!;
        private ComboBox _cbTemplateOriginFilter = default!;
        private ComboBox _cbTemplateActionFilter = default!;
        private FlowLayoutPanel _templateCardsPanel = default!;
        private FlowLayoutPanel _selectedTemplatesPanel = default!;

        private readonly List<CxProjectDataBaseConfig> _databaseConfigs = new();
        private readonly List<CxGeneratorTemplate> _selectedTemplates = new();

        public CxProjectConfig ProjectConfig { get; private set; }

        public CxProjectConfigModal(
            IEnumerable<CxPackageConfig> availablePackages,
            IEnumerable<CxGeneratorTemplate> availableTemplates,
            CxProjectConfig? projectConfig = null)
        {
            _availablePackages = Package.GetAllAsync().Result.ToList();
            _availableTemplates = availableTemplates?.ToList() ?? new List<CxGeneratorTemplate>();

            _workingConfig = CloneConfig(projectConfig ?? CreateEmptyConfig());
            ProjectConfig = _workingConfig;

            InitializeModal();
            BuildLayout();
            LoadConfigIntoFields();
        }

        private void LoadConfigIntoFields()
        {
            _txtProjectName.Text = _workingConfig.ProjectName;
            _txtProjectDescription.Text = _workingConfig.ProjectDescription;
            _txtProjectBasePath.Text = _workingConfig.ProjectBasePath;
            _txtProjectAlias.Text = _workingConfig.ProjectAlias;

            _lstModules.Items.Clear();

            if (_workingConfig.Modules.Count == 0)
                _workingConfig.Modules.Add("Core");

            foreach (string module in _workingConfig.Modules)
                _lstModules.Items.Add(module);

            _databaseConfigs.Clear();
            _databaseConfigs.AddRange(_workingConfig.DataBaseConfigs);
            RefreshDatabases();

            LoadPackages();
            LoadTemplates();

            RenderTemplateCards();
            RenderSelectedTemplates();
        }

        private void LoadPackages()
        {
            _lstPackages.Items.Clear();

            foreach (Package package in _availablePackages)
            {
                int index = _lstPackages.Items.Add(new PackageListItem(package));

                bool selected = _workingConfig.Packages.Any(x =>
                    x.Name.Equals(package.Name, StringComparison.OrdinalIgnoreCase) ||
                    x.Name.Equals(package.PackageLink, StringComparison.OrdinalIgnoreCase)
                );

                _lstPackages.SetItemChecked(index, selected);
            }
        }

        private void LoadTemplates()
        {
            _selectedTemplates.Clear();

            foreach (CxGeneratorTemplate template in _workingConfig.Templates)
                _selectedTemplates.Add(template);
        }

        private void SaveConfig()
        {
            if (string.IsNullOrWhiteSpace(_txtProjectName.Text))
            {
                MessageBox.Show(
                    "Informe o nome do projeto.",
                    "Projeto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                _txtProjectName.Focus();
                return;
            }

            _workingConfig.ProjectName = _txtProjectName.Text.Trim();
            _workingConfig.ProjectDescription = _txtProjectDescription.Text.Trim();
            _workingConfig.ProjectBasePath = _txtProjectBasePath.Text.Trim();
            _workingConfig.ProjectAlias = _txtProjectAlias.Text.Trim();

            _workingConfig.Modules = _lstModules.Items
                .Cast<object>()
                .Select(x => x.ToString() ?? string.Empty)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            _workingConfig.Packages = _lstPackages.CheckedItems
                .Cast<PackageListItem>()
                .Select(x => new Package
                {
                    Name = x.Package.Name,
                    Version = string.IsNullOrWhiteSpace(x.Package.Version)
                        ? "1.0.0"
                        : x.Package.Version,
                    PackageLink = x.Package.PackageLink
                })
                .ToList();

            _workingConfig.DataBaseConfigs = _databaseConfigs.ToList();
            _workingConfig.Templates = _selectedTemplates.ToList();

            ProjectConfig = _workingConfig;           

            DialogResult = DialogResult.OK;
            Close();
        }

        private void AddModule()
        {
            string moduleName = _txtModuleName.Text.Trim();

            if (string.IsNullOrWhiteSpace(moduleName))
                return;

            bool exists = _lstModules.Items
                .Cast<object>()
                .Any(x => string.Equals(x.ToString(), moduleName, StringComparison.OrdinalIgnoreCase));

            if (exists)
                return;

            _lstModules.Items.Add(moduleName);
            _txtModuleName.Clear();
        }

        private void EditModule()
        {
            if (_lstModules.SelectedIndex < 0)
                return;

            string selected = _lstModules.SelectedItem?.ToString() ?? string.Empty;

            if (selected.Equals("Core", StringComparison.OrdinalIgnoreCase))
                return;

            string moduleName = _txtModuleName.Text.Trim();

            if (string.IsNullOrWhiteSpace(moduleName))
                return;

            if (moduleName.Equals("Core", StringComparison.OrdinalIgnoreCase))
                return;

            _lstModules.Items[_lstModules.SelectedIndex] = moduleName;
            _txtModuleName.Clear();
        }

        private void RemoveModule()
        {
            if (_lstModules.SelectedIndex < 0)
                return;

            string selected = _lstModules.SelectedItem?.ToString() ?? string.Empty;

            if (selected.Equals("Core", StringComparison.OrdinalIgnoreCase))
                return;

            _lstModules.Items.RemoveAt(_lstModules.SelectedIndex);
            _txtModuleName.Clear();
        }

        private void AddDatabase()
        {
            CxProjectDataBaseConfig? db = ReadDatabaseFromFields();

            if (db == null)
                return;

            bool exists = _databaseConfigs.Any(x =>
                x.Name.Equals(db.Name, StringComparison.OrdinalIgnoreCase));

            if (exists)
                return;

            _databaseConfigs.Add(db);
            RefreshDatabases();
            ClearDatabaseFields();
        }

        private void EditDatabase()
        {
            if (_lstDatabases.SelectedIndex < 0)
                return;

            CxProjectDataBaseConfig? db = ReadDatabaseFromFields();

            if (db == null)
                return;

            _databaseConfigs[_lstDatabases.SelectedIndex] = db;
            RefreshDatabases();
            ClearDatabaseFields();
        }

        private void RemoveDatabase()
        {
            if (_lstDatabases.SelectedIndex < 0)
                return;

            _databaseConfigs.RemoveAt(_lstDatabases.SelectedIndex);
            RefreshDatabases();
            ClearDatabaseFields();
        }

        private CxProjectDataBaseConfig? ReadDatabaseFromFields()
        {
            string name = _txtDatabaseName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
                return null;

            if (!Enum.TryParse(_cbDatabaseType.Text, out ETypeDatabase typeDatabase))
                return null;

            if (!Enum.TryParse(_cbDatabaseUsage.Text, out ETypeDatabaseUsage usage))
                return null;

            return new CxProjectDataBaseConfig
            {
                Name = name,
                TypeDatabase = typeDatabase,
                Usage = usage,
                ConnectionString = _txtConnectionString.Text.Trim()
            };
        }

        private void FillDatabaseFields()
        {
            if (_lstDatabases.SelectedIndex < 0)
                return;

            CxProjectDataBaseConfig db = _databaseConfigs[_lstDatabases.SelectedIndex];

            _txtDatabaseName.Text = db.Name;
            _cbDatabaseType.SelectedItem = db.TypeDatabase.ToString();
            _cbDatabaseUsage.SelectedItem = db.Usage.ToString();
            _txtConnectionString.Text = db.ConnectionString;
        }

        private void RefreshDatabases()
        {
            _lstDatabases.Items.Clear();

            foreach (CxProjectDataBaseConfig db in _databaseConfigs)
                _lstDatabases.Items.Add($"{db.Name} | {db.TypeDatabase} | {db.Usage}");
        }

        private void ClearDatabaseFields()
        {
            _txtDatabaseName.Clear();
            _txtConnectionString.Clear();

            if (_cbDatabaseType.Items.Count > 0)
                _cbDatabaseType.SelectedIndex = 0;

            if (_cbDatabaseUsage.Items.Count > 0)
                _cbDatabaseUsage.SelectedIndex = 0;

            _lstDatabases.ClearSelected();
        }

        private void RenderTemplateCards()
        {
            if (_templateCardsPanel == null)
                return;

            _templateCardsPanel.Controls.Clear();

            IEnumerable<CxGeneratorTemplate> query = _availableTemplates;

            string search = _txtTemplateSearch?.Text?.Trim() ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    x.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    x.Description.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            string selectedType = _cbTemplateTypeFilter?.SelectedItem?.ToString() ?? "Todos";

            if (selectedType == "Classes")
                query = query.Where(x => x.TemplateType.ToString().Equals("Class", StringComparison.OrdinalIgnoreCase));

            if (selectedType == "Páginas")
                query = query.Where(x => x.TemplateType.ToString().Equals("Page", StringComparison.OrdinalIgnoreCase));

            string selectedOrigin = _cbTemplateOriginFilter?.SelectedItem?.ToString() ?? "Todas";

            if (selectedOrigin != "Todas")
            {
                query = query.Where(x =>
                    x.TemplateOrigin.ToString().Equals(selectedOrigin, StringComparison.OrdinalIgnoreCase));
            }

            string selectedAction = _cbTemplateActionFilter?.SelectedItem?.ToString() ?? "Todos";

            if (selectedAction == "Com ações")
                query = query.Where(x => x.HasAction);

            if (selectedAction == "Sem ações")
                query = query.Where(x => !x.HasAction);

            foreach (CxGeneratorTemplate template in query.OrderBy(x => x.Name))
                _templateCardsPanel.Controls.Add(CreateTemplateCard(template));
        }

        private void ToggleTemplate(CxGeneratorTemplate template)
        {
            CxGeneratorTemplate? current = _selectedTemplates.FirstOrDefault(x =>
                x.FilePath.Equals(template.FilePath, StringComparison.OrdinalIgnoreCase));

            if (current == null)
                _selectedTemplates.Add(template);
            else
                _selectedTemplates.Remove(current);

            RenderTemplateCards();
            RenderSelectedTemplates();
        }

        private static CxProjectConfig CreateEmptyConfig()
        {
            return new CxProjectConfig
            {
                ProjectName = string.Empty,
                ProjectDescription = string.Empty,
                ProjectBasePath = string.Empty,
                ProjectAlias = string.Empty,
                Modules = new List<string> { "Core" },
                Packages = new List<Package>(),
                DataBaseConfigs = new List<CxProjectDataBaseConfig>
                {
                    new CxProjectDataBaseConfig
                    {
                        Name = "App",
                        TypeDatabase = ETypeDatabase.PostgreSql,
                        Usage = ETypeDatabaseUsage.AppData,
                        ConnectionString = "Host=localhost;Port=5432;Database=app_db;Username=postgres;Password=123456"
                    }
                },
                Templates = new List<CxGeneratorTemplate>()
            };
        }

        private static CxProjectConfig CloneConfig(CxProjectConfig config)
        {
            return new CxProjectConfig
            {
                ProjectName = config.ProjectName,
                ProjectDescription = config.ProjectDescription,
                ProjectBasePath = config.ProjectBasePath,
                ProjectAlias = config.ProjectAlias,
                Modules = config.Modules?.ToList() ?? new List<string>(),
                Packages = config.Packages?
                    .Select(x => new Package
                    {
                        Name = x.Name,
                        Version = x.Version,
                        PackageLink = x.PackageLink
                    })
                    .ToList() ?? new List<Package>(),
                DataBaseConfigs = config.DataBaseConfigs?
                    .Select(x => new CxProjectDataBaseConfig
                    {
                        Name = x.Name,
                        TypeDatabase = x.TypeDatabase,
                        Usage = x.Usage,
                        ConnectionString = x.ConnectionString
                    })
                    .ToList() ?? new List<CxProjectDataBaseConfig>(),
                Templates = config.Templates?.ToList() ?? new List<CxGeneratorTemplate>()
            };
        }

        private sealed class PackageListItem
        {
            public Package Package { get; }

            public PackageListItem(Package package)
            {
                Package = package;
            }

            public override string ToString()
            {
                string version = string.IsNullOrWhiteSpace(Package.Version)
                    ? "1.0.0"
                    : Package.Version;

                if (!string.IsNullOrWhiteSpace(Package.Name))
                    return $"{Package.Name} ({Package.Name}) • v{version}";

                return $"{Package.Name} • v{version}";
            }
        }
    }
}
