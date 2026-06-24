using Cortex.Studio.Documents.Config;
using Cortex.Studio.Documents.Models;
using PdfSharpCore.Pdf;
using PdfSharpCore.Pdf.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Documents.Engines
{
    public class CxMergeEngine : ICxDocumentEngine
    {
        public async Task<CxDocumentJobResult> ExecuteAsync(CxDocumentJobConfig config, Action<string> onLog, CancellationToken cancellationToken)
        {
            var result = new CxDocumentJobResult { TotalFiles = config.Files.Count, ProcessedFiles = 0, FailedFiles = 0, Status = Global.Enums.ECxDocumentJobStatus.Pending };

            if (!Directory.Exists(config.OutputFolderPath)) Directory.CreateDirectory(config.OutputFolderPath);

            string outputFormat = config.OutputFormat.ToString().ToLower();
            string finalOutputFile = Path.Combine(config.OutputFolderPath, $"{config.JobName}_{DateTime.Now:yyyyMMddHHmmss}.{outputFormat}");

            onLog?.Invoke($"[MERGE] Unindo {config.Files.Count} arquivos em {finalOutputFile}");

            try
            {
                if (outputFormat == "pdf")
                {
                    await MergePdfsAsync(config, finalOutputFile, onLog, result, cancellationToken);
                }
                else if (outputFormat == "txt" || outputFormat == "csv")
                {
                    await MergeTextsAsync(config, finalOutputFile, onLog, result, cancellationToken);
                }
                else
                {
                    throw new NotSupportedException($"Mesclagem para o formato {outputFormat} não suportada.");
                }

                result.Status = Global.Enums.ECxDocumentJobStatus.Completed;
            }
            catch (Exception ex)
            {
                result.FailedFiles = config.Files.Count - result.ProcessedFiles;
                result.Status = Global.Enums.ECxDocumentJobStatus.Failed;
                onLog?.Invoke($"[ERROR] Falha crítica na mesclagem: {ex.Message}");
            }

            return result;
        }

        private async Task MergeTextsAsync(CxDocumentJobConfig config, string outputFile, Action<string> onLog, CxDocumentJobResult result, CancellationToken token)
        {
            using (var writer = new StreamWriter(outputFile, false, Encoding.UTF8))
            {
                foreach (var file in config.Files)
                {
                    token.ThrowIfCancellationRequested();
                    try
                    {
                        string content = await File.ReadAllTextAsync(file.OriginalPath, token);
                        await writer.WriteLineAsync($"--- START: {Path.GetFileName(file.OriginalPath)} ---");
                        await writer.WriteLineAsync(content);
                        await writer.WriteLineAsync();

                        if (!config.KeepOriginalFiles) File.Delete(file.OriginalPath);
                        result.ProcessedFiles++;
                        onLog?.Invoke($"[MERGE] Arquivo {Path.GetFileName(file.OriginalPath)} anexado.");
                    }
                    catch (Exception ex)
                    {
                        result.FailedFiles++;
                        onLog?.Invoke($"[ERROR] Erro ao ler {file.OriginalPath}: {ex.Message}");
                    }
                }
            }
        }

        private async Task MergePdfsAsync(CxDocumentJobConfig config, string outputFile, Action<string> onLog, CxDocumentJobResult result, CancellationToken token)
        {
            using (PdfDocument outputDocument = new PdfDocument())
            {
                foreach (var file in config.Files)
                {
                    token.ThrowIfCancellationRequested();
                    try
                    {
                        // Abre o PDF para importação de páginas
                        using (PdfDocument inputDocument = PdfReader.Open(file.OriginalPath, PdfDocumentOpenMode.Import))
                        {
                            int count = inputDocument.PageCount;
                            for (int idx = 0; idx < count; idx++)
                            {
                                PdfPage page = inputDocument.Pages[idx];
                                outputDocument.AddPage(page);
                            }
                        }

                        if (!config.KeepOriginalFiles) File.Delete(file.OriginalPath);
                        result.ProcessedFiles++;
                        onLog?.Invoke($"[MERGE] PDF {Path.GetFileName(file.OriginalPath)} anexado.");
                    }
                    catch (Exception ex)
                    {
                        result.FailedFiles++;
                        onLog?.Invoke($"[ERROR] O arquivo {Path.GetFileName(file.OriginalPath)} não é um PDF válido ou está corrompido. Erro: {ex.Message}");
                    }
                }

                // Salva o documento unificado
                await Task.Run(() => outputDocument.Save(outputFile), token);
            }
        }
    }
}
