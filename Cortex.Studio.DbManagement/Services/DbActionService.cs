using Cortex.Studio.DbManagement.Models;
using Cortex.Studio.Global.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.DbManagement.Services
{
    public class DbActionService
    {
        public async Task RunBackupAsync(CxDatabaseInfo dbInfo, string outputFolder, Action<string> onLog, CancellationToken token)
        {
            await Task.Run(() =>
            {
                if (!Directory.Exists(outputFolder)) Directory.CreateDirectory(outputFolder);

                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

                // Exemplo: C:\Backups\meubanco_20260605_143000
                string baseFilePath = Path.Combine(outputFolder, $"{dbInfo.Name}_{timestamp}");

                onLog?.Invoke($"[BACKUP] Preparando rotina de backup para o provedor: {dbInfo.Provider}");

                // Extração amigável da string de conexão (Isso deve ser adaptado à forma que você salva as conn strings)
                // Exemplo simplificado para pegar usuário e senha se existirem
                string user = ExtractFromConnString(dbInfo.ConnectionString, "User Id") ?? "root";
                string pass = ExtractFromConnString(dbInfo.ConnectionString, "Password") ?? "admin";
                string host = ExtractFromConnString(dbInfo.ConnectionString, "Server") ?? "localhost";

                try
                {
                    switch (dbInfo.Provider.ToLower())
                    {
                        case "postgresql":
                            string pgFile = $"{baseFilePath}.backup";
                            string pgArgs = $"-U {user} -h {host} -d {dbInfo.Name} -F c -f \"{pgFile}\"";
                            onLog?.Invoke($"[POSTGRES] Executando pg_dump...");
                            // Variável de ambiente temporária para a senha (padrão do postgres para não pedir no console)
                            Environment.SetEnvironmentVariable("PGPASSWORD", pass);
                            CxTerminal.RunCommand("DbEngine", "pg_dump", pgArgs, outputFolder);
                            Environment.SetEnvironmentVariable("PGPASSWORD", null);
                            break;

                        case "sql server":
                            string sqlFile = $"{baseFilePath}.bak";
                            // Usamos o sqlcmd nativo do Windows/SQL Server
                            string sqlQuery = $"BACKUP DATABASE [{dbInfo.Name}] TO DISK='{sqlFile}' WITH FORMAT, MEDIANAME='CortexBackup', NAME='Full Backup'";
                            string sqlArgs = $"-S {host} -U {user} -P {pass} -Q \"{sqlQuery}\"";
                            onLog?.Invoke($"[SQLSERVER] Executando sqlcmd...");
                            CxTerminal.RunCommand("DbEngine", "sqlcmd", sqlArgs, outputFolder);
                            break;

                        case "mysql":
                            string myFile = $"{baseFilePath}.sql";
                            string myArgs = $"-u {user} -h {host} -p{pass} {dbInfo.Name} > \"{myFile}\"";
                            onLog?.Invoke($"[MYSQL] Executando mysqldump...");
                            CxTerminal.RunCommand("DbEngine", "cmd.exe", $"/c mysqldump {myArgs}", outputFolder);
                            break;

                        case "oracle":
                            string orclFile = $"{dbInfo.Name}_{timestamp}.dmp";
                            // Oracle Data Pump export
                            string orclArgs = $"{user}/{pass}@{host} schemas={dbInfo.Name} directory=DATA_PUMP_DIR dumpfile={orclFile} logfile={orclFile}.log";
                            onLog?.Invoke($"[ORACLE] Executando expdp (Data Pump)...");
                            CxTerminal.RunCommand("DbEngine", "expdp", orclArgs, outputFolder);
                            break;

                        default:
                            throw new NotSupportedException($"Provedor {dbInfo.Provider} não suportado para backup automático.");
                    }

                    onLog?.Invoke($"[BACKUP] Operação finalizada com sucesso. Salvo em: {outputFolder}");
                }
                catch (Exception ex)
                {
                    onLog?.Invoke($"[ERROR] Falha crítica no backup: {ex.Message}");
                }

            }, token);
        }

        public async Task RunQueryAsync(CxDatabaseInfo dbInfo, string query, Action<string> onLog)
        {
            // O ideal para consultas é usar ADO.NET (SqlConnection, NpgsqlConnection) em vez do CxTerminal
            // Assim você pode retornar o DataTable para o usuário.
            onLog?.Invoke($"[QUERY] Executando consulta no {dbInfo.Provider}...");
            await Task.Delay(1000); // Mock
            onLog?.Invoke($"[QUERY] Linhas afetadas: 15");
        }

        // Métodos vazios para você preencher com a mesma arquitetura de CLI acima depois
        public async Task RunCopyAsync() { }
        public async Task RunConvertAsync() { }

        // Helper genérico para ler ConnectionStrings
        private string ExtractFromConnString(string connString, string key)
        {
            if (string.IsNullOrEmpty(connString)) return null;
            var parts = connString.Split(';');
            foreach (var part in parts)
            {
                var kvp = part.Split('=');
                if (kvp.Length == 2 && kvp[0].Trim().Equals(key, StringComparison.OrdinalIgnoreCase))
                    return kvp[1].Trim();
            }
            return null;
        }
    }
}
