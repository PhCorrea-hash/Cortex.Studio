using Cortex.Studio.Components;
using Cortex.Studio.Configuration.Services;
using Cortex.Studio.Forms;
using Cortex.Studio.Global.Classes.Data.Classes;
using Cortex.Studio.Global.Classes.Session;
using Cortex.Studio.Global.Enums;
using Cortex.Studio.Global.Environment;
using Cortex.Studio.Utils;

namespace Cortex.Studio
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Global.Services.AppContext.Notifier = new CxNotifierUtil();

            #region Validar primeiro acesso

            if (!CxConfigurationService.IsConfigured())
            {
                using (var setupForm = new InitialSetupForm())
                {
                    var result = setupForm.ShowDialog();

                    if (result != DialogResult.OK)
                    {
                        return; 
                    }
                    else
                    {                        
                        CxConfigurationService.LoadConfiguration();
                        CxDatabase.Initialize(CxConfigurationService.CurrentConfig.Geral.Databaseurl);
                        Task.Run(async () =>
                        {
                            var resut = await CxDatabase.TestConnectionAsync();
                            if (!resut)
                                CxMessage.Show("Falha ao conectar ao banco de dados.", CxMessageType.Error);
                            else
                                Parameter.DbIsConnected = true;

                        });
                    }
                }
            }
            else
            {
                CxConfigurationService.LoadConfiguration();
                CxDatabase.Initialize(CxConfigurationService.CurrentConfig.Geral.Databaseurl);
                Task.Run(async () =>
                {
                    var resut = await CxDatabase.TestConnectionAsync();
                    if (!resut)
                        CxMessage.Show("Falha ao conectar ao banco de dados.", CxMessageType.Error);
                    else
                        Parameter.DbIsConnected = true;

                });
            }

            #endregion

            Application.Run(new MainForm());
        }
    }
}