using Cortex.Studio.Documents.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Documents.Processing
{
    public class CxDocumentProcessingContext
    {
        public CxDocumentJobConfig JobConfig { get; }

        public string WorkingDirectory { get; }

        public CancellationToken CancellationToken { get; }

        public Action<string>? Log { get; }

        public CxDocumentProcessingContext(
            CxDocumentJobConfig jobConfig,
            string workingDirectory,
            CancellationToken cancellationToken = default,
            Action<string>? log = null)
        {
            JobConfig = jobConfig;
            WorkingDirectory = workingDirectory;
            CancellationToken = cancellationToken;
            Log = log;
        }

        public void WriteLog(string message)
        {
            string log = $"[{DateTime.Now:HH:mm:ss}] {message}";

            JobConfig.Logs.Add(log);
            Log?.Invoke(log);
        }
    }
}
