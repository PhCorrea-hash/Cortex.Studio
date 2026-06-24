using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Global.Utils
{
    public static class CxObjectUtils
    {
        /// <summary>
        /// Atualiza o valor de uma propriedade aninhada em um objeto usando seu caminho como string.
        /// Exemplo de caminho: "Projetos.LoadFromDatabase"
        /// </summary>
        public static void SetPropertyValue(object target, string propertyPath, object value)
        {
            if (target == null || string.IsNullOrEmpty(propertyPath)) return;

            string[] parts = propertyPath.Split('.');
            object currentObj = target;

            // Navega até o penúltimo objeto do caminho (ex: chega em 'Projetos')
            for (int i = 0; i < parts.Length - 1; i++)
            {
                PropertyInfo prop = currentObj.GetType().GetProperty(parts[i]);
                if (prop == null) return; // Propriedade não encontrada

                currentObj = prop.GetValue(currentObj);
                if (currentObj == null) return; // Objeto nulo no meio do caminho
            }

            // Pega a propriedade final (ex: 'LoadFromDatabase')
            PropertyInfo finalProp = currentObj.GetType().GetProperty(parts.Last());

            if (finalProp != null && finalProp.CanWrite)
            {
                try
                {
                    // Trata tipos Nullable e converte o valor para o tipo correto da propriedade
                    Type targetType = Nullable.GetUnderlyingType(finalProp.PropertyType) ?? finalProp.PropertyType;
                    object safeValue = (value == null) ? null : Convert.ChangeType(value, targetType);

                    finalProp.SetValue(currentObj, safeValue);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro ao setar propriedade {propertyPath}: {ex.Message}");
                }
            }
        }

        public static DateTime TryConvert(object value)
        {
            if (value != null)
            {
                try
                {
                    if (value is DateTime) return Convert.ToDateTime(value);
                    throw new Exception("O valor não é um DateTime Válido");
                }
                catch (Exception ex)
                {
                    throw;
                }
            }

            throw new Exception("O valor fornecido não pode ser convertido para DateTime.");
        }
    }
}
