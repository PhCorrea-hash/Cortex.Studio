using Cortex.Studio.DbManagement.Models;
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

namespace Cortex.Studio.Forms.DbManagement
{
    public partial class DbBackupModal : Form
    {
        private readonly CxDatabaseInfo _dbInfo;
        public string SelectedOutputFolder { get; private set; }

        public DbBackupModal(CxDatabaseInfo dbInfo)
        {
            _dbInfo = dbInfo;

            Text = $"Backup de Banco de Dados";
            Size = new Size(500, 320);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = CxTheme.Background;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;

            BuildLayout();
        }

        private void BuildLayout()
        {
            Label lblTitle = new Label { Text = $"Backup: {_dbInfo.Name}", Font = CxFonts.Title(14), ForeColor = CxTheme.TextPrimary, Location = new Point(20, 20), AutoSize = true };
            Label lblDesc = new Label { Text = $"Provedor: {_dbInfo.Provider} | Servidor: {_dbInfo.ServerName}", Font = CxFonts.Text(9), ForeColor = CxTheme.TextSecondary, Location = new Point(22, 50), AutoSize = true };

            // Usando nosso Componente Genérico!
            Panel pnlPath = CxDesignUtils.CreatePathInput("Pasta de destino do backup", @"C:\Backups", path => SelectedOutputFolder = path, width: 440);
            pnlPath.Location = new Point(20, 100);

            Button btnRun = new Button
            {
                Text = "Iniciar Backup",
                Location = new Point(320, 220),
                Width = 140,
                Height = 35,
                FlatStyle = FlatStyle.Flat,
                BackColor = CxTheme.Primary,
                ForeColor = Color.White,
                Font = CxFonts.TextBold(9),
                Cursor = Cursors.Hand
            };
            btnRun.FlatAppearance.BorderSize = 0;
            btnRun.Click += (s, e) =>
            {
                if (string.IsNullOrEmpty(SelectedOutputFolder)) SelectedOutputFolder = @"C:\Backups";
                DialogResult = DialogResult.OK;
                Close();
            };

            Controls.Add(lblTitle);
            Controls.Add(lblDesc);
            Controls.Add(pnlPath);
            Controls.Add(btnRun);
        }
    }
}
