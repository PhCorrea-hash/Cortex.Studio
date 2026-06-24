using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.ProjectManagement.Models
{
    public class CxProjetoServicoTarefa : CxProjetoServicoEntidadeBase
    {
        public string ProjetoServicoId { get; set; } = string.Empty;

        public string? ModuloId { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public ECxTarefaStatus Status { get; set; } = ECxTarefaStatus.Pendente;

        public ECxPrioridade Prioridade { get; set; } = ECxPrioridade.Media;

        public string Responsavel { get; set; } = string.Empty;

        public DateTime? DataInicioPrevista { get; set; }

        public DateTime? DataFimPrevista { get; set; }

        public DateTime? DataInicioReal { get; set; }

        public DateTime? DataFimReal { get; set; }

        public decimal PercentualConcluido { get; set; }

        public List<string> Tags { get; set; } = new();

        public List<CxProjetoServicoChecklistItem> Checklist { get; set; } = new();

        public List<CxProjetoServicoComentario> Comentarios { get; set; } = new();

        public List<CxProjetoServicoAnexo> Anexos { get; set; } = new();

        public List<CxProjetoServicoHistorico> Historicos { get; set; } = new();

        public bool EstaAtrasada =>
            DataFimPrevista.HasValue &&
            DateTime.Now.Date > DataFimPrevista.Value.Date &&
            Status != ECxTarefaStatus.Concluida &&
            Status != ECxTarefaStatus.Cancelada;

        public void Concluir(string usuario = "")
        {
            Status = ECxTarefaStatus.Concluida;
            PercentualConcluido = 100;
            DataFimReal = DateTime.Now;
            Touch(usuario);
        }
    }
}
