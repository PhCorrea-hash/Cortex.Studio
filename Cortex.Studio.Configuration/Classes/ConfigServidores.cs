using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Configuration.Classes
{
    public class ConfigServidores
    {
        public List<CxServerConfig> ListaProvedores { get; set; } = new();
    }

    public class CxServerConfig
    {
        public string Name { get; set; } = string.Empty;
        public string Provider { get; set; } = string.Empty;
        public string ConnectionString { get; set; } = string.Empty;
    }
}
