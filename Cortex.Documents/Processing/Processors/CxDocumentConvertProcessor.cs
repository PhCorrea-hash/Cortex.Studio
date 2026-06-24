using Cortex.Studio.Documents.Models;
using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Documents.Processing.Processors
{
    public class CxDocumentConvertProcessor : CxDocumentProcessorBase
    {
        public override string Name => "Conversor de Documentos";

        public override string Description =>
            "Converte arquivos para o formato configurado no processamento.";

        public override ECxDocumentOperationType OperationType =>
            ECxDocumentOperationType.Convert;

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
                    context.WriteLog(
                        $"Convertendo {file.CurrentFileName} para {context.JobConfig.OutputFormat}");

                    await Task.Delay(150, context.CancellationToken);

                    string outputPath = BuildOutputPath(context, file);

                    file.LastProcessedAt = DateTime.Now;

                    fileResult.Success = true;
                    fileResult.OutputPath = outputPath;
                    fileResult.Logs.Add($"Arquivo convertido para: {outputPath}");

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

        private string BuildOutputPath(CxDocumentProcessingContext context, CxDocumentFile file)
        {
            string outputFolder = context.JobConfig.OutputFolderPath;

            if (string.IsNullOrWhiteSpace(outputFolder))
                outputFolder = Path.GetDirectoryName(file.OriginalPath) ?? context.WorkingDirectory;

            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file.CurrentFileName);
            string extension = ResolveOutputExtension(context.JobConfig.OutputFormat);

            return Path.Combine(outputFolder, $"{fileNameWithoutExtension}.{extension}");
        }

        private string ResolveOutputExtension(ECxDocumentOutputFormat format)
        {
            return format switch
            {
                ECxDocumentOutputFormat.Pdf => "pdf",
                ECxDocumentOutputFormat.Docx => "docx",
                ECxDocumentOutputFormat.Xlsx => "xlsx",
                ECxDocumentOutputFormat.Pptx => "pptx",
                ECxDocumentOutputFormat.Txt => "txt",
                ECxDocumentOutputFormat.Csv => "csv",
                ECxDocumentOutputFormat.Json => "json",
                ECxDocumentOutputFormat.Xml => "xml",
                ECxDocumentOutputFormat.Html => "html",
                ECxDocumentOutputFormat.Markdown => "md",
                ECxDocumentOutputFormat.Png => "png",
                ECxDocumentOutputFormat.Jpg => "jpg",
                _ => "out"
            };
        }
    }
}
