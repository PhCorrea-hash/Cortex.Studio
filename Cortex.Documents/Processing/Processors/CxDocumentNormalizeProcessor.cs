using Cortex.Studio.Documents.Models;
using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Documents.Processing.Processors
{
    public class CxDocumentNormalizeProcessor : CxDocumentProcessorBase
    {
        public override string Name => "Normalizador de Documentos";

        public override string Description =>
            "Aplica regras de normalização nos arquivos selecionados.";

        public override ECxDocumentOperationType OperationType =>
            ECxDocumentOperationType.Normalize;

        protected override async Task ExecuteAsync(
            CxDocumentProcessingContext context,
            CxDocumentJobResult result)
        {
            List<CxDocumentFile> files = context.JobConfig.Files
                .Where(x => x.IsSelected)
                .ToList();

            foreach (CxDocumentFile file in files)
            {
                context.CancellationToken.ThrowIfCancellationRequested();

                CxDocumentFileResult fileResult = CreateFileResult(file);

                try
                {
                    context.WriteLog($"Normalizando arquivo: {file.CurrentFileName}");

                    await Task.Delay(150, context.CancellationToken);

                    foreach (CxDocumentRule rule in context.JobConfig.Rules
                        .Where(x => x.Enabled)
                        .OrderBy(x => x.Order))
                    {
                        context.WriteLog($"Aplicando regra: {rule.Name}");
                        fileResult.Logs.Add($"Regra aplicada: {rule.Name}");
                    }

                    file.LastProcessedAt = DateTime.Now;

                    fileResult.Success = true;
                    fileResult.OutputPath = file.CurrentPath;

                    result.ProcessedFiles++;
                }
                catch (Exception ex)
                {
                    fileResult.Success = false;
                    fileResult.ErrorMessage = ex.Message;

                    result.FailedFiles++;
                }

                result.Files.Add(fileResult);
            }
        }
    }
}
