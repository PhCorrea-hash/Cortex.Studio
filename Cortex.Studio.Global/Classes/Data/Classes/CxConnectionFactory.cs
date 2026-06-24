using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Global.Classes.Data.Classes
{
    public class CxConnectionFactory
    {
        // Esta string deve vir das configurações dinâmicas da sua aplicação no futuro.
        // Se usar o PC secundário como servidor, troque o localhost pelo IP local (ex: 192.168.1.100)
        private readonly string _connectionString = "Host=localhost;Port=5432;Database=cortex_studio;Username=postgres;Password=sua_senha_aqui;";

        public IDbConnection CreateConnection()
        {
            var connection = new NpgsqlConnection(_connectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }            
        }
    }
}
