using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Models
{
    public class CxProjectViewModel
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string MainTechnology { get; set; } = string.Empty;

        public string ProjectType { get; set; } = string.Empty;

        public string LastUpdateDescription { get; set; } = string.Empty;

        public string Path { get; set; } = string.Empty;

        public bool IsFavorite { get; set; }

        public bool IsArchived { get; set; }

        public int OpenTasks { get; set; }

        public int DocumentsCount { get; set; }

        public int GeneratedFilesCount { get; set; }
    }
}
