using Cortex.Studio.Global.Enums;
using Cortex.Studio.Theme;

namespace Cortex.Studio.Forms.Documents
{
    partial class CxDocumentRuleConfigModal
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
            this.Text = "CxDocumentRuleConfigModal";
        }

        #endregion

        private void InitializeModal()
        {
            Text = string.IsNullOrWhiteSpace(_workingRule.Name)
                ? "Nova Regra de Documento"
                : $"Configurar Regra - {_workingRule.Name}";

            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(820, 720);
            MinimumSize = new Size(760, 640);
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
                BackColor = CxTheme.Background,
                Padding = new Padding(28, 24, 28, 86),
                AutoScroll = true
            };

            Panel footer = BuildFooterPanel();

            Controls.Add(root);
            Controls.Add(footer);

            Label title = new Label
            {
                Text = "Configurar regra",
                Dock = DockStyle.Top,
                Height = 38,
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(20),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label subtitle = new Label
            {
                Text = "Defina como esta regra será aplicada durante o processamento de documentos.",
                Dock = DockStyle.Top,
                Height = 30,
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(9.5f),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Panel spacer = new Panel
            {
                Dock = DockStyle.Top,
                Height = 18,
                BackColor = Color.Transparent
            };

            root.Controls.Add(spacer);
            root.Controls.Add(subtitle);
            root.Controls.Add(title);

            Panel content = new Panel
            {
                Dock = DockStyle.Top,
                Height = 540,
                BackColor = Color.Transparent
            };

            root.Controls.Add(content);
            content.BringToFront();

            Panel infoCard = CreateCard("Dados da regra", 230);
            infoCard.Location = new Point(0, 0);
            infoCard.Size = new Size(740, 230);

            BuildRuleInfoSection(infoCard);

            Panel paramsCard = CreateCard("Parâmetros", 280);
            paramsCard.Location = new Point(0, 252);
            paramsCard.Size = new Size(740, 280);

            BuildParametersSection(paramsCard);

            content.Controls.Add(infoCard);
            content.Controls.Add(paramsCard);
        }

        private void BuildRuleInfoSection(Panel card)
        {
            _txtName = AddTextField(card, "Nome", 18, 60, 320, "Ex: Normalizar nome do arquivo");

            _cbRuleType = AddComboField(
                card,
                "Tipo",
                360,
                60,
                220,
                Enum.GetNames(typeof(ECxDocumentRuleType))
            );

            Label orderLabel = new Label
            {
                Text = "Ordem",
                Location = new Point(604, 60),
                Size = new Size(100, 22),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(8.5f)
            };

            _numOrder = new NumericUpDown
            {
                Location = new Point(604, 84),
                Size = new Size(100, 30),
                Minimum = 0,
                Maximum = 999,
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Text(9)
            };

            _chkEnabled = new CheckBox
            {
                Text = "Regra ativa",
                Location = new Point(18, 126),
                Size = new Size(160, 26),
                BackColor = Color.Transparent,
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(9)
            };

            _txtDescription = AddMultilineField(
                card,
                "Descrição",
                18,
                158,
                686,
                48,
                "Descreva o que esta regra faz..."
            );

            card.Controls.Add(orderLabel);
            card.Controls.Add(_numOrder);
            card.Controls.Add(_chkEnabled);
        }

        private void BuildParametersSection(Panel card)
        {
            _lstParameters = new ListBox
            {
                Location = new Point(18, 60),
                Size = new Size(300, 170),
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = CxFonts.Text(9)
            };

            _txtParameterKey = AddTextField(card, "Chave", 340, 60, 180, "Ex: removeAccents");
            _txtParameterValue = AddTextField(card, "Valor", 540, 60, 164, "Ex: true");

            Button btnAdd = CreateSmallButton("Adicionar", 340, 140, CxTheme.Success, 100);
            Button btnEdit = CreateSmallButton("Editar", 450, 140, CxTheme.Blue, 80);
            Button btnRemove = CreateSmallButton("Remover", 540, 140, CxTheme.Danger, 90);

            Button btnPreset = CreateSmallButton("Carregar preset", 340, 190, CxTheme.Primary, 140);

            btnAdd.Click += (_, _) => AddParameter();
            btnEdit.Click += (_, _) => EditParameter();
            btnRemove.Click += (_, _) => RemoveParameter();
            btnPreset.Click += (_, _) => ApplyPresetByRuleType();

            _lstParameters.SelectedIndexChanged += (_, _) => FillParameterFields();

            card.Controls.Add(_lstParameters);
            card.Controls.Add(btnAdd);
            card.Controls.Add(btnEdit);
            card.Controls.Add(btnRemove);
            card.Controls.Add(btnPreset);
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
                Text = "Salvar Regra",
                Size = new Size(140, 40),
                BackColor = CxTheme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(9),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;

            footer.Resize += (_, _) =>
            {
                btnSave.Location = new Point(footer.ClientSize.Width - 158, 18);
                btnCancel.Location = new Point(footer.ClientSize.Width - 288, 18);
            };

            btnCancel.Click += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            btnSave.Click += (_, _) => SaveRule();

            footer.Controls.Add(btnCancel);
            footer.Controls.Add(btnSave);

            return footer;
        }

        private Panel CreateCard(string title, int height)
        {
            Panel card = new Panel
            {
                Height = height,
                BackColor = CxTheme.Surface
            };

            Label titleLabel = new Label
            {
                Text = title,
                Location = new Point(18, 16),
                Size = new Size(680, 28),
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
    }
}