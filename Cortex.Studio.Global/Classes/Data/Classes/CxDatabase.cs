using Dapper;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Global.Classes.Data.Classes
{
    public static class CxDatabase
    {
        private static string _connectionString = string.Empty;

        public static void Initialize(string connectionString)
        {
            _connectionString = connectionString;
        }

        public static async Task<IDbConnection> CreateOpenConnectionAsync()
        {
            if (string.IsNullOrWhiteSpace(_connectionString))
                throw new System.InvalidOperationException("O banco de dados não foi inicializado.");

            var connection = new NpgsqlConnection(_connectionString);
            try
            {
                await connection.OpenAsync().ConfigureAwait(false);
                return connection;
            }
            catch (Exception ex)
            {
                connection.Dispose();
                throw;
            }
            
        }

        public static async Task<bool> TestConnectionAsync() => (await CreateOpenConnectionAsync()).State == ConnectionState.Open;

    }
}
