using Content.Shared.Actions;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom.Prototype;

namespace Content.Shared._DV.TerrorSpider.Components;

[RegisterComponent]
public sealed partial class TerrorSpiderEggLayerComponent : Component
{
    [DataField(required: true)]
    public HashSet<EntProtoId> AllowedEggTypes;

    [DataField]
    public Dictionary<EntProtoId, int> SpiderTypeCaps = new();

    [DataField]
    public int VictimWrapsRequired = 2;

    /// <summary>
    /// The amount of time taken to lay the eggs
    /// </summary>
    [DataField]
    public TimeSpan LayTime = TimeSpan.FromSeconds(3);

    /// <summary>
    /// The action to use for the consume action.
    /// </summary>
    [DataField(customTypeSerializer: typeof(PrototypeIdSerializer<EntityPrototype>))]
    public string LayEggsActionPrototype = "ActionTerrorSpiderLayEggs";

    [DataField]
    public EntityUid? LayEggsAction;
}

public sealed partial class TerrorSpiderLayEggsActionEvent : EntityTargetActionEvent;
