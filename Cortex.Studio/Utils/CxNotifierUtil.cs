using Cortex.Studio.Components;
using Cortex.Studio.Global.Enums;
using Cortex.Studio.Global.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cortex.Studio.Utils
{
    public class CxNotifierUtil : INotificationService
    {
        public void Show(string message, CxMessageType type = CxMessageType.Info)
        {           
            CxMessage.Show(message, type);
        }
    }
}

