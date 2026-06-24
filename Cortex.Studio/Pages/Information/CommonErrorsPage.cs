using Cortex.Studio.Navigation;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Pages.Information
{
    public class CommonErrorsPage : UserControl, ICxPage
    {
        public string PageTitle => "Erros Comuns";
        public string PageDescription => "Base de conhecimento para catalogar e solucionar erros e exceções.";

        private FlowLayoutPanel _errorListPanel = default!;
        private Panel _detailsPanel = default!;
        private TextBox _searchBox = default!;
        private ComboBox _statusFilter = default!;
        private ComboBox _langFilter = default!;

        public CommonErrorsPage()
        {
            BackColor = CxTheme.Background;
            AutoScroll = true;
            BuildPage();
        }

        private void BuildPage()
        {
            Panel root = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(18)
            };
            Controls.Add(root);

            BuildHeader(root);
            BuildToolbar(root);
            BuildSplitContent(root);
        }

        private void BuildHeader(Panel root)
        {
            Label title = new Label
            {
                Text = PageTitle,
                Location = new Point(18, 18),
                Size = new Size(500, 40),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(24),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label desc = new Label
            {
                Text = PageDescription,
                Location = new Point(20, 60),
                Size = new Size(500, 20),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(10)
            };

            root.Controls.Add(title);
            root.Controls.Add(desc);
        }

        private void BuildToolbar(Panel root)
        {
            Panel toolbar = new Panel
            {
                Location = new Point(18, 100),
                Size = new Size(1080, 50),
                BackColor = CxTheme.Surface,
            };

            _searchBox = new TextBox
            {
                Location = new Point(10, 10),
                Size = new Size(300, 30),
                PlaceholderText = "Pesquisar por código, mensagem ou linguagem...",
                Font = CxFonts.Text(9),
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle
            };

            _statusFilter = new ComboBox
            {
                Location = new Point(320, 10),
                Size = new Size(150, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = CxFonts.Text(9),
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                FlatStyle = FlatStyle.Flat
            };
            _statusFilter.Items.AddRange(new string[] { "Todos", "Solucionado", "Não Solucionado" });
            _statusFilter.SelectedIndex = 0;

            _langFilter = new ComboBox
            {
                Location = new Point(480, 10),
                Size = new Size(150, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = CxFonts.Text(9),
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                FlatStyle = FlatStyle.Flat
            };
            _langFilter.Items.AddRange(new string[] { "Todos", "C#", "Angular", "TypeScript", "SQL" });
            _langFilter.SelectedIndex = 0;

            Button btnNewError = new Button
            {
                Text = "+ Cadastrar Erro",
                Location = new Point(910, 10),
                Size = new Size(150, 30),
                BackColor = CxTheme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(9),
                Cursor = Cursors.Hand
            };
            btnNewError.FlatAppearance.BorderSize = 0;
            // btnNewError.Click += (_, _) => AbrirModalNovoErro();

            toolbar.Controls.Add(_searchBox);
            toolbar.Controls.Add(_statusFilter);
            toolbar.Controls.Add(_langFilter);
            toolbar.Controls.Add(btnNewError);

            root.Controls.Add(toolbar);
        }

        private void BuildSplitContent(Panel root)
        {
            _errorListPanel = new FlowLayoutPanel
            {
                Location = new Point(18, 170),
                Size = new Size(350, 600),
                BackColor = CxTheme.Surface,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(10)
            };

            _detailsPanel = new Panel
            {
                Location = new Point(380, 170),
                Size = new Size(718, 600),
                BackColor = CxTheme.Surface,
                Padding = new Padding(20)
            };

            // Exemplo de label para área vazia nos detalhes
            Label emptyState = new Label
            {
                Text = "Selecione um erro para visualizar detalhes ou adicione um novo.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(10)
            };
            _detailsPanel.Controls.Add(emptyState);

            root.Controls.Add(_errorListPanel);
            root.Controls.Add(_detailsPanel);

            // Chame aqui um método para popular a _errorListPanel com os dados do seu banco/JSON
        }
    }
}
