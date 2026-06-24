using Cortex.Studio.BusinessObjects.Entities;
using Cortex.Studio.Global.Classes;
using Cortex.Studio.Global.Enums;
using Cortex.Studio.Global.Utils;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.CodeGenerator.Engines
{
    public static class CxTemplateActionEngine
    {
        public static void Execute(
            CxGeneratorTemplate template,
            CxProjectConfig config,
            string projectPath)
        {
            if (template == null)
                return;

            if (!template.HasAction)
                return;

            CxLogger.Info(nameof(CxTemplateActionEngine), $"Executando ações do template {template.Name}...");

            foreach (var manifest in template.Actions)
            {
                ExecuteManifest(template, config, projectPath, manifest);
            }
        }

        private static void ExecuteManifest(
            CxGeneratorTemplate template,
            CxProjectConfig config,
            string projectPath,
            CxTemplateActionManifest manifest)
        {
            if (manifest == null)
                return;

            if (manifest.Actions == null || manifest.Actions.Count == 0)
            {
                CxLogger.Info(nameof(CxTemplateActionEngine), $"Manifesto de ação sem steps: {manifest.Name}");
                return;
            }

            CxLogger.Info(nameof(CxTemplateActionEngine), $"Executando manifesto: {manifest.Name} - {manifest.Description}");

            foreach (var action in manifest.Actions)
            {
                ExecuteAction(template, config, projectPath, manifest, action);
            }
        }

        private static void ExecuteAction(
            CxGeneratorTemplate template,
            CxProjectConfig config,
            string projectPath,
            CxTemplateActionManifest manifest,
            CxTemplateActionStep action)
        {
            if (action == null)
                return;

            if (string.IsNullOrWhiteSpace(action.Type))
                return;

            if (!Enum.TryParse<ECxTemplateActionType>(action.Type, ignoreCase: true, out var actionType))
            {
                CxLogger.Info(nameof(CxTemplateActionEngine), 
                    $"Ação desconhecida no template {template.Name}, manifesto {manifest.Name}: {action.Type}"
                );
                return;
            }

            switch (actionType)
            {
                case ECxTemplateActionType.CreateFolder:
                    CreateFolder(projectPath, action);
                    break;

                case ECxTemplateActionType.WriteFile:
                    WriteFile(template, config, manifest, projectPath, action);
                    break;

                case ECxTemplateActionType.GenerateAngularPage:
                    GenerateAngularPage(template, projectPath, action);
                    break;

                case ECxTemplateActionType.GenerateCsharpClass:
                    GenerateCsharpClass(template, action);
                    break;

                case ECxTemplateActionType.GenerateCsharpPartialClass:
                    WritePartialClass(template, config, manifest, projectPath, action);
                    break;

                case ECxTemplateActionType.RunCommand:
                    RunCommand(projectPath, action);
                    break;

                case ECxTemplateActionType.RunGitCommand:
                    RunGitCommand(projectPath, action);
                    break;

                default:
                    CxLogger.Info(nameof(CxTemplateActionEngine), $"Ação ainda não implementada: {action.Type}");
                    break;
            }
        }

        private static void CreateFolder(string projectPath, CxTemplateActionStep action)
        {
            if (string.IsNullOrWhiteSpace(action.Path))
                return;

            string finalPath = ResolveProjectPath(projectPath, action.Path);

            Directory.CreateDirectory(finalPath);

            CxLogger.Info(nameof(CxTemplateActionEngine), $"Pasta criada pela ação de template: {finalPath}");
        }

        private static void WriteFile(
            CxGeneratorTemplate template,
            CxProjectConfig config,
            CxTemplateActionManifest manifest,
            string projectPath,
            CxTemplateActionStep action)
        {
            if (string.IsNullOrWhiteSpace(action.Path))
                return;

            string content = ResolveSourceContent(template, action);

            if (string.IsNullOrWhiteSpace(content))
            {
                CxLogger.Info(nameof(CxTemplateActionEngine), $"Arquivo de origem vazio ou não encontrado para ação WriteFile: {action.Source}");
                return;
            }

            content = ApplyDefaultTokens(content, config, template, manifest, action);

            string destinationPath = ResolveProjectPath(projectPath, action.Path);

            string? directory = Path.GetDirectoryName(destinationPath);

            if (!string.IsNullOrWhiteSpace(directory))
                Directory.CreateDirectory(directory);

            bool overwrite = true;

            if (action.Parameters.TryGetValue("Overwrite", out var overwriteValue))
                bool.TryParse(overwriteValue, out overwrite);

            if (File.Exists(destinationPath) && !overwrite)
            {
                CxLogger.Info(nameof(CxTemplateActionEngine), $"Arquivo já existe e não será sobrescrito: {destinationPath}");
                return;
            }

            File.WriteAllText(destinationPath, content);

            CxLogger.Info(nameof(CxTemplateActionEngine), $"Arquivo criado pela ação de template: {destinationPath}");
        }

        private static void GenerateAngularPage(
            CxGeneratorTemplate template,
            string projectPath,
            CxTemplateActionStep action)
        {
            string content = ResolveSourceContent(template, action);

            if (string.IsNullOrWhiteSpace(content))
            {
                CxLogger.Info(nameof(CxTemplateActionEngine), $"Página Angular não encontrada na ação: {action.Source}");
                return;
            }

            var page = JsonConvert.DeserializeObject<CxPageMetadata>(content);

            if (page == null)
            {
                CxLogger.Info(nameof(CxTemplateActionEngine), $"Não foi possível desserializar página Angular da ação: {action.Source}");
                return;
            }

            CxAngularFormGeneratorEngine.Generate(page, projectPath);

            CxLogger.Info(nameof(CxTemplateActionEngine), $"Página Angular gerada pela ação de template: {page.PageName}");
        }

        private static void GenerateCsharpClass(
            CxGeneratorTemplate template,
            CxTemplateActionStep action)
        {
            string content = ResolveSourceContent(template, action);

            if (string.IsNullOrWhiteSpace(content))
            {
                CxLogger.Info(nameof(CxTemplateActionEngine), $"Classe não encontrada na ação: {action.Source}");
                return;
            }

            var table = JsonConvert.DeserializeObject<CxTable>(content);

            if (table == null)
            {
                CxLogger.Info(nameof(CxTemplateActionEngine), $"Não foi possível desserializar classe da ação: {action.Source}");
                return;
            }

            CxCsharpGeneratorEngine.GenerateClass(table);

            CxLogger.Info(nameof(CxTemplateActionEngine), $"Classe C# gerada pela ação de template: {table.ClassName}");
        }

        private static void WritePartialClass(
            CxGeneratorTemplate template,
            CxProjectConfig config,
            CxTemplateActionManifest manifest,
            string projectPath,
            CxTemplateActionStep action)
        {
            if (string.IsNullOrWhiteSpace(action.Target))
            {
                CxLogger.Info(nameof(CxTemplateActionEngine), "Ação GenerateCsharpPartialClass sem Target.");
                return;
            }

            string content = ResolveSourceContent(template, action);

            if (string.IsNullOrWhiteSpace(content))
            {
                CxLogger.Info(nameof(CxTemplateActionEngine), $"Partial class não encontrada: {action.Source}");
                return;
            }

            content = ApplyDefaultTokens(content, config, template, manifest, action);

            string module = "Core";

            if (action.Parameters.TryGetValue("Module", out var moduleValue) &&
                !string.IsNullOrWhiteSpace(moduleValue))
            {
                module = moduleValue;
            }

            string businessProjectName = module.Equals("Core", StringComparison.OrdinalIgnoreCase)
                ? $"{config.ProjectName}.BusinessObjects"
                : $"{config.ProjectName}.BusinessObjects.{module}";

            string destinationFolder = Path.Combine(
                projectPath,
                "02 BusinessObjects",
                businessProjectName,
                "Classes"
            );

            Directory.CreateDirectory(destinationFolder);

            string fileName = $"{action.Target}.Actions.cs";

            if (action.Parameters.TryGetValue("FileName", out var fileNameValue) &&
                !string.IsNullOrWhiteSpace(fileNameValue))
            {
                fileName = fileNameValue;
            }

            string destinationFile = Path.Combine(destinationFolder, fileName);

            File.WriteAllText(destinationFile, content);

            CxLogger.Info(nameof(CxTemplateActionEngine), $"Partial class criada pela ação de template: {destinationFile}");
        }

        private static void RunCommand(string projectPath, CxTemplateActionStep action)
        {
            if (!action.Parameters.TryGetValue("Command", out var command))
            {
                CxLogger.Info(nameof(CxTemplateActionEngine), "Ação RunCommand sem parâmetro Command.");
                return;
            }

            action.Parameters.TryGetValue("Arguments", out var arguments);

            if (!IsCommandAllowed(command))
            {
                CxLogger.Info(nameof(CxTemplateActionEngine), $"Comando bloqueado por segurança: {command}");
                return;
            }

            string workingDirectory = projectPath;

            if (action.Parameters.TryGetValue("WorkingDirectory", out var workingDirectoryValue) &&
                !string.IsNullOrWhiteSpace(workingDirectoryValue))
            {
                workingDirectory = ResolveProjectPath(projectPath, workingDirectoryValue);
            }

            CxLogger.Info(nameof(CxTemplateActionEngine), $"Executando comando de template: {command} {arguments}");

            CxTerminal.RunCommand(nameof(CxTemplateActionEngine), command, arguments ?? string.Empty, workingDirectory);
        }

        private static void RunGitCommand(string projectPath, CxTemplateActionStep action)
        {
            if (!action.Parameters.TryGetValue("Arguments", out var arguments))
            {
                CxLogger.Info(nameof(CxTemplateActionEngine), "Ação RunGitCommand sem parâmetro Arguments.");
                return;
            }

            if (string.IsNullOrWhiteSpace(arguments))
            {
                CxLogger.Info(nameof(CxTemplateActionEngine), "Ação RunGitCommand com Arguments vazio.");
                return;
            }

            CxLogger.Info(nameof(CxTemplateActionEngine), $"Executando comando git de template: git {arguments}");

            CxTerminal.RunGitCommand(nameof(CxTemplateActionEngine), arguments, projectPath);
        }

        private static bool IsCommandAllowed(string command)
        {
            string[] allowedCommands =
            {
                "dotnet",
                "npm",
                "ng",
                "flutter",
                "git"
            };

            return allowedCommands.Any(x =>
                x.Equals(command, StringComparison.OrdinalIgnoreCase)
            );
        }

        private static string ResolveSourceContent(
            CxGeneratorTemplate template,
            CxTemplateActionStep action)
        {
            if (action.Parameters.TryGetValue("Content", out var directContent) &&
                !string.IsNullOrWhiteSpace(directContent))
            {
                return directContent;
            }

            if (string.IsNullOrWhiteSpace(action.Source))
                return string.Empty;

            string? templateDirectory = Path.GetDirectoryName(template.FilePath);

            if (string.IsNullOrWhiteSpace(templateDirectory))
                return string.Empty;

            string sourcePath = Path.Combine(templateDirectory, action.Source);

            if (!File.Exists(sourcePath))
                sourcePath = Path.Combine(templateDirectory, "Actions", action.Source);

            if (!File.Exists(sourcePath))
                return string.Empty;

            return File.ReadAllText(sourcePath);
        }

        private static string ResolveProjectPath(string projectPath, string relativePath)
        {
            string cleanPath = relativePath
                .Replace("/", Path.DirectorySeparatorChar.ToString())
                .Replace("\\", Path.DirectorySeparatorChar.ToString());

            return Path.Combine(projectPath, cleanPath);
        }

        private static string ApplyDefaultTokens(
            string content,
            CxProjectConfig config,
            CxGeneratorTemplate template,
            CxTemplateActionManifest manifest,
            CxTemplateActionStep action)
        {
            content = content.Replace("{{ProjectName}}", config.ProjectName);
            content = content.Replace("{{ProjectAlias}}", config.ProjectAlias);
            content = content.Replace("{{ProjectDescription}}", config.ProjectDescription);

            content = content.Replace("{{TemplateName}}", template.Name);
            content = content.Replace("{{TemplateDescription}}", template.Description);

            content = content.Replace("{{ActionName}}", manifest.Name);
            content = content.Replace("{{ActionDescription}}", manifest.Description);
            content = content.Replace("{{ActionVersion}}", manifest.Version.ToString());

            content = content.Replace("{{Target}}", action.Target);
            content = content.Replace("{{DateNow}}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            foreach (var parameter in action.Parameters)
            {
                content = content.Replace($"{{{{{parameter.Key}}}}}", parameter.Value);
            }

            return content;
        }
    }
}
