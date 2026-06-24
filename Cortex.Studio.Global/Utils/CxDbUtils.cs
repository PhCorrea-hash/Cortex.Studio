using Dapper;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Global.Utils
{
    public enum Comparison
    {
        Equal, NotEqual, GreaterThan, LessThan, GreaterOrEqual, LessOrEqual, Like, In, IsNull, IsNotNull
    }

    public enum JoinType
    {
        Inner, Left, Right, Full
    }

    public static class CxDbUtils
    {

        /// <summary>
        /// Lê todas as propriedades marcadas com [Key]. Se não achar, tenta achar uma chamada "Id" como fallback.
        /// </summary>
        public static PropertyInfo[] GetPrimaryKeys(Type type)
        {
            var keys = type.GetProperties()
                .Where(p => p.GetCustomAttributes(typeof(KeyAttribute), true).Any())
                .ToArray();

            if (keys.Length == 0)
            {
                var fallback = type.GetProperties().FirstOrDefault(p => p.Name.Equals("Id", StringComparison.OrdinalIgnoreCase));
                if (fallback != null) return new[] { fallback };

                throw new Exception($"A classe {type.Name} não possui propriedades marcadas com [Key].");
            }

            return keys;
        }
        public static string GetColumnName<T>(Expression<Func<T, object>> expression)
        {
            if (expression.Body is MemberExpression memberExp)
                return memberExp.Member.Name;

            if (expression.Body is UnaryExpression unaryExp && unaryExp.Operand is MemberExpression operandExp)
                return operandExp.Member.Name;

            throw new ArgumentException("Expressão lambda inválida para mapeamento de coluna.");
        }

        /// <summary>
        /// Lê o nome real da coluna no banco de dados a partir do PropertyInfo.
        /// </summary>
        public static string GetColumnName(PropertyInfo prop)
        {
            var attr = prop.GetCustomAttributes(typeof(ColumnAttribute), true).FirstOrDefault() as ColumnAttribute;
            return (attr != null && !string.IsNullOrWhiteSpace(attr.Name)) ? attr.Name : prop.Name;
        }

        /// <summary>
        /// Retorna apenas as propriedades públicas que podem ser escritas e que NÃO estão marcadas com [NotMapped].
        /// </summary>
        public static List<PropertyInfo> GetMappableProperties(Type type)
        {
            return type.GetProperties()
                .Where(p => p.CanWrite && !p.GetCustomAttributes(typeof(NotMappedAttribute), true).Any())
                .ToList();
        }

        public static string GetOperator(Comparison comparison)
        {
            return comparison switch
            {
                Comparison.Equal => "=",
                Comparison.NotEqual => "<>",
                Comparison.GreaterThan => ">",
                Comparison.LessThan => "<",
                Comparison.GreaterOrEqual => ">=",
                Comparison.LessOrEqual => "<=",
                Comparison.Like => "LIKE",
                Comparison.In => "IN",
                Comparison.IsNull => "IS NULL",
                Comparison.IsNotNull => "IS NOT NULL",
                _ => "="
            };
        }

        /// <summary>
        /// Lê o nome da tabela a partir do atributo [Table]. 
        /// Se a classe não tiver o atributo, retorna o próprio nome da classe como fallback.
        /// </summary>
        public static string GetTableName<T>()
        {
            var type = typeof(T);

            // Procura pelo atributo [Table] na classe
            var tableAttribute = type.GetCustomAttribute<TableAttribute>();

            if (tableAttribute != null && !string.IsNullOrWhiteSpace(tableAttribute.Name))
            {
                return tableAttribute.Name; // Retorna "CS_PACKAGE"
            }

            // Se não achar o atributo, tenta usar o nome da classe removendo o "I" de interface se existir
            string fallbackName = type.Name;
            if (type.IsInterface && fallbackName.StartsWith("I"))
            {
                fallbackName = fallbackName.Substring(1);
            }

            return fallbackName;
        }
        /// <summary>
        /// Ensina o Dapper a mapear as colunas do banco para as propriedades usando o atributo [Column]
        /// </summary>
        public static void RegisterDapperMap<T>()
        {
            var type = typeof(T);

            SqlMapper.SetTypeMap(type, new CustomPropertyTypeMap(type,
                (t, columnName) =>
                    t.GetProperties().FirstOrDefault(prop =>
                        prop.GetCustomAttributes(false)
                            .OfType<ColumnAttribute>()
                            .Any(attr => attr.Name.Equals(columnName, StringComparison.OrdinalIgnoreCase))
                        || prop.Name.Equals(columnName, StringComparison.OrdinalIgnoreCase))));
        }

    }
}
