using Cortex.Studio.Configuration.Classes;
using Cortex.Studio.Global.Classes.Session;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Configuration.Services
{
    public class CxConfigurationService
    {
        public static StudioConfiguration CurrentConfig { get; private set; }

        public static bool SaveConfiguration(StudioConfiguration config)
        {
            var path = PathProvider.AppData;
            var file = Path.Combine(path, "appdata.json");

            var json = JsonConvert.SerializeObject(config, Formatting.Indented);
            CurrentConfig = config;
            File.WriteAllText(file, json);
            return true;
        }

        public static StudioConfiguration GetConfiguration()
        {
            var config = new StudioConfiguration();
            var path = PathProvider.AppData;
            var file = Path.Combine(path, "appdata.json");
            if (!File.Exists(file))
                return new StudioConfiguration();
            var json = File.ReadAllText(file);
            config = JsonConvert.DeserializeObject<StudioConfiguration>(json);
            return config;
        }

        public static bool ResetConfiguration()
        {
            var path = PathProvider.AppData;
            var file = Path.Combine(path, "appdata.json");
            if (File.Exists(file))
                File.Delete(file);
            else
                return false;

            return true;    
        }

        public static bool IsConfigured()
        {
            var path = PathProvider.AppData;
            var file = Path.Combine(path, "appdata.json");
            return File.Exists(file);
        } 

        public static void LoadConfiguration()
        {
            CurrentConfig = GetConfiguration();
        }
    }
}
