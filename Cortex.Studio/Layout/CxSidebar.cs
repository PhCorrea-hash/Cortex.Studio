using Cortex.Studio.Components;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Cortex.Studio.Layout
{
    public class CxSidebar : Panel
    {
        private readonly List<CxSidebarButton> _buttons = new();
        private readonly List<Label> _sectionLabels = new(); // Guardamos as seções para escondê-las ao retrair

        public event Action<string>? NavigationRequested;

        // Elementos visuais que serão alterados na animação
        private Label _logo = default!;
        private Label _subtitle = default!;
        private Label _version = default!;
        private Label _toggleBtn = default!;
        private Panel _menuPanel = default!;

        // Controles de Animação
        private bool _isCollapsed = false;
        private readonly System.Windows.Forms.Timer _animTimer = new System.Windows.Forms.Timer { Interval = 15 };
        private const int EXPANDED_WIDTH = 250;
        private const int COLLAPSED_WIDTH = 65;

        public CxSidebar()
        {
            Dock = DockStyle.Left;
            Width = EXPANDED_WIDTH;
            BackColor = CxTheme.Surface;
            Padding = new Padding(18, 22, 18, 18);

            _animTimer.Tick += AnimTimer_Tick;

            BuildSidebar();
        }

        private void BuildSidebar()
        {
            // 1. Container do Cabeçalho (Logo + Botão de Retrair)
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 62,
                BackColor = Color.Transparent
            };

            _logo = new Label
            {
                Text = "Cortex.Studio",
                Location = new Point(0, 0),
                Size = new Size(160, 34),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(16),
                TextAlign = ContentAlignment.MiddleLeft
            };

            _toggleBtn = new Label
            {
                Text = "☰",
                Font = CxFonts.Title(16),
                ForeColor = CxTheme.TextMuted,
                Size = new Size(30, 30),
                Dock = DockStyle.Right, // <-- A MÁGICA ESTÁ AQUI
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            _toggleBtn.Click += (_, _) => ToggleSidebar();

            _subtitle = new Label
            {
                Location = new Point(0, 34),
                Size = new Size(160, 28),
                Text = "Developer Workspace",
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8.5f),
                TextAlign = ContentAlignment.MiddleLeft
            };

            headerPanel.Controls.Add(_logo);
            headerPanel.Controls.Add(_toggleBtn);
            headerPanel.Controls.Add(_subtitle);

            // 2. Painel com Scroll para o Menu
            _menuPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 10, 0, 0),
                BackColor = Color.Transparent,
                AutoScroll = true // <--- ISSO HABILITA O SCROLL NA BARRA LATERAL
            };

            // Adicionando os Itens
            AddSection(_menuPanel, "Principal");
            AddButton(_menuPanel, "dashboard", "⌂", "Início");
            AddButton(_menuPanel, "projects", "▣", "Projetos");
            AddButton(_menuPanel, "tasks", "☑", "Tarefas");
            AddButton(_menuPanel, "gerencproj", "<>", "Gerenciar Projeto");

            AddSection(_menuPanel, "Ferramentas");
            AddButton(_menuPanel, "code-generator", "⚡", "Gerador de Código");
            AddButton(_menuPanel, "database-manager", "🗄", "Gerenciar Bancos de Dados");
            AddButton(_menuPanel, "documents", "📄", "Documentos");
            AddButton(_menuPanel, "history", "↺", "Histórico");
            AddButton(_menuPanel, "terminal", ">_", "Terminal");

            AddSection(_menuPanel, "Conhecimento");
            AddButton(_menuPanel, "errors", "⚠", "Erros Comuns");
            AddButton(_menuPanel, "mindmap", "⎈", "Mapas Mentais");

            AddSection(_menuPanel, "Biblioteca");
            AddButton(_menuPanel, "packs", "📦", "Pacotes");
            AddButton(_menuPanel, "templates", "▧", "Templates");
            AddButton(_menuPanel, "models", "▱", "Modelos");

            AddSection(_menuPanel, "Integrações");
            AddButton(_menuPanel, "git", "", "Git");

            AddSection(_menuPanel, "Extensoes");
            AddButton(_menuPanel, "extensions", "📦", "Extensoes");

            AddSection(_menuPanel, "Conta");
            AddButton(_menuPanel, "profile", "◉", "Perfil");
            AddButton(_menuPanel, "license", "◆", "Licenças");
            AddButton(_menuPanel, "settings", "⚙", "Configurações");
            AddButton(_menuPanel, "help", "❓", "Ajuda");

            // 3. Rodapé
            _version = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 30,
                Text = "v0.1.0 Alpha",
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8),
                TextAlign = ContentAlignment.BottomLeft
            };

            Controls.Add(_menuPanel);
            Controls.Add(_version);
            Controls.Add(headerPanel);
        }

        private void AddSection(Panel panel, string title)
        {
            Label section = new Label
            {
                Dock = DockStyle.Top,
                Height = 32,
                Text = title.ToUpper(),
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.TextBold(8),
                TextAlign = ContentAlignment.BottomLeft,
                Padding = new Padding(0, 12, 0, 4)
            };

            _sectionLabels.Add(section); // Guarda na lista para poder esconder depois
            panel.Controls.Add(section);
            section.BringToFront();
        }

        private void AddButton(Panel panel, string key, string icon, string text)
        {
            CxSidebarButton button = new CxSidebarButton
            {
                ButtonKey = key,
                Icon = icon,
                TextValue = text
            };

            button.Click += (_, _) =>
            {
                SetActive(key);
                NavigationRequested?.Invoke(key);
            };

            _buttons.Add(button);
            panel.Controls.Add(button);
            button.BringToFront();
        }

        public void SetActive(string key)
        {
            foreach (CxSidebarButton button in _buttons)
                button.Active = button.ButtonKey == key;
        }

        // ==========================================
        // LÓGICA DE RETRAÇÃO E ANIMAÇÃO
        // ==========================================

        private void ToggleSidebar()
        {
            _isCollapsed = !_isCollapsed;

            if (_isCollapsed)
            {
                // Esconde as coisas que não cabem
                _logo.Visible = false;
                _subtitle.Visible = false;
                _version.Visible = false;

                Padding = new Padding(12, 22, 12, 18);

                foreach (var lbl in _sectionLabels)
                    lbl.Visible = false;
            }
            else
            {
                // Mostra tudo de novo
                _logo.Visible = true;
                _subtitle.Visible = true;
                _version.Visible = true;

                Padding = new Padding(18, 22, 18, 18);

                foreach (var lbl in _sectionLabels)
                    lbl.Visible = true;
            }

            // O Timer vai mudar o Width, e o WinForms vai deslizar o _toggleBtn automaticamente!
            _animTimer.Start();
        }

        private void AnimTimer_Tick(object? sender, EventArgs e)
        {
            int targetWidth = _isCollapsed ? COLLAPSED_WIDTH : EXPANDED_WIDTH;
            int step = 30; // Velocidade da animação (maior = mais rápido)

            if (_isCollapsed)
            {
                if (Width - step > targetWidth)
                    Width -= step;
                else
                {
                    Width = targetWidth;
                    _animTimer.Stop();
                }
            }
            else
            {
                if (Width + step < targetWidth)
                    Width += step;
                else
                {
                    Width = targetWidth;
                    _animTimer.Stop();
                }
            }
        }
    }
}