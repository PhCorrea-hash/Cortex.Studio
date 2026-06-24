using Cortex.Studio.BusinessObjects.Classes;
using Cortex.Studio.BusinessObjects.Entities;
using Cortex.Studio.CodeGenerator.Engines;
using Cortex.Studio.Components;
using Cortex.Studio.Global.Classes;
using Cortex.Studio.Global.Enums;
using Cortex.Studio.Global.Utils;
using Cortex.Studio.Navigation;
using Cortex.Studio.Theme;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Pages.CodeGeneration
{
    public class CxCodeGenerationWorkspacePage : UserControl, ICxPage
    {
        public string PageTitle => "Geração de Código";

        public string PageDescription => $"Workspace de geração para {_project.ProjectName}";

        private readonly CxProjectConfig _project;

        private Panel _sidebar = default!;
        private Panel _contentHost = default!;
        private FlowLayoutPanel _stackMenuPanel = default!;

        private Label _projectTitleLabel = default!;
        private Label _projectDescriptionLabel = default!;

        private TreeView? _treeCsharp;
        private TreeView? _treeAngular;
        private TreeView? _treeFlutter;

        private Dictionary<string, List<CxTable>> _tablesByModule = new();
        private Dictionary<string, List<CxPageMetadata>> _angularFormsByModule = new();
        private Dictionary<string, List<CxPageMetadata>> _flutterFormsByModule = new();

        public CxCodeGenerationWorkspacePage(CxProjectConfig project)
        {
            _project = project;

            BackColor = CxTheme.Background;

            BuildLayout();
            LoadVisualData();
            BuildStacksByProjectPackages();
            ShowWorkspaceDashboard();
        }

        private void BuildLayout()
        {
            _sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 290,
                BackColor = CxTheme.Surface,
                Padding = new Padding(16, 18, 16, 18)
            };

            _contentHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CxTheme.Background,
                Padding = new Padding(24)
            };

            Controls.Add(_contentHost);
            Controls.Add(_sidebar);

            BuildSidebar();
        }

        private void BuildSidebar()
        {
            Label appTitle = new Label
            {
                Text = "Code Workspace",
                Dock = DockStyle.Top,
                Height = 32,
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(15),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label subtitle = new Label
            {
                Text = "Projeto de desenvolvimento",
                Dock = DockStyle.Top,
                Height = 24,
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8.5f),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Panel projectCard = new Panel
            {
                Dock = DockStyle.Top,
                Height = 118,
                BackColor = CxTheme.SurfaceLight,
                Padding = new Padding(14),
                Margin = new Padding(0, 16, 0, 16)
            };

            _projectTitleLabel = new Label
            {
                Text = _project.ProjectName,
                Dock = DockStyle.Top,
                Height = 28,
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(11),
                AutoEllipsis = true
            };

            _projectDescriptionLabel = new Label
            {
                Text = string.IsNullOrWhiteSpace(_project.ProjectDescription)
                    ? "Sem descrição."
                    : _project.ProjectDescription,
                Dock = DockStyle.Top,
                Height = 42,
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(8.5f),
                AutoEllipsis = true
            };

            Label aliasLabel = new Label
            {
                Text = string.IsNullOrWhiteSpace(_project.ProjectAlias)
                    ? "Alias não informado"
                    : $"Alias: {_project.ProjectAlias}",
                Dock = DockStyle.Top,
                Height = 22,
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8),
                AutoEllipsis = true
            };

            projectCard.Controls.Add(aliasLabel);
            projectCard.Controls.Add(_projectDescriptionLabel);
            projectCard.Controls.Add(_projectTitleLabel);

            TableLayoutPanel actionPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 42,
                ColumnCount = 3,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 14)
            };

            actionPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            actionPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            actionPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));

            Button saveButton = CreateTopActionButton("Salvar", CxTheme.Success);
            Button utilsButton = CreateTopActionButton("Utils", CxTheme.SurfaceLight);
            Button generateButton = CreateTopActionButton("Gerar", CxTheme.Primary);

            saveButton.Click += (_, _) => SaveVisualCache();
            utilsButton.Click += (_, _) => OpenUtilitiesModal();
            generateButton.Click += (_, _) => OpenGenerationModal();

            actionPanel.Controls.Add(saveButton, 0, 0);
            actionPanel.Controls.Add(utilsButton, 1, 0);
            actionPanel.Controls.Add(generateButton, 2, 0);

            _stackMenuPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            Panel bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 96,
                BackColor = Color.Transparent
            };

            Button settingsButton = CreateSidebarFooterButton("⚙ Configurações");
            Button closeButton = CreateSidebarFooterButton("↶ Voltar");

            settingsButton.Location = new Point(0, 8);
            closeButton.Location = new Point(0, 52);

            settingsButton.Click += (_, _) => ShowProjectSettings();
            closeButton.Click += (_, _) => ShowWorkspaceDashboard();

            bottomPanel.Controls.Add(settingsButton);
            bottomPanel.Controls.Add(closeButton);

            _sidebar.Controls.Add(_stackMenuPanel);
            _sidebar.Controls.Add(bottomPanel);
            _sidebar.Controls.Add(actionPanel);
            _sidebar.Controls.Add(projectCard);
            _sidebar.Controls.Add(subtitle);
            _sidebar.Controls.Add(appTitle);
        }

        #region Data Loading Logic

        private void LoadVisualData()
        {
            _tablesByModule = GetAppTables();
            _angularFormsByModule = GetAngularForms();
            _flutterFormsByModule = GetFlutterForms();

            // Garante que o projeto tenha os módulos mapeados nas chaves encontradas
            foreach (var module in _tablesByModule.Keys.Union(_angularFormsByModule.Keys).Union(_flutterFormsByModule.Keys))
            {
                if (!_project.Modules.Contains(module))
                    _project.Modules.Add(module);
            }

            if (_project.Modules.Count == 0)
            {
                _project.Modules.Add("Core");
                _tablesByModule["Core"] = new List<CxTable>();
                _angularFormsByModule["Core"] = new List<CxPageMetadata>();
                _flutterFormsByModule["Core"] = new List<CxPageMetadata>();
            }
        }

        private Dictionary<string, List<CxTable>> GetAppTables()
        {
            var dic = new Dictionary<string, List<CxTable>>();
            var path = Path.Combine(_project.ProjectBasePath, "07 METADATA", "Tables");

            if (!Directory.Exists(path)) return dic;

            foreach (var dir in Directory.GetDirectories(path))
            {
                var listTables = new List<CxTable>();
                foreach (var file in Directory.EnumerateFiles(dir, "*.json"))
                {
                    try
                    {
                        var table = JsonConvert.DeserializeObject<CxTable>(File.ReadAllText(file));
                        if (table != null) listTables.Add(table);
                    }
                    catch { /* Ignora arquivos corrompidos */ }
                }
                dic.Add(Path.GetFileName(dir), listTables);
            }
            return dic;
        }

        private Dictionary<string, List<CxPageMetadata>> GetAngularForms()
        {
            var dic = new Dictionary<string, List<CxPageMetadata>>();
            var path = Path.Combine(_project.ProjectBasePath, "07 METADATA", "Formularios", "Angular");

            if (!Directory.Exists(path)) return dic;

            foreach (var dir in Directory.GetDirectories(path))
            {
                var listForms = new List<CxPageMetadata>();
                foreach (var file in Directory.EnumerateFiles(dir, "*.json"))
                {
                    try
                    {
                        var form = JsonConvert.DeserializeObject<CxPageMetadata>(File.ReadAllText(file));
                        if (form != null) listForms.Add(form);
                    }
                    catch { }
                }
                dic.Add(Path.GetFileName(dir), listForms);
            }
            return dic;
        }

        private Dictionary<string, List<CxPageMetadata>> GetFlutterForms()
        {
            var dic = new Dictionary<string, List<CxPageMetadata>>();
            var path = Path.Combine(_project.ProjectBasePath, "07 METADATA", "Formularios", "Flutter");

            if (!Directory.Exists(path)) return dic;

            foreach (var dir in Directory.GetDirectories(path))
            {
                var listForms = new List<CxPageMetadata>();
                foreach (var file in Directory.EnumerateFiles(dir, "*.json"))
                {
                    try
                    {
                        var form = JsonConvert.DeserializeObject<CxPageMetadata>(File.ReadAllText(file));
                        if (form != null) listForms.Add(form);
                    }
                    catch { }
                }
                dic.Add(Path.GetFileName(dir), listForms);
            }
            return dic;
        }

        #endregion

        private void BuildStacksByProjectPackages()
        {
            _stackMenuPanel.Controls.Clear();

            AddStackButton("Visão Geral", "⌂", ShowWorkspaceDashboard);

            if (HasPackage("Cortex"))
                AddCsharpStack();

            if (HasPackage("AtlasWeb") || HasPackage("Angular"))
                AddAngularStack();

            if (HasPackage("AtlasMobileFlutter") || HasPackage("Flutter"))
                AddFlutterStack();

            if (HasPackage("AtlasMobileReact") || HasPackage("React"))
                AddSimpleStack("React Native", "⚛", ShowReactPlaceholder);

            if (HasPackage("Lyre"))
                AddSimpleStack("Lyre AI", "◇", ShowLyrePlaceholder);

            AddSimpleStack("SQL", "🗄", ShowSqlPlaceholder);
            AddSimpleStack("Templates", "▧", ShowTemplatesPlaceholder);
            AddSimpleStack("Histórico", "↺", ShowHistoryPlaceholder);
        }

        private bool HasPackage(string text)
        {
            return _project.Packages.Any(x =>
                (x.Name ?? string.Empty).Contains(text, StringComparison.OrdinalIgnoreCase) ||
                (x.PackageLink ?? string.Empty).Contains(text, StringComparison.OrdinalIgnoreCase));
        }

        private void AddCsharpStack()
        {
            Button button = CreateStackButton("C# / Tabelas", "▣");

            _treeCsharp = CreateExplorerTree();
            _treeCsharp.Visible = false;
            _treeCsharp.Height = 0;
            _treeCsharp.AfterSelect += (_, e) =>
            {
                if (e.Node?.Tag is CxTable table)
                    ShowTableEditor(table);
            };

            button.Click += (_, _) =>
            {
                ToggleTree(button, _treeCsharp, "C# / Tabelas");
                PopulateCsharpTree();
            };

            _stackMenuPanel.Controls.Add(button);
            _stackMenuPanel.Controls.Add(_treeCsharp);
        }

        private void AddAngularStack()
        {
            Button button = CreateStackButton("Angular Web", "🧩");

            _treeAngular = CreateExplorerTree();
            _treeAngular.Visible = false;
            _treeAngular.Height = 0;
            _treeAngular.AfterSelect += (_, e) =>
            {
                if (e.Node?.Tag is CxPageMetadata page)
                    ShowPageMetadataEditor(page, "Angular");
            };

            button.Click += (_, _) =>
            {
                ToggleTree(button, _treeAngular, "Angular Web");
                PopulateFormTree(_treeAngular, _angularFormsByModule);
            };

            _stackMenuPanel.Controls.Add(button);
            _stackMenuPanel.Controls.Add(_treeAngular);
        }

        private void AddFlutterStack()
        {
            Button button = CreateStackButton("Flutter Mobile", "📱");

            _treeFlutter = CreateExplorerTree();
            _treeFlutter.Visible = false;
            _treeFlutter.Height = 0;
            _treeFlutter.AfterSelect += (_, e) =>
            {
                if (e.Node?.Tag is CxPageMetadata page)
                    ShowPageMetadataEditor(page, "Flutter");
            };

            button.Click += (_, _) =>
            {
                ToggleTree(button, _treeFlutter, "Flutter Mobile");
                PopulateFormTree(_treeFlutter, _flutterFormsByModule);
            };

            _stackMenuPanel.Controls.Add(button);
            _stackMenuPanel.Controls.Add(_treeFlutter);
        }

        private void AddSimpleStack(string title, string icon, Action action)
        {
            AddStackButton(title, icon, action);
        }

        private void AddStackButton(string title, string icon, Action action)
        {
            Button button = CreateStackButton(title, icon);
            button.Click += (_, _) => action();
            _stackMenuPanel.Controls.Add(button);
        }

        private Button CreateStackButton(string text, string icon)
        {
            Button button = new Button
            {
                Text = $"{icon}  {text}",
                Width = 250,
                Height = 42,
                FlatStyle = FlatStyle.Flat,
                BackColor = CxTheme.Surface,
                ForeColor = CxTheme.TextSecondary,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0),
                Font = CxFonts.TextBold(9),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 0, 8)
            };

            button.FlatAppearance.BorderSize = 0;

            button.MouseEnter += (_, _) => button.BackColor = CxTheme.SurfaceHover;
            button.MouseLeave += (_, _) => button.BackColor = CxTheme.Surface;

            return button;
        }

        private Button CreateTopActionButton(string text, Color color)
        {
            Button button = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                ForeColor = Color.White,
                Font = CxFonts.TextBold(8),
                Margin = new Padding(2),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }

        private Button CreateSidebarFooterButton(string text)
        {
            Button button = new Button
            {
                Text = text,
                Size = new Size(250, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0),
                Font = CxFonts.TextBold(8.5f),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }

        private TreeView CreateExplorerTree()
        {
            return new TreeView
            {
                Width = 250,
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                BorderStyle = BorderStyle.None,
                Font = CxFonts.Text(8.8f),
                LineColor = CxTheme.Primary,
                CheckBoxes = true,
                Indent = 18,
                Margin = new Padding(0, 0, 0, 8)
            };
        }

        private void ToggleTree(Button button, TreeView tree, string title)
        {
            tree.Visible = !tree.Visible;

            if (tree.Visible)
            {
                int nodeCount = Math.Max(1, tree.GetNodeCount(true));
                tree.Height = Math.Min(360, nodeCount * tree.ItemHeight + 24);
                button.Text = button.Text.Replace("▼", "").Replace("▲", "") + " ▲";
            }
            else
            {
                tree.Height = 0;
                button.Text = button.Text.Replace("▼", "").Replace("▲", "") + " ▼";
            }
        }

        private void PopulateCsharpTree()
        {
            if (_treeCsharp == null)
                return;

            _treeCsharp.BeginUpdate();
            _treeCsharp.Nodes.Clear();

            foreach (KeyValuePair<string, List<CxTable>> module in _tablesByModule)
            {
                TreeNode moduleNode = new TreeNode(module.Key);

                TreeNode tasksNode = new TreeNode("Tarefas");
                TreeNode tablesNode = new TreeNode("Tabelas");

                foreach (CxTable table in module.Value)
                {
                    TreeNode tableNode = new TreeNode(table.TableName)
                    {
                        Tag = table
                    };

                    tablesNode.Nodes.Add(tableNode);
                }

                moduleNode.Nodes.Add(tasksNode);
                moduleNode.Nodes.Add(tablesNode);

                _treeCsharp.Nodes.Add(moduleNode);
            }

            _treeCsharp.ExpandAll();
            _treeCsharp.EndUpdate();

            int nodeCount = Math.Max(1, _treeCsharp.GetNodeCount(true));
            _treeCsharp.Height = Math.Min(360, nodeCount * _treeCsharp.ItemHeight + 24);
        }

        private void PopulateFormTree(
            TreeView tree,
            Dictionary<string, List<CxPageMetadata>> formsByModule)
        {
            tree.BeginUpdate();
            tree.Nodes.Clear();

            foreach (KeyValuePair<string, List<CxPageMetadata>> module in formsByModule)
            {
                TreeNode moduleNode = new TreeNode(module.Key);

                TreeNode servicesNode = new TreeNode("Serviços");
                TreeNode formsNode = new TreeNode("Formulários");

                foreach (CxPageMetadata page in module.Value)
                {
                    TreeNode pageNode = new TreeNode(page.PageName)
                    {
                        Tag = page
                    };

                    formsNode.Nodes.Add(pageNode);
                }

                moduleNode.Nodes.Add(servicesNode);
                moduleNode.Nodes.Add(formsNode);

                tree.Nodes.Add(moduleNode);
            }

            tree.ExpandAll();
            tree.EndUpdate();

            int nodeCount = Math.Max(1, tree.GetNodeCount(true));
            tree.Height = Math.Min(360, nodeCount * tree.ItemHeight + 24);
        }

        private void ShowWorkspaceDashboard()
        {
            _contentHost.Controls.Clear();

            Panel root = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                AutoScroll = true
            };

            _contentHost.Controls.Add(root);

            Label title = new Label
            {
                Text = "Workspace de Geração",
                Location = new Point(0, 0),
                Size = new Size(820, 42),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(24),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label subtitle = new Label
            {
                Text = "Gerencie tabelas, formulários, metadados, templates e opções de geração deste projeto de desenvolvimento.",
                Location = new Point(2, 44),
                Size = new Size(980, 28),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(10),
                TextAlign = ContentAlignment.MiddleLeft
            };

            FlowLayoutPanel metrics = new FlowLayoutPanel
            {
                Location = new Point(0, 96),
                Size = new Size(1100, 140),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            metrics.Controls.Add(new CxMetricCard
            {
                Title = "Módulos",
                Value = _project.Modules.Count.ToString(),
                Description = "Módulos configurados no projeto"
            });

            metrics.Controls.Add(new CxMetricCard
            {
                Title = "Pacotes",
                Value = _project.Packages.Count.ToString(),
                Description = "Frameworks/bibliotecas vinculadas"
            });

            metrics.Controls.Add(new CxMetricCard
            {
                Title = "Bancos",
                Value = _project.DataBaseConfigs.Count.ToString(),
                Description = "Configurações de banco"
            });

            metrics.Controls.Add(new CxMetricCard
            {
                Title = "Templates",
                Value = _project.Templates.Count.ToString(),
                Description = "Templates disponíveis no projeto"
            });

            FlowLayoutPanel actions = new FlowLayoutPanel
            {
                Location = new Point(0, 270),
                Size = new Size(1100, 250),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent
            };

            actions.Controls.Add(CreateWorkspaceAction("▣", "Tabelas C#", "Editar tabelas, colunas e metadados para geração.", ShowCsharpPlaceholder));
            actions.Controls.Add(CreateWorkspaceAction("🧩", "Formulários Angular", "Editar árvore de componentes e metadados web.", ShowAngularPlaceholder));
            actions.Controls.Add(CreateWorkspaceAction("📱", "Formulários Flutter", "Editar widgets e telas mobile.", ShowFlutterPlaceholder));
            actions.Controls.Add(CreateWorkspaceAction("▧", "Templates", "Visualizar templates associados ao projeto.", ShowTemplatesPlaceholder));
            actions.Controls.Add(CreateWorkspaceAction("🗄", "SQL", "Preparar scripts e estruturas de banco.", ShowSqlPlaceholder));
            actions.Controls.Add(CreateWorkspaceAction("⚡", "Executar Geração", "Selecionar saídas e disparar geração.", OpenGenerationModal));

            Panel infoCard = CreateCard("Informações do projeto", 0, 550, 520, 230);
            AddInfoLine(infoCard, "Nome", _project.ProjectName, 60);
            AddInfoLine(infoCard, "Alias", _project.ProjectAlias, 112);
            AddInfoLine(infoCard, "Pasta base", _project.ProjectBasePath, 164);

            Panel packagesCard = CreateCard("Pacotes configurados", 550, 550, 520, 230);
            RenderPackageList(packagesCard);

            root.Controls.Add(title);
            root.Controls.Add(subtitle);
            root.Controls.Add(metrics);
            root.Controls.Add(actions);
            root.Controls.Add(infoCard);
            root.Controls.Add(packagesCard);
        }

        private CxActionCard CreateWorkspaceAction(string icon, string title, string description, Action action)
        {
            CxActionCard card = new CxActionCard
            {
                Icon = icon,
                Title = title,
                Description = description,
                Width = 250,
                Height = 105,
                Margin = new Padding(0, 0, 16, 16)
            };

            card.ActionClicked += (_, _) => action();

            return card;
        }

        private void ShowTableEditor(CxTable table)
        {
            _contentHost.Controls.Clear();

            Panel root = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            Panel tabs = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = CxTheme.Surface };

            tabs.Controls.Add(CreateHeaderLabel("HOME", 18));
            tabs.Controls.Add(CreateHeaderLabel("FORMULÁRIOS", 90));
            tabs.Controls.Add(CreateHeaderLabel("REFERÊNCIAS", 210));
            tabs.Controls.Add(CreateHeaderLabel("TRADUÇÕES", 340));

            Panel info = new Panel { Dock = DockStyle.Top, Height = 164, BackColor = CxTheme.Surface, Padding = new Padding(18) };

            // Injetando as atualizações diretamente na criação do input
            AddInput(info, "Nome da tabela", table.TableName, 18, 24, 260, text => { table.TableName = text; table.IsGeneratorDirty = true; });

            // Nota: No seu código original o Título estava salvando na propriedade TableName. Se tiver uma propriedade específica como ScreenTitle, altere abaixo.
            AddInput(info, "Título", table.TableName, 18, 92, 260, text => { table.TableName = text; table.IsGeneratorDirty = true; });

            AddInput(info, "Classe C#", table.ClassName, 300, 92, 260, text => { table.ClassName = text; table.IsGeneratorDirty = true; });
            AddInput(info, "Módulo", table.TableModule, 300, 24, 360, text => { table.TableModule = text; table.IsGeneratorDirty = true; });

            Panel actionBar = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = CxTheme.SurfaceLight, Padding = new Padding(18, 12, 18, 12) };

            TextBox search = new TextBox { Location = new Point(18, 13), Size = new Size(360, 30), PlaceholderText = "Pesquisar campos...", BackColor = CxTheme.Surface, ForeColor = CxTheme.TextPrimary, BorderStyle = BorderStyle.FixedSingle, Font = CxFonts.Text(9) };
            Button addColumnButton = CreateInlineButton("Novo Campo", 396, 12, CxTheme.Primary, 120);
            Button removeColumnButton = CreateInlineButton("Remover", 526, 12, CxTheme.Danger, 90);

            actionBar.Controls.Add(search);
            actionBar.Controls.Add(addColumnButton);
            actionBar.Controls.Add(removeColumnButton);

            DataGridView grid = BuildTableGrid(table);

            root.Controls.Add(grid);
            root.Controls.Add(actionBar);
            root.Controls.Add(info);
            root.Controls.Add(tabs);

            _contentHost.Controls.Add(root);
        }

        private DataGridView BuildTableGrid(CxTable table)
        {
            DataGridView grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = CxTheme.Surface,
                BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false,
                GridColor = CxTheme.Border,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = false,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.CellSelect,
                MultiSelect = false
            };

            grid.ColumnHeadersDefaultCellStyle.BackColor = CxTheme.SurfaceLight;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = CxTheme.TextPrimary;
            grid.ColumnHeadersDefaultCellStyle.Font = CxFonts.TextBold(8.5f);

            grid.DefaultCellStyle.BackColor = CxTheme.Surface;
            grid.DefaultCellStyle.ForeColor = CxTheme.TextPrimary;
            grid.DefaultCellStyle.SelectionBackColor = CxTheme.Primary;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;

            grid.AlternatingRowsDefaultCellStyle.BackColor = CxTheme.SurfaceLight;

            grid.Columns.Add("campo", "Nome do Campo");
            grid.Columns.Add("titulo", "Título");
            grid.Columns.Add("prop", "Propriedade C#");

            DataGridViewComboBoxColumn typeColumn = new DataGridViewComboBoxColumn
            {
                Name = "tipo",
                HeaderText = "Tipo",
                FlatStyle = FlatStyle.Flat
            };

            typeColumn.Items.AddRange("string", "int", "long", "decimal", "DateTime", "bool");
            grid.Columns.Add(typeColumn);

            grid.Columns.Add(new DataGridViewCheckBoxColumn { Name = "nulo", HeaderText = "Nulo" });
            grid.Columns.Add("default", "Default");
            grid.Columns.Add(new DataGridViewCheckBoxColumn { Name = "pk", HeaderText = "PK" });

            if (table.Columns != null)
            {
                foreach (CxTableColumn col in table.Columns)
                {
                    grid.Rows.Add(
                        col.ColumnName,
                        col.ScreenTitle,
                        col.PropertyName,
                        col.DataType,
                        col.IsNullable,
                        col.DefaultValue,
                        col.IsPrimaryKey
                    );
                }
            }

            // --- BLOCO DE EVENTOS ADICIONADO AQUI ---

            // Atualiza o objeto sempre que uma célula for editada ou uma linha excluída
            grid.CellValueChanged += (s, e) => SincronizarTabelaComGrid(grid, table);
            grid.RowsRemoved += (s, e) => SincronizarTabelaComGrid(grid, table);

            // Força CheckBoxes e ComboBoxes a salvarem a alteração no exato momento do clique, 
            // sem precisar o usuário clicar fora da célula para confirmar
            grid.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (grid.IsCurrentCellDirty)
                {
                    grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
                }
            };

            // ----------------------------------------

            ContextMenuStrip menu = new ContextMenuStrip();

            menu.Items.Add("Adicionar Novo Campo", null, (_, _) =>
            {
                int index = grid.Rows.Add("", "", "", "string", false, "-", false);
                grid.CurrentCell = grid.Rows[index].Cells[0];
                grid.BeginEdit(true);
                // O evento de CellValueChanged será disparado assim que ele preencher e sair da célula
            });

            menu.Items.Add("Excluir Campo Selecionado", null, (_, _) =>
            {
                if (grid.CurrentRow != null && !grid.CurrentRow.IsNewRow)
                {
                    grid.Rows.Remove(grid.CurrentRow);
                    // O evento RowsRemoved já cuidará de sincronizar a tabela
                }
            });

            grid.ContextMenuStrip = menu;

            return grid;
        }

        private void SincronizarTabelaComGrid(DataGridView grid, CxTable table)
        {
            if (table == null || grid == null) return;

            // Limpa os metadados antigos da memória
            table.Columns.Clear();

            // Marca a tabela como suja para o sistema de Cache pegar no momento de Salvar
            table.IsGeneratorDirty = true;

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;

                var col = new CxTableColumn
                {
                    ColumnName = row.Cells["campo"].Value?.ToString() ?? "",
                    ScreenTitle = row.Cells["titulo"].Value?.ToString() ?? "",
                    PropertyName = row.Cells["prop"].Value?.ToString() ?? "",
                    DataType = row.Cells["tipo"].Value?.ToString() ?? "string",
                    DefaultValue = row.Cells["default"].Value?.ToString() ?? "",
                    IsNullable = Convert.ToBoolean(row.Cells["nulo"].Value),
                    IsPrimaryKey = Convert.ToBoolean(row.Cells["pk"].Value)
                };

                // Só adiciona ao objeto se o usuário já tiver preenchido o nome da coluna física
                if (!string.IsNullOrWhiteSpace(col.ColumnName))
                {
                    table.Columns.Add(col);
                }
            }
        }

        private void ShowPageMetadataEditor(CxPageMetadata page, string platform)
        {
            _contentHost.Controls.Clear();

            Panel root = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            Panel editorPanel = new Panel { Dock = DockStyle.Right, Width = 360, BackColor = CxTheme.Surface, Padding = new Padding(18) };
            Panel tabs = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = CxTheme.Surface };

            tabs.Controls.Add(CreateHeaderLabel("TREE", 18));
            tabs.Controls.Add(CreateHeaderLabel("PREVIEW", 90));
            tabs.Controls.Add(CreateHeaderLabel("TRADUÇÕES", 180));

            Panel info = new Panel { Dock = DockStyle.Top, Height = 126, BackColor = CxTheme.Surface, Padding = new Padding(18) };

            // Bindings diretos
            AddInput(info, "Nome da página", page.PageName, 18, 24, 260, text => { page.PageName = text; page.IsGeneratorDirty = true; });
            AddInput(info, "Módulo", page.ModuleName, 300, 24, 260, text => { page.ModuleName = text; page.IsGeneratorDirty = true; });

            Panel actionBar = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = CxTheme.SurfaceLight };

            Button libraryButton = CreateInlineButton(platform == "Flutter" ? "Widget Library" : "Biblioteca", 18, 12, CxTheme.Primary, 140);
            Button previewButton = CreateInlineButton("Preview", 170, 12, CxTheme.Surface, 100);

            actionBar.Controls.Add(libraryButton);
            actionBar.Controls.Add(previewButton);

            TreeView tree = new TreeView { Dock = DockStyle.Fill, BackColor = CxTheme.Surface, ForeColor = CxTheme.TextPrimary, BorderStyle = BorderStyle.None, Font = CxFonts.Text(9), LineColor = CxTheme.Primary, Indent = 20 };

            PopulateMetadataTree(tree, page);

            tree.AfterSelect += (_, e) =>
            {
                editorPanel.Controls.Clear();

                if (e.Node?.Tag is CxComponentMetadata comp)
                {
                    Label title = new Label { Text = $"EDITANDO: {comp.Component}", Dock = DockStyle.Top, Height = 36, ForeColor = CxTheme.TextPrimary, Font = CxFonts.Title(12), TextAlign = ContentAlignment.MiddleLeft };
                    Label description = new Label { Text = "Editor visual de propriedades do componente.", Dock = DockStyle.Top, Height = 44, ForeColor = CxTheme.TextSecondary, Font = CxFonts.Text(8.5f) };

                    editorPanel.Controls.Add(description);
                    editorPanel.Controls.Add(title);

                    // Injeta a instrução de sujar a página principal quando qualquer propriedade filha for alterada
                    GerarEditorDinâmico(editorPanel, comp.Properties, () => page.IsGeneratorDirty = true);
                }
            };

            root.Controls.Add(tree);
            root.Controls.Add(editorPanel);
            root.Controls.Add(actionBar);
            root.Controls.Add(info);
            root.Controls.Add(tabs);

            _contentHost.Controls.Add(root);
        }

        private void GerarEditorDinâmico(Panel painelLateral, Dictionary<string, dynamic> propriedades, Action onDirty = null)
        {
            if (propriedades == null) return;

            FlowLayoutPanel container = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                AutoScroll = true,
                WrapContents = false,
                Padding = new Padding(0, 10, 0, 0)
            };

            foreach (var prop in propriedades.ToList())
            {
                Label lbl = new Label { Text = prop.Key, AutoSize = true, ForeColor = CxTheme.TextSecondary, Font = CxFonts.Text(9), Margin = new Padding(0, 10, 0, 4) };
                container.Controls.Add(lbl);

                Control input;

                if (prop.Value is bool b)
                {
                    CheckBox cb = new CheckBox { Checked = b, Text = "Ativado", ForeColor = CxTheme.TextPrimary };
                    cb.CheckedChanged += (s, e) => { propriedades[prop.Key] = cb.Checked; onDirty?.Invoke(); };
                    input = cb;
                }
                else if (prop.Value is int || prop.Value is long)
                {
                    NumericUpDown nud = new NumericUpDown { Maximum = 9999, Value = Convert.ToDecimal(prop.Value), BackColor = CxTheme.SurfaceLight, ForeColor = CxTheme.TextPrimary };
                    nud.ValueChanged += (s, e) => { propriedades[prop.Key] = (int)nud.Value; onDirty?.Invoke(); };
                    input = nud;
                }
                else
                {
                    TextBox txt = new TextBox { Text = prop.Value?.ToString(), Width = 300, BackColor = CxTheme.SurfaceLight, ForeColor = CxTheme.TextPrimary, BorderStyle = BorderStyle.FixedSingle };
                    txt.TextChanged += (s, e) => { propriedades[prop.Key] = txt.Text; onDirty?.Invoke(); };
                    input = txt;
                }

                container.Controls.Add(input);
            }

            painelLateral.Controls.Add(container);
            container.BringToFront();
        }

        private void PopulateMetadataTree(TreeView tree, CxPageMetadata page)
        {
            tree.BeginUpdate();
            tree.Nodes.Clear();

            TreeNode root = new TreeNode(page.PageName)
            {
                Tag = page
            };

            if (page.Root?.Children != null)
            {
                foreach (CxComponentMetadata component in page.Root.Children)
                    AddComponentNode(root, component);
            }

            tree.Nodes.Add(root);
            tree.ExpandAll();

            tree.EndUpdate();
        }

        private void AddComponentNode(TreeNode parent, CxComponentMetadata component)
        {
            string label = string.IsNullOrWhiteSpace(component.Id)
                ? component.Component.ToString()
                : component.Id;

            TreeNode node = new TreeNode(label)
            {
                Tag = component
            };

            parent.Nodes.Add(node);

            if (component.Children == null)
                return;

            foreach (CxComponentMetadata child in component.Children)
                AddComponentNode(node, child);
        }

        #region Actions (Save Cache & Generate)

        private void SaveVisualCache()
        {
            try
            {
                // 1. Extrai os itens da memória (Dicionários) que sofreram qualquer alteração, ignorando os CheckBoxes
                var tablesToSave = _tablesByModule.Values
                    .SelectMany(list => list)
                    .Where(t => t.IsGeneratorDirty)
                    .ToList();

                // Obs: Se as classes CxPageMetadata também tiverem uma flag IsGeneratorDirty, você pode filtrar pelo .Where(). 
                // Caso contrário, como é um cache visual da sessão atual, podemos salvar a coleção inteira em memória.
                var angularFormsToSave = _angularFormsByModule.Values
                    .SelectMany(list => list)
                    .Where(f => f.IsGeneratorDirty)
                    .ToList();

                var flutterFormsToSave = _flutterFormsByModule.Values
                    .SelectMany(list => list)
                    .Where(f => f.IsGeneratorDirty)
                    .ToList();

                // 2. Salva o estado atualizado no cache local
                CxStorageUtil.Set("Cache_Tabelas_Gerar", tablesToSave);
                CxStorageUtil.Set("Cache_Forms_Gerar", angularFormsToSave);
                CxStorageUtil.Set("Cache_Forms_Flutter_Gerar", flutterFormsToSave);

                // 3. (Opcional, mas recomendado) Limpa a flag de sujeira após salvar
                tablesToSave.ForEach(t => t.IsGeneratorDirty = false);

                CxMessage.Show($"Cache atualizado com {tablesToSave.Count} tabelas e {angularFormsToSave.Count + flutterFormsToSave.Count} forms modificados.", CxMessageType.Success);
            }
            catch (Exception ex)
            {
                CxMessage.Show($"Erro ao salvar cache: {ex.Message}", CxMessageType.Error);
            }
        }

        private void OpenGenerationModal()
        {
            // Salva qualquer alteração pendente antes de gerar o código
            //SaveVisualCache();

            using (var modal = new Forms.CodeGeneration.CxCodeGenerationOptionsModal())
            {
                if (modal.ShowDialog() == DialogResult.OK)
                {
                    ExecuteGeneration(modal.SelectedOptions);
                    CxMessage.Show("Geração de código concluída com sucesso!", CxMessageType.Success);
                }
            }
        }

        public void ExecuteGeneration(List<string> selectedOptions)
        {
            if (selectedOptions == null || selectedOptions.Count == 0)
            {
                CxMessage.Show("Selecione ao menos uma opção para gerar.", CxMessageType.Warning);
                return;
            }

            try
            {
                // A GERAÇÃO SIM USA OS CHECKBOXES! 
                // Lemos as árvores visuais para descobrir o que o usuário marcou para gerar

                if (selectedOptions.Contains("Classes C# (.cs)"))
                {
                    var tablesToGenerate = CxStorageUtil.Get<List<CxTable>>("Cache_Tabelas_Gerar");
                    var tableCheked = GetSelectedTables();
                    foreach (var tb in tablesToGenerate.Where(x => tableCheked.Any(y => y.TableName == x.TableName)))
                    {
                        CxCsharpGeneratorEngine.GenerateClass(tb, _project);
                        CxSqlGeneratorEngine.GenerateScripts(tb, true, _project.ProjectName);
                    }
                }

                if (selectedOptions.Contains("Formulários Angular"))
                {
                    var formsToGenerate = CxStorageUtil.Get<List<CxPageMetadata>>("Cache_Forms_Gerar");
                    var formsChecked = GetSelectedAngularForms();
                    foreach (var form in formsToGenerate.Where(x => formsChecked.Any(y => y.PageName == x.PageName)))
                    {
                        CxAngularFormGeneratorEngine.Generate(form, _project.ProjectBasePath);
                    }
                }

                if (selectedOptions.Contains("Formulários Flutter"))
                {
                    var flutterFormsToGenerate = CxStorageUtil.Get<List<CxPageMetadata>>("Cache_Forms_Flutter_Gerar");
                    var flutterFormsChecked = GetSelectedFlutterForms();
                    foreach (var form in flutterFormsToGenerate.Where(x => flutterFormsChecked.Any(y => y.PageName == x.PageName)))
                    {
                        CxFlutterGeneratorEngine.Generate(form, _project.ProjectBasePath);
                    }
                }
            }
            catch (Exception ex)
            {
                CxMessage.Show($"Erro durante a geração: {ex.Message}", CxMessageType.Error);
            }
        }

        #endregion

        #region Extraction Helpers (Ler TreeViews)

        private List<CxTable> GetSelectedTables()
        {
            var saveList = new List<CxTable>();
            if (_treeCsharp == null) return saveList;

            foreach (TreeNode moduleNode in _treeCsharp.Nodes)
            {
                // Estrutura: Módulo -> [Tarefas, Tabelas]
                if (moduleNode.Nodes.Count > 1)
                {
                    TreeNode tablesNode = moduleNode.Nodes[1]; // Pega a pasta "Tabelas"
                    foreach (TreeNode tableNode in tablesNode.Nodes)
                    {
                        // Verifica se o checkbox está marcado
                        if (tableNode.Checked && tableNode.Tag is CxTable tb)
                        {
                            saveList.Add(tb);
                        }
                    }
                }
            }
            return saveList;
        }

        private List<CxPageMetadata> GetSelectedAngularForms()
        {
            var saveList = new List<CxPageMetadata>();
            if (_treeAngular == null) return saveList;

            foreach (TreeNode moduleNode in _treeAngular.Nodes)
            {
                // Estrutura: Módulo -> [Serviços, Formulários]
                if (moduleNode.Nodes.Count > 1)
                {
                    TreeNode formsNode = moduleNode.Nodes[1];
                    foreach (TreeNode formNode in formsNode.Nodes)
                    {
                        if (formNode.Checked && formNode.Tag is CxPageMetadata form)
                        {
                            saveList.Add(form);
                        }
                    }
                }
            }
            return saveList;
        }

        private List<CxPageMetadata> GetSelectedFlutterForms()
        {
            var saveList = new List<CxPageMetadata>();
            if (_treeFlutter == null) return saveList;

            foreach (TreeNode moduleNode in _treeFlutter.Nodes)
            {
                if (moduleNode.Nodes.Count > 1)
                {
                    TreeNode formsNode = moduleNode.Nodes[1];
                    foreach (TreeNode formNode in formsNode.Nodes)
                    {
                        if (formNode.Checked && formNode.Tag is CxPageMetadata form)
                        {
                            saveList.Add(form);
                        }
                    }
                }
            }
            return saveList;
        }

        #endregion

        private void OpenUtilitiesModal()
        {
            MessageBox.Show(
                "Aqui será aberta a área de utilitários do gerador, como DDL, inspeções e validações.",
                "Utilitários",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ShowProjectSettings()
        {
            MessageBox.Show(
                "Aqui será aberto o editor de configuração do projeto de desenvolvimento.",
                "Configurações",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ShowCsharpPlaceholder() => ShowPlaceholder("C# / Tabelas", "Selecione uma tabela no menu lateral para editar os metadados.");
        private void ShowAngularPlaceholder() => ShowPlaceholder("Angular Web", "Selecione um formulário no menu lateral para editar a árvore de componentes.");
        private void ShowFlutterPlaceholder() => ShowPlaceholder("Flutter Mobile", "Selecione uma tela mobile no menu lateral para editar widgets e metadados.");
        private void ShowReactPlaceholder() => ShowPlaceholder("React Native", "Área visual reservada para geração React Native.");
        private void ShowLyrePlaceholder() => ShowPlaceholder("Lyre AI", "Área visual reservada para recursos Lyre AI.");
        private void ShowSqlPlaceholder() => ShowPlaceholder("SQL", "Área visual reservada para scripts e estruturas SQL.");
        private void ShowTemplatesPlaceholder() => ShowPlaceholder("Templates", "Área visual reservada para biblioteca de templates do projeto.");
        private void ShowHistoryPlaceholder() => ShowPlaceholder("Histórico", "Área visual reservada para histórico de gerações.");

        private void ShowPlaceholder(string title, string description)
        {
            _contentHost.Controls.Clear();

            Panel card = CreateCard(title, 0, 0, 720, 260);

            Label descriptionLabel = new Label
            {
                Text = description,
                Location = new Point(18, 64),
                Size = new Size(650, 40),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(10)
            };

            card.Controls.Add(descriptionLabel);
            _contentHost.Controls.Add(card);
        }

        private Panel CreateCard(string title, int left, int top, int width, int height)
        {
            Panel card = new Panel
            {
                Location = new Point(left, top),
                Size = new Size(width, height),
                BackColor = CxTheme.Surface,
                Padding = new Padding(18)
            };

            Label titleLabel = new Label
            {
                Text = title,
                Location = new Point(18, 16),
                Size = new Size(width - 36, 30),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(13),
                TextAlign = ContentAlignment.MiddleLeft
            };

            card.Controls.Add(titleLabel);

            return card;
        }

        private void AddInfoLine(Control parent, string label, string value, int top)
        {
            Label labelControl = new Label
            {
                Text = label,
                Location = new Point(18, top),
                Size = new Size(parent.Width - 36, 20),
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8.5f)
            };

            Label valueControl = new Label
            {
                Text = string.IsNullOrWhiteSpace(value) ? "-" : value,
                Location = new Point(18, top + 22),
                Size = new Size(parent.Width - 36, 24),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(9),
                AutoEllipsis = true
            };

            parent.Controls.Add(labelControl);
            parent.Controls.Add(valueControl);
        }

        private void RenderPackageList(Control parent)
        {
            int top = 60;

            if (_project.Packages.Count == 0)
            {
                Label empty = new Label
                {
                    Text = "Nenhum pacote configurado.",
                    Location = new Point(18, top),
                    Size = new Size(460, 28),
                    ForeColor = CxTheme.TextMuted,
                    Font = CxFonts.Text(9)
                };

                parent.Controls.Add(empty);
                return;
            }

            foreach (Package package in _project.Packages.Take(5))
            {
                Label label = new Label
                {
                    Text = $"{package.Name} • v{package.Version}",
                    Location = new Point(18, top),
                    Size = new Size(460, 24),
                    ForeColor = CxTheme.TextSecondary,
                    Font = CxFonts.Text(8.8f),
                    AutoEllipsis = true
                };

                parent.Controls.Add(label);
                top += 30;
            }
        }

        private Label CreateHeaderLabel(string text, int left)
        {
            return new Label
            {
                Text = text,
                Location = new Point(left, 10),
                Size = new Size(120, 22),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.TextBold(8.5f),
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private TextBox AddInput(Control parent, string label, string value, int left, int top, int width, Action<string> onTextChanged = null)
        {
            Label lbl = new Label
            {
                Text = label,
                Location = new Point(left, top),
                Size = new Size(width, 20),
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8)
            };

            TextBox txt = new TextBox
            {
                Text = value ?? string.Empty,
                Location = new Point(left, top + 22),
                Size = new Size(width, 30),
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = CxFonts.Text(9)
            };

            // Dispara o callback a cada alteração
            if (onTextChanged != null)
            {
                txt.TextChanged += (s, e) => onTextChanged(txt.Text);
            }

            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);

            return txt;
        }

        private Button CreateInlineButton(string text, int left, int top, Color backColor, int width)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(left, top),
                Size = new Size(width, 32),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(8.5f),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }
    }
}
