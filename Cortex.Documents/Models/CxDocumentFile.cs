using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Documents.Models
{
    public class CxDocumentFile
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string OriginalFileName { get; set; } = string.Empty;

        public string CurrentFileName { get; set; } = string.Empty;

        public string OriginalPath { get; set; } = string.Empty;

        public string CurrentPath { get; set; } = string.Empty;

        public string Extension { get; set; } = string.Empty;

        public ECxDocumentFileType FileType { get; set; } = ECxDocumentFileType.Unknown;

        public long SizeInBytes { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.Now;

        public DateTime? LastProcessedAt { get; set; }

        public bool IsSelected { get; set; } = true;

        public Dictionary<string, string> Metadata { get; set; } = new();
    }
}
