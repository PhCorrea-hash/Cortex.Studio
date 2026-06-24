using Cortex.Studio.BusinessObjects.Entities;
using Cortex.Studio.Global.Classes;
using Cortex.Studio.Global.Enums;
using Cortex.Studio.ProjectManagement.Models;
using Cortex.Studio.ProjectManagement.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.ProjectManagement.Services
{
    public class CxProjetoServicoService
    {
        private readonly List<CxProjetoServico> _projetos = new();

        public IReadOnlyList<CxProjetoServico> Projetos => _projetos;

        public CxProjetoServico CriarProjetoServico(
            string nome,
            string apelido,
            string codigo,
            string descricao,
            string clienteNome,
            string responsavel)
        {
            CxProjetoServico projeto = CxProjetoServicoFactory.Criar(
                nome,
                apelido,
                codigo,
                descricao,
                clienteNome,
                responsavel
            );

            AdicionarProjeto(projeto);

            return projeto;
        }

        public void AdicionarProjeto(CxProjetoServico projeto)
        {
            if (_projetos.Any(x => x.Id == projeto.Id))
                return;

            _projetos.Insert(0, projeto);
        }

        public CxProjetoServico? BuscarPorId(string id)
        {
            return _projetos.FirstOrDefault(x => x.Id == id);
        }

        public List<CxProjetoServico> Pesquisar(string termo, ECxProjetoServicoStatus? status = null)
        {
            IEnumerable<CxProjetoServico> query = _projetos;

            if (!string.IsNullOrWhiteSpace(termo))
            {
                query = query.Where(x =>
                    x.Nome.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                    x.Apelido.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                    x.Codigo.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                    x.ClienteNome.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                    x.Descricao.Contains(termo, StringComparison.OrdinalIgnoreCase));
            }

            if (status != null)
                query = query.Where(x => x.Status == status);

            return query
                .OrderByDescending(x => x.AtualizadoEm)
                .ToList();
        }

        public CxProjetoServicoTarefa AdicionarTarefa(
            CxProjetoServico projeto,
            string titulo,
            string descricao,
            string responsavel,
            ECxPrioridade prioridade = ECxPrioridade.Media)
        {
            CxProjetoServicoTarefa tarefa = new CxProjetoServicoTarefa
            {
                ProjetoServicoId = projeto.Id,
                Titulo = titulo,
                Descricao = descricao,
                Responsavel = responsavel,
                Prioridade = prioridade,
                Status = ECxTarefaStatus.Pendente
            };

            projeto.Tarefas.Add(tarefa);

            AdicionarHistorico(
                projeto,
                tarefa.Id,
                nameof(CxProjetoServicoTarefa),
                ECxHistoricoTipo.TarefaCriada,
                "Tarefa criada",
                titulo,
                ECxOrigemRegistro.Manual
            );

            projeto.Touch(responsavel);

            return tarefa;
        }

        public CxProjetoServicoPendencia AdicionarPendencia(
            CxProjetoServico projeto,
            string titulo,
            string descricao,
            string responsavel,
            ECxSeveridade severidade = ECxSeveridade.Media)
        {
            CxProjetoServicoPendencia pendencia = new CxProjetoServicoPendencia
            {
                ProjetoServicoId = projeto.Id,
                Titulo = titulo,
                Descricao = descricao,
                Responsavel = responsavel,
                Severidade = severidade,
                Status = ECxPendenciaStatus.Aberta
            };

            projeto.Pendencias.Add(pendencia);

            AdicionarHistorico(
                projeto,
                pendencia.Id,
                nameof(CxProjetoServicoPendencia),
                ECxHistoricoTipo.PendenciaCriada,
                "Pendência criada",
                titulo,
                ECxOrigemRegistro.Manual
            );

            projeto.Touch(responsavel);

            return pendencia;
        }

        public void VincularProjetoDesenvolvimento(
            CxProjetoServico projeto,
            CxProjectConfig config,
            string usuario = "")
        {
            bool exists = projeto.ProjetosDesenvolvimento.Any(x =>
                x.ProjectName.Equals(config.ProjectName, StringComparison.OrdinalIgnoreCase) &&
                x.ProjectBasePath.Equals(config.ProjectBasePath, StringComparison.OrdinalIgnoreCase));

            if (exists)
                return;

            projeto.ProjetosDesenvolvimento.Add(config);

            AdicionarHistorico(
                projeto,
                projeto.Id,
                nameof(CxProjetoServico),
                ECxHistoricoTipo.ProjetoDesenvolvimentoVinculado,
                "Projeto de desenvolvimento vinculado",
                config.ProjectName,
                ECxOrigemRegistro.GeradorCodigo
            );

            projeto.Touch(usuario);
        }

        public void AdicionarHistorico(
            CxProjetoServico projeto,
            string? entidadeId,
            string entidadeTipo,
            ECxHistoricoTipo tipo,
            string titulo,
            string descricao,
            ECxOrigemRegistro origem)
        {
            CxProjetoServicoHistorico historico = new CxProjetoServicoHistorico
            {
                ProjetoServicoId = projeto.Id,
                EntidadeId = entidadeId,
                EntidadeTipo = entidadeTipo,
                Tipo = tipo,
                Titulo = titulo,
                Descricao = descricao,
                Origem = origem
            };

            projeto.Historicos.Insert(0, historico);
        }
    }
}
