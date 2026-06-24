using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.DbManagement.Models
{
    public class CxDatabaseInfo
    {
        public string Name { get; set; }
        public string ServerName { get; set; }
        public string Provider { get; set; }
        public string ConnectionString { get; set; } 
        public string Status { get; set; } = "Online";
        public string Size { get; set; } = "Desconhecido";
    }
}
