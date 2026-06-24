using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Documents.Processing
{
    public class CxDocumentProcessorRegistry
    {
        private readonly List<ICxDocumentProcessor> _processors = new();

        public IReadOnlyList<ICxDocumentProcessor> Processors => _processors;

        public void Register(ICxDocumentProcessor processor)
        {
            bool alreadyRegistered = _processors.Any(x =>
                x.GetType() == processor.GetType());

            if (alreadyRegistered)
                return;

            _processors.Add(processor);
        }

        public ICxDocumentProcessor? Resolve(ECxDocumentOperationType operationType)
        {
            return _processors.FirstOrDefault(x => x.OperationType == operationType);
        }

        public List<ICxDocumentProcessor> ResolveAll(ECxDocumentOperationType operationType)
        {
            return _processors
                .Where(x => x.OperationType == operationType)
                .ToList();
        }
    }
}
