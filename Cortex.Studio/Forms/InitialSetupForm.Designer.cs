using Cortex.Studio.Pages.Configuration;
using Cortex.Studio.Theme;

namespace Cortex.Studio.Forms
{
    partial class InitialSetupForm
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
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.BackColor = System.Drawing.Color.FromArgb(20, 20, 20);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cortex.Studio - Configuração Inicial";
            this.ShowIcon = false;

            // Instancia a Página de Configurações
            var configPage = new ConfigurationPage
            {
                Dock = System.Windows.Forms.DockStyle.Fill
            };

            // Escuta o evento criado na página
            configPage.ConfigurationSaved += (s, e) =>
            {
                // Quando o usuário clicar em "Salvar" dentro do UserControl, este código roda:
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();
            };

            this.Controls.Add(configPage);
        }

        #endregion
    }
}