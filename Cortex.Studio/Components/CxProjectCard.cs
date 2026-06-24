using Cortex.Studio.Models;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Components
{
    public class CxProjectCard : CxCard
    {
        private readonly Label _titleLabel;
        private readonly Label _descriptionLabel;
        private readonly Label _technologyLabel;
        private readonly Label _statsLabel;
        private readonly Label _pathLabel;

        private readonly Button _openButton;
        private readonly Button _settingsButton;

        private CxProjectViewModel? _project;

        public event EventHandler<CxProjectViewModel>? OpenRequested;

        public event EventHandler<CxProjectViewModel>? SettingsRequested;

        public CxProjectViewModel? Project
        {
            get => _project;
            set
            {
                _project = value;
                BindProject();
            }
        }

        public CxProjectCard()
        {
            Width = 520;
            Height = 210;
            Padding = new Padding(18);
            Cursor = Cursors.Hand;

            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = Color.Transparent
            };

            _titleLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 28,
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(12),
                TextAlign = ContentAlignment.MiddleLeft
            };

            _descriptionLabel = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(9),
                TextAlign = ContentAlignment.TopLeft
            };

            headerPanel.Controls.Add(_descriptionLabel);
            headerPanel.Controls.Add(_titleLabel);

            Panel infoPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 78,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 12, 0, 0)
            };

            _technologyLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 24,
                ForeColor = CxTheme.PrimaryHover,
                Font = CxFonts.TextBold(9),
                TextAlign = ContentAlignment.MiddleLeft
            };

            _statsLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 24,
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(8.5f),
                TextAlign = ContentAlignment.MiddleLeft
            };

            _pathLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 24,
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8),
                TextAlign = ContentAlignment.MiddleLeft
            };

            infoPanel.Controls.Add(_pathLabel);
            infoPanel.Controls.Add(_statsLabel);
            infoPanel.Controls.Add(_technologyLabel);

            Panel footerPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 14, 0, 0)
            };

            _openButton = new Button
            {
                Text = "Abrir Projeto",
                Width = 130,
                Height = 34,
                Location = new Point(0, 8),
                BackColor = CxTheme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(9),
                Cursor = Cursors.Hand
            };
            _openButton.FlatAppearance.BorderSize = 0;

            _settingsButton = new Button
            {
                Text = "Configurações",
                Width = 130,
                Height = 34,
                Location = new Point(142, 8),
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(9),
                Cursor = Cursors.Hand
            };
            _settingsButton.FlatAppearance.BorderSize = 0;

            _openButton.Click += (_, _) =>
            {
                if (_project != null)
                    OpenRequested?.Invoke(this, _project);
            };

            _settingsButton.Click += (_, _) =>
            {
                if (_project != null)
                    SettingsRequested?.Invoke(this, _project);
            };

            footerPanel.Controls.Add(_openButton);
            footerPanel.Controls.Add(_settingsButton);

            Controls.Add(footerPanel);
            Controls.Add(infoPanel);
            Controls.Add(headerPanel);

            MouseEnter += (_, _) => BackColor = CxTheme.SurfaceHover;
            MouseLeave += (_, _) => BackColor = CxTheme.Surface;
        }

        private void BindProject()
        {
            if (_project == null)
                return;

            string favoritePrefix = _project.IsFavorite ? "★ " : string.Empty;

            _titleLabel.Text = $"{favoritePrefix}{_project.Name}";
            _descriptionLabel.Text = _project.Description;

            _technologyLabel.Text = $"{_project.MainTechnology} • {_project.ProjectType}";
            _statsLabel.Text =
                $"{_project.OpenTasks} tarefas abertas • " +
                $"{_project.DocumentsCount} documentos • " +
                $"{_project.GeneratedFilesCount} arquivos gerados";

            _pathLabel.Text = _project.Path;
        }
    }
}
