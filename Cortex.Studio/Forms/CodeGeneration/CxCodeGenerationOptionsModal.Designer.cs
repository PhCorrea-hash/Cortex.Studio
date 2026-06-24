using Cortex.Studio.Theme;

namespace Cortex.Studio.Forms.CodeGeneration
{
    partial class CxCodeGenerationOptionsModal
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

        private void InitializeModal()
        {
            Text = "Executar Geração";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(520, 640);
            MinimumSize = new Size(480, 560);
            BackColor = CxTheme.Background;
            ForeColor = CxTheme.TextPrimary;
            Font = CxFonts.Text();
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
        }

        private void BuildLayout()
        {
            Panel root = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(26, 24, 26, 86),
                BackColor = CxTheme.Background
            };

            Panel footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 76,
                BackColor = CxTheme.Surface,
                Padding = new Padding(18)
            };

            Controls.Add(root);
            Controls.Add(footer);

            Label title = new Label
            {
                Text = "Gerar código",
                Dock = DockStyle.Top,
                Height = 38,
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(20),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label subtitle = new Label
            {
                Text = "Selecione quais saídas deseja gerar para o projeto de desenvolvimento.",
                Dock = DockStyle.Top,
                Height = 42,
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(9.5f),
                TextAlign = ContentAlignment.MiddleLeft
            };

            _optionsList = new CheckedListBox
            {
                Dock = DockStyle.Fill,
                BackColor = CxTheme.Surface,
                ForeColor = CxTheme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                CheckOnClick = true,
                Font = CxFonts.Text(9.5f)
            };

            _optionsList.Items.Add("Classes C# (.cs)", true);
            _optionsList.Items.Add("Scripts SQL", true);
            _optionsList.Items.Add("JSON de Metadados", false);
            _optionsList.Items.Add("Formulários Angular", false);
            _optionsList.Items.Add("Formulários Flutter", false);
            _optionsList.Items.Add("Formulários React Native", false);
            _optionsList.Items.Add("Traduções", false);
            _optionsList.Items.Add("Documentação", false);
            _optionsList.Items.Add("Pacotes / Manifestos", false);

            Button cancelButton = new Button
            {
                Text = "Cancelar",
                Size = new Size(110, 40),
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(9),
                Cursor = Cursors.Hand
            };
            cancelButton.FlatAppearance.BorderSize = 0;

            Button executeButton = new Button
            {
                Text = "Executar",
                Size = new Size(130, 40),
                BackColor = CxTheme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(9),
                Cursor = Cursors.Hand
            };
            executeButton.FlatAppearance.BorderSize = 0;

            footer.Resize += (_, _) =>
            {
                executeButton.Location = new Point(footer.ClientSize.Width - 148, 18);
                cancelButton.Location = new Point(footer.ClientSize.Width - 268, 18);
            };

            cancelButton.Click += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            executeButton.Click += (_, _) =>
            {
                SelectedOptions = _optionsList.CheckedItems
                    .Cast<string>()
                    .ToList();

                if (SelectedOptions.Count == 0)
                {
                    MessageBox.Show(
                        "Selecione pelo menos uma opção para gerar.",
                        "Geração",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            };

            root.Controls.Add(_optionsList);
            root.Controls.Add(subtitle);
            root.Controls.Add(title);

            footer.Controls.Add(cancelButton);
            footer.Controls.Add(executeButton);
        }
    }
}