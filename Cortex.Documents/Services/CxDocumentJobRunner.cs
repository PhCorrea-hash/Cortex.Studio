using Cortex.Studio.Documents.Config;
using Cortex.Studio.Documents.Engines;
using Cortex.Studio.Documents.Models;
using Cortex.Studio.Documents.Processing;
using Cortex.Studio.Documents.Processing.Processors;
using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Documents.Services
{
    public class CxDocumentJobRunner
    {
        public async Task<CxDocumentJobResult> RunAsync(CxDocumentJobConfig jobConfig, CancellationToken token, Action<string> onLog)
        {
            ICxDocumentEngine engine = null;

            // Define qual motor usar baseado na operação escolhida na UI
            switch (jobConfig.OperationType)
            {
                case ECxDocumentOperationType.Convert:
                    engine = new CxConvertEngine();
                    break;
                case ECxDocumentOperationType.Normalize:
                    engine = new CxNormalizeEngine();
                    break;
                case ECxDocumentOperationType.Merge:
                    engine = new CxMergeEngine();
                    break;
                default:
                    throw new NotImplementedException($"Operação {jobConfig.OperationType} não suportada.");
            }

            if (engine == null)
            {
                onLog?.Invoke($"[RUNNER] Motor para {jobConfig.OperationType} não implementado.");
                return new CxDocumentJobResult { Status = ECxDocumentJobStatus.Failed, FailedFiles = jobConfig.Files.Count };
            }

            // Repassa a execução para a engine correta
            return await engine.ExecuteAsync(jobConfig, onLog, token);
        }
    }
}
