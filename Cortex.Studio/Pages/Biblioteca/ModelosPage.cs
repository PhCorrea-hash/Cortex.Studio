using Cortex.Studio.Components;
using Cortex.Studio.Global.Classes;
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
    public class ModelosPage : UserControl, ICxPage
    {
        public string PageTitle => "Biblioteca 3D";
        public string PageDescription => "Gerencie assets tridimensionais, materiais e prepare o ambiente para integração com o Blender.";

        private FlowLayoutPanel _cardsContainer = default!;
        public event EventHandler<string>? ModelSelectedToOpen;

        public ModelosPage()
        {
            BackColor = CxTheme.Background;
            AutoScroll = true;
            Dock = DockStyle.Fill;
            BuildLayout();
            Load3DModels();
        }

        private void BuildLayout()
        {
            Panel root = new Panel { Dock = DockStyle.Top, Height = 1000, BackColor = Color.Transparent };
            Controls.Add(root);

            CxDesignUtils.BuildHeader(root, PageTitle, PageDescription, CxPositions.Zero);

            var acoes = new List<ActionData>
            {
                new ActionData { Icon = "🧊", Title = "Importar Modelo", Description = "Suporta .OBJ, .FBX.", OnClickAction = () => ModelSelectedToOpen?.Invoke(this, string.Empty) },
                new ActionData { Icon = "🎨", Title = "Materiais", Description = "Gerencie texturas e shaders globais.", OnClickAction = () => MessageBox.Show("Abre gerenciador de materiais") },
                new ActionData { Icon = "🔌", Title = "Sync Blender", Description = "Inicia a ponte de comunicação com o Blender.", OnClickAction = () => CxMessage.Show("Conectando ao daemon do Blender (WIP)...", Global.Enums.CxMessageType.Info) }
            };

            CxDesignUtils.BuildActions(root, acoes, new Point(0, 100), new Size(1120, 120));

            Label lblList = new Label { Text = "Assets no Repositório", Location = new Point(0, 250), Size = new Size(500, 30), ForeColor = CxTheme.TextPrimary, Font = CxFonts.Title(14) };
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

        private void Load3DModels()
        {
            // MOCK: Futuramente lerá os metadados dos modelos salvos
            var modelos = new List<dynamic>
            {
                new { Nome = "Personagem_Base.fbx", Tipo = "Character", Poligonos = "15.4k" },
                new { Nome = "Carro_Cyberpunk.obj", Tipo = "Vehicle", Poligonos = "85k" },
                new { Nome = "Predio_Modular_01.gltf", Tipo = "Environment", Poligonos = "3.2k" },
                new { Nome = "Arma_SciFi.fbx", Tipo = "Prop", Poligonos = "12k" }
            };

            _cardsContainer.Controls.Clear();

            foreach (var mod in modelos)
            {
                Panel card = new Panel { Width = 220, Height = 200, BackColor = CxTheme.Surface, Margin = new Padding(0, 0, 20, 20), Cursor = Cursors.Hand };

                // Placeholder visual da miniatura do modelo (Um painel mais escuro no topo)
                Panel thumbnailPlaceholder = new Panel { Dock = DockStyle.Top, Height = 120, BackColor = Color.FromArgb(20, 20, 22) };
                Label icon = new Label { Text = "🧊", Font = new Font("Segoe UI Emoji", 30F), ForeColor = Color.DimGray, AutoSize = true };
                thumbnailPlaceholder.Controls.Add(icon);

                // Centralizar o ícone de forma rústica
                thumbnailPlaceholder.Resize += (s, e) => { icon.Location = new Point((thumbnailPlaceholder.Width - icon.Width) / 2, (thumbnailPlaceholder.Height - icon.Height) / 2); };

                Label title = new Label { Text = mod.Nome, Font = CxFonts.TextBold(9), ForeColor = CxTheme.TextPrimary, Location = new Point(10, 130), Size = new Size(200, 18), AutoEllipsis = true };
                Label metaInfo = new Label { Text = $"Tipo: {mod.Tipo} | Polys: {mod.Poligonos}", Font = CxFonts.Text(8), ForeColor = CxTheme.TextMuted, Location = new Point(10, 150), Size = new Size(200, 15) };

                Button btnExport = new Button { Text = "Enviar p/ Blender", Location = new Point(10, 170), Size = new Size(200, 22), BackColor = Color.FromArgb(234, 118, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = CxFonts.TextBold(8) };
                btnExport.FlatAppearance.BorderSize = 0;
                card.Click += (s, e) => ModelSelectedToOpen?.Invoke(this, mod.Nome);
                foreach (Control c in card.Controls)
                {
                    if (c is not Button) c.Click += (s, e) => ModelSelectedToOpen?.Invoke(this, mod.Nome);
                }

                card.Controls.Add(thumbnailPlaceholder);
                card.Controls.Add(title);
                card.Controls.Add(metaInfo);
                card.Controls.Add(btnExport);

                _cardsContainer.Controls.Add(card);
            }
        }
    }
}
