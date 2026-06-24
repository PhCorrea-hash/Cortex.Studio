using Cortex.Studio.Global.Classes;
using Cortex.Studio.Global.Enums;
using Cortex.Studio.Theme;

namespace Cortex.Studio.Forms.Projects
{
    partial class CxProjectConfigModal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Text = "CxProjectConfigModal";
        }

        #endregion

        private void InitializeModal()
        {
            Text = string.IsNullOrWhiteSpace(_workingConfig.ProjectName)
                ? "Novo Projeto Cortex"
                : $"Configurações do Projeto - {_workingConfig.ProjectName}";

            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1240, 860);
            MinimumSize = new Size(1120, 760);
            BackColor = CxTheme.Background;
            ForeColor = CxTheme.TextPrimary;
            Font = CxFonts.Text();
            FormBorderStyle = FormBorderStyle.Sizable;
        }

        private void BuildLayout()
        {
            Panel root = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CxTheme.Background
            };

            Controls.Add(root);

            _templateLibraryPanel = BuildTemplateLibraryPanel();

            Panel contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CxTheme.Background,
                Padding = new Padding(28, 24, 28, 86)
            };

            Panel footerPanel = BuildFooterPanel();

            root.Controls.Add(contentPanel);
            root.Controls.Add(_templateLibraryPanel);
            root.Controls.Add(footerPanel);

            BuildContent(contentPanel);
        }

        private void BuildContent(Panel parent)
        {
            Label title = new Label
            {
                Text = string.IsNullOrWhiteSpace(_workingConfig.ProjectName)
                    ? "Criar projeto"
                    : "Configurar projeto",
                Dock = DockStyle.Top,
                Height = 38,
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(20),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label subtitle = new Label
            {
                Text = "Edite a configuração permanente do projeto: dados, módulos, pacotes, bancos e templates.",
                Dock = DockStyle.Top,
                Height = 28,
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(9.5f),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Button btnToggleTemplates = new Button
            {
                Text = "📚 Biblioteca de Templates",
                Dock = DockStyle.Top,
                Height = 42,
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(9.5f),
                Cursor = Cursors.Hand
            };
            btnToggleTemplates.FlatAppearance.BorderSize = 0;

            btnToggleTemplates.Click += (_, _) =>
            {
                _templateLibraryPanel.Visible = !_templateLibraryPanel.Visible;
            };

            Panel spacer = new Panel
            {
                Dock = DockStyle.Top,
                Height = 18,
                BackColor = Color.Transparent
            };

            Panel scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            parent.Controls.Add(scroll);
            parent.Controls.Add(spacer);
            parent.Controls.Add(btnToggleTemplates);
            parent.Controls.Add(subtitle);
            parent.Controls.Add(title);

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                BackColor = Color.Transparent
            };

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            scroll.Controls.Add(layout);

            Panel projectCard = CreateCard("Dados do Projeto", 330);
            BuildProjectInfoSection(projectCard);
            layout.Controls.Add(projectCard, 0, 0);
            layout.SetColumnSpan(projectCard, 2);

            Panel modulesCard = CreateCard("Módulos", 245);
            BuildModulesSection(modulesCard);
            layout.Controls.Add(modulesCard, 0, 1);

            Panel packagesCard = CreateCard("Pacotes / Bibliotecas Framework", 245);
            BuildPackagesSection(packagesCard);
            layout.Controls.Add(packagesCard, 1, 1);

            Panel databaseCard = CreateCard("Bancos de Dados", 375);
            BuildDatabaseSection(databaseCard);
            layout.Controls.Add(databaseCard, 0, 2);
            layout.SetColumnSpan(databaseCard, 2);

            Panel selectedTemplatesCard = CreateCard("Templates Selecionados", 240);
            BuildSelectedTemplatesSection(selectedTemplatesCard);
            layout.Controls.Add(selectedTemplatesCard, 0, 3);
            layout.SetColumnSpan(selectedTemplatesCard, 2);
        }

        private void BuildProjectInfoSection(Panel card)
        {
            _txtProjectName = AddTextField(card, "Nome do Projeto", 18, 60, 340, "Ex: CortexStudio");
            _txtProjectAlias = AddTextField(card, "Sigla / Alias", 378, 60, 180, "Ex: CTX");
            _txtProjectBasePath = AddPathField(card, "Pasta Base", 578, 60, 360, "Caminho do projeto");

            _txtProjectDescription = AddMultilineField(
                card,
                "Descrição",
                18,
                144,
                920,
                92,
                "Descreva o objetivo do projeto..."
            );
        }

        private void BuildModulesSection(Panel card)
        {
            _lstModules = new ListBox
            {
                Location = new Point(18, 60),
                Size = new Size(390, 90),
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = CxFonts.Text(9)
            };

            _txtModuleName = new TextBox
            {
                Location = new Point(18, 164),
                Size = new Size(180, 30),
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = CxFonts.Text(9),
                PlaceholderText = "Nome do módulo"
            };

            Button btnAdd = CreateSmallButton("Adicionar", 208, 163, CxTheme.Success, 90);
            Button btnEdit = CreateSmallButton("Editar", 304, 163, CxTheme.Blue, 70);
            Button btnRemove = CreateSmallButton("Remover", 380, 163, CxTheme.Danger, 82);

            btnAdd.Click += (_, _) => AddModule();
            btnEdit.Click += (_, _) => EditModule();
            btnRemove.Click += (_, _) => RemoveModule();

            _lstModules.SelectedIndexChanged += (_, _) =>
            {
                if (_lstModules.SelectedItem != null)
                    _txtModuleName.Text = _lstModules.SelectedItem.ToString();
            };

            card.Controls.Add(_lstModules);
            card.Controls.Add(_txtModuleName);
            card.Controls.Add(btnAdd);
            card.Controls.Add(btnEdit);
            card.Controls.Add(btnRemove);
        }

        private void BuildPackagesSection(Panel card)
        {
            _lstPackages = new CheckedListBox
            {
                Location = new Point(18, 60),
                Size = new Size(420, 144),
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                CheckOnClick = true,
                Font = CxFonts.Text(9)
            };

            card.Controls.Add(_lstPackages);
        }

        private void BuildDatabaseSection(Panel card)
        {
            _lstDatabases = new ListBox
            {
                Location = new Point(18, 60),
                Size = new Size(360, 235),
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = CxFonts.Text(9)
            };

            _txtDatabaseName = AddTextField(card, "Nome", 400, 60, 180, "Ex: App");

            _cbDatabaseType = AddComboField(
                card,
                "Tipo",
                600,
                60,
                160,
                Enum.GetNames(typeof(ETypeDatabase))
            );

            _cbDatabaseUsage = AddComboField(
                card,
                "Uso",
                780,
                60,
                160,
                Enum.GetNames(typeof(ETypeDatabaseUsage))
            );

            _txtConnectionString = AddMultilineField(
                card,
                "Connection String",
                400,
                144,
                540,
                72,
                "Host=localhost;Port=5432;Database=app_db;Username=postgres;Password=123456"
            );

            Button btnAdd = CreateSmallButton("Adicionar", 400, 252, CxTheme.Success, 100);
            Button btnEdit = CreateSmallButton("Editar", 510, 252, CxTheme.Blue, 80);
            Button btnRemove = CreateSmallButton("Remover", 600, 252, CxTheme.Danger, 90);

            btnAdd.Click += (_, _) => AddDatabase();
            btnEdit.Click += (_, _) => EditDatabase();
            btnRemove.Click += (_, _) => RemoveDatabase();

            _lstDatabases.SelectedIndexChanged += (_, _) => FillDatabaseFields();

            card.Controls.Add(_lstDatabases);
            card.Controls.Add(btnAdd);
            card.Controls.Add(btnEdit);
            card.Controls.Add(btnRemove);
        }

        private void BuildSelectedTemplatesSection(Panel card)
        {
            _selectedTemplatesPanel = new FlowLayoutPanel
            {
                Location = new Point(18, 60),
                Size = new Size(920, 136),
                AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent
            };

            card.Controls.Add(_selectedTemplatesPanel);
        }

        private Panel BuildTemplateLibraryPanel()
        {
            Panel panel = new Panel
            {
                Width = 340,
                Dock = DockStyle.Left,
                BackColor = CxTheme.Surface,
                Padding = new Padding(18),
                Visible = true
            };

            Label title = new Label
            {
                Text = "Biblioteca de Templates",
                Dock = DockStyle.Top,
                Height = 34,
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(13),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label subtitle = new Label
            {
                Text = "Selecione os templates usados pelo projeto.",
                Dock = DockStyle.Top,
                Height = 30,
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(8.5f),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Panel filters = new Panel
            {
                Dock = DockStyle.Top,
                Height = 240,
                BackColor = Color.Transparent
            };

            _txtTemplateSearch = new TextBox
            {
                Location = new Point(0, 14),
                Size = new Size(290, 30),
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = CxFonts.Text(9),
                PlaceholderText = "Pesquisar..."
            };

            _cbTemplateTypeFilter = CreateFilterCombo(filters, "Tipo", 0, 64, new[]
            {
                "Todos",
                "Classes",
                "Páginas"
            });

            _cbTemplateOriginFilter = CreateFilterCombo(filters, "Origem", 0, 116, new[]
            {
                "Todas",
                "System",
                "User",
                "Project",
                "Marketplace"
            });

            _cbTemplateActionFilter = CreateFilterCombo(filters, "Ações", 0, 168, new[]
            {
                "Todos",
                "Com ações",
                "Sem ações"
            });

            _txtTemplateSearch.TextChanged += (_, _) => RenderTemplateCards();
            _cbTemplateTypeFilter.SelectedIndexChanged += (_, _) => RenderTemplateCards();
            _cbTemplateOriginFilter.SelectedIndexChanged += (_, _) => RenderTemplateCards();
            _cbTemplateActionFilter.SelectedIndexChanged += (_, _) => RenderTemplateCards();

            filters.Controls.Add(_txtTemplateSearch);

            _templateCardsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent
            };

            panel.Controls.Add(_templateCardsPanel);
            panel.Controls.Add(filters);
            panel.Controls.Add(subtitle);
            panel.Controls.Add(title);

            return panel;
        }

        private Panel BuildFooterPanel()
        {
            Panel footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 78,
                BackColor = CxTheme.Surface,
                Padding = new Padding(18)
            };

            Button btnCancel = new Button
            {
                Text = "Cancelar",
                Size = new Size(120, 40),
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(9),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            Button btnSave = new Button
            {
                Text = "Salvar Configuração",
                Size = new Size(170, 40),
                BackColor = CxTheme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(9),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;

            footer.Resize += (_, _) =>
            {
                btnSave.Location = new Point(footer.ClientSize.Width - 188, 18);
                btnCancel.Location = new Point(footer.ClientSize.Width - 318, 18);
            };

            btnCancel.Click += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            btnSave.Click += (_, _) => SaveConfig();

            footer.Controls.Add(btnCancel);
            footer.Controls.Add(btnSave);

            return footer;
        }

        private Panel CreateTemplateCard(CxGeneratorTemplate template)
        {
            bool selected = _selectedTemplates.Any(x =>
                x.FilePath.Equals(template.FilePath, StringComparison.OrdinalIgnoreCase));

            Panel card = new Panel
            {
                Width = 136,
                Height = 154,
                BackColor = selected ? CxTheme.Primary : CxTheme.SurfaceLight,
                Margin = new Padding(6),
                Cursor = Cursors.Hand,
                Tag = template
            };

            Label icon = new Label
            {
                Text = string.IsNullOrWhiteSpace(template.IconText) ? "📦" : template.IconText,
                Location = new Point(0, 10),
                Size = new Size(136, 42),
                Font = CxFonts.Icon(24),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label name = new Label
            {
                Text = template.Name,
                Location = new Point(8, 58),
                Size = new Size(120, 34),
                Font = CxFonts.TextBold(8.5f),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.TopCenter,
                AutoEllipsis = true
            };

            Label meta = new Label
            {
                Text = $"{template.TemplateType} • {template.TemplateOrigin}",
                Location = new Point(8, 94),
                Size = new Size(120, 18),
                Font = CxFonts.Text(7.5f),
                ForeColor = CxTheme.TextSecondary,
                TextAlign = ContentAlignment.TopCenter,
                AutoEllipsis = true
            };

            Label actions = new Label
            {
                Text = template.HasAction ? $"{template.Actions.Count} ação(ões)" : "Sem ações",
                Location = new Point(8, 118),
                Size = new Size(120, 18),
                Font = CxFonts.TextBold(7.5f),
                ForeColor = template.HasAction ? CxTheme.Success : CxTheme.TextMuted,
                TextAlign = ContentAlignment.TopCenter,
                AutoEllipsis = true
            };

            void ClickTemplate(object? sender, EventArgs e)
            {
                ToggleTemplate(template);
            }

            card.Click += ClickTemplate;
            icon.Click += ClickTemplate;
            name.Click += ClickTemplate;
            meta.Click += ClickTemplate;
            actions.Click += ClickTemplate;

            card.Controls.Add(icon);
            card.Controls.Add(name);
            card.Controls.Add(meta);
            card.Controls.Add(actions);

            return card;
        }

        private void RenderSelectedTemplates()
        {
            if (_selectedTemplatesPanel == null)
                return;

            _selectedTemplatesPanel.Controls.Clear();

            if (_selectedTemplates.Count == 0)
            {
                Label empty = new Label
                {
                    Text = "Nenhum template selecionado.",
                    Size = new Size(600, 32),
                    ForeColor = CxTheme.TextMuted,
                    Font = CxFonts.Text(9),
                    TextAlign = ContentAlignment.MiddleLeft
                };

                _selectedTemplatesPanel.Controls.Add(empty);
                return;
            }

            foreach (CxGeneratorTemplate template in _selectedTemplates)
            {
                Label badge = new Label
                {
                    Text = $"{(string.IsNullOrWhiteSpace(template.IconText) ? "📦" : template.IconText)} {template.Name}",
                    Size = new Size(190, 32),
                    Margin = new Padding(0, 0, 8, 8),
                    BackColor = CxTheme.Primary,
                    ForeColor = Color.White,
                    Font = CxFonts.TextBold(8.5f),
                    TextAlign = ContentAlignment.MiddleCenter
                };

                badge.Click += (_, _) => ToggleTemplate(template);

                _selectedTemplatesPanel.Controls.Add(badge);
            }
        }

        private Panel CreateCard(string title, int height)
        {
            Panel card = new Panel
            {
                Height = height,
                Dock = DockStyle.Top,
                BackColor = CxTheme.Surface,
                Margin = new Padding(0, 0, 16, 16)
            };

            Label titleLabel = new Label
            {
                Text = title,
                Location = new Point(18, 16),
                Size = new Size(920, 28),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(13),
                TextAlign = ContentAlignment.MiddleLeft
            };

            card.Controls.Add(titleLabel);

            return card;
        }

        private TextBox AddTextField(Control parent, string label, int left, int top, int width, string placeholder)
        {
            Label lbl = new Label
            {
                Text = label,
                Location = new Point(left, top),
                Size = new Size(width, 22),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(8.5f)
            };

            TextBox txt = new TextBox
            {
                Location = new Point(left, top + 24),
                Size = new Size(width, 30),
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = CxFonts.Text(9),
                PlaceholderText = placeholder
            };

            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);

            return txt;
        }

        private TextBox AddMultilineField(Control parent, string label, int left, int top, int width, int height, string placeholder)
        {
            Label lbl = new Label
            {
                Text = label,
                Location = new Point(left, top),
                Size = new Size(width, 22),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(8.5f)
            };

            TextBox txt = new TextBox
            {
                Location = new Point(left, top + 24),
                Size = new Size(width, height),
                Multiline = true,
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = CxFonts.Text(9),
                PlaceholderText = placeholder
            };

            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);

            return txt;
        }

        private TextBox AddPathField(Control parent, string label, int left, int top, int width, string placeholder)
        {
            Label lbl = new Label
            {
                Text = label,
                Location = new Point(left, top),
                Size = new Size(width, 22),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(8.5f)
            };

            TextBox txt = new TextBox
            {
                Location = new Point(left, top + 24),
                Size = new Size(width - 112, 30),
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = CxFonts.Text(9),
                PlaceholderText = placeholder
            };

            Button btn = new Button
            {
                Text = "Selecionar",
                Location = new Point(left + width - 102, top + 23),
                Size = new Size(102, 32),
                BackColor = CxTheme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(8.5f),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;

            btn.Click += (_, _) =>
            {
                using FolderBrowserDialog dialog = new FolderBrowserDialog();

                if (dialog.ShowDialog(this) == DialogResult.OK)
                    txt.Text = dialog.SelectedPath;
            };

            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
            parent.Controls.Add(btn);

            return txt;
        }

        private ComboBox AddComboField(Control parent, string label, int left, int top, int width, IEnumerable<string> values)
        {
            Label lbl = new Label
            {
                Text = label,
                Location = new Point(left, top),
                Size = new Size(width, 22),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(8.5f)
            };

            ComboBox combo = new ComboBox
            {
                Location = new Point(left, top + 24),
                Size = new Size(width, 30),
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.Text(9)
            };

            combo.Items.AddRange(values.Cast<object>().ToArray());

            if (combo.Items.Count > 0)
                combo.SelectedIndex = 0;

            parent.Controls.Add(lbl);
            parent.Controls.Add(combo);

            return combo;
        }

        private ComboBox CreateFilterCombo(Control parent, string label, int left, int top, IEnumerable<string> values)
        {
            Label lbl = new Label
            {
                Text = label,
                Location = new Point(left, top),
                Size = new Size(290, 18),
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8)
            };

            ComboBox combo = new ComboBox
            {
                Location = new Point(left, top + 19),
                Size = new Size(290, 30),
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.Text(9)
            };

            combo.Items.AddRange(values.Cast<object>().ToArray());

            if (combo.Items.Count > 0)
                combo.SelectedIndex = 0;

            parent.Controls.Add(lbl);
            parent.Controls.Add(combo);

            return combo;
        }

        private Button CreateSmallButton(string text, int left, int top, Color color, int width)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(left, top),
                Size = new Size(width, 32),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(8),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }
    }
}