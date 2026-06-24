using Cortex.Studio.BusinessObjects.Classes;
using Cortex.Studio.BusinessObjects.Entities;
using Cortex.Studio.Components;
using Cortex.Studio.Configuration.Services;
using Cortex.Studio.Forms.CodeGeneration;
using Cortex.Studio.Global.Classes;
using Cortex.Studio.Global.Enums;
using Cortex.Studio.Global.Utils;
using Cortex.Studio.Models;
using Cortex.Studio.Navigation;
using Cortex.Studio.Theme;
using Cortex.Studio.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Pages.CodeGeneration
{
    public class CxProjectSelectionPage : UserControl, ICxPage
    {
        public string PageTitle => "Projetos de Desenvolvimento";
        public string PageDescription => "Selecione um projeto para abrir o workspace de geração de código.";

        private FlowLayoutPanel _cardsContainer = default!;

        // Evento para avisar o MainForm (ou seu Navigator) que um projeto foi escolhido
        public event EventHandler<CxProjectConfig>? ProjectSelectedToOpen;

        public CxProjectSelectionPage()
        {
            BackColor = CxTheme.Background;
            Dock = DockStyle.Fill;

            BuildLayout();
            LoadProjects();
        }

        private void BuildLayout()
        {
            Panel root = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(24)
            };

            CxDesignUtils.BuildHeader(root, PageTitle, PageDescription, new Point(24, 24));

            _cardsContainer = new FlowLayoutPanel
            {
                Location = new Point(24, 110),
                Size = new Size(this.Width - 48, this.Height - 130),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            root.Controls.Add(_cardsContainer);
            Controls.Add(root);
        }

        private void LoadProjects()
        {
            _cardsContainer.Controls.Clear();
            var newProjectCard = CxDesignUtils.CreateActionCard(
                "✨",
                "Novo Projeto",
                "Inicie a configuração de um novo ecossistema Cortex do zero.",
                OpenNewProjectModal);

            // Força a altura e largura para combinar com os cards de projeto (se necessário)
            newProjectCard.Size = new Size(260, 146);
            _cardsContainer.Controls.Add(newProjectCard);

            // 1. Busca o diretório configurado pelo usuário
            string projectPath = CxConfigurationService.CurrentConfig.Desenvolvimento.DiretorioAplicacoes;

            // 2. Valida se o diretório existe
            if (string.IsNullOrWhiteSpace(projectPath) || !Directory.Exists(projectPath))
            {
                ShowEmptyState($"O diretório de projetos configurado não foi encontrado:\n{projectPath}\n\nVá em Configurações > Desenvolvimento para ajustar.");
                return;
            }

            // 3. Lê as pastas dentro do diretório (Simulação da sua lógica real de carregamento)
            var directories = CxProjectUtils.GetProjectsFiltered();            

            if (directories.Count == 0)
            {
                ShowEmptyState("Nenhum projeto encontrado no diretório configurado.");
                return;
            }

            // 4. Cria os cards para cada projeto encontrado
            foreach (var dir in directories)
            {
                DirectoryInfo dirInfo = new DirectoryInfo(dir);

                // Mapeamento simulado: Aqui você leria o arquivo de configuração do projeto real (ex: cortex.json)
                var projectVm = new CxProjectViewModel
                {
                    Name = dirInfo.Name,
                    Description = "Projeto de desenvolvimento carregado do diretório local.",
                    MainTechnology = "C# / Angular",
                    ProjectType = "Web Application",
                    OpenTasks = new Random().Next(0, 15),
                    DocumentsCount = new Random().Next(5, 50),
                    GeneratedFilesCount = new Random().Next(100, 5000),
                    Path = dirInfo.FullName,
                    IsFavorite = false
                };

                CxProjectCard card = new CxProjectCard
                {
                    Project = projectVm,
                    Margin = new Padding(0, 0, 24, 24)
                };

                // Ação ao clicar em "Abrir Projeto"
                card.OpenRequested += (s, vm) =>
                {
                    // Converte o ViewModel visual para a Configuração real que o Workspace espera
                    CxProjectConfig configToOpen = CxProjectUtils.GetProjectConfig(vm.Path);
                    ProjectSelectedToOpen?.Invoke(this, configToOpen);
                };

                // Ação ao clicar em "Configurações"
                card.SettingsRequested += (s, vm) =>
                {
                    CxMessage.Show($"Abrindo configurações do projeto: {vm.Name}", CxMessageType.Info);
                };

                _cardsContainer.Controls.Add(card);
            }
        }

        private void ShowEmptyState(string message)
        {
            Label lblEmpty = new Label
            {
                Text = message,
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(11),
                AutoSize = true,
                Margin = new Padding(20)
            };
            _cardsContainer.Controls.Add(lblEmpty);
        }

        // Método auxiliar para converter o ViewModel da tela para a entidade de domínio do Workspace
        private CxProjectConfig ParseToProjectConfig(CxProjectViewModel vm)
        {
            // Substitua isso pelo seu carregador real de projeto que lê o arquivo físico do projeto
            return new CxProjectConfig
            {
                ProjectName = vm.Name,
                ProjectDescription = vm.Description,
                ProjectBasePath = vm.Path,
                ProjectAlias = vm.Name.ToLower().Replace(" ", "-"),
                Modules = new List<string> { "Core", "Identity", "Sales" },
                Packages = new List<Package>
                {
                    new Package { Name = "Cortex", Version = "1.0.0" }
                }
            };
        }

        private void OpenNewProjectModal()
        {
            using (var modal = new NewProjectModal())
            {
                if (modal.ShowDialog() == DialogResult.OK)
                {
                    CxMessage.Show("Projeto gerado com sucesso!", CxMessageType.Success);

                    // Recarrega a tela para o novo projeto aparecer na lista
                    LoadProjects();

                    DialogResult dialogResult = MessageBox.Show(
                        $"O ecossistema '{modal.NewProjectConfig.ProjectName}' foi criado e está pronto!\n\nDeseja abrir o workspace deste projeto agora mesmo?",
                        "Abrir Workspace",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (dialogResult == DialogResult.Yes)
                    {
                        // Dispara o evento que a página principal (MainForm) está escutando
                        // Isso vai desmontar esta tela e carregar a página de Workspace do projeto!
                        ProjectSelectedToOpen?.Invoke(this, modal.NewProjectConfig);
                    }
                }
            }
        }
    }
}
