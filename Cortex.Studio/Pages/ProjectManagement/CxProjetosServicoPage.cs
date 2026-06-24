using Cortex.Studio.Components;
using Cortex.Studio.Global.Enums;
using Cortex.Studio.Navigation;
using Cortex.Studio.ProjectManagement.Models;
using Cortex.Studio.ProjectManagement.Utils;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Pages.ProjectManagement
{
    public class CxProjetosServicoPage : UserControl, ICxPage
    {
        public string PageTitle => "Gerenciamento de Projetos";

        public string PageDescription => "Acompanhe projetos de serviço, tarefas, pendências, prazos e riscos.";

        private readonly List<CxProjetoServico> _projetos = new();

        private FlowLayoutPanel _gridPanel = default!;
        private TextBox _searchBox = default!;
        private ComboBox _statusFilter = default!;
        private ComboBox _typeFilter = default!;
        private Label _resultLabel = default!;

        public event EventHandler<CxProjetoServico>? OpenProjectRequested;

        public CxProjetosServicoPage()
        {
            BackColor = CxTheme.Background;
            AutoScroll = true;

            LoadFakeProjectsForDesign();

            BuildPage();
            RenderGrid();
        }

        private void BuildPage()
        {
            Panel root = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1180,
                BackColor = Color.Transparent
            };

            Controls.Add(root);

            BuildHeader(root);
            BuildMetrics(root);
            BuildActions(root);
            BuildFilters(root);
            BuildGrid(root);
        }

        private void BuildHeader(Panel root)
        {
            Label title = new Label
            {
                Text = "Gerenciamento de Projetos",
                Location = new Point(0, 0),
                Size = new Size(780, 42),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(24),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label subtitle = new Label
            {
                Text = "Visão geral dos projetos de serviço, progresso, pendências, tarefas e pontos sensíveis.",
                Location = new Point(2, 44),
                Size = new Size(900, 28),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(10),
                TextAlign = ContentAlignment.MiddleLeft
            };

            root.Controls.Add(title);
            root.Controls.Add(subtitle);
        }

        private void BuildMetrics(Panel root)
        {
            FlowLayoutPanel metrics = new FlowLayoutPanel
            {
                Location = new Point(0, 98),
                Size = new Size(1120, 138),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            metrics.Controls.Add(new CxMetricCard
            {
                Title = "Projetos ativos",
                Value = _projetos.Count(x => x.Status == ECxProjetoServicoStatus.EmAndamento || x.Status == ECxProjetoServicoStatus.Planejado).ToString(),
                Description = "Projetos em execução ou planejamento"
            });

            metrics.Controls.Add(new CxMetricCard
            {
                Title = "Tarefas abertas",
                Value = _projetos.Sum(x => x.TarefasAbertas).ToString(),
                Description = "Tarefas pendentes em todos os projetos"
            });

            metrics.Controls.Add(new CxMetricCard
            {
                Title = "Pendências",
                Value = _projetos.Sum(x => x.TotalPendenciasAbertas).ToString(),
                Description = "Pendências ainda não resolvidas"
            });

            metrics.Controls.Add(new CxMetricCard
            {
                Title = "Pontos sensíveis",
                Value = _projetos.Sum(x => x.TotalPontosSensiveisAtivos).ToString(),
                Description = "Riscos ou pontos em atenção"
            });

            root.Controls.Add(metrics);
        }

        private void BuildActions(Panel root)
        {
            FlowLayoutPanel actions = new FlowLayoutPanel
            {
                Location = new Point(0, 260),
                Size = new Size(1120, 120),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            actions.Controls.Add(CreateActionCard(
                "＋",
                "Novo Projeto",
                "Crie um projeto de serviço para organizar tarefas, pendências, escopo e entregas.",
                CreateNewProject
            ));

            actions.Controls.Add(CreateActionCard(
                "⚠",
                "Pendências Críticas",
                "Veja projetos com pendências críticas ou bloqueantes.",
                () =>
                {
                    _statusFilter.SelectedItem = "Todos";
                    _searchBox.Text = string.Empty;
                    RenderGridOnlyCritical();
                }
            ));

            actions.Controls.Add(CreateActionCard(
                "◆",
                "Marcos da Semana",
                "Acompanhe entregas e datas importantes próximas.",
                () =>
                {
                    MessageBox.Show("Aqui abriremos uma visão consolidada dos marcos da semana.");
                }
            ));

            actions.Controls.Add(CreateActionCard(
                "📊",
                "Relatório Geral",
                "Exporte ou visualize indicadores gerais dos projetos.",
                () =>
                {
                    MessageBox.Show("Aqui será gerado o relatório geral de projetos.");
                }
            ));

            root.Controls.Add(actions);
        }

        private CxActionCard CreateActionCard(string icon, string title, string description, Action action)
        {
            CxActionCard card = new CxActionCard
            {
                Icon = icon,
                Title = title,
                Description = description,
                Width = 260,
                Height = 100,
                Margin = new Padding(0, 0, 16, 0)
            };

            card.ActionClicked += (_, _) => action();

            return card;
        }

        private void BuildFilters(Panel root)
        {
            Panel filterCard = new Panel
            {
                Location = new Point(0, 404),
                Size = new Size(1120, 92),
                BackColor = CxTheme.Surface,
                Padding = new Padding(18)
            };

            Label title = new Label
            {
                Text = "Projetos",
                Location = new Point(18, 14),
                Size = new Size(220, 28),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(13),
                TextAlign = ContentAlignment.MiddleLeft
            };

            _searchBox = new TextBox
            {
                Location = new Point(18, 48),
                Size = new Size(340, 30),
                PlaceholderText = "Pesquisar por nome, cliente, código ou descrição...",
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = CxFonts.Text(9)
            };

            _statusFilter = new ComboBox
            {
                Location = new Point(378, 48),
                Size = new Size(210, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.Text(9)
            };

            _statusFilter.Items.Add("Todos");

            foreach (string status in Enum.GetNames(typeof(ECxProjetoServicoStatus)))
                _statusFilter.Items.Add(status);

            _statusFilter.SelectedIndex = 0;

            _typeFilter = new ComboBox
            {
                Location = new Point(608, 48),
                Size = new Size(210, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.Text(9)
            };

            _typeFilter.Items.Add("Todos");

            foreach (string type in Enum.GetNames(typeof(ECxProjetoServicoTipo)))
                _typeFilter.Items.Add(type);

            _typeFilter.SelectedIndex = 0;

            Button clearButton = new Button
            {
                Text = "Limpar",
                Location = new Point(838, 48),
                Size = new Size(90, 30),
                BackColor = CxTheme.SurfaceLight,
                ForeColor = CxTheme.TextPrimary,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(8.5f),
                Cursor = Cursors.Hand
            };
            clearButton.FlatAppearance.BorderSize = 0;

            _resultLabel = new Label
            {
                Location = new Point(940, 48),
                Size = new Size(160, 30),
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8.5f),
                TextAlign = ContentAlignment.MiddleRight
            };

            _searchBox.TextChanged += (_, _) => RenderGrid();
            _statusFilter.SelectedIndexChanged += (_, _) => RenderGrid();
            _typeFilter.SelectedIndexChanged += (_, _) => RenderGrid();

            clearButton.Click += (_, _) =>
            {
                _searchBox.Clear();
                _statusFilter.SelectedIndex = 0;
                _typeFilter.SelectedIndex = 0;
                RenderGrid();
            };

            filterCard.Controls.Add(title);
            filterCard.Controls.Add(_searchBox);
            filterCard.Controls.Add(_statusFilter);
            filterCard.Controls.Add(_typeFilter);
            filterCard.Controls.Add(clearButton);
            filterCard.Controls.Add(_resultLabel);

            root.Controls.Add(filterCard);
        }

        private void BuildGrid(Panel root)
        {
            _gridPanel = new FlowLayoutPanel
            {
                Location = new Point(0, 520),
                Size = new Size(1120, 560),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            root.Controls.Add(_gridPanel);
        }

        private void RenderGrid()
        {
            if (_gridPanel == null)
                return;

            IEnumerable<CxProjetoServico> query = _projetos;

            string search = _searchBox?.Text?.Trim() ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    x.Nome.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    x.Apelido.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    x.Codigo.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    x.ClienteNome.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    x.Descricao.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            string selectedStatus = _statusFilter?.SelectedItem?.ToString() ?? "Todos";

            if (selectedStatus != "Todos" &&
                Enum.TryParse(selectedStatus, out ECxProjetoServicoStatus status))
            {
                query = query.Where(x => x.Status == status);
            }

            string selectedType = _typeFilter?.SelectedItem?.ToString() ?? "Todos";

            if (selectedType != "Todos" &&
                Enum.TryParse(selectedType, out ECxProjetoServicoTipo type))
            {
                query = query.Where(x => x.Tipo == type);
            }

            List<CxProjetoServico> result = query
                .OrderByDescending(x => x.Prioridade)
                .ThenByDescending(x => x.AtualizadoEm)
                .ToList();

            RenderGridItems(result);
        }

        private void RenderGridOnlyCritical()
        {
            List<CxProjetoServico> result = _projetos
                .Where(x =>
                    x.Pendencias.Any(p => p.Severidade == ECxSeveridade.Critica || p.Severidade == ECxSeveridade.Bloqueante) ||
                    x.PontosSensiveis.Any(p => p.Severidade == ECxSeveridade.Critica || p.Severidade == ECxSeveridade.Bloqueante))
                .OrderByDescending(x => x.AtualizadoEm)
                .ToList();

            RenderGridItems(result);
        }

        private void RenderGridItems(List<CxProjetoServico> projetos)
        {
            _gridPanel.SuspendLayout();
            _gridPanel.Controls.Clear();

            if (projetos.Count == 0)
            {
                _gridPanel.Controls.Add(CreateEmptyState());
            }
            else
            {
                foreach (CxProjetoServico projeto in projetos)
                {
                    CxProjetoServicoGridCard card = new CxProjetoServicoGridCard
                    {
                        Width = 1090,
                        Projeto = projeto
                    };

                    card.OpenRequested += (_, selectedProject) =>
                    {
                        OpenProjectRequested?.Invoke(this, selectedProject);
                    };

                    _gridPanel.Controls.Add(card);
                }
            }

            _gridPanel.ResumeLayout();

            if (_resultLabel != null)
                _resultLabel.Text = $"{projetos.Count} projeto(s)";
        }

        private Control CreateEmptyState()
        {
            Panel empty = new Panel
            {
                Width = 1090,
                Height = 220,
                BackColor = CxTheme.Surface,
                Padding = new Padding(24)
            };

            Label title = new Label
            {
                Text = "Nenhum projeto encontrado",
                Location = new Point(24, 42),
                Size = new Size(600, 34),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(16)
            };

            Label description = new Label
            {
                Text = "Crie um novo projeto de serviço ou altere os filtros de pesquisa.",
                Location = new Point(24, 78),
                Size = new Size(760, 26),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(9.5f)
            };

            Button newButton = new Button
            {
                Text = "Novo Projeto",
                Location = new Point(24, 124),
                Size = new Size(130, 36),
                BackColor = CxTheme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = CxFonts.TextBold(9),
                Cursor = Cursors.Hand
            };
            newButton.FlatAppearance.BorderSize = 0;

            newButton.Click += (_, _) => CreateNewProject();

            empty.Controls.Add(title);
            empty.Controls.Add(description);
            empty.Controls.Add(newButton);

            return empty;
        }

        private void CreateNewProject()
        {
            CxProjetoServico projeto = CxProjetoServicoFactory.Criar(
                "Novo Projeto de Serviço",
                "Novo",
                $"PRJ-{DateTime.Now:yyyyMMddHHmm}",
                "Projeto criado para organização de tarefas, pendências, escopo e entregas.",
                "Cliente não informado",
                "Pedro"
            );

            projeto.Status = ECxProjetoServicoStatus.Planejado;
            projeto.Prioridade = ECxPrioridade.Media;
            projeto.PercentualConcluido = 0;

            _projetos.Insert(0, projeto);

            RenderGrid();

            OpenProjectRequested?.Invoke(this, projeto);
        }

        private void LoadFakeProjectsForDesign()
        {
            CxProjetoServico p1 = CxProjetoServicoFactory.Criar(
                "Implantação Sistema Clínicas",
                "Clínicas",
                "PRJ-0001",
                "Projeto de implantação do sistema modular para clínicas.",
                "Clínica São Lucas",
                "Pedro"
            );

            p1.Tipo = ECxProjetoServicoTipo.Implantacao;
            p1.Status = ECxProjetoServicoStatus.EmAndamento;
            p1.Prioridade = ECxPrioridade.Alta;
            p1.PercentualConcluido = 62;
            p1.DataInicioPrevista = DateTime.Today.AddDays(-20);
            p1.DataFimPrevista = DateTime.Today.AddDays(25);

            p1.Tarefas.Add(new CxProjetoServicoTarefa
            {
                ProjetoServicoId = p1.Id,
                Titulo = "Finalizar cadastro de pacientes",
                Status = ECxTarefaStatus.EmAndamento,
                Prioridade = ECxPrioridade.Alta,
                Responsavel = "Pedro",
                PercentualConcluido = 70,
                DataInicioPrevista = DateTime.Today.AddDays(-4),
                DataFimPrevista = DateTime.Today.AddDays(3)
            });

            p1.Pendencias.Add(new CxProjetoServicoPendencia
            {
                ProjetoServicoId = p1.Id,
                Titulo = "Validar regra de agenda com cliente",
                Status = ECxPendenciaStatus.AguardandoCliente,
                Prioridade = ECxPrioridade.Alta,
                Severidade = ECxSeveridade.Alta,
                Responsavel = "Pedro",
                PrazoResolucao = DateTime.Today.AddDays(2)
            });

            p1.PontosSensiveis.Add(new CxProjetoServicoPontoSensivel
            {
                ProjetoServicoId = p1.Id,
                Titulo = "Integração com sistema legado",
                Tipo = ECxPontoSensivelTipo.Tecnico,
                Status = ECxPontoSensivelStatus.EmMonitoramento,
                Severidade = ECxSeveridade.Alta,
                PlanoMitigacao = "Validar endpoints antes da homologação."
            });

            CxProjetoServico p2 = CxProjetoServicoFactory.Criar(
                "Cortex.Studio ProjectManagement",
                "ProjectManagement",
                "PRJ-0002",
                "Construção do módulo de gerenciamento de projetos do Cortex.Studio.",
                "Interno",
                "Pedro"
            );

            p2.Tipo = ECxProjetoServicoTipo.Produto;
            p2.Status = ECxProjetoServicoStatus.Planejado;
            p2.Prioridade = ECxPrioridade.Critica;
            p2.PercentualConcluido = 28;

            p2.Tarefas.Add(new CxProjetoServicoTarefa
            {
                ProjetoServicoId = p2.Id,
                Titulo = "Criar dashboard geral de projetos",
                Status = ECxTarefaStatus.EmAndamento,
                Prioridade = ECxPrioridade.Critica,
                Responsavel = "Pedro",
                PercentualConcluido = 45,
                DataFimPrevista = DateTime.Today.AddDays(1)
            });

            CxProjetoServico p3 = CxProjetoServicoFactory.Criar(
                "Normalização de Documentos Financeiros",
                "Docs Financeiro",
                "PRJ-0003",
                "Projeto para organizar, padronizar e processar documentos financeiros.",
                "Cliente Financeiro",
                "Pedro"
            );

            p3.Tipo = ECxProjetoServicoTipo.Documentacao;
            p3.Status = ECxProjetoServicoStatus.AguardandoCliente;
            p3.Prioridade = ECxPrioridade.Media;
            p3.PercentualConcluido = 40;

            _projetos.Add(p1);
            _projetos.Add(p2);
            _projetos.Add(p3);
        }
    }
}
