using Cortex.Studio.Documents.Config;
using Cortex.Studio.Documents.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Cortex.Studio.Documents.Services
{
    public class CxDocumentJobHistoryService
    {
        private readonly List<CxDocumentJobHistoryItem> _history = new();

        public IReadOnlyList<CxDocumentJobHistoryItem> History => _history;

        public CxDocumentJobHistoryItem Register(
            CxDocumentJobConfig config,
            CxDocumentJobResult result)
        {
            CxDocumentJobHistoryItem item = new CxDocumentJobHistoryItem
            {
                JobId = config.Id,
                JobName = config.JobName,
                JobDescription = config.JobDescription,
                ProjectId = config.ProjectId,
                ProjectName = config.ProjectName,
                OperationType = config.OperationType,
                OutputFormat = config.OutputFormat,
                Status = result.Status,
                TotalFiles = result.TotalFiles,
                ProcessedFiles = result.ProcessedFiles,
                FailedFiles = result.FailedFiles,
                CreatedAt = config.CreatedAt,
                StartedAt = config.StartedAt,
                FinishedAt = config.FinishedAt,
                InputFolderPath = config.InputFolderPath,
                OutputFolderPath = config.OutputFolderPath,
                JobSnapshot = CloneJob(config),
                ResultSnapshot = result,
                Logs = config.Logs.ToList()
            };

            _history.Insert(0, item);

            return item;
        }

        public void Add(CxDocumentJobHistoryItem item)
        {
            _history.Insert(0, item);
        }

        public void Remove(string id)
        {
            CxDocumentJobHistoryItem? item = _history.FirstOrDefault(x => x.Id == id);

            if (item != null)
                _history.Remove(item);
        }

        public void Clear()
        {
            _history.Clear();
        }

        public CxDocumentJobHistoryItem? GetById(string id)
        {
            return _history.FirstOrDefault(x => x.Id == id);
        }

        public List<CxDocumentJobHistoryItem> Search(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return _history.ToList();

            return _history
                .Where(x =>
                    x.JobName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    x.JobDescription.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    x.OperationType.ToString().Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    x.OutputFormat.ToString().Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.ProjectName?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false))
                .ToList();
        }

        public CxDocumentJobConfig CloneJob(CxDocumentJobConfig config)
        {
            return new CxDocumentJobConfig
            {
                Id = config.Id,
                JobName = config.JobName,
                JobDescription = config.JobDescription,
                ProjectId = config.ProjectId,
                ProjectName = config.ProjectName,
                OperationType = config.OperationType,
                OutputFormat = config.OutputFormat,
                Status = config.Status,
                InputFolderPath = config.InputFolderPath,
                OutputFolderPath = config.OutputFolderPath,
                KeepOriginalFiles = config.KeepOriginalFiles,
                OpenOutputAfterFinish = config.OpenOutputAfterFinish,
                SaveHistory = config.SaveHistory,
                UseProjectFolder = config.UseProjectFolder,
                CreatedAt = config.CreatedAt,
                StartedAt = config.StartedAt,
                FinishedAt = config.FinishedAt,
                Logs = config.Logs.ToList(),

                Files = config.Files.Select(file => new CxDocumentFile
                {
                    Id = file.Id,
                    OriginalFileName = file.OriginalFileName,
                    CurrentFileName = file.CurrentFileName,
                    OriginalPath = file.OriginalPath,
                    CurrentPath = file.CurrentPath,
                    Extension = file.Extension,
                    FileType = file.FileType,
                    SizeInBytes = file.SizeInBytes,
                    AddedAt = file.AddedAt,
                    LastProcessedAt = file.LastProcessedAt,
                    IsSelected = file.IsSelected,
                    Metadata = file.Metadata.ToDictionary(x => x.Key, x => x.Value)
                }).ToList(),

                Rules = config.Rules.Select(rule => new CxDocumentRule
                {
                    Id = rule.Id,
                    Name = rule.Name,
                    Description = rule.Description,
                    RuleType = rule.RuleType,
                    Enabled = rule.Enabled,
                    Order = rule.Order,
                    Parameters = rule.Parameters.ToDictionary(x => x.Key, x => x.Value)
                }).ToList()
            };
        }
    }
}
