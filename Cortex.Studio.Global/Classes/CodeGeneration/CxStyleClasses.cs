namespace Cortex.Studio.Global.Classes;

public class CxStyleIcon
{
    public bool UseIcon;
    public string Icon;
}

public enum ECxTypesHover
{
    expand,
    pointer
}

public class CxStyleHover
{
    public bool UseHover;
    public ECxTypesHover TypesHover;
}

public class ECxTypesAnimCxion
{
    readonly string SlideRigth = "slide-right";
}

public class CxStyleAnimCxion
{
    public bool UseAnimCxion;
    public string TypesAnimCxion;
}

public class CxStyleBorder
{
    public int Radius;
    public string Color;
}

public class CxStyleDropShadow
{
    public int X;
    public int Y;
    public int Blur;
    public int? Spread;
    public string Color;
}

public class CxStyleInnerShadow
{
    public int X;
    public int Y;
    public int Blur;
    public int? Spread;
    public string Color;
}

public enum ECxTypesBackgroundBlur
{
    px,
    rem
}

public class CxStyleBackgroundBlur
{
    public int Value;
    public ECxTypesBackgroundBlur Unit;
}

public class CxStyleEffects
{
    public bool UseEffects;
    public List<CxStyleDropShadow> DropShadow;
    public List<CxStyleInnerShadow> InnerShadow;
    public List<CxStyleBackgroundBlur> BackgroundBlur;
}

public class CxStyleSheet
{
    public string BackgroundColor;
    public string TextColor;
    public CxStyleHover Hover;
    public CxStyleAnimCxion AnimCxion;
    public CxStyleBorder Border;
    public CxStyleEffects Effects;
}