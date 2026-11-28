namespace Content.Shared._DV.TerrorSpider.Components;

[RegisterComponent]
public sealed partial class TerrorSpiderWebWrappableComponent : Component
{
    /// <summary>
    /// True if the component owner is currently wrapped in a web
    /// </summary>
    [DataField]
    public bool Wrapped = false;
}
