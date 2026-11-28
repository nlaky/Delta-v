using Robust.Shared.Prototypes;

namespace Content.Shared._DV.TerrorSpider.Components;

[RegisterComponent]
public sealed partial class TerrorSpiderEggVictimComponent : Component
{
    [DataField]
    public List<ProtoId<EntityPrototype>> EggSpiderTypes;
}
