using Cortex.Studio.Configuration.Services;
using Cortex.Studio.DbManagement.Models;
using Cortex.Studio.Global.Classes;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.DbManagement.Services
{
    public class DbManagementService
    {
        /// <summary>
        /// Tenta buscar os bancos reais, mas cai para o Mock se não houver servidores ou se der erro e o uso de mock estiver forçado.
        /// </summary>
        public async Task<List<CxDatabaseInfo>> FetchAllDatabasesAsync(bool forceMock = false)
        {
            if (forceMock)
                return GetMockDatabases();

            var config = CxConfigurationService.CurrentConfig.Servidores;
            var result = new List<CxDatabaseInfo>();

            if (config.ListaProvedores == null || config.ListaProvedores.Count == 0)
                return GetMockDatabases(); // Fallback automático para o mock se não houver config

            foreach (var server in config.ListaProvedores)
            {
                try
                {
                    // LÓGICA REAL: Roteia dependendo do provedor
                    if (server.Provider == "SQL Server")
                    {
                        using (var conn = new SqlConnection(server.ConnectionString))
                        {
                            await conn.OpenAsync();
                            using (var cmd = new SqlCommand("SELECT name, state_desc FROM sys.databases WHERE database_id > 4", conn))
                            using (var reader = await cmd.ExecuteReaderAsync())
                            {
                                while (await reader.ReadAsync())
                                {
                                    result.Add(new CxDatabaseInfo
                                    {
                                        Name = reader.GetString(0),
                                        Status = reader.GetString(1),
                                        ServerName = server.Name,
                                        Provider = server.Provider,
                                        ConnectionString = server.ConnectionString
                                    });
                                }
                            }
                        }
                    }
                    else if (server.Provider == "PostgreSQL")
                    {
                        // Exemplo genérico para Npgsql (Requer Npgsql no NuGet)
                        // using (var conn = new NpgsqlConnection(server.ConnectionString)) { ... SELECT datname FROM pg_database ... }
                    }
                    // Adicione Oracle, MySQL, etc.
                }
                catch (Exception ex)
                {
                    // Se falhar a conexão real, loga o erro e continua o loop para o próximo servidor
                    Global.Utils.CxLogger.Error("DbManager", $"Falha ao conectar no servidor {server.Name}: {ex.Message}");
                }
            }

            return result;
        }

        private List<CxDatabaseInfo> GetMockDatabases()
        {
            var mocks = new List<CxDatabaseInfo>();
            var providers = new[] { "PostgreSQL", "SQL Server", "Oracle" };
            var random = new Random();

            for (int s = 0; s < providers.Length; s++)
            {
                string serverName = $"Servidor_{providers[s]}_Mock";
                string provider = providers[s];

                for (int d = 1; d <= 15; d++)
                {
                    mocks.Add(new CxDatabaseInfo
                    {
                        Name = $"db_empresa_cliente_{d:000}",
                        ServerName = serverName,
                        Provider = provider,
                        Status = random.Next(10) > 8 ? "Offline" : "Online", // 10% de chance de estar offline
                        Size = $"{random.Next(50, 15000)} MB",
                        ConnectionString = $"Server=mock;Database=db_empresa_cliente_{d:000};User Id=mock;"
                    });
                }
            }

            return mocks;
        }

        public static List<MetricData> GetDatabasesMetrics()
        {
            // Poderia calcular as métricas reais baseado no GetMockDatabases() ou fetch real.
            return new List<MetricData>
                {
                    new MetricData { Title = "Bancos ativos", Value = "45", Description = "Bancos de dados ativos" },
                    new MetricData { Title = "Postgres", Value = "15", Description = "Servidor PostgreSQL" },
                    new MetricData { Title = "Oracle", Value = "15", Description = "Servidor Oracle" },
                    new MetricData { Title = "SQL Server", Value = "15", Description = "Servidor SQL Server" }
                };
        }
    }
}
