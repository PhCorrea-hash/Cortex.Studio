using Cortex.Studio.Documents.Config;
using Cortex.Studio.Documents.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Word = Microsoft.Office.Interop.Word;

namespace Cortex.Studio.Documents.Engines
{
    public class CxNormalizeEngine : ICxDocumentEngine
    {
        public async Task<CxDocumentJobResult> ExecuteAsync(CxDocumentJobConfig config, Action<string> onLog, CancellationToken cancellationToken)
        {
            var result = new CxDocumentJobResult { TotalFiles = config.Files.Count, ProcessedFiles = 0, FailedFiles = 0, Status = Global.Enums.ECxDocumentJobStatus.Pending };

            onLog?.Invoke($"[NORMALIZE] Iniciando normalização dinâmica de {config.Files.Count} arquivos.");

            if (!Directory.Exists(config.OutputFolderPath))
                Directory.CreateDirectory(config.OutputFolderPath);

            var activeRules = config.Rules.Where(r => r.Enabled).OrderBy(r => r.Order).ToList();

            foreach (var file in config.Files)
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    string originalExtension = Path.GetExtension(file.OriginalPath).ToLower();
                    string currentFileName = Path.GetFileNameWithoutExtension(file.OriginalPath);
                    string currentExtension = originalExtension;

                    bool isTextBased = originalExtension == ".txt" || originalExtension == ".csv" || originalExtension == ".md" || originalExtension == ".json";
                    string textContent = isTextBased ? await File.ReadAllTextAsync(file.OriginalPath, cancellationToken) : null;

                    // O caminho de trabalho temporário, caso modifiquemos propriedades físicas do arquivo (como DOCX)
                    string workingFilePath = Path.Combine(config.OutputFolderPath, $"{currentFileName}{currentExtension}");

                    // Copia o original para a pasta de saída para começarmos a trabalhar nele sem destruir a fonte original
                    File.Copy(file.OriginalPath, workingFilePath, true);

                    foreach (var rule in activeRules)
                    {
                        if (rule.Parameters.TryGetValue("AllowedExtensions", out string allowedExts))
                        {
                            var extensions = allowedExts.Split(',').Select(e => e.Trim().ToLower());
                            if (!extensions.Contains(currentExtension))
                                continue;
                        }

                        onLog?.Invoke($"[NORMALIZE] Aplicando regra '{rule.Name}' em {currentFileName}{currentExtension}");

                        switch (rule.RuleType.ToString())
                        {
                            case "NormalizeFileName":
                                currentFileName = ApplyFileNameNormalization(currentFileName, rule.Parameters);
                                break;

                            case "AbntFileName":
                                currentFileName = ApplyAbntFileName(currentFileName, rule.Parameters);
                                break;

                            case "CleanTextContent":
                                if (isTextBased) textContent = ApplyCleanTextContent(textContent, rule.Parameters);
                                break;

                            case "FormatAbntDocxContent":
                                // Aplica a formatação profunda do Word apenas se for DOCX
                                if (currentExtension == ".docx" || currentExtension == ".doc")
                                {
                                    await ApplyAbntDocxFormattingAsync(workingFilePath, rule.Parameters, onLog, cancellationToken);
                                }
                                break;

                            default:
                                onLog?.Invoke($"[AVISO] Regra do tipo {rule.RuleType} não implementada na engine.");
                                break;
                        }
                    }

                    // Se o nome do arquivo mudou durante o processo, renomeia o arquivo físico final
                    string finalFileName = $"{currentFileName}{currentExtension}";
                    string finalOutputPath = Path.Combine(config.OutputFolderPath, finalFileName);

                    if (workingFilePath != finalOutputPath)
                    {
                        if (File.Exists(finalOutputPath)) File.Delete(finalOutputPath);
                        File.Move(workingFilePath, finalOutputPath);
                    }

                    if (isTextBased && textContent != null)
                    {
                        await File.WriteAllTextAsync(finalOutputPath, textContent, Encoding.UTF8, cancellationToken);
                    }

                    if (!config.KeepOriginalFiles && file.OriginalPath != finalOutputPath)
                        File.Delete(file.OriginalPath);

                    result.ProcessedFiles++;
                    onLog?.Invoke($"[NORMALIZE] Concluído: {finalFileName}");
                }
                catch (Exception ex)
                {
                    result.FailedFiles++;
                    onLog?.Invoke($"[ERROR] Falha em {Path.GetFileName(file.OriginalPath)}: {ex.Message}");
                }
            }

