using Cortex.Studio.Global.Classes.Log;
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

namespace Cortex.Studio.Forms
{
    public partial class TerminalModal : Form
    {
        private RichTextBox _terminal;
        private Button _btnClose;
        private string _targetOrigin;

        public TerminalModal(string title, string targetOrigin = null)
        {
            _targetOrigin = targetOrigin;

            Text = title;
            Size = new Size(800, 500);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = CxTheme.Background;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            _terminal = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = Color.FromArgb(10, 10, 12), // Bem escuro
                ForeColor = Color.LightGray,
                BorderStyle = BorderStyle.None,
                Font = CxFonts.Mono(10)
            };

            Panel footer = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = CxTheme.Surface };

            _btnClose = new Button
            {
                Text = "Fechar / Ocultar",
                Width = 150,
                Height = 36,
                Location = new Point(620, 12),
                FlatStyle = FlatStyle.Flat,
                BackColor = CxTheme.Primary,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            _btnClose.FlatAppearance.BorderSize = 0;
            _btnClose.Click += (s, e) => Close();

            footer.Controls.Add(_btnClose);
            Controls.Add(_terminal);
            Controls.Add(footer);

            CxLogger.OnLogReceived += OnLogReceived;
        }

        private void OnLogReceived(CxLogEntry log)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => OnLogReceived(log)));
                return;
            }

            // Se o modal foi aberto para acompanhar apenas um processo específico (ex: "Angular Build")
            if (!string.IsNullOrEmpty(_targetOrigin) && log.Origin != _targetOrigin)
                return;

            _terminal.SelectionStart = _terminal.TextLength;
            _terminal.SelectionColor = log.IsError ? Color.Salmon : Color.LightGray;
            _terminal.AppendText(log.ToString() + Environment.NewLine);
            _terminal.ScrollToCaret();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            CxLogger.OnLogReceived -= OnLogReceived;
            base.OnFormClosing(e);
        }
    }
}
