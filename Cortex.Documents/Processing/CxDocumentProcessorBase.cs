using Cortex.Studio.Documents.Models;
using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Documents.Processing
{
    public abstract class CxDocumentProcessorBase : ICxDocumentProcessor
    {
        public abstract string Name { get; }

        public abstract string Description { get; }

        public abstract ECxDocumentOperationType OperationType { get; }

        public virtual bool CanProcess(CxDocumentProcessingContext context)
        {
            return context.JobConfig.OperationType == OperationType;
        }

        public async Task<CxDocumentJobResult> ProcessAsync(CxDocumentProcessingContext context)
        {
            CxDocumentJobResult result = CreateInitialResult(context);

            try
            {
                context.JobConfig.Status = ECxDocumentJobStatus.Running;
                context.JobConfig.StartedAt = DateTime.Now;

                context.WriteLog($"Iniciando processamento: {Name}");

                await ExecuteAsync(context, result);

                result.Status = result.FailedFiles > 0
                    ? ECxDocumentJobStatus.CompletedWithWarnings
                    : ECxDocumentJobStatus.Completed;

                context.JobConfig.Status = result.Status;

                context.WriteLog("Processamento finalizado.");
            }
            catch (OperationCanceledException)
            {
                result.Status = ECxDocumentJobStatus.Cancelled;
                context.JobConfig.Status = ECxDocumentJobStatus.Cancelled;
                context.WriteLog("Processamento cancelado.");
            }
            catch (Exception ex)
            {
                result.Status = ECxDocumentJobStatus.Failed;
                context.JobConfig.Status = ECxDocumentJobStatus.Failed;
                context.WriteLog($"Erro crítico: {ex.Message}");
            }
            finally
            {
                result.FinishedAt = DateTime.Now;
                context.JobConfig.FinishedAt = result.FinishedAt;
            }

            return result;
        }

        protected abstract Task ExecuteAsync(
            CxDocumentProcessingContext context,
            CxDocumentJobResult result);

        protected CxDocumentJobResult CreateInitialResult(CxDocumentProcessingContext context)
        {
            return new CxDocumentJobResult
            {
                JobId = context.JobConfig.Id,
                Status = ECxDocumentJobStatus.Running,
                StartedAt = DateTime.Now,
                TotalFiles = context.JobConfig.Files.Count(x => x.IsSelected)
            };
        }

        protected CxDocumentFileResult CreateFileResult(CxDocumentFile file)
        {
            return new CxDocumentFileResult
            {
                FileId = file.Id,
                OriginalPath = file.OriginalPath,
                Success = false
            };
        }
    }
}
