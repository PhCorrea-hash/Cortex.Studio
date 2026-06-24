using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Global.Interfaces.Information
{
    public interface IMindMap
    {
        string Title { get; set; }
        string ContentData { get; set; } // Representação JSON dos nós e conexões

        // Métodos de negócio (implementados na partial de regras)
        bool IsEmpty();
        void ClearMap();

        // Métodos de dados (implementados na partial de CRUD)
        Task<bool> SaveAsync();
        Task<bool> DeleteAsync();
    }
}
