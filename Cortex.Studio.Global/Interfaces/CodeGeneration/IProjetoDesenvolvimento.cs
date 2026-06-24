using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Global.Interfaces.CodeGeneration
{
    public interface IProjetoDesenvolvimento
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Alias { get; set; }
        public string Descricao { get; set; }
        public string Path { get; set; }
    }
}
