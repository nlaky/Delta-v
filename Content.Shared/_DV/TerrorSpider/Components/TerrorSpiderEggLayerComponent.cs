using Robust.Shared.Prototypes;

namespace Content.Shared._DV.TerrorSpider.Components;

[RegisterComponent]
public sealed partial class TerrorSpiderEggLayerComponent : Component
{
    [DataField(required: true)]
    public List<ProtoId<EntityPrototype>> AllowedSpiderTypes;

    [DataField]
    public Dictionary<ProtoId<EntityPrototype>, int> SpiderTypeCaps;

    [DataField]
    public int VictimWrapsRequired = 2;
}
