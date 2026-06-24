using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.ProjectManagement.Models
{
    public abstract class CxProjetoServicoEntidadeBase
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public DateTime CriadoEm { get; set; } = DateTime.Now;

        public DateTime AtualizadoEm { get; set; } = DateTime.Now;

        public string CriadoPor { get; set; } = string.Empty;

        public string AtualizadoPor { get; set; } = string.Empty;

        public Dictionary<string, string> Metadata { get; set; } = new();

        public void Touch(string usuario = "")
        {
            AtualizadoEm = DateTime.Now;

            if (!string.IsNullOrWhiteSpace(usuario))
                AtualizadoPor = usuario;
        }
    }
}
