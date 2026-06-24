using Cortex.Studio.Documents.Config;
using Cortex.Studio.Documents.Models;
using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Cortex.Studio.Documents.Services
{
    public class CxDocumentJobPresetService
    {
        private readonly List<CxDocumentJobPreset> _presets = new();

        public CxDocumentJobPresetService()
        {
            LoadDefaultPresets();
        }

        public IReadOnlyList<CxDocumentJobPreset> Presets => _presets;

        public List<CxDocumentJobPreset> GetAll()
        {
            return _presets.ToList();
        }

        public List<CxDocumentJobPreset> Search(string search, string category = "Todas")
        {
            IEnumerable<CxDocumentJobPreset> query = _presets;

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    x.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    x.Description.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    x.Category.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(category) && category != "Todas")
                query = query.Where(x => x.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

            return query
                .OrderBy(x => x.Category)
                .ThenBy(x => x.Name)
                .ToList();
        }

        public List<string> GetCategories()
        {
            return _presets
                .Select(x => x.Category)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(x => x)
                .ToList();
        }

        public CxDocumentJobPreset? GetById(string id)
        {
            return _presets.FirstOrDefault(x => x.Id == id);
        }

        public void Add(CxDocumentJobPreset preset)
        {
            if (_presets.Any(x => x.Id == preset.Id))
                return;

            _presets.Add(preset);
        }

        public void Remove(string id)
        {
            CxDocumentJobPreset? preset = GetById(id);

            if (preset != null)
                _presets.Remove(preset);
        }

        private void LoadDefaultPresets()
        {
            _presets.Clear();

            _presets.Add(CreateWordToPdfPreset());
            _presets.Add(CreateNormalizeContractsPreset());
            _presets.Add(CreateMergePdfPreset());
            _presets.Add(CreateExtractTextForAiPreset());
            _presets.Add(CreateBackupPreparationPreset());
            _presets.Add(CreateAbntFormatPreset());
        }

        private CxDocumentJobPreset CreateWordToPdfPreset()
        {
            return new CxDocumentJobPreset
            {
                Name = "Converter Word para PDF",
                Description = "Converte arquivos Word para PDF mantendo a formatação.",
                IconText = "📘",
                Category = "Conversão",
                OperationType = ECxDocumentOperationType.Convert,
                OutputFormat = ECxDocumentOutputFormat.Pdf,
                KeepOriginalFiles = true,
                SaveHistory = true,
                Rules = new List<CxDocumentRule>
                {
                    new CxDocumentRule
                    {
                        Name = "Converter para PDF",
                        Description = "Converte o documento final para PDF.",
                        RuleType = ECxDocumentRuleType.ConvertToPdf,
                        Enabled = true,
                        Order = 1,
                        Parameters = new Dictionary<string, string>
                        {
                            ["quality"] = "high",
                            ["preserveLayout"] = "true"
                        }
                    }
                }
            };
        }

        private CxDocumentJobPreset CreateNormalizeContractsPreset()
        {
            return new CxDocumentJobPreset
            {
                Name = "Normalizar Contratos",
                Description = "Padroniza nomes, espaços e estrutura de documentos contratuais.",
                IconText = "🧹",
                Category = "Normalização",
                OperationType = ECxDocumentOperationType.Normalize,
                OutputFormat = ECxDocumentOutputFormat.Pdf,
                KeepOriginalFiles = true,
                SaveHistory = true,
                Rules = new List<CxDocumentRule>
                {
                    new CxDocumentRule
                    {
                        Name = "Normalizar nome do arquivo",
                        Description = "Remove acentos, espaços duplicados e caracteres especiais no nome.",
                        RuleType = ECxDocumentRuleType.NormalizeFileName,
                        Enabled = true,
                        Order = 1,
                        Parameters = new Dictionary<string, string>
                        {
                            ["removeAccents"] = "true",
                            ["replaceSpacesWith"] = "_",
                            ["toLowerCase"] = "true",
                            ["removeSpecialCharacters"] = "true"
                        }
                    },
                    new CxDocumentRule
                    {
                        Name = "Remover espaços duplicados",
                        Description = "Remove espaços duplicados do conteúdo textual.",
                        RuleType = ECxDocumentRuleType.RemoveExtraSpaces,
                        Enabled = true,
                        Order = 2,
                        Parameters = new Dictionary<string, string>
                        {
                            ["trimLines"] = "true",
                            ["collapseMultipleSpaces"] = "true"
                        }
                    },
                    new CxDocumentRule
                    {
                        Name = "Converter para PDF",
                        Description = "Gera uma saída final em PDF.",
                        RuleType = ECxDocumentRuleType.ConvertToPdf,
                        Enabled = true,
                        Order = 3,
                        Parameters = new Dictionary<string, string>
                        {
                            ["quality"] = "high",
                            ["preserveLayout"] = "true"
                        }
                    }
                }
            };
        }

        private CxDocumentJobPreset CreateMergePdfPreset()
        {
            return new CxDocumentJobPreset
            {
                Name = "Unir PDFs",
                Description = "Agrupa vários PDFs em um único arquivo final.",
                IconText = "🧩",
                Category = "PDF",
                OperationType = ECxDocumentOperationType.Merge,
                OutputFormat = ECxDocumentOutputFormat.Pdf,
                KeepOriginalFiles = true,
                SaveHistory = true,
                Rules = new List<CxDocumentRule>
                {
                    new CxDocumentRule
                    {
                        Name = "Normalizar nome do arquivo final",
                        Description = "Padroniza o nome do PDF final.",
                        RuleType = ECxDocumentRuleType.NormalizeFileName,
                        Enabled = true,
                        Order = 1,
                        Parameters = new Dictionary<string, string>
                        {
                            ["outputFileName"] = "documentos_unificados",
                            ["replaceSpacesWith"] = "_",
                            ["toLowerCase"] = "true"
                        }
                    }
                }
            };
        }

        private CxDocumentJobPreset CreateExtractTextForAiPreset()
        {
            return new CxDocumentJobPreset
            {
                Name = "Extrair Texto para IA",
                Description = "Extrai texto de documentos para uso com automações e IA.",
                IconText = "🤖",
                Category = "IA",
                OperationType = ECxDocumentOperationType.ExtractPages,
                OutputFormat = ECxDocumentOutputFormat.Txt,
                KeepOriginalFiles = true,
                SaveHistory = true,
                Rules = new List<CxDocumentRule>
                {
                    new CxDocumentRule
                    {
                        Name = "Extrair texto",
                        Description = "Extrai o conteúdo textual do documento.",
                        RuleType = ECxDocumentRuleType.ExtractText,
                        Enabled = true,
                        Order = 1,
                        Parameters = new Dictionary<string, string>
                        {
                            ["includePageBreaks"] = "true",
                            ["includeMetadata"] = "true"
                        }
                    },
                    new CxDocumentRule
                    {
                        Name = "Corrigir encoding",
                        Description = "Tenta corrigir caracteres quebrados no texto final.",
                        RuleType = ECxDocumentRuleType.FixEncoding,
                        Enabled = true,
                        Order = 2,
                        Parameters = new Dictionary<string, string>
                        {
                            ["targetEncoding"] = "utf-8"
                        }
                    }
                }
            };
        }

        private CxDocumentJobPreset CreateBackupPreparationPreset()
        {
            return new CxDocumentJobPreset
            {
                Name = "Preparar para Backup",
                Description = "Normaliza nomes e estrutura antes de arquivar documentos.",
                IconText = "🗄️",
                Category = "Organização",
                OperationType = ECxDocumentOperationType.Normalize,
                OutputFormat = ECxDocumentOutputFormat.SameAsOriginal,
                KeepOriginalFiles = true,
                SaveHistory = true,
                Rules = new List<CxDocumentRule>
                {
                    new CxDocumentRule
                    {
                        Name = "Normalizar nome do arquivo",
                        Description = "Padroniza o nome para armazenamento.",
                        RuleType = ECxDocumentRuleType.NormalizeFileName,
                        Enabled = true,
                        Order = 1,
                        Parameters = new Dictionary<string, string>
                        {
                            ["removeAccents"] = "true",
                            ["replaceSpacesWith"] = "_",
                            ["toLowerCase"] = "true",
                            ["removeSpecialCharacters"] = "true",
                            ["prefixWithDate"] = "true"
                        }
                    }
                }
            };
        }

        private CxDocumentJobPreset CreateAbntFormatPreset()
        {
            return new CxDocumentJobPreset
            {
                Name = "Padrão ABNT Completo (Nomes e Diagramação)",
                Description = "Formata nomes (AUTOR - TIPO - ANO) e re-diagrama documentos Word com fontes, margens, sumário e paginação ABNT.",
                IconText = "🎓",
                Category = "Acadêmico",
                OperationType = ECxDocumentOperationType.Normalize,
                OutputFormat = ECxDocumentOutputFormat.SameAsOriginal,
                KeepOriginalFiles = true,
                SaveHistory = true,
                Rules = new List<CxDocumentRule>
                {
                    // Regra de Nome
                    new CxDocumentRule
                    {
                        Order = 1,
                        Name = "Nome Padrão Acadêmico",
                        RuleType = ECxDocumentRuleType.AbntFileName,
                        Enabled = true,
                        Parameters = new Dictionary<string, string>
                        {
                            { "WorkType", "TCC" },
                            { "Author", "Pedro Alves" }
                        }
                    },
                    // Regra de Diagramação Profunda
                    new CxDocumentRule
                    {
                        Order = 2,
                        Name = "Formatação Interna ABNT",
                        RuleType = ECxDocumentRuleType.FormatAbntDocxContent,
                        Enabled = true,
                        Parameters = new Dictionary<string, string>
                        {
                            { "AllowedExtensions", ".docx,.doc" },
                            { "FontFamily", "Arial" },
                            { "FontSize", "12" },
                            { "GenerateIndex", "true" },
                            { "PageNumbers", "true" }
                        }
                    }
                }
            };
        }

    }
}
