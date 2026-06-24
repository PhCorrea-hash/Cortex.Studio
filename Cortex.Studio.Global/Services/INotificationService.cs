using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Global.Services
{
    public interface INotificationService
    {
        void Show(string message, CxMessageType type = CxMessageType.Info);
    }

    public static class AppContext
    {
        public static INotificationService Notifier { get; set; }
    }
}
