using Cortex.Studio.BusinessObjects.Entities;
using Cortex.Studio.Global.Classes;
using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.ProjectManagement.Models
{
    public class CxProjetoServico : CxProjetoServicoEntidadeBase
    {
        public string Nome { get; set; } = string.Empty;

        public string Apelido { get; set; } = string.Empty;

        public string Codigo { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public string ClienteNome { get; set; } = string.Empty;

        public string ResponsavelPrincipal { get; set; } = string.Empty;

        public ECxProjetoServicoTipo Tipo { get; set; } = ECxProjetoServicoTipo.Interno;

        public ECxProjetoServicoStatus Status { get; set; } = ECxProjetoServicoStatus.Rascunho;

        public ECxPrioridade Prioridade { get; set; } = ECxPrioridade.Media;

        public DateTime? DataInicioPrevista { get; set; }

        public DateTime? DataFimPrevista { get; set; }

        public DateTime? DataInicioReal { get; set; }

        public DateTime? DataFimReal { get; set; }

        public decimal PercentualConcluido { get; set; }

        public string PastaBase { get; set; } = string.Empty;

        public List<CxProjectConfig> ProjetosDesenvolvimento { get; set; } = new();

        public List<CxProjetoServicoModulo> Modulos { get; set; } = new();

        public List<CxProjetoServicoTarefa> Tarefas { get; set; } = new();

        public List<CxProjetoServicoPendencia> Pendencias { get; set; } = new();

        public List<CxProjetoServicoEscopo> Escopos { get; set; } = new();

        public List<CxProjetoServicoMarco> Marcos { get; set; } = new();

        public List<CxProjetoServicoPontoSensivel> PontosSensiveis { get; set; } = new();

        public List<CxProjetoServicoAnexo> Anexos { get; set; } = new();

        public List<CxProjetoServicoHistorico> Historicos { get; set; } = new();

        public Dictionary<string, string> Configuracoes { get; set; } = new();

        public int TotalTarefas => Tarefas.Count;

        public int TarefasAbertas => Tarefas.Count(x =>
            x.Status != ECxTarefaStatus.Concluida &&
            x.Status != ECxTarefaStatus.Cancelada);

        public int TotalPendenciasAbertas => Pendencias.Count(x =>
            x.Status != ECxPendenciaStatus.Resolvida &&
            x.Status != ECxPendenciaStatus.Cancelada);

        public int TotalPontosSensiveisAtivos => PontosSensiveis.Count(x =>
            x.Status == ECxPontoSensivelStatus.Identificado ||
            x.Status == ECxPontoSensivelStatus.EmMonitoramento ||
            x.Status == ECxPontoSensivelStatus.Ocorreu);

        public bool PossuiProjetosDesenvolvimento => ProjetosDesenvolvimento.Count > 0;

        public string NomeExibicao =>
            string.IsNullOrWhiteSpace(Apelido)
                ? Nome
                : $"{Nome} ({Apelido})";
    }
}
