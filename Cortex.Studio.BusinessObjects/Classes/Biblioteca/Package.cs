using Cortex.Studio.Global.Classes.Base;
using Cortex.Studio.Global.Classes.Data.Classes;
using Cortex.Studio.Global.Classes.Data.Utils;
using Cortex.Studio.Global.Classes.Session;
using Cortex.Studio.Global.Interfaces.Biblioteca;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.BusinessObjects.Classes;

[Table("CS_PACKAGE")]
public partial class Package : CxBaseEntity, IPackage
{
    private int _id = -1;
    private string _name = string.Empty;
    private string _version = string.Empty;
    private string _packageLink = string.Empty;

    [Key]
    [Column("id")]
    public int Id
    {
        get => _id;
        set => SetValue(ref _id, value);
    }

    [Column("name")]
    public string Name
    {
        get => _name;
        set => SetValue(ref _name, value);
    }

    [Column("versi")]
    public string Version
    {
        get => _version;
        set => SetValue(ref _version, value);
    }

    [Column("pcklink")]
    public string PackageLink
    {
        get => _packageLink;
        set => SetValue(ref _packageLink, value);
    }

    public static async Task<IEnumerable<Package>> GetAllAsync()
    {
        var sdcas = new ServerDataAccess<Package>();
        var result = await sdcas.RetrieveListAsync();        
        foreach (var pkg in result) pkg.MarkLoadedFromDatabase();
        return result;
    }

    public static async Task<Package?> GetByIdAsync(Guid id) // Verifique se o seu ID da base continua sendo Guid ou se mudou para int na busca!
    {
        string sql;
        object parameters;

        if (CxSession.IsDomainContext)
        {
            sql = @"
                    SELECT ID as Id, NAME as Name, VERSI as Version, PCKLINK as PackageLink 
                    FROM CS_PACKAGE 
                    WHERE ID = @Id";
            parameters = new { Id = id, DomainId = CxSession.CurrentDomainId };
        }
        else
        {
            sql = @"
                    SELECT ID as Id, NAME as Name, VERSI as Version, PCKLINK as PackageLink 
                    FROM CS_PACKAGE 
                    WHERE ID = @Id";
            parameters = new { Id = id, UserId = CxSession.CurrentUserId };
        }

        var result = await QuerySqlStaticAsync<Package>(sql, parameters);
        var pkg = result.FirstOrDefault();
        pkg?.AcceptChanges();
        return pkg;
    }

    public async Task<bool> InsertAsync()
    {
        if (!await OnBeforeInsertAsync()) return false;

        // Note que o parâmetro agora é @Name para bater com a propriedade, mas a coluna segue sendo 'package'
        string sql = @"
                INSERT INTO CS_PACKAGE (
                    NAME, VERSI, PCKLINK , DTHORACAD, DTHORAALT, IDUSUCAD
                ) VALUES (
                    @Name, @Version, @PackageLink, @CreatedAt, @UpdatedAt, @CreatedByUserId
                );";

        try
        {
            if (await ExecuteSqlAsync(sql, this) > 0)
            {
                this.AcceptChanges();
                await OnAfterInsertAsync();
                return true;
            }
            return false;
        }
        catch (Exception) { return false; }
    }

    public async Task<bool> UpdateAsync()
    {
        if (!this.IsDirty) return true;
        if (!await OnBeforeUpdateAsync()) return false;

        this.MarkDirty();

        string sql = @"
                UPDATE CS_PACKAGE 
                SET NAME = @Name, VERSI = @Version, PCKLINK = @PackageLink, DTHORALT = @UpdatedAt
                WHERE id = @Id;";

        try
        {
            if (await ExecuteSqlAsync(sql, this) > 0)
            {
                this.AcceptChanges();
                await OnAfterUpdateAsync();
                return true;
            }
            return false;
        }
        catch (Exception) { return false; }
    }

    public async Task<bool> SaveAsync()
    {
        if (!this.IsDirty) return true;
        if (this.UpdatedAt == null && this.CreatedAt >= DateTime.UtcNow.AddSeconds(-2)) return await InsertAsync();
        return await UpdateAsync();
    }

    public async Task<bool> DeleteAsync()
    {
        if (!await OnBeforeDeleteAsync()) return false;
        this.MarkDirty();
        string sql = "UPDATE project_packages SET is_deleted = true, updated_at = @UpdatedAt WHERE id = @Id;";

        try
        {
            if (await ExecuteSqlAsync(sql, new { Id = this.Id, UpdatedAt = this.UpdatedAt }) > 0)
            {
                await OnAfterDeleteAsync();
                return true;
            }
            return false;
        }
        catch (Exception) { return false; }
    }
}
