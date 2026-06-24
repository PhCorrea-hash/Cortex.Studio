using Cortex.Studio.BusinessObjects.Classes;
using Cortex.Studio.BusinessObjects.Entities;
using Cortex.Studio.CodeGenerator.Engines;
using Cortex.Studio.Components;
using Cortex.Studio.Configuration.Services;
using Cortex.Studio.Global.Classes;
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

namespace Cortex.Studio.Forms.CodeGeneration
{
    public partial class NewProjectModal : Form
    {
        public CxProjectConfig NewProjectConfig { get; private set; } = new CxProjectConfig();

        public NewProjectModal()
        {
            Text = "Novo Projeto de Desenvolvimento";
            Size = new Size(800, 850);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = CxTheme.Background;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            BuildLayout();
        }

        private void BuildLayout()
        {
            // --- HEADER ---
            Panel headerPanel = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = CxTheme.Surface, Padding = new Padding(24, 20, 24, 20) };
            Label lblTitle = new Label { Text = "✨ Criar Novo Projeto", Font = CxFonts.Title(16), ForeColor = CxTheme.TextPrimary, AutoSize = true, Location = new Point(24, 25) };
            headerPanel.Controls.Add(lblTitle);
            Controls.Add(headerPanel);

            // --- FOOTER ---
            Panel footerPanel = new Panel { Dock = DockStyle.Bottom, Height = 70, BackColor = CxTheme.Surface };

            Button btnCancel = new Button { Text = "Cancelar", Location = new Point(24, 15), Width = 120, Height = 40, FlatStyle = FlatStyle.Flat, ForeColor = CxTheme.TextPrimary, BackColor = CxTheme.SurfaceLight, Font = CxFonts.TextBold(10), Cursor = Cursors.Hand };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Button btnCreate = new Button { Text = "Gerar Projeto", Location = new Point(636, 15), Width = 140, Height = 40, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = CxTheme.Primary, Font = CxFonts.TextBold(10), Cursor = Cursors.Hand };
            btnCreate.FlatAppearance.BorderSize = 0;
            btnCreate.Click += BtnCreate_Click;

            footerPanel.Controls.Add(btnCancel);
            footerPanel.Controls.Add(btnCreate);
            Controls.Add(footerPanel);

            // --- CORPO DO FORMULÁRIO (Usando os super componentes do CxDesignUtils) ---
            FlowLayoutPanel bodyPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(24),
                BackColor = Color.Transparent
            };

            // 1. Dados Básicos
            var iptName = CxDesignUtils.CreateTextBox("Nome do Projeto *", string.Empty, val => NewProjectConfig.ProjectName = val, width: 350);
            var iptPrefix = CxDesignUtils.CreateTextBox("Prefixo do Projeto *", string.Empty, val => NewProjectConfig.ProjectPrefix = val, width: 350);
            var iptAlias = CxDesignUtils.CreateTextBox("Sigla (Alias) *", string.Empty, val => NewProjectConfig.ProjectAlias = val, width: 350);
            var iptDesc = CxDesignUtils.CreateTextArea("Descrição", string.Empty, val => NewProjectConfig.ProjectDescription = val, width: 724, height: 80);

            // Mock de Tipos de Projeto (Ajuste para o seu Enum real)
            var projectTypes = new List<string> { "Fullstack", "Web Application", "API REST", "Console Application", "Mobile App" };
            var iptType = CxDesignUtils.CreateComboBox("Tipo de Projeto", projectTypes, projectTypes[0], val => { }, width: 724);

            // 2. Módulos (Usando o input de Lista de Strings que criamos antes)
            var initialModules = new List<string> { "Core" };
            NewProjectConfig.Modules = initialModules;
            var iptModules = CxDesignUtils.CreateListInput(
                "Módulos do Sistema",
                initialModules,
                list => NewProjectConfig.Modules = list,
                width: 724, height: 160);

            var packages = Package.GetAllAsync().Result.ToList();

            var pcksInput = CxDesignUtils.CreateObjectCheckList<Package>("Pacotes", packages, new List<Package>(), pack => $"{pack.Name} ({pack.Version})", list => NewProjectConfig.Packages = list);

            // 3. Bancos de Dados (Usando o input Genérico de Lista de Objetos)
            var dbFields = new List<CxInputField>
            {
                new CxInputField { PropertyName = "Name", Placeholder = "Nome (Ex: AppDb)", Location = new Point(10, 15), Width = 150 },
                new CxInputField { PropertyName = "TypeDatabase", InputType = ECxInputType.ComboBox, Options = Enum.GetNames(typeof(ETypeDatabase)).ToList(), Location = new Point(170, 15), Width = 150 },
                new CxInputField { PropertyName = "Usage", InputType = ECxInputType.ComboBox, Options = Enum.GetNames(typeof(ETypeDatabaseUsage)).ToList(), Location = new Point(330, 15), Width = 150 },
                new CxInputField { PropertyName = "ConnectionString", Placeholder = "Connection String...", Location = new Point(10, 55), Width = 470 }
            };

            var iptDatabases = CxDesignUtils.CreateObjectListInput<CxProjectDataBaseConfig>(
                "Bancos de Dados Associados",
                new List<CxProjectDataBaseConfig>(),
                dbFields,
                db => $"{db.Name} ({db.TypeDatabase}) - {db.Usage}",
                list => NewProjectConfig.DataBaseConfigs = list,
                validationRule: (novo, lista) => lista.Any(x => x.Name.Equals(novo.Name, StringComparison.OrdinalIgnoreCase)) ? "Nome já existe!" : null,
                width: 724, height: 260
            );

            bodyPanel.Controls.Add(iptName);
            bodyPanel.Controls.Add(iptPrefix);
            bodyPanel.Controls.Add(iptAlias);
            bodyPanel.Controls.Add(iptDesc);
            bodyPanel.Controls.Add(pcksInput);
            bodyPanel.Controls.Add(iptType);
            bodyPanel.Controls.Add(iptModules);
            bodyPanel.Controls.Add(iptDatabases);

            Controls.Add(bodyPanel);
            bodyPanel.BringToFront();
        }

        private async void BtnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NewProjectConfig.ProjectName) || string.IsNullOrWhiteSpace(NewProjectConfig.ProjectAlias))
            {
                CxMessage.Show("O Nome e a Sigla do projeto são obrigatórios.", CxMessageType.Warning);
                return;
            }

            this.Hide();

            using (var terminal = new TerminalModal($"Gerando Ecossistema: {NewProjectConfig.ProjectName}", "Generator"))
            {
                terminal.Show();

                try
                {
                    await Task.Run(() =>
                    {
                        var configsGlobais = CxConfigurationService.CurrentConfig.Desenvolvimento;
                        CxProjectGeneratorEngine.ExecutarGeracaoFisica(NewProjectConfig, configsGlobais.DiretorioAplicacoes, NewProjectConfig.ProjectPrefix);
                    });

                    await Task.Delay(1000); 
                    DialogResult = DialogResult.OK;
                }
                catch (Exception ex)
                {
                    CxLogger.Error("Generator", $"Falha crítica: {ex.Message}");
                    DialogResult = DialogResult.Abort;
                }
            }

            Close();
        }
    }
}
