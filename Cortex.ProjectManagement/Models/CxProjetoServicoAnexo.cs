using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.ProjectManagement.Models
{
    public class CxProjetoServicoAnexo : CxProjetoServicoEntidadeBase
    {
        public string ProjetoServicoId { get; set; } = string.Empty;

        public string? EntidadeId { get; set; }

        public string EntidadeTipo { get; set; } = string.Empty;

        public string NomeArquivo { get; set; } = string.Empty;

        public string CaminhoArquivo { get; set; } = string.Empty;

        public string Extensao { get; set; } = string.Empty;

        public long TamanhoBytes { get; set; }

        public ECxAnexoTipo Tipo { get; set; } = ECxAnexoTipo.Outro;

        public string Descricao { get; set; } = string.Empty;

        public string AdicionadoPor { get; set; } = string.Empty;
    }
}
