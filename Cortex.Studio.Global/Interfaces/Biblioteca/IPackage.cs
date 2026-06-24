using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Global.Interfaces.Biblioteca
{
    public interface IPackage
    {
        int Id { get; set; }
        string Name { get; set; } 
        string Version { get; set; }
        string PackageLink { get; set; }

        Task<bool> InsertAsync();
        Task<bool> UpdateAsync();
        Task<bool> SaveAsync();
        Task<bool> DeleteAsync();
    }
}
