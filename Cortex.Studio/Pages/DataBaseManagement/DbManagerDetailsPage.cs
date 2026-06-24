using Cortex.Studio.Components;
using Cortex.Studio.DbManagement.Models;
using Cortex.Studio.DbManagement.Services;
using Cortex.Studio.Forms;
using Cortex.Studio.Forms.DbManagement;
using Cortex.Studio.Global.Utils;
using Cortex.Studio.Navigation;
using Cortex.Studio.Theme;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Pages.DataBaseManagement
{
    public class DbManagerDetailsPage : UserControl, ICxPage
    {
        public string PageTitle => $"Banco: {_dbInfo.Name}";
        public string PageDescription => $"Provedor: {_dbInfo.Provider} | Servidor: {_dbInfo.ServerName} | Status: {_dbInfo.Status}";

        private readonly CxDatabaseInfo _dbInfo;
        private readonly DbActionService _dbEngine = new DbActionService();

        public DbManagerDetailsPage(CxDatabaseInfo dbInfo)
        {
            _dbInfo = dbInfo;
            BackColor = CxTheme.Background;
            AutoScroll = true;
            BuildLayout();
        }

        private void BuildLayout()
        {
            Panel root = new Panel { Dock = DockStyle.Top, Height = 1000, BackColor = Color.Transparent };
            Controls.Add(root);

            // Botão Voltar
            Button btnBack = new Button { Text = "← Voltar para Lista", Location = new Point(0, 10), FlatStyle = FlatStyle.Flat, ForeColor = CxTheme.TextSecondary, Font = CxFonts.TextBold(9), AutoSize = true, Cursor = Cursors.Hand };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (s, e) =>
            {
                var home = new DbManagerHome();
                this.Parent.Controls.Add(home);
                home.Dock = DockStyle.Fill;
                home.BringToFront();
                this.Dispose();
            };
            root.Controls.Add(btnBack);

            CxDesignUtils.BuildHeader(root, PageTitle, PageDescription, new Point(0, 50));

            // Mock de Métricas Específicas DO BANCO
            var metricas = new System.Collections.Generic.List<Global.Classes.MetricData>
            {
                new Global.Classes.MetricData { Title = "Tabelas", Value = "124", Description = "Tabelas no schema public/dbo" },
                new Global.Classes.MetricData { Title = "Views / Procedures", Value = "32", Description = "Objetos lógicos" },
                new Global.Classes.MetricData { Title = "Espaço Total", Value = _dbInfo.Size, Description = "Alocado no disco" },
                new Global.Classes.MetricData { Title = "Espaço Livre", Value = "15%", Description = "Disponível para crescimento" }
            };
            CxDesignUtils.BuildMetrics(root, metricas, new Point(0, 150), new Size(1120, 138));

            // Ações Específicas DO BANCO (Já vem com a Origem preenchida)
            var acoes = new List<Global.Classes.ActionData>
            {
                new Global.Classes.ActionData { Icon = "📋", Title = "Copiar Banco", Description = "Duplica estrutura/dados.", OnClickAction = ActionCopyDatabase },
                new Global.Classes.ActionData { Icon = "💾", Title = "Fazer Backup", Description = "Gera arquivo de segurança nativo.", OnClickAction = ActionBackupDatabase },
                new Global.Classes.ActionData { Icon = "🔄", Title = "Converter", Description = "Migrar para outro provedor.", OnClickAction = ActionConvertDatabase },
                new Global.Classes.ActionData { Icon = "⚡", Title = "Executar Query", Description = "Abre terminal SQL.", OnClickAction = ActionExecuteQuery }
            };
            CxDesignUtils.BuildActions(root, acoes, new Point(0, 310), new Size(1120, 120));

            // Título para listas de Tabelas (Placeholder)
            Label lblList = new Label { Text = "Inspetor de Objetos (Tabelas e Views)", Location = new Point(0, 460), Size = new Size(500, 30), ForeColor = CxTheme.TextPrimary, Font = CxFonts.Title(14) };
            root.Controls.Add(lblList);

            Panel placeholderGrid = new Panel { Location = new Point(0, 500), Size = new Size(1100, 400), BackColor = CxTheme.Surface, BorderStyle = BorderStyle.FixedSingle };
            Label lblGrid = new Label { Text = "Aqui entrará o DataGridView com as tabelas do banco carregadas via SqlConnection real.", ForeColor = CxTheme.TextMuted, AutoSize = true, Location = new Point(20, 20) };
            placeholderGrid.Controls.Add(lblGrid);
            root.Controls.Add(placeholderGrid);
        }

        #region Actions de Execução

        private async void ActionBackupDatabase()
        {
            // 1. Abre o modal para perguntar a pasta
            using (var modal = new DbBackupModal(_dbInfo))
            {
                if (modal.ShowDialog() == DialogResult.OK)
                {
                    // 2. Abre o Terminal Modal de Feedback
                    using (var terminal = new TerminalModal($"Backup em progresso: {_dbInfo.Name}", "DbEngine"))
                    {
                        terminal.Show();

                        // 3. Roda a Engine Pesada no Background enviando os logs para o Terminal
                        await _dbEngine.RunBackupAsync(_dbInfo, modal.SelectedOutputFolder, log =>
                        {
                            bool isErr = log.Contains("[ERROR]");
                            CxLogger.Log("DbEngine", log, isErr);
                        }, CancellationToken.None);

                        CxMessage.Show("Processo de backup finalizado. Verifique os logs no terminal.", Global.Enums.CxMessageType.Success);
                    }
                }
            }
        }

        private void ActionConvertDatabase()
        {
            MessageBox.Show("Você criaria o CxDbConvertModal aqui, selecionaria o servidor alvo, e chamaria o await _dbEngine.RunConvertAsync() exatamente igual ao Backup!", "Em construção");
        }

        private void ActionCopyDatabase()
        {
            MessageBox.Show("Cópia de banco exige criar o CxDbCopyModal e rodar o await _dbEngine.RunCopyAsync().", "Em construção");
        }

        private void ActionExecuteQuery()
        {
            MessageBox.Show("Abrir uma nova página limpa no estilo SSMS / DBeaver para o usuário digitar os SELECTs.", "Em construção");
        }

        #endregion
    }
}
