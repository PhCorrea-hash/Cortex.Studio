using Cortex.Studio.Global.Classes;
using Cortex.Studio.Global.Enums;
using Cortex.Studio.Global.Utils;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cortex.Studio.Forms.Biblioteca
{
    public partial class ActionManifestModal : Form
    {
        private readonly CxTemplateActionManifest _manifest;

        public ActionManifestModal(CxTemplateActionManifest manifest)
        {
            _manifest = manifest ?? new CxTemplateActionManifest();

            Text = $"Configurar Passos da Ação: {_manifest.Name}";
            Size = new Size(700, 540);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = CxTheme.Background;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            BuildLayout();
        }

        private void BuildLayout()
        {
            // --- HEADER ---
            Panel headerPanel = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = CxTheme.Surface, Padding = new Padding(20) };
            Label lblTitle = new Label { Text = "⚙️ Configurar Passos (Steps)", Font = CxFonts.Title(14), ForeColor = CxTheme.TextPrimary, Location = new Point(20, 22), AutoSize = true };
            headerPanel.Controls.Add(lblTitle);
            Controls.Add(headerPanel);

            // --- INFORMAÇÃO ---
            Label lblInfo = new Label
            {
                Text = "Adicione a sequência de passos (terminal, ficheiros, classes) que esta ação irá gerar:",
                Location = new Point(20, 90),
                AutoSize = true,
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(10)
            };
            Controls.Add(lblInfo);

            // --- INPUTS DOS STEPS (Usando o gerador dinâmico de objetos) ---
            var stepFields = new List<CxInputField>
            {
                new CxInputField { PropertyName = "Type", InputType = ECxInputType.ComboBox, Options = Enum.GetNames(typeof(ECxTemplateActionType)).ToList(), Location = new Point(10, 15), Width = 230 },
                new CxInputField { PropertyName = "Target", Placeholder = "Alvo (Ex: NomeDaClasse / Opcional)", Location = new Point(250, 15), Width = 190, IsRequired = false },
                new CxInputField { PropertyName = "Path", Placeholder = "Caminho Relativo ou Comando (Ex: src/app/core)", Location = new Point(10, 55), Width = 430 }
            };

            var iptSteps = CxDesignUtils.CreateObjectListInput<CxTemplateActionStep>(
                "Lista de Passos de Execução",
                _manifest.Actions,
                stepFields,
                // O texto que vai aparecer na Tag depois que o utilizador clicar em adicionar
                step => $"▶ {step.Type} -> {(string.IsNullOrEmpty(step.Target) ? step.Path : step.Target)}",
                lista => _manifest.Actions = lista,
                width: 640, height: 300
            );

            iptSteps.Location = new Point(20, 130);
            Controls.Add(iptSteps);

            // --- FOOTER ---
            Panel footer = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = CxTheme.Surface };
            Button btnDone = new Button
            {
                Text = "Concluir Manifesto",
                Location = new Point(510, 12),
                Width = 150,
                Height = 35,
                FlatStyle = FlatStyle.Flat,
                BackColor = CxTheme.Success,
                ForeColor = Color.White,
                Font = CxFonts.TextBold(9),
                Cursor = Cursors.Hand
            };
            btnDone.FlatAppearance.BorderSize = 0;

            // Ao concluir, devolve OK para a nossa página de Template
            btnDone.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };

            footer.Controls.Add(btnDone);
            Controls.Add(footer);
        }
    }
}
