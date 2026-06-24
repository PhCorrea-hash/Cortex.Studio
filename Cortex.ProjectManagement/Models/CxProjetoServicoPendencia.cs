using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.ProjectManagement.Models
{
    public class CxProjetoServicoPendencia : CxProjetoServicoEntidadeBase
    {
        public string ProjetoServicoId { get; set; } = string.Empty;

        public string? ModuloId { get; set; }

        public string? TarefaId { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public ECxPendenciaStatus Status { get; set; } = ECxPendenciaStatus.Aberta;

        public ECxPrioridade Prioridade { get; set; } = ECxPrioridade.Media;

        public ECxSeveridade Severidade { get; set; } = ECxSeveridade.Media;

        public string Responsavel { get; set; } = string.Empty;

        public string Solicitante { get; set; } = string.Empty;

        public string Origem { get; set; } = string.Empty;

        public DateTime? PrazoResposta { get; set; }

        public DateTime? PrazoResolucao { get; set; }

        public DateTime? ResolvidaEm { get; set; }

        public string Solucao { get; set; } = string.Empty;

        public List<string> Tags { get; set; } = new();

        public List<CxProjetoServicoComentario> Comentarios { get; set; } = new();

        public List<CxProjetoServicoAnexo> Anexos { get; set; } = new();

        public List<CxProjetoServicoHistorico> Historicos { get; set; } = new();

        public bool EstaAtrasada =>
            PrazoResolucao.HasValue &&
            DateTime.Now.Date > PrazoResolucao.Value.Date &&
            Status != ECxPendenciaStatus.Resolvida &&
            Status != ECxPendenciaStatus.Cancelada;

        public void Resolver(string solucao, string usuario = "")
        {
            Status = ECxPendenciaStatus.Resolvida;
            Solucao = solucao;
            ResolvidaEm = DateTime.Now;
            Touch(usuario);
        }

        public void Reabrir(string usuario = "")
        {
            Status = ECxPendenciaStatus.Reaberta;
            ResolvidaEm = null;
            Touch(usuario);
        }
    }
}
