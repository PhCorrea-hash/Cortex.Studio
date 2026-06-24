using Cortex.Studio.Global.Enums;

namespace Cortex.Studio.Global.Classes;

public class CxGeneratorTemplate
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public ECxTemplateType TemplateType { get; set; }

    public ETemplateOrigin TemplateOrigin { get; set; }

    public string IconText { get; set; } = string.Empty;

    public bool Selected { get; set; } = false;

    public string Content { get; set; } = string.Empty;

    public List<CxTemplateActionManifest> Actions { get; set; } = new();

    public bool HasAction => Actions != null && Actions.Count > 0;
}

public class CxTemplateActionManifest
{
    public int Version { get; set; } = 1;

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public List<CxTemplateActionStep> Actions { get; set; } = new();
}

public class CxTemplateActionStep
{
    public string Type { get; set; } = string.Empty;

    public string Source { get; set; } = string.Empty;

    public string Target { get; set; } = string.Empty;

    public string Path { get; set; } = string.Empty;

    public Dictionary<string, string> Parameters { get; set; } = new();
}