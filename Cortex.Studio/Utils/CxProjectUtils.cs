using Cortex.Studio.BusinessObjects.Entities;
using Cortex.Studio.Components;
using Cortex.Studio.Configuration.Services;
using Cortex.Studio.Global.Classes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Utils
{
    public static class CxProjectUtils
    {
        public static List<string> GetProjectsFiltered()
        {
            var path = CxConfigurationService.CurrentConfig.Desenvolvimento.DiretorioAplicacoes;
            var prefixs = CxConfigurationService.CurrentConfig.Desenvolvimento.PrefixosDesenvolvimento;
            var dirs = Directory.GetDirectories(path);
            var filterd = dirs.Where(d => prefixs.Any(p => Path.GetFileName(d).Contains(p, StringComparison.OrdinalIgnoreCase))).ToList();

            return filterd;
        }

        public static CxProjectConfig GetProjectConfig (string projectPath)
        {
            if (!File.Exists(Path.Combine(projectPath, "CortexGeneratorConfigs.json")))
            {
                CxMessage.Show($"Não foi encontrada configuração para o projeto ${projectPath}", Global.Enums.CxMessageType.Warning);
                return null;
            }
            var json = File.ReadAllText(Path.Combine(projectPath, "CortexGeneratorConfigs.json"));
            return JsonConvert.DeserializeObject<CxProjectConfig>(json);
        }
    }
}
