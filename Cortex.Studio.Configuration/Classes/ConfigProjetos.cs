using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Configuration.Classes
{
    public class ConfigProjetos
    {
        public bool LoadFromDatabase { get; set; } = false;
        public string DiretorioProjetosServicos { get; set; }
    }
}
