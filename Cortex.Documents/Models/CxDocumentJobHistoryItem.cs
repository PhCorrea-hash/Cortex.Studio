using Cortex.Studio.Documents.Config;
using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Documents.Models
{
    public class CxDocumentJobHistoryItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string JobId { get; set; } = string.Empty;

        public string JobName { get; set; } = string.Empty;

        public string JobDescription { get; set; } = string.Empty;

        public string? ProjectId { get; set; }

        public string? ProjectName { get; set; }

        public ECxDocumentOperationType OperationType { get; set; }

        public ECxDocumentOutputFormat OutputFormat { get; set; }

        public ECxDocumentJobStatus Status { get; set; }

        public int TotalFiles { get; set; }

        public int ProcessedFiles { get; set; }

        public int FailedFiles { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? StartedAt { get; set; }

        public DateTime? FinishedAt { get; set; }

        public string InputFolderPath { get; set; } = string.Empty;

        public string OutputFolderPath { get; set; } = string.Empty;

        public CxDocumentJobConfig JobSnapshot { get; set; } = new();

        public CxDocumentJobResult? ResultSnapshot { get; set; }

        public List<string> Logs { get; set; } = new();
    }
}
