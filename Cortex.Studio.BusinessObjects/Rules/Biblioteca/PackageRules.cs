using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.BusinessObjects.Classes;

public partial class Package
{
    protected override async Task<bool> OnBeforeInsertAsync()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(PackageLink)) return false;
        if (string.IsNullOrWhiteSpace(Version)) Version = "1.0.0";

        string sql = "SELECT COUNT(1) FROM CS_PACKAGE WHERE NAME = @Name";
        var result = await QuerySqlStaticAsync<int>(sql, new { Name = Name });

        if (result.FirstOrDefault() > 0) return false;

        return await base.OnBeforeInsertAsync();
    }

    public static async Task<bool> Existe(string name, string version)
    {
        string sql = "SELECT COUNT(1) FROM project_packages WHERE package = @Name AND version = @Version AND is_deleted = false";
        var result = await QuerySqlStaticAsync<int>(sql, new { Name = name, Version = version });
        return result.FirstOrDefault() > 0;
    }
}
