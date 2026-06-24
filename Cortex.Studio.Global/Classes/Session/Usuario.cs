using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Global.Classes.Session
{
    public class Usuario
    {
        public string Nome { get; set; }
        public string Login { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }
        public bool IsAdmin { get; set; }

        public bool SavePassword()
        {
            Senha = string.Empty;
            return true;
        }
    }
}
