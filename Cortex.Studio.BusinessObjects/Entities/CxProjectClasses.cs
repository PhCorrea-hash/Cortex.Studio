using Cortex.Studio.BusinessObjects.Classes;
using Cortex.Studio.Global.Classes;
using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.BusinessObjects.Entities
{
    public class CxProjectConfig
    {
        public string ProjectName { get; set; }
        public string ProjectPrefix { get; set; }
        public string ProjectDescription { get; set; }
        public string ProjectBasePath { get; set; }
        public string ProjectAlias { get; set; }
        public List<string> Modules { get; set; } = new List<string>();
        public List<Package> Packages { get; set; } = new List<Package>();
        public List<CxProjectDataBaseConfig> DataBaseConfigs { get; set; } = new List<CxProjectDataBaseConfig>();
        public List<CxGeneratorTemplate> Templates { get; set; } = new();
    }

    public class CxProjectPackage
    {
        public string Name { get; set; }
        public string Version { get; set; } = "1.0.0";
        public string PackageLink { get; set; }
    }

    public class CxProjectDataBaseConfig
    {
        public string Name { get; set; } = "Default";

        public ETypeDatabase TypeDatabase { get; set; }

        public ETypeDatabaseUsage Usage { get; set; }

        public string ConnectionString { get; set; } = string.Empty;
    }

    public class CxPackageConfig
    {
        public string PackageName { get; set; }
        public string PackageAlias { get; set; }
        public string Description { get; set; }
        public string PackageVersion { get; set; }
    }
}
