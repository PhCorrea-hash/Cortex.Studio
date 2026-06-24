namespace Cortex.Studio.Global.Classes;

public class CxComponentMetadata
{
    public string? Id;
    public string Component;
    public Dictionary<string, dynamic>? Properties;
    public CxStyleSheet? Style;
    public Dictionary<string, dynamic>? Outputs;
    public List<CxComponentMetadata>? Children;
}

public class CxRootNode
{
    public List<CxComponentMetadata> Children;
}

public class CxComponentRegistration
{
    public string Type;
    public dynamic Component;
}

public class CxPageMetadata
{
    public int Version;
    public string PageName;
    public string ModuleName;
    public string Path;
    public bool UsePath;
    public CxRootNode Root;
    public bool IsGeneratorDirty = false;
}

public class CxFlutterComponentExport
{
    public string? Id { get; set; }
    public string Component { get; set; }
    public Dictionary<string, dynamic>? Properties { get; set; }
    public object? Style { get; set; }
    public Dictionary<string, dynamic>? Outputs { get; set; }
    public List<CxFlutterComponentExport>? Children { get; set; }
}