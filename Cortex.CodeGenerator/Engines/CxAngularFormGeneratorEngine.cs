using Cortex.Studio.BusinessObjects.Entities;
using Cortex.Studio.Global.Classes;
using Cortex.Studio.Global.Classes.Session;
using Cortex.Studio.Global.Enums;
using Cortex.Studio.Global.Utils;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Cortex.Studio.CodeGenerator.Engines
{
    public static class CxAngularFormGeneratorEngine
    {
        public static void Generate(CxPageMetadata pgMeta, string pjPath = "")
        {
            var path = string.Empty;
            path = $"{pjPath}\\{pgMeta.ModuleName.ToLower()}\\{pgMeta.PageName.ToLower()}";
            if (!Directory.Exists($"{path}\\04 Web\\src\\assets")) Directory.CreateDirectory($"{path}\\04 Web\\src\\assets");

            if (!Directory.Exists($"{path}\\04 Web\\src\\assets\\formularios")) Directory.CreateDirectory($"{path}\\04 Web\\src\\assets\\formularios");

            if (!Directory.Exists($"{path}\\04 Web\\src\\assets\\formularios\\{pgMeta.ModuleName.ToLower()}")) Directory.CreateDirectory($"{path}\\04 Web\\src\\assets\\formularios\\{pgMeta.ModuleName.ToLower()}");

            var cod = JsonConvert.SerializeObject(pgMeta, Formatting.Indented);
            File.WriteAllTextAsync($"{path}.json", cod);

            var modUrl = string.Empty;
            if (string.IsNullOrEmpty(pjPath))
                modUrl = $"{pjPath}\\04 Web\\src\\app\\pages\\{pgMeta.ModuleName}";
            else
                modUrl = $"{pjPath}\\04 Web\\src\\app\\pages\\{pgMeta.ModuleName}";

            if (!Directory.Exists(modUrl)) Directory.CreateDirectory(modUrl);

            GeneratePageComponent(pgMeta, modUrl);
        }

        public static CxPageMetadata GetFormByName(string modulo, string formName)
        {
            var path = $"{PathProvider.CurrentProject}\\{modulo}\\{formName}";
            if (!File.Exists($"{path}.json")) return new CxPageMetadata();
            var cod = File.ReadAllText($"{path}.json");
            return JsonConvert.DeserializeObject<CxPageMetadata>(cod);
        }

        public static bool VerifyChanged(CxPageMetadata old, CxPageMetadata verify)
        {
            Debug.WriteLine(JsonConvert.SerializeObject(old));
            Debug.WriteLine("\n\n\n");
            Debug.WriteLine(JsonConvert.SerializeObject(verify));
            if (JsonConvert.SerializeObject(old) != JsonConvert.SerializeObject(verify)) return true;
            return false;
        }

        public static void GeneratePageComponent(CxPageMetadata pg, string modPath)
        {
            var commands = $"generate component {pg.PageName}";
            CxTerminal.RunCommand(nameof(CxAngularFormGeneratorEngine), "ng", commands, modPath);

            var tsPath = Path.Combine(modPath, pg.PageName, $"{pg.PageName}.component.ts");
            var htmlPath = Path.Combine(modPath, pg.PageName, $"{pg.PageName}.component.html");
            var cssPath = Path.Combine(modPath, pg.PageName, $"{pg.PageName}.component.css");

            if (File.Exists(tsPath))
            {
                ExtendFromBasePage(tsPath, pg.PageName);
            }

            if (File.Exists(htmlPath))
            {
                UpdateComponentHtml(htmlPath);
            }

            if (pg.UsePath)
                AddRouteToModule(modPath, pg);
        }

        private static void ExtendFromBasePage(string filePath, string pageName)
        {
            if (!File.Exists(filePath)) return;

            string content = File.ReadAllText(filePath);

            // 1. Regex para a assinatura da classe
            string classPattern = @"export class (\w+)Component \{";

            // 2. Definimos o bloco do construtor que será injetado
            // Usamos \n para garantir a quebra de linha correta
            string constructorBlock = $@"export class $1Component extends AtBasePageComponent {{
              constructor() {{
                super();
                this.pageName = '{pageName.ToLower()}';
              }}";

            // Verifica se já não foi processado para evitar duplicidade
            if (!content.Contains("extends AtBasePageComponent"))
            {
                // Substitui a abertura da classe pela nova assinatura + construtor
                content = Regex.Replace(content, classPattern, constructorBlock);

                // 3. Garante o import da BasePage no topo
                content = "import { AtBasePageComponent } from '@atlas/framework/at-base-page/at-base-page.component';\n" + content;

                File.WriteAllText(filePath, content);
                Console.WriteLine($"Estrutura da página '{pageName}' configurada com sucesso.");
            }
        }

        private static void UpdateComponentHtml(string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<div class=\"at-page-container\">");
            sb.AppendLine(" <ng-container #pageHost></ng-container>");
            sb.AppendLine("</div>");

            var content = sb.ToString();

            File.WriteAllTextAsync(filePath, content);
        }

        private static void AddRouteToModule(string modPath, CxPageMetadata page)
        {
            string routeFilePath = Path.Combine(modPath, "routes.ts");
            if (!File.Exists(routeFilePath)) return;

            string pageUpper = page.PageName.ToUpperInvariant();
            string content = File.ReadAllText(routeFilePath);
            string componentName = $"{pageUpper}Component";
            string pageLower = page.PageName.ToLower();

            // 1. Evita duplicidade (se a rota já existir, não faz nada)
            if (content.Contains($"path: '{pageLower}'")) return;

            // 2. Prepara as strings de inserção
            string importLine = $"import {{ {componentName} }} from '../{page.ModuleName}/{pageLower}/{pageLower}.component';\n";

            string routeBlock = $@"    {{
                path: '{page.Path}',
                component: {componentName}
            }},";

            // 3. Injeta o Import no topo do arquivo
            content = importLine + content;

            // 4. Injeta a rota dentro do array usando Regex
            // Procura o local exato entre o '[' e o '];'
            string pattern = @"(Routes = \[)(.*?)(\];)";
            content = Regex.Replace(content, pattern, $"$1$2\n{routeBlock}$3", RegexOptions.Singleline);

            File.WriteAllText(routeFilePath, content);
        }

        #region System Templates Actions

        public static void ActionsTemplateUsuario(CxPackageConfig userPage)
        {

        }

        #endregion

    }
}
