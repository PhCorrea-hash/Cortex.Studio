using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Configuration.Classes
{
    public class StudioConfiguration
    {
        public ConfigDesenvolvimento Desenvolvimento { get; set; } = new ConfigDesenvolvimento();
        public ConfigGeral Geral { get; set; } = new ConfigGeral();
        public ConfigEquipe Equipe { get; set; } = new ConfigEquipe();
        public ConfigProjetos Projetos { get; set; } = new ConfigProjetos();
        public ConfigServidores Servidores { get; set; } = new ConfigServidores();
        public ConfigDocuments Documents { get; set; } = new ConfigDocuments();
    }
}
