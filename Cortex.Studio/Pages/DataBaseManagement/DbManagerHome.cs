using Cortex.Studio.Components;
using Cortex.Studio.Configuration.Services;
using Cortex.Studio.DbManagement.Models;
using Cortex.Studio.DbManagement.Services;
using Cortex.Studio.Forms.DbManagement;
using Cortex.Studio.Global.Classes;
using Cortex.Studio.Global.Enums;
using Cortex.Studio.Global.Utils;
using Cortex.Studio.Navigation;
using Cortex.Studio.Pages.DataBaseManagement;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Pages;

public class DbManagerHome : UserControl, ICxPage
{
    public string PageTitle => "Gerenciar bancos de dados";
    public string PageDescription => "Gerencie seus bancos de dados de forma eficiente. Converta, copie e faça backups.";

    private FlowLayoutPanel _serversPanel = default!;
    private readonly DbManagementService _dbService = new DbManagementService();

    public DbManagerHome()
    {
        BackColor = CxTheme.Background;
        AutoScroll = true;
        BuildLayout();
        LoadDatabasesAsync();
    }

    private void BuildLayout()
    {
        Panel root = new Panel { Dock = DockStyle.Top, Height = 1500, BackColor = Color.Transparent };
        Controls.Add(root);

        CxDesignUtils.BuildHeader(root, PageTitle, PageDescription, CxPositions.Zero);

        var metricas = DbManagementService.GetDatabasesMetrics();
        CxDesignUtils.BuildMetrics(root, metricas, CxPositions.DfMetricsPoint, CxSize.DfMetricsContainer);

        var acoes = new List<ActionData>
            {
                new ActionData { Icon = "＋", Title = "Novo Banco", Description = "Crie um banco de dados em um servidor.", OnClickAction = OpenNewDatabaseModal },
                new ActionData { Icon = "📋", Title = "Copiar", Description = "Duplique um banco de dados inteiro.", OnClickAction = OpenCopyDatabaseModal },
                new ActionData { Icon = "💾", Title = "Backup", Description = "Agende ou faça backup imediato.", OnClickAction = OpenBackupModal },
                new ActionData { Icon = "🔄", Title = "Converter", Description = "Migre de um SGBD para outro.", OnClickAction = OpenConvertModal }
            };

        CxDesignUtils.BuildActions(root, acoes, new Point(0, 260), new Size(1120, 120));

        // Título da Lista
        Label lblList = new Label
        {
            Text = "Bancos de Dados por Servidor",
            Location = new Point(0, 410),
            Size = new Size(500, 30),
            ForeColor = CxTheme.TextPrimary,
            Font = CxFonts.Title(14)
        };
        root.Controls.Add(lblList);

        // Container onde os servidores vão entrar
        _serversPanel = new FlowLayoutPanel
        {
            Location = new Point(0, 450),
            Size = new Size(1120, 1000),
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Color.Transparent
        };
        root.Controls.Add(_serversPanel);
    }

    private async void LoadDatabasesAsync()
    {
        // True força o mock para testarmos o design
        var databases = await _dbService.FetchAllDatabasesAsync(forceMock: true);

        _serversPanel.SuspendLayout();
        _serversPanel.Controls.Clear();

        // Agrupa os bancos pelo nome do servidor
        var groupedByServer = databases.GroupBy(db => db.ServerName);

        foreach (var group in groupedByServer)
        {
            string serverName = group.Key;
            string provider = group.First().Provider;

            // Cria o cabeçalho do Servidor
            Panel serverHeader = new Panel { Width = 1100, Height = 40, Margin = new Padding(0, 20, 0, 10) };
            Label srvTitle = new Label { Text = $"💻 {serverName} ({provider})", AutoSize = true, Font = CxFonts.Title(12), ForeColor = CxTheme.Primary, Location = new Point(5, 5) };
            serverHeader.Controls.Add(srvTitle);
            _serversPanel.Controls.Add(serverHeader);

            // Container para os cartões dos bancos deste servidor
            FlowLayoutPanel dbGrid = new FlowLayoutPanel
            {
                Width = 1100,
                Height = (int)Math.Ceiling(group.Count() / 4.0) * 110, // Calcula a altura baseada na quantidade (4 por linha)
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent
            };

            foreach (var db in group)
            {
                Panel card = CreateDatabaseCard(db);
                dbGrid.Controls.Add(card);
            }

            _serversPanel.Controls.Add(dbGrid);
        }

        _serversPanel.ResumeLayout();
    }

    private Panel CreateDatabaseCard(CxDatabaseInfo db)
    {
        Panel card = new Panel
        {
            Width = 250,
            Height = 90,
            BackColor = CxTheme.Surface,
            Margin = new Padding(0, 0, 15, 15),
            Cursor = Cursors.Hand,
            Padding = new Padding(15)
        };

        Label title = new Label { Text = db.Name, Font = CxFonts.TextBold(10), ForeColor = CxTheme.TextPrimary, Location = new Point(15, 15), AutoSize = true };
        Label status = new Label { Text = db.Status, Font = CxFonts.Text(8.5f), ForeColor = db.Status == "Online" ? CxTheme.Success : CxTheme.Danger, Location = new Point(15, 40), AutoSize = true };
        Label size = new Label { Text = db.Size, Font = CxFonts.Text(8), ForeColor = CxTheme.TextMuted, Location = new Point(15, 60), AutoSize = true };

        card.Controls.Add(title);
        card.Controls.Add(status);
        card.Controls.Add(size);

        // Clicar no card navega para a página de detalhes!
        card.Click += (s, e) => NavigateToDetails(db);
        foreach (Control c in card.Controls) c.Click += (s, e) => NavigateToDetails(db);

        return card;
    }

    private void NavigateToDetails(CxDatabaseInfo db)
    {
        // O MainForm da sua aplicação deve ter um método para injetar a nova página (CxNavigation, etc)
        var detailsPage = new DbManagerDetailsPage(db);

        // Exemplo genérico de navegação. Ajuste para o seu roteador (CxNavigator)
        this.Parent.Controls.Add(detailsPage);
        detailsPage.Dock = DockStyle.Fill;
        detailsPage.BringToFront();
        this.Dispose(); // Libera a Home (ou esconde)
    }

    #region Actions Globais (Modais)

    private void OpenNewDatabaseModal()
    {
        MessageBox.Show("Abre modal CxNewDatabaseModal solicitando:\n- Servidor Destino\n- Nome do Banco\n- Collation/Charset", "Ação", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void OpenCopyDatabaseModal()
    {
        MessageBox.Show("Abre modal CxCopyDatabaseModal solicitando:\n- Banco Origem\n- Servidor Destino\n- Nome do Novo Banco\n- Apenas estrutura ou Dados também?", "Ação", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void OpenBackupModal()
    {
        MessageBox.Show("Abre modal CxBackupModal solicitando:\n- Seleção do Banco\n- Caminho de Saída (.bak / .sql)\n- Tipo (Completo / Diferencial)", "Ação", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void OpenConvertModal()
    {
        MessageBox.Show("Abre modal CxConvertDatabaseModal solicitando:\n- Banco Origem (Ex: MySQL)\n- Servidor Destino (Ex: Postgres)\n- Mapeamento de Tipos de Dados", "Ação", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    #endregion
}
