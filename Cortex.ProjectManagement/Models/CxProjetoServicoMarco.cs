using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.ProjectManagement.Models
{
    public class CxProjetoServicoMarco : CxProjetoServicoEntidadeBase
    {
        public string ProjetoServicoId { get; set; } = string.Empty;

        public string Titulo { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public ECxMarcoStatus Status { get; set; } = ECxMarcoStatus.Planejado;

        public DateTime? DataPrevista { get; set; }

        public DateTime? DataRealizada { get; set; }

        public bool MarcoCritico { get; set; }

        public List<string> EntregaveisRelacionados { get; set; } = new();

        public List<CxProjetoServicoHistorico> Historicos { get; set; } = new();

        public bool EstaAtrasado =>
            DataPrevista.HasValue &&
            DateTime.Now.Date > DataPrevista.Value.Date &&
            Status != ECxMarcoStatus.Atingido &&
            Status != ECxMarcoStatus.Cancelado;
    }
}
