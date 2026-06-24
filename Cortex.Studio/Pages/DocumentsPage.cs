using Cortex.Studio.Components;
using Cortex.Studio.Documents.Config;
using Cortex.Studio.Documents.Models;
using Cortex.Studio.Documents.Services;
using Cortex.Studio.Forms;
using Cortex.Studio.Forms.Documents;
using Cortex.Studio.Global.Enums;
using Cortex.Studio.Global.Utils;
using Cortex.Studio.Navigation;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Pages
{
    public class DocumentsPage : UserControl, ICxPage
    {
        public string PageTitle => "Documentos";

        public string PageDescription => "Converta, normalize, organize e processe documentos.";

        private readonly CxDocumentJobService _documentService = new();

        private CxDocumentJobConfig _currentJob = default!;

        private FlowLayoutPanel _actionsPanel = default!;
        private Panel _filesPanel = default!;
        private FlowLayoutPanel _rulesPanel = default!;

        private TextBox _jobNameTextBox = default!;
        private TextBox _outputFolderTextBox = default!;
        private ComboBox _operationComboBox = default!;
        private ComboBox _outputFormatComboBox = default!;

        private readonly CxDocumentJobRunner _jobRunner = new();

        private readonly CxDocumentJobHistoryService _historyService = new();

        private Panel _historyPanel = default!;
        private TextBox _historySearchTextBox = default!;

        private readonly CxDocumentJobPresetService _presetService = new();

        private FlowLayoutPanel _presetsPanel = default!;
        private TextBox _presetSearchTextBox = default!;
        private ComboBox _presetCategoryComboBox = default!;

        public DocumentsPage()
        {
            BackColor = CxTheme.Background;
            AutoScroll = true;

            _currentJob = _documentService.CreateEmptyJob();

            BuildPage();
            BindJobToFields();
            RenderFiles();
            RenderRules();
            RenderHistory();
        }

        private void BuildPage()
        {
            Panel root = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1560,
                BackColor = Color.Transparent
            };

            Controls.Add(root);

            BuildHeader(root);
            BuildQuickActions(root);
            BuildPresetsSection(root);
            BuildJobConfig(root);
            BuildFilesSection(root);
            BuildRulesSection(root);
            BuildHistorySection(root);
        }

        private void BuildHeader(Panel root)
        {
            Label title = new Label
            {
                Text = "Documentos",
                Location = new Point(0, 0),
                Size = new Size(760, 42),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(24),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label description = new Label
            {
                Text = "Crie uma fila de processamento para converter, normalizar ou organizar arquivos.",
                Location = new Point(2, 44),
                Size = new Size(900, 28),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(10),
                TextAlign = ContentAlignment.MiddleLeft
            };

            root.Controls.Add(title);
            root.Controls.Add(description);
        }

        private void BuildQuickActions(Panel root)
        {
            Label title = CreateSectionTitle("Ações rápidas", 96);
            root.Controls.Add(title);

            _actionsPanel = new FlowLayoutPanel
            {
                Location = new Point(0, 138),
                Size = new Size(1120, 136),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            _actionsPanel.Controls.Add(CreateActionCard(
                "📄",
                "Adicionar Arquivos",
                "Selecione documentos para montar uma fila de processamento.",
                AddFiles
            ));

            _actionsPanel.Controls.Add(CreateActionCard(
                "🔁",
                "Converter",
                "Converta arquivos para PDF, DOCX, XLSX, TXT e outros formatos.",
                () => SetOperation(ECxDocumentOperationType.Convert)
            ));

            _actionsPanel.Controls.Add(CreateActionCard(
                "🧹",
                "Normalizar",
                "Aplique regras para padronizar nomes, texto e estrutura.",
                () => SetOperation(ECxDocumentOperationType.Normalize)
            ));

            _actionsPanel.Controls.Add(CreateActionCard(
                "🧩",
                "Unir / Separar",
                "Prepare operações de junção, divisão ou extração de páginas.",
                () => SetOperation(ECxDocumentOperationType.Merge)
            ));

            root.Controls.Add(_actionsPanel);
        }

        private void BuildJobConfig(Panel root)
        {
            Panel card = CreateCard("Configuração do processamento", 210);
            card.Location = new Point(0, 560);
            card.Size = new Size(1120, 210);

            _jobNameTextBox = AddTextField(card, "Nome do processamento", 18, 60, 320, "Ex: Normalização de contratos");

            _operationComboBox = AddComboField(
                card,
                "Operação",
                360,
                60,
                220,
                Enum.GetNames(typeof(ECxDocumentOperationType))
            );

            _outputFormatComboBox = AddComboField(
                card,
                "Formato de saída",
                600,
                60,
                220,
                Enum.GetNames(typeof(ECxDocumentOutputFormat))
            );

            _outputFolderTextBox = AddPathField(
                card,
                "Pasta de saída",
                18,
                130,
                802,
                "Selecione a pasta onde os arquivos serão salvos"
            );

            CheckBox keepOriginal = new CheckBox
            {
                Text = "Manter arquivos originais",
                Location = new Point(850, 64),
                Size = new Size(230, 24),
                Checked = _currentJob.KeepOriginalFiles,
                BackColor = Color.Transparent,
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(9)
            };

            CheckBox saveHistory = new CheckBox
            {
                Text = "Salvar histórico",
                Location = new Point(850, 94),
                Size = new Size(230, 24),
                Checked = _currentJob.SaveHistory,
                BackColor = Color.Transparent,
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(9)
            };

            CheckBox openAfterFinish = new CheckBox
            {
                Text = "Abrir saída ao finalizar",
                Location = new Point(850, 124),
                Size = new Size(230, 24),
                Checked = _currentJob.OpenOutputAfterFinish,
                BackColor = Color.Transparent,
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(9)
            };

            keepOriginal.CheckedChanged += (_, _) => _currentJob.KeepOriginalFiles = keepOriginal.Checked;
            saveHistory.CheckedChanged += (_, _) => _currentJob.SaveHistory = saveHistory.Checked;
            openAfterFinish.CheckedChanged += (_, _) => _currentJob.OpenOutputAfterFinish = openAfterFinish.Checked;

            Button runButton = new Button
            {
                Text = "Executar Processamento",
                Location = new Point(850, 158),
                Size = new Size(230, 34),
                BackColor = CxTheme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(9),
                Cursor = Cursors.Hand
            };

            runButton.FlatAppearance.BorderSize = 0;

            runButton.Click += async (_, _) =>
            {
                await RunCurrentJobAsync();
            };

            card.Controls.Add(runButton);

            _operationComboBox.SelectedIndexChanged += (_, _) =>
            {
                if (Enum.TryParse(_operationComboBox.Text, out ECxDocumentOperationType operation))
                    _currentJob.OperationType = operation;
            };

            _outputFormatComboBox.SelectedIndexChanged += (_, _) =>
            {
                if (Enum.TryParse(_outputFormatComboBox.Text, out ECxDocumentOutputFormat format))
                    _currentJob.OutputFormat = format;
            };

            _jobNameTextBox.TextChanged += (_, _) => _currentJob.JobName = _jobNameTextBox.Text.Trim();
            _outputFolderTextBox.TextChanged += (_, _) => _currentJob.OutputFolderPath = _outputFolderTextBox.Text.Trim();

            card.Controls.Add(keepOriginal);
            card.Controls.Add(saveHistory);
            card.Controls.Add(openAfterFinish);

            root.Controls.Add(card);
        }

        private void BuildFilesSection(Panel root)
        {
            Panel card = CreateCard("Arquivos na fila", 300);
            card.Location = new Point(0, 796);
            card.Size = new Size(720, 300);

            Button addButton = CreateSmallButton("Adicionar", 540, 18, CxTheme.Primary, 90);
            Button clearButton = CreateSmallButton("Limpar", 638, 18, CxTheme.Danger, 70);

            addButton.Click += (_, _) => AddFiles();

            clearButton.Click += (_, _) =>
            {
                _currentJob.Files.Clear();
                RenderFiles();
            };

            _filesPanel = new Panel
            {
                Location = new Point(18, 60),
                Size = new Size(680, 210),
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            card.Controls.Add(addButton);
            card.Controls.Add(clearButton);
            card.Controls.Add(_filesPanel);

            root.Controls.Add(card);
        }

        private void BuildRulesSection(Panel root)
        {
            Panel card = CreateCard("Regras de processamento", 300);
            card.Location = new Point(750, 796);
            card.Size = new Size(370, 300);

            _rulesPanel = new FlowLayoutPanel
            {
                Location = new Point(18, 60),
                Size = new Size(330, 210),
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            card.Controls.Add(_rulesPanel);

            root.Controls.Add(card);
        }

        private CxDocumentActionCard CreateActionCard(
            string icon,
            string title,
            string description,
            Action action)
        {
            CxDocumentActionCard card = new CxDocumentActionCard
            {
                Icon = icon,
                Title = title,
                Description = description,
                Margin = new Padding(0, 0, 16, 0)
            };

            card.ActionClicked += (_, _) => action();

            return card;
        }

        private void AddFiles()
        {
            using OpenFileDialog dialog = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Todos os arquivos|*.*|PDF|*.pdf|Word|*.doc;*.docx|Excel|*.xls;*.xlsx|Imagens|*.png;*.jpg;*.jpeg;*.webp"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            foreach (string fileName in dialog.FileNames)
            {
                bool alreadyExists = _currentJob.Files.Any(x =>
                    x.OriginalPath.Equals(fileName, StringComparison.OrdinalIgnoreCase));

                if (alreadyExists)
                    continue;

                CxDocumentFile file = _documentService.CreateFileFromPath(fileName);
                _currentJob.Files.Add(file);
            }

            RenderFiles();
        }

        private void SetOperation(ECxDocumentOperationType operation)
        {
            _currentJob.OperationType = operation;
            _operationComboBox.SelectedItem = operation.ToString();
        }

        private void RenderFiles()
        {
            if (_filesPanel == null)
                return;

            _filesPanel.Controls.Clear();

            if (_currentJob.Files.Count == 0)
            {
                Label empty = new Label
                {
                    Text = "Nenhum arquivo adicionado.",
                    Dock = DockStyle.Top,
                    Height = 34,
                    ForeColor = CxTheme.TextMuted,
                    Font = CxFonts.Text(9),
                    TextAlign = ContentAlignment.MiddleLeft
                };

                _filesPanel.Controls.Add(empty);
                return;
            }

            foreach (CxDocumentFile file in _currentJob.Files.AsEnumerable().Reverse())
            {
                CxDocumentFileCard card = new CxDocumentFileCard
                {
                    File = file
                };

                _filesPanel.Controls.Add(card);
            }
        }

        private void RenderRules()
        {
            if (_rulesPanel == null)
                return;

            _rulesPanel.Controls.Clear();

            foreach (CxDocumentRule rule in _currentJob.Rules.OrderBy(x => x.Order))
            {
                Panel row = new Panel
                {
                    Width = 300,
                    Height = 52,
                    BackColor = CxTheme.SurfaceLight,
                    Margin = new Padding(0, 0, 0, 8),
                    Cursor = Cursors.Hand
                };

                CheckBox checkBox = new CheckBox
                {
                    Checked = rule.Enabled,
                    Location = new Point(8, 15),
                    Size = new Size(22, 22),
                    BackColor = Color.Transparent
                };

                Label title = new Label
                {
                    Text = rule.Name,
                    Location = new Point(36, 6),
                    Size = new Size(210, 22),
                    ForeColor = CxTheme.TextPrimary,
                    Font = CxFonts.TextBold(8.5f),
                    AutoEllipsis = true
                };

                Label subtitle = new Label
                {
                    Text = $"{rule.RuleType} • Ordem {rule.Order}",
                    Location = new Point(36, 28),
                    Size = new Size(210, 18),
                    ForeColor = CxTheme.TextMuted,
                    Font = CxFonts.Text(7.8f),
                    AutoEllipsis = true
                };

                Button editButton = new Button
                {
                    Text = "⋯",
                    Location = new Point(258, 10),
                    Size = new Size(32, 30),
                    BackColor = CxTheme.Surface,
                    ForeColor = CxTheme.TextPrimary,
                    FlatStyle = FlatStyle.Flat,
                    Font = CxFonts.TextBold(10),
                    Cursor = Cursors.Hand
                };
                editButton.FlatAppearance.BorderSize = 0;

                checkBox.CheckedChanged += (_, _) => rule.Enabled = checkBox.Checked;

                editButton.Click += (_, _) => EditRule(rule);

                row.DoubleClick += (_, _) => EditRule(rule);
                title.DoubleClick += (_, _) => EditRule(rule);
                subtitle.DoubleClick += (_, _) => EditRule(rule);

                row.Controls.Add(checkBox);
                row.Controls.Add(title);
                row.Controls.Add(subtitle);
                row.Controls.Add(editButton);

                _rulesPanel.Controls.Add(row);
            }

            Button addRuleButton = new Button
            {
                Text = "+ Nova regra",
                Width = 300,
                Height = 34,
                BackColor = CxTheme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(8.5f),
                Cursor = Cursors.Hand
            };

            addRuleButton.FlatAppearance.BorderSize = 0;
            addRuleButton.Click += (_, _) => AddRule();

            _rulesPanel.Controls.Add(addRuleButton);
        }

        private void BindJobToFields()
        {
            _jobNameTextBox.Text = _currentJob.JobName;
            _outputFolderTextBox.Text = _currentJob.OutputFolderPath;
            _operationComboBox.SelectedItem = _currentJob.OperationType.ToString();
            _outputFormatComboBox.SelectedItem = _currentJob.OutputFormat.ToString();
        }

        private Panel CreateCard(string title, int height)
        {
            Panel card = new Panel
            {
                Height = height,
                BackColor = CxTheme.Surface,
                Padding = new Padding(18)
            };

            Label label = new Label
            {
                Text = title,
                Location = new Point(18, 16),
                Size = new Size(700, 30),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(13),
                TextAlign = ContentAlignment.MiddleLeft
            };

            card.Controls.Add(label);

            return card;
        }

        private Label CreateSectionTitle(string text, int top)
        {
            return new Label
            {
                Text = text,
                Location = new Point(0, top),
                Size = new Size(500, 34),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(14),
                TextAlign = ContentAlignment.MiddleLeft
            };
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

                if (dialog.ShowDialog() == DialogResult.OK)
                    txt.Text = dialog.SelectedPath;
            };

            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
            parent.Controls.Add(btn);

            return txt;
        }

        private Button CreateSmallButton(string text, int left, int top, Color color, int width)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(left, top),
                Size = new Size(width, 30),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(8),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }

        private async Task RunCurrentJobAsync()
        {
            if (_currentJob.Files.Count == 0)
            {
                CxMessage.Show("Adicione pelo menos um arquivo para processar.", CxMessageType.Warning);
                return;
            }

            _currentJob.JobName = _jobNameTextBox.Text.Trim();
            _currentJob.OutputFolderPath = _outputFolderTextBox.Text.Trim();

            // 1. Instancia o Modal de Terminal para dar feedback visual
            using (var modal = new TerminalModal($"Processando: {_currentJob.JobName}", nameof(CxDocumentJobRunner)))
            {
                // Mostra o modal de forma não bloqueante
                modal.Show();

                try
                {
                    // 2. Roda o Runner injetando o Log do Modal!
                    CxDocumentJobResult result = await _jobRunner.RunAsync(
                        _currentJob,
                        CancellationToken.None,
                        logMessage =>
                        {
                            // Envia para o nosso Logger Global que construímos!
                            // Se tiver "ERROR", pinta de vermelho, se não, normal.
                            bool isError = logMessage.Contains("[ERROR]");
                            CxLogger.Log("Documentos", logMessage, isError);
                        });

                    if (_currentJob.SaveHistory)
                    {
                        _historyService.Register(_currentJob, result);
                        RenderHistory();
                    }

                    if (result.Success)
                    {
                        CxMessage.Show("Processamento finalizado com sucesso!", CxMessageType.Success);

                        // Opcional: Abre a pasta do Windows se a opção estiver marcada
                        if (_currentJob.OpenOutputAfterFinish && Directory.Exists(_currentJob.OutputFolderPath))
                        {
                            System.Diagnostics.Process.Start("explorer.exe", _currentJob.OutputFolderPath);
                        }
                    }
                    else
                    {
                        CxMessage.Show($"Concluído com erros. {result.FailedFiles} arquivos falharam.", CxMessageType.Warning);
                    }
                }
                catch (Exception ex)
                {
                    CxLogger.Error("Documentos", $"Falha crítica: {ex.Message}");
                    CxMessage.Show("Erro catastrófico ao processar documentos.", CxMessageType.Error);
                }
            }
        }

        private void AddRule()
        {
            int nextOrder = _currentJob.Rules.Count == 0
                ? 1
                : _currentJob.Rules.Max(x => x.Order) + 1;

            CxDocumentRule rule = new CxDocumentRule
            {
                Name = "Nova regra",
                Description = string.Empty,
                RuleType = ECxDocumentRuleType.NormalizeFileName,
                Enabled = true,
                Order = nextOrder,
                Parameters = new Dictionary<string, string>()
            };

            using CxDocumentRuleConfigModal modal = new CxDocumentRuleConfigModal(rule);

            if (modal.ShowDialog() != DialogResult.OK)
                return;

            _currentJob.Rules.Add(modal.Rule);

            RenderRules();
        }

        private void EditRule(CxDocumentRule rule)
        {
            using CxDocumentRuleConfigModal modal = new CxDocumentRuleConfigModal(rule);

            if (modal.ShowDialog() != DialogResult.OK)
                return;

            CxDocumentRule updatedRule = modal.Rule;

            rule.Name = updatedRule.Name;
            rule.Description = updatedRule.Description;
            rule.RuleType = updatedRule.RuleType;
            rule.Enabled = updatedRule.Enabled;
            rule.Order = updatedRule.Order;
            rule.Parameters = updatedRule.Parameters.ToDictionary(x => x.Key, x => x.Value);

            RenderRules();
        }

        private void BuildHistorySection(Panel root)
        {
            Panel card = CreateCard("Histórico de processamentos", 360);
            card.Location = new Point(0, 1130);
            card.Size = new Size(1120, 360);

            _historySearchTextBox = new TextBox
            {
                Location = new Point(18, 58),
                Size = new Size(360, 30),
                PlaceholderText = "Pesquisar histórico...",
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = CxFonts.Text(9)
            };

            Button clearButton = CreateSmallButton("Limpar", 982, 56, CxTheme.Danger, 90);

            clearButton.Click += (_, _) =>
            {
                _historyService.Clear();
                RenderHistory();
            };

            _historySearchTextBox.TextChanged += (_, _) => RenderHistory();

            _historyPanel = new Panel
            {
                Location = new Point(18, 106),
                Size = new Size(1070, 220),
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            card.Controls.Add(_historySearchTextBox);
            card.Controls.Add(clearButton);
            card.Controls.Add(_historyPanel);

            root.Controls.Add(card);
        }

        private void RenderHistory()
        {
            if (_historyPanel == null)
                return;

            _historyPanel.Controls.Clear();

            string search = _historySearchTextBox?.Text?.Trim() ?? string.Empty;

            List<CxDocumentJobHistoryItem> items = _historyService.Search(search);

            if (items.Count == 0)
            {
                Label empty = new Label
                {
                    Text = "Nenhum processamento encontrado.",
                    Dock = DockStyle.Top,
                    Height = 36,
                    ForeColor = CxTheme.TextMuted,
                    Font = CxFonts.Text(9),
                    TextAlign = ContentAlignment.MiddleLeft
                };

                _historyPanel.Controls.Add(empty);
                return;
            }

            foreach (CxDocumentJobHistoryItem item in items.AsEnumerable().Reverse())
            {
                CxDocumentHistoryCard card = new CxDocumentHistoryCard
                {
                    HistoryItem = item
                };

                card.OpenRequested += (_, selectedItem) =>
                {
                    OpenHistoryItem(selectedItem);
                };

                card.RerunRequested += async (_, selectedItem) =>
                {
                    await RerunHistoryItemAsync(selectedItem);
                };

                _historyPanel.Controls.Add(card);
            }
        }

        private void OpenHistoryItem(CxDocumentJobHistoryItem item)
        {
            _currentJob = _historyService.CloneJob(item.JobSnapshot);

            BindJobToFields();
            RenderFiles();
            RenderRules();

            MessageBox.Show(
                $"Processamento carregado:\n{item.JobName}",
                "Histórico",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private async Task RerunHistoryItemAsync(CxDocumentJobHistoryItem item)
        {
            _currentJob = _historyService.CloneJob(item.JobSnapshot);

            BindJobToFields();
            RenderFiles();
            RenderRules();

            await RunCurrentJobAsync();
        }

        private void BuildPresetsSection(Panel root)
        {
            Panel card = CreateCard("Presets de processamento", 230);
            card.Location = new Point(0, 304);
            card.Size = new Size(1120, 230);

            _presetSearchTextBox = new TextBox
            {
                Location = new Point(18, 58),
                Size = new Size(300, 30),
                PlaceholderText = "Pesquisar preset...",
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = CxFonts.Text(9)
            };

            _presetCategoryComboBox = new ComboBox
            {
                Location = new Point(332, 58),
                Size = new Size(200, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.Text(9)
            };

            _presetCategoryComboBox.Items.Add("Todas");

            foreach (string category in _presetService.GetCategories())
                _presetCategoryComboBox.Items.Add(category);

            _presetCategoryComboBox.SelectedIndex = 0;

            _presetSearchTextBox.TextChanged += (_, _) => RenderPresets();
            _presetCategoryComboBox.SelectedIndexChanged += (_, _) => RenderPresets();

            _presetsPanel = new FlowLayoutPanel
            {
                Location = new Point(18, 104),
                Size = new Size(1070, 100),
                AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            card.Controls.Add(_presetSearchTextBox);
            card.Controls.Add(_presetCategoryComboBox);
            card.Controls.Add(_presetsPanel);

            root.Controls.Add(card);

            RenderPresets();
        }

        private void RenderPresets()
        {
            if (_presetsPanel == null)
                return;

            _presetsPanel.Controls.Clear();

            string search = _presetSearchTextBox?.Text?.Trim() ?? string.Empty;
            string category = _presetCategoryComboBox?.SelectedItem?.ToString() ?? "Todas";

            List<CxDocumentJobPreset> presets = _presetService.Search(search, category);

            if (presets.Count == 0)
            {
                Label empty = new Label
                {
                    Text = "Nenhum preset encontrado.",
                    Width = 400,
                    Height = 40,
                    ForeColor = CxTheme.TextMuted,
                    Font = CxFonts.Text(9),
                    TextAlign = ContentAlignment.MiddleLeft
                };

                _presetsPanel.Controls.Add(empty);
                return;
            }

            foreach (CxDocumentJobPreset preset in presets)
            {
                CxDocumentPresetCard card = new CxDocumentPresetCard
                {
                    Preset = preset
                };

                card.PresetSelected += (_, selectedPreset) =>
                {
                    ApplyPreset(selectedPreset);
                };

                _presetsPanel.Controls.Add(card);
            }
        }

        private void ApplyPreset(CxDocumentJobPreset preset)
        {
            DialogResult result = MessageBox.Show(
                $"Aplicar o preset \"{preset.Name}\"?\n\nAs configurações atuais do processamento serão substituídas, mas os arquivos adicionados podem ser mantidos.",
                "Aplicar Preset",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            List<CxDocumentFile> currentFiles = _currentJob.Files.ToList();

            CxDocumentJobConfig newJob = preset.CreateJob();

            newJob.Files = currentFiles;
            newJob.OutputFolderPath = _currentJob.OutputFolderPath;
            newJob.InputFolderPath = _currentJob.InputFolderPath;
            newJob.ProjectId = _currentJob.ProjectId;
            newJob.ProjectName = _currentJob.ProjectName;

            _currentJob = newJob;

            BindJobToFields();
            RenderFiles();
            RenderRules();

            MessageBox.Show(
                $"Preset aplicado: {preset.Name}",
                "Documentos",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
