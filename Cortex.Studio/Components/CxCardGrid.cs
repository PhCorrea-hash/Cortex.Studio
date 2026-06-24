using Cortex.Studio.Global.Environment;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Components
{
    public class CxCardGrid<T> : FlowLayoutPanel
    {
        // Evento disparado quando o usuário clica no card ou no botão de editar
        public event EventHandler<T>? ItemClicked;

        private const int CARD_HEIGHT = 120;
        private const int CARD_MARGIN = 16;

        public CxCardGrid()
        {
            AutoScroll = true;
            FlowDirection = FlowDirection.LeftToRight;
            WrapContents = true;
            BackColor = Color.Transparent;

            // Escuta o motor de responsividade para recalcular as larguras se a tela mudar
            if (!DesignMode)
            {
                CxWorkspaceEnvironment.WorkspaceResized += (_, _) => AdjustCardSizes();
            }
        }

        /// <summary>
        /// O método mágico que desenha a tela inteira baseado na sua lista.
        /// </summary>
        public void BindData(IEnumerable<T> items, Func<T, CxCardViewModel> mapper)
        {
            SuspendLayout();
            Controls.Clear();

            foreach (var item in items)
            {
                var vm = mapper(item);
                Panel card = BuildCard(vm, item);
                Controls.Add(card);
            }

            AdjustCardSizes();
            ResumeLayout();
        }

        private Panel BuildCard(CxCardViewModel vm, T originalItem)
        {
            Panel card = new Panel
            {
                Height = CARD_HEIGHT,
                BackColor = CxTheme.Surface,
                Margin = new Padding(0, 0, CARD_MARGIN, CARD_MARGIN),
                Cursor = Cursors.Hand
            };

            Label icon = new Label { Text = vm.IconText, Font = new Font("Segoe UI Emoji", 20F), ForeColor = Color.White, Location = new Point(16, 16), AutoSize = true };
            Label title = new Label { Text = vm.Title, Font = CxFonts.TextBold(11), ForeColor = CxTheme.TextPrimary, Location = new Point(60, 20), AutoSize = true };
            Label subtitle = new Label { Text = vm.Subtitle, Font = CxFonts.Text(9), ForeColor = CxTheme.TextSecondary, Location = new Point(60, 42), AutoSize = true, AutoEllipsis = true, Width = 220 };
            Label footer = new Label { Text = vm.FooterText, Font = CxFonts.Text(8), ForeColor = CxTheme.TextMuted, Location = new Point(16, 85), Size = new Size(250, 15), AutoEllipsis = true };

            // O Badge pode ser usado para Status ou Versões
            Label badge = new Label
            {
                Text = vm.BadgeText,
                Font = CxFonts.TextBold(8),
                ForeColor = vm.BadgeColor,
                Location = new Point(60, 62),
                AutoSize = true
            };

            // Botão genérico de ação
            Button btnAction = new Button { Text = "⋯", Size = new Size(30, 30), FlatStyle = FlatStyle.Flat, BackColor = CxTheme.SurfaceLight, ForeColor = CxTheme.TextPrimary, Cursor = Cursors.Hand };
            btnAction.FlatAppearance.BorderSize = 0;

            // Passamos a instância original 'T' de volta para quem estiver escutando!
            btnAction.Click += (s, e) => ItemClicked?.Invoke(this, originalItem);
            card.Click += (s, e) => ItemClicked?.Invoke(this, originalItem);

            card.Controls.Add(icon);
            card.Controls.Add(title);
            card.Controls.Add(subtitle);
            card.Controls.Add(badge);
            card.Controls.Add(footer);
            card.Controls.Add(btnAction);

            // Guardamos o botão na Tag para podermos reposicioná-lo no resize
            card.Tag = btnAction;

            return card;
        }

        private void AdjustCardSizes()
        {
            if (Controls.Count == 0 || CxWorkspaceEnvironment.AvailableContentWidth <= 0) return;

            // Descobre quantos cards cabem com base numa largura mínima (ex: 320px)
            int columns = CxWorkspaceEnvironment.CalculateColumnsForCards(320, CARD_MARGIN);

            // Calcula a largura exata de cada card para preencher 100% do espaço
            int calculatedWidth = (CxWorkspaceEnvironment.AvailableContentWidth / columns) - CARD_MARGIN;

            SuspendLayout();
            foreach (Control card in Controls)
            {
                card.Width = calculatedWidth;

                // Move o botão de ação sempre para o canto superior direito
                if (card.Tag is Button btnAction)
                {
                    btnAction.Location = new Point(calculatedWidth - 40, 16);
                }
            }
            ResumeLayout();
        }

        // Evita memory leaks ao fechar a página
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                CxWorkspaceEnvironment.WorkspaceResized -= (_, _) => AdjustCardSizes();
            }
            base.Dispose(disposing);
        }
    }
}
