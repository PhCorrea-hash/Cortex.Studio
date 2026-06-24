using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Documents.Models
{
    public class CxDocumentJobResult
    {
        public string JobId { get; set; } = string.Empty;

        public ECxDocumentJobStatus Status { get; set; }

        public DateTime StartedAt { get; set; }

        public DateTime FinishedAt { get; set; }

        public int TotalFiles { get; set; }

        public int ProcessedFiles { get; set; }

        public int FailedFiles { get; set; }

        public List<CxDocumentFileResult> Files { get; set; } = new();

        public List<string> Logs { get; set; } = new();

        public bool Success =>
            Status == ECxDocumentJobStatus.Completed ||
            Status == ECxDocumentJobStatus.CompletedWithWarnings;
    }

    public class CxDocumentFileResult
    {
        public string FileId { get; set; } = string.Empty;

        public string OriginalPath { get; set; } = string.Empty;

        public string? OutputPath { get; set; }

        public bool Success { get; set; }

        public string? ErrorMessage { get; set; }

        public List<string> Logs { get; set; } = new();
    }
}
