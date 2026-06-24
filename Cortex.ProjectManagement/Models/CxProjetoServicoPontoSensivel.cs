using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.ProjectManagement.Models
{
    public class CxProjetoServicoPontoSensivel : CxProjetoServicoEntidadeBase
    {
        public string ProjetoServicoId { get; set; } = string.Empty;

        public string Titulo { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public ECxPontoSensivelTipo Tipo { get; set; } = ECxPontoSensivelTipo.Outro;

        public ECxPontoSensivelStatus Status { get; set; } = ECxPontoSensivelStatus.Identificado;

        public ECxSeveridade Severidade { get; set; } = ECxSeveridade.Media;

        public decimal Probabilidade { get; set; }

        public decimal Impacto { get; set; }

        public string PlanoMitigacao { get; set; } = string.Empty;

        public string ResponsavelMonitoramento { get; set; } = string.Empty;

        public DateTime? DataIdentificacao { get; set; } = DateTime.Now;

        public DateTime? DataEncerramento { get; set; }

        public List<CxProjetoServicoHistorico> Historicos { get; set; } = new();
    }
}
