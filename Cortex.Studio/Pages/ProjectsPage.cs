using Cortex.Studio.BusinessObjects.Entities;
using Cortex.Studio.Components;
using Cortex.Studio.Configuration.Services;
using Cortex.Studio.Forms.Projects;
using Cortex.Studio.Global.Classes;
using Cortex.Studio.Global.Classes.Session;
using Cortex.Studio.Models;
using Cortex.Studio.Navigation;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Pages
{
    public class ProjectsPage : UserControl, ICxPage
    {
        public string PageTitle => "Projetos";

        public string PageDescription => "Gerencie workspaces, arquivos, tarefas e configurações por projeto.";

        private readonly List<CxProjectViewModel> _projects = new();

        private FlowLayoutPanel _projectsPanel = default!;
        private TextBox _searchBox = default!;
        private Label _resultLabel = default!;

        private string _currentFilter = "all";

        private readonly List<CxFilterButton> _filterButtons = new();
        public event EventHandler<CxProjectViewModel>? OpenProjectRequested;

        public ProjectsPage()
        {
            BackColor = CxTheme.Background;
            AutoScroll = true;

            LoadProjects();
            BuildPage();
            RenderProjects();
        }

        private void BuildPage()
        {
            Panel root = new Panel
            {
                Dock = DockStyle.Top,
                Height = 980,
                BackColor = Color.Transparent
            };

            Controls.Add(root);

            CxPageHeader header = new CxPageHeader
            {
                Title = "Projetos",
                Description = "Organize seus workspaces, códigos, documentos, tarefas e templates.",
                Location = new Point(0, 0),
                Width = 1000
            };

            root.Controls.Add(header);

            BuildActions(root);
            BuildFilters(root);
            BuildProjectsArea(root);
        }

        private void BuildActions(Panel root)
        {
            Button newProjectButton = CreatePrimaryButton("Novo Projeto");
            newProjectButton.Location = new Point(0, 100);
            newProjectButton.Click += (_, _) => ShowNewProjectMessage();

            Button importProjectButton = CreateSecondaryButton("Importar Projeto");
            importProjectButton.Location = new Point(138, 100);
            importProjectButton.Click += (_, _) => ShowImportProjectMessage();

            _searchBox = new TextBox
            {
                Location = new Point(780, 100),
                Size = new Size(340, 34),
                PlaceholderText = "Pesquisar projeto...",
                BackColor = CxTheme.Surface,
                ForeColor = CxTheme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = CxFonts.Text(9.5f)
            };

            _searchBox.TextChanged += (_, _) => RenderProjects();

            root.Controls.Add(newProjectButton);
            root.Controls.Add(importProjectButton);
            root.Controls.Add(_searchBox);
        }

        private void BuildFilters(Panel root)
        {
            FlowLayoutPanel filterPanel = new FlowLayoutPanel
            {
                Location = new Point(0, 160),
                Size = new Size(620, 42),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            AddFilterButton(filterPanel, "all", "Todos", true);
            AddFilterButton(filterPanel, "recent", "Recentes", false);
            AddFilterButton(filterPanel, "favorites", "Favoritos", false);
            AddFilterButton(filterPanel, "archived", "Arquivados", false);

            _resultLabel = new Label
            {
                Location = new Point(780, 164),
                Size = new Size(340, 30),
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8.5f),
                TextAlign = ContentAlignment.MiddleRight
            };

            root.Controls.Add(filterPanel);
            root.Controls.Add(_resultLabel);
        }

        private void BuildProjectsArea(Panel root)
        {
            _projectsPanel = new FlowLayoutPanel
            {
                Location = new Point(0, 230),
                Size = new Size(1140, 700),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            root.Controls.Add(_projectsPanel);
        }

        private void AddFilterButton(
            FlowLayoutPanel panel,
            string key,
            string text,
            bool active)
        {
            CxFilterButton button = new CxFilterButton
            {
                FilterKey = key,
                Text = text,
                Active = active,
                Margin = new Padding(0, 0, 10, 0)
            };

            button.Click += (_, _) =>
            {
                _currentFilter = key;
                SetActiveFilter(key);
                RenderProjects();
            };

            _filterButtons.Add(button);
            panel.Controls.Add(button);
        }

        private void SetActiveFilter(string key)
        {
            foreach (CxFilterButton button in _filterButtons)
                button.Active = button.FilterKey == key;
        }

        private void RenderProjects()
        {
            IEnumerable<CxProjectViewModel> query = _projects;

            string search = _searchBox?.Text?.Trim() ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(project =>
                    project.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    project.Description.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    project.MainTechnology.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    project.ProjectType.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            query = _currentFilter switch
            {
                "recent" => query.Where(project => !project.IsArchived),
                "favorites" => query.Where(project => project.IsFavorite),
                "archived" => query.Where(project => project.IsArchived),
                _ => query.Where(project => !project.IsArchived)
            };

            List<CxProjectViewModel> result = query.ToList();

            _projectsPanel.SuspendLayout();
            _projectsPanel.Controls.Clear();

            if (result.Count == 0)
            {
                _projectsPanel.Controls.Add(CreateEmptyState());
            }
            else
            {
                foreach (CxProjectViewModel project in result)
                {
                    CxProjectCard card = new CxProjectCard
                    {
                        Project = project,
                        Margin = new Padding(0, 0, 18, 18)
                    };

                    card.OpenRequested += (_, selectedProject) =>
                    {
                        OpenProjectRequested?.Invoke(this, selectedProject);
                    };

                    card.SettingsRequested += (_, selectedProject) =>
                    {
                        ShowProjectSettingsMessage(selectedProject);
                    };

                    _projectsPanel.Controls.Add(card);
                }
            }

            _projectsPanel.ResumeLayout();

            if (_resultLabel != null)
                _resultLabel.Text = $"{result.Count} projeto(s) encontrado(s)";
        }

        private Control CreateEmptyState()
        {
            Panel emptyPanel = new Panel
            {
                Width = 1080,
                Height = 260,
                BackColor = CxTheme.Surface,
                Padding = new Padding(24)
            };

            Label title = new Label
            {
                Text = "Nenhum projeto encontrado",
                Location = new Point(24, 54),
                Size = new Size(600, 34),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(16)
            };

            Label description = new Label
            {
                Text = "Tente mudar os filtros, pesquisar por outro termo ou criar um novo projeto.",
                Location = new Point(24, 92),
                Size = new Size(780, 28),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(10)
            };

            Button newButton = CreatePrimaryButton("Criar Novo Projeto");
            newButton.Location = new Point(24, 142);
            newButton.Click += (_, _) => ShowNewProjectMessage();

            emptyPanel.Controls.Add(newButton);
            emptyPanel.Controls.Add(description);
            emptyPanel.Controls.Add(title);

            return emptyPanel;
        }

        private Button CreatePrimaryButton(string text)
        {
            Button button = new Button
            {
                Text = text,
                Size = new Size(124, 34),
                BackColor = CxTheme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(9),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }

        private Button CreateSecondaryButton(string text)
        {
            Button button = new Button
            {
                Text = text,
                Size = new Size(136, 34),
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(9),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }

        private void ShowNewProjectMessage()
        {
            List<CxPackageConfig> packages = LoadAvailablePackages();
            List<CxGeneratorTemplate> templates = LoadAvailableTemplates();

            using CxProjectConfigModal modal = new CxProjectConfigModal(
                packages,
                templates
            );

            DialogResult result = modal.ShowDialog();

            if (result != DialogResult.OK)
                return;

            CxProjectConfig config = modal.ProjectConfig;

            // daqui para baixo é com sua lógica
            // salvar config
            // gerar projeto
            // adicionar na lista visual
            // abrir ProjectDetailsPage

            CxProjectViewModel project = new CxProjectViewModel
            {
                Name = config.ProjectName,
                Description = config.ProjectDescription,
                MainTechnology = "Cortex",
                ProjectType = $"{config.Modules.Count} módulo(s)",
                LastUpdateDescription = "Criado agora",
                Path = config.ProjectBasePath,
                IsFavorite = false,
                IsArchived = false,
                OpenTasks = 0,
                DocumentsCount = 0,
                GeneratedFilesCount = config.Templates.Count
            };

            _projects.Insert(0, project);

            _currentFilter = "all";
            SetActiveFilter("all");

            RenderProjects();

            OpenProjectRequested?.Invoke(this, project);
        }

        private List<CxPackageConfig> LoadAvailablePackages()
        {
            return new List<CxPackageConfig>();
        }

        private List<CxGeneratorTemplate> LoadAvailableTemplates()
        {
            return new List<CxGeneratorTemplate>();
        }

        private void ShowImportProjectMessage()
        {
            MessageBox.Show(
                "Aqui vamos abrir o seletor para importar um projeto existente.",
                "Importar Projeto",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ShowOpenProjectMessage(CxProjectViewModel project)
        {
            MessageBox.Show(
                $"Abrir projeto: {project.Name}",
                "Abrir Projeto",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ShowProjectSettingsMessage(CxProjectViewModel project)
        {
            MessageBox.Show(
                $"Abrir configurações do projeto: {project.Name}",
                "Configurações do Projeto",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void LoadProjects()
        {
            var projsPath = CxConfigurationService.CurrentConfig.Desenvolvimento.DiretorioAplicacoes;
            var prefixs = CxConfigurationService.CurrentConfig.Desenvolvimento.PrefixosDesenvolvimento;

            var projetos = Directory.GetDirectories(projsPath).ToList();
            var filtrados = projetos.Where(p => prefixs.Any(prefix => Path.GetFileName(p).Contains(prefix))).ToList();
            foreach (var p in filtrados)
            {
                _projects.Add(new CxProjectViewModel
                {
                    Name = Path.GetFileNameWithoutExtension(p),
                    Description = "Projeto carregado do diretório de desenvolvimento",
                    MainTechnology = "Desconhecida",
                    ProjectType = "Desconecido",
                    LastUpdateDescription = "Desconecido",
                    Path = p,
                    IsFavorite = false,
                    IsArchived = false,
                    OpenTasks = 0,
                    DocumentsCount = 0,
                    GeneratedFilesCount = 0
                });
            }
        }
    }
}
