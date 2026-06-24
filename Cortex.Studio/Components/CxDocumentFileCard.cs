using Cortex.Studio.Documents.Models;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Components
{
    public class CxDocumentFileCard : Panel
    {
        private readonly CheckBox _checkBox;
        private readonly Label _iconLabel;
        private readonly Label _nameLabel;
        private readonly Label _metaLabel;

        private CxDocumentFile? _file;

        public CxDocumentFile? File
        {
            get => _file;
            set
            {
                _file = value;
                BindFile();
            }
        }

        public CxDocumentFileCard()
        {
            Height = 68;
            Dock = DockStyle.Top;
            BackColor = CxTheme.Surface;
            Padding = new Padding(12);
            Margin = new Padding(0, 0, 0, 8);

            _checkBox = new CheckBox
            {
                Dock = DockStyle.Left,
                Width = 32,
                BackColor = Color.Transparent,
                Checked = true
            };

            _iconLabel = new Label
            {
                Dock = DockStyle.Left,
                Width = 44,
                Text = "📄",
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Icon(18)
            };

            Panel textPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(8, 0, 0, 0)
            };

            _nameLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 28,
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(9.5f),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            _metaLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 22,
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8.5f),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            textPanel.Controls.Add(_metaLabel);
            textPanel.Controls.Add(_nameLabel);

            Controls.Add(textPanel);
            Controls.Add(_iconLabel);
            Controls.Add(_checkBox);

            _checkBox.CheckedChanged += (_, _) =>
            {
                if (_file != null)
                    _file.IsSelected = _checkBox.Checked;
            };
        }

        private void BindFile()
        {
            if (_file == null)
                return;

            _checkBox.Checked = _file.IsSelected;
            _iconLabel.Text = GetIcon(_file);
            _nameLabel.Text = _file.CurrentFileName;
            _metaLabel.Text = $"{_file.FileType} • {FormatSize(_file.SizeInBytes)} • {_file.OriginalPath}";
        }

        private string GetIcon(CxDocumentFile file)
        {
            return file.FileType.ToString() switch
            {
                "Pdf" => "📕",
                "Word" => "📘",
                "Excel" => "📗",
                "PowerPoint" => "📙",
                "Image" => "🖼️",
                "Text" => "📄",
                "Csv" => "📊",
                "Json" => "{ }",
                "Xml" => "</>",
                _ => "📄"
            };
        }

        private string FormatSize(long bytes)
        {
            if (bytes <= 0)
                return "0 KB";

            double kb = bytes / 1024d;

            if (kb < 1024)
                return $"{kb:0.##} KB";

            double mb = kb / 1024d;

            return $"{mb:0.##} MB";
        }
    }
}
