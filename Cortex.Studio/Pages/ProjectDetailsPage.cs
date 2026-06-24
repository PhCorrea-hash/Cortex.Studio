using Cortex.Studio.BusinessObjects.Entities;
using Cortex.Studio.Components;
using Cortex.Studio.Forms.Projects;
using Cortex.Studio.Global.Classes;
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
    public class ProjectDetailsPage : UserControl, ICxPage
    {
        public string PageTitle => _project.Name;

        public string PageDescription => _project.Description;

        private readonly CxProjectViewModel _project;

        private FlowLayoutPanel _tabsPanel = default!;
        private Panel _tabContentPanel = default!;

        private readonly List<CxTabButton> _tabButtons = new();

        private string _currentTab = "summary";

        public ProjectDetailsPage(CxProjectViewModel project)
        {
            _project = project;

            BackColor = CxTheme.Background;
            AutoScroll = true;

            BuildPage();
            RenderCurrentTab();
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

            BuildHeader(root);
            BuildActions(root);
            BuildTabs(root);
            BuildTabContent(root);
        }

        private void BuildHeader(Panel root)
        {
            Label title = new Label
            {
                Text = _project.Name,
                Location = new Point(0, 0),
                Size = new Size(760, 42),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(24),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label description = new Label
            {
                Text = _project.Description,
                Location = new Point(2, 42),
                Size = new Size(850, 28),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(10),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label badge = new Label
            {
                Text = $"{_project.MainTechnology} • {_project.ProjectType}",
                Location = new Point(0, 82),
                Size = new Size(360, 28),
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.PrimaryHover,
                Font = CxFonts.TextBold(8.5f),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label favoriteBadge = new Label
            {
                Text = _project.IsFavorite ? "★ Favorito" : "☆ Não favorito",
                Location = new Point(372, 82),
                Size = new Size(120, 28),
                BackColor = CxTheme.SurfaceLight,
                ForeColor = _project.IsFavorite ? CxTheme.Warning : CxTheme.TextMuted,
                Font = CxFonts.TextBold(8.5f),
                TextAlign = ContentAlignment.MiddleCenter
            };

            root.Controls.Add(favoriteBadge);
            root.Controls.Add(badge);
            root.Controls.Add(description);
            root.Controls.Add(title);
        }

        private void BuildActions(Panel root)
        {
            FlowLayoutPanel actionsPanel = new FlowLayoutPanel
            {
                Location = new Point(0, 135),
                Size = new Size(1120, 120),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            actionsPanel.Controls.Add(CreateAction("⚡", "Gerar Código", "Abrir o módulo de geração para este projeto."));
            actionsPanel.Controls.Add(CreateAction("📄", "Adicionar Documento", "Vincular ou processar documentos do projeto."));
            actionsPanel.Controls.Add(CreateAction("☑", "Criar Tarefa", "Adicionar uma nova pendência ao projeto."));
            actionsPanel.Controls.Add(CreateAction("📁", "Abrir Pasta", "Abrir diretório local do projeto."));

            root.Controls.Add(actionsPanel);
        }

        private CxActionCard CreateAction(string icon, string title, string description)
        {
            CxActionCard card = new CxActionCard
            {
                Icon = icon,
                Title = title,
                Description = description,
                Width = 260,
                Height = 100,
                Margin = new Padding(0, 0, 16, 0)
            };

            card.ActionClicked += (_, _) =>
            {
                MessageBox.Show(
                    $"Ação: {title}\nProjeto: {_project.Name}",
                    "Cortex.Studio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            return card;
        }

        private void BuildTabs(Panel root)
        {
            _tabsPanel = new FlowLayoutPanel
            {
                Location = new Point(0, 280),
                Size = new Size(1120, 46),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            AddTab("summary", "Resumo", true);
            AddTab("code", "Código", false);
            AddTab("documents", "Documentos", false);
            AddTab("tasks", "Tarefas", false);
            AddTab("templates", "Templates", false);
            AddTab("history", "Histórico", false);
            AddTab("settings", "Configurações", false);

            root.Controls.Add(_tabsPanel);
        }

        private void AddTab(string key, string text, bool active)
        {
            CxTabButton button = new CxTabButton
            {
                TabKey = key,
                Text = text,
                Active = active,
                Margin = new Padding(0, 0, 10, 0)
            };

            button.Click += (_, _) =>
            {
                _currentTab = key;
                SetActiveTab(key);
                RenderCurrentTab();
            };

            _tabButtons.Add(button);
            _tabsPanel.Controls.Add(button);
        }

        private void SetActiveTab(string key)
        {
            foreach (CxTabButton button in _tabButtons)
                button.Active = button.TabKey == key;
        }

        private void BuildTabContent(Panel root)
        {
            _tabContentPanel = new Panel
            {
                Location = new Point(0, 350),
                Size = new Size(1120, 590),
                BackColor = Color.Transparent
            };

            root.Controls.Add(_tabContentPanel);
        }

        private void RenderCurrentTab()
        {
            _tabContentPanel.SuspendLayout();
            _tabContentPanel.Controls.Clear();

            Control content = _currentTab switch
            {
                "summary" => BuildSummaryTab(),
                "code" => BuildCodeTab(),
                "documents" => BuildDocumentsTab(),
                "tasks" => BuildTasksTab(),
                "templates" => BuildTemplatesTab(),
                "history" => BuildHistoryTab(),
                "settings" => BuildSettingsTab(),
                _ => BuildSummaryTab()
            };

            content.Dock = DockStyle.Fill;
            _tabContentPanel.Controls.Add(content);

            _tabContentPanel.ResumeLayout();
        }

        private Control BuildSummaryTab()
        {
            Panel panel = new Panel
            {
                BackColor = Color.Transparent
            };

            FlowLayoutPanel metrics = new FlowLayoutPanel
            {
                Location = new Point(0, 0),
                Size = new Size(1120, 140),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            metrics.Controls.Add(new CxMetricCard
            {
                Title = "Tarefas abertas",
                Value = _project.OpenTasks.ToString(),
                Description = "Pendências vinculadas ao projeto"
            });

            metrics.Controls.Add(new CxMetricCard
            {
                Title = "Documentos",
                Value = _project.DocumentsCount.ToString(),
                Description = "Arquivos associados ao workspace"
            });

            metrics.Controls.Add(new CxMetricCard
            {
                Title = "Arquivos gerados",
                Value = _project.GeneratedFilesCount.ToString(),
                Description = "Saídas criadas pelo gerador"
            });

            metrics.Controls.Add(new CxMetricCard
            {
                Title = "Status",
                Value = _project.IsArchived ? "Arquivado" : "Ativo",
                Description = _project.LastUpdateDescription
            });

            CxCard infoCard = new CxCard
            {
                Location = new Point(0, 165),
                Size = new Size(540, 260)
            };

            AddInfoLine(infoCard, "Nome", _project.Name, 0);
            AddInfoLine(infoCard, "Tecnologia", _project.MainTechnology, 52);
            AddInfoLine(infoCard, "Tipo", _project.ProjectType, 104);
            AddInfoLine(infoCard, "Caminho", _project.Path, 156);

            CxCard activityCard = new CxCard
            {
                Location = new Point(580, 165),
                Size = new Size(540, 260)
            };

            AddActivityLine(activityCard, "Projeto aberto", "Agora há pouco", 0);
            AddActivityLine(activityCard, "Última alteração", _project.LastUpdateDescription, 52);
            AddActivityLine(activityCard, "Templates carregados", "Biblioteca local", 104);
            AddActivityLine(activityCard, "Workspace validado", "Sem erros encontrados", 156);

            panel.Controls.Add(activityCard);
            panel.Controls.Add(infoCard);
            panel.Controls.Add(metrics);

            return panel;
        }

        private Control BuildCodeTab()
        {
            return BuildPlaceholderTab(
                "Código",
                "Aqui ficará a integração com o módulo Cortex.Studio.CodeGenerator.",
                new[]
                {
                    "Gerar classe",
                    "Gerar controller",
                    "Gerar service",
                    "Gerar SQL",
                    "Abrir biblioteca de templates"
                });
        }

        private Control BuildDocumentsTab()
        {
            return BuildPlaceholderTab(
                "Documentos",
                "Aqui ficarão os documentos vinculados ao projeto.",
                new[]
                {
                    "Adicionar documento",
                    "Converter arquivo",
                    "Normalizar documento",
                    "Unir PDF",
                    "Ver histórico"
                });
        }

        private Control BuildTasksTab()
        {
            return BuildPlaceholderTab(
                "Tarefas",
                "Aqui ficará o gerenciamento de tarefas do projeto.",
                new[]
                {
                    "Criar tarefa",
                    "Ver kanban",
                    "Filtrar por prioridade",
                    "Acompanhar prazos",
                    "Histórico de tarefas"
                });
        }

        private Control BuildTemplatesTab()
        {
            return BuildPlaceholderTab(
                "Templates",
                "Aqui ficarão os templates usados neste projeto.",
                new[]
                {
                    "Templates de classe",
                    "Templates de controller",
                    "Templates SQL",
                    "Templates de documento",
                    "Templates personalizados"
                });
        }

        private Control BuildHistoryTab()
        {
            return BuildPlaceholderTab(
                "Histórico",
                "Aqui ficará o histórico de ações do projeto.",
                new[]
                {
                    "Gerações realizadas",
                    "Documentos processados",
                    "Tarefas alteradas",
                    "Configurações modificadas",
                    "Eventos importantes"
                });
        }

        private Control BuildSettingsTab()
        {
            return BuildPlaceholderTab(
                "Configurações",
                "Aqui ficarão as configurações específicas deste projeto.",
                new[]
                {
                    "Caminho do projeto",
                    "Namespace padrão",
                    "Linguagem principal",
                    "Templates padrão",
                    "Preferências de geração"
                });
        }

        private Control BuildPlaceholderTab(
            string title,
            string description,
            IEnumerable<string> items)
        {
            Panel panel = new Panel
            {
                BackColor = Color.Transparent
            };

            CxCard card = new CxCard
            {
                Location = new Point(0, 0),
                Size = new Size(700, 360)
            };

            Label titleLabel = new Label
            {
                Text = title,
                Location = new Point(0, 0),
                Size = new Size(620, 38),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(18),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label descriptionLabel = new Label
            {
                Text = description,
                Location = new Point(0, 44),
                Size = new Size(620, 30),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(10),
                TextAlign = ContentAlignment.MiddleLeft
            };

            card.Controls.Add(titleLabel);
            card.Controls.Add(descriptionLabel);

            int top = 96;

            foreach (string item in items)
            {
                Label itemLabel = new Label
                {
                    Text = $"• {item}",
                    Location = new Point(4, top),
                    Size = new Size(620, 28),
                    ForeColor = CxTheme.TextSecondary,
                    Font = CxFonts.Text(9.5f),
                    TextAlign = ContentAlignment.MiddleLeft
                };

                card.Controls.Add(itemLabel);
                top += 34;
            }

            panel.Controls.Add(card);

            return panel;
        }

        private void AddInfoLine(Control parent, string label, string value, int top)
        {
            Label labelControl = new Label
            {
                Text = label,
                Location = new Point(0, top),
                Size = new Size(500, 22),
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8.5f)
            };

            Label valueControl = new Label
            {
                Text = value,
                Location = new Point(0, top + 22),
                Size = new Size(500, 26),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(9.5f)
            };

            parent.Controls.Add(valueControl);
            parent.Controls.Add(labelControl);
        }

        private void AddActivityLine(Control parent, string title, string subtitle, int top)
        {
            Label titleControl = new Label
            {
                Text = title,
                Location = new Point(0, top),
                Size = new Size(500, 24),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(9.5f)
            };

            Label subtitleControl = new Label
            {
                Text = subtitle,
                Location = new Point(0, top + 24),
                Size = new Size(500, 22),
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8.5f)
            };

            parent.Controls.Add(subtitleControl);
            parent.Controls.Add(titleControl);
        }

        private void EditarProjeto(List<CxPackageConfig> availablePackages, List<CxGeneratorTemplate> availableTemplates, CxProjectConfig existingProjectConfig = null)
        {
            using CxProjectConfigModal modal = new CxProjectConfigModal(
                availablePackages,
                availableTemplates,
                existingProjectConfig
            );

            if (modal.ShowDialog() == DialogResult.OK)
            {
                CxProjectConfig updatedConfig = modal.ProjectConfig;
            }
        } 
    }
}
