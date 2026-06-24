using Cortex.Studio.Documents.Models;
using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Documents.Processing
{
    public interface ICxDocumentProcessor
    {
        string Name { get; }

        string Description { get; }

        ECxDocumentOperationType OperationType { get; }

        bool CanProcess(CxDocumentProcessingContext context);

        Task<CxDocumentJobResult> ProcessAsync(CxDocumentProcessingContext context);
    }
}
