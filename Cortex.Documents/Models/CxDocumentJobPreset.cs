using Cortex.Studio.Documents.Config;
using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Documents.Models
{
    public class CxDocumentJobPreset
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string IconText { get; set; } = "📄";

        public string Category { get; set; } = "Geral";

        public ECxDocumentOperationType OperationType { get; set; }

        public ECxDocumentOutputFormat OutputFormat { get; set; }

        public List<CxDocumentRule> Rules { get; set; } = new();

        public bool KeepOriginalFiles { get; set; } = true;

        public bool OpenOutputAfterFinish { get; set; } = false;

        public bool SaveHistory { get; set; } = true;

        public bool UseProjectFolder { get; set; } = true;

        public CxDocumentJobConfig CreateJob()
        {
            return new CxDocumentJobConfig
            {
                JobName = Name,
                JobDescription = Description,
                OperationType = OperationType,
                OutputFormat = OutputFormat,
                Status = ECxDocumentJobStatus.Draft,
                KeepOriginalFiles = KeepOriginalFiles,
                OpenOutputAfterFinish = OpenOutputAfterFinish,
                SaveHistory = SaveHistory,
                UseProjectFolder = UseProjectFolder,
                Rules = Rules
                    .Select(rule => rule.Clone())
                    .OrderBy(rule => rule.Order)
                    .ToList()
            };
        }
    }
}
