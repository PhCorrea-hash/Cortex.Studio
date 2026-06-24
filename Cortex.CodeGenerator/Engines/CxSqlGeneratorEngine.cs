using Cortex.Studio.Global.Classes;
using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.CodeGenerator.Engines
{
    public static class CxSqlGeneratorEngine
    {
        public static void GenerateScripts(CxTable table, bool isNewTable, string pjName)
        {
            string scrpt = string.Empty;
            if (isNewTable)
                scrpt = GenerateCreateScript(table);
            else
                scrpt = GenerateUpdateScript(table);

            var filePath = $"C:\\{Environment.UserName}\\Scripts\\{pjName}\\{table.TableModule}\\{table.TableName}.sql";

            if (scrpt != null && scrpt != "")
            {
                try
                {
                    if (!Directory.Exists($"C:\\{Environment.UserName}\\Scripts"))
                        Directory.CreateDirectory($"C:\\{Environment.UserName}\\Scripts");

                    if (!Directory.Exists($"C:\\{Environment.UserName}\\Scripts\\{pjName}"))
                        Directory.CreateDirectory($"C:\\{Environment.UserName}\\Scripts\\{pjName}");
                    if (!Directory.Exists($"C:\\{Environment.UserName}\\Scripts\\{pjName}\\{table.TableModule}"))
                        Directory.CreateDirectory($"C:\\{Environment.UserName}\\Scripts\\{pjName}\\{table.TableModule}");

                    File.WriteAllText(filePath, scrpt);
                }
                catch (Exception ex)
                {

                }
            }
        }

        private static string GenerateCreateScript(CxTable table)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"-- CREATE TABLE {table.TableName}");
            sb.AppendLine($"CREATE TABLE {table.TableName} (");

            var cols = table.Columns.Select(c =>
                $"    {c.ColumnName} {MapToSqlType(c)} {(c.IsNullable ? "NULL" : "NOT NULL")}{(c.IsPrimaryKey ? " PRIMARY KEY" : "")}");

            sb.AppendLine(string.Join(",\n", cols));
            sb.AppendLine(");");

            if (table.Columns.Any(x => x.IsNewField))
            {
                sb.AppendLine(" ");
                sb.AppendLine("-- Adicionando colunas novas");
                sb.AppendLine(GenerateUpdateScript(table));
                sb.AppendLine("--");
            }

            return sb.ToString();
        }

        private static string GenerateUpdateScript(CxTable table)
        {
            var sb = new StringBuilder();
            // Aqui a lógica assume que você carregou a versão do arquivo .json antes da alteração
            // Para simplificar, o gerador busca colunas que não existiam ou mudaram
            sb.AppendLine($"-- UPDATE TABLE {table.TableName}");

            foreach (var col in table.Columns)
            {
                // Se a coluna tem a flag 'IsNewField' (setada na lógica de comparação)
                if (col.IsNewField)
                {
                    sb.AppendLine($"ALTER TABLE {table.TableName} ADD {col.ColumnName} {MapToSqlType(col)};");
                }
            }
            return sb.ToString();
        }

        private static string MapToSqlType(CxTableColumn col)
        {
            // Mapeamento simples de exemplo
            switch (col.DataType.ToLower())
            {
                case "string": return "VARCHAR(MAX)";
                case "int": return "INT";
                case "datetime": return "DATETIME";
                case "bool": return "BOOL";
                case "text": return "TEXT";
                default: return "VARCHAR(255)";
            }
        }

        private static string GenerateScriptSqlServer(CxTable table)
        {
            var sb = new StringBuilder();
            return sb.ToString();
        }

        private static string GenerateScriptMySql(CxTable table)
        {
            var sb = new StringBuilder();
            return sb.ToString();
        }

        private static string GenerateScriptOracle(CxTable table)
        {
            var sb = new StringBuilder();
            return sb.ToString();
        }

        private static string GenerateScriptPostgres(CxTable table)
        {
            var sb = new StringBuilder();
            return sb.ToString();
        }
    }
}
