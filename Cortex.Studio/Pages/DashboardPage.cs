using Cortex.Studio.Components;
using Cortex.Studio.Navigation;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Pages
{
    public class DashboardPage : UserControl, ICxPage
    {
        public string PageTitle => "Início";

        public string PageDescription => "Continue seus projetos, gere código e organize documentos.";

        public DashboardPage()
        {
            BackColor = CxTheme.Background;
            AutoScroll = true;

            BuildPage();
        }

        private void BuildPage()
        {
            Panel root = new Panel
            {
                Dock = DockStyle.Top,
                Height = 920,
                BackColor = Color.Transparent
            };

            Controls.Add(root);

            CxPageHeader header = new CxPageHeader
            {
                Title = "Olá, Pedro 👋",
                Description = "Continue de onde parou ou escolha uma ferramenta para começar."
            };

            root.Controls.Add(header);

            BuildMetrics(root);
            BuildQuickActions(root);
            BuildRecentProjects(root);
            BuildRecentActivity(root);
        }

        private void BuildMetrics(Panel root)
        {
            FlowLayoutPanel panel = new FlowLayoutPanel
            {
                Location = new Point(0, 104),
                Size = new Size(1120, 140),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            panel.Controls.Add(new CxMetricCard
            {
                Title = "Projetos ativos",
                Value = "4",
                Description = "Workspaces em andamento"
            });

            panel.Controls.Add(new CxMetricCard
            {
                Title = "Tarefas abertas",
                Value = "12",
                Description = "Itens pendentes ou em andamento"
            });

            panel.Controls.Add(new CxMetricCard
            {
                Title = "Documentos",
                Value = "37",
                Description = "Arquivos processados"
            });

            panel.Controls.Add(new CxMetricCard
            {
                Title = "Gerações",
                Value = "128",
                Description = "Códigos gerados no total"
            });

            root.Controls.Add(panel);
        }

        private void BuildQuickActions(Panel root)
        {
            Label title = CreateSectionTitle("Ferramentas rápidas", 270);
            root.Controls.Add(title);

            FlowLayoutPanel panel = new FlowLayoutPanel
            {
                Location = new Point(0, 314),
                Size = new Size(1150, 260),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent
            };

            panel.Controls.Add(CreateAction("⚡", "Gerar Código", "Classes, controllers, services, DTOs e SQL."));
            panel.Controls.Add(CreateAction("📄", "Documentos", "Converter, normalizar, unir ou separar arquivos."));
            panel.Controls.Add(CreateAction("▣", "Novo Projeto", "Crie um workspace para organizar seu trabalho."));
            panel.Controls.Add(CreateAction("▧", "Templates", "Acesse sua biblioteca de modelos e componentes."));
            panel.Controls.Add(CreateAction("☑", "Tarefas", "Organize pendências por projeto e prioridade."));
            panel.Controls.Add(CreateAction(">_", "Terminal", "Acompanhe logs, erros e processos internos."));

            root.Controls.Add(panel);
        }

        private CxActionCard CreateAction(string icon, string title, string description)
        {
            CxActionCard card = new CxActionCard
            {
                Icon = icon,
                Title = title,
                Description = description
            };

            card.ActionClicked += (_, _) =>
            {
                MessageBox.Show(
                    $"Abrir: {title}",
                    "Cortex.Studio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            };

            return card;
        }

        private void BuildRecentProjects(Panel root)
        {
            Label title = CreateSectionTitle("Projetos recentes", 600);
            root.Controls.Add(title);

            CxCard card = new CxCard
            {
                Location = new Point(0, 646),
                Size = new Size(540, 220)
            };

            card.Controls.Add(CreateListItem("Cortex Framework", "Última alteração hoje às 14:32", 0));
            card.Controls.Add(CreateListItem("Sistema de Clínicas", "C# / SQL Server / Desktop", 52));
            card.Controls.Add(CreateListItem("Normalizador de Documentos", "PDF, DOCX, XLSX", 104));

            root.Controls.Add(card);
        }

        private void BuildRecentActivity(Panel root)
        {
            Label title = CreateSectionTitle("Atividades recentes", 600);
            title.Location = new Point(580, 600);
            root.Controls.Add(title);

            CxCard card = new CxCard
            {
                Location = new Point(580, 646),
                Size = new Size(540, 220)
            };

            card.Controls.Add(CreateListItem("Classe Usuario gerada", "Gerador de Código • agora há pouco", 0));
            card.Controls.Add(CreateListItem("Template CRUD editado", "Biblioteca de Templates • ontem", 52));
            card.Controls.Add(CreateListItem("Documento Contrato.pdf normalizado", "Documentos • há 3 dias", 104));

            root.Controls.Add(card);
        }

        private Control CreateListItem(string title, string subtitle, int top)
        {
            Panel item = new Panel
            {
                Location = new Point(0, top),
                Size = new Size(500, 50),
                BackColor = Color.Transparent
            };

            Label titleLabel = new Label
            {
                Text = title,
                Location = new Point(0, 0),
                Size = new Size(480, 24),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.TextBold(9.5f)
            };

            Label subtitleLabel = new Label
            {
                Text = subtitle,
                Location = new Point(0, 24),
                Size = new Size(480, 22),
                ForeColor = CxTheme.TextMuted,
                Font = CxFonts.Text(8.5f)
            };

            item.Controls.Add(titleLabel);
            item.Controls.Add(subtitleLabel);

            return item;
        }

        private Label CreateSectionTitle(string text, int top)
        {
            return new Label
            {
                Text = text,
                Location = new Point(0, top),
                Size = new Size(500, 34),
                ForeColor = CxTheme.TextPrimary,
                Font = CxFonts.Title(14),
                TextAlign = ContentAlignment.MiddleLeft
            };
        }
    }
}
