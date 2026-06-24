using Cortex.Studio.Layout;
using Cortex.Studio.Navigation;
using Cortex.Studio.Theme;

namespace Cortex.Studio.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Text = "Cortex.Studio";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1366, 820);
            MinimumSize = new Size(1180, 700);
            BackColor = CxTheme.Background;
            Font = CxFonts.Text();
        }

        private void BuildLayout()
        {
            _sidebar = new CxSidebar();

            _topbar = new CxTopbar();

            _contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CxTheme.Background,
                Padding = new Padding(26, 20, 26, 26)
            };

            Controls.Add(_contentPanel);
            Controls.Add(_topbar);
            Controls.Add(_sidebar);

            _navigation = new CxNavigationService(
                _contentPanel,
                (title, description) => _topbar.SetPage(title)
            );

            _sidebar.NavigationRequested += key =>
            {
                _navigation.Navigate(key);
            };
        }

        #endregion
    }
}