using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.ProjectManagement.Models
{
    public class CxProjetoServicoModulo : CxProjetoServicoEntidadeBase
    {
        public string ProjetoServicoId { get; set; } = string.Empty;

        public string Nome { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public string Responsavel { get; set; } = string.Empty;

        public ECxProjetoServicoStatus Status { get; set; } = ECxProjetoServicoStatus.Planejado;

        public ECxPrioridade Prioridade { get; set; } = ECxPrioridade.Media;

        public DateTime? DataInicioPrevista { get; set; }

        public DateTime? DataFimPrevista { get; set; }

        public decimal PercentualConcluido { get; set; }

        public List<string> Tags { get; set; } = new();

        public bool IsCore { get; set; } = false;

        public List<CxProjetoServicoHistorico> Historicos { get; set; } = new();
    }
}
