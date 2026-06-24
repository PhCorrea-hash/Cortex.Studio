using Cortex.Studio.Components;
using Cortex.Studio.Global.Classes.Log;
using Cortex.Studio.Global.Utils;
using Cortex.Studio.Navigation;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Pages
{
    public class TerminalPage : UserControl, ICxPage
    {
        public string PageTitle => "Terminal";
        public string PageDescription => "Logs, processos internos e mensagens do sistema.";

        private RichTextBox _terminal;
        private ComboBox _cboFilter;
        private string _currentFilter = "Todos";

        public TerminalPage()
        {
            BackColor = CxTheme.Background;
            BuildLayout();

            // Carrega o histórico que já aconteceu antes da tela abrir
            RefreshLogDisplay();

            // Assina o evento para receber novos logs em tempo real
            CxLogger.OnLogReceived += CxLogger_OnLogReceived;
        }

        private void BuildLayout()
        {
            CxPageHeader header = new CxPageHeader
            {
                Title = "Terminal",
                Description = "Acompanhe os logs da aplicação e processos de compilação.",
                Dock = DockStyle.Top
            };

            // Painel de Filtros (Toolbar)
            Panel filterPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = CxTheme.Surface,
                Padding = new Padding(24, 10, 24, 10)
            };

            Label lblFilter = new Label { Text = "Filtrar por Origem:", ForeColor = CxTheme.TextSecondary, AutoSize = true, Location = new Point(24, 15) };

            _cboFilter = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(140, 12),
                Width = 200
            };
            UpdateFilterOptions();
            _cboFilter.SelectedIndexChanged += (s, e) =>
            {
                _currentFilter = _cboFilter.SelectedItem.ToString();
                RefreshLogDisplay();
            };

            Button btnClear = new Button
            {
                Text = "Limpar Terminal",
                FlatStyle = FlatStyle.Flat,
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                Location = new Point(360, 10),
                Height = 28,
                Cursor = Cursors.Hand
            };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += (s, e) => { CxLogger.Clear(); RefreshLogDisplay(); };

            filterPanel.Controls.Add(lblFilter);
            filterPanel.Controls.Add(_cboFilter);
            filterPanel.Controls.Add(btnClear);

            // O RichTextBox permite coloração diferente por linha
            _terminal = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = Color.FromArgb(15, 15, 18),
                ForeColor = CxTheme.TextPrimary,
                BorderStyle = BorderStyle.None,
                Font = CxFonts.Mono(10),
                Padding = new Padding(10)
            };

            Controls.Add(_terminal);
            Controls.Add(filterPanel);
            Controls.Add(header);
        }

        private void UpdateFilterOptions()
        {
            var origins = CxLogger.GetHistory()
                .Select(x => x.Origin)
                .Where(x => !string.IsNullOrEmpty(x))
                .Distinct()
                .ToList();

            _cboFilter.Items.Clear();
            _cboFilter.Items.Add("Todos");
            foreach (var o in origins) _cboFilter.Items.Add(o);
            _cboFilter.SelectedIndex = 0;
        }

        private void RefreshLogDisplay()
        {
            _terminal.Clear();
            var logs = CxLogger.GetHistory();

            if (_currentFilter != "Todos")
                logs = logs.Where(x => x.Origin == _currentFilter).ToList();

            foreach (var log in logs)
            {
                AppendLogToTerminal(log);
            }
        }

        private void CxLogger_OnLogReceived(CxLogEntry log)
        {
            // CRÍTICO: Processos de terminal rodam em background. 
            // Precisamos do Invoke para atualizar a UI do WinForms.
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => CxLogger_OnLogReceived(log)));
                return;
            }

            // Atualiza os filtros dinamicamente se uma nova origem aparecer
            if (!string.IsNullOrEmpty(log.Origin) && !_cboFilter.Items.Contains(log.Origin))
            {
                _cboFilter.Items.Add(log.Origin);
            }

            if (_currentFilter == "Todos" || _currentFilter == log.Origin)
            {
                AppendLogToTerminal(log);
            }
        }

        private void AppendLogToTerminal(CxLogEntry log)
        {
            _terminal.SelectionStart = _terminal.TextLength;
            _terminal.SelectionLength = 0;

            // Se for erro, pinta de vermelho, se não, cinza claro
            _terminal.SelectionColor = log.IsError ? CxTheme.Danger : Color.LightGray;

            _terminal.AppendText(log.ToString() + Environment.NewLine);

            // Rola para baixo automaticamente
            _terminal.ScrollToCaret();
        }

        // Quando a página fechar, remove o event handler para evitar memory leak
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                CxLogger.OnLogReceived -= CxLogger_OnLogReceived;
            }
            base.Dispose(disposing);
        }
    }
}
