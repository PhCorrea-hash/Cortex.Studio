using Cortex.Studio.BusinessObjects.Classes;
using Cortex.Studio.Components;
using Cortex.Studio.Global.Classes;
using Cortex.Studio.Global.Classes.Data.Utils;
using Cortex.Studio.Global.Enums;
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

namespace Cortex.Studio.Forms.Biblioteca
{
    public partial class PackageFormModal : Form
    {
        public Package Packag { get; private set; }
        private readonly bool _isEditing;
        private CxSpinner _loadingSpinner = default!;

        public PackageFormModal(Package package = null)
        {
            _isEditing = package != null;
            Packag = package ?? new Package();

            Text = _isEditing ? "Editar Pacote" : "Novo Pacote Global";
            Size = new Size(500, 420);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = CxTheme.Background;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;

            BuildLayout();
        }

        private void BuildLayout()
        {
            _loadingSpinner = new CxSpinner
            {
                Location = new Point(500, 400), // Centralize onde achar melhor
                Size = new Size(50, 50),
                Visible = false // Começa invisível
            };
            Controls.Add(_loadingSpinner);
            _loadingSpinner.BringToFront();
            Panel headerPanel = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = CxTheme.Surface, Padding = new Padding(20) };
            Label lblTitle = new Label { Text = _isEditing ? "📝 Editar Pacote" : "📦 Cadastrar Novo Pacote", Font = CxFonts.Title(14), ForeColor = CxTheme.TextPrimary, Location = new Point(20, 22), AutoSize = true };
            headerPanel.Controls.Add(lblTitle);
            Controls.Add(headerPanel);

            FlowLayoutPanel body = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20), FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Color.Transparent };

            // Inputs usando o Design System
            var iptName = CxDesignUtils.CreateTextBox("Nome do Pacote *", Packag.Name, val => Packag.Name = val, width: 440);
            var iptVersion = CxDesignUtils.CreateTextBox("Versão Inicial", Packag.Version, val => Packag.Version = val, width: 440);
            var iptLink = CxDesignUtils.CreateTextBox("Link do Repositório Git (URL) *", Packag.PackageLink, val => Packag.PackageLink = val, width: 440);

            // Botão de Testar URL integrado
            Button btnTestUrl = new Button
            {
                Text = "🔍 Testar Conexão URL",
                Width = 160,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(8.5f),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 0, 20)
            };
            btnTestUrl.FlatAppearance.BorderSize = 0;
            btnTestUrl.Click += async (s, e) => await TestUrlAsync(btnTestUrl);

            body.Controls.Add(iptName);
            body.Controls.Add(iptVersion);
            body.Controls.Add(iptLink);
            body.Controls.Add(btnTestUrl);
            Controls.Add(body);
            body.BringToFront();

            // Footer
            Panel footer = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = CxTheme.Surface };
            Button btnSave = new Button { Text = "Salvar", Location = new Point(350, 12), Width = 110, Height = 35, FlatStyle = FlatStyle.Flat, BackColor = CxTheme.Primary, ForeColor = Color.White, Font = CxFonts.TextBold(9), Cursor = Cursors.Hand };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, e) => { 

                if (ValidateFields()) 
                {
                    _loadingSpinner.Start();
                    Task.Run(async () =>
                    {                     
                        try
                        {
                            var saveSdacs = new ServerDataAccess<Package>();
                            var package = (await saveSdacs.SaveAsync(Packag));
                            this.Invoke(new Action(() =>
                            {
                                _loadingSpinner.Stop();
                                DialogResult = DialogResult.OK;
                                Close();
                            }));
                        }
                        catch (Exception ex)
                        {
                            this.Invoke(new Action(() =>
                            {
                                _loadingSpinner.Stop();
                                CxMessage.Show($"Erro ao salvar pacote:\n{ex.Message}", CxMessageType.Error);
                            }));
                        }
                    });
                    
                } };
            footer.Controls.Add(btnSave);
            Controls.Add(footer);
        }

        private async Task TestUrlAsync(Button btn)
        {
            if (string.IsNullOrWhiteSpace(Packag.PackageLink))
            {
                CxMessage.Show("Insira uma URL para testar.", CxMessageType.Warning);
                return;
            }

            btn.Enabled = false;
            btn.Text = "Conectando...";

            try
            {
                using (var client = new HttpClient { Timeout = TimeSpan.FromSeconds(8) })
                {
                    // Envia uma requisição HEAD para não baixar o repositório inteiro, apenas testar a existência
                    var request = new HttpRequestMessage(HttpMethod.Head, Packag.PackageLink);
                    var response = await client.SendAsync(request);

                    if (response.IsSuccessStatusCode)
                        CxMessage.Show("Link validado com sucesso! O repositório está online.", CxMessageType.Success);
                    else
                        CxMessage.Show($"A URL retornou um código de erro: {(int)response.StatusCode}", CxMessageType.Warning);
                }
            }
            catch (Exception ex)
            {
                CxMessage.Show($"Falha ao alcançar a URL:\n{ex.Message}", CxMessageType.Error);
            }
            finally
            {
                btn.Enabled = true;
                btn.Text = "🔍 Testar Conexão URL";
            }
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(Packag.Name) || string.IsNullOrWhiteSpace(Packag.PackageLink))
            {
                CxMessage.Show("Nome e Link do repositório são obrigatórios.", CxMessageType.Warning);
                return false;
            }
            return true;
        }
    }
}
