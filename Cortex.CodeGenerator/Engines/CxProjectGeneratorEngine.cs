using Cortex.Studio.BusinessObjects.Entities;
using Cortex.Studio.Global.Classes;
using Cortex.Studio.Global.Enums;
using Cortex.Studio.Global.Services;
using Cortex.Studio.Global.Utils;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.CodeGenerator.Engines
{
    public static class CxProjectGeneratorEngine
    {
        public static void ExecutarGeracaoFisica(CxProjectConfig config, string pjsPath, string pjPrefix)
        {
            string baseDir = pjsPath;

            string prefix = pjPrefix;

            string projectPath = Path.Combine(baseDir, $"{config.ProjectName}{prefix}");

            config.ProjectBasePath = projectPath;

            if (Directory.Exists(projectPath))
            {
                CxLogger.Error(nameof(CxProjectGeneratorEngine), "Já existe um projeto com esse nome");
                Global.Services.AppContext.Notifier?.Show("Já existe um projeto com esse nome", CxMessageType.Error);
                return;
            }

            Directory.CreateDirectory(projectPath);

            string[] raizes =
            {
                "01 Frameworks",
                "02 BusinessObjects",
                "03 WebApi",
                "04 Web",
                "05 Mobile",
                "06 Testes",
                "07 Metadata"
            };

            foreach (var r in raizes)
                Directory.CreateDirectory(Path.Combine(projectPath, r));

            string solutionPath = CreateSolution(config, projectPath, pjPrefix);

            RemoveInvalidFolderProjectsFromSolution(solutionPath);

            InitializeGitRepository(projectPath);

            DownloadGitFrameworks(config, pjsPath, pjPrefix);

            AddCortexFrameworkProjectsToSolution(projectPath, solutionPath);

            string meta = Path.Combine(projectPath, "07 Metadata");
            Directory.CreateDirectory(Path.Combine(meta, "Tables"));

            bool temWeb = config.Packages.Any(p => p.Name.Contains("Web"));
            bool temReact = config.Packages.Any(p => p.Name.Contains("React"));
            bool temFlutter = config.Packages.Any(p => p.Name.Contains("Flutter"));

            if (temWeb)
            {
                Directory.CreateDirectory(Path.Combine(meta, "Formularios", "Angular"));
                CreateAngularProject(config, pjsPath, pjPrefix);
            }

            if (temReact)
            {
                Directory.CreateDirectory(Path.Combine(meta, "Formularios", "React"));
                CreateReactProject(config, projectPath);
            }

            if (temFlutter)
            {
                Directory.CreateDirectory(Path.Combine(meta, "Formularios", "Flutter"));
                CreateFlutterProject(config, pjsPath, pjPrefix);            
            }

            CxLogger.Info(nameof(CxProjectGeneratorEngine), "Criando bibliotecas de classe...");
            CreateBusinessObjectsProjects(config, solutionPath, pjsPath, pjPrefix);

            CreateBusinessRootClass(config, pjsPath, pjPrefix);

            CxLogger.Info(nameof(CxProjectGeneratorEngine), "Criando projeto WebApi...");
            CreateWebApiProject(config, solutionPath, pjsPath, pjPrefix);

            CxLogger.Info(nameof(CxProjectGeneratorEngine), "Instalando dependências...");
            EnsureFrameworkDependencies(projectPath);

            CxLogger.Info(nameof(CxProjectGeneratorEngine), "Salvando configurações...");
            SalvarConfiguracoes(config, projectPath);

            File.WriteAllText(
                Path.Combine(projectPath, "CortexGeneratorConfigs.json"),
                JsonConvert.SerializeObject(config, Formatting.Indented)
            );

            CxLogger.Info(nameof(CxProjectGeneratorEngine), "Verificando templates...");
            VerificarTemplates(config, projectPath);

            CxLogger.Info(nameof(CxProjectGeneratorEngine), "Estrutura Cortex gerada com sucesso!");
            Global.Services.AppContext.Notifier?.Show("Estrutura Cortex gerada com sucesso!", CxMessageType.Success);

        }

        private static void RemoveInvalidFolderProjectsFromSolution(string solutionPath)
        {
            if (!File.Exists(solutionPath))
                return;

            string content = File.ReadAllText(solutionPath);

            string[] invalidFolders =
            {
                "01 Frameworks",
                "02 BusinessObjects",
                "03 WebApi",
                "04 Web",
                "05 Mobile",
                "06 Testes",
                "07 Metadata"
            };

            foreach (var folder in invalidFolders)
            {
                content = RemoveProjectBlockByName(content, folder);
            }

            File.WriteAllText(solutionPath, content);
        }

        private static string RemoveProjectBlockByName(string solutionContent, string projectName)
        {
            string startPattern = $" = \"{projectName}\",";

            int nameIndex = solutionContent.IndexOf(startPattern, StringComparison.OrdinalIgnoreCase);

            if (nameIndex < 0)
                return solutionContent;

            int projectStart = solutionContent.LastIndexOf("Project(", nameIndex, StringComparison.OrdinalIgnoreCase);

            if (projectStart < 0)
                return solutionContent;

            int projectEnd = solutionContent.IndexOf("EndProject", projectStart, StringComparison.OrdinalIgnoreCase);

            if (projectEnd < 0)
                return solutionContent;

            projectEnd += "EndProject".Length;

            while (projectEnd < solutionContent.Length &&
                   (solutionContent[projectEnd] == '\r' ||
                    solutionContent[projectEnd] == '\n'))
            {
                projectEnd++;
            }

            return solutionContent.Remove(projectStart, projectEnd - projectStart);
        }

        private static string CreateSolution(CxProjectConfig config, string projectPath, string pjPrefix)
        {
            string solutionName = $"{config.ProjectName}{pjPrefix}";
            string solutionPath = Path.Combine(projectPath, $"{solutionName}.sln");

            CxLogger.Info(nameof(CxProjectGeneratorEngine), $"Criando solution {solutionName}...");

            string arguments = $"new sln -n \"{solutionName}\" --force";

            CxTerminal.RunCommand(nameof(CxProjectGeneratorEngine), "dotnet", arguments, projectPath);

            if (!File.Exists(solutionPath))
                throw new FileNotFoundException($"A solution não foi criada: {solutionPath}");

            return solutionPath;
        }

        private static void SalvarConfiguracoes(CxProjectConfig config, string projectPath)
        {
            // 1. Salva o arquivo de configuração JSON na raiz do projeto
            string jsonPath = Path.Combine(projectPath, "CortexGeneratorConfigs.json");
            string jsonContent = JsonConvert.SerializeObject(config, Formatting.Indented);
            File.WriteAllText(jsonPath, jsonContent);

            // 2. Garante a estrutura de Metadados (Pasta 07) para cada módulo
            string metaPath = Path.Combine(projectPath, "07 Metadata");

            foreach (var mod in config.Modules)
            {
                // Pastas de Tabelas
                Directory.CreateDirectory(Path.Combine(metaPath, "Tables", mod));

                // Pastas de Formulários (Baseado nos pacotes selecionados)
                if (config.Packages.Any(p => p.Name.Contains("Web")))
                    Directory.CreateDirectory(Path.Combine(metaPath, "Formularios", "Angular", mod));

                if (config.Packages.Any(p => p.Name.Contains("Mobile")))
                    Directory.CreateDirectory(Path.Combine(metaPath, "Formularios", "React", mod));
            }
        }

        private static void EnsureFrameworkDependencies(string baseDir)
        {
            // Caminho para o Framework Angular
            //string angularFrameworkPath = Path.Combine(baseDir, "01 Frameworks", "Atlas.Web.Framework");
            //if (Directory.Exists(angularFrameworkPath) && !Directory.Exists(Path.Combine(angularFrameworkPath, "node_modules")))
            //{
            //    CxLogger.Info(nameof(CxProjectGeneratorEngine), "Restaurando dependências do Framework Angular...");
            //    CxTerminal.RunCommand(nameof(CxProjectGeneratorEngine), "cmd.exe", "/C npm install", angularFrameworkPath);
            //}

            // Caminho para o Framework Flutter (se houver um core compartilhado)
            string flutterFrameworkPath = Path.Combine(baseDir, "01 Frameworks", "Atlas.Mobile.Flutter.Framework");
            if (Directory.Exists(flutterFrameworkPath))
            {
                CxLogger.Info(nameof(CxProjectGeneratorEngine), "Restaurando dependências do Framework Flutter...");
                CxTerminal.RunCommand(nameof(CxProjectGeneratorEngine), "flutter", "pub get", flutterFrameworkPath);
            }
        }

        public static void DeleteProject(string projectPath)
        {
            if (Directory.Exists(projectPath))
            {
                CxLogger.Info(nameof(CxProjectGeneratorEngine), "Removendo projeto...");
                Directory.Delete(projectPath, true);
            }
        }

        private static string? FindFrameworkProjectCsproj(string projectPath, string projectName)
        {
            string frameworksPath = Path.Combine(projectPath, "01 Frameworks", "Cortex.Framework");

            if (!Directory.Exists(frameworksPath))
                return null;

            string[] csprojFiles = Directory.GetFiles(
                frameworksPath,
                "*.csproj",
                SearchOption.AllDirectories
            );

            return csprojFiles
                .Where(x => !x.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"))
                .Where(x => !x.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
                .FirstOrDefault(x =>
                    Path.GetFileNameWithoutExtension(x)
                        .Equals(projectName, StringComparison.OrdinalIgnoreCase)
                );
        }

        private static void AddProjectReference(string projectCsprojPath, string referenceCsprojPath)
        {
            if (!File.Exists(projectCsprojPath))
                throw new FileNotFoundException($"Projeto não encontrado: {projectCsprojPath}");

            if (!File.Exists(referenceCsprojPath))
                throw new FileNotFoundException($"Referência não encontrada: {referenceCsprojPath}");

            string arguments = $"add \"{projectCsprojPath}\" reference \"{referenceCsprojPath}\"";

            CxLogger.Info(nameof(CxProjectGeneratorEngine), $"Adicionando referência: {Path.GetFileName(projectCsprojPath)} -> {Path.GetFileName(referenceCsprojPath)}");

            CxTerminal.RunCommand(
                nameof(CxProjectGeneratorEngine),
                "dotnet",
                arguments,
                Path.GetDirectoryName(projectCsprojPath)!
            );
        }

        private static void AddBusinessObjectsFrameworkReferences(string projectPath, string targetCsprojPath)
        {
            string? cortexBusinessObjects = FindFrameworkProjectCsproj(projectPath, "Cortex.BusinessObjects");
            string? cortexData = FindFrameworkProjectCsproj(projectPath, "Cortex.Data");
            string? cortexConfiguration = FindFrameworkProjectCsproj(projectPath, "Cortex.Configuration");

            if (!string.IsNullOrWhiteSpace(cortexBusinessObjects))
                AddProjectReference(targetCsprojPath, cortexBusinessObjects);

            if (!string.IsNullOrWhiteSpace(cortexData))
                AddProjectReference(targetCsprojPath, cortexData);

            if (!string.IsNullOrWhiteSpace(cortexConfiguration))
                AddProjectReference(targetCsprojPath, cortexConfiguration);
        }

        private static void AddWebApiFrameworkReferences(string projectPath, string targetCsprojPath)
        {
            string? cortexBusinessObjects = FindFrameworkProjectCsproj(projectPath, "Cortex.BusinessObjects");
            string? cortexData = FindFrameworkProjectCsproj(projectPath, "Cortex.Data");
            string? cortexConfiguration = FindFrameworkProjectCsproj(projectPath, "Cortex.Configuration");
            string? cortexSecurity = FindFrameworkProjectCsproj(projectPath, "Cortex.Security");
            string? cortexIntegration = FindFrameworkProjectCsproj(projectPath, "Cortex.Integration");

            if (!string.IsNullOrWhiteSpace(cortexBusinessObjects))
                AddProjectReference(targetCsprojPath, cortexBusinessObjects);

            if (!string.IsNullOrWhiteSpace(cortexData))
                AddProjectReference(targetCsprojPath, cortexData);

            if (!string.IsNullOrWhiteSpace(cortexConfiguration))
                AddProjectReference(targetCsprojPath, cortexConfiguration);

            if (!string.IsNullOrWhiteSpace(cortexSecurity))
                AddProjectReference(targetCsprojPath, cortexSecurity);

            if (!string.IsNullOrWhiteSpace(cortexIntegration))
                AddProjectReference(targetCsprojPath, cortexIntegration);
        }

        private static void AddBusinessObjectsReferencesToWebApi(
        CxProjectConfig config,
        string projectPath,
        string webApiCsprojPath)
        {
            string businessObjectsRootPath = Path.Combine(projectPath, "02 BusinessObjects");

            if (!Directory.Exists(businessObjectsRootPath))
                return;

            var orderedModules = config.Modules
                .OrderByDescending(x => x.Equals("Core", StringComparison.OrdinalIgnoreCase))
                .ToList();

            foreach (var mod in orderedModules)
            {
                string businessProjectName = mod.Equals("Core", StringComparison.OrdinalIgnoreCase)
                    ? $"{config.ProjectName}.BusinessObjects"
                    : $"{config.ProjectName}.BusinessObjects.{mod}";

                string businessCsprojPath = Path.Combine(
                    businessObjectsRootPath,
                    businessProjectName,
                    $"{businessProjectName}.csproj"
                );

                if (File.Exists(businessCsprojPath))
                    AddProjectReference(webApiCsprojPath, businessCsprojPath);
            }
        }

        private static void AddCortexFrameworkProjectsToSolution(string projectPath, string solutionPath)
        {
            string frameworkRootPath = Path.Combine(projectPath, "01 Frameworks", "Cortex.Framework");

            if (!Directory.Exists(frameworkRootPath))
            {
                CxLogger.Info(nameof(CxProjectGeneratorEngine), "Pasta Cortex.Framework não encontrada em 01 Frameworks.");
                return;
            }

            string[] csprojFiles = Directory.GetFiles(
                frameworkRootPath,
                "*.csproj",
                SearchOption.AllDirectories
            )
            .Where(x => !x.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"))
            .Where(x => !x.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
            .ToArray();

            foreach (string csproj in csprojFiles)
            {
                string projectName = Path.GetFileNameWithoutExtension(csproj);

                CxLogger.Info(nameof(CxProjectGeneratorEngine), $"Adicionando projeto do framework na solution: {projectName}");

                AddProjectToSolution(solutionPath, csproj, "01 Frameworks");
            }
        }

        #region Templates

        private static void VerificarTemplates(CxProjectConfig config, string projectPath)
        {
            if (config.Templates == null || config.Templates.Count == 0)
                return;

            CxLogger.Info(nameof(CxProjectGeneratorEngine), "Gerando templates... Isso pode levar alguns minutos.");

            foreach (var template in config.Templates)
            {
                if (template.TemplateType == ECxTemplateType.Class)
                {
                    var classTemplate = JsonConvert.DeserializeObject<CxTable>(template.Content);

                    if (classTemplate != null)
                        CxCsharpGeneratorEngine.GenerateClass(classTemplate, config);
                }
                else if (template.TemplateType == ECxTemplateType.Page)
                {
                    var pageTemplate = JsonConvert.DeserializeObject<CxPageMetadata>(template.Content);

                    if (pageTemplate != null)
                        CxAngularFormGeneratorEngine.Generate(pageTemplate, projectPath);
                }

                if (template.HasAction)
                    CxTemplateActionEngine.Execute(template, config, projectPath);
            }
        }

        #endregion

        #region GitHub

        private static void InitializeGitRepository(string projectPath)
        {
            // Verifica se a pasta .git já existe para não sobrescrever
            string gitFolder = Path.Combine(projectPath, ".git");

            if (!Directory.Exists(gitFolder))
            {
                CxLogger.Info(nameof(CxProjectGeneratorEngine), "Inicializando repositório Git no projeto pai...");

                // Executa o git init na raiz do projeto
                CxTerminal.RunGitCommand(nameof(CxProjectGeneratorEngine), "init", projectPath);

                // Opcional: Criar um .gitignore inicial para não subir node_modules do workspace
                string gitIgnorePath = Path.Combine(projectPath, ".gitignore");
                if (!File.Exists(gitIgnorePath))
                {
                    File.WriteAllText(gitIgnorePath, "node_modules/\n.angular/\ndist/\n.env\n");
                }
            }
        }

        private static void DownloadGitFrameworks(CxProjectConfig config, string pjsDir, string pjPrefix)
        {
            string projectPath = Path.Combine(pjsDir, $"{config.ProjectName}{pjPrefix}");

            foreach (var pkg in config.Packages)
            {
                // O Git Submodule usa caminhos relativos à raiz do repositório pai
                string relativePath = $"01 Frameworks/{pkg.Name}";
                string targetPathFull = Path.Combine(projectPath, relativePath);

                if (!Directory.Exists(targetPathFull))
                {
                    CxLogger.Info(nameof(CxProjectGeneratorEngine), $"Adicionando Submódulo {pkg.Name}...");

                    // O comando deve rodar na RAIZ do projeto pai (projectPath)
                    // git submodule add -b [branch] [url] [caminho_relativo]
                    CxTerminal.RunGitCommand(nameof(CxProjectGeneratorEngine), 
                        $"submodule add --force -b main {pkg.PackageLink} \"{relativePath}\"",
                        projectPath
                    );
                }
                else
                {
                    CxLogger.Info(nameof(CxProjectGeneratorEngine), $"{pkg.Name} já existe como submódulo. Sincronizando...");

                    // Atualiza o submódulo para a versão mais recente do remoto
                    CxTerminal.RunGitCommand(nameof(CxProjectGeneratorEngine), "submodule update --init --recursive --remote", projectPath);

                    // Garante que o submódulo está na branch correta para edição
                    CxTerminal.RunGitCommand(nameof(CxProjectGeneratorEngine), "checkout main", targetPathFull);
                }
            }
        }

        #endregion

        #region Angular Project

        private static void CreateAngularProject(CxProjectConfig config, string pjsDir, string pjPrefix)
        {
            string projectPath = Path.Combine(pjsDir, $"{config.ProjectName}{pjPrefix}");
            string targetPath = Path.Combine(projectPath, "04 Web");

            // 1. Garante que a pasta de destino existe
            if (!Directory.Exists(targetPath))
            {
                Directory.CreateDirectory(targetPath);
            }

            // 2. Executa o comando do Angular CLI
            // --directory . força a criação na pasta atual
            // --skip-git evita conflitos se o seu ecossistema já gerencia o Git
            CxLogger.Info(nameof(CxProjectGeneratorEngine), "Criando projeto Angular... Isso pode levar alguns minutos.");
            string arguments = $"new {config.ProjectName} --directory . --style css --routing true --defaults --skip-install";

            CxTerminal.RunCommand(nameof(CxProjectGeneratorEngine), "ng", arguments, targetPath);

            //CxLogger.Info(nameof(CxProjectGeneratorEngine), "Instalando dependências (npm install)... Isso pode levar alguns minutos.");
            //CxTerminal.RunCommand(nameof(CxProjectGeneratorEngine), "cmd.exe", "/C npm install", targetPath);

            AfterCreateAngularProject(config, pjsDir, pjPrefix);
        }

        private static void AfterCreateAngularProject(CxProjectConfig config, string pjsDir, string pjPrefix)
        {
            string projectPath = Path.Combine(pjsDir, $"{config.ProjectName}{pjPrefix}");
            string targetPath = Path.Combine(projectPath, "04 Web");
            string appPath = Path.Combine(targetPath, "src", "app");
            string configPath = Path.Combine(appPath, "config");

            // 0. Salva o arquivo de configuração JSON na raiz do projeto
            string jsonPath = Path.Combine(projectPath, "Name.json");
            var packageObj = new
            {
                name = "atlas-ecosystem",
                @private = true,
                workspaces = new[] {
                    "01 Frameworks/Atlas.Web.Framework",
                    "04 Web"
                }
            };

            string jsonContent = JsonConvert.SerializeObject(packageObj, Formatting.Indented);
            File.WriteAllText(jsonPath, jsonContent);

            CxLogger.Info(nameof(CxProjectGeneratorEngine), "Instalando dependências (npm install)... Isso pode levar alguns minutos.");
            CxTerminal.RunCommand(nameof(CxProjectGeneratorEngine), "cmd.exe", "/C npm install", projectPath);

            if (Directory.Exists(appPath))
            {
                // 1. Criar estrutura de pastas
                Directory.CreateDirectory(Path.Combine(appPath, "consts"));
                Directory.CreateDirectory(Path.Combine(appPath, "pages"));

                CxLogger.Info(nameof(CxProjectGeneratorEngine), "Crinado arquivos de rotas...");
                foreach (var mod in config.Modules)
                {
                    var modPath = $"{appPath}\\pages\\{mod}";
                    CreatePageModule(modPath, mod);
                }

                // 2. Limpar o HTML
                string htmlPath = Path.Combine(appPath, "app.component.html");
                File.WriteAllText(htmlPath, "<router-outlet></router-outlet>");

                // 3. Criar pasta de configuração da framework
                Directory.CreateDirectory(configPath);

                // 4. Gerar o arquivo de configuração customizado
                CxLogger.Info(nameof(CxProjectGeneratorEngine), "Gerando arquivo de configuração...");
                string frameworkConfigContent = $@"export const CxFrameworkConfig = {{
                    projectName: '{config.ProjectName}',
                    prefix: '{pjPrefix}',
                    apiUrl: 'http://localhost:5000/api',
                    production: false,
                    version: '1.0.0'
                }};";
                File.WriteAllText(Path.Combine(configPath, "app-config.ts"), frameworkConfigContent);

                // 5. Atualizar o bootstrap para ler essa config
                CxLogger.Info(nameof(CxProjectGeneratorEngine), "Atualizando bootstrap...");
                UpdateAppConfigBootstrap(appPath);

                // 6. Atualizar o app.component.ts (Imports e Standalone)
                CxLogger.Info(nameof(CxProjectGeneratorEngine), "Atualizando app.component.ts...");
                UpdateAppComponentTs(appPath);

                // 7. Atualizar o app.routes.ts
                CxLogger.Info(nameof(CxProjectGeneratorEngine), "Atualizando app.routes.ts...");
                UpdateMainAppRoutes(appPath, config.Modules);

                // 8. Atualizar o tsconfig
                CxLogger.Info(nameof(CxProjectGeneratorEngine), "Atualizando tsconfig...");
                UpdateTsConfig(targetPath);

                // 9. Gerar o componente home
                CxLogger.Info(nameof(CxProjectGeneratorEngine), "Gerando componente home...");
                var homePage = new CxPageMetadata
                {
                    Version = 1,
                    PageName = "home",
                    ModuleName = "Core",
                    Root = new CxRootNode
                    {
                        Children = new List<CxComponentMetadata>()
                        {

                        }
                    }
                };
                CxAngularFormGeneratorEngine.Generate(homePage, projectPath);

            }
        }

        private static void UpdateAppComponentTs(string appPath)
        {
            string tsPath = Path.Combine(appPath, "app.component.ts");
            if (!File.Exists(tsPath)) return;

            string content = @"import { Component } from '@angular/core';
            import { CommonModule } from '@angular/common';
            import { RouterOutlet } from '@angular/router';

            @Component({
              selector: 'app-root',
              standalone: true,
              imports: [CommonModule, RouterOutlet],
              templateUrl: './app.component.html',
              styleUrls: ['./app.component.css']
            })
            export class AppComponent {
              title = 'web-app';
            }";

            File.WriteAllText(tsPath, content);
        }

        private static void UpdateAppConfigBootstrap(string appPath)
        {
            string configBootstrapPath = Path.Combine(appPath, "app.config.ts");

            // Se o arquivo não existir (versões antigas), ele pode estar no main.ts
            if (!File.Exists(configBootstrapPath)) return;

            string content = @"import { ApplicationConfig } from '@angular/core';
            import { provideRouter } from '@angular/router';
            import { routes } from './app.routes';
            import { CxFrameworkConfig } from './config/app-config';

            export const appConfig: ApplicationConfig = {
              providers: [
                provideRouter(routes),
                // Aqui você registra sua config no DI do Angular se quiser usar via construtor
                { provide: 'APP_CONFIG', useValue: CxFrameworkConfig }
              ]
            };";

            File.WriteAllText(configBootstrapPath, content);
        }

        private static void UpdateMainAppRoutes(string appPath, List<string> modules)
        {
            string mainRoutesPath = Path.Combine(appPath, "app.routes.ts");

            var sb = new StringBuilder();
            sb.AppendLine("import { Routes } from '@angular/router';");
            foreach (var mod in modules.Where(x => x != "Core"))
            {
                sb.AppendLine($"import {{ {mod.ToLower()}Routes }} from './pages/{mod}/routes';");
            }
            sb.AppendLine();
            sb.AppendLine("export const routes: Routes = [");

            foreach (var mod in modules.Where(x => x != "Core"))
            {
                sb.AppendLine($"...{mod.ToLower()}Routes,");
            }

            sb.AppendLine("  { path: '', redirectTo: 'home', pathMatch: 'full' }");
            sb.AppendLine("];");

            File.WriteAllText(mainRoutesPath, sb.ToString());
        }

        private static void CreatePageModule(string modPath, string modName)
        {
            if (!Directory.Exists(modPath)) Directory.CreateDirectory(modPath);

            string routeFilePath = Path.Combine(modPath, "routes.ts");

            var sb = new StringBuilder();
            sb.AppendLine("import { Routes } from '@angular/router';");
            sb.AppendLine();
            sb.AppendLine($"export const {modName.ToLower()}Routes: Routes = [");
            sb.AppendLine("];");

            File.WriteAllText(routeFilePath, sb.ToString());
        }

        private static void UpdateTsConfig(string targetPath)
        {
            string tsConfigPath = Path.Combine(targetPath, "tsconfig.json");

            // Usamos uma string verbatim para manter a formatação exata que funcionou para você
            string content = @"{
              ""compileOnSave"": false,
              ""compilerOptions"": {
                //""outDir"": ""./dist/out-tsc"",
                ""strict"": true,
                ""noImplicitOverride"": true,
                ""noPropertyAccessFromIndexSignature"": true,
                ""noImplicitReturns"": true,
                ""noFallthroughCasesInSwitch"": true,
                ""skipLibCheck"": true,
                ""isolatedModules"": true,
                ""esModuleInterop"": true,
                ""experimentalDecorators"": true,
                ""moduleResolution"": ""bundler"",
                ""importHelpers"": true,
                ""target"": ""ES2022"",
                ""module"": ""ES2022"",
   
                ""paths"": {
                  ""@atlas/framework/*"": [
                    ""./../01 Frameworks/Atlas.Web.Framework/src/shared/atlas/*""
                  ]
                }
              },
              ""angularCompilerOptions"": {
                ""enableI18nLegacyMessageIdFormat"": false,
                ""strictInjectionParameters"": true,
                ""strictInputAccessModifiers"": true,
                ""strictTemplates"": true
              }
            }";

            File.WriteAllText(tsConfigPath, content);
            Console.WriteLine("tsconfig.json atualizado com mapeamentos Atlas.Web.Framework.");
        }

        #endregion

        #region Flutter Project

        private static void CreateFlutterProject(CxProjectConfig config, string pjsDir, string pjPrefix)
        {
            string projectPath = Path.Combine(pjsDir, $"{config.ProjectName}{pjPrefix}");
            string targetPath = Path.Combine(projectPath, "05 Mobile");

            if (!Directory.Exists(targetPath)) Directory.CreateDirectory(targetPath);

            // O '.' indica para criar os arquivos na pasta atual
            // --org define o Name name (ex: com.phcorrea.cortex)
            CxLogger.Info(nameof(CxProjectGeneratorEngine), "Criando projeto Flutter...");
            string arguments = $"create --org com.phcorrea --project-name {config.ProjectName.ToLower().Replace(".", "_")} .";

            CxTerminal.RunCommand(nameof(CxProjectGeneratorEngine), "flutter", arguments, targetPath);

            CxLogger.Info(nameof(CxProjectGeneratorEngine), "Rodando flutter pub get no projeto mobile...");
            CxTerminal.RunCommand(nameof(CxProjectGeneratorEngine), "flutter", "pub get", targetPath);
        }

        #endregion

        #region React Project

        private static void CreateReactProject(CxProjectConfig config, string pjPath)
        {
            string targetPath = Path.Combine(pjPath, "05 Mobile", config.ProjectName);

            if (!Directory.Exists(targetPath)) Directory.CreateDirectory(targetPath);

            // Usando npm init vite para gerar na pasta atual (.)
            // Template 'react-ts' para TypeScript (que você prefere)
            string arguments = "exec create-vite . -- --template react-ts";

            CxTerminal.RunCommand(nameof(CxProjectGeneratorEngine), "npm", arguments, targetPath);

            // Após criar, é necessário rodar o install se quiser os node_modules prontos
            CxTerminal.RunCommand(nameof(CxProjectGeneratorEngine), "npm", "install", targetPath);
        }

        #endregion

        #region Class Library Project

        private static void CreateBusinessObjectsProjects(CxProjectConfig config, string solutionPath, string pjsDir, string pjPrefix)
        {
            string projectPath = Path.Combine(pjsDir, $"{config.ProjectName}{pjPrefix}");

            string businessObjectsRootPath = Path.Combine(projectPath, "02 BusinessObjects");

            if (!Directory.Exists(businessObjectsRootPath))
                Directory.CreateDirectory(businessObjectsRootPath);

            var orderedModules = config.Modules
                .OrderByDescending(x => x.Equals("Core", StringComparison.OrdinalIgnoreCase))
                .ToList();

            foreach (var mod in orderedModules)
            {
                CreateBusinessObjectsProject(config, mod, businessObjectsRootPath, solutionPath);
            }
        }

        private static void CreateBusinessObjectsProject(
        CxProjectConfig config,
        string modName,
        string businessObjectsRootPath,
        string solutionPath)
        {
            string projectName = GetBusinessObjectsProjectName(config.ProjectName, modName);

            string projectDir = Path.Combine(businessObjectsRootPath, projectName);

            string csprojPath = Path.Combine(projectDir, $"{projectName}.csproj");

            string arguments = $"new classlib -n \"{projectName}\" -o \"{projectDir}\" --force";

            CxLogger.Info(nameof(CxProjectGeneratorEngine), $"Criando projeto {projectName}...");

            CxTerminal.RunCommand(nameof(CxProjectGeneratorEngine), "dotnet", arguments, businessObjectsRootPath);

            if (modName.Equals("Core", StringComparison.OrdinalIgnoreCase))
                AfterAddCoreProject(projectDir);
            else
                AfterAddModuleProject(projectDir);

            string projectPath = Path.GetFullPath(Path.Combine(businessObjectsRootPath, ".."));

            AddBusinessObjectsFrameworkReferences(projectPath, csprojPath);

            if (!modName.Equals("Core", StringComparison.OrdinalIgnoreCase))
            {
                string coreProjectName = $"{config.ProjectName}.BusinessObjects";
                string coreCsprojPath = Path.Combine(
                    businessObjectsRootPath,
                    coreProjectName,
                    $"{coreProjectName}.csproj"
                );

                if (File.Exists(coreCsprojPath))
                    AddProjectReference(csprojPath, coreCsprojPath);
            }

            AddProjectToSolution(solutionPath, csprojPath, "02 BusinessObjects");
        }

        private static string GetBusinessObjectsProjectName(string projectName, string modName)
        {
            if (modName.Equals("Core", StringComparison.OrdinalIgnoreCase))
                return $"{projectName}.BusinessObjects";

            return $"{projectName}.BusinessObjects.{modName}";
        }

        public static void AfterAddCoreProject(string projectDir)
        {
            if (!Directory.Exists(projectDir))
                return;

            DeleteDefaultClass(projectDir);

            CreateVisibleFolder(projectDir, "Interfaces");
            CreateVisibleFolder(projectDir, "Consts");
            CreateVisibleFolder(projectDir, "Enums");
            CreateVisibleFolder(projectDir, "Classes");
            CreateVisibleFolder(projectDir, "Dtos");
        }

        public static void AfterAddModuleProject(string projectDir)
        {
            if (!Directory.Exists(projectDir))
                return;

            DeleteDefaultClass(projectDir);

            CreateVisibleFolder(projectDir, "Classes");
            CreateVisibleFolder(projectDir, "Rules");
            CreateVisibleFolder(projectDir, "Dtos");
            CreateVisibleFolder(projectDir, "Interfaces");
        }

        private static void DeleteDefaultClass(string projectDir)
        {
            string class1Path = Path.Combine(projectDir, "Class1.cs");

            if (File.Exists(class1Path))
                File.Delete(class1Path);
        }

        private static void CreateVisibleFolder(string projectDir, string folderName)
        {
            string folderPath = Path.Combine(projectDir, folderName);

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string gitKeepPath = Path.Combine(folderPath, ".gitkeep");

            if (!File.Exists(gitKeepPath))
                File.WriteAllText(gitKeepPath, string.Empty);
        }

        private static void AddProjectToSolution(string solutionPath, string csprojPath, string solutionFolder)
        {
            if (!File.Exists(solutionPath))
                throw new FileNotFoundException($"Solution não encontrada: {solutionPath}");

            if (!File.Exists(csprojPath))
                throw new FileNotFoundException($"Projeto não encontrado: {csprojPath}");

            string arguments = $"sln \"{solutionPath}\" add \"{csprojPath}\" --solution-folder \"{solutionFolder}\"";

            CxLogger.Info(nameof(CxProjectGeneratorEngine), $"Adicionando projeto na solution: {Path.GetFileName(csprojPath)}");

            CxTerminal.RunCommand(nameof(CxProjectGeneratorEngine), 
                "dotnet",
                arguments,
                Path.GetDirectoryName(solutionPath)!
            );
        }

        public static void CreateBusinessRootClass(CxProjectConfig config, string pjsDir, string prefix)
        {
            string projectPath = Path.Combine(pjsDir, $"{config.ProjectName}{prefix}");

            string path = Path.Combine(
                projectPath,
                "02 BusinessObjects",
                $"{config.ProjectName}.BusinessObjects",
                "Classes"
            );

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            var sb = new StringBuilder();
            var namespaceName = config.ProjectName;

            sb.AppendLine("//<auto-generated>");
            sb.AppendLine("//Este arquivo foi gerado automaticamente.");
            sb.AppendLine("//Alterações neste arquivo serão perdidas ao gerar novamente.");
            sb.AppendLine($"//Gerado por último em {DateTime.Now.ToLocalTime()}. Versão do gerador: {{VERSAO}}");
            sb.AppendLine("//Proibido distribuir.");
            sb.AppendLine($"//Copyright (c) {DateTime.Now.ToLocalTime().Year} Lyrathon. Todos os direitos reservados.");
            sb.AppendLine("//</auto-generated>");
            sb.AppendLine();

            sb.AppendLine("using System;");
            sb.AppendLine("using Cortex.Data.Factories;");
            sb.AppendLine("using Cortex.BusinessObjects.Classes;");
            sb.AppendLine("using Cortex.BusinessObjects.Context;");
            sb.AppendLine();

            sb.AppendLine($"namespace {namespaceName}.BusinessObjects.Classes");
            sb.AppendLine("{");
            sb.AppendLine($"    public abstract partial class Cx{namespaceName}BaseBusinessRoot : CxBaseBusinessObject");
            sb.AppendLine("    {");
            sb.AppendLine("        protected ICxDataBaseFactory? DataBaseFactory { get; private set; }");
            sb.AppendLine();
            sb.AppendLine($"        protected Cx{namespaceName}BaseBusinessRoot()");
            sb.AppendLine("        {");
            sb.AppendLine("        }");
            sb.AppendLine();
            sb.AppendLine($"        protected Cx{namespaceName}BaseBusinessRoot(ICxDataBaseFactory dataBaseFactory)");
            sb.AppendLine("        {");
            sb.AppendLine("            SetDataBaseFactory(dataBaseFactory);");
            sb.AppendLine("        }");
            sb.AppendLine();
            sb.AppendLine("        protected void SetDataBaseFactory(ICxDataBaseFactory dataBaseFactory)");
            sb.AppendLine("        {");
            sb.AppendLine("            DataBaseFactory = dataBaseFactory ?? throw new ArgumentNullException(nameof(dataBaseFactory));");
            sb.AppendLine("            CxDataBaseContext.Set(dataBaseFactory);");
            sb.AppendLine("        }");
            sb.AppendLine();
            sb.AppendLine("        protected ICxDataBaseFactory GetDataBaseFactory()");
            sb.AppendLine("        {");
            sb.AppendLine("            return DataBaseFactory ?? CxDataBaseContext.GetRequiredFactory();");
            sb.AppendLine("        }");
            sb.AppendLine();
            sb.AppendLine("        protected static ICxDataBaseFactory GetConfiguredDataBaseFactory()");
            sb.AppendLine("        {");
            sb.AppendLine("            return CxDataBaseContext.GetRequiredFactory();");
            sb.AppendLine("        }");
            sb.AppendLine("    }");
            sb.AppendLine("}");

            var fileName = Path.Combine(path, $"Cx{namespaceName}BaseBusinessRoot.cs");

            File.WriteAllText(fileName, sb.ToString());
        }

        #endregion

        #region Asp Net Core Web Api Project

        private static void CreateWebApiProject(CxProjectConfig config, string solutionPath, string baseDir, string prefix)
        {
            string projectPath = Path.Combine(baseDir, $"{config.ProjectName}{prefix}");
            string targetPath = Path.Combine(projectPath, "03 WebApi");

            if (!Directory.Exists(targetPath))
                Directory.CreateDirectory(targetPath);

            string projectName = $"{config.ProjectName}.WebApi";

            string arguments = $"new webapi -n \"{projectName}\" -o \"{targetPath}\" --use-controllers --force";

            CxTerminal.RunCommand("project generation", "dotnet", arguments, targetPath);

            string controllerPath = Path.Combine(targetPath, "Controllers", "WeatherForecastController.cs");
            string modelPath = Path.Combine(targetPath, "WeatherForecast.cs");
            string csprojPath = Path.Combine(targetPath, $"{projectName}.csproj");

            CxTerminal.RunCommand(
                "project generation",
                "dotnet",
                $"remove \"{csprojPath}\" Name Microsoft.OpenApi",
                targetPath
            );

            CxTerminal.RunCommand(
                "project generation",
                "dotnet",
                $"remove \"{csprojPath}\" Name Microsoft.AspNetCore.OpenApi",
                targetPath
            );

            CxTerminal.RunCommand(
                "project generation",
                "dotnet",
                $"add \"{csprojPath}\" Name Swashbuckle.AspNetCore",
                targetPath
            );

            if (File.Exists(controllerPath))
                File.Delete(controllerPath);

            if (File.Exists(modelPath))
                File.Delete(modelPath);

            AfterCreateWebApi(config, csprojPath);

            GenerateWebApiProgramCs(config, targetPath, prefix);
            GenerateWebApiAppSettings(config, targetPath);

            AddWebApiFrameworkReferences(projectPath, csprojPath);

            AddBusinessObjectsReferencesToWebApi(config, projectPath, csprojPath);

            AddProjectToSolution(solutionPath, csprojPath, "03 WebApi");
        }

        private static void AfterCreateWebApi(CxProjectConfig config, string projectPath)
        {
            if (!File.Exists(projectPath))
                return;
        }

        private static void GenerateWebApiProgramCs(CxProjectConfig config, string webApiPath, string pjPrefix)
        {
            string programPath = Path.Combine(webApiPath, "Program.cs");

            var sb = new StringBuilder();

            sb.AppendLine("using Cortex.Configuration.Classes;");
            sb.AppendLine("using Cortex.Data.Factories;");
            sb.AppendLine();
            sb.AppendLine("var builder = WebApplication.CreateBuilder(args);");
            sb.AppendLine();
            sb.AppendLine($"CxBaseConfiguration.Initialize(");
            sb.AppendLine("    services: builder.Services,");
            sb.AppendLine("    configBuilder: builder.Configuration,");
            sb.AppendLine($"    projectName: \"{config.ProjectName}\",");
            sb.AppendLine($"    appPrefix: \"{pjPrefix}\",");
            sb.AppendLine("    customDependencies: (services, configuration) =>");
            sb.AppendLine("    {");
            sb.AppendLine();
            sb.AppendLine("    });");
            sb.AppendLine();
            sb.AppendLine("builder.Services.AddControllers();");
            sb.AppendLine("builder.Services.AddEndpointsApiExplorer();");
            sb.AppendLine("builder.Services.AddSwaggerGen(options =>");
            sb.AppendLine("{");
            sb.AppendLine();
            sb.AppendLine("});");
            sb.AppendLine();
            sb.AppendLine("var app = builder.Build();");
            sb.AppendLine();
            sb.AppendLine("if (app.Environment.IsDevelopment())");
            sb.AppendLine("{");
            sb.AppendLine("    app.UseSwagger();");
            sb.AppendLine("    app.UseSwaggerUI();");
            sb.AppendLine("}");
            sb.AppendLine();
            sb.AppendLine("app.UseHttpsRedirection();");
            sb.AppendLine();
            sb.AppendLine("app.UseAuthorization();");
            sb.AppendLine();
            sb.AppendLine("app.MapControllers();");
            sb.AppendLine();
            sb.AppendLine("app.Run();");

            File.WriteAllText(programPath, sb.ToString());
        }

        private static void GenerateWebApiAppSettings(CxProjectConfig config, string webApiPath)
        {
            string appSettingsPath = Path.Combine(webApiPath, "appsettings.json");

            var sb = new StringBuilder();

            sb.AppendLine("{");
            sb.AppendLine("  \"Logging\": {");
            sb.AppendLine("    \"LogLevel\": {");
            sb.AppendLine("      \"Default\": \"Information\",");
            sb.AppendLine("      \"Microsoft.AspNetCore\": \"Warning\"");
            sb.AppendLine("    }");
            sb.AppendLine("  },");
            sb.AppendLine("  \"AllowedHosts\": \"*\",");
            sb.AppendLine("  \"Cortex\": {");
            sb.AppendLine($"    \"ProjectName\": \"{config.ProjectName}\",");
            sb.AppendLine($"    \"ProjectDescription\": \"{config.ProjectDescription}\",");
            sb.AppendLine("    \"DataBases\": [");

            for (int i = 0; i < config.DataBaseConfigs.Count; i++)
            {
                var db = config.DataBaseConfigs[i];
                string comma = i < config.DataBaseConfigs.Count - 1 ? "," : "";

                sb.AppendLine("      {");
                sb.AppendLine($"        \"Name\": \"{EscapeJson(db.Name)}\",");
                sb.AppendLine($"        \"TypeDatabase\": \"{db.TypeDatabase}\",");
                sb.AppendLine($"        \"Usage\": \"{db.Usage}\",");
                sb.AppendLine($"        \"ConnectionString\": \"{EscapeJson(db.ConnectionString)}\"");
                sb.AppendLine($"      }}{comma}");
            }

            sb.AppendLine("    ]");
            sb.AppendLine("  }");
            sb.AppendLine("}");

            File.WriteAllText(appSettingsPath, sb.ToString());
        }

        private static string EscapeJson(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            return value
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"");
        }

        #endregion

        private static void UseTableModel()
        {

        }

        private static void UseFormModel()
        {

        }

    }
}
