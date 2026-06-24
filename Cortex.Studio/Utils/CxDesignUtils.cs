using Cortex.Studio.Components;
using Cortex.Studio.Global.Classes;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Global.Utils
{
    public enum ECxInputType
    {
        Text,
        ComboBox
    }

    public class CxInputField
    {
        public string PropertyName { get; set; } // O nome exato da propriedade na classe
        public string Placeholder { get; set; }
        public ECxInputType InputType { get; set; } = ECxInputType.Text;
        public List<string> Options { get; set; } = new List<string>(); // Usado se for ComboBox
        public int Width { get; set; } = 150;
        public Point Location { get; set; }
        public bool IsRequired { get; set; } = true;
    }

    public class CxDesignUtils
    {
        public static CxActionCard CreateActionCard(string icon, string title, string description, Action action)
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

            card.ActionClicked += (_, _) => action();

            return card;
        }

        /// <summary>
        /// Cria e adiciona um cabeçalho dinâmico em um painel.
        /// </summary>
        public static void BuildHeader(Panel root, string titleText, string subtitleText, Point location)
        {
            Label title = new Label
            {
                Text = titleText,
                Location = location,
                Size = new Size(780, 42),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(24),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label subtitle = new Label
            {
                Text = subtitleText,
                Location = new Point(location.X + 2, location.Y + 44), // Mantém o deslocamento original proporcional
                Size = new Size(900, 28),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(10),
                TextAlign = ContentAlignment.MiddleLeft
            };

            root.Controls.Add(title);
            root.Controls.Add(subtitle);
        }

        public static void BuildHeader(UserControl root, string titleText, string subtitleText, Point location)
        {
            Label title = new Label
            {
                Text = titleText,
                Location = location,
                Size = new Size(780, 42),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(24),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label subtitle = new Label
            {
                Text = subtitleText,
                Location = new Point(location.X + 2, location.Y + 44), // Mantém o deslocamento original proporcional
                Size = new Size(900, 28),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(10),
                TextAlign = ContentAlignment.MiddleLeft
            };

            root.Controls.Add(title);
            root.Controls.Add(subtitle);
        }

        /// <summary>
        /// Cria um container de métricas baseado em uma lista dinâmica de dados.
        /// </summary>
        public static void BuildMetrics(Panel root, List<MetricData> metricsList, Point location, Size size)
        {
            FlowLayoutPanel metricsContainer = new FlowLayoutPanel
            {
                Location = location,
                Size = size,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            foreach (var item in metricsList)
            {
                metricsContainer.Controls.Add(new CxMetricCard
                {
                    Title = item.Title,
                    Value = item.Value,
                    Description = item.Description
                });
            }

            root.Controls.Add(metricsContainer);
        }

        /// <summary>
        /// Cria um container de ações baseado em uma lista dinâmica de ações e callbacks.
        /// </summary>
        public static void BuildActions(Panel root, List<ActionData> actionsList, Point location, Size size)
        {
            FlowLayoutPanel actionsContainer = new FlowLayoutPanel
            {
                Location = location,
                Size = size,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            foreach (var item in actionsList)
            {
                actionsContainer.Controls.Add(CxDesignUtils.CreateActionCard(
                    item.Icon,
                    item.Title,
                    item.Description,
                    item.OnClickAction
                ));
            }

            root.Controls.Add(actionsContainer);
        }

        /// <summary>
        /// Constrói as abas usando a configuração genérica vinda do módulo global
        /// </summary>
        public static void BuildTabs(
            Panel root,
            Panel contentPanel,
            List<TabData<Control>> tabsConfig,
            List<CxTabButton> trackingList,
            Point location,
            Size size)
        {
            FlowLayoutPanel tabsPanel = new FlowLayoutPanel
            {
                Location = location,
                Size = size,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            trackingList.Clear();

            foreach (var tab in tabsConfig)
            {
                CxTabButton button = new CxTabButton
                {
                    TabKey = tab.Key,
                    Text = tab.Title,
                    Active = tab.IsActive,
                    Width = Math.Max(110, tab.Title.Length * 10),
                    Margin = new Padding(0, 0, 10, 0)
                };

                button.Click += (sender, e) =>
                {
                    foreach (CxTabButton btn in trackingList)
                    {
                        btn.Active = (btn.TabKey == button.TabKey);
                    }

                    RenderTabContent(contentPanel, tab.ContentFactory);
                };

                trackingList.Add(button);
                tabsPanel.Controls.Add(button);

                if (tab.IsActive)
                {
                    RenderTabContent(contentPanel, tab.ContentFactory);
                }
            }

            root.Controls.Add(tabsPanel);
        }

        private static void RenderTabContent(Panel contentPanel, Func<Control> contentFactory)
        {
            if (contentFactory == null) return;

            contentPanel.SuspendLayout();
            contentPanel.Controls.Clear();

            // O ContentFactory invoca e retorna o Control perfeitamente
            Control content = contentFactory.Invoke();
            if (content != null)
            {
                content.Dock = DockStyle.Fill;
                contentPanel.Controls.Add(content);
            }

            contentPanel.ResumeLayout();
        }

        #region Utilitários de Inputs Dinâmicos

        /// <summary>
        /// Cria um campo de texto padrão (TextBox) com label superior.
        /// </summary>
        public static Panel CreateTextBox(string labelText, string initialValue, Action<string> onTextChanged = null, int width = 340)
        {
            Panel container = CreateInputContainer(width, 65);
            Label label = CreateInputLabel(labelText, width);

            // O Panel que atua como o fundo/borda do input
            Panel inputBg = new Panel
            {
                Location = new Point(0, 22),
                Width = width,
                Height = 35, // Altura fixa para dar respiro
                BackColor = Color.FromArgb(35, 35, 38), // Cor de fundo do input (um pouco mais clara que o fundo geral)
                Padding = new Padding(10, 8, 10, 8) // Espaçamento interno
            };

            TextBox textBox = new TextBox
            {
                Text = initialValue,
                Dock = DockStyle.Fill, // Preenche o painel interno
                Font = CxFonts.Text(11),
                ForeColor = CxTheme.TextPrimary,
                BackColor = Color.FromArgb(35, 35, 38), // Mesma cor do Panel
                BorderStyle = BorderStyle.None // O segredo para remover a borda feia
            };

            textBox.TextChanged += (s, e) => onTextChanged?.Invoke(textBox.Text);

            inputBg.Controls.Add(textBox);
            container.Controls.Add(label);
            container.Controls.Add(inputBg);

            return container;
        }

        /// <summary>
        /// Cria um campo de texto multi-linha (TextArea) com label superior.
        /// </summary>
        public static Panel CreateTextArea(string labelText, string initialValue, Action<string> onTextChanged = null, int width = 500, int height = 100)
        {
            Panel container = CreateInputContainer(width, height + 25);
            Label label = CreateInputLabel(labelText, width);

            // O fundo escuro que envolve o texto
            Panel inputBg = new Panel
            {
                Location = new Point(0, 22),
                Width = width,
                Height = height,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(10, 8, 10, 8),
                BorderStyle = BorderStyle.None // Opcional: uma borda bem sutil se quiser delimitar
            };

            TextBox textArea = new TextBox
            {
                Text = initialValue,
                Dock = DockStyle.Fill,
                Multiline = true,
                // O SEGREDO AQUI: Remova a barra nativa
                ScrollBars = ScrollBars.None,
                Font = CxFonts.Text(11),
                ForeColor = CxTheme.TextPrimary,
                BackColor = Color.FromArgb(30, 30, 30),
                BorderStyle = BorderStyle.None
            };

            textArea.TextChanged += (s, e) => onTextChanged?.Invoke(textArea.Text);

            inputBg.Controls.Add(textArea);
            container.Controls.Add(label);
            container.Controls.Add(inputBg);

            return container;
        }

        /// <summary>
        /// Cria um Switch de liga/desliga (Checkbox estilizado ou seu componente customizado).
        /// </summary>
        public static Panel CreateSwitch(string labelText, bool initialState, Action<bool> onCheckedChanged, int width = 340)
        {
            Panel container = CreateInputContainer(width, 40);

            CheckBox toggle = new CheckBox
            {
                Text = labelText,
                Checked = initialState,
                Location = new Point(0, 5),
                AutoSize = true,
                Font = CxFonts.Text(12),
                ForeColor = CxTheme.TextPrimary
            };

            toggle.CheckedChanged += (s, e) => onCheckedChanged?.Invoke(toggle.Checked);

            container.Controls.Add(toggle);
            return container;
        }

        /// <summary>
        /// Cria uma lista de seleção (ComboBox/Options) com label superior.
        /// </summary>
        public static Panel CreateComboBox(string labelText, List<string> options, string selectedValue, Action<string> onSelectedChanged, int width = 340)
        {
            Panel container = CreateInputContainer(width, 65);
            Label label = CreateInputLabel(labelText, width);

            // Botão que "finge" ser o ComboBox
            Button fakeCombo = new Button
            {
                Text = string.IsNullOrEmpty(selectedValue) ? options.FirstOrDefault() : selectedValue,
                Location = new Point(0, 22),
                Width = width,
                Height = 35,
                Font = CxFonts.Text(11),
                ForeColor = CxTheme.TextPrimary,
                BackColor = Color.FromArgb(30, 30, 30),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            fakeCombo.FlatAppearance.BorderColor = Color.FromArgb(60, 60, 60); // Borda sutil dark

            // Adiciona o ícone da setinha usando texto alinhado à direita
            Label arrow = new Label
            {
                Text = "▼",
                Font = CxFonts.Text(9),
                ForeColor = CxTheme.TextSecondary,
                AutoSize = true,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            fakeCombo.Controls.Add(arrow);
            // Posiciona a seta no canto direito
            arrow.Location = new Point(fakeCombo.Width - 25, (fakeCombo.Height - arrow.Height) / 2);

            // O Menu Dropdown Escuro
            ContextMenuStrip dropdown = new ContextMenuStrip
            {
                BackColor = Color.FromArgb(40, 40, 40),
                ForeColor = CxTheme.TextPrimary,
                ShowImageMargin = false, // Remove a faixa cinza lateral
                Font = CxFonts.Text(10)
            };

            foreach (var option in options)
            {
                var item = dropdown.Items.Add(option);
                item.Click += (s, e) =>
                {
                    fakeCombo.Text = option;
                    onSelectedChanged?.Invoke(option);
                };
            }

            // Ação de abrir o dropdown
            EventHandler openDropdown = (s, e) =>
            {
                dropdown.MinimumSize = new Size(fakeCombo.Width, 0); // Mesma largura do botão
                dropdown.Show(fakeCombo, new Point(0, fakeCombo.Height));
            };

            fakeCombo.Click += openDropdown;
            arrow.Click += openDropdown; // Clicar na seta também abre

            container.Controls.Add(label);
            container.Controls.Add(fakeCombo);

            return container;
        }

        /// <summary>
        /// Cria um grupo de Radio Buttons orientados horizontal ou verticalmente.
        /// </summary>
        public static Panel CreateRadioGroup(string groupLabel, List<string> options, string selectedOption, Action<string> onRadioChanged, bool horizontal = true, int width = 500)
        {
            Panel container = CreateInputContainer(width, horizontal ? 65 : (options.Count * 25) + 30);

            Label label = CreateInputLabel(groupLabel, width);
            container.Controls.Add(label);

            int xOffset = 0;
            int yOffset = 22;

            foreach (var option in options)
            {
                RadioButton radio = new RadioButton
                {
                    Text = option,
                    Checked = (option == selectedOption),
                    Location = new Point(xOffset, yOffset),
                    AutoSize = true,
                    Font = CxFonts.Text(11),
                    ForeColor = CxTheme.TextPrimary
                };

                radio.CheckedChanged += (s, e) =>
                {
                    if (radio.Checked) onRadioChanged?.Invoke(option);
                };

                container.Controls.Add(radio);

                if (horizontal)
                    xOffset += radio.Width + 20; 
                else
                    yOffset += 25; 
            }

            return container;
        }

        /// <summary>
        /// Cria um campo de seleção de diretório (Path Input) com um botão de busca integrado.
        /// </summary>
        public static Panel CreatePathInput(string labelText, string initialValue, Action<string> onPathSelected, int width = 340)
        {
            Panel container = CreateInputContainer(width, 65);
            Label label = CreateInputLabel(labelText, width);

            // O fundo escuro que atua como a borda do componente
            Panel inputBg = new Panel
            {
                Location = new Point(0, 22),
                Width = width,
                Height = 35,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(10, 8, 2, 8) // Padding menor na direita para o botão
            };

            // Botão de "Procurar" integrado dentro do input
            Button btnBrowse = new Button
            {
                Text = "...",
                Dock = DockStyle.Right,
                Width = 40,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(45, 45, 48), // Levemente mais claro para destacar como botão
                ForeColor = CxTheme.TextPrimary,
                Cursor = Cursors.Hand,
                Font = CxFonts.Text(10)
            };
            btnBrowse.FlatAppearance.BorderSize = 0; // Remove a borda padrão do WinForms

            // TextBox para exibir o caminho selecionado
            TextBox txtPath = new TextBox
            {
                Text = initialValue,
                Dock = DockStyle.Fill,
                Font = CxFonts.Text(11),
                ForeColor = CxTheme.TextPrimary,
                BackColor = Color.FromArgb(30, 30, 30),
                BorderStyle = BorderStyle.None,
                ReadOnly = false // Mude para true se não quiser que o usuário digite o caminho manualmente
            };

            // Lógica para abrir o seletor de pastas do Windows
            btnBrowse.Click += (s, e) =>
            {
                using (FolderBrowserDialog fbd = new FolderBrowserDialog())
                {
                    fbd.Description = $"Selecione o diretório para: {labelText}";
                    fbd.SelectedPath = string.IsNullOrEmpty(txtPath.Text) ? "C:\\" : txtPath.Text;

                    if (fbd.ShowDialog() == DialogResult.OK)
                    {
                        txtPath.Text = fbd.SelectedPath;
                        onPathSelected?.Invoke(fbd.SelectedPath);
                    }
                }
            };

            // Evento caso o usuário digite manualmente (se ReadOnly for false)
            txtPath.TextChanged += (s, e) =>
            {
                // Dispara a ação se o caminho existir
                if (System.IO.Directory.Exists(txtPath.Text))
                {
                    onPathSelected?.Invoke(txtPath.Text);
                }
            };

            // A ordem de adição é importante para o DockStyle funcionar perfeitamente
            inputBg.Controls.Add(btnBrowse);
            inputBg.Controls.Add(txtPath);
            txtPath.BringToFront(); // Garante que o texto preencha o espaço à esquerda do botão

            container.Controls.Add(label);
            container.Controls.Add(inputBg);

            return container;
        }

        /// <summary>
        /// Cria um campo de seleção de Data.
        /// </summary>
        public static Panel CreateDateInput(string labelText, DateTime initialValue, Action<DateTime> onDateChanged, int width = 340)
        {
            Panel container = CreateInputContainer(width, 65);
            Label label = CreateInputLabel(labelText, width);

            Panel inputBg = new Panel
            {
                Location = new Point(0, 22),
                Width = width,
                Height = 35,
                BackColor = Color.FromArgb(35, 35, 38),
                Padding = new Padding(10, 6, 10, 6)
            };

            DateTimePicker dtpDate = new DateTimePicker
            {
                Value = initialValue,
                Format = DateTimePickerFormat.Short,
                Dock = DockStyle.Fill,
                Font = CxFonts.Text(11),
                // As cores afetam a área de texto, o calendário dropdown ainda dependerá do SO
                CalendarForeColor = CxTheme.TextPrimary,
                CalendarMonthBackground = Color.FromArgb(35, 35, 38),
                CalendarTitleBackColor = Color.FromArgb(90, 50, 200),
                CalendarTitleForeColor = Color.White
            };

            dtpDate.ValueChanged += (s, e) => onDateChanged?.Invoke(dtpDate.Value);

            inputBg.Controls.Add(dtpDate);
            container.Controls.Add(label);
            container.Controls.Add(inputBg);

            return container;
        }

        /// <summary>
        /// Cria um campo de seleção de Hora.
        /// </summary>
        public static Panel CreateTimeInput(string labelText, DateTime initialValue, Action<DateTime> onTimeChanged, int width = 340)
        {
            Panel container = CreateInputContainer(width, 65);
            Label label = CreateInputLabel(labelText, width);

            Panel inputBg = new Panel
            {
                Location = new Point(0, 22),
                Width = width,
                Height = 35,
                BackColor = Color.FromArgb(35, 35, 38),
                Padding = new Padding(10, 6, 10, 6)
            };

            DateTimePicker dtpTime = new DateTimePicker
            {
                Value = initialValue,
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true, // Remove o calendário e coloca as setas de hora
                Dock = DockStyle.Fill,
                Font = CxFonts.Text(11)
            };

            dtpTime.ValueChanged += (s, e) => onTimeChanged?.Invoke(dtpTime.Value);

            inputBg.Controls.Add(dtpTime);
            container.Controls.Add(label);
            container.Controls.Add(inputBg);

            return container;
        }

        /// <summary>
        /// Cria um input que permite adicionar múltiplas opções a uma lista (Estilo Tags).
        /// </summary>
        public static Panel CreateListInput(string labelText, List<string> initialList, Action<List<string>> onListChanged, int width = 400, int height = 150)
        {
            // O container é mais alto para caber as tags embaixo
            Panel container = CreateInputContainer(width, height);
            Label label = CreateInputLabel(labelText, width);

            // Lista interna para controle de estado
            List<string> currentList = initialList != null ? new List<string>(initialList) : new List<string>();

            // 1. O painel superior com o TextBox e o Botão de Add
            Panel inputBg = new Panel
            {
                Location = new Point(0, 22),
                Width = width,
                Height = 35,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(10, 8, 2, 8)
            };

            Button btnAdd = new Button
            {
                Text = "+",
                Dock = DockStyle.Right,
                Width = 40,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(90, 50, 200), // Roxo do tema para chamar atenção
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Font = CxFonts.Title(12)
            };
            btnAdd.FlatAppearance.BorderSize = 0;

            TextBox txtInput = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = CxFonts.Text(11),
                ForeColor = CxTheme.TextPrimary,
                BackColor = Color.FromArgb(30, 30, 30),
                BorderStyle = BorderStyle.None
            };

            inputBg.Controls.Add(btnAdd);
            inputBg.Controls.Add(txtInput);
            txtInput.BringToFront();

            // 2. O painel inferior onde as tags vão aparecer
            FlowLayoutPanel tagsContainer = new FlowLayoutPanel
            {
                Location = new Point(0, 65),
                Width = width,
                Height = height - 65,
                AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent
            };

            // Função local para renderizar as tags na tela
            void RenderTags()
            {
                tagsContainer.SuspendLayout();
                tagsContainer.Controls.Clear();

                foreach (var item in currentList)
                {
                    Panel tagPnl = new Panel
                    {
                        AutoSize = true,
                        AutoSizeMode = AutoSizeMode.GrowAndShrink,
                        BackColor = Color.FromArgb(45, 45, 48),
                        Padding = new Padding(8, 4, 8, 4),
                        Margin = new Padding(0, 0, 8, 8)
                    };

                    Label lblTag = new Label
                    {
                        Text = item,
                        AutoSize = true,
                        ForeColor = CxTheme.TextPrimary,
                        Font = CxFonts.Text(9),
                        Location = new Point(8, 4)
                    };

                    Label lblRemove = new Label
                    {
                        Text = " x ",
                        AutoSize = true,
                        ForeColor = Color.IndianRed,
                        Cursor = Cursors.Hand,
                        Font = CxFonts.Text(9),
                        Location = new Point(lblTag.Right, 4)
                    };

                    // Quando clicar no "x", remove da lista e recarrega
                    lblRemove.Click += (s, e) =>
                    {
                        currentList.Remove(item);
                        RenderTags();
                        onListChanged?.Invoke(currentList);
                    };

                    tagPnl.Controls.Add(lblTag);
                    tagPnl.Controls.Add(lblRemove);

                    // Ajusta tamanho do panel baseado nos labels
                    tagPnl.Width = lblTag.Width + lblRemove.Width + 16;
                    tagPnl.Height = 24;

                    tagsContainer.Controls.Add(tagPnl);
                }
                tagsContainer.ResumeLayout();
            }

            // Lógica de adicionar
            Action addItem = () =>
            {
                string val = txtInput.Text.Trim();
                if (!string.IsNullOrEmpty(val) && !currentList.Contains(val))
                {
                    currentList.Add(val);
                    txtInput.Clear();
                    RenderTags();
                    onListChanged?.Invoke(currentList); // Dispara a alteração para o config
                }
            };

            btnAdd.Click += (s, e) => addItem();

            // Permite adicionar apertando Enter
            txtInput.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true; // Evita o barulho de erro do Windows
                    addItem();
                }
            };

            // Renderiza a lista inicial
            RenderTags();

            container.Controls.Add(label);
            container.Controls.Add(inputBg);
            container.Controls.Add(tagsContainer);

            return container;
        }

        /// <summary>
        /// Componente genérico para criar e gerenciar uma lista de objetos complexos na UI.
        /// </summary>
        public static Panel CreateObjectListInput<T>(
            string labelText,
            List<T> initialList,
            List<CxInputField> fields,
            Func<T, string> displayFormat,
            Action<List<T>> onListChanged,
            Func<T, List<T>, string> validationRule = null,
            int width = 500, int height = 280) where T : new()
        {
            Panel container = CreateInputContainer(width, height);
            Label label = CreateInputLabel(labelText, width);

            List<T> currentList = initialList != null ? new List<T>(initialList) : new List<T>();

            // --- ÁREA DE INPUTS DINÂMICA ---
            Panel inputArea = new Panel
            {
                Location = new Point(0, 22),
                Width = width,
                Height = 110,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(10)
            };

            // Dicionário para guardar a referência de qual controle pertence a qual propriedade
            Dictionary<string, Control> inputControls = new Dictionary<string, Control>();

            foreach (var field in fields)
            {
                Control ctrl = null;

                if (field.InputType == ECxInputType.Text)
                {
                    ctrl = new TextBox
                    {
                        Location = field.Location,
                        Width = field.Width,
                        Font = CxFonts.Text(10),
                        ForeColor = CxTheme.TextPrimary,
                        BackColor = Color.FromArgb(45, 45, 48),
                        BorderStyle = BorderStyle.FixedSingle,
                        PlaceholderText = field.Placeholder
                    };
                }
                else if (field.InputType == ECxInputType.ComboBox)
                {
                    var cb = new ComboBox
                    {
                        Location = field.Location,
                        Width = field.Width,
                        Font = CxFonts.Text(10),
                        ForeColor = CxTheme.TextPrimary,
                        BackColor = Color.FromArgb(45, 45, 48),
                        FlatStyle = FlatStyle.Flat,
                        DropDownStyle = ComboBoxStyle.DropDownList
                    };
                    if (field.Options != null) cb.Items.AddRange(field.Options.ToArray());
                    if (cb.Items.Count > 0) cb.SelectedIndex = 0;
                    ctrl = cb;
                }

                if (ctrl != null)
                {
                    inputArea.Controls.Add(ctrl);
                    inputControls.Add(field.PropertyName, ctrl);
                }
            }

            // Botão Adicionar (Fica fixo no canto inferior direito da input area)
            Button btnAdd = new Button
            {
                Text = "Adicionar",
                Location = new Point(width - 140, 54),
                Width = 120,
                Height = 25,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(90, 50, 200),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Font = CxFonts.TextBold(9)
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            inputArea.Controls.Add(btnAdd);

            // --- ÁREA DA LISTA (Tags renderizadas) ---
            FlowLayoutPanel listContainer = new FlowLayoutPanel
            {
                Location = new Point(0, 140),
                Width = width,
                Height = height - 140,
                AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent
            };

            void RenderList()
            {
                listContainer.SuspendLayout();
                listContainer.Controls.Clear();

                foreach (var item in currentList)
                {
                    Panel tagPnl = new Panel
                    {
                        AutoSize = true,
                        AutoSizeMode = AutoSizeMode.GrowAndShrink,
                        BackColor = Color.FromArgb(45, 45, 48),
                        Padding = new Padding(8, 4, 8, 4),
                        Margin = new Padding(0, 0, 8, 8)
                    };

                    Label lblTag = new Label
                    {
                        // Usa a função anônima para desenhar o texto da tag conforme configurado!
                        Text = displayFormat(item),
                        AutoSize = true,
                        ForeColor = CxTheme.TextPrimary,
                        Font = CxFonts.Text(9),
                        Location = new Point(8, 4)
                    };

                    Label lblRemove = new Label
                    {
                        Text = " x ",
                        AutoSize = true,
                        ForeColor = Color.IndianRed,
                        Cursor = Cursors.Hand,
                        Font = CxFonts.Text(9),
                        Location = new Point(lblTag.Right, 4)
                    };

                    lblRemove.Click += (s, e) =>
                    {
                        currentList.Remove(item);
                        RenderList();
                        onListChanged?.Invoke(currentList);
                    };

                    tagPnl.Controls.Add(lblTag);
                    tagPnl.Controls.Add(lblRemove);
                    tagPnl.Width = lblTag.Width + lblRemove.Width + 16;
                    tagPnl.Height = 24;

                    listContainer.Controls.Add(tagPnl);
                }
                listContainer.ResumeLayout();
            }

            // Lógica Genérica de Criação via Reflection
            btnAdd.Click += (s, e) =>
            {
                T newItem = new T();

                foreach (var field in fields)
                {
                    Control ctrl = inputControls[field.PropertyName];
                    string value = ctrl is TextBox txt ? txt.Text.Trim() : (ctrl as ComboBox)?.SelectedItem?.ToString();

                    if (field.IsRequired && string.IsNullOrWhiteSpace(value))
                    {
                        MessageBox.Show($"Preencha o campo: {field.Placeholder}", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Injeta o valor na propriedade do objeto usando Reflection
                    var propInfo = typeof(T).GetProperty(field.PropertyName);
                    if (propInfo != null)
                    {
                        try
                        {
                            // Se a propriedade de destino for um ENUM, usamos Enum.Parse
                            if (propInfo.PropertyType.IsEnum)
                            {
                                object enumValue = Enum.Parse(propInfo.PropertyType, value);
                                propInfo.SetValue(newItem, enumValue);
                            }
                            else
                            {
                                // Para tipos normais (string, int, etc), mantemos o ChangeType
                                propInfo.SetValue(newItem, Convert.ChangeType(value, propInfo.PropertyType));
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Erro ao converter valor para o campo {field.Placeholder}:\n{ex.Message}", "Erro de Tipagem", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return; // Interrompe a adição se der erro de conversão
                        }
                    }
                }

                // Validação customizada externa (ex: checar duplicatas)
                if (validationRule != null)
                {
                    string errorMsg = validationRule(newItem, currentList);
                    if (!string.IsNullOrEmpty(errorMsg))
                    {
                        MessageBox.Show(errorMsg, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                currentList.Add(newItem);

                // Limpa os inputs textuais
                foreach (var ctrl in inputControls.Values.OfType<TextBox>()) ctrl.Clear();
                inputControls.Values.OfType<TextBox>().FirstOrDefault()?.Focus();

                RenderList();
                onListChanged?.Invoke(currentList);
            };

            RenderList();

            container.Controls.Add(label);
            container.Controls.Add(inputArea);
            container.Controls.Add(listContainer);

            return container;
        }

        /// <summary>
        /// Cria uma lista de checkboxes baseada em uma coleção de objetos genéricos.
        /// Retorna apenas a lista dos objetos que estão selecionados.
        /// </summary>
        public static Panel CreateObjectCheckList<T>(
            string labelText,
            List<T> sourceList,
            List<T> preSelectedList,
            Func<T, string> displayFormat,
            Action<List<T>> onSelectionChanged,
            int width = 500, int height = 200)
        {
            Panel container = CreateInputContainer(width, height);
            Label label = CreateInputLabel(labelText, width);

            // Evita referências nulas
            var allItems = sourceList ?? new List<T>();
            var currentSelection = preSelectedList != null ? new List<T>(preSelectedList) : new List<T>();

            // O Painel onde os Checkboxes vão morar
            Panel bgPanel = new Panel
            {
                Location = new Point(0, 22),
                Width = width,
                Height = height - 22,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(10)
            };

            FlowLayoutPanel checkListContainer = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            // Para podermos comparar referências ou valores (já que os objetos pre-selecionados podem ser instâncias diferentes)
            bool IsItemSelected(T item)
            {
                // Tenta comparar por Equals (Ideal se a classe T tiver o Equals sobrescrito)
                if (currentSelection.Contains(item)) return true;

                // Fallback: Compara pelo texto de exibição (displayFormat)
                string itemText = displayFormat(item);
                return currentSelection.Any(sel => displayFormat(sel) == itemText);
            }

            foreach (var item in allItems)
            {
                CheckBox chk = new CheckBox
                {
                    Text = displayFormat(item),
                    Checked = IsItemSelected(item),
                    AutoSize = true,
                    Font = CxFonts.Text(10),
                    ForeColor = CxTheme.TextPrimary,
                    Margin = new Padding(0, 0, 0, 10),
                    Cursor = Cursors.Hand,
                    Tag = item // Guarda a referência do objeto real dentro do checkbox!
                };

                chk.CheckedChanged += (s, e) =>
                {
                    var selectedItem = (T)chk.Tag;

                    if (chk.Checked)
                    {
                        if (!currentSelection.Contains(selectedItem))
                            currentSelection.Add(selectedItem);
                    }
                    else
                    {
                        if (currentSelection.Contains(selectedItem))
                            currentSelection.Remove(selectedItem);
                    }

                    // Dispara o callback com a nova lista de selecionados
                    onSelectionChanged?.Invoke(currentSelection.ToList());
                };

                checkListContainer.Controls.Add(chk);
            }

            if (allItems.Count == 0)
            {
                Label emptyLabel = new Label
                {
                    Text = "Nenhum item disponível.",
                    ForeColor = CxTheme.TextMuted,
                    Font = CxFonts.Text(9),
                    AutoSize = true,
                    Margin = new Padding(5)
                };
                checkListContainer.Controls.Add(emptyLabel);
            }

            bgPanel.Controls.Add(checkListContainer);
            container.Controls.Add(label);
            container.Controls.Add(bgPanel);

            return container;
        }

        #endregion

        #region Helpers Privados de Layout

        private static Panel CreateInputContainer(int width, int height)
        {
            return new Panel
            {
                Width = width,
                Height = height,
                Margin = new Padding(0, 0, 24, 20), 
                BackColor = Color.Transparent
            };
        }

        private static Label CreateInputLabel(string text, int width)
        {
            return new Label
            {
                Text = text,
                Location = new Point(0, 0),
                Width = width,
                Height = 18,
                Font = CxFonts.Text(10), 
                ForeColor = CxTheme.TextSecondary,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        #endregion
    }
}
