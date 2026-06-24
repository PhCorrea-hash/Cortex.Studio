using Cortex.Studio.Documents.Models;
using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Documents.Config
{
    public class CxDocumentJobConfig
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string JobName { get; set; } = string.Empty;

        public string JobDescription { get; set; } = string.Empty;

        public string? ProjectId { get; set; }

        public string? ProjectName { get; set; }

        public ECxDocumentOperationType OperationType { get; set; } = ECxDocumentOperationType.Convert;

        public ECxDocumentOutputFormat OutputFormat { get; set; } = ECxDocumentOutputFormat.Pdf;

        public ECxDocumentJobStatus Status { get; set; } = ECxDocumentJobStatus.Draft;

        public string InputFolderPath { get; set; } = string.Empty;

        public string OutputFolderPath { get; set; } = string.Empty;

        public bool KeepOriginalFiles { get; set; } = true;

        public bool OpenOutputAfterFinish { get; set; } = false;

        public bool SaveHistory { get; set; } = true;

        public bool UseProjectFolder { get; set; } = true;

        public List<CxDocumentFile> Files { get; set; } = new();

        public List<CxDocumentRule> Rules { get; set; } = new();

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? StartedAt { get; set; }

        public DateTime? FinishedAt { get; set; }

        public List<string> Logs { get; set; } = new();
    }
}
