using Cortex.Studio.BusinessObjects.Entities;
using Cortex.Studio.Components;
using Cortex.Studio.Global.Classes;
using Cortex.Studio.Global.Classes.Session;
using Cortex.Studio.Global.Enums;
using Cortex.Studio.Navigation;
using Cortex.Studio.ProjectManagement.Models;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Pages.ProjectManagement
{
    public class CxProjetoServicoWorkspacePage : UserControl, ICxPage
    {
        public string PageTitle => _projeto.NomeExibicao;

        public string PageDescription => _projeto.Descricao;

        private readonly CxProjetoServico _projeto;

        private FlowLayoutPanel _tabsPanel = default!;
        private Panel _contentPanel = default!;

        private readonly List<CxTabButton> _tabButtons = new();

        private string _currentTab = "dashboard";

        public CxProjetoServicoWorkspacePage(CxProjetoServico projeto)
        {
            _projeto = projeto;

            BackColor = CxTheme.Background;
            AutoScroll = true;           

            BuildPage();
            RenderCurrentTab();
        }

        private void BuildPage()
        {
            Panel root = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1320,
                BackColor = Color.Transparent
            };

            Controls.Add(root);

            BuildHeader(root);
            BuildMetrics(root);
            BuildQuickActions(root);
            BuildTabs(root);
            BuildContent(root);
        }

        private void BuildHeader(Panel root)
        {
            Label title = new Label
            {
                Text = _projeto.NomeExibicao,
                Location = new Point(0, 0),
                Size = new Size(780, 42),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(24),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label subtitle = new Label
            {
                Text = _projeto.Descricao,
                Location = new Point(2, 44),
                Size = new Size(880, 28),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(10),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            Label statusBadge = CreateBadge(
                _projeto.Status.ToString(),
                0,
                84,
                GetStatusColor(_projeto.Status),
                140
            );

            Label priorityBadge = CreateBadge(
                $"Prioridade: {_projeto.Prioridade}",
                152,
                84,
                GetPriorityColor(_projeto.Prioridade),
                160
            );

            Label clientBadge = CreateBadge(
                string.IsNullOrWhiteSpace(_projeto.ClienteNome) ? "Sem cliente" : _projeto.ClienteNome,
                324,
                84,
                CxTheme.SurfaceLight,
                220
            );

            Label responsibleBadge = CreateBadge(
                string.IsNullOrWhiteSpace(_projeto.ResponsavelPrincipal)
                    ? "Sem responsável"
                    : _projeto.ResponsavelPrincipal,
                556,
                84,
                CxTheme.SurfaceLight,
                220
            );

            root.Controls.Add(title);
            root.Controls.Add(subtitle);
            root.Controls.Add(statusBadge);
            root.Controls.Add(priorityBadge);
            root.Controls.Add(clientBadge);
            root.Controls.Add(responsibleBadge);
        }

        private void BuildMetrics(Panel root)
        {
            FlowLayoutPanel metrics = new FlowLayoutPanel
            {
                Location = new Point(0, 138),
                Size = new Size(1120, 136),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            metrics.Controls.Add(new CxMetricCard
            {
                Title = "Conclusão",
                Value = $"{_projeto.PercentualConcluido:0}%",
                Description = "Progresso geral do projeto"
            });

            metrics.Controls.Add(new CxMetricCard
            {
                Title = "Tarefas abertas",
                Value = _projeto.TarefasAbertas.ToString(),
                Description = $"{_projeto.TotalTarefas} tarefa(s) no total"
            });

            metrics.Controls.Add(new CxMetricCard
            {
                Title = "Pendências",
                Value = _projeto.TotalPendenciasAbertas.ToString(),
                Description = "Pendências ainda não resolvidas"
            });

            metrics.Controls.Add(new CxMetricCard
            {
                Title = "Pontos sensíveis",
                Value = _projeto.TotalPontosSensiveisAtivos.ToString(),
                Description = "Riscos ou pontos em atenção"
            });

            root.Controls.Add(metrics);
        }

        private void BuildQuickActions(Panel root)
        {
            FlowLayoutPanel actions = new FlowLayoutPanel
            {
                Location = new Point(0, 296),
                Size = new Size(1120, 118),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            actions.Controls.Add(CreateActionCard(
                "☑",
                "Nova Tarefa",
                "Criar uma atividade planejada para o projeto."
            ));

            actions.Controls.Add(CreateActionCard(
                "⚠",
                "Nova Pendência",
                "Registrar uma pendência, bloqueio ou solicitação."
            ));

            actions.Controls.Add(CreateActionCard(
                "◆",
                "Novo Marco",
                "Adicionar um marco importante do projeto."
            ));

            actions.Controls.Add(CreateActionCard(
                "📎",
                "Adicionar Anexo",
                "Vincular documento, evidência ou arquivo ao projeto."
            ));

            root.Controls.Add(actions);
        }

        private CxActionCard CreateActionCard(string icon, string title, string description)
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

            card.ActionClicked += (_, _) =>
            {
                MessageBox.Show(
                    $"Ação: {title}",
                    "Cortex.Studio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            return card;
        }

        private void BuildTabs(Panel root)
        {
            _tabsPanel = new FlowLayoutPanel
            {
                Location = new Point(0, 440),
                Size = new Size(1120, 48),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            AddTab("dashboard", "Dashboard", true);
            AddTab("kanban", "Kanban", false);
            AddTab("gantt", "Gantt", false);
            AddTab("agenda", "Agenda", false);
            AddTab("checklist", "Checklist", false);
            AddTab("tarefas", "Tarefas", false);
            AddTab("pendencias", "Pendências", false);
            AddTab("escopo", "Escopo", false);
            AddTab("marcos", "Marcos", false);
            AddTab("riscos", "Pontos Sensíveis", false);
            AddTab("anexos", "Anexos", false);
            AddTab("historico", "Histórico", false);
            AddTab("dev", "Desenvolvimento", false);

            root.Controls.Add(_tabsPanel);
        }

        private void AddTab(string key, string title, bool active)
        {
            CxTabButton button = new CxTabButton
            {
                TabKey = key,
                Text = title,
                Active = active,
                Width = Math.Max(110, title.Length * 10),
                Margin = new Padding(0, 0, 10, 0)
            };

            button.Click += (_, _) =>
            {
                _currentTab = key;
                SetActiveTab(key);
                RenderCurrentTab();
            };

            _tabButtons.Add(button);
            _tabsPanel.Controls.Add(button);
        }

        private void SetActiveTab(string key)
        {
            foreach (CxTabButton button in _tabButtons)
                button.Active = button.TabKey == key;
        }  

        private void RenderCurrentTab()
        {
            _contentPanel.SuspendLayout();
            _contentPanel.Controls.Clear();

            Control content = _currentTab switch
            {
                "dashboard" => BuildDashboardTab(),
                "kanban" => BuildKanbanTab(),
                "gantt" => BuildGanttTab(),
                "agenda" => BuildAgendaTab(),
                "checklist" => BuildChecklistTab(),
                "tarefas" => BuildTasksTab(),
                "pendencias" => BuildPendenciasTab(),
                "escopo" => BuildEscopoTab(),
                "marcos" => BuildMarcosTab(),
                "riscos" => BuildPontosSensiveisTab(),
                "anexos" => BuildAnexosTab(),
                "historico" => BuildHistoricoTab(),
                "dev" => BuildProjetosDesenvolvimentoTab(),
                _ => BuildDashboardTab()
            };

            content.Dock = DockStyle.Fill;

            _contentPanel.Controls.Add(content);
            _contentPanel.ResumeLayout();
        }

        private void BuildContent(Panel root)
        {
            _contentPanel = new Panel
            {
                Location = new Point(0, 510),
                Size = new Size(1120, 760),
                BackColor = Color.Transparent
            };

            root.Controls.Add(_contentPanel);
        }

        private Control BuildDashboardTab()
        {
            Panel panel = CreateTransparentPanel();

            Panel overviewCard = CreateCard("Resumo do Projeto", 530, 240, 0, 0);

            AddInfoLine(overviewCard, "Código", _projeto.Codigo, 60);
            AddInfoLine(overviewCard, "Tipo", _projeto.Tipo.ToString(), 112);
            AddInfoLine(overviewCard, "Cliente", _projeto.ClienteNome, 164);
            AddInfoLine(overviewCard, "Responsável", _projeto.ResponsavelPrincipal, 216);

            Panel datesCard = CreateCard("Prazos", 530, 240, 560, 0);

            AddInfoLine(datesCard, "Início previsto", FormatDate(_projeto.DataInicioPrevista), 60);
            AddInfoLine(datesCard, "Fim previsto", FormatDate(_projeto.DataFimPrevista), 112);
            AddInfoLine(datesCard, "Início real", FormatDate(_projeto.DataInicioReal), 164);
            AddInfoLine(datesCard, "Fim real", FormatDate(_projeto.DataFimReal), 216);

            Panel activityCard = CreateCard("Últimas Atividades", 530, 360, 0, 270);
            RenderHistoryList(activityCard, _projeto.Historicos.Take(6).ToList(), 60);

            Panel sensitiveCard = CreateCard("Pontos em Atenção", 530, 360, 560, 270);
            RenderSensitiveList(sensitiveCard, _projeto.PontosSensiveis.Take(6).ToList(), 60);

            panel.Controls.Add(overviewCard);
            panel.Controls.Add(datesCard);
            panel.Controls.Add(activityCard);
            panel.Controls.Add(sensitiveCard);

            return panel;
        }

        private Control BuildKanbanTab()
        {
            Panel panel = CreateTransparentPanel();

            FlowLayoutPanel kanban = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            kanban.Controls.Add(CreateKanbanColumn("Pendente", ECxTarefaStatus.Pendente));
            kanban.Controls.Add(CreateKanbanColumn("Em andamento", ECxTarefaStatus.EmAndamento));
            kanban.Controls.Add(CreateKanbanColumn("Em revisão", ECxTarefaStatus.EmRevisao));
            kanban.Controls.Add(CreateKanbanColumn("Validação", ECxTarefaStatus.AguardandoValidacao));
            kanban.Controls.Add(CreateKanbanColumn("Concluída", ECxTarefaStatus.Concluida));

            panel.Controls.Add(kanban);

            return panel;
        }

        private Panel CreateKanbanColumn(string title, ECxTarefaStatus status)
        {
            Panel column = new Panel
            {
                Width = 250,
                Height = 720,
                BackColor = CxTheme.Surface,
                Margin = new Padding(0, 0, 14, 0),
                Padding = new Padding(12)
            };

            Label header = new Label
            {
                Text = title,
                Location = new Point(12, 12),
                Size = new Size(226, 30),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(11),
                TextAlign = ContentAlignment.MiddleLeft
            };

            FlowLayoutPanel cards = new FlowLayoutPanel
            {
                Location = new Point(12, 52),
                Size = new Size(226, 640),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            IEnumerable<CxProjetoServicoTarefa> tarefas = _projeto.Tarefas
                .Where(x => x.Status == status)
                .OrderByDescending(x => x.Prioridade)
                .ThenBy(x => x.DataFimPrevista);

            foreach (CxProjetoServicoTarefa tarefa in tarefas)
                cards.Controls.Add(CreateTaskKanbanCard(tarefa));

            column.Controls.Add(header);
            column.Controls.Add(cards);

            return column;
        }

        private Panel CreateTaskKanbanCard(CxProjetoServicoTarefa tarefa)
        {
            Panel card = new Panel
            {
                Width = 206,
                Height = 116,
                BackColor = CxTheme.SurfaceLight,
                Margin = new Padding(0, 0, 0, 10),
                Padding = new Padding(10),
                Cursor = Cursors.Hand
            };

            Label title = new Label
            {
                Text = tarefa.Titulo,
                Location = new Point(10, 8),
                Size = new Size(186, 34),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(8.8f),
                AutoEllipsis = true
            };

            Label meta = new Label
            {
                Text = $"{tarefa.Prioridade} • {FormatDate(tarefa.DataFimPrevista)}",
                Location = new Point(10, 48),
                Size = new Size(186, 22),
                ForeColor = GetPriorityColor(tarefa.Prioridade),
                Font = CxFonts.TextBold(8),
                AutoEllipsis = true
            };

            Label responsible = new Label
            {
                Text = string.IsNullOrWhiteSpace(tarefa.Responsavel)
                    ? "Sem responsável"
                    : tarefa.Responsavel,
                Location = new Point(10, 76),
                Size = new Size(186, 22),
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8),
                AutoEllipsis = true
            };

            card.Controls.Add(title);
            card.Controls.Add(meta);
            card.Controls.Add(responsible);

            return card;
        }

        private Control BuildGanttTab()
        {
            Panel panel = CreateTransparentPanel();

            Panel header = CreateCard("Linha do Tempo / Gantt", 1090, 80, 0, 0);

            Label info = new Label
            {
                Text = "Visualização inicial do cronograma com tarefas, marcos e datas previstas.",
                Location = new Point(18, 48),
                Size = new Size(880, 24),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(9)
            };

            header.Controls.Add(info);

            Panel gantt = CreateCard("Cronograma", 1090, 610, 0, 100);

            RenderGantt(gantt);

            panel.Controls.Add(header);
            panel.Controls.Add(gantt);

            return panel;
        }

        private void RenderGantt(Panel parent)
        {
            DateTime start = ResolveGanttStart();
            DateTime end = ResolveGanttEnd();

            int chartLeft = 260;
            int chartTop = 70;
            int chartWidth = 780;
            int rowHeight = 42;

            Label period = new Label
            {
                Text = $"{start:dd/MM/yyyy} até {end:dd/MM/yyyy}",
                Location = new Point(18, 44),
                Size = new Size(500, 24),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(9)
            };

            parent.Controls.Add(period);

            int row = 0;

            foreach (CxProjetoServicoTarefa tarefa in _projeto.Tarefas.Take(10))
            {
                int top = chartTop + row * rowHeight;

                Label name = new Label
                {
                    Text = tarefa.Titulo,
                    Location = new Point(18, top),
                    Size = new Size(230, 28),
                    ForeColor = CxTheme.TextPrimary,
                    Font = CxFonts.Text(8.5f),
                    AutoEllipsis = true
                };

                Panel line = new Panel
                {
                    Location = new Point(chartLeft, top + 9),
                    Size = new Size(chartWidth, 10),
                    BackColor = CxTheme.SurfaceLight
                };

                DateTime taskStart = tarefa.DataInicioPrevista ?? start;
                DateTime taskEnd = tarefa.DataFimPrevista ?? taskStart.AddDays(3);

                Panel bar = new Panel
                {
                    Location = new Point(
                        chartLeft + CalculateGanttX(start, end, taskStart, chartWidth),
                        top + 4
                    ),
                    Size = new Size(
                        Math.Max(20, CalculateGanttWidth(start, end, taskStart, taskEnd, chartWidth)),
                        20
                    ),
                    BackColor = GetPriorityColor(tarefa.Prioridade)
                };

                parent.Controls.Add(name);
                parent.Controls.Add(line);
                parent.Controls.Add(bar);

                row++;
            }

            foreach (CxProjetoServicoMarco marco in _projeto.Marcos.Take(5))
            {
                int top = chartTop + row * rowHeight;

                Label name = new Label
                {
                    Text = $"◆ {marco.Titulo}",
                    Location = new Point(18, top),
                    Size = new Size(230, 28),
                    ForeColor = CxTheme.TextPrimary,
                    Font = CxFonts.TextBold(8.5f),
                    AutoEllipsis = true
                };

                DateTime date = marco.DataPrevista ?? start;

                Panel marker = new Panel
                {
                    Location = new Point(
                        chartLeft + CalculateGanttX(start, end, date, chartWidth),
                        top + 2
                    ),
                    Size = new Size(18, 24),
                    BackColor = marco.EstaAtrasado ? CxTheme.Danger : CxTheme.Primary
                };

                parent.Controls.Add(name);
                parent.Controls.Add(marker);

                row++;
            }
        }

        private Control BuildAgendaTab()
        {
            Panel panel = CreateTransparentPanel();

            Label title = new Label
            {
                Text = "Agenda da Semana",
                Location = new Point(0, 0),
                Size = new Size(500, 36),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(16)
            };

            FlowLayoutPanel agenda = new FlowLayoutPanel
            {
                Location = new Point(0, 52),
                Size = new Size(1120, 650),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            DateTime today = DateTime.Today;
            DateTime weekStart = today.AddDays(-(int)today.DayOfWeek);

            for (int i = 0; i < 7; i++)
            {
                DateTime day = weekStart.AddDays(i);
                agenda.Controls.Add(CreateAgendaDayColumn(day));
            }

            panel.Controls.Add(title);
            panel.Controls.Add(agenda);

            return panel;
        }

        private Panel CreateAgendaDayColumn(DateTime day)
        {
            Panel column = new Panel
            {
                Width = 150,
                Height = 620,
                BackColor = day.Date == DateTime.Today ? CxTheme.SurfaceHover : CxTheme.Surface,
                Margin = new Padding(0, 0, 10, 0),
                Padding = new Padding(10)
            };

            Label header = new Label
            {
                Text = $"{day:ddd}\n{day:dd/MM}",
                Location = new Point(10, 10),
                Size = new Size(130, 50),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(10),
                TextAlign = ContentAlignment.MiddleCenter
            };

            FlowLayoutPanel items = new FlowLayoutPanel
            {
                Location = new Point(10, 70),
                Size = new Size(130, 520),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            IEnumerable<CxProjetoServicoTarefa> tarefasDoDia = _projeto.Tarefas
                .Where(x => x.DataFimPrevista?.Date == day.Date);

            foreach (CxProjetoServicoTarefa tarefa in tarefasDoDia)
                items.Controls.Add(CreateAgendaItem(tarefa.Titulo, tarefa.Prioridade.ToString()));

            IEnumerable<CxProjetoServicoMarco> marcosDoDia = _projeto.Marcos
                .Where(x => x.DataPrevista?.Date == day.Date);

            foreach (CxProjetoServicoMarco marco in marcosDoDia)
                items.Controls.Add(CreateAgendaItem($"◆ {marco.Titulo}", "Marco"));

            column.Controls.Add(header);
            column.Controls.Add(items);

            return column;
        }

        private Panel CreateAgendaItem(string title, string meta)
        {
            Panel item = new Panel
            {
                Width = 112,
                Height = 70,
                BackColor = CxTheme.SurfaceLight,
                Margin = new Padding(0, 0, 0, 8)
            };

            Label lblTitle = new Label
            {
                Text = title,
                Location = new Point(8, 6),
                Size = new Size(96, 36),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(8),
                AutoEllipsis = true
            };

            Label lblMeta = new Label
            {
                Text = meta,
                Location = new Point(8, 44),
                Size = new Size(96, 18),
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(7.5f),
                AutoEllipsis = true
            };

            item.Controls.Add(lblTitle);
            item.Controls.Add(lblMeta);

            return item;
        }

        private Control BuildChecklistTab()
        {
            Panel panel = CreateTransparentPanel();

            Panel card = CreateCard("Checklist Geral", 1090, 680, 0, 0);

            FlowLayoutPanel list = new FlowLayoutPanel
            {
                Location = new Point(18, 60),
                Size = new Size(1050, 590),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            foreach (CxProjetoServicoTarefa tarefa in _projeto.Tarefas)
            {
                if (tarefa.Checklist.Count == 0)
                    continue;

                Label taskTitle = new Label
                {
                    Text = tarefa.Titulo,
                    Width = 1000,
                    Height = 28,
                    ForeColor = CxTheme.TextPrimary,
                    Font = CxFonts.TextBold(10),
                    Margin = new Padding(0, 0, 0, 6)
                };

                list.Controls.Add(taskTitle);

                foreach (CxProjetoServicoChecklistItem item in tarefa.Checklist.OrderBy(x => x.Ordem))
                {
                    CheckBox check = new CheckBox
                    {
                        Text = item.Texto,
                        Checked = item.Concluido,
                        Width = 1000,
                        Height = 28,
                        ForeColor = CxTheme.TextSecondary,
                        Font = CxFonts.Text(9),
                        BackColor = Color.Transparent,
                        Margin = new Padding(20, 0, 0, 4)
                    };

                    check.CheckedChanged += (_, _) =>
                    {
                        if (check.Checked)
                            item.MarcarConcluido();
                        else
                            item.Desmarcar();
                    };

                    list.Controls.Add(check);
                }
            }

            if (list.Controls.Count == 0)
            {
                list.Controls.Add(CreateEmptyLabel("Nenhum checklist encontrado."));
            }

            card.Controls.Add(list);
            panel.Controls.Add(card);

            return panel;
        }

        private Control BuildTasksTab()
        {
            Panel panel = CreateTransparentPanel();

            Panel card = CreateCard("Tarefas", 1090, 680, 0, 0);

            FlowLayoutPanel list = CreateVerticalList(18, 60, 1050, 590);

            foreach (CxProjetoServicoTarefa tarefa in _projeto.Tarefas.OrderByDescending(x => x.Prioridade))
                list.Controls.Add(CreateTaskListItem(tarefa));

            if (list.Controls.Count == 0)
                list.Controls.Add(CreateEmptyLabel("Nenhuma tarefa cadastrada."));

            card.Controls.Add(list);
            panel.Controls.Add(card);

            return panel;
        }

        private Panel CreateTaskListItem(CxProjetoServicoTarefa tarefa)
        {
            Panel item = CreateListRow(1000, 86);

            Label title = new Label
            {
                Text = tarefa.Titulo,
                Location = new Point(14, 8),
                Size = new Size(620, 24),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(10),
                AutoEllipsis = true
            };

            Label meta = new Label
            {
                Text = $"{tarefa.Status} • {tarefa.Prioridade} • Responsável: {tarefa.Responsavel}",
                Location = new Point(14, 36),
                Size = new Size(760, 22),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(8.5f),
                AutoEllipsis = true
            };

            Label date = new Label
            {
                Text = $"Prazo: {FormatDate(tarefa.DataFimPrevista)}",
                Location = new Point(14, 58),
                Size = new Size(300, 20),
                ForeColor = tarefa.EstaAtrasada ? CxTheme.Danger : CxTheme.TextMuted,
                Font = CxFonts.TextBold(8),
                AutoEllipsis = true
            };

            Label percent = CreateBadge($"{tarefa.PercentualConcluido:0}%", 880, 26, CxTheme.Primary, 70);

            item.Controls.Add(title);
            item.Controls.Add(meta);
            item.Controls.Add(date);
            item.Controls.Add(percent);

            return item;
        }

        private Control BuildPendenciasTab()
        {
            Panel panel = CreateTransparentPanel();

            Panel card = CreateCard("Pendências", 1090, 680, 0, 0);

            FlowLayoutPanel list = CreateVerticalList(18, 60, 1050, 590);

            foreach (CxProjetoServicoPendencia pendencia in _projeto.Pendencias.OrderByDescending(x => x.Severidade))
                list.Controls.Add(CreatePendenciaListItem(pendencia));

            if (list.Controls.Count == 0)
                list.Controls.Add(CreateEmptyLabel("Nenhuma pendência cadastrada."));

            card.Controls.Add(list);
            panel.Controls.Add(card);

            return panel;
        }

        private Panel CreatePendenciaListItem(CxProjetoServicoPendencia pendencia)
        {
            Panel item = CreateListRow(1000, 96);

            Label title = new Label
            {
                Text = pendencia.Titulo,
                Location = new Point(14, 8),
                Size = new Size(680, 24),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(10),
                AutoEllipsis = true
            };

            Label description = new Label
            {
                Text = pendencia.Descricao,
                Location = new Point(14, 34),
                Size = new Size(760, 22),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(8.5f),
                AutoEllipsis = true
            };

            Label meta = new Label
            {
                Text = $"{pendencia.Status} • Severidade: {pendencia.Severidade} • Responsável: {pendencia.Responsavel}",
                Location = new Point(14, 60),
                Size = new Size(760, 22),
                ForeColor = pendencia.EstaAtrasada ? CxTheme.Danger : CxTheme.TextMuted,
                Font = CxFonts.TextBold(8),
                AutoEllipsis = true
            };

            Label badge = CreateBadge(pendencia.Prioridade.ToString(), 840, 30, GetPriorityColor(pendencia.Prioridade), 110);

            item.Controls.Add(title);
            item.Controls.Add(description);
            item.Controls.Add(meta);
            item.Controls.Add(badge);

            return item;
        }

        private Control BuildEscopoTab()
        {
            Panel panel = CreateTransparentPanel();

            Panel card = CreateCard("Escopo", 1090, 680, 0, 0);

            FlowLayoutPanel list = CreateVerticalList(18, 60, 1050, 590);

            foreach (CxProjetoServicoEscopo escopo in _projeto.Escopos)
                list.Controls.Add(CreateEscopoItem(escopo));

            if (list.Controls.Count == 0)
                list.Controls.Add(CreateEmptyLabel("Nenhum item de escopo cadastrado."));

            card.Controls.Add(list);
            panel.Controls.Add(card);

            return panel;
        }

        private Panel CreateEscopoItem(CxProjetoServicoEscopo escopo)
        {
            Panel item = CreateListRow(1000, 86);

            Label title = new Label
            {
                Text = escopo.Titulo,
                Location = new Point(14, 8),
                Size = new Size(650, 24),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(10),
                AutoEllipsis = true
            };

            Label description = new Label
            {
                Text = escopo.Descricao,
                Location = new Point(14, 34),
                Size = new Size(760, 22),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(8.5f),
                AutoEllipsis = true
            };

            Label meta = new Label
            {
                Text = $"{escopo.Status} • Obrigatório: {(escopo.Obrigatorio ? "Sim" : "Não")} • Entregável: {(escopo.Entregavel ? "Sim" : "Não")}",
                Location = new Point(14, 58),
                Size = new Size(760, 22),
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8),
                AutoEllipsis = true
            };

            item.Controls.Add(title);
            item.Controls.Add(description);
            item.Controls.Add(meta);

            return item;
        }

        private Control BuildMarcosTab()
        {
            Panel panel = CreateTransparentPanel();

            Panel card = CreateCard("Marcos", 1090, 680, 0, 0);

            FlowLayoutPanel list = CreateVerticalList(18, 60, 1050, 590);

            foreach (CxProjetoServicoMarco marco in _projeto.Marcos.OrderBy(x => x.DataPrevista))
                list.Controls.Add(CreateMarcoItem(marco));

            if (list.Controls.Count == 0)
                list.Controls.Add(CreateEmptyLabel("Nenhum marco cadastrado."));

            card.Controls.Add(list);
            panel.Controls.Add(card);

            return panel;
        }

        private Panel CreateMarcoItem(CxProjetoServicoMarco marco)
        {
            Panel item = CreateListRow(1000, 86);

            Label title = new Label
            {
                Text = $"◆ {marco.Titulo}",
                Location = new Point(14, 8),
                Size = new Size(650, 24),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(10),
                AutoEllipsis = true
            };

            Label description = new Label
            {
                Text = marco.Descricao,
                Location = new Point(14, 34),
                Size = new Size(760, 22),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(8.5f),
                AutoEllipsis = true
            };

            Label meta = new Label
            {
                Text = $"{marco.Status} • Data prevista: {FormatDate(marco.DataPrevista)}",
                Location = new Point(14, 58),
                Size = new Size(760, 22),
                ForeColor = marco.EstaAtrasado ? CxTheme.Danger : CxTheme.TextMuted,
                Font = CxFonts.TextBold(8),
                AutoEllipsis = true
            };

            item.Controls.Add(title);
            item.Controls.Add(description);
            item.Controls.Add(meta);

            return item;
        }

        private Control BuildPontosSensiveisTab()
        {
            Panel panel = CreateTransparentPanel();

            Panel card = CreateCard("Pontos Sensíveis", 1090, 680, 0, 0);

            FlowLayoutPanel list = CreateVerticalList(18, 60, 1050, 590);

            foreach (CxProjetoServicoPontoSensivel ponto in _projeto.PontosSensiveis.OrderByDescending(x => x.Severidade))
                list.Controls.Add(CreatePontoSensivelItem(ponto));

            if (list.Controls.Count == 0)
                list.Controls.Add(CreateEmptyLabel("Nenhum ponto sensível cadastrado."));

            card.Controls.Add(list);
            panel.Controls.Add(card);

            return panel;
        }

        private Panel CreatePontoSensivelItem(CxProjetoServicoPontoSensivel ponto)
        {
            Panel item = CreateListRow(1000, 104);

            Label title = new Label
            {
                Text = ponto.Titulo,
                Location = new Point(14, 8),
                Size = new Size(650, 24),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(10),
                AutoEllipsis = true
            };

            Label description = new Label
            {
                Text = ponto.Descricao,
                Location = new Point(14, 34),
                Size = new Size(760, 22),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(8.5f),
                AutoEllipsis = true
            };

            Label meta = new Label
            {
                Text = $"{ponto.Tipo} • {ponto.Status} • Severidade: {ponto.Severidade}",
                Location = new Point(14, 60),
                Size = new Size(760, 22),
                ForeColor = GetSeverityColor(ponto.Severidade),
                Font = CxFonts.TextBold(8),
                AutoEllipsis = true
            };

            Label mitigation = new Label
            {
                Text = $"Mitigação: {ponto.PlanoMitigacao}",
                Location = new Point(14, 80),
                Size = new Size(850, 20),
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8),
                AutoEllipsis = true
            };

            item.Controls.Add(title);
            item.Controls.Add(description);
            item.Controls.Add(meta);
            item.Controls.Add(mitigation);

            return item;
        }

        private Control BuildAnexosTab()
        {
            Panel panel = CreateTransparentPanel();

            Panel card = CreateCard("Anexos", 1090, 680, 0, 0);

            FlowLayoutPanel list = CreateVerticalList(18, 60, 1050, 590);

            foreach (CxProjetoServicoAnexo anexo in _projeto.Anexos.OrderByDescending(x => x.CriadoEm))
                list.Controls.Add(CreateAnexoItem(anexo));

            if (list.Controls.Count == 0)
                list.Controls.Add(CreateEmptyLabel("Nenhum anexo vinculado."));

            card.Controls.Add(list);
            panel.Controls.Add(card);

            return panel;
        }

        private Panel CreateAnexoItem(CxProjetoServicoAnexo anexo)
        {
            Panel item = CreateListRow(1000, 76);

            Label icon = new Label
            {
                Text = GetAttachmentIcon(anexo),
                Location = new Point(14, 18),
                Size = new Size(40, 40),
                Font = CxFonts.Icon(20),
                ForeColor = CxTheme.TextPrimary,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label title = new Label
            {
                Text = anexo.NomeArquivo,
                Location = new Point(66, 10),
                Size = new Size(700, 24),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(10),
                AutoEllipsis = true
            };

            Label meta = new Label
            {
                Text = $"{anexo.Tipo} • {FormatBytes(anexo.TamanhoBytes)} • {anexo.CaminhoArquivo}",
                Location = new Point(66, 38),
                Size = new Size(850, 22),
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8.5f),
                AutoEllipsis = true
            };

            item.Controls.Add(icon);
            item.Controls.Add(title);
            item.Controls.Add(meta);

            return item;
        }

        private Control BuildHistoricoTab()
        {
            Panel panel = CreateTransparentPanel();

            Panel card = CreateCard("Histórico", 1090, 680, 0, 0);

            FlowLayoutPanel list = CreateVerticalList(18, 60, 1050, 590);

            foreach (CxProjetoServicoHistorico historico in _projeto.Historicos.OrderByDescending(x => x.CriadoEm))
                list.Controls.Add(CreateHistoricoItem(historico));

            if (list.Controls.Count == 0)
                list.Controls.Add(CreateEmptyLabel("Nenhum histórico registrado."));

            card.Controls.Add(list);
            panel.Controls.Add(card);

            return panel;
        }

        private Panel CreateHistoricoItem(CxProjetoServicoHistorico historico)
        {
            Panel item = CreateListRow(1000, 76);

            Label title = new Label
            {
                Text = historico.Titulo,
                Location = new Point(14, 8),
                Size = new Size(700, 24),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(10),
                AutoEllipsis = true
            };

            Label description = new Label
            {
                Text = historico.Descricao,
                Location = new Point(14, 34),
                Size = new Size(760, 20),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(8.5f),
                AutoEllipsis = true
            };

            Label meta = new Label
            {
                Text = $"{historico.Tipo} • {historico.Origem} • {historico.CriadoEm:dd/MM/yyyy HH:mm}",
                Location = new Point(14, 54),
                Size = new Size(760, 18),
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(7.8f),
                AutoEllipsis = true
            };

            item.Controls.Add(title);
            item.Controls.Add(description);
            item.Controls.Add(meta);

            return item;
        }

        private Control BuildProjetosDesenvolvimentoTab()
        {
            Panel panel = CreateTransparentPanel();

            Panel card = CreateCard("Projetos de Desenvolvimento Vinculados", 1090, 680, 0, 0);

            FlowLayoutPanel list = CreateVerticalList(18, 60, 1050, 590);

            foreach (CxProjectConfig config in _projeto.ProjetosDesenvolvimento)
                list.Controls.Add(CreateDevelopmentProjectItem(config));

            if (list.Controls.Count == 0)
                list.Controls.Add(CreateEmptyLabel("Nenhum projeto de desenvolvimento vinculado."));

            card.Controls.Add(list);
            panel.Controls.Add(card);

            return panel;
        }

        private Panel CreateDevelopmentProjectItem(CxProjectConfig config)
        {
            Panel item = CreateListRow(1000, 90);

            Label title = new Label
            {
                Text = config.ProjectName,
                Location = new Point(14, 8),
                Size = new Size(700, 24),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(10),
                AutoEllipsis = true
            };

            Label description = new Label
            {
                Text = config.ProjectDescription,
                Location = new Point(14, 34),
                Size = new Size(760, 22),
                ForeColor = CxTheme.TextSecondary,
                Font = CxFonts.Text(8.5f),
                AutoEllipsis = true
            };

            Label meta = new Label
            {
                Text = $"{config.Modules.Count} módulo(s) • {config.Packages.Count} pacote(s) • {config.DataBaseConfigs.Count} banco(s)",
                Location = new Point(14, 60),
                Size = new Size(760, 22),
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8),
                AutoEllipsis = true
            };

            item.Controls.Add(title);
            item.Controls.Add(description);
            item.Controls.Add(meta);

            return item;
        }

        private Panel CreateTransparentPanel()
        {
            return new Panel
            {
                BackColor = Color.Transparent
            };
        }

        private Panel CreateCard(string title, int width, int height, int left, int top)
        {
            Panel card = new Panel
            {
                Location = new Point(left, top),
                Size = new Size(width, height),
                BackColor = CxTheme.Surface,
                Padding = new Padding(18)
            };

            Label titleLabel = new Label
            {
                Text = title,
                Location = new Point(18, 16),
                Size = new Size(width - 36, 30),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(13),
                TextAlign = ContentAlignment.MiddleLeft
            };

            card.Controls.Add(titleLabel);

            return card;
        }

        private FlowLayoutPanel CreateVerticalList(int left, int top, int width, int height)
        {
            return new FlowLayoutPanel
            {
                Location = new Point(left, top),
                Size = new Size(width, height),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent
            };
        }

        private Panel CreateListRow(int width, int height)
        {
            return new Panel
            {
                Width = width,
                Height = height,
                BackColor = CxTheme.SurfaceLight,
                Margin = new Padding(0, 0, 0, 10)
            };
        }

        private Label CreateEmptyLabel(string text)
        {
            return new Label
            {
                Text = text,
                Width = 800,
                Height = 36,
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(9),
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private void AddInfoLine(Control parent, string label, string value, int top)
        {
            Label labelControl = new Label
            {
                Text = label,
                Location = new Point(18, top),
                Size = new Size(480, 20),
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8.5f)
            };

            Label valueControl = new Label
            {
                Text = string.IsNullOrWhiteSpace(value) ? "-" : value,
                Location = new Point(18, top + 22),
                Size = new Size(480, 24),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(9.5f),
                AutoEllipsis = true
            };

            parent.Controls.Add(labelControl);
            parent.Controls.Add(valueControl);
        }

        private void RenderHistoryList(Control parent, List<CxProjetoServicoHistorico> historicos, int top)
        {
            if (historicos.Count == 0)
            {
                Label empty = CreateEmptyLabel("Nenhuma atividade recente.");
                empty.Location = new Point(18, top);
                parent.Controls.Add(empty);
                return;
            }

            int currentTop = top;

            foreach (CxProjetoServicoHistorico historico in historicos)
            {
                Label title = new Label
                {
                    Text = historico.Titulo,
                    Location = new Point(18, currentTop),
                    Size = new Size(480, 22),
                    ForeColor = CxTheme.TextPrimary,
                    Font = CxFonts.TextBold(9),
                    AutoEllipsis = true
                };

                Label meta = new Label
                {
                    Text = $"{historico.Tipo} • {historico.CriadoEm:dd/MM/yyyy HH:mm}",
                    Location = new Point(18, currentTop + 22),
                    Size = new Size(480, 20),
                    ForeColor = CxTheme.TextMuted,
                    Font = CxFonts.Text(8),
                    AutoEllipsis = true
                };

                parent.Controls.Add(title);
                parent.Controls.Add(meta);

                currentTop += 50;
            }
        }

        private void RenderSensitiveList(Control parent, List<CxProjetoServicoPontoSensivel> pontos, int top)
        {
            if (pontos.Count == 0)
            {
                Label empty = CreateEmptyLabel("Nenhum ponto sensível ativo.");
                empty.Location = new Point(18, top);
                parent.Controls.Add(empty);
                return;
            }

            int currentTop = top;

            foreach (CxProjetoServicoPontoSensivel ponto in pontos)
            {
                Label title = new Label
                {
                    Text = ponto.Titulo,
                    Location = new Point(18, currentTop),
                    Size = new Size(480, 22),
                    ForeColor = CxTheme.TextPrimary,
                    Font = CxFonts.TextBold(9),
                    AutoEllipsis = true
                };

                Label meta = new Label
                {
                    Text = $"{ponto.Tipo} • {ponto.Status} • {ponto.Severidade}",
                    Location = new Point(18, currentTop + 22),
                    Size = new Size(480, 20),
                    ForeColor = GetSeverityColor(ponto.Severidade),
                    Font = CxFonts.TextBold(8),
                    AutoEllipsis = true
                };

                parent.Controls.Add(title);
                parent.Controls.Add(meta);

                currentTop += 50;
            }
        }

        private Label CreateBadge(string text, int left, int top, Color backColor, int width)
        {
            return new Label
            {
                Text = text,
                Location = new Point(left, top),
                Size = new Size(width, 28),
                BackColor = backColor,
                ForeColor = Color.White,
                Font = CxFonts.TextBold(8.5f),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoEllipsis = true
            };
        }

        private Color GetStatusColor(ECxProjetoServicoStatus status)
        {
            return status switch
            {
                ECxProjetoServicoStatus.EmAndamento => CxTheme.Primary,
                ECxProjetoServicoStatus.Concluido => CxTheme.Success,
                ECxProjetoServicoStatus.Pausado => CxTheme.Warning,
                ECxProjetoServicoStatus.Cancelado => CxTheme.Danger,
                ECxProjetoServicoStatus.AguardandoCliente => CxTheme.Warning,
                ECxProjetoServicoStatus.AguardandoTerceiros => CxTheme.Warning,
                ECxProjetoServicoStatus.EmHomologacao => CxTheme.Blue,
                _ => CxTheme.SurfaceLight
            };
        }

        private Color GetPriorityColor(ECxPrioridade prioridade)
        {
            return prioridade switch
            {
                ECxPrioridade.Baixa => CxTheme.TextMuted,
                ECxPrioridade.Media => CxTheme.Blue,
                ECxPrioridade.Alta => CxTheme.Warning,
                ECxPrioridade.Critica => CxTheme.Danger,
                _ => CxTheme.TextSecondary
            };
        }

        private Color GetSeverityColor(ECxSeveridade severidade)
        {
            return severidade switch
            {
                ECxSeveridade.Baixa => CxTheme.TextMuted,
                ECxSeveridade.Media => CxTheme.Blue,
                ECxSeveridade.Alta => CxTheme.Warning,
                ECxSeveridade.Critica => CxTheme.Danger,
                ECxSeveridade.Bloqueante => CxTheme.Danger,
                _ => CxTheme.TextSecondary
            };
        }

        private string FormatDate(DateTime? date)
        {
            return date.HasValue ? date.Value.ToString("dd/MM/yyyy") : "-";
        }

        private string FormatBytes(long bytes)
        {
            if (bytes <= 0)
                return "0 KB";

            double kb = bytes / 1024d;

            if (kb < 1024)
                return $"{kb:0.##} KB";

            double mb = kb / 1024d;

            return $"{mb:0.##} MB";
        }

        private string GetAttachmentIcon(CxProjetoServicoAnexo anexo)
        {
            return anexo.Tipo switch
            {
                ECxAnexoTipo.Pdf => "📕",
                ECxAnexoTipo.Documento => "📄",
                ECxAnexoTipo.Imagem => "🖼️",
                ECxAnexoTipo.Planilha => "📊",
                ECxAnexoTipo.Codigo => "</>",
                ECxAnexoTipo.Link => "🔗",
                ECxAnexoTipo.Contrato => "📜",
                ECxAnexoTipo.Evidencia => "📎",
                _ => "📎"
            };
        }

        private DateTime ResolveGanttStart()
        {
            List<DateTime> dates = new();

            if (_projeto.DataInicioPrevista.HasValue)
                dates.Add(_projeto.DataInicioPrevista.Value);

            dates.AddRange(_projeto.Tarefas
                .Where(x => x.DataInicioPrevista.HasValue)
                .Select(x => x.DataInicioPrevista!.Value));

            dates.AddRange(_projeto.Marcos
                .Where(x => x.DataPrevista.HasValue)
                .Select(x => x.DataPrevista!.Value));

            return dates.Count == 0 ? DateTime.Today : dates.Min().Date;
        }

        private DateTime ResolveGanttEnd()
        {
            List<DateTime> dates = new();

            if (_projeto.DataFimPrevista.HasValue)
                dates.Add(_projeto.DataFimPrevista.Value);

            dates.AddRange(_projeto.Tarefas
                .Where(x => x.DataFimPrevista.HasValue)
                .Select(x => x.DataFimPrevista!.Value));

            dates.AddRange(_projeto.Marcos
                .Where(x => x.DataPrevista.HasValue)
                .Select(x => x.DataPrevista!.Value));

            return dates.Count == 0 ? DateTime.Today.AddDays(30) : dates.Max().Date.AddDays(1);
        }

        private int CalculateGanttX(DateTime start, DateTime end, DateTime date, int width)
        {
            double totalDays = Math.Max(1, (end - start).TotalDays);
            double currentDays = Math.Max(0, (date.Date - start.Date).TotalDays);

            return Convert.ToInt32((currentDays / totalDays) * width);
        }

        private int CalculateGanttWidth(DateTime start, DateTime end, DateTime itemStart, DateTime itemEnd, int width)
        {
            double totalDays = Math.Max(1, (end - start).TotalDays);
            double itemDays = Math.Max(1, (itemEnd.Date - itemStart.Date).TotalDays + 1);

            return Convert.ToInt32((itemDays / totalDays) * width);
        }
    }
}
