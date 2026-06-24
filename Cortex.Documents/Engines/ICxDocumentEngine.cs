using Cortex.Studio.Documents.Config;
using Cortex.Studio.Documents.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Documents.Engines
{
    public interface ICxDocumentEngine
    {
        Task<CxDocumentJobResult> ExecuteAsync(CxDocumentJobConfig config, Action<string> onLog, CancellationToken cancellationToken);
    }
}
