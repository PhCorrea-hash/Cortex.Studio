using Cortex.Studio.Global.Classes.Data.Classes;
using Cortex.Studio.Global.Utils;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Global.Classes.Data.Utils
{
    public class ServerDataAccess<T> where T : class
    {
        static ServerDataAccess()
        {
            CxDbUtils.RegisterDapperMap<T>();
        }

        private readonly string _tableName;
        private readonly ObjectDataQuery _baseQuery;

        public ServerDataAccess(ObjectDataQuery baseQuery = null)
        {
            _tableName = CxDbUtils.GetTableName<T>();
            _baseQuery = baseQuery ?? new ObjectDataQuery();
        }

        /// <summary>
        /// Verifica se algum registro existe com base na ObjectDataQuery atual.
        /// </summary>
        public async Task<bool> ExistsAsync()
        {
            string sql = BuildSql("SELECT 1", limit: 1);
            using var conn = await CxDatabase.CreateOpenConnectionAsync();
            var result = await conn.ExecuteScalarAsync<int?>(sql);
            return result.HasValue;
        }

        /// <summary>
        /// Retorna a primeira instância completa da classe T.
        /// </summary>
        public async Task<T> RetrieveFirstAsync()
        {
            string sql = BuildSql($"SELECT *", limit: 1);
            using var conn = await CxDatabase.CreateOpenConnectionAsync();
            return await conn.QueryFirstOrDefaultAsync<T>(sql);
        }

        /// <summary>
        /// Retorna uma lista de instâncias completas da classe T.
        /// </summary>
        public async Task<List<T>> RetrieveListAsync()
        {
            string sql = BuildSql($"SELECT *");
            using var conn = await CxDatabase.CreateOpenConnectionAsync();
            var result = await conn.QueryAsync<T>(sql);
            var markMethod = typeof(T).GetMethod("MarkLoadedFromDatabase");

            if (markMethod != null)
            {
                foreach (var item in result)
                {
                    markMethod.Invoke(item, null);
                }
            }

            return result.ToList();
        }

        /// <summary>
        /// Retorna dados parciais mapeados para Dicionário dinâmico.
        /// </summary>
        public async Task<List<Dictionary<string, dynamic>>> RetrieveDataSetAsync()
        {
            string cols = string.IsNullOrWhiteSpace(_baseQuery.SpecificColumns) ? "*" : _baseQuery.SpecificColumns;
            string sql = BuildSql($"SELECT {cols}");

            using var conn = await CxDatabase.CreateOpenConnectionAsync();
            var rows = await conn.QueryAsync(sql);

            return rows.Select(row =>
            {
                var dict = (IDictionary<string, object>)row;
                return dict.ToDictionary(k => k.Key, k => (dynamic)k.Value);
            }).ToList();
        }

        /// <summary>
        /// Salva a instância no banco. Detecta automaticamente se é Insert ou Update.
        /// </summary>
        public async Task<T> SaveAsync(T instance)
        {
            var pks = CxDbUtils.GetPrimaryKeys(typeof(T));

            // REGRA DE OURO PARA AUTO-INCREMENTO:
            // Se tiver só 1 PK e for número, e o valor for <= 0, é garantido que é Insert novo.
            if (pks.Length == 1 && (pks[0].PropertyType == typeof(int) || pks[0].PropertyType == typeof(long)))
            {
                var val = Convert.ToInt64(pks[0].GetValue(instance));
                if (val <= 0) return await InsertAsync(instance, pks);
            }

            // UPSERT PATTERN (Para chaves compostas, strings/UUIDs ou edições)
            // Tenta dar update primeiro. Se o banco disser que 0 linhas foram afetadas, o registro não existe.
            int rowsAffected = await UpdateAsync(instance, pks);

            if (rowsAffected == 0)
            {
                // Se não atualizou nada, então insere!
                return await InsertAsync(instance, pks);
            }

            return instance;
        }

        public async Task<bool> DeleteAsync(T instance)
        {
            var pks = CxDbUtils.GetPrimaryKeys(typeof(T));

            // Monta: WHERE Pk1 = @Pk1 AND Pk2 = @Pk2
            var whereClauses = string.Join(" AND ", pks.Select(p => $"{CxDbUtils.GetColumnName(p)} = @{p.Name}"));
            string sql = $"DELETE FROM {_tableName} WHERE {whereClauses}";

            using var conn = await CxDatabase.CreateOpenConnectionAsync();
            return await conn.ExecuteAsync(sql, instance) > 0;
        }

        // ==========================================
        // MÉTODOS INTERNOS (DINÂMICOS)
        // ==========================================

        private async Task<T> InsertAsync(T instance, PropertyInfo[] pks)
        {
            // Verifica se é uma chave primária única gerada pelo banco (Identity)
            bool isSingleAutoIncrement = pks.Length == 1 && (pks[0].PropertyType == typeof(int) || pks[0].PropertyType == typeof(long));

            var propertiesToInsert = CxDbUtils.GetMappableProperties(typeof(T));

            // Se for identity e o valor for 0 ou -1, tiramos ela do INSERT para o banco gerar sozinho
            if (isSingleAutoIncrement)
            {
                var pkVal = Convert.ToInt64(pks[0].GetValue(instance));
                if (pkVal <= 0) propertiesToInsert.RemoveAll(p => p.Name == pks[0].Name);
            }

            var columns = string.Join(", ", propertiesToInsert.Select(p => CxDbUtils.GetColumnName(p)));
            var parameters = string.Join(", ", propertiesToInsert.Select(p => "@" + p.Name));

            if (isSingleAutoIncrement)
            {
                // Usa RETURNING exclusivo do Postgres para devolver o ID que foi gerado
                string sql = $"INSERT INTO {_tableName} ({columns}) VALUES ({parameters}) RETURNING {CxDbUtils.GetColumnName(pks[0])};";

                using var conn = await CxDatabase.CreateOpenConnectionAsync();
                var newId = await conn.ExecuteScalarAsync(sql, instance);

                // Popula o ID de volta na classe
                pks[0].SetValue(instance, Convert.ChangeType(newId, pks[0].PropertyType));
            }
            else
            {
                // Tabelas associativas N:N ou chaves UUID: insere normal
                string sql = $"INSERT INTO {_tableName} ({columns}) VALUES ({parameters});";

                using var conn = await CxDatabase.CreateOpenConnectionAsync();
                await conn.ExecuteAsync(sql, instance);
            }

            return instance;
        }

        private async Task<int> UpdateAsync(T instance, PropertyInfo[] pks)
        {
            var pkNames = pks.Select(p => p.Name).ToList();

            // Pega tudo que NÃO É chave primária para dar o SET
            var propertiesToUpdate = CxDbUtils.GetMappableProperties(typeof(T))
                .Where(p => !pkNames.Contains(p.Name))
                .ToList();

            if (!propertiesToUpdate.Any()) return 0; // Tabela só de chaves associativas não tem update

            var setColumns = string.Join(", ", propertiesToUpdate.Select(p => $"{CxDbUtils.GetColumnName(p)} = @{p.Name}"));
            var whereClauses = string.Join(" AND ", pks.Select(p => $"{CxDbUtils.GetColumnName(p)} = @{p.Name}"));

            string sql = $"UPDATE {_tableName} SET {setColumns} WHERE {whereClauses};";

            using var conn = await CxDatabase.CreateOpenConnectionAsync();
            return await conn.ExecuteAsync(sql, instance); // Retorna a quantidade de linhas afetadas
        }

        // ==========================================
        // MÉTODOS INTERNOS
        // ==========================================

        private string BuildSql(string selectBase, int? limit = null)
        {
            var sql = new System.Text.StringBuilder($"{selectBase} FROM {_tableName} ");

            if (!string.IsNullOrWhiteSpace(_baseQuery.WhereCondition))
                sql.Append($"WHERE {_baseQuery.WhereCondition} ");

            if (!string.IsNullOrWhiteSpace(_baseQuery.GroupBy))
                sql.Append($"GROUP BY {_baseQuery.GroupBy} ");

            if (!string.IsNullOrWhiteSpace(_baseQuery.OrderBy))
                sql.Append($"ORDER BY {_baseQuery.OrderBy} ");

            if (limit.HasValue)
                sql.Append($"LIMIT {limit.Value}");

            return sql.ToString();
        }

        private async Task<T> InsertAsync(T instance)
        {
            var properties = typeof(T).GetProperties().Where(p => p.Name != "Id" && p.Name != "ID" && p.CanWrite).ToList();
            var columns = string.Join(", ", properties.Select(p => p.Name));
            var parameters = string.Join(", ", properties.Select(p => "@" + p.Name));

            string sql = $"INSERT INTO {_tableName} ({columns}) VALUES ({parameters}) RETURNING Id;";

            using var conn = await CxDatabase.CreateOpenConnectionAsync();
            var newId = await conn.ExecuteScalarAsync<int>(sql, instance);

            typeof(T).GetProperty("Id")?.SetValue(instance, newId);
            return instance;
        }

        private async Task<T> UpdateAsync(T instance)
        {
            var properties = typeof(T).GetProperties().Where(p => p.Name != "Id" && p.Name != "ID" && p.CanWrite).ToList();
            var setColumns = string.Join(", ", properties.Select(p => $"{p.Name} = @{p.Name}"));

            string sql = $"UPDATE {_tableName} SET {setColumns} WHERE Id = @Id;";

            using var conn = await CxDatabase.CreateOpenConnectionAsync();
            await conn.ExecuteAsync(sql, instance);

            return instance;
        }
    }
}
