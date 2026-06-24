using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Components
{
    public enum CxFilterType { Text, ComboBox, Date }

    public class CxFilterField
    {
        public string Label { get; set; } = string.Empty;
        public string PropertyName { get; set; } = string.Empty; // Nome da prop no objeto T
        public CxFilterType Type { get; set; } = CxFilterType.Text;
        public List<string> Options { get; set; } = new(); // Para ComboBox
        public object? CurrentValue { get; set; } // Valor atual do filtro
    }
}
