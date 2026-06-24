using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Global.Classes.Session
{
    public static class CxSession
    {
        public static Guid CurrentUserId { get; private set; }
        public static Guid? CurrentDomainId { get; private set; }

        public static bool IsDomainContext => CurrentDomainId.HasValue;

        // Método para ser chamado no momento do login
        public static void StartSession(Guid userId, Guid? domainId = null)
        {
            CurrentUserId = userId;
            CurrentDomainId = domainId;
        }

        // Método para quando o usuário alternar de domínio na UI
        public static void SwitchDomain(Guid? newDomainId)
        {
            CurrentDomainId = newDomainId;
        }

        public static void ClearSession()
        {
            CurrentUserId = Guid.Empty;
            CurrentDomainId = null;
        }
    }
}
