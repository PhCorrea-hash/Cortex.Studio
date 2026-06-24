using Cortex.Studio.Global.Classes.Base;
using Cortex.Studio.Global.Interfaces.Information;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Information.Classes
{
    public partial class MindMap
    {
        public bool IsEmpty()
        {
            // Regra: Consideramos o mapa vazio se não tiver título ou os dados estiverem vazios
            return string.IsNullOrWhiteSpace(Title) ||
                   string.IsNullOrWhiteSpace(ContentData) ||
                   ContentData == "{}" ||
                   ContentData == "[]";
        }

        public void ClearMap()
        {
            // Regra: Limpar o mapa reseta os dados, mas mantém o título e o ID
            ContentData = "{}";
            this.MarkDirty();
        }

        public bool ValidateBeforeSave()
        {
            if (string.IsNullOrWhiteSpace(Title))
                throw new ArgumentException("O mapa mental precisa ter um título.");

            // Outras validações lógicas complexas aqui
            return true;
        }
    }
}
