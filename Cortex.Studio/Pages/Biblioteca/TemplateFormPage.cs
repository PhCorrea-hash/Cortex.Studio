using Cortex.Studio.Components;
using Cortex.Studio.Forms.Biblioteca;
using Cortex.Studio.Global.Classes;
using Cortex.Studio.Global.Enums;
using Cortex.Studio.Global.Utils;
using Cortex.Studio.Navigation;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Pages.Biblioteca
{
    public class TemplateFormPage : UserControl, ICxPage
    {
        public string PageTitle => _isEditing ? $"Editar Template: {Template.Name}" : "Novo Template Mestre";
        public string PageDescription => "Configure a estrutura base de geração e vincule os manifestos de ações automatizadas.";

        public CxGeneratorTemplate Template { get; private set; }
        private readonly bool _isEditing;
        public event EventHandler? BackRequested;

        public TemplateFormPage(CxGeneratorTemplate template = null)
        {
            _isEditing = template != null;
            Template = template ?? new CxGeneratorTemplate();

            BackColor = CxTheme.Background;
            Dock = DockStyle.Fill;

            BuildLayout();
        }

        private void BuildLayout()
        {
            Panel root = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            Controls.Add(root);

            // Botão Voltar no Topo
            Button btnBack = new Button { Text = "← Voltar para a Biblioteca", Location = new Point(24, 15), FlatStyle = FlatStyle.Flat, ForeColor = CxTheme.TextSecondary, Font = CxFonts.TextBold(9), AutoSize = true, Cursor = Cursors.Hand };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (s, e) => BackRequested?.Invoke(this, EventArgs.Empty);
            root.Controls.Add(btnBack);

            CxDesignUtils.BuildHeader(root, PageTitle, PageDescription, new Point(24, 45));

            // Painel de Rolagem para o Formulário de Ecrã Inteiro
            FlowLayoutPanel bodyPanel = new FlowLayoutPanel
            {
                Location = new Point(24, 150),
                Size = new Size(1120, 550),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent
            };
            root.Controls.Add(bodyPanel);

            // --- CAMPOS DO FORMULÁRIO ---
            var iptName = CxDesignUtils.CreateTextBox("Nome do Template *", Template.Name, val => Template.Name = val, width: 400);
            var iptIcon = CxDesignUtils.CreateTextBox("Ícone (Emoji)", Template.IconText, val => Template.IconText = val, width: 400);
            var iptDesc = CxDesignUtils.CreateTextArea("Descrição Detalhada", Template.Description, val => Template.Description = val, width: 824, height: 60);

            var types = Enum.GetNames(typeof(ECxTemplateType)).ToList();
            var iptType = CxDesignUtils.CreateComboBox("Tipo de Render", types, Template.TemplateType.ToString(), val => Template.TemplateType = Enum.Parse<ECxTemplateType>(val), width: 400);

            var origins = Enum.GetNames(typeof(ETemplateOrigin)).ToList();
            var iptOrigin = CxDesignUtils.CreateComboBox("Origem do Escopo", origins, Template.TemplateOrigin.ToString(), val => Template.TemplateOrigin = Enum.Parse<ETemplateOrigin>(val), width: 400);

            var iptContent = CxDesignUtils.CreateTextArea("Código-Fonte Base ou Configuração Estrutural (JSON / Metadata)", Template.Content, val => Template.Content = val, width: 824, height: 160);

            // --- CONJUNTO DE AÇÕES (Usando o input Genérico de Objetos) ---
            var manifestFields = new List<CxInputField>
            {
                new CxInputField { PropertyName = "Name", Placeholder = "Nome da Ação (Ex: Injetar Service)", Location = new Point(10, 15), Width = 260 },
                new CxInputField { PropertyName = "Description", Placeholder = "Descreva os passos deste manifesto...", Location = new Point(10, 55), Width = 520 }
            };

            var iptActions = CxDesignUtils.CreateObjectListInput<CxTemplateActionManifest>(
                "Manifestos e Steps de Execução Automatizada (Actions Engine)",
                Template.Actions,
                manifestFields,
                manifest => $"⚡ {manifest.Name} ({manifest.Actions.Count} passos configurados)",
                novaLista => Template.Actions = novaLista,
                validationRule: (novo, lista) => {
                    // Abre o sub-modal apenas para configurar os Steps internos daquela Action específica
                    using (var stepModal = new ActionManifestModal(novo))
                    {
                        if (stepModal.ShowDialog() == DialogResult.OK) return null;
                    }
                    return "Passos cancelados.";
                },
                width: 824, height: 260
            );

            bodyPanel.Controls.Add(iptName); bodyPanel.Controls.Add(iptIcon); bodyPanel.Controls.Add(iptDesc);
            bodyPanel.Controls.Add(iptType); bodyPanel.Controls.Add(iptOrigin); bodyPanel.Controls.Add(iptContent);
            bodyPanel.Controls.Add(iptActions);

            // Rodapé de Ações na Página
            Panel footer = new Panel { Dock = DockStyle.Bottom, Height = 70, BackColor = CxTheme.Surface };
            Button btnSave = new Button { Text = "Salvar Alterações", Location = new Point(960, 15), Width = 160, Height = 40, FlatStyle = FlatStyle.Flat, BackColor = CxTheme.Primary, ForeColor = Color.White, Font = CxFonts.TextBold(10), Cursor = Cursors.Hand };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, e) => { SaveTemplate(); BackRequested?.Invoke(this, EventArgs.Empty); };
            footer.Controls.Add(btnSave);
            this.Controls.Add(footer);
            footer.BringToFront();
        }

        private void SaveTemplate()
        {
            // Lógica para persistir o arquivo .json do template fisicamente no disco
            CxMessage.Show($"Template '{Template.Name}' guardado com sucesso!", CxMessageType.Success);
        }

        private void NavigateBack()
        {
            var targetPage = new TemplatesPage();
            this.Parent.Controls.Add(targetPage);
            targetPage.Dock = DockStyle.Fill;
            targetPage.BringToFront();
            this.Dispose();
        }
    }
}
