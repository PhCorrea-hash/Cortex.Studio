namespace Cortex.Studio.Global.Classes;

public enum CxTableType
{
    Root,
    Child,
    Extension 
}

public enum CxLoadClass
{
    Simple,
    LazyLoad
}

public class CxTableColumn
{
    public string ColumnName { get; set; } = string.Empty;
    public string PropertyName { get; set; } = string.Empty;
    public string ScreenTitle { get; set; } = string.Empty;
    public string DataType { get; set; } = string.Empty;
    public string DefaultValue { get; set; } = string.Empty;
    public bool IsPrimaryKey { get; set; }
    public bool IsIdentity { get; set; }
    public bool IsNullable { get; set; }
    public bool IsNewField { get; set; }
}

public class CxForeignKey
{
    public string PropertyName { get; set; } = string.Empty;       // Ex: "UsuarioObject"
    public string ReferenceClassName { get; set; } = string.Empty; // Ex: "Usuario"
    public string LocalColumnName { get; set; } = string.Empty;    // Ex: "IDUsuario"
    public string ReferenceColumnName { get; set; } = string.Empty;// Ex: "Id"
}

public class CxForeignKreReference // Representa os Children (quem aponta para mim)
{
    public string ListPropertyName { get; set; } = string.Empty;   // Ex: "Enderecos"
    public string ChildClassName { get; set; } = string.Empty;     // Ex: "Endereco"
    public string ChildColumnName { get; set; } = string.Empty;    // Ex: "IDCliente"
    public string LocalColumnName { get; set; } = string.Empty;    // Ex: "Id"
}

public class CxTableTraduction
{
}

public class CxTable
{
    public string TableName { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public string TableModule { get; set; } = string.Empty;
    public CxTableType TableType { get; set; } = CxTableType.Root;
    public bool IsGeneratorDirty { get; set; } = false;
    public List<CxTableColumn> Columns { get; set; } = new();
    public List<CxForeignKey> ForeignKeys { get; set; } = new();
    public List<CxForeignKreReference> ForeignKreReferences { get; set; } = new();
    public List<CxTableTraduction> Traducoes { get; set; } = new();
    public List<CxPageMetadata> Formularios { get; set; } = new();
}

public class CxModuleConfig
{
    public string ModuleName = string.Empty;
    public string ModuleVersion = string.Empty;
    public string ModuleDescription = string.Empty;
    public List<string> ModuleTables = new();
}