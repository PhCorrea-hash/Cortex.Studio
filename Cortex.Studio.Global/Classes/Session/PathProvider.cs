using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Global.Classes.Session
{
    public class PathProvider
    {
        public static string AppData
        {
            get
            {
#if DEBUG
                var path = "C:\\.Ecosystem\\ProgramData\\Cortex.Studio";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                return path;
#else
                return Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
#endif
            }           
        }

        public static string Cache
        {
            get
            {
                return Path.Combine(AppData, "Cache");
            }
        }

        public static string CurrentProject { get; set; } = string.Empty;
    }
}
