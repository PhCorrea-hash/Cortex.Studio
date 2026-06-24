using Cortex.Studio.Global.Classes.Data.Classes;
using Cortex.Studio.Global.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace Cortex.Studio.Global.Classes.Data.Utils
{
    public class Query<T>
    {
        static Query()
        {
            CxDbUtils.RegisterDapperMap<T>();
        }

        private string _tableName;
        private List<string> _columns = new();
        private StringBuilder _whereBuilder = new();
        private StringBuilder _joinBuilder = new();
        private List<string> _orderBys = new();
        private List<string> _groupBys = new();

        public Query()
        {
            _tableName = typeof(T).Name; // Por padrão, assume o nome da Interface/Classe
        }

        public Query<T> FromTable(string tableName = null)
        {
            if (!string.IsNullOrWhiteSpace(tableName))
                _tableName = tableName;
            return this;
        }

        public Query<T> Column(Expression<Func<T, object>> columnExpression)
        {
            _columns.Add(CxDbUtils.GetColumnName(columnExpression));
            return this;
        }

        public Query<T> WhereStartBlock()
        {
            AppendWhereLogic();
            _whereBuilder.Append("(");
            return this;
        }

        public Query<T> WhereEndBlock()
        {
            _whereBuilder.Append(")");
            return this;
        }

        public Query<T> Where(Expression<Func<T, object>> column, Comparison comparison, object value = null)
        {
            AppendWhereLogic();
            string colName = CxDbUtils.GetColumnName(column);
            string op = CxDbUtils.GetOperator(comparison);

            if (comparison == Comparison.IsNull || comparison == Comparison.IsNotNull)
            {
                _whereBuilder.Append($"{colName} {op}");
            }
            else
            {
                // NOTA: Em produção real, você deve parametrizar isso (@param) para evitar SQL Injection.
                // Aqui formatamos direto para string para manter a fidelidade do seu `.retrieveQuery()`
                string formattedValue = FormatSqlValue(value);
                _whereBuilder.Append($"{colName} {op} {formattedValue}");
            }

            return this;
        }

        // --- SISTEMA DE JOIN FLUENTE ---
        public JoinContext<TOther> JoinTable<TOther>(JoinType joinType)
        {
            return new JoinContext<TOther>(this, joinType);
        }

        // Usado pelo JoinContext para injetar o resultado de volta na Query principal
        internal void AddJoin(string joinClause)
        {
            _joinBuilder.AppendLine(joinClause);
        }

        // --- FINALIZAÇÃO ---
        public string RetrieveQuery()
        {
            var sql = new StringBuilder();

            string cols = _columns.Any() ? string.Join(", ", _columns) : "*";
            sql.AppendLine($"SELECT {cols}");
            sql.AppendLine($"FROM {_tableName}");

            if (_joinBuilder.Length > 0)
                sql.AppendLine(_joinBuilder.ToString());

            if (_whereBuilder.Length > 0)
                sql.AppendLine($"WHERE {_whereBuilder}");

            if (_groupBys.Any())
                sql.AppendLine($"GROUP BY {string.Join(", ", _groupBys)}");

            if (_orderBys.Any())
                sql.AppendLine($"ORDER BY {string.Join(", ", _orderBys)}");

            return sql.ToString();
        }

        // Utilitários internos
        private void AppendWhereLogic()
        {
            if (_whereBuilder.Length > 0 && !_whereBuilder.ToString().EndsWith("("))
                _whereBuilder.Append(" AND ");
        }

        private string FormatSqlValue(object value)
        {
            if (value is string || value is Guid) return $"'{value}'";
            if (value is bool b) return b ? "true" : "false";
            if (value is DateTime dt) return $"'{dt:yyyy-MM-dd HH:mm:ss}'";
            return value?.ToString() ?? "NULL";
        }

        /// <summary>
        /// Executa a query e retorna o primeiro registro como um Dicionário dinâmico.
        /// </summary>
        public async Task<Dictionary<string, dynamic>> RetrieveFirstAsync()
        {
            string sql = RetrieveQuery() + " LIMIT 1";

            using var conn = await CxDatabase.CreateOpenConnectionAsync();

            // Dapper retorna um DapperRow (que implementa IDictionary)
            var row = await conn.QueryFirstOrDefaultAsync(sql);

            if (row == null) return null;

            var dictRow = (IDictionary<string, object>)row;
            return dictRow.ToDictionary(kvp => kvp.Key, kvp => (dynamic)kvp.Value);
        }

        /// <summary>
        /// Executa a query e retorna uma lista de Dicionários dinâmicos.
        /// </summary>
        public async Task<List<Dictionary<string, dynamic>>> RetrieveDataAsync()
        {
            string sql = RetrieveQuery();

            using var conn = await CxDatabase.CreateOpenConnectionAsync();
            var rows = await conn.QueryAsync(sql);

            var resultList = new List<Dictionary<string, dynamic>>();

            foreach (var row in rows)
            {
                var dictRow = (IDictionary<string, object>)row;
                resultList.Add(dictRow.ToDictionary(kvp => kvp.Key, kvp => (dynamic)kvp.Value));
            }

            return resultList;
        }

        // --- CLASSE AUXILIAR PARA O JOIN ---
        public class JoinContext<TOther>
        {
            private readonly Query<T> _parentQuery;
            private readonly string _joinTypeStr;
            private readonly string _otherTableName;

            public JoinContext(Query<T> parentQuery, JoinType joinType)
            {
                _parentQuery = parentQuery;
                _otherTableName = typeof(TOther).Name;
                _joinTypeStr = joinType switch
                {
                    JoinType.Left => "LEFT JOIN",
                    JoinType.Right => "RIGHT JOIN",
                    JoinType.Inner => "INNER JOIN",
                    JoinType.Full => "FULL OUTER JOIN",
                    _ => "JOIN"
                };
            }

            public Query<T> On(Expression<Func<T, object>> leftKey, Expression<Func<TOther, object>> rightKey)
            {
                string leftCol = CxDbUtils.GetColumnName(leftKey);
                string rightCol = CxDbUtils.GetColumnName(rightKey);

                string joinClause = $"{_joinTypeStr} {_otherTableName} ON {_parentQuery._tableName}.{leftCol} = {_otherTableName}.{rightCol}";
                _parentQuery.AddJoin(joinClause);

                return _parentQuery; // Retorna para a query principal
            }           
        }
    }
}
