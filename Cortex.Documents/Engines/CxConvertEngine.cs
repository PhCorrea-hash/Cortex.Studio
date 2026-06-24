using Cortex.Studio.Documents.Config;
using Cortex.Studio.Documents.Models;
using Newtonsoft.Json;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using Word = Microsoft.Office.Interop.Word;
using Excel = Microsoft.Office.Interop.Excel;
using PowerPoint = Microsoft.Office.Interop.PowerPoint;

namespace Cortex.Studio.Documents.Engines
{
    public class CxConvertEngine : ICxDocumentEngine
    {
        public async Task<CxDocumentJobResult> ExecuteAsync(CxDocumentJobConfig config, Action<string> onLog, CancellationToken cancellationToken)
        {
            var result = new CxDocumentJobResult { TotalFiles = config.Files.Count, ProcessedFiles = 0, FailedFiles = 0, Status = Global.Enums.ECxDocumentJobStatus.Pending };
            string targetFormat = config.OutputFormat.ToString().ToLower();

            onLog?.Invoke($"[CONVERT] Iniciando engine multiplataforma. Alvo: {targetFormat.ToUpper()}.");

            if (!Directory.Exists(config.OutputFolderPath)) Directory.CreateDirectory(config.OutputFolderPath);

            foreach (var file in config.Files)
            {
                cancellationToken.ThrowIfCancellationRequested();
                string sourceExt = Path.GetExtension(file.OriginalPath).ToLower().Replace(".", "");
                string baseName = Path.GetFileNameWithoutExtension(file.OriginalPath);

                // Se a opção for SameAsOriginal, o targetFormat vira o próprio sourceExt
                string actualTargetFormat = targetFormat == "sameasoriginal" ? sourceExt : targetFormat;
                string outputFile = Path.Combine(config.OutputFolderPath, $"{baseName}.{actualTargetFormat}");

                try
                {
                    if (sourceExt == actualTargetFormat)
                    {
                        File.Copy(file.OriginalPath, outputFile, true);
                    }
                    else
                    {
                        // ROTEAMENTO PRINCIPAL DE CONVERSÕES
                        await RouteConversionAsync(sourceExt, actualTargetFormat, file.OriginalPath, outputFile, cancellationToken);
                    }

                    if (!config.KeepOriginalFiles && file.OriginalPath != outputFile)
                        File.Delete(file.OriginalPath);

                    result.ProcessedFiles++;
                    onLog?.Invoke($"[CONVERT] Sucesso: {baseName}.{sourceExt} -> {actualTargetFormat.ToUpper()}");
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

        private async Task RouteConversionAsync(string source, string target, string input, string output, CancellationToken token)
        {
            // --- DESTINO: PDF ---
            if (target == "pdf")
            {
                if (source == "txt" || source == "csv") await ConvertTextToPdfAsync(input, output, token);
                else if (source == "docx") await ConvertOfficeToPdfAsync(input, output, "word", token);
                else if (source == "xlsx") await ConvertOfficeToPdfAsync(input, output, "excel", token);
                else if (source == "pptx") await ConvertOfficeToPdfAsync(input, output, "powerpoint", token);
                else if (source == "png" || source == "jpg" || source == "jpeg") await ConvertImageToPdfAsync(input, output, token);
                else throw new NotSupportedException($"De {source} para PDF não suportado.");
            }
            // --- DESTINO: WORD (DOCX) ---
            else if (target == "docx")
            {
                if (source == "pdf") await ConvertPdfToDocxAsync(input, output, token);
                else if (source == "txt" || source == "md" || source == "html") await ConvertTextToDocxAsync(input, output, token);
                else throw new NotSupportedException($"De {source} para DOCX não suportado.");
            }
            // --- DESTINO: EXCEL (XLSX) ---
            else if (target == "xlsx")
            {
                if (source == "csv") await ConvertCsvToXlsxAsync(input, output, token);
                else throw new NotSupportedException($"De {source} para XLSX não suportado.");
            }
            // --- DESTINO: POWERPOINT (PPTX) ---
            // Criar PPTX do zero exige engines complexas (OpenXML), mantemos restrito a Office nativo por enquanto
            else if (target == "pptx") throw new NotSupportedException("Conversão reversa para PPTX exige formatação manual avançada.");

            // --- DESTINO: TEXTO (TXT, CSV, MD, HTML) ---
            else if (target == "txt")
            {
                if (source == "docx") await ConvertDocxToTextFormatAsync(input, output, Word.WdSaveFormat.wdFormatText, token);
                else if (source == "html") await ConvertHtmlToTxtAsync(input, output, token);
                else File.Copy(input, output, true); // Fallback para ler Json/Csv/MD como texto puro
            }
            else if (target == "csv")
            {
                if (source == "xlsx") await ConvertXlsxToCsvAsync(input, output, token);
                else if (source == "json") await ConvertJsonToCsvAsync(input, output, token);
                else throw new NotSupportedException($"De {source} para CSV não suportado.");
            }
            else if (target == "html")
            {
                if (source == "docx") await ConvertDocxToTextFormatAsync(input, output, Word.WdSaveFormat.wdFormatHTML, token);
                else if (source == "md") await ConvertMarkdownToHtmlAsync(input, output, token);
                else throw new NotSupportedException($"De {source} para HTML não suportado.");
            }
            // --- DESTINO: DADOS (JSON, XML) ---
            else if (target == "json")
            {
                if (source == "xml") await ConvertXmlToJsonAsync(input, output, token);
                else if (source == "csv") await ConvertCsvToJsonAsync(input, output, token);
                else throw new NotSupportedException($"De {source} para JSON não suportado.");
            }
            else if (target == "xml")
            {
                if (source == "json") await ConvertJsonToXmlAsync(input, output, token);
                else throw new NotSupportedException($"De {source} para XML não suportado.");
            }
            // --- DESTINO: IMAGENS (PNG, JPG) ---
            else if (target == "png" || target == "jpg" || target == "jpeg")
            {
                if (source == "png" || source == "jpg" || source == "jpeg" || source == "bmp")
                    await ConvertImageFormatAsync(input, output, target, token);
                else if (source == "pptx")
                    await ConvertPptxToImagesAsync(input, output, target, token);
                else throw new NotSupportedException($"De {source} para {target} não suportado diretamente.");
            }
            else
            {
                throw new NotSupportedException($"Formato alvo '{target}' desconhecido.");
            }
        }

        #region Conversores PDF & Office Interop

        private async Task ConvertOfficeToPdfAsync(string inputPath, string outputPath, string officeApp, CancellationToken token)
        {
            await Task.Run(() =>
            {
                object missing = System.Reflection.Missing.Value;
                object inputObj = inputPath;

                if (officeApp == "word")
                {
                    Word.Application app = new Word.Application { Visible = false, ScreenUpdating = false };
                    Word.Document doc = null;
                    try
                    {
                        doc = app.Documents.Open(ref inputObj, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);
                        doc.ExportAsFixedFormat(outputPath, Word.WdExportFormat.wdExportFormatPDF);
                    }
                    finally
                    {
                        if (doc != null) { object save = Word.WdSaveOptions.wdDoNotSaveChanges; doc.Close(ref save, ref missing, ref missing); System.Runtime.InteropServices.Marshal.ReleaseComObject(doc); }
                        if (app != null) { app.Quit(); System.Runtime.InteropServices.Marshal.ReleaseComObject(app); }
                    }
                }
                else if (officeApp == "excel")
                {
                    Excel.Application app = new Excel.Application { Visible = false, ScreenUpdating = false, DisplayAlerts = false };
                    Excel.Workbook wb = null;
                    try
                    {
                        wb = app.Workbooks.Open(inputPath);
                        wb.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, outputPath);
                    }
                    finally
                    {
                        if (wb != null) { wb.Close(false); System.Runtime.InteropServices.Marshal.ReleaseComObject(wb); }
                        if (app != null) { app.Quit(); System.Runtime.InteropServices.Marshal.ReleaseComObject(app); }
                    }
                }
                else if (officeApp == "powerpoint")
                {
                    PowerPoint.Application app = new PowerPoint.Application(); // PPT Interop exige app instanciada de forma diferente
                    PowerPoint.Presentation ppt = null;
                    try
                    {
                        ppt = app.Presentations.Open(inputPath, Microsoft.Office.Core.MsoTriState.msoTrue, Microsoft.Office.Core.MsoTriState.msoFalse, Microsoft.Office.Core.MsoTriState.msoFalse);
                        ppt.SaveAs(outputPath, PowerPoint.PpSaveAsFileType.ppSaveAsPDF);
                    }
                    finally
                    {
                        if (ppt != null) { ppt.Close(); System.Runtime.InteropServices.Marshal.ReleaseComObject(ppt); }
                        if (app != null) { app.Quit(); System.Runtime.InteropServices.Marshal.ReleaseComObject(app); }
                    }
                }
            }, token);
        }

        private async Task ConvertPdfToDocxAsync(string inputPath, string outputPath, CancellationToken token)
        {
            await Task.Run(() =>
            {
                Word.Application app = new Word.Application { Visible = false, ScreenUpdating = false, DisplayAlerts = Word.WdAlertLevel.wdAlertsNone };
                Word.Document doc = null;
                try
                {
                    object missing = System.Reflection.Missing.Value;
                    object inputObj = inputPath;
                    object confirmConversions = false;

                    doc = app.Documents.Open(ref inputObj, ref confirmConversions, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);

                    object outputObj = outputPath;
                    object fileFormat = Word.WdSaveFormat.wdFormatXMLDocument;

                    doc.SaveAs2(ref outputObj, ref fileFormat, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);
                }
                finally
                {
                    if (doc != null) { object save = Word.WdSaveOptions.wdDoNotSaveChanges; object missing = System.Reflection.Missing.Value; doc.Close(ref save, ref missing, ref missing); System.Runtime.InteropServices.Marshal.ReleaseComObject(doc); }
                    if (app != null) { app.Quit(); System.Runtime.InteropServices.Marshal.ReleaseComObject(app); }
                }
            }, token);
        }

        private async Task ConvertDocxToTextFormatAsync(string inputPath, string outputPath, Word.WdSaveFormat format, CancellationToken token)
        {
            await Task.Run(() =>
            {
                Word.Application app = new Word.Application { Visible = false, ScreenUpdating = false, DisplayAlerts = Word.WdAlertLevel.wdAlertsNone };
                Word.Document doc = null;
                try
                {
                    object missing = System.Reflection.Missing.Value;
                    object inputObj = inputPath;
                    doc = app.Documents.Open(ref inputObj, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);

                    object outputObj = outputPath;
                    object formatObj = format;
                    doc.SaveAs2(ref outputObj, ref formatObj, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);
                }
                finally
                {
                    if (doc != null) { object save = Word.WdSaveOptions.wdDoNotSaveChanges; object missing = System.Reflection.Missing.Value; doc.Close(ref save, ref missing, ref missing); System.Runtime.InteropServices.Marshal.ReleaseComObject(doc); }
                    if (app != null) { app.Quit(); System.Runtime.InteropServices.Marshal.ReleaseComObject(app); }
                }
            }, token);
        }

        #endregion

        #region Conversores de Dados (JSON, CSV, XML)

        private async Task ConvertCsvToJsonAsync(string inputPath, string outputPath, CancellationToken token)
        {
            await Task.Run(() =>
            {
                var lines = File.ReadAllLines(inputPath, Encoding.UTF8);
                if (lines.Length == 0) return;

                string[] headers = lines[0].Split(';', ',');
                var listObj = new List<Dictionary<string, string>>();

                for (int i = 1; i < lines.Length; i++)
                {
                    string[] values = lines[i].Split(';', ',');
                    var dict = new Dictionary<string, string>();
                    for (int j = 0; j < headers.Length && j < values.Length; j++)
                    {
                        dict[headers[j].Trim()] = values[j].Trim();
                    }
                    listObj.Add(dict);
                }

                File.WriteAllText(outputPath, JsonConvert.SerializeObject(listObj, Newtonsoft.Json.Formatting.Indented));
            }, token);
        }

        private async Task ConvertJsonToCsvAsync(string inputPath, string outputPath, CancellationToken token)
        {
            await Task.Run(() =>
            {
                string json = File.ReadAllText(inputPath);
                var listObj = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(json);

                if (listObj != null && listObj.Count > 0)
                {
                    var headers = listObj[0].Keys.ToList();
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine(string.Join(";", headers));

                    foreach (var dict in listObj)
                    {
                        var values = headers.Select(h => dict.ContainsKey(h) ? dict[h] : "").ToArray();
                        sb.AppendLine(string.Join(";", values));
                    }
                    File.WriteAllText(outputPath, sb.ToString(), Encoding.UTF8);
                }
            }, token);
        }

        private async Task ConvertXmlToJsonAsync(string inputPath, string outputPath, CancellationToken token)
        {
            await Task.Run(() =>
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(inputPath);
                string json = JsonConvert.SerializeXmlNode(doc, Newtonsoft.Json.Formatting.Indented);
                File.WriteAllText(outputPath, json);
            }, token);
        }

        private async Task ConvertJsonToXmlAsync(string inputPath, string outputPath, CancellationToken token)
        {
            await Task.Run(() =>
            {
                string json = File.ReadAllText(inputPath);
                // Adiciona um nó raiz genérico para garantir que o XML seja válido
                XmlDocument doc = JsonConvert.DeserializeXmlNode($"{{\"Root\":{json}}}");
                doc.Save(outputPath);
            }, token);
        }

        #endregion

        #region Conversores de Texto & Markdown

        private async Task ConvertHtmlToTxtAsync(string inputPath, string outputPath, CancellationToken token)
        {
            await Task.Run(() =>
            {
                string html = File.ReadAllText(inputPath);
                // Expressão regular simples para remover tags HTML
                string text = Regex.Replace(html, "<[^>]*>", string.Empty);
                text = System.Net.WebUtility.HtmlDecode(text); // Transforma &nbsp; em espaço, etc.
                File.WriteAllText(outputPath, text.Trim());
            }, token);
        }

        private async Task ConvertMarkdownToHtmlAsync(string inputPath, string outputPath, CancellationToken token)
        {
            await Task.Run(() =>
            {
                string md = File.ReadAllText(inputPath);
                // Conversão super básica de MD para HTML sem bibliotecas externas pesadas
                string html = md;
                html = Regex.Replace(html, @"\*\*(.+?)\*\*", "<b>$1</b>"); // Bold
                html = Regex.Replace(html, @"\*(.+?)\*", "<i>$1</i>"); // Italic
                html = Regex.Replace(html, @"### (.+)", "<h3>$1</h3>"); // H3
                html = Regex.Replace(html, @"## (.+)", "<h2>$1</h2>"); // H2
                html = Regex.Replace(html, @"# (.+)", "<h1>$1</h1>"); // H1
                html = html.Replace(Environment.NewLine, "<br/>");

                File.WriteAllText(outputPath, $"<html><body>{html}</body></html>");
            }, token);
        }

        private async Task ConvertTextToDocxAsync(string inputPath, string outputPath, CancellationToken token)
        {
            await Task.Run(() =>
            {
                Word.Application app = new Word.Application { Visible = false, ScreenUpdating = false, DisplayAlerts = Word.WdAlertLevel.wdAlertsNone };
                Word.Document doc = null;
                try
                {
                    object missing = System.Reflection.Missing.Value;
                    doc = app.Documents.Add(ref missing, ref missing, ref missing, ref missing);

                    string text = File.ReadAllText(inputPath);
                    doc.Content.Text = text;

                    object outputObj = outputPath;
                    object fileFormat = Word.WdSaveFormat.wdFormatXMLDocument;
                    doc.SaveAs2(ref outputObj, ref fileFormat, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing);
                }
                finally
                {
                    if (doc != null) { object save = Word.WdSaveOptions.wdDoNotSaveChanges; object missing = System.Reflection.Missing.Value; doc.Close(ref save, ref missing, ref missing); System.Runtime.InteropServices.Marshal.ReleaseComObject(doc); }
                    if (app != null) { app.Quit(); System.Runtime.InteropServices.Marshal.ReleaseComObject(app); }
                }
            }, token);
        }

        #endregion

        #region Conversores de Imagens e Componentes Gráficos

        private async Task ConvertTextToPdfAsync(string inputPath, string outputPath, CancellationToken token)
        {
            await Task.Run(() =>
            {
                string text = File.ReadAllText(inputPath);
                PdfDocument document = new PdfDocument();
                PdfPage page = document.AddPage();
                XGraphics gfx = XGraphics.FromPdfPage(page);
                XFont font = new XFont("Arial", 11, XFontStyle.Regular);

                // No PdfSharpCore a formatação de layout usa um objeto nativo
                var formatter = new PdfSharpCore.Drawing.Layout.XTextFormatter(gfx)
                {
                    Alignment = PdfSharpCore.Drawing.Layout.XParagraphAlignment.Left
                };

                XRect rect = new XRect(40, 40, page.Width - 80, page.Height - 80);
                formatter.DrawString(text, font, XBrushes.Black, rect);

                document.Save(outputPath);
            }, token);
        }

        private async Task ConvertImageToPdfAsync(string inputPath, string outputPath, CancellationToken token)
        {
            await Task.Run(() =>
            {
                PdfDocument document = new PdfDocument();
                PdfPage page = document.AddPage();
                XGraphics gfx = XGraphics.FromPdfPage(page);

                using (XImage img = XImage.FromFile(inputPath))
                {
                    // Ajusta a página ao tamanho da imagem
                    page.Width = img.PixelWidth;
                    page.Height = img.PixelHeight;
                    gfx.DrawImage(img, 0, 0, page.Width, page.Height);
                }

                document.Save(outputPath);
            }, token);
        }

        private async Task ConvertImageFormatAsync(string inputPath, string outputPath, string targetExt, CancellationToken token)
        {
            await Task.Run(() =>
            {
                ImageFormat format = targetExt == "png" ? ImageFormat.Png : ImageFormat.Jpeg;

                using (System.Drawing.Image img = System.Drawing.Image.FromFile(inputPath))
                {
                    img.Save(outputPath, format);
                }
            }, token);
        }

        private async Task ConvertPptxToImagesAsync(string inputPath, string outputPath, string targetExt, CancellationToken token)
        {
            await Task.Run(() =>
            {
                PowerPoint.Application app = new PowerPoint.Application();
                PowerPoint.Presentation ppt = null;
                try
                {
                    ppt = app.Presentations.Open(inputPath, Microsoft.Office.Core.MsoTriState.msoTrue, Microsoft.Office.Core.MsoTriState.msoFalse, Microsoft.Office.Core.MsoTriState.msoFalse);

                    // O PowerPoint exporta a apresentação inteira como uma PASTA de imagens.
                    // Ajustamos a saída para ser uma pasta com o nome do arquivo.
                    string outputFolder = outputPath.Replace($".{targetExt}", "");
                    if (!Directory.Exists(outputFolder)) Directory.CreateDirectory(outputFolder);

                    PowerPoint.PpShapeFormat format = targetExt == "png" ? PowerPoint.PpShapeFormat.ppShapeFormatPNG : PowerPoint.PpShapeFormat.ppShapeFormatJPG;
                    ppt.Export(outputFolder, targetExt.ToUpper());
                }
                finally
                {
                    if (ppt != null) { ppt.Close(); System.Runtime.InteropServices.Marshal.ReleaseComObject(ppt); }
                    if (app != null) { app.Quit(); System.Runtime.InteropServices.Marshal.ReleaseComObject(app); }
                }
            }, token);
        }

        private async Task ConvertXlsxToCsvAsync(string inputPath, string outputPath, CancellationToken token)
        {
            await Task.Run(() =>
            {
                Excel.Application app = new Excel.Application { Visible = false, DisplayAlerts = false };
                Excel.Workbook wb = null;
                try
                {
                    wb = app.Workbooks.Open(inputPath);
                    wb.SaveAs(outputPath, Excel.XlFileFormat.xlCSV);
                }
                finally
                {
                    if (wb != null) { wb.Close(false); System.Runtime.InteropServices.Marshal.ReleaseComObject(wb); }
                    if (app != null) { app.Quit(); System.Runtime.InteropServices.Marshal.ReleaseComObject(app); }
                }
            }, token);
        }

        private async Task ConvertCsvToXlsxAsync(string inputPath, string outputPath, CancellationToken token)
        {
            await Task.Run(() =>
            {
                Excel.Application app = new Excel.Application { Visible = false, DisplayAlerts = false };
                Excel.Workbook wb = null;
                try
                {
                    wb = app.Workbooks.Open(inputPath, Format: Excel.XlFileFormat.xlCSV);
                    wb.SaveAs(outputPath, Excel.XlFileFormat.xlOpenXMLWorkbook);
                }
                finally
                {
                    if (wb != null) { wb.Close(false); System.Runtime.InteropServices.Marshal.ReleaseComObject(wb); }
                    if (app != null) { app.Quit(); System.Runtime.InteropServices.Marshal.ReleaseComObject(app); }
                }
            }, token);
        }

        #endregion
    }
}
