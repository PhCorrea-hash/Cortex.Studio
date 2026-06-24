using Cortex.Studio.Global.Enums;
using Cortex.Studio.ProjectManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.ProjectManagement.Utils
{
    public static class CxProjetoServicoFactory
    {
        public static CxProjetoServico CriarVazio()
        {
            CxProjetoServico projeto = new CxProjetoServico
            {
                Nome = string.Empty,
                Apelido = string.Empty,
                Codigo = string.Empty,
                Descricao = string.Empty,
                Tipo = ECxProjetoServicoTipo.Interno,
                Status = ECxProjetoServicoStatus.Rascunho,
                Prioridade = ECxPrioridade.Media,
                CriadoEm = DateTime.Now,
                AtualizadoEm = DateTime.Now
            };

            projeto.Modulos.Add(new CxProjetoServicoModulo
            {
                ProjetoServicoId = projeto.Id,
                Nome = "Geral",
                Descricao = "Módulo geral do projeto de serviço.",
                IsCore = true,
                Status = ECxProjetoServicoStatus.Planejado
            });

            projeto.Historicos.Add(new CxProjetoServicoHistorico
            {
                ProjetoServicoId = projeto.Id,
                EntidadeId = projeto.Id,
                EntidadeTipo = nameof(CxProjetoServico),
                Tipo = ECxHistoricoTipo.Criacao,
                Titulo = "Projeto de serviço criado",
                Descricao = "Registro inicial do projeto de serviço.",
                Origem = ECxOrigemRegistro.Sistema
            });

            return projeto;
        }

        public static CxProjetoServico Criar(
            string nome,
            string apelido,
            string codigo,
            string descricao,
            string clienteNome,
            string responsavel)
        {
            CxProjetoServico projeto = CriarVazio();

            projeto.Nome = nome;
            projeto.Apelido = apelido;
            projeto.Codigo = codigo;
            projeto.Descricao = descricao;
            projeto.ClienteNome = clienteNome;
            projeto.ResponsavelPrincipal = responsavel;
            projeto.Status = ECxProjetoServicoStatus.Planejado;
            projeto.Touch(responsavel);

            return projeto;
        }
    }
}
