using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.ProjectManagement.Models
{
    public class CxProjetoServicoComentario : CxProjetoServicoEntidadeBase
    {
        public string ProjetoServicoId { get; set; } = string.Empty;

        public string? EntidadeId { get; set; }

        public string EntidadeTipo { get; set; } = string.Empty;

        public string Autor { get; set; } = string.Empty;

        public string Texto { get; set; } = string.Empty;

        public bool Interno { get; set; } = true;
    }
}
