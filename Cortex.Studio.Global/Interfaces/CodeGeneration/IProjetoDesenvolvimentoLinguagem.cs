using Cortex.Studio.Global.Interfaces.Global;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Global.Interfaces.CodeGeneration
{
    public interface IProjetoDesenvolvimentoLinguagem
    {
        public int Id { get; set; }
        public int IDProjetoDesenvolvimento { get; set; }
        public int IDLinguagem { get; set; }
        public string Descricao { get; set; }


        public IEnumerable<IProjetoDesenvolvimentoLinguagem> ProjetoDesenvolvimentoLinguagemChildList { get; set; }


        public ILinguagem LinguagemObject { get; set; }
    }
}
