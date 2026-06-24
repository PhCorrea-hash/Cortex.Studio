using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Global.Utils
{
    public static class CxTerminal
    {
        /// <summary>
        /// Executa comandos de shell padrão (npm, ng, flutter, dotnet, etc).
        /// </summary>
        public static void RunCommand(string originName, string fileName, string args, string workingDirectory)
        {
            string[] shellCommands = { "ng", "npm", "flutter", "npx" };

            if (shellCommands.Contains(fileName.ToLower()))
            {
                args = $"/c {fileName} {args}";
                fileName = "cmd.exe";
            }

            var startInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = args,
                WorkingDirectory = workingDirectory,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            try
            {
                CxLogger.Info(originName, $"Iniciando comando: {fileName} {args}");

                using (var process = new Process { StartInfo = startInfo })
                {
                    // Envia as saídas em tempo real para o Logger Global
                    process.OutputDataReceived += (sender, e) => {
                        if (!string.IsNullOrEmpty(e.Data)) CxLogger.Info(originName, e.Data);
                    };
                    process.ErrorDataReceived += (sender, e) => {
                        if (!string.IsNullOrEmpty(e.Data)) CxLogger.Error(originName, e.Data);
                    };

                    process.Start();
                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();
                    process.WaitForExit();

                    CxLogger.Info(originName, $"Processo finalizado com código {process.ExitCode}");
                }
            }
            catch (Exception ex)
            {
                CxLogger.Error(originName, $"Falha ao executar processo: {ex.Message}");
            }
        }

        /// <summary>
        /// Função dedicada e otimizada para comandos do Git.
        /// </summary>
        public static void RunGitCommand(string originName, string args, string workingDirectory)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "git",
                Arguments = args,
                WorkingDirectory = workingDirectory,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            try
            {
                CxLogger.Info(originName, $"Iniciando Git: git {args}");

                using (var process = new Process { StartInfo = startInfo })
                {
                    process.OutputDataReceived += (sender, e) => {
                        if (!string.IsNullOrEmpty(e.Data))
                            CxLogger.Info(originName, e.Data);
                    };

                    process.ErrorDataReceived += (sender, e) => {
                        if (!string.IsNullOrEmpty(e.Data))
                            // Avisa como erro no terminal para colorir de vermelho
                            CxLogger.Error(originName, $"[GIT ERROR]: {e.Data}");
                    };

                    process.Start();
                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();
                    process.WaitForExit();

                    CxLogger.Info(originName, $"Git finalizado com código {process.ExitCode}");
                }
            }
            catch (Exception ex)
            {
                CxLogger.Error(originName, $"Exceção ao rodar Git: {ex.Message}");
            }
        }
    }
}
