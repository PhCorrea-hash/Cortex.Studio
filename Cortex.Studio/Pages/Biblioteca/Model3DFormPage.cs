using Cortex.Studio.Components;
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
    public class Model3DFormPage : UserControl, ICxPage
    {
        public string PageTitle => "Workspace de Asset 3D";
        public string PageDescription => "Importe malhas tridimensionais, mapeie polígonos e configure o canal de sincronização directa com o Blender.";

        private Panel _viewportPanel = default!;
        private Label _viewportStatusLabel = default!;
        private string _selectedModelPath = string.Empty;

        public event EventHandler? BackRequested;

        public Model3DFormPage()
        {
            BackColor = CxTheme.Background;
            Dock = DockStyle.Fill;
            BuildLayout();
        }

        private void BuildLayout()
        {
            Panel root = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            Controls.Add(root);

            // Botão Voltar
            Button btnBack = new Button { Text = "← Voltar para a Biblioteca 3D", Location = new Point(24, 15), FlatStyle = FlatStyle.Flat, ForeColor = CxTheme.TextSecondary, Font = CxFonts.TextBold(9), AutoSize = true, Cursor = Cursors.Hand };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (s, e) => BackRequested?.Invoke(this, EventArgs.Empty);
            root.Controls.Add(btnBack);

            CxDesignUtils.BuildHeader(root, PageTitle, PageDescription, new Point(24, 45));

            // --- DIVISÃO LAYOUT SIDE-BY-SIDE (Esquerda: Inputs | Direita: Viewport) ---

            // Quadrante Esquerdo (Inputs)
            FlowLayoutPanel formContainer = new FlowLayoutPanel
            {
                Location = new Point(24, 150),
                Size = new Size(460, 500),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent
            };
            root.Controls.Add(formContainer);

            var iptName = CxDesignUtils.CreateTextBox("Nome Identificador do Asset *", string.Empty, null, width: 420);

            var categories = new List<string> { "Personagem", "Veículo", "Cenário (Environment)", "Item (Prop)", "Arma" };
            var iptCategory = CxDesignUtils.CreateComboBox("Categoria Mesh", categories, categories[0], null, width: 420);

            var iptPath = CxDesignUtils.CreatePathInput("Ficheiro de Geometria (.obj, .fbx, .gltf) *", string.Empty, path => {
                _selectedModelPath = path;
                UpdateViewportPreview(path);
            }, width: 420);

            var iptNotes = CxDesignUtils.CreateTextArea("Notas de Exportação e Rigging", string.Empty, null, width: 420, height: 120);

            formContainer.Controls.Add(iptName);
            formContainer.Controls.Add(iptCategory);
            formContainer.Controls.Add(iptPath);
            formContainer.Controls.Add(iptNotes);

            // Quadrante Direito (Viewport de Visualização)
            Label lblPreview = new Label { Text = "Render Viewport Ortográfica (Simulação Blender)", Location = new Point(510, 125), AutoSize = true, ForeColor = CxTheme.TextPrimary, Font = CxFonts.Title(11) };
            root.Controls.Add(lblPreview);

            _viewportPanel = new Panel
            {
                Location = new Point(510, 150),
                Size = new Size(610, 480),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.FromArgb(12, 12, 14),
                BorderStyle = BorderStyle.FixedSingle
            };
            root.Controls.Add(_viewportPanel);

            _viewportStatusLabel = new Label
            {
                Text = "Aguardando carregamento de ficheiro 3D...\n(Mapeamento de vértices processará aqui)",
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(10),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };
            _viewportPanel.Controls.Add(_viewportStatusLabel);

            // Rodapé da Página
            Panel footer = new Panel { Dock = DockStyle.Bottom, Height = 70, BackColor = CxTheme.Surface };
            Button btnImport = new Button { Text = "Vincular Asset à Biblioteca", Location = new Point(940, 15), Width = 180, Height = 40, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(234, 118, 0), ForeColor = Color.White, Font = CxFonts.TextBold(10), Cursor = Cursors.Hand };
            btnImport.FlatAppearance.BorderSize = 0;
            btnImport.Click += (s, e) => { CxMessage.Show("Modelo guardado!", CxMessageType.Success); BackRequested?.Invoke(this, EventArgs.Empty); };
            footer.Controls.Add(btnImport);
            this.Controls.Add(footer);
            footer.BringToFront();
        }

        private void UpdateViewportPreview(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath)) return;

            _viewportPanel.Controls.Clear();

            string directory = Path.GetDirectoryName(filePath);
            string baseName = Path.GetFileNameWithoutExtension(filePath);
            string[] extensions = { ".png", ".jpg", ".jpeg" };

            string foundImage = null;
            foreach (var ext in extensions)
            {
                string testPath = Path.Combine(directory, baseName + ext);
                if (File.Exists(testPath)) { foundImage = testPath; break; }
            }

            if (foundImage != null)
            {
                PictureBox pb = new PictureBox { Image = Image.FromFile(foundImage), SizeMode = PictureBoxSizeMode.Zoom, Dock = DockStyle.Fill, BackColor = Color.Transparent };
                _viewportPanel.Controls.Add(pb);
            }
            else
            {
                Panel mockGrid = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(24, 24, 28) };
                Label lblGrid = new Label { Text = $"📦 {Path.GetFileName(filePath)}\n\nMalha associada com sucesso.\nPronto para renderização de shading e ponte com a cena ativa do Blender.", ForeColor = Color.LightSkyBlue, Font = CxFonts.TextBold(10), TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Fill };
                mockGrid.Controls.Add(lblGrid);
                _viewportPanel.Controls.Add(mockGrid);
            }
        }

        private void NavigateBack()
        {
            var targetPage = new ModelosPage();
            this.Parent.Controls.Add(targetPage);
            targetPage.Dock = DockStyle.Fill;
            targetPage.BringToFront();
            this.Dispose();
        }
    }
}