            result.Status = result.FailedFiles == 0 ? Global.Enums.ECxDocumentJobStatus.Completed : Global.Enums.ECxDocumentJobStatus.Failed;
            return result;
        }

        #region Implementação de Diagramação Interna (Word Interop)

        private async Task ApplyAbntDocxFormattingAsync(string docPath, Dictionary<string, string> parameters, Action<string> onLog, CancellationToken token)
        {
            await Task.Run(() =>
            {
                Word.Application app = new Word.Application { Visible = false, ScreenUpdating = false, DisplayAlerts = Word.WdAlertLevel.wdAlertsNone };
                Word.Document doc = null;

                try
                {
                    object missing = System.Reflection.Missing.Value;
                    object inputObj = docPath;
                    doc = app.Documents.Open(ref inputObj, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);

                    // Puxa as definições dos parâmetros (com valores padrão ABNT caso falte algo)
                    string fontName = parameters.ContainsKey("FontFamily") ? parameters["FontFamily"] : "Arial";
                    int fontSize = parameters.ContainsKey("FontSize") ? int.Parse(parameters["FontSize"]) : 12;
                    bool addToc = parameters.ContainsKey("GenerateIndex") && parameters["GenerateIndex"].ToLower() == "true";
                    bool addPageNumbers = !parameters.ContainsKey("PageNumbers") || parameters["PageNumbers"].ToLower() == "true";

                    onLog?.Invoke($"[INTEROP] Formatando texto (Fonte: {fontName} {fontSize}, Justificado, Espaçamento 1.5)...");

                    // 1. FORMATAÇÃO DO TEXTO E PARÁGRAFOS
                    var wholeDoc = doc.Content;
                    wholeDoc.Font.Name = fontName;
                    wholeDoc.Font.Size = fontSize;
                    wholeDoc.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphJustify;
                    wholeDoc.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpace1pt5;
                    wholeDoc.ParagraphFormat.SpaceBefore = 0;
                    wholeDoc.ParagraphFormat.SpaceAfter = 0;

                    // Recuo da primeira linha (1,25 cm é o padrão do Word para ABNT)
                    wholeDoc.ParagraphFormat.FirstLineIndent = app.CentimetersToPoints(1.25f);

                    // 2. CONFIGURAÇÃO DE MARGENS (Top 3, Left 3, Bottom 2, Right 2)
                    onLog?.Invoke("[INTEROP] Ajustando margens ABNT (Sup:3, Esq:3, Inf:2, Dir:2)...");
                    foreach (Word.Section section in doc.Sections)
                    {
                        section.PageSetup.TopMargin = app.CentimetersToPoints(3.0f);
                        section.PageSetup.LeftMargin = app.CentimetersToPoints(3.0f);
                        section.PageSetup.BottomMargin = app.CentimetersToPoints(2.0f);
                        section.PageSetup.RightMargin = app.CentimetersToPoints(2.0f);
                    }

                    // 3. NUMERAÇÃO DE PÁGINAS (Canto superior direito)
                    if (addPageNumbers)
                    {
                        onLog?.Invoke("[INTEROP] Inserindo paginação...");
                        foreach (Word.Section section in doc.Sections)
                        {
                            Word.HeaderFooter header = section.Headers[Word.WdHeaderFooterIndex.wdHeaderFooterPrimary];
                            header.PageNumbers.Add(Word.WdPageNumberAlignment.wdAlignPageNumberRight, true);
                            header.PageNumbers.NumberStyle = Word.WdPageNumberStyle.wdPageNumberStyleArabic;

                            // ABNT exige que a fonte do número da página seja menor (10)
                            header.Range.Font.Name = fontName;
                            header.Range.Font.Size = 10;
                        }
                    }

                    // 4. GERAÇÃO AUTOMÁTICA DE SUMÁRIO (ÍNDICE)
                    if (addToc)
                    {
                        onLog?.Invoke("[INTEROP] Gerando Sumário atualizado...");
                        // Vai para o começo do documento
                        object start = 0;
                        object end = 0;
                        Word.Range range = doc.Range(ref start, ref end);

                        // Insere uma quebra de página
                        range.InsertBreak(Word.WdBreakType.wdPageBreak);
                        range.Collapse(Word.WdCollapseDirection.wdCollapseStart);

                        // Escreve a palavra "Sumário"
                        range.Text = "SUMÁRIO\n";
                        range.Font.Bold = 1;
                        range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                        range.Collapse(Word.WdCollapseDirection.wdCollapseEnd);

                        // Cria o Sumário baseado nos estilos de Título (Heading 1, 2, 3)
                        object useHeadingStyles = true;
                        object upperHeadingLevel = 1;
                        object lowerHeadingLevel = 3;
                        doc.TablesOfContents.Add(range, ref useHeadingStyles, ref upperHeadingLevel, ref lowerHeadingLevel,
                            ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);

                        // Atualiza as páginas no índice
                        doc.TablesOfContents[1].Update();
                    }

                    doc.Save();
                }
                finally
                {
                    if (doc != null) { object save = Word.WdSaveOptions.wdDoNotSaveChanges; object miss = System.Reflection.Missing.Value; doc.Close(ref save, ref miss, ref miss); System.Runtime.InteropServices.Marshal.ReleaseComObject(doc); }
                    if (app != null) { app.Quit(); System.Runtime.InteropServices.Marshal.ReleaseComObject(app); }
                }
            }, token);
        }

        #endregion

        #region Implementação das Regras (Strategy Methods)

        private string ApplyFileNameNormalization(string fileName, Dictionary<string, string> parameters)
        {
            string result = fileName;

            // Remove acentos por padrão a menos que esteja explícito para não remover
            if (!parameters.TryGetValue("RemoveAccents", out string remAcc) || remAcc.ToLower() == "true")
                result = RemoverAcentos(result);

            // Formatação (Lowercase, Uppercase, CamelCase)
            if (parameters.TryGetValue("Casing", out string casing))
            {
                if (casing.ToLower() == "lowercase") result = result.ToLower();
                else if (casing.ToLower() == "uppercase") result = result.ToUpper();
            }

            // Substituição de espaços
            if (parameters.TryGetValue("SpaceReplacement", out string spaceRep))
            {
                result = Regex.Replace(result, @"\s+", spaceRep);
            }

            // Remove caracteres especiais
            result = Regex.Replace(result, @"[^a-zA-Z0-9\s-_]", "");

            return result.Trim();
        }

        private string ApplyAbntFileName(string fileName, Dictionary<string, string> parameters)
        {
            // Exemplo de regra focada em trabalhos acadêmicos:
            // Transforma "meu tcc finalizado silva.pdf" em "TCC - SILVA - 2026.pdf"

            string tipoTrabalho = parameters.ContainsKey("WorkType") ? parameters["WorkType"].ToUpper() : "DOC";
            string autor = parameters.ContainsKey("Author") ? parameters["Author"].ToUpper() : "AUTOR";
            string ano = parameters.ContainsKey("Year") ? parameters["Year"] : DateTime.Now.Year.ToString();

            // Retorna o padrão ABNT estrito para arquivos (TIPO - AUTOR - ANO)
            return $"{tipoTrabalho} - {autor} - {ano}";
        }

        private string ApplyCleanTextContent(string content, Dictionary<string, string> parameters)
        {
            if (string.IsNullOrWhiteSpace(content)) return content;

            // Remove quebras de linha múltiplas se parametrizado
            if (parameters.TryGetValue("RemoveExtraLines", out string remLines) && remLines.ToLower() == "true")
                content = Regex.Replace(content, @"(\r?\n\s*){2,}", Environment.NewLine);

            // Remove espaços duplos
            content = Regex.Replace(content, @"[ \t]+", " ");

            return content.Trim();
        }

        private string ApplyFindAndReplace(string content, Dictionary<string, string> parameters)
        {
            if (string.IsNullOrWhiteSpace(content)) return content;

            if (parameters.TryGetValue("Find", out string find) && parameters.TryGetValue("Replace", out string replace))
            {
                bool useRegex = parameters.ContainsKey("UseRegex") && parameters["UseRegex"].ToLower() == "true";

                if (useRegex)
                    content = Regex.Replace(content, find, replace);
                else
                    content = content.Replace(find, replace);
            }

            return content;
        }

        #endregion

        private string RemoverAcentos(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return text;
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder(capacity: normalizedString.Length);

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                    stringBuilder.Append(c);
            }
            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}
