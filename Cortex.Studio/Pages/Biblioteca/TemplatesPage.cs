using Cortex.Studio.Components;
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
    public class TemplatesPage : UserControl, ICxPage
    {
        public string PageTitle => "Templates de Geração";
        public string PageDescription => "Crie e gerencie os modelos de código (Páginas, Classes) e as ações automáticas de injeção.";

        private FlowLayoutPanel _cardsContainer = default!;
        public event EventHandler<CxGeneratorTemplate>? TemplateSelectedToOpen;

        public TemplatesPage()
        {
            BackColor = CxTheme.Background;
            AutoScroll = true;
            Dock = DockStyle.Fill;
            BuildLayout();
            LoadTemplates();
        }

        private void BuildLayout()
        {
            Panel root = new Panel { Dock = DockStyle.Top, Height = 1000, BackColor = Color.Transparent };
            Controls.Add(root);

            CxDesignUtils.BuildHeader(root, PageTitle, PageDescription, CxPositions.Zero);

            var acoes = new List<ActionData>
        {
            new ActionData { Icon = "📄", Title = "Nova Página", Description = "Template de UI.", OnClickAction = () => TemplateSelectedToOpen?.Invoke(this, new CxGeneratorTemplate { TemplateType = ECxTemplateType.Page }) },
            new ActionData { Icon = "🧩", Title = "Nova Classe", Description = "Template de Backend.", OnClickAction = () => TemplateSelectedToOpen?.Invoke(this, new CxGeneratorTemplate { TemplateType = ECxTemplateType.Class }) },
            new ActionData { Icon = "⚙️", Title = "Ações (Actions)", Description = "Gerenciar Manifestos.", OnClickAction = () => CxMessage.Show("Em construção", CxMessageType.Info) }
        };

            CxDesignUtils.BuildActions(root, acoes, new Point(0, 100), new Size(1120, 120));

            Label lblList = new Label { Text = "Templates Globais", Location = new Point(0, 250), Size = new Size(500, 30), ForeColor = CxTheme.TextPrimary, Font = CxFonts.Title(14) };
            root.Controls.Add(lblList);

            _cardsContainer = new FlowLayoutPanel
            {
                Location = new Point(0, 290),
                Size = new Size(1120, 650),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                BackColor = Color.Transparent
            };
            root.Controls.Add(_cardsContainer);
        }

        private void LoadTemplates()
        {
            // MOCK: Substitua pela leitura do diretório de Templates
            var templates = new List<CxGeneratorTemplate>
            {
                new CxGeneratorTemplate { Name = "Tabela Base (CRUD)", Description = "Gera a classe com Id, DataCriacao e Status.", TemplateType = ECxTemplateType.Class, IconText = "🧩" },
                new CxGeneratorTemplate { Name = "Dashboard Admin", Description = "Página com gráficos e cards superiores.", TemplateType = ECxTemplateType.Page, IconText = "📊" },
                new CxGeneratorTemplate { Name = "Formulário de Cadastro", Description = "Página de input com validação reativa.", TemplateType = ECxTemplateType.Page, IconText = "📝" }
            };

            _cardsContainer.Controls.Clear();

            foreach (var tpl in templates)
            {
                Panel card = new Panel { Width = 250, Height = 140, BackColor = CxTheme.Surface, Margin = new Padding(0, 0, 20, 20), Cursor = Cursors.Hand };

                Label icon = new Label { Text = tpl.IconText, Font = new Font("Segoe UI Emoji", 26F), ForeColor = Color.White, Location = new Point(100, 15), Size = new Size(50, 40) };
                Label title = new Label { Text = tpl.Name, Font = CxFonts.TextBold(10), ForeColor = CxTheme.TextPrimary, Location = new Point(10, 65), Size = new Size(230, 20), TextAlign = ContentAlignment.TopCenter };
                Label desc = new Label { Text = tpl.Description, Font = CxFonts.Text(8.5f), ForeColor = CxTheme.TextMuted, Location = new Point(10, 85), Size = new Size(230, 30), TextAlign = ContentAlignment.TopCenter, AutoEllipsis = true };

                Label typeBadge = new Label { Text = tpl.TemplateType.ToString(), Font = CxFonts.TextBold(8), ForeColor = Color.LightSkyBlue, Location = new Point(10, 115), AutoSize = true };

                card.Controls.Add(icon); card.Controls.Add(title); card.Controls.Add(desc); card.Controls.Add(typeBadge);

                card.Click += (s, e) => TemplateSelectedToOpen?.Invoke(this, tpl);
                foreach (Control c in card.Controls) c.Click += (s, e) => TemplateSelectedToOpen?.Invoke(this, tpl);

                _cardsContainer.Controls.Add(card);
            }
        }
    }
}
