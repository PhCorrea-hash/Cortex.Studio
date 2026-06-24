using Cortex.Studio.Components;
using Cortex.Studio.Configuration.Classes;
using Cortex.Studio.Configuration.Services;
using Cortex.Studio.Global.Classes;
using Cortex.Studio.Global.Utils;
using Cortex.Studio.Navigation;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Pages.Configuration
{
    public class ConfigurationPage : UserControl, ICxPage
    {
        public string PageTitle => "Configurações";
        public string PageDescription => "Ajuste as configurações do Cortex.Studio para personalizar sua experiência de desenvolvimento.";

        private readonly List<CxTabButton> _tabButtons = new List<CxTabButton>();
        private StudioConfiguration _currentConfig;

        public event EventHandler ConfigurationSaved;

        public ConfigurationPage()
        {
            GetConfigs();
            BuildLayout();           
        }

        private void BuildLayout()
        {
            Panel root = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };
            
            Controls.Add(root);

            Panel contentPanel = new Panel
            {
                Location = new Point(0, 130),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Size = new Size(1120, 650), 
                BackColor = Color.Transparent
            };
            root.Controls.Add(contentPanel);

            var configuracaoAbas = ConfigTabs();
            CxDesignUtils.BuildHeader(root, PageTitle, PageDescription, CxPositions.Zero);
            CxDesignUtils.BuildTabs(root, contentPanel, configuracaoAbas, _tabButtons, CxPositions.DfTabsPoint, CxSize.DfTabsContainer);

            BuildFooter();
        }

        private void BuildFooter()
        {
            Panel pnlFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 75,
                BackColor = Color.FromArgb(25, 25, 28)
            };

            Button btnSave = new Button
            {
                Text = "Salvar Configurações", // Texto genérico já que será usado em vários lugares
                Width = 180,
                Height = 40,
                BackColor = Color.FromArgb(90, 50, 200),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            btnSave.FlatAppearance.BorderSize = 0;

            // Truque do WinForms para manter o botão sempre centralizado no eixo Y e encostado na direita
            pnlFooter.Resize += (s, e) =>
            {
                btnSave.Left = pnlFooter.Width - btnSave.Width - 30;
                btnSave.Top = (pnlFooter.Height - btnSave.Height) / 2;
            };

            btnSave.Click += (s, e) =>
            {
                SaveConfig();
                // Dispara o evento avisando o Form (se houver um Form ouvindo)
                ConfigurationSaved?.Invoke(this, EventArgs.Empty);
            };

            pnlFooter.Controls.Add(btnSave);
            this.Controls.Add(pnlFooter);
            pnlFooter.BringToFront(); // Mantém o rodapé acima de tudo
        }

        private List<TabData<Control>> ConfigTabs()
        {
            return new List<TabData<Control>>
            {
                new TabData<Control> { Key = "geral", Title = "Geral",  IsActive = true, ContentFactory = BuildGeralTab },
                new TabData<Control> { Key = "desenv", Title = "Desenvolvimento", IsActive = false, ContentFactory = BuildDesenvolvimentoTab },
                new TabData<Control> { Key = "projs", Title = "Projetos", IsActive = false, ContentFactory = BuildProjetosTab },
                new TabData<Control> { Key = "docs", Title = "Documentos", IsActive = false, ContentFactory = BuildDocsTab },
                new TabData<Control> { Key = "equipe", Title = "Equipe", IsActive = false, ContentFactory = BuildEquipeTab },
                new TabData<Control> { Key = "servers", Title = "Servidores", IsActive = false, ContentFactory = BuildServersTab },
            };
        }

        private void GetConfigs()
        {
            var config = CxConfigurationService.GetConfiguration();
            if (config != null)
            {
                _currentConfig = config;
            }
            else
            {
                _currentConfig = new StudioConfiguration();
            }
        }

        #region Tabs Builders

        private Control BuildGeralTab()
        {
            FlowLayoutPanel formPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true, 
                AutoScroll = true,
                Padding = new Padding(20),
                BackColor = Color.Transparent
            };

            var temaIpt = CxDesignUtils.CreateComboBox("Tema", new List<string> { "Tema 1", "Tema 2", "Tema 3", "Tema 4", "Tema 5" }, _currentConfig.Geral.Tema, selectedTheme =>
            {
                ChangeFieldValue($"{nameof(_currentConfig.Geral)}.{nameof(_currentConfig.Geral.Tema)}", selectedTheme);
            }, width: 400);

            var dbStringIpt = CxDesignUtils.CreateTextBox("String de conexão do banco", _currentConfig.Geral.Databaseurl, str =>
            {
                ChangeFieldValue($"{nameof(_currentConfig.Geral)}.{nameof(_currentConfig.Geral.Databaseurl)}", str);
            }, width: 400);

            formPanel.Controls.Add(temaIpt);
            formPanel.Controls.Add(dbStringIpt);

            return formPanel;
        }

        private Control BuildDesenvolvimentoTab()
        {
            FlowLayoutPanel formPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                Padding = new Padding(20),
                BackColor = Color.Transparent
            };

            var desenvProjsPathIpt = CxDesignUtils.CreatePathInput("Caminho dos Projetos de Desenvolvimento", _currentConfig.Desenvolvimento.DiretorioAplicacoes, selectedPath =>
            {
                ChangeFieldValue($"{nameof(_currentConfig.Desenvolvimento)}.{nameof(_currentConfig.Desenvolvimento.DiretorioAplicacoes)}", selectedPath);
            }, width: 400); 

            formPanel.Controls.Add(desenvProjsPathIpt);

            var listaIpsIpt = CxDesignUtils.CreateListInput(
            "Prefixos de projetos de desenvolvimento",
            _currentConfig.Desenvolvimento.PrefixosDesenvolvimento,
            novaLista => ChangeFieldValue($"{nameof(_currentConfig.Desenvolvimento)}.{nameof(_currentConfig.Desenvolvimento.PrefixosDesenvolvimento)}", novaLista),
            width: 400);

            formPanel.Controls.Add(listaIpsIpt);

            return formPanel;
        }

        private Control BuildProjetosTab()
        {
            FlowLayoutPanel formPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                Padding = new Padding(20),
                BackColor = Color.Transparent
            };

            var loadFromDbIpt = CxDesignUtils.CreateSwitch("Carrega projetos do banco de dados", _currentConfig.Projetos.LoadFromDatabase, selectd =>
            {
                ChangeFieldValue($"{nameof(_currentConfig.Projetos)}.{nameof(_currentConfig.Projetos.LoadFromDatabase)}", selectd);
            }, width: 400);

            formPanel.Controls.Add(loadFromDbIpt);

            var projsPathIpt = CxDesignUtils.CreatePathInput("Caminho dos Projetos", _currentConfig.Projetos.DiretorioProjetosServicos, selectedPath =>
            {
                // Callback do Path Input
                Console.WriteLine($"Caminho selecionado: {selectedPath}");
            }, width: 400);

            formPanel.Controls.Add(projsPathIpt);

            return formPanel;
        }

        private Control BuildDocsTab()
        {
            FlowLayoutPanel formPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                Padding = new Padding(20),
                BackColor = Color.Transparent
            };

            var deftOutpDocsInpt = CxDesignUtils.CreatePathInput("Caminho de Saída dos Documentos", _currentConfig.Documents.DefaultPath, selectedPath =>
            {
                ChangeFieldValue($"{nameof(_currentConfig.Documents)}.{nameof(_currentConfig.Documents.DefaultPath)}", selectedPath);
            }, width: 400);

            formPanel.Controls.Add(deftOutpDocsInpt);
            return formPanel;
        }

        private Control BuildEquipeTab()
        {
            FlowLayoutPanel formPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                Padding = new Padding(20),
                BackColor = Color.Transparent
            };

            var txtDominioIpt = CxDesignUtils.CreateTextBox("Dominio da equipe", _currentConfig.Equipe.DominioEquipe, value =>
            {
                ChangeFieldValue($"{nameof(_currentConfig.Equipe)}.{nameof(_currentConfig.Equipe.DominioEquipe)}", value);
            }, width: 400);
            formPanel.Controls.Add(txtDominioIpt);

            return formPanel;
        }

        private Control BuildServersTab()
        {
            FlowLayoutPanel formPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                Padding = new Padding(20),
                BackColor = Color.Transparent
            };

            var serverFields = new List<CxInputField>
            {
                new CxInputField { PropertyName = "Name", Placeholder = "Nome (Ex: Prod DB)", Location = new Point(10, 15), Width = 180 },
                new CxInputField
                {
                    PropertyName = "Provider",
                    InputType = ECxInputType.ComboBox,
                    Options = new List<string> { "PostgreSQL", "SQL Server", "MySQL", "Oracle", "SQLite" },
                    Location = new Point(200, 15), Width = 150
                },
                new CxInputField { PropertyName = "ConnectionString", Placeholder = "Connection String...", Location = new Point(10, 55), Width = 340 }
            };

            var serversInput = CxDesignUtils.CreateObjectListInput<CxServerConfig>(
                labelText: "Servidores de Banco de Dados Registrados",
                initialList: _currentConfig.Servidores.ListaProvedores,
                fields: serverFields,

                // Formatação visual da tag gerada
                displayFormat: srv => $"{srv.Name} ({srv.Provider})",

                // Callback quando a lista muda
                onListChanged: novaLista => ChangeFieldValue($"{nameof(_currentConfig.Servidores)}.{nameof(_currentConfig.Servidores.ListaProvedores)}", novaLista),

                // Validação de duplicidade
                validationRule: (novoServer, listaAtual) =>
                {
                    if (listaAtual.Any(s => s.Name.Equals(novoServer.Name, StringComparison.OrdinalIgnoreCase)))
                        return "Já existe um servidor com este nome.";
                    return null; // Null significa sucesso
                },
                width: 520
            );

            formPanel.Controls.Add(serversInput);

            return formPanel;
        }

        #endregion

        #region Logic

        public void SaveConfig()
        {
            CxConfigurationService.SaveConfiguration(_currentConfig);
            CxMessage.Show("Configurações salvas com sucesso!", Global.Enums.CxMessageType.Success);
        }

        private void ChangeFieldValue(string fieldName, object value)
        {
            CxObjectUtils.SetPropertyValue(_currentConfig, fieldName, value);
        }

        #endregion
          
    }
}
