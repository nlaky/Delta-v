using Content.Shared._DV.TerrorSpider.EntitySystems;
using Content.Shared.Actions;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom.Prototype;

namespace Content.Shared._DV.TerrorSpider.Components;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
[Access(typeof(SharedTerrorSpiderGroundEggSystem))]
public sealed partial class TerrorSpiderGroundEggLayerComponent : Component
{
    /// <summary>
    /// Egg types this entity can lay
    /// </summary>
    [DataField(required: true)]
    public HashSet<EntProtoId> AllowedEggTypes;

    /// <summary>
    /// Population caps for spiders.
    /// If the amount of a type is >= its value in this dict, more eggs of that type cannot be laid
    /// </summary>
    [DataField]
    public Dictionary<EntProtoId, int> SpiderTypeCaps = new();

    /// <summary>
    /// The amount of wrapped victims required for each egg laying
    /// </summary>
    [DataField]
    public int VictimWrapsRequired = 2;

    /// <summary>
    /// The amount of time taken to lay the eggs
    /// </summary>
    [DataField]
    public TimeSpan LayTime = TimeSpan.FromSeconds(3);

    /// <summary>
    /// The amount of time it takes for laid eggs to hatch
    /// </summary>
    [DataField]
    public TimeSpan HatchTime = TimeSpan.FromSeconds(60);

    /// <summary>
    /// The prototype of the egg to spawn
    /// </summary>
    [DataField]
    public EntProtoId EggPrototype = "TerrorSpiderEgg";

    /// <summary>
    /// The action to use for the egg laying action
    /// </summary>
    [DataField(customTypeSerializer: typeof(PrototypeIdSerializer<EntityPrototype>))]
    public string LayEggsActionPrototype = "ActionTerrorSpiderLayEggsOnGround";

    /// <summary>
    /// The action to use to select which type of eggs to lay
    /// </summary>
    [DataField(customTypeSerializer: typeof(PrototypeIdSerializer<EntityPrototype>))]
    public string SelectEggTypeActionPrototype = "ActionTerrorSpiderSelectEggType";

    /// <summary>
    /// The current spider egg type selected
    /// </summary>
    [DataField, AutoNetworkedField]
    public EntProtoId? SelectedSpiderType;

    [DataField]
    public EntityUid? LayEggsAction;

    [DataField]
    public EntityUid? SelectEggTypeAction;
}

public sealed partial class TerrorSpiderLayEggsOnGroundActionEvent : InstantActionEvent;
public sealed partial class TerrorSpiderSelectEggTypeActionEvent : InstantActionEvent;
