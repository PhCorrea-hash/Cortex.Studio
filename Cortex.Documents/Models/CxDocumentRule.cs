using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Documents.Models
{
    public class CxDocumentRule
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public ECxDocumentRuleType RuleType { get; set; }

        public bool Enabled { get; set; } = true;

        public int Order { get; set; }

        public Dictionary<string, string> Parameters { get; set; } = new();

        public CxDocumentRule Clone()
        {
            return new CxDocumentRule
            {
                Id = Id,
                Name = Name,
                Description = Description,
                RuleType = RuleType,
                Enabled = Enabled,
                Order = Order,
                Parameters = Parameters.ToDictionary(x => x.Key, x => x.Value)
            };
        }
    }
}
