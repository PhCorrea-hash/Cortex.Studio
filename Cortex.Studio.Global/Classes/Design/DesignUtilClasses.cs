namespace Cortex.Studio.Global.Classes;

public class MetricData
{
    public string Title { get; set; }
    public string Value { get; set; }
    public string Description { get; set; }
}

public class ActionData
{
    public string Icon { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public Action OnClickAction { get; set; } 
}

public class TabData<T>
{
    public string Key { get; set; }
    public string Title { get; set; }
    public bool IsActive { get; set; }
    public Func<T> ContentFactory { get; set; }
}