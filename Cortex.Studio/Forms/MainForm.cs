using Cortex.Studio.Global.Classes.Session;
using Cortex.Studio.Global.Environment;
using Cortex.Studio.Layout;
using Cortex.Studio.Navigation;
using Cortex.Studio.Pages;
using Cortex.Studio.Pages.Biblioteca;
using Cortex.Studio.Pages.CodeGeneration;
using Cortex.Studio.Pages.Configuration;
using Cortex.Studio.Pages.Information;
using Cortex.Studio.Pages.ProjectManagement;
using Cortex.Studio.ProjectManagement.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cortex.Studio.Forms
{
    public partial class MainForm : Form
    {
        private CxSidebar _sidebar = default!;
        private CxTopbar _topbar = default!;
        private Panel _contentPanel = default!;

        private CxNavigationService _navigation = default!;

        public MainForm()
        {         
            InitializeComponent();
            BuildLayout();
            RegisterPages();

            _sidebar.SetActive("dashboard");
            _navigation.Navigate("dashboard");
            CxWorkspaceEnvironment.Initialize(this);
        }

        private void RegisterPages()
        {
            _navigation.Register(new CxNavigationItem
            {
                Key = "dashboard",
                Title = "Início",
                Icon = "⌂",
                PageFactory = () => new DashboardPage()
            });

            _navigation.Register(new CxNavigationItem
            {
                Key = "projects",
                Title = "Projetos",
                Icon = "▣",
                PageFactory = () =>
                {
                    ProjectsPage page = new ProjectsPage();

                    page.OpenProjectRequested += (_, project) =>
                    {
                        ProjectDetailsPage detailsPage = new ProjectDetailsPage(project);
                        _navigation.NavigateTo(detailsPage);
                    };

                    return page;
                }
            });

            _navigation.Register(new CxNavigationItem
            {
                Key = "tasks",
                Title = "Tarefas",
                Icon = "☑",
                PageFactory = () => new TasksPage()
            });

            _navigation.Register(new CxNavigationItem
            {
                Key = "code-generator",
                Title = "Gerador de Código",
                Icon = "⚡",
                PageFactory = () =>
                {
                    CxProjectSelectionPage page = new CxProjectSelectionPage();

                    page.ProjectSelectedToOpen += (_, project) =>
                    {
                        PathProvider.CurrentProject = project.ProjectBasePath;
                        CxCodeGenerationWorkspacePage detailsPage = new CxCodeGenerationWorkspacePage(project);
                        _navigation.NavigateTo(detailsPage);
                    };

                    return page;
                }
            });

            _navigation.Register(new CxNavigationItem
            {
                Key = "database-manager",
                Title = "Gerenciar Bancos de Dados",
                Icon = "🗄",
                PageFactory = () => new DbManagerHome()
            });

            _navigation.Register(new CxNavigationItem
            {
                Key = "documents",
                Title = "Documentos",
                Icon = "📄",
                PageFactory = () => new DocumentsPage()
            });

            _navigation.Register(new CxNavigationItem
            {
                Key = "profile",
                Title = "Perfil",
                Icon = "◉",
                PageFactory = () => new ProfilePage()
            });

            _navigation.Register(new CxNavigationItem
            {
                Key = "license",
                Title = "Licenças",
                Icon = "◆",
                PageFactory = () => new LicensePage()
            });

            _navigation.Register(new CxNavigationItem
            {
                Key = "settings",
                Title = "Configurações",
                Icon = "⚙",
                PageFactory = () => new ConfigurationPage()
            });

            _navigation.Register(new CxNavigationItem
            {
                Key = "history",
                Title = "Histórico",
                Icon = "↺",
                PageFactory = () => new HistoryPage()
            });

            _navigation.Register(new CxNavigationItem
            {
                Key = "terminal",
                Title = "Terminal",
                Icon = ">_",
                PageFactory = () => new TerminalPage()
            });

            _navigation.Register(new CxNavigationItem
            {
                Key = "gerencproj",
                Title = "Projetos",
                Icon = "▣",
                PageFactory = () =>
                {
                    CxProjetosServicoPage page = new CxProjetosServicoPage();

                    page.OpenProjectRequested += (_, projeto) =>
                    {
                        CxProjetoServicoWorkspacePage workspace = new CxProjetoServicoWorkspacePage(projeto);
                        _navigation.NavigateTo(workspace);
                    };

                    return page;
                }
            });

            _navigation.Register(new CxNavigationItem
            {
                Key = "packs",
                Title = "Pacotes",
                Icon = "📦",
                PageFactory = () =>
                {
                    var page = new PackagesPage();
                    return page;
                }

            });

            _navigation.Register(new CxNavigationItem
            {
                Key = "templates",
                Title = "Templates",
                Icon = "▧",
                PageFactory = () =>
                {
                    var page = new TemplatesPage();

                    // Escuta o evento de abrir
                    page.TemplateSelectedToOpen += (_, template) =>
                    {
                        var formPage = new TemplateFormPage(template);

                        // Escuta o evento de voltar do formulário e chama o router
                        formPage.BackRequested += (s, args) => _navigation.Navigate("templates");

                        _navigation.NavigateTo(formPage);
                    };

                    return page;
                }
            });

            _navigation.Register(new CxNavigationItem
            {
                Key = "models",
                Title = "Modelos",
                Icon = "▱",
                PageFactory = () =>
                {
                    var page = new ModelosPage();

                    // Escuta o evento de abrir
                    page.ModelSelectedToOpen += (_, modelPath) =>
                    {
                        var formPage = new Model3DFormPage(); // Você pode passar o modelPath no construtor depois

                        // Escuta o evento de voltar
                        formPage.BackRequested += (s, args) => _navigation.Navigate("models");

                        _navigation.NavigateTo(formPage);
                    };

                    return page;
                }
            });

            _navigation.Register(new CxNavigationItem
            {
                Key = "errors",
                Title = "Erros Comuns",
                Icon = "⚠",
                PageFactory = () => new CommonErrorsPage()
            });

            _navigation.Register(new CxNavigationItem
            {
                Key = "mindmap",
                Title = "Mapas Mentais",
                Icon = "⎈",
                PageFactory = () => new MindMapPage()
            });
        }

    }
}
