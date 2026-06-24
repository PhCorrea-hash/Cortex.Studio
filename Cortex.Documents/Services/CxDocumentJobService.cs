using Cortex.Studio.Documents.Config;
using Cortex.Studio.Documents.Models;
using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Documents.Services
{
    public class CxDocumentJobService
    {
        public CxDocumentJobConfig CreateEmptyJob()
        {
            return new CxDocumentJobConfig
            {
                JobName = "Novo processamento",
                JobDescription = string.Empty,
                OperationType = ECxDocumentOperationType.Convert,
                OutputFormat = ECxDocumentOutputFormat.Pdf,
                Status = ECxDocumentJobStatus.Draft,
                KeepOriginalFiles = true,
                SaveHistory = true,
                UseProjectFolder = true,
                Rules = CreateDefaultRules()
            };
        }

        public CxDocumentFile CreateFileFromPath(string path)
        {
            FileInfo fileInfo = new FileInfo(path);

            return new CxDocumentFile
            {
                OriginalFileName = fileInfo.Name,
                CurrentFileName = fileInfo.Name,
                OriginalPath = fileInfo.FullName,
                CurrentPath = fileInfo.FullName,
                Extension = fileInfo.Extension,
                SizeInBytes = fileInfo.Exists ? fileInfo.Length : 0,
                FileType = ResolveFileType(fileInfo.Extension),
                AddedAt = DateTime.Now,
                IsSelected = true
            };
        }

        public List<CxDocumentRule> CreateDefaultRules()
        {
            return new List<CxDocumentRule>
            {
                new CxDocumentRule
                {
                    Name = "Normalizar nome do arquivo",
                    Description = "Padroniza o nome do arquivo removendo caracteres inválidos.",
                    RuleType = ECxDocumentRuleType.NormalizeFileName,
                    Enabled = true,
                    Order = 1
                },
                new CxDocumentRule
                {
                    Name = "Remover espaços duplicados",
                    Description = "Remove espaços duplicados no conteúdo textual quando aplicável.",
                    RuleType = ECxDocumentRuleType.RemoveExtraSpaces,
                    Enabled = true,
                    Order = 2
                },
                new CxDocumentRule
                {
                    Name = "Converter para PDF",
                    Description = "Gera uma saída final em PDF quando selecionado.",
                    RuleType = ECxDocumentRuleType.ConvertToPdf,
                    Enabled = false,
                    Order = 3
                }
            };
        }

        public ECxDocumentFileType ResolveFileType(string extension)
        {
            string ext = extension.ToLower().TrimStart('.');

            return ext switch
            {
                "pdf" => ECxDocumentFileType.Pdf,
                "doc" or "docx" => ECxDocumentFileType.Word,
                "xls" or "xlsx" => ECxDocumentFileType.Excel,
                "ppt" or "pptx" => ECxDocumentFileType.PowerPoint,
                "txt" => ECxDocumentFileType.Text,
                "csv" => ECxDocumentFileType.Csv,
                "json" => ECxDocumentFileType.Json,
                "xml" => ECxDocumentFileType.Xml,
                "png" or "jpg" or "jpeg" or "webp" => ECxDocumentFileType.Image,
                "html" or "htm" => ECxDocumentFileType.Html,
                "md" => ECxDocumentFileType.Markdown,
                _ => ECxDocumentFileType.Unknown
            };
        }
    }
}
