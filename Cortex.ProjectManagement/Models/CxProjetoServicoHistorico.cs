using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.ProjectManagement.Models
{
    public class CxProjetoServicoHistorico : CxProjetoServicoEntidadeBase
    {
        public string ProjetoServicoId { get; set; } = string.Empty;

        public string? EntidadeId { get; set; }

        public string EntidadeTipo { get; set; } = string.Empty;

        public ECxHistoricoTipo Tipo { get; set; } = ECxHistoricoTipo.Customizado;

        public string Titulo { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public string ValorAnterior { get; set; } = string.Empty;

        public string ValorNovo { get; set; } = string.Empty;

        public ECxOrigemRegistro Origem { get; set; } = ECxOrigemRegistro.Manual;
    }
}
