using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.ProjectManagement.Models
{
    public class CxProjetoServicoEscopo : CxProjetoServicoEntidadeBase
    {
        public string ProjetoServicoId { get; set; } = string.Empty;

        public string Titulo { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public ECxEscopoStatus Status { get; set; } = ECxEscopoStatus.Proposto;

        public ECxPrioridade Prioridade { get; set; } = ECxPrioridade.Media;

        public bool Obrigatorio { get; set; } = true;

        public bool Entregavel { get; set; } = true;

        public DateTime? DataAprovacao { get; set; }

        public string AprovadoPor { get; set; } = string.Empty;

        public List<string> CriteriosAceite { get; set; } = new();

        public List<CxProjetoServicoHistorico> Historicos { get; set; } = new();
    }
}
