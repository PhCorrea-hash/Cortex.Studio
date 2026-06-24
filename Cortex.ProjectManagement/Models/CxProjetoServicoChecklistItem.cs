using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.ProjectManagement.Models
{
    public class CxProjetoServicoChecklistItem : CxProjetoServicoEntidadeBase
    {
        public string ProjetoServicoId { get; set; } = string.Empty;

        public string? EntidadeId { get; set; }

        public string Texto { get; set; } = string.Empty;

        public bool Concluido { get; set; }

        public DateTime? ConcluidoEm { get; set; }

        public string ConcluidoPor { get; set; } = string.Empty;

        public int Ordem { get; set; }

        public void MarcarConcluido(string usuario = "")
        {
            Concluido = true;
            ConcluidoEm = DateTime.Now;
            ConcluidoPor = usuario;
            Touch(usuario);
        }

        public void Desmarcar(string usuario = "")
        {
            Concluido = false;
            ConcluidoEm = null;
            ConcluidoPor = string.Empty;
            Touch(usuario);
        }
    }
}
